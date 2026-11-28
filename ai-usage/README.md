# AI usage disclosure

This folder documents how AI assistance was used to build this solution, as required by the
assessment.

- [`prompt.md`](prompt.md) — the task brief that drove the work.
- [`approach.md`](approach.md) — how the work was planned, executed and verified, including what
  was AI-assisted and what was reviewed by hand.

## Summary

- **What the AI did:** scaffolded and wrote the solution (domain model, payroll engine, EF Core
  persistence, API, tests, React frontend), ran builds/tests/HTTP checks, and produced this
  documentation.
- **What the human did:** supplied the requirements, chose the stack and key business rules
  (rounding mode, taxable allowances, insurance basis and cap semantics, inactive-employee
  behaviour), reviewed the output, and approved the final result.
- **Verification:** every claim in the README about behaviour was checked against a running API
  or the test suite. Unverified items are called out explicitly in the final report and in the
  README's limitations.
