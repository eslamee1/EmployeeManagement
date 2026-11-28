# Task brief

> **Note on the source of this brief.** The assessment was supplied as a PDF attachment and as
> pasted text in the working session. The PDF could not be opened by the model (no PDF input
> support), so the pasted text was treated as the authoritative specification. The text below is a
> faithful summary of that brief, not a verbatim quotation; the original document should be
> considered the source of record.

## Objective

Build an **Employee Management & Payroll** application for the 2026 assessment using:

- .NET 8+ Web API, SQL Server, EF Core
- React + TypeScript frontend
- Swagger/OpenAPI documentation
- xUnit unit tests
- Layered architecture (Domain / Application / Infrastructure / API)

## Functional requirements

### Employees

- Full CRUD for employees.
- Seven validated fields with explicit rules (required, lengths, formats, future dates, positive
  salary with at most two decimals, status).
- Email uniqueness, case-insensitive.
- Pagination, name search, and department/status filtering.
- RFC 7807 Problem Details for all errors, with global exception handling.
- Unit tests that require no database or network.

### Payroll

- Configurable **progressive marginal** income tax brackets.
- Configurable **social insurance** rate with an optional monthly cap.
- Configurable **allowances** and **other deductions**.
- Monthly payslip endpoint: `GET /api/employees/{id}/payslip?month=2026-03`.
- An explicit, documented **rounding rule**.
- Defined behaviour for **inactive employees** and other edge cases.

## Frontend requirements

- Must call the real API — no mocked data and no hard-coded payroll math.
- Loading, empty and error states.
- A professional HR dashboard (employee directory + payslip view).

## Deliverables

- Source code in a Git repository with a meaningful, multi-commit history.
- `README.md` covering architecture, setup, assumptions and limitations.
- An `ai-usage/` folder documenting the prompt, transcript limitations, AI-assisted parts, and
  skills/tools used.
- `.env.example` and no committed secrets.
- Do **not** push the repository.

## Reporting requirements

The final report must distinguish:

1. **Implemented and verified** (build/test/runtime evidence),
2. **Implemented but not fully verified**, and
3. **Not implemented**.

Never claim that a test passed if it was not actually run.
