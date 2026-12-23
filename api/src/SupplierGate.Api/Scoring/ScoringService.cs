using SupplierGate.Api.Models;

namespace SupplierGate.Api.Scoring;

public record ScoringResult(int Score, RiskLevel RiskLevel);

public class ScoringService
{
    /// <summary>
    /// Scores 0-100 by the share of known controls met, equally weighted and rounded down.
    /// Duplicate and unknown IDs do not count. This is not a DoD/SPRS score.
    /// </summary>
    public ScoringResult Score(IEnumerable<string> controlsMet)
    {
        var metCount = controlsMet.Where(Controls.IsKnown).Distinct().Count();
        var score = metCount * 100 / Controls.All.Count;

        var riskLevel = score switch
        {
            >= 80 => RiskLevel.Low,
            >= 50 => RiskLevel.Medium,
            _ => RiskLevel.High
        };

        return new ScoringResult(score, riskLevel);
    }
}
