using Microsoft.EntityFrameworkCore;
using QuanLyKetQuaThiCNTT.Models;

namespace QuanLyKetQuaThiCNTT.Data;

public sealed class ExamDbContext(DbContextOptions<ExamDbContext> options) : DbContext(options)
{
    public DbSet<ExamResult> ExamResults => Set<ExamResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ExamResult>()
            .Property(result => result.Score)
            .HasPrecision(4, 1);
    }
}
