using SupplierGate.Api.Models;
using SupplierGate.Api.Scoring;

namespace SupplierGate.Api.Tests;

public class ScoringServiceTests
{
    private readonly ScoringService _service = new();

    [Theory]
    [InlineData(0, 0, RiskLevel.High)]
    [InlineData(4, 40, RiskLevel.High)]
    [InlineData(5, 50, RiskLevel.Medium)]
    [InlineData(7, 70, RiskLevel.Medium)]
    [InlineData(8, 80, RiskLevel.Low)]
    [InlineData(10, 100, RiskLevel.Low)]
    public void Scores_by_number_of_controls_met(int controlCount, int expectedScore, RiskLevel expectedRiskLevel)
    {
        var controlsMet = Controls.All.Take(controlCount).Select(c => c.Id).ToList();
        Assert.Equal(controlCount, controlsMet.Count);

        Assert.Equal(new ScoringResult(expectedScore, expectedRiskLevel), _service.Score(controlsMet));
    }

    [Fact]
    public void Ignores_duplicates()
    {
        var result = _service.Score(["3.1.1", "3.1.1", "3.1.1", "3.2.1", "3.2.1"]);

        Assert.Equal(new ScoringResult(20, RiskLevel.High), result);
    }

    [Fact]
    public void Does_not_count_unknown_controls()
    {
        var result = _service.Score([.. Controls.All.Select(c => c.Id), "9.9.9"]);

        Assert.Equal(new ScoringResult(100, RiskLevel.Low), result);
    }
}
