# Approach, AI-assisted work and tooling

## Transcript

The exported OpenCode sessions are attached as [`transcript.md`](transcript.md). It contains the
full user prompt, assistant replies, reasoning, tool calls and tool outputs for both the initial
build session and the continued session (including follow-up questions and the independent
review). No share link was created for these sessions, so the export itself is the transcript.

The summary below is provided for orientation only; the transcript is the source of record for
what was actually generated and executed. Every behavioural claim in the main README was
re-verified against the final code and a running instance; anything not verified is labelled as
such.

## How the work was planned

1. **Read the brief and fix the rules that the brief left open.** Before writing code, the open
   business decisions were pinned down explicitly so the implementation and the tests could not
   drift apart:
   - rounding = 2 decimals, `MidpointRounding.AwayFromZero`, applied once per component;
   - net = rounded gross − rounded tax − rounded insurance − rounded deductions (exact
     reconciliation);
   - allowances are taxable → taxable income = gross;
   - insurance basis = base salary; the cap is reached only when the contribution is **strictly**
     greater than the cap;
   - inactive employees cannot receive a payslip → `409 Conflict`;
   - email is normalised (trim + lowercase) and unique via both a service check and a DB index.
2. **Design the layers so the payroll engine has no infrastructure dependencies.** The calculator
   is a pure static function over `(employee, month, configuration)`, which is what makes the
   "tests without a database or network" requirement natural rather than forced.
3. **Build inside-out:** Domain → Application → Infrastructure → API → tests → frontend.
4. **Verify at each layer:** compile, unit tests, then live HTTP checks, then browser-driven checks.

## What was AI-assisted

| Area | AI involvement |
|---|---|
| Domain model and value objects | Written by the AI from the agreed rules |
| Payroll calculator + configuration validation | Written by the AI; rules and rounding chosen/reviewed by the human |
| EF Core model, repository, seeder, migration | Written and applied by the AI |
| API controllers, middleware, Swagger, CORS | Written by the AI |
| Unit test suite (122 tests) | Written by the AI and executed with `dotnet test` |
| React frontend (types, API client, pages, components, CSS) | Written by the AI |
| README and this disclosure | Written by the AI |
| Business-rule decisions | Human |
| Review and acceptance | Human |

## Bugs found and fixed during verification

Verification was not a formality; it caught real defects that were then fixed and re-checked:

1. **Problem Details lost the `errors` map.** The exception middleware built a
   `ValidationProblemDetails` but serialised it through the base `ProblemDetails` type, dropping
   the field errors. Fixed by serialising the concrete type and forcing
   `application/problem+json`.
2. **Client-side field errors were keyed inconsistently.** The form stored validation messages
   under camelCase keys but read them under lowercase keys, so only some fields highlighted. Fixed
   by normalising keys, and by clearing the matching key on edit.
3. **Duplicate email returned the wrong status.** It was modelled as a validation error (`400`);
   it is a state conflict, so it was changed to `409 Conflict` while still carrying an `errors`
   entry so the UI can highlight the email field.
4. **Test harness quoting.** PowerShell mangled JSON in `curl` bodies; requests were moved to
   `--data-binary "@file.json"` for reliable payloads.
5. **Model-binding errors used the wrong media type.** A malformed JSON body produced a valid
   RFC 7807 payload but `application/json` unless the caller sent `Accept: application/problem+json`.
   Fixed by setting `ContentType` explicitly on the `BadRequestObjectResult`.
6. **AI transcript was missing.** The brief requires the full prompt or chat session in `/ai-usage`;
   the exported OpenCode sessions are now committed as `transcript.md`.
7. **Client validation was weaker than server validation.** Job title/department length and the
   salary upper bound were not checked in the form; they now mirror the API rules.

## Tools and skills used

- **Agent environment:** OpenCode coding agent.
- **Shell:** PowerShell on Windows.
- **Backend:** .NET SDK 10.0.404, EF Core 10, `dotnet build` / `dotnet test` / `dotnet ef`,
  Swashbuckle 10.
- **Frontend:** Node 22, npm, Vite 8, React 19, TypeScript 7, `oxlint`.
- **Runtime verification:** `curl.exe` against the live API; headless Chrome and a Playwright
  smoke script for the UI flows (payslip generation, inactive-employee error, client and server
  validation, create/delete).
- **Skills:** no specialised OpenCode skill was loaded for this task; the built-in file, shell and
  browser-driven verification tools were sufficient. (A `graphify` knowledge graph is not present
  in this repository, so it was not used.)

## Final verification performed

- `dotnet build` — succeeded, 0 warnings, 0 errors.
- `dotnet test` — 122 passed, 0 failed.
- `npm run build` — TypeScript type-check and production bundle succeeded.
- `npm run lint` — no errors (two advisory `set-state-in-effect` warnings in data-loading effects).
- Live API — health, list/search/filter/pagination, departments, payslip, validation `400`,
  duplicate-email `409`, inactive `409`, invalid month `400`, and full CRUD
  `201 → 200 → 204 → 404` all verified.
- Browser — employee list renders live data; payslip totals match the API; inactive and duplicate
  errors render correctly; create and delete flows complete end to end.
- Independent review — builds, tests, lint and live API probes were re-run against the final code;
  the assessment PDF was extracted with `pdftotext` and checked against the pasted brief. The
  browser flows were verified in the original session and were not repeated during that review.
