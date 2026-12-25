namespace QuanLyKetQuaThiCNTT.Models;

public sealed class DashboardViewModel
{
    public int TotalResults { get; init; }
    public int PassedResults { get; init; }
    public int NeedsImprovement { get; init; }
    public decimal AverageScore { get; init; }
    public IReadOnlyList<string> Classes { get; init; } = [];
}
