using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using SupplierGate.Api.Data;
using SupplierGate.Api.Models;
using SupplierGate.Api.Scoring;

namespace SupplierGate.Api.Endpoints;

public static class SupplierEndpoints
{
    public static void MapSupplierEndpoints(this IEndpointRouteBuilder app)
    {
        var suppliers = app.MapGroup("/suppliers");

        // Request bodies are validated before the handlers run (see AddValidation in Program.cs).
        suppliers.MapPost("/", CreateSupplier).ProducesValidationProblem();
        suppliers.MapGet("/{id:guid}", GetSupplier);
        suppliers.MapPost("/{id:guid}/assessments", CreateAssessment).ProducesValidationProblem();
    }

    private static async Task<Created<SupplierResponse>> CreateSupplier(
        CreateSupplierRequest request, AppDbContext db, CancellationToken cancellationToken)
    {
        var supplier = new Supplier
        {
            Id = Guid.NewGuid(),
            Name = request.Name!.Trim(),
            ContactEmail = request.ContactEmail!.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        db.Suppliers.Add(supplier);
        await db.SaveChangesAsync(cancellationToken);

        return TypedResults.Created($"/suppliers/{supplier.Id}", SupplierResponse.From(supplier));
    }

    private static async Task<Results<Ok<SupplierResponse>, NotFound>> GetSupplier(
        Guid id, AppDbContext db, CancellationToken cancellationToken)
    {
        var supplier = await db.Suppliers
            .AsNoTracking()
            .Include(s => s.Assessments)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        return supplier is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(SupplierResponse.From(supplier));
    }

    private static async Task<Results<Created<AssessmentResponse>, NotFound>> CreateAssessment(
        Guid id,
        CreateAssessmentRequest request,
        AppDbContext db,
        ScoringService scoring,
        CancellationToken cancellationToken)
    {
        if (!await db.Suppliers.AnyAsync(s => s.Id == id, cancellationToken))
        {
            return TypedResults.NotFound();
        }

        List<string> controlsMet = [.. request.ControlsMet!.Select(c => c!.Trim()).Distinct()];
        var (score, riskLevel) = scoring.Score(controlsMet);

        var assessment = new Assessment
        {
            Id = Guid.NewGuid(),
            SupplierId = id,
            ControlsMet = controlsMet,
            Score = score,
            RiskLevel = riskLevel,
            Status = AssessmentStatus.Scored,
            SubmittedAt = DateTime.UtcNow
        };

        db.Assessments.Add(assessment);
        await db.SaveChangesAsync(cancellationToken);

        // There is no single-assessment endpoint; the supplier resource includes its assessments.
        return TypedResults.Created($"/suppliers/{id}", AssessmentResponse.From(assessment));
    }
}
