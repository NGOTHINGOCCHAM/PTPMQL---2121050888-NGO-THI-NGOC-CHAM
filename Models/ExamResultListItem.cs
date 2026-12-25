namespace QuanLyKetQuaThiCNTT.Models;

public sealed record ExamResultListItem(
    int Id,
    string StudentCode,
    string StudentName,
    string ClassName,
    string Subject,
    DateTime ExamDate,
    decimal Score,
    string GradeLabel,
    string GradeKey);

public sealed record ExamResultListResponse(
    IReadOnlyList<ExamResultListItem> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int PageCount,
    int TotalResults,
    int PassedResults,
    int NeedsImprovement,
    decimal AverageScore);
