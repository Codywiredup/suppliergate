namespace SupplierGate.Api.Models;

public class Supplier
{
    public const int NameMaxLength = 200;
    public const int ContactEmailMaxLength = 254;

    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string ContactEmail { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<Assessment> Assessments { get; set; } = [];
}
