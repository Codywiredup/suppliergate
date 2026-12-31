# SupplierGate

[![API CI](https://github.com/Codywiredup/suppliergate/actions/workflows/api-ci.yml/badge.svg?branch=main)](https://github.com/Codywiredup/suppliergate/actions/workflows/api-ci.yml)

SupplierGate is an API for assessing supplier security risk. Suppliers report which NIST SP 800-171 Rev 2 controls they meet, and the API returns a score from 0 to 100 and a risk level.

![SupplierGate Sprint 1 overview](docs/images/sprint1.png)

> **Note:** This is a simplified readiness score based on 10 of the 110 Rev 2 controls, equally weighted. It is not an official DoD/SPRS score.

## Features

| Endpoint | Purpose |
| --- | --- |
| `GET /health` | Health check |
| `GET /controls` | List the controls used for scoring |
| `POST /suppliers` | Create a supplier |
| `GET /suppliers/{id}` | Get a supplier and its assessments |
| `POST /suppliers/{id}/assessments` | Submit and score an assessment |

- Risk levels: Low (80 and above), Medium (50 to 79), High (below 50).
- Invalid input, including unknown control IDs, returns 400 with details.
- The database blocks deleting a supplier that has assessments.

The API has no authentication yet, so run it locally only.

## Tech stack

- C# / .NET 10 minimal API
- EF Core with SQLite
- xUnit
- GitHub Actions

See [ADR 001](docs/adr/001-architecture.md) for the architecture decision.

## Run on Windows

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), then in PowerShell:

```powershell
git clone https://github.com/Codywiredup/suppliergate.git
cd suppliergate
dotnet run --project api/src/SupplierGate.Api
```

The API runs at `http://localhost:5016` and creates its SQLite database on first run. The OpenAPI document is at `/openapi/v1.json`.

Try it from a second PowerShell window:

```powershell
$supplier = Invoke-RestMethod http://localhost:5016/suppliers -Method Post -ContentType 'application/json' -Body '{"name":"Acme","contactEmail":"security@acme.example"}'
Invoke-RestMethod "http://localhost:5016/suppliers/$($supplier.id)/assessments" -Method Post -ContentType 'application/json' -Body '{"controlsMet":["3.1.1","3.5.3"]}'
```

Run the tests from the repo root:

```powershell
dotnet test api
```

## Roadmap

Planned work, from the [open issues](https://github.com/Codywiredup/suppliergate/issues):

- **Frontend:** Angular app ([#5](https://github.com/Codywiredup/suppliergate/issues/5))
- **Azure:** Terraform ([#6](https://github.com/Codywiredup/suppliergate/issues/6)), OIDC deployment ([#7](https://github.com/Codywiredup/suppliergate/issues/7)), managed identity ([#8](https://github.com/Codywiredup/suppliergate/issues/8))
- **Security:** Entra ID sign-in ([#9](https://github.com/Codywiredup/suppliergate/issues/9)), audit log ([#10](https://github.com/Codywiredup/suppliergate/issues/10)), CI security scans ([#11](https://github.com/Codywiredup/suppliergate/issues/11))
- **Event-driven scoring:** feature flag ([#12](https://github.com/Codywiredup/suppliergate/issues/12)), Python worker ([#13](https://github.com/Codywiredup/suppliergate/issues/13)), cutover ([#14](https://github.com/Codywiredup/suppliergate/issues/14))
- **Reporting:** nightly CSV risk report ([#15](https://github.com/Codywiredup/suppliergate/issues/15))
