(() => {
    const body = document.querySelector("#results-body");
    if (!body) return;

    const modalElement = document.querySelector("#result-modal");
    const modalContent = document.querySelector("#result-modal-content");
    const resultModal = new bootstrap.Modal(modalElement);
    const deleteModal = new bootstrap.Modal(document.querySelector("#delete-modal"));
    const toast = new bootstrap.Toast(document.querySelector("#feedback-toast"), { delay: 3200 });
    const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
    const searchInput = document.querySelector("#search-input");
    const classFilter = document.querySelector("#class-filter");
    const gradeFilter = document.querySelector("#grade-filter");
    const exportButton = document.querySelector("#export-button");
    let currentPage = 1;
    let pendingDeleteId = null;
    let searchTimer;

    function escapeHtml(value) {
        return String(value ?? "").replace(/[&<>"']/g, character => ({
            "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;"
        })[character]);
    }

    function showMessage(message, isError = false) {
        const toastElement = document.querySelector("#feedback-toast");
        toastElement.classList.toggle("toast-error", isError);
        document.querySelector("#feedback-message").textContent = message;
        toast.show();
    }

    function currentFilters() {
        return {
            q: searchInput.value.trim(),
            className: classFilter.value,
            grade: gradeFilter.value
        };
    }

    function filtersQuery() {
        const params = new URLSearchParams();
        Object.entries(currentFilters()).forEach(([key, value]) => {
            if (value) params.set(key, value);
        });
        return params;
    }

    function addClassOptions(items) {
        const knownClasses = new Set(Array.from(classFilter.options, option => option.value));
        items.forEach(item => {
            if (item.className && !knownClasses.has(item.className)) {
                classFilter.add(new Option(item.className, item.className));
                knownClasses.add(item.className);
            }
        });
    }

    function renderRows(items) {
        if (!items.length) {
            body.innerHTML = '<tr><td colspan="7" class="table-empty"><div class="empty-state"><strong>Chưa tìm thấy kết quả phù hợp</strong><span>Thử đổi từ khóa hoặc bộ lọc, hoặc thêm kết quả thi mới.</span></div></td></tr>';
            return;
        }

        body.innerHTML = items.map(item => {
            const name = escapeHtml(item.studentName);
            const initials = escapeHtml(item.studentName.trim().split(/\s+/).slice(-2).map(part => part[0] || "").join("").toUpperCase());
            const date = new Intl.DateTimeFormat("vi-VN").format(new Date(item.examDate));
            const score = Number(item.score).toLocaleString("vi-VN", { minimumFractionDigits: 1, maximumFractionDigits: 1 });
            return `<tr>
                <td><div class="student-cell"><span class="student-avatar">${initials}</span><div><div class="student-name">${name}</div><div class="student-code">${escapeHtml(item.studentCode)}</div></div></div></td>
                <td><span class="class-chip">${escapeHtml(item.className)}</span></td>
                <td class="subject-cell">${escapeHtml(item.subject)}</td>
                <td class="date-cell">${date}</td>
                <td class="text-center"><span class="score-value">${score}</span></td>
                <td><span class="grade-badge grade-${escapeHtml(item.gradeKey)}">${escapeHtml(item.gradeLabel)}</span></td>
                <td><div class="row-actions">
                    <button class="icon-button" type="button" data-action="edit" data-id="${item.id}" aria-label="Sửa kết quả" title="Sửa">✎</button>
                    <button class="icon-button delete" type="button" data-action="delete" data-id="${item.id}" data-name="${name}" aria-label="Xóa kết quả" title="Xóa">×</button>
                </div></td>
            </tr>`;
        }).join("");
    }

    function renderPagination(page, pageCount) {
        const nav = document.querySelector("#pagination");
        if (pageCount <= 1) {
            nav.innerHTML = "";
            return;
        }
        const buttons = [];
        buttons.push(`<button class="page-button" data-page="${page - 1}" ${page === 1 ? "disabled" : ""} aria-label="Trang trước">‹</button>`);
        for (let number = 1; number <= pageCount; number++) {
            if (pageCount > 7 && Math.abs(number - page) > 1 && number !== 1 && number !== pageCount) {
                if (number === 2 || number === pageCount - 1) buttons.push('<span class="page-ellipsis">…</span>');
                continue;
            }
            buttons.push(`<button class="page-button ${number === page ? "active" : ""}" data-page="${number}" aria-current="${number === page ? "page" : "false"}">${number}</button>`);
        }
        buttons.push(`<button class="page-button" data-page="${page + 1}" ${page === pageCount ? "disabled" : ""} aria-label="Trang sau">›</button>`);
        nav.innerHTML = buttons.join("");
    }

    async function loadResults(page = currentPage) {
        currentPage = page;
        const params = filtersQuery();
        params.set("page", String(page));
        params.set("pageSize", "10");
        exportButton.href = `/results/export?${filtersQuery().toString()}`;
        body.innerHTML = '<tr><td colspan="7" class="table-loading"><span class="spinner-border spinner-border-sm"></span> Đang tải dữ liệu…</td></tr>';
        try {
            const response = await fetch(`/results/list?${params.toString()}`, { headers: { "Accept": "application/json" } });
            if (!response.ok) throw new Error("Không thể tải danh sách kết quả thi.");
            const data = await response.json();
            currentPage = data.page;
            addClassOptions(data.items);
            renderRows(data.items);
            renderPagination(data.page, data.pageCount);
            document.querySelector("#filtered-count").textContent = data.totalCount.toLocaleString("vi-VN");
            document.querySelector("#stat-total").textContent = data.totalResults.toLocaleString("vi-VN");
            document.querySelector("#stat-passed").textContent = data.passedResults.toLocaleString("vi-VN");
            document.querySelector("#stat-improve").textContent = data.needsImprovement.toLocaleString("vi-VN");
            document.querySelector("#stat-average").textContent = Number(data.averageScore).toLocaleString("vi-VN", { minimumFractionDigits: 1, maximumFractionDigits: 1 });
            const first = data.totalCount === 0 ? 0 : (data.page - 1) * data.pageSize + 1;
            const last = Math.min(data.page * data.pageSize, data.totalCount);
            document.querySelector("#page-summary").textContent = `Hiển thị ${first}–${last} trong ${data.totalCount} kết quả`;
        } catch (error) {
            body.innerHTML = '<tr><td colspan="7" class="table-empty"><div class="empty-state"><strong>Không tải được dữ liệu</strong><span>Vui lòng thử tải lại trang.</span></div></td></tr>';
            showMessage(error.message, true);
        }
    }

    async function openForm(url) {
        try {
            const response = await fetch(url, { headers: { "X-Requested-With": "XMLHttpRequest" } });
            if (!response.ok) throw new Error("Không thể mở biểu mẫu kết quả.");
            modalContent.innerHTML = await response.text();
            resultModal.show();
        } catch (error) {
            showMessage(error.message, true);
        }
    }

    function displayValidationErrors(form, data) {
        const summary = form.querySelector("#form-error");
        summary.textContent = data.message || "Vui lòng kiểm tra lại thông tin.";
        summary.classList.remove("d-none");
        Object.entries(data.errors || {}).forEach(([key, messages]) => {
            const field = Array.from(form.querySelectorAll("[data-valmsg-for]"))
                .find(element => element.dataset.valmsgFor.toLowerCase() === key.toLowerCase());
            const input = form.elements.namedItem(key);
            if (field) field.textContent = messages.join(" ");
            if (input instanceof HTMLElement) input.classList.add("is-invalid");
        });
    }

    document.querySelector("#create-button").addEventListener("click", () => openForm("/results/form/create"));
    body.addEventListener("click", event => {
        const button = event.target.closest("button[data-action]");
        if (!button) return;
        if (button.dataset.action === "edit") openForm(`/results/${button.dataset.id}/form`);
        if (button.dataset.action === "delete") {
            pendingDeleteId = button.dataset.id;
            document.querySelector("#delete-student-name").textContent = button.dataset.name;
            deleteModal.show();
        }
    });

    modalContent.addEventListener("submit", async event => {
        const form = event.target.closest("#result-form");
        if (!form) return;
        event.preventDefault();
        if (!form.reportValidity()) return;

        const submit = form.querySelector(".submit-result");
        const label = form.querySelector(".submit-label");
        const originalLabel = label.textContent;
        submit.disabled = true;
        label.textContent = "Đang lưu…";
        form.querySelectorAll(".field-error").forEach(field => { field.textContent = ""; });
        form.querySelectorAll(".is-invalid").forEach(field => field.classList.remove("is-invalid"));
        form.querySelector("#form-error").classList.add("d-none");

        try {
            const response = await fetch(form.action, {
                method: "POST",
                body: new FormData(form),
                headers: { "RequestVerificationToken": token, "X-Requested-With": "XMLHttpRequest" }
            });
            const data = await response.json();
            if (!response.ok) {
                if (response.status === 400 && data.errors) {
                    displayValidationErrors(form, data);
                    return;
                }
                throw new Error(data.message || "Không thể lưu kết quả thi.");
            }
            resultModal.hide();
            showMessage(data.message);
            await loadResults(currentPage);
        } catch (error) {
            const summary = form.querySelector("#form-error");
            summary.textContent = error.message;
            summary.classList.remove("d-none");
        } finally {
            submit.disabled = false;
            label.textContent = originalLabel;
        }
    });

    document.querySelector("#confirm-delete").addEventListener("click", async event => {
        if (!pendingDeleteId) return;
        const button = event.currentTarget;
        button.disabled = true;
        try {
            const response = await fetch(`/results/${pendingDeleteId}/delete`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8",
                    "RequestVerificationToken": token
                },
                body: new URLSearchParams({ __RequestVerificationToken: token })
            });
            const data = await response.json();
            if (!response.ok) throw new Error(data.message || "Không thể xóa kết quả thi.");
            deleteModal.hide();
            showMessage(data.message);
            pendingDeleteId = null;
            await loadResults(currentPage);
        } catch (error) {
            showMessage(error.message, true);
        } finally {
            button.disabled = false;
        }
    });

    searchInput.addEventListener("input", () => {
        window.clearTimeout(searchTimer);
        searchTimer = window.setTimeout(() => loadResults(1), 250);
    });
    classFilter.addEventListener("change", () => loadResults(1));
    gradeFilter.addEventListener("change", () => loadResults(1));
    document.querySelector("#pagination").addEventListener("click", event => {
        const button = event.target.closest("button[data-page]");
        if (button && !button.disabled) loadResults(Number(button.dataset.page));
    });
    document.addEventListener("keydown", event => {
        if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === "k") {
            event.preventDefault();
            searchInput.focus();
        }
    });

    loadResults(1);
})();
