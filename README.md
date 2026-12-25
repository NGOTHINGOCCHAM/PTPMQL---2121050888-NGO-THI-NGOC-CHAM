# ThiSố - Quản lý kết quả thi Công nghệ thông tin

Ứng dụng web quản lý điểm thi xây dựng bằng ASP.NET Core MVC và .NET 10. Dữ liệu được lưu trong SQLite; giao diện dùng Bootstrap 5 và JavaScript `fetch` để cập nhật danh sách mà không tải lại trang.

## Chức năng

- Dashboard tổng số bài thi, điểm trung bình, số bài đạt và cần cải thiện.
- CRUD kết quả thi qua modal và AJAX, có xác nhận trước khi xóa.
- Tìm theo mã sinh viên, họ tên hoặc môn thi; lọc theo lớp và xếp loại; phân trang.
- Kiểm tra dữ liệu ở máy chủ, báo lỗi theo trường và chống CSRF bằng antiforgery token.
- Xuất danh sách dạng CSV mở được bằng Excel, có áp dụng bộ lọc hiện tại.
- Tự tạo cơ sở dữ liệu và dữ liệu mẫu khi chạy lần đầu.

## Chạy ứng dụng

Cần cài .NET 10 SDK.

```powershell
dotnet restore
dotnet run
```

Mở địa chỉ HTTPS/HTTP được hiển thị trong terminal. Cơ sở dữ liệu `exam-results.db` được tạo tại thư mục dự án. Xóa file này để tạo lại dữ liệu mẫu.

## Cấu trúc

- `Controllers/ResultsController.cs`: dashboard, API danh sách, CRUD và CSV.
- `Data/`: EF Core DbContext và khởi tạo dữ liệu mẫu.
- `Models/`: entity, model nhập liệu và view model.
- `Views/Results/`: dashboard và form modal.
- `wwwroot/js/site.js`, `wwwroot/css/site.css`: tương tác AJAX và giao diện.

Ứng dụng đang dùng `EnsureCreated` để có thể chạy ngay không cần cài EF CLI. Nếu thay đổi schema sau khi đã phát hành, hãy chuyển sang EF Core migrations và sao lưu SQLite trước khi nâng cấp.
