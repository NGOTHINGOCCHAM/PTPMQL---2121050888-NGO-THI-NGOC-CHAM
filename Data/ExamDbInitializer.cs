using Microsoft.EntityFrameworkCore;
using QuanLyKetQuaThiCNTT.Models;

namespace QuanLyKetQuaThiCNTT.Data;

public static class ExamDbInitializer
{
    public static async Task SeedAsync(ExamDbContext db)
    {
        if (await db.ExamResults.AnyAsync())
        {
            return;
        }

        var today = DateTime.Today;
        db.ExamResults.AddRange(
            new ExamResult { StudentCode = "CNTT001", StudentName = "Nguyễn Minh Anh", ClassName = "CNTT K21A", Subject = "Cơ sở dữ liệu", ExamDate = today.AddDays(-2), Score = 9.2m },
            new ExamResult { StudentCode = "CNTT002", StudentName = "Trần Quốc Bảo", ClassName = "CNTT K21A", Subject = "Lập trình Web", ExamDate = today.AddDays(-2), Score = 7.8m },
            new ExamResult { StudentCode = "CNTT003", StudentName = "Lê Thu Hà", ClassName = "CNTT K21B", Subject = "Cấu trúc dữ liệu", ExamDate = today.AddDays(-4), Score = 8.6m },
            new ExamResult { StudentCode = "CNTT004", StudentName = "Phạm Gia Huy", ClassName = "CNTT K21B", Subject = "Mạng máy tính", ExamDate = today.AddDays(-5), Score = 4.5m },
            new ExamResult { StudentCode = "CNTT005", StudentName = "Võ Ngọc Lan", ClassName = "CNTT K22A", Subject = "Lập trình Web", ExamDate = today.AddDays(-7), Score = 6.7m },
            new ExamResult { StudentCode = "CNTT006", StudentName = "Đặng Hoàng Nam", ClassName = "CNTT K22A", Subject = "Cơ sở dữ liệu", ExamDate = today.AddDays(-9), Score = 5.2m },
            new ExamResult { StudentCode = "CNTT007", StudentName = "Bùi Khánh Vy", ClassName = "CNTT K21A", Subject = "Mạng máy tính", ExamDate = today.AddDays(-11), Score = 9.7m },
            new ExamResult { StudentCode = "CNTT008", StudentName = "Đỗ Tuấn Kiệt", ClassName = "CNTT K21B", Subject = "Cấu trúc dữ liệu", ExamDate = today.AddDays(-12), Score = 3.8m },
            new ExamResult { StudentCode = "CNTT009", StudentName = "Ngô Phương Thảo", ClassName = "CNTT K22A", Subject = "Lập trình Web", ExamDate = today.AddDays(-13), Score = 7.1m },
            new ExamResult { StudentCode = "CNTT010", StudentName = "Hồ Đức Long", ClassName = "CNTT K21A", Subject = "Cơ sở dữ liệu", ExamDate = today.AddDays(-14), Score = 5.9m }
        );

        await db.SaveChangesAsync();
    }
}
