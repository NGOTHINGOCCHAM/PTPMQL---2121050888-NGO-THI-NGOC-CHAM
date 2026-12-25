using System.ComponentModel.DataAnnotations;

namespace QuanLyKetQuaThiCNTT.Models;

public sealed class ExamResult
{
    public int Id { get; set; }

    [Required, StringLength(20)]
    public string StudentCode { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string StudentName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string ClassName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Subject { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime ExamDate { get; set; }

    [Range(typeof(decimal), "0", "10")]
    public decimal Score { get; set; }

    [StringLength(300)]
    public string? Notes { get; set; }

    public string GradeLabel => Score switch
    {
        >= 8.5m => "Giỏi",
        >= 7m => "Khá",
        >= 5m => "Đạt",
        _ => "Cần cải thiện"
    };

    public string GradeKey => Score switch
    {
        >= 8.5m => "excellent",
        >= 7m => "good",
        >= 5m => "pass",
        _ => "improve"
    };
}
