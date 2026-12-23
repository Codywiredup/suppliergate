namespace SupplierGate.Api.Models;

public class Assessment
{
    public Guid Id { get; set; }
    public Guid SupplierId { get; set; }

    /// <summary>NIST SP 800-171 Rev 2 control IDs, e.g. "3.1.1".</summary>
    public List<string> ControlsMet { get; set; } = [];

    /// <summary>Null until the assessment has been scored.</summary>
    public int? Score { get; set; }

    /// <summary>Null until the assessment has been scored.</summary>
    public RiskLevel? RiskLevel { get; set; }

    public AssessmentStatus Status { get; set; }
    public DateTime SubmittedAt { get; set; }
}

public enum AssessmentStatus
{
    Submitted,
    Scored
}

public enum RiskLevel
{
    Low,
    Medium,
    High
}
