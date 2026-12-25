using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyKetQuaThiCNTT.Data;
using QuanLyKetQuaThiCNTT.Models;

namespace QuanLyKetQuaThiCNTT.Controllers;

[Route("results")]
public sealed class ResultsController(ExamDbContext db) : Controller
{
    [HttpGet("")]
    [HttpGet("/")]
    public async Task<IActionResult> Index()
    {
        var scores = db.ExamResults.AsNoTracking();
        var model = new DashboardViewModel
        {
            TotalResults = await scores.CountAsync(),
            PassedResults = await scores.CountAsync(result => result.Score >= 5),
            NeedsImprovement = await scores.CountAsync(result => result.Score < 5),
            AverageScore = await scores.Select(result => (decimal?)result.Score).AverageAsync() ?? 0,
            Classes = await scores.Select(result => result.ClassName).Distinct().OrderBy(name => name).ToListAsync()
        };

        return View(model);
    }

    [HttpGet("list")]
    public async Task<ActionResult<ExamResultListResponse>> List(
        [FromQuery] string? q,
        [FromQuery] string? className,
        [FromQuery] string? grade,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var allResults = db.ExamResults.AsNoTracking();
        var query = ApplyFilters(allResults, q, className, grade);
        var totalCount = await query.CountAsync();
        var totalResults = await allResults.CountAsync();
        var passedResults = await allResults.CountAsync(result => result.Score >= 5);
        var needsImprovement = await allResults.CountAsync(result => result.Score < 5);
        var averageScore = await allResults.Select(result => (decimal?)result.Score).AverageAsync() ?? 0;
        pageSize = Math.Clamp(pageSize, 5, 50);
        var pageCount = (int)Math.Ceiling(totalCount / (double)pageSize);
        page = Math.Clamp(page, 1, Math.Max(pageCount, 1));

        var items = await query
            .OrderByDescending(result => result.ExamDate)
            .ThenBy(result => result.StudentCode)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(result => new ExamResultListItem(
                result.Id,
                result.StudentCode,
                result.StudentName,
                result.ClassName,
                result.Subject,
                result.ExamDate,
                result.Score,
                result.Score >= 8.5m ? "Giỏi" :
                    result.Score >= 7m ? "Khá" :
                    result.Score >= 5m ? "Đạt" : "Cần cải thiện",
                result.Score >= 8.5m ? "excellent" :
                    result.Score >= 7m ? "good" :
                    result.Score >= 5m ? "pass" : "improve"))
            .ToListAsync();

        return Ok(new ExamResultListResponse(
            items, totalCount, page, pageSize, pageCount,
            totalResults, passedResults, needsImprovement, averageScore));
    }

    [HttpGet("form/create")]
    public IActionResult CreateForm()
    {
        return PartialView("_ResultForm", new ExamResultInputModel
        {
            ExamDate = DateTime.Today
        });
    }

    [HttpGet("{id:int}/form")]
    public async Task<IActionResult> EditForm(int id)
    {
        var result = await db.ExamResults.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (result is null)
        {
            return NotFound();
        }

        ViewData["ResultId"] = id;
        return PartialView("_ResultForm", new ExamResultInputModel
        {
            StudentCode = result.StudentCode,
            StudentName = result.StudentName,
            ClassName = result.ClassName,
            Subject = result.Subject,
            ExamDate = result.ExamDate,
            Score = result.Score,
            Notes = result.Notes
        });
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ExamResultInputModel input)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblemResponse();
        }

        var result = new ExamResult();
        ApplyInput(result, input);
        db.ExamResults.Add(result);
        await db.SaveChangesAsync();

        return Ok(new { message = "Đã thêm kết quả thi.", id = result.Id });
    }

    [HttpPost("{id:int}/update")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, ExamResultInputModel input)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblemResponse();
        }

        var result = await db.ExamResults.FindAsync(id);
        if (result is null)
        {
            return NotFound(new { message = "Không tìm thấy kết quả thi cần cập nhật." });
        }

        ApplyInput(result, input);
        await db.SaveChangesAsync();
        return Ok(new { message = "Đã cập nhật kết quả thi.", id = result.Id });
    }

    [HttpPost("{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await db.ExamResults.FindAsync(id);
        if (result is null)
        {
            return NotFound(new { message = "Kết quả thi không còn tồn tại." });
        }

        db.ExamResults.Remove(result);
        await db.SaveChangesAsync();
        return Ok(new { message = "Đã xóa kết quả thi." });
    }

    [HttpGet("export")]
    public async Task<IActionResult> Export(
        [FromQuery] string? q,
        [FromQuery] string? className,
        [FromQuery] string? grade)
    {
        var results = await ApplyFilters(db.ExamResults.AsNoTracking(), q, className, grade)
            .OrderByDescending(result => result.ExamDate)
            .ThenBy(result => result.StudentCode)
            .ToListAsync();

        var csv = new StringBuilder();
        csv.AppendLine("Mã sinh viên,Họ và tên,Lớp,Môn thi,Ngày thi,Điểm,Xếp loại");
        foreach (var result in results)
        {
            csv.Append(CsvCell(result.StudentCode)).Append(',')
                .Append(CsvCell(result.StudentName)).Append(',')
                .Append(CsvCell(result.ClassName)).Append(',')
                .Append(CsvCell(result.Subject)).Append(',')
                .Append(result.ExamDate.ToString("yyyy-MM-dd")).Append(',')
                .Append(result.Score.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)).Append(',')
                .Append(CsvCell(result.GradeLabel)).AppendLine();
        }

        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
        return File(bytes, "text/csv; charset=utf-8", $"ket-qua-thi-{DateTime.Today:yyyyMMdd}.csv");
    }

    private static IQueryable<ExamResult> ApplyFilters(
        IQueryable<ExamResult> query,
        string? search,
        string? className,
        string? grade)
    {
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(result =>
                result.StudentCode.Contains(term) ||
                result.StudentName.Contains(term) ||
                result.Subject.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(className))
        {
            query = query.Where(result => result.ClassName == className);
        }

        query = grade switch
        {
            "excellent" => query.Where(result => result.Score >= 8.5m),
            "good" => query.Where(result => result.Score >= 7m && result.Score < 8.5m),
            "pass" => query.Where(result => result.Score >= 5m && result.Score < 7m),
            "improve" => query.Where(result => result.Score < 5m),
            _ => query
        };

        return query;
    }

    private IActionResult ValidationProblemResponse()
    {
        var errors = ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray());

        return BadRequest(new
        {
            message = "Vui lòng kiểm tra lại thông tin đã nhập.",
            errors
        });
    }

    private static void ApplyInput(ExamResult result, ExamResultInputModel input)
    {
        result.StudentCode = input.StudentCode.Trim();
        result.StudentName = input.StudentName.Trim();
        result.ClassName = input.ClassName.Trim();
        result.Subject = input.Subject.Trim();
        result.ExamDate = input.ExamDate!.Value.Date;
        result.Score = input.Score!.Value;
        result.Notes = string.IsNullOrWhiteSpace(input.Notes) ? null : input.Notes.Trim();
    }

    private static string CsvCell(string value)
    {
        var trimmed = value.TrimStart();
        if (trimmed.Length > 0 && trimmed[0] is '=' or '+' or '-' or '@' or '\t' or '\r')
        {
            value = "'" + value;
        }

        return $"\"{value.Replace("\"", "\"\"")}\"";
    }
}
