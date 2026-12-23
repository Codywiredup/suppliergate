using System.ComponentModel.DataAnnotations;
using SupplierGate.Api.Models;
using SupplierGate.Api.Scoring;

namespace SupplierGate.Api.Endpoints;

public class CreateSupplierRequest
{
    [Required, MaxLength(Supplier.NameMaxLength)]
    public string? Name { get; set; }

    [Required, EmailAddress, MaxLength(Supplier.ContactEmailMaxLength)]
    public string? ContactEmail { get; set; }
}

public class CreateAssessmentRequest : IValidatableObject
{
    // An empty list is valid: a supplier may meet no controls.
    [Required]
    public List<string?>? ControlsMet { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ControlsMet is null)
        {
            yield break;
        }

        if (ControlsMet.Any(string.IsNullOrWhiteSpace))
        {
            yield return new ValidationResult(
                "ControlsMet must not contain blank entries.", [nameof(ControlsMet)]);
        }

        var unknownIds = ControlsMet
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Select(id => id!.Trim())
            .Where(id => !Controls.IsKnown(id))
            .Distinct()
            .ToList();
        if (unknownIds.Count > 0)
        {
            yield return new ValidationResult(
                $"Unknown control IDs: {string.Join(", ", unknownIds)}.", [nameof(ControlsMet)]);
        }
    }
}

public record SupplierResponse(
    Guid Id,
    string Name,
    string ContactEmail,
    DateTime CreatedAt,
    IReadOnlyList<AssessmentResponse> Assessments)
{
    public static SupplierResponse From(Supplier supplier) => new(
        supplier.Id,
        supplier.Name,
        supplier.ContactEmail,
        supplier.CreatedAt,
        [.. supplier.Assessments.OrderBy(a => a.SubmittedAt).Select(AssessmentResponse.From)]);
}

public record AssessmentResponse(
    Guid Id,
    Guid SupplierId,
    IReadOnlyList<string> ControlsMet,
    int? Score,
    RiskLevel? RiskLevel,
    AssessmentStatus Status,
    DateTime SubmittedAt)
{
    public static AssessmentResponse From(Assessment assessment) => new(
        assessment.Id,
        assessment.SupplierId,
        assessment.ControlsMet,
        assessment.Score,
        assessment.RiskLevel,
        assessment.Status,
        assessment.SubmittedAt);
}
