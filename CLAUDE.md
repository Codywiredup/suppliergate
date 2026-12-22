# SupplierGate
A supplier risk portal: suppliers submit a NIST SP 800-171 checklist and get a risk score.
## Stack
- api/: C# .NET 10 minimal API, EF Core, xUnit
- frontend/: Angular (TypeScript)
- worker/: Python Azure Function (Service Bus trigger)
- infra/: Terraform for Azure
## Rules
- Never put secrets, keys or passwords in code or config. Use managed identity and Key Vault.
- Every endpoint gets a test. Run `dotnet test` before saying work is done.
- Small changes: one ticket per branch, explain the plan before writing code.
- Validate inputs and return clear HTTP status codes (201, 400, 404).
- Least privilege for every Azure resource.