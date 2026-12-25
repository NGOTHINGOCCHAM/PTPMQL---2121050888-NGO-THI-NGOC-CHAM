using System.ComponentModel.DataAnnotations;

namespace QuanLyKetQuaThiCNTT.Models;

public sealed class ExamResultInputModel
{
    [Required(ErrorMessage = "Vui lòng nhập mã sinh viên.")]
    [StringLength(20, ErrorMessage = "Mã sinh viên tối đa 20 ký tự.")]
    [Display(Name = "Mã sinh viên")]
    public string StudentCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
    [Display(Name = "Họ và tên")]
    public string StudentName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập lớp.")]
    [StringLength(50, ErrorMessage = "Tên lớp tối đa 50 ký tự.")]
    [Display(Name = "Lớp")]
    public string ClassName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập môn thi.")]
    [StringLength(100, ErrorMessage = "Tên môn tối đa 100 ký tự.")]
    [Display(Name = "Môn thi")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn ngày thi.")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày thi")]
    public DateTime? ExamDate { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập điểm.")]
    [Range(typeof(decimal), "0", "10", ErrorMessage = "Điểm phải nằm trong khoảng 0 đến 10.")]
    [Display(Name = "Điểm")]
    public decimal? Score { get; set; }

    [StringLength(300, ErrorMessage = "Ghi chú tối đa 300 ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? Notes { get; set; }
}
