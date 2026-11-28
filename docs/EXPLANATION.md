# شرح تفصيلي للمشروع | Detailed Project Explanation

هذا الملف يشرح **كل نقطة تم تنفيذها** في مشروع Employee Management & Payroll باللغتين العربية والإنجليزية. الهدف منه ليس سرد الميزات فقط، بل توضيح: **كيف** تم التنفيذ، و**لماذا** اخترنا هذا الشكل، و**كيف كان الوضع قبل** استخدام التقنية، و**ماذا تغيّر بعدها**، وما **المشكلات** التي تم حلها، وما **البدائل** الممكنة ومتى تكون مناسبة.

This document explains **every implemented point** in the Employee Management & Payroll project in Arabic and English. It covers: **how** it was implemented, **why** it was chosen, what existed **before** the technology/pattern, what changed **after**, which **problems** it solves, which **features** it adds, and how it compares with **alternatives**.

---

## Table of Contents | جدول المحتويات

1. [Assessment scope and delivery](#1-assessment-scope-and-delivery--نطاق-التسليم)
2. [Backend architecture](#2-backend-architecture--معمارية-الـ-backend)
3. [Domain, Application, Infrastructure, API layers](#3-layer-responsibilities--مسؤوليات-الطبقات)
4. [Dependency Injection](#4-dependency-injection--حقن-الاعتماديات)
5. [Employee CRUD and business rules](#5-employee-crud-and-business-rules--إدارة-الموظفين-وقواعد-العمل)
6. [Validation strategy](#6-validation-strategy--استراتيجية-التحقق)
7. [Payroll calculation](#7-payroll-calculation--حساب-الراتب)
8. [Money, rounding, and reconciliation](#8-money-rounding-and-reconciliation--المال-والتقريب-والتطابق)
9. [Authentication and authorization](#9-authentication-and-authorization--المصادقة-والتفويض)
10. [Error handling and RFC 7807](#10-error-handling-and-rfc-7807--معالجة-الأخطاء)
11. [Structured logging](#11-structured-logging--السجلات-المنظمة)
12. [Health check](#12-health-check--فحص-الصحة)
13. [Database, EF Core, migrations, seed](#13-database-ef-core-migrations-seed--قاعدة-البيانات)
14. [Docker and Docker Compose](#14-docker-and-docker-compose--دوكر)
15. [CI pipeline](#15-ci-pipeline--خط-ci)
16. [Frontend: design, start, build, implementation](#16-frontend-step-by-step--الواجهة-الأمامية-خطوة-بخطوة)
17. [Testing strategy](#17-testing-strategy--استراتيجية-الاختبارات)
18. [Security and secrets](#18-security-and-secrets--الأمان-والأسرار)
19. [Assumptions, limitations, and future work](#19-assumptions-limitations-future-work--الافتراضات-والحدود)

---

## 1. Assessment Scope and Delivery | نطاق التسليم

### AR
**ما المطلوب؟** بناء نظام إدارة موظفين ورواتب شهري: Backend بـ .NET 8+ Web API وSQL Server وEF Core، وFrontend بـ React + TypeScript، مع CRUD، قواعد تحقق، Pagination/Search/Filter، Payslip، Swagger، اختبارات xUnit، README، وملف AI usage، وبدون أسرار، وتاريخ Git واضح.

**ما الذي تم تسليمه؟** تم تنفيذ المطلوب الأساسي بالكامل، ثم تمت إضافة المتطلبات الإضافية: تحقق أقوى، JWT مع دورين HR/Employee وتفويض من جهة الخادم، Docker/Docker Compose، CI GitHub Actions، Structured Logging، Health Check، وإزالة تعليقات الكود، وملفات توثيق ثنائية اللغة.

**كيف نثبت ذلك؟** يوجد حل .NET متعدد المشاريع، مشروع React/Vite، اختبارات Unit، Swagger، `docker-compose.yml`، workflow CI، وملفات `README.md` و`docs/EXPLANATION.md` و`docs/Q_AND_A.md`.

### EN
**What was required?** Build an employee management and monthly payroll system: .NET 8+ Web API, SQL Server, EF Core, React + TypeScript, CRUD, validation rules, pagination/search/filter, payslip generation, Swagger, xUnit tests, README, AI usage disclosure, no secrets, and meaningful Git history.

**What was delivered?** The core assessment was implemented completely, then extended with the requested additions: stronger validation, JWT with HR/Employee roles and server-side authorization, Docker/Docker Compose, GitHub Actions CI, structured logging, a health check, code-comment removal, and bilingual documentation files.

**Evidence:** multi-project .NET solution, React/Vite frontend, unit tests, Swagger, `docker-compose.yml`, CI workflow, and `README.md` + `docs/EXPLANATION.md` + `docs/Q_AND_A.md`.

| Before | After |
|---|---|
| Assessment requirements existed as a PDF/spec. | A working repository implements the spec, exposes APIs/UI, and includes tests/docs/CI. |
| قبل: المتطلبات كانت في ملف التقييم فقط. | بعد: أصبح هناك مستودع يعمل وينفذ المتطلبات مع اختبارات وتوثيق وCI. |

---

## 2. Backend Architecture | معمارية الـ Backend

### AR
المشروع يستخدم **Layered Architecture** بشكل عملي قريب من **Clean Architecture / Onion Architecture**، مع فصل واضح بين Domain وApplication وInfrastructure وAPI. هذا ليس "Microservices" وليس "Feature Modules فقط"، لأنه تقييم حجمه مناسب لحل واحد واضح الطبقات.

**لماذا لم نستخدم N-Tier التقليدي القديم؟** N-Tier التقليدي غالبًا يجعل طبقة Business تعتمد على Data Access بشكل مباشر، ويصعب اختبار المنطق بدون قاعدة بيانات. هنا جعلنا Domain مستقلاً، وجعلنا Application تعتمد على abstractions، وInfrastructure تنفذ هذه abstractions.

**لماذا لم نستخدم Clean Architecture بشكل متطرف؟** لأن الإفراط في عدد المشاريع/الواجهات/الـ Mediator/الـ CQRS قد يكون over-engineering لتقييم بهذا الحجم. اخترنا حلاً متوسطًا: نظيف وقابل للاختبار، لكن بدون تعقيد غير ضروري.

**لماذا ليست Microservices؟** Microservices تضيف شبكة، نشر، مراقبة، عقود، وتناسق بيانات موزع. المشكلة هنا عبارة عن نطاق واحد (موظفين + رواتب) ولا يوجد مبرر تشغيلي لهذا التقسيم.

### EN
The backend uses a practical **layered architecture** close to **Clean/Onion Architecture**, with clear separation between Domain, Application, Infrastructure, and API. It is not microservices and not a pure feature-module system, because the assessment scope fits a single well-structured solution.

**Why not old-style N-Tier?** Traditional N-Tier often couples business logic to data access and makes pure unit testing harder. Here Domain is independent, Application depends on abstractions, and Infrastructure implements them.

**Why not extreme Clean Architecture?** Too many projects/interfaces/mediators/CQRS pipelines would be over-engineering for this size. The chosen design is clean and testable without unnecessary ceremony.

**Why not microservices?** Microservices add network boundaries, deployment complexity, observability, contracts, and distributed consistency. The domain here is one bounded scope: employees and payroll.

### Comparison | مقارنة

| Architecture | Before/Without it | After/With chosen approach | When to use | Why not primary here |
|---|---|---|---|---|
| N-Tier | Business logic often tied to DB/framework. | Domain rules are isolated and testable. | Small CRUD apps with low test/isolation needs. | Harder to keep payroll pure and testable. |
| Clean/Onion | No dependency rule by default. | Dependencies point inward; infra implements contracts. | Business rules matter and should be framework-independent. | We used it pragmatically, not dogmatically. |
| Hexagonal | Ports/adapters not explicit. | Repository/token/user store act like ports/adapters. | Many external adapters or replaceable integrations. | Full hexagonal naming would add ceremony. |
| Vertical Slice/Feature Modules | Layers may scatter one feature. | Could group employee/payroll/auth by feature. | Large apps where feature cohesion matters more. | Small scope; layer clarity is enough. |
| Microservices | Single deployable unit. | Still single deployable unit. | Independent scaling/teams/domains. | Too much operational cost for this assessment. |

### Dependency direction

```text
API ───────► Application ───────► Domain
 │                ▲
 └──► Infrastructure ────────────┘
```

**Rule:** Domain has no EF/Core ASP.NET dependencies. Application knows interfaces and DTOs/use cases. Infrastructure knows EF Core, SQL Server, JWT generation, DB-backed users, health checks. API knows HTTP, auth middleware, Swagger, Serilog, DI composition.

---

## 3. Layer Responsibilities | مسؤوليات الطبقات

### Domain
**AR:** يحتوي على الكيانات والقيم والقواعد الأساسية والاستثناءات والعقود. مثال: `Employee`, `Money`, `PayrollMonth`, `TaxBracket`, `PayrollConfiguration`, `UserRole`, `IEmployeeRepository`, `IClock`, `IUserStore`.

**EN:** Contains entities, value objects, core rules, exceptions, and contracts. It does not know HTTP, EF Core, JWT libraries, or React.

**Problem solved:** prevents business rules from leaking into controllers or SQL code.

### Application
**AR:** ينفذ حالات الاستخدام: إنشاء/تحديث/حذف/قراءة موظف، توليد Payslip، تسجيل الدخول. يحتوي على `EmployeeValidator`, `PayrollCalculator`, `AuthService`, DTOs.

**EN:** Implements use cases and orchestrates domain contracts. `PayrollCalculator` is pure; services coordinate repositories, clocks, validators, and token generators.

**Problem solved:** keeps controllers thin and makes rules unit-testable.

### Infrastructure
**AR:** تفاصيل تقنية: EF Core DbContext، Fluent configuration، migrations، repository، seeding، SystemClock، JWT generator، configured user store، database health check.

**EN:** Technical details and adapters. It can be replaced or changed without rewriting domain rules.

### API
**AR:** Controllers، Middleware، Swagger، CORS، Serilog، JWT auth wiring، health endpoint، Program.cs composition root.

**EN:** HTTP boundary only. It translates requests/responses, applies auth attributes, and maps exceptions to Problem Details.

| Before | After |
|---|---|
| Logic could be placed in controllers or data access. | Each concern has a home: HTTP in API, use case in Application, rule in Domain, tech in Infrastructure. |
| قبل: من السهل وضع كل شيء في Controller. | بعد: كل مسؤولية لها مكان واضح. |

---

## 4. Dependency Injection | حقن الاعتماديات

### AR
**ما هو DI؟** بدل أن ينشئ الكلاس اعتماداته بنفسه (`new SqlRepository()`)، يعلن عن ما يحتاجه في Constructor، والحاوية (DI container) توفره.

**كيف تم تنفيذه؟**
- `Application.DependencyInjection.AddApplication()` يسجل `EmployeeValidator`, `EmployeeService`, `PayrollService`, `AuthService`.
- `Infrastructure.DependencyInjection.AddInfrastructure()` يسجل `DbContext`, `IEmployeeRepository`, `IClock`, `IUserStore`, `ITokenGenerator`, `AuthOptions`.
- `Program.cs` يسجل Swagger, CORS, Serilog, JWT, Authorization, HealthChecks, Payroll config.

**لماذا؟** يسهل الاختبار، ويقلل الاقتران، ويسمح باستبدال التنفيذ. مثال: الاختبارات تستخدم `FakeEmployeeRepository` و`FixedClock` و`FakeUserStore` بدون قاعدة بيانات.

**قبل DI:** الكود ينشئ dependencies داخليًا، فيصعب استبدالها بالاختبار أو تغيير التنفيذ.

**بعد DI:** يمكن تمرير fake/mock/configured implementation بسهولة.

### EN
**What is DI?** Instead of creating dependencies inside classes, classes declare constructor dependencies and the container provides them.

**How implemented:** Application and Infrastructure have extension methods; `Program.cs` composes everything.

**Why:** testability, loose coupling, replaceability, lifecycle control.

### Alternatives | بدائل

| Option | Pros | Cons | Decision |
|---|---|---|---|
| Manual `new` everywhere | Simple at first. | Hard to test/replace; hidden coupling. | Rejected. |
| Built-in .NET DI | Native, sufficient, simple. | No advanced interception by default. | **Chosen**. |
| Autofac | Modules, advanced features. | Extra dependency for little gain here. | Not needed. |
| Simple Injector / other containers | Strong conventions in some cases. | Not necessary; adds learning/runtime dependency. | Not needed. |

### Lifetime choices
- `Scoped`: DbContext, repositories, services — one per HTTP request.
- `Singleton`: clock, JWT generator, configured user store, auth options, payroll config provider — stateless/config-based/shared safely.
- `Transient` was not needed because services have no costly per-use state and scoped fits request workflows.

---

## 5. Employee CRUD and Business Rules | إدارة الموظفين وقواعد العمل

### AR
تم تنفيذ CRUD كامل للموظف: قائمة مع Pagination/Search/Filter، تفاصيل، إنشاء، تحديث، حذف. البيانات تُخزن في SQL Server عبر EF Core. الحذف Hard Delete كما هو مذكور في الافتراضات.

**المشكلة قبل النظام:** إدارة الموظفين يدويًا أو في جداول غير منظمة تسبب أخطاء، تكرار بريد إلكتروني، صعوبة بحث، وعدم وجود API موحد.

**بعد التنفيذ:** يوجد API موحد، تحقق، تخزين منظم، واستجابات واضحة.

### EN
Full employee CRUD is implemented: paginated/search/filter list, details, create, update, delete. Data is stored in SQL Server through EF Core. Delete is a hard delete, as stated in assumptions.

### API behavior
- `GET /api/employees` supports `pageNumber`, `pageSize`, `search`, `department`, `status`.
- `search` is case-insensitive contains on full name; SQL Server default collation is relied on and documented.
- `pageSize` capped at 100 to avoid expensive queries.
- Email is normalized by trim + lowercase and must be unique.
- Duplicate email gives `409 Conflict` with `errors.email`.
- Missing employee gives `404 ProblemDetails`.

### Before/After

| Concern | Before | After |
|---|---|---|
| Duplicate emails | Possible in manual systems. | App check + DB unique index `UX_Employees_Email`. |
| Large list | Returning everything is slow. | Pagination + filters. |
| UI/backend mismatch | Client could assume rules. | Server validates and returns field errors. |

---

## 6. Validation Strategy | استراتيجية التحقق

### AR
التحقق يتم في طبقات:

1. **Client-side validation (React):** لتحسين التجربة ومنع إرسال طلبات واضحة الخطأ.
2. **Server-side validation (EmployeeValidator/AuthService):** المصدر الحقيقي للحكم. لا يمكن الوثوق بالواجهة.
3. **Database constraints:** unique index للبريد الإلكتروني يمنع race condition.
4. **Configuration validation:** Payroll/Auth config يتم فحصها عند البدء.

**لماذا ليس Client-side فقط؟** لأن أي مستخدم يمكنه إرسال طلب مباشرة إلى API عبر Postman/curl.

**لماذا ليس DB فقط؟** لأن DB تعطي أخطاء تقنية وليست رسائل حقل واضحة ومناسبة للمستخدم.

### EN
Validation is layered: client for UX, server for authority, DB for integrity/race conditions, startup config validation for safe deployment.

### Current rules

| Field | Rule | Why |
|---|---|---|
| Full name | Required, 3-100 chars, at least two words, letters/hyphen/apostrophe, single spaces | Rejects initials/garbage while allowing real names. |
| Email | Required, max 254, valid format, no consecutive dots, normalized lowercase | Prevents duplicates and malformed addresses. |
| Job title | Required, 2-100, limited punctuation | Allows realistic titles like `C# Engineer / Team Lead`. |
| Department | Required, 2-100, letters/spaces/limited punctuation | Avoids random symbols. |
| Hire date | Required, >= 1900-01-01, <= server today | Prevents impossible/future dates. |
| Base monthly salary | > 0, <= 1,000,000,000, max 2 decimals | Valid money input and prevents overflow/noise. |
| Status | Active or Inactive enum | Avoids invalid states. |

### Alternatives
- **DataAnnotations only:** easy, but limited for cross-field/richer rules and keeps validation close to DTOs. Rejected as primary.
- **FluentValidation:** good library; acceptable alternative. Not added to avoid extra dependency since custom validator is clear and testable.
- **DB constraints only:** insufficient UX and incomplete business rules.

---

## 7. Payroll Calculation | حساب الراتب

### AR
محرك الرواتب تم تنفيذه كدالة نقية `PayrollCalculator.Calculate(employee, month, config)`. تأخذ بيانات واضحة وتعيد Payslip كامل بالبندات. لا تقرأ DB ولا HTTP ولا تعتمد على الوقت.

**المعادلات:**
- `Gross = BaseSalary + Sum(Allowances)`
- `TaxableIncome = Gross` (افتراض موثق)
- `IncomeTax = Sum of marginal bracket taxes`
- `Insurance = min(BaseSalary * Rate, Cap?)`
- `Net = Gross - Tax - Insurance - OtherDeductions`

**لماذا Pure Function؟** لأنها أسهل جزء للاختبار، وأقل عرضة للأخطاء الجانبية، ويمكن إعادة استخدامها.

**قبل:** لو كان الحساب داخل Controller أو SQL أو UI سيكون صعب الاختبار والتدقيق.

**بعد:** يمكن اختبار كل حالة حدية مباشرة.

### EN
Payroll is a pure static calculation. `PayrollService` loads employee, parses month, rejects inactive employees, then delegates to `PayrollCalculator`.

### Tax brackets
Brackets are half-open `[from, to)`. Each rate applies only to the slice inside that bracket. Crossing into a higher bracket does not retroactively tax lower income.

### Insurance
Insurance basis is base salary, not gross. Cap is reached only when uncapped contribution is strictly greater than cap. Equality means cap not reached.

### Config-driven
Allowances, deductions, brackets, insurance rate/cap come from config. Startup validation fails fast on invalid config.

### Alternatives
| Option | Pros | Cons |
|---|---|---|
| Hard-coded payroll rules | Fast to write. | Any policy change needs code change/redeploy. |
| Config-driven calculator | Flexible, auditable, testable. | Needs validation. **Chosen**. |
| Rule engine / script engine | Very flexible. | Overkill and risky for payroll correctness. |
| DB stored procedures | Centralized in DB. | Harder to unit test and version with app logic. |

---

## 8. Money, Rounding, and Reconciliation | المال والتقريب والتطابق

### AR
تم استخدام `decimal` لكل المبالغ، وليس `double` أو `float` لأن الأنواع العائمة الثنائية تسبب أخطاء تقريب في المال.

**سياسة التقريب:** كل مكوّن مالي يُقرّب مرة واحدة إلى خانتين عشريتين باستخدام `MidpointRounding.AwayFromZero`. ثم يُحسب Net من القيم المقرّبة.

**لماذا؟** حتى يطابق payslip ما يراه المستخدم: `Gross - Tax - Insurance - Deductions == Net` بدون فرق مخفي.

### EN
All money uses `decimal`. Each component is rounded once to 2 decimals with `MidpointRounding.AwayFromZero`. Net is computed from rounded components so the payslip reconciles exactly.

| Before | After |
|---|---|
| Floating point may produce 0.1+0.2 issues. | Decimal keeps financial precision. |
| Rounding at random points causes mismatched totals. | One policy, exact reconciliation. |

### Alternatives
- `double`: fast but unsuitable for money.
- Minor units (`long cents`): good in some systems; decimal is clear and sufficient here.
- Banker's rounding: valid in some domains, but commercial/assessment expectation here is away-from-zero.

---

## 9. Authentication and Authorization | المصادقة والتفويض

### AR
**المشكلة قبل الإضافة:** الـ API كان مفتوحًا، وأي شخص يمكنه قراءة/تعديل/حذف بيانات الموظفين أو رؤية payslips.

**الحل:** JWT Bearer Authentication + Role-based Authorization.

**الأدوار:**
- `HR`: كل عمليات الموظفين + أي payslip.
- `Employee`: فقط payslip الخاص به.

**كيف تم التنفيذ؟**
- `POST /api/auth/login` يتحقق من username/password.
- كلمة المرور لا تُخزن كنص واضح؛ يتم تخزين hash + salt باستخدام PBKDF2.
- عند النجاح يتم إنشاء JWT يحتوي `sub`, `role`, `employeeId`, `jti`, `iss`, `aud`, `exp`.
- `[Authorize]` و`[Authorize(Roles="HR")]` على Controllers/actions.
- Payslip endpoint فيه تحقق ملكية: إذا المستخدم ليس HR، يجب أن يكون `employeeId` في التوكن مساويًا للـ id المطلوب.

**لماذا server-side authorization مهم؟** لأن إخفاء الزر في React ليس أمانًا. يمكن لأي شخص استدعاء API مباشرة.

### EN
**Before:** open API. **After:** JWT auth and server-side role/ownership authorization.

HR can manage employees and view any payslip. Employee can only view their own payslip. The React UI hides unauthorized screens, but the API enforces the rule.

### Why JWT here
| Option | Pros | Cons | Decision |
|---|---|---|---|
| No auth | Simple. | Not acceptable for requested requirement. | Rejected. |
| Session cookies | Good for browser apps, CSRF model mature. | Needs cookie/CSRF setup; API-first demo simpler with bearer. | Good alternative. |
| JWT Bearer | Stateless, easy for Swagger/API clients/SPAs. | Token revocation/rotation needs care. | **Chosen**. |
| OAuth2/OIDC provider | Production-grade identity. | Heavy for assessment scope. | Future/production option. |

### Security details
- Password hashing: PBKDF2-SHA256, random 16-byte salt, 100,000 iterations, 32-byte hash.
- Auth key must be >= 32 chars; startup fails fast.
- 401/403 returned as Problem Details through `ProblemStatusMiddleware`.
- Login failures logged as warnings without logging passwords.
- Demo users are seeded into the database for development convenience; production should use a secure identity/user-management flow.

---

## 10. Error Handling and RFC 7807 | معالجة الأخطاء

### AR
كل الأخطاء تُرجع بصيغة موحدة `application/problem+json` (RFC 7807) مع `traceId`.

**لماذا؟** حتى يعرف العميل شكل الخطأ دائمًا، ويستطيع عرض رسالة مناسبة، وربط الخطأ بالسجلات عبر traceId.

**كيف؟**
- `ExceptionHandlingMiddleware` يلتقط الاستثناءات ويحولها إلى ProblemDetails.
- `ProblemStatusMiddleware` يحول 401/403 القادمة من إطار المصادقة إلى ProblemDetails.
- `ApiBehaviorOptions.InvalidModelStateResponseFactory` يوحد أخطاء model binding.

**قبل:** بعض الأخطاء قد تكون نصًا عاديًا أو HTML أو أشكال مختلفة.

**بعد:** شكل واحد ثابت للـ validation, unauthorized, forbidden, not found, conflict, server error.

### EN
All errors use RFC 7807 Problem Details with `traceId`. This includes validation, bad credentials, unauthorized, forbidden, not found, conflict, DB conflicts, invalid payroll config, and unexpected errors.

### Alternatives
- Custom ad-hoc error objects: flexible but inconsistent.
- Plain strings: bad for clients and automation.
- RFC 7807: standard, interoperable. **Chosen**.

---

## 11. Structured Logging | السجلات المنظمة

### AR
تم استخدام Serilog لعمل Structured Logging إلى Console.

**قبل:** `Console.WriteLine` أو logs نصية غير منظمة يصعب البحث فيها وتحليلها.

**بعد:** كل log يحتوي خصائص مسماة مثل `EmployeeId`, `Username`, `Role`, `Department`, `UserId`, `ClientIp`, `StatusCode`, `Elapsed`.

**لماذا Structured Logging؟** لأنه يسمح بالبحث والفلترة والتنبيه في أنظمة المراقبة (Seq, ELK, Application Insights, Datadog...). بدل البحث داخل نص حر، يمكن الاستعلام عن `Role = "HR"` أو `EmployeeId = 8`.

**ماذا سجلنا؟** طلبات HTTP، نجاح/فشل تسجيل الدخول، إنشاء/تحديث/حذف موظف، رفض صلاحية payslip، أخطاء غير متوقعة.

**ماذا لم نسجل؟** كلمات المرور، مفاتيح JWT، connection strings، أو أسرار.

### EN
Serilog provides structured console logs. Request logging enriches logs with `UserId` and `ClientIp`. Services log named properties. Passwords and secrets are never logged.

### Alternatives
| Option | Pros | Cons |
|---|---|---|
| `Console.WriteLine` | trivial | unstructured, no levels/enrichment/correlation. |
| Built-in ILogger only | built-in | works, but Serilog gives richer sinks/enrichment/config. |
| Serilog | structured, popular, easy sinks | extra package. **Chosen**. |
| NLog/log4net | capable | Serilog fits .NET structured logging well. |

---

## 12. Health Check | فحص الصحة

### AR
تم إضافة endpoint `/health` وفحص قاعدة البيانات `DatabaseHealthCheck`.

**قبل:** لا توجد طريقة بسيطة لمعرفة هل API شغال وقادر على الاتصال بقاعدة البيانات.

**بعد:** يمكن لـ Docker، load balancer، Kubernetes، أو CI smoke checks سؤال `/health`.

**ماذا يفحص؟** الاتصال بقاعدة البيانات عبر `CanConnectAsync`. إذا فشل الاتصال، يرجع Unhealthy.

### EN
`/health` is anonymous and checks DB connectivity. Docker uses it as container healthcheck. It is useful for liveness/readiness probes and deployment automation.

### Alternatives
- No health endpoint: simple but opaque.
- Liveness only: knows process is up, not DB.
- Liveness + readiness/dependency checks: better. **Chosen simple form** with DB check; can be split into `/health/live` and `/health/ready` in production.

---

## 13. Database, EF Core, Migrations, Seed | قاعدة البيانات

### AR
استخدمنا SQL Server مع EF Core. تم تعريف schema عبر Fluent API في `EmployeeConfiguration`، وإضافة Unique Index على Email بعد normalize، وCheck constraint للحالة والراتب.

**قبل EF Core:** كتابة SQL يدويًا لكل شيء، mapping يدوي، وصعوبة تتبع schema changes.

**بعد EF Core:** model واضح، migrations تتبع التغييرات، LINQ للاستعلامات، وconfiguration مركزية.

**Seed:** عند قاعدة بيانات فارغة وفي بيئة development/auto-seed، يتم إدخال 14 موظفًا (2 inactive) لتسهيل التجربة.

### EN
SQL Server + EF Core. Fluent configuration defines lengths, precision, unique email index, and check constraints. Migrations track schema. Seeder inserts sample employees only when empty and seeding is enabled.

### Alternatives
| Option | Pros | Cons |
|---|---|---|
| ADO.NET raw SQL | Full control, fast. | More boilerplate, manual mapping/migrations discipline. |
| Dapper | Lightweight, great for queries. | You still manage schema/migrations and writes manually. |
| EF Core | Productivity, migrations, tracking, LINQ. | Need to understand generated SQL/perf. **Chosen**. |
| NoSQL | Flexible schema. | Relational constraints/joins/reporting are natural here. |

---

## 14. Docker and Docker Compose | دوكر

### AR
**المشكلة قبل Docker:** تشغيل المشروع يحتاج .NET SDK، Node، SQL Server محلي، إعداد env، وربما اختلافات بين الأجهزة.

**بعد Docker:** أمر واحد `docker compose up --build` يشغل SQL Server + API + Frontend.

**كيف تم التنفيذ؟**
- `Dockerfile` للجذر: multi-stage build. مرحلة SDK تبني وتنشر API، مرحلة ASP.NET runtime تشغل الناتج فقط. المستخدم غير root، يوجد HEALTHCHECK.
- `frontend/Dockerfile`: يبني React بـ Node ثم ينسخ `dist` إلى nginx.
- `frontend/nginx.conf`: يخدم SPA، ويعمل proxy لـ `/api` و`/health` إلى خدمة `api` داخل شبكة compose.
- `docker-compose.yml`: يعرف ثلاث خدمات `sqlserver`, `api`, `frontend`، مع volumes، ports، env vars، وdepends_on healthcheck.

**لماذا multi-stage build؟** لتقليل حجم الصورة النهائية وعدم حمل SDK داخل runtime.

**لماذا nginx للـ frontend؟** لأنه خادم static خفيف ومناسب لملفات build، وأسهل من تشغيل Vite dev server في الإنتاج.

### EN
Docker packages runtime dependencies. Compose orchestrates SQL Server, API, and frontend. The API image is multi-stage and non-root; frontend is built then served by nginx; nginx proxies `/api` to the API service.

### Before/After
| Before | After |
|---|---|
| "Works on my machine" risk. | Same containerized startup path. |
| Need local SQL/Node/SDK setup. | Compose can run the stack. |
| Frontend needs CORS/public API URL coordination. | nginx can proxy `/api`, simplifying same-origin deployment. |

### Alternatives
- No Docker: okay for local dev, weaker reproducibility.
- Docker only, no Compose: can run containers manually; less convenient.
- Kubernetes: production-grade orchestration, too heavy for assessment.
- Serve frontend from ASP.NET static files: possible alternative; separate nginx container keeps concerns clear.

---

## 15. CI Pipeline | خط CI

### AR
تم إضافة GitHub Actions workflow `.github/workflows/ci.yml`.

**ماذا يعمل؟**
1. Backend job: restore, build, test.
2. Frontend job: npm ci, build, lint.
3. Docker job: `docker compose config --quiet`, build API image, build frontend image.

**لماذا CI؟** يمنع كسر build/tests/lint عند أي push أو PR. يعطي إشارة سريعة قبل الدمج.

**قبل:** الاعتماد على تشغيل يدوي محلي قد يُنسى.

**بعد:** كل push يتم فحصه تلقائيًا.

### EN
GitHub Actions validates backend build/tests, frontend build/lint, and Docker config/image builds on push/PR.

### Alternatives
- No CI: risky.
- GitLab CI/Azure DevOps/Jenkins: valid. GitHub Actions chosen because repo is on GitHub.
- Full integration/E2E in CI: valuable future improvement; current scope covers fast confidence checks.

---

## 16. Frontend Step-by-Step | الواجهة الأمامية خطوة بخطوة

### AR - كيف تم التفكير والتصميم
بدأنا من سؤال: "ما الذي يحتاجه مستخدم HR؟" يحتاج قائمة موظفين، بحث/فلترة، إضافة/تعديل/حذف، ورؤية payslip. "ما الذي يحتاجه Employee؟" يحتاج رؤية payslip الخاص به فقط. لذلك صممنا واجهة dashboard بسيطة، واضحة، RTL-friendly في القراءة العامة للتوثيق لكن الكود/الواجهة الإنجليزية التقنية محفوظة كما هي.

### AR - خطوات البدء
1. إنشاء مشروع Vite React TypeScript داخل `frontend/`.
2. تثبيت dependencies: React, React Router, TypeScript, Vite, ESLint/Oxlint config الموجودة.
3. إعداد `package.json` scripts: `dev`, `build`, `lint`.
4. إعداد `.env.example` بقيمة `VITE_API_BASE_URL=http://localhost:5080`.
5. تشغيل `npm install` ثم `npm run dev`.

### AR - هيكل الواجهة
- `src/main.tsx`: نقطة الدخول. يركب React app ويضع `AuthProvider` وCSS العام.
- `src/App.tsx`: يعرّف Routes. فيه `/login` وroutes محمية داخل Layout.
- `src/auth/*`: تخزين token، context، hook، route guard.
- `src/api/*`: client عام + auth + employees + payroll.
- `src/pages/*`: Login, Employees, Payroll.
- `src/components/*`: Layout, Modal, Table, Spinner, ErrorAlert, StatusBadge, icons.
- `src/features/*`: EmployeeForm, EmployeeTable, PayslipView.
- `src/styles/global.css`: تصميم dashboard.

### AR - كيف تعمل المصادقة في الواجهة
1. المستخدم يدخل username/password في `LoginPage`.
2. `login()` في `api/auth.ts` تستدعي `POST /api/auth/login`.
3. عند النجاح، `AuthContext` يخزن session في state وlocalStorage، ويخزن token في `token.ts`.
4. `api/client.ts` يضيف `Authorization: Bearer <token>` تلقائيًا لكل طلب إذا كان token موجودًا.
5. `RequireAuth` يمنع الدخول للصفحات المحمية. إذا `hrOnly` والمستخدم Employee، يتم تحويله إلى `/payroll`.
6. عند 401، client يحذف token ويرسل event `auth:expired`، وAuthContext يسجل خروج المستخدم.

### AR - كيف تعمل صفحة الموظفين
1. `EmployeesPage` تحمل departments والصفحة الأولى.
2. البحث يستخدم `useDebouncedValue` لتأخير الطلب 350ms حتى لا نرسل طلبًا مع كل حرف مباشرة.
3. الفلاتر: department وstatus. تغيير فلتر يعيد `pageNumber` إلى 1.
4. `fetchEmployees` تبني query string وترسل GET.
5. الجدول يعرض البيانات، والأزرار تفتح modal للإضافة/التعديل أو confirm للحذف.
6. `EmployeeForm` يتحقق محليًا ثم يرسل POST/PUT. أخطاء ProblemDetails يتم تحويلها إلى field errors.

### AR - كيف تعمل صفحة payslip
1. HR يرى dropdown للموظفين ويحمل أول 100 موظف.
2. Employee يرى اسمه/employeeId فقط ولا يمكنه اختيار موظف آخر.
3. عند اختيار شهر والضغط Generate، الواجهة تستدعي `/api/employees/{id}/payslip?month=...`.
4. النتيجة تعرض في `PayslipView`. لا يوجد أي حساب payroll في الواجهة؛ هي تعرض ما أرجعه API فقط.

### EN - Frontend design/build/start/implementation

**Design goal:** clean HR dashboard with explicit states. HR manages employees and payslips; Employee sees only own payslip. The UI should be helpful, but never be the security boundary.

**Start/build:**
```powershell
cd frontend
npm install
npm run dev
npm run build
npm run lint
```

**Runtime flow:**
1. `main.tsx` mounts `<AuthProvider><App /></AuthProvider>`.
2. `App.tsx` defines routes and guards.
3. `LoginPage` submits credentials to `/api/auth/login`.
4. `AuthContext` stores session/token; `client.ts` injects Bearer token.
5. `EmployeesPage` loads departments + paged employees, debounces search, opens modals for CRUD.
6. `PayrollPage` loads HR employee list or uses employee's own linked id; calls payslip endpoint; renders API response.
7. `ErrorAlert/Spinner/empty states` make loading/failure visible.

### Frontend details table

| Area | Implementation | Why | Before | After |
|---|---|---|---|---|
| Routing | React Router routes + guards | Separate login/protected screens. | Single page/manual conditionals. | Clear navigation and access flow. |
| Auth state | Context + localStorage token/session | Persist login across refresh. | No auth. | User stays signed in until expiry/logout. |
| API client | `apiRequest` wrapper | Central headers/error handling. | Repeated fetch logic. | One place for Bearer/Problem Details/401 handling. |
| Forms | Local validation + server field errors | Fast UX + authoritative backend. | Server-only errors feel slow. | Immediate feedback and final server truth. |
| Search | `useDebouncedValue` 350ms | Avoid request per keystroke. | Excess requests. | Smoother and cheaper. |
| Payroll UI | Render API DTO only | No duplicated business logic. | Risk of UI/backend mismatch. | Single source of truth. |
| Styling | Hand-written CSS variables/components | Small, controlled design. | UI framework overhead or inconsistent styling. | Consistent dashboard look. |

### Frontend alternatives
- **Next.js:** good for SSR/routing, but unnecessary for this SPA assessment.
- **Redux:** powerful global state, overkill; Context is enough.
- **React Query/SWR:** excellent for server cache; manual hooks are enough here.
- **UI library (MUI/Ant):** faster components, but custom CSS keeps bundle/control simple.

---

## 17. Testing Strategy | استراتيجية الاختبارات

### AR
الاختبارات الحالية هي Unit Tests باستخدام xUnit. تركز على المنطق عالي الخطورة: payroll، validation، employee service، auth.

**لماذا Unit Tests أولًا؟** لأن منطق الرواتب والتحقق حساس، ويجب أن يعمل بدون DB/Network/Clock.

**كيف عزلنا الاختبارات؟** استخدمنا fakes: `FakeEmployeeRepository`, `FixedClock`, `FakeUserStore`, `FakeTokenGenerator`.

**ماذا تغطي؟**
- Payroll brackets/boundaries/cap/rounding/reconciliation.
- Payroll config validation.
- Employee validation rules including new stricter rules.
- Employee service pagination/filter/duplicate/not-found.
- Auth login success/failure/claims/password hashing.

### EN
xUnit unit tests cover risky logic. They run with no DB/network/real clock. Current count: 138 passing tests.

### Alternatives / next steps
- **Integration tests with real SQL Server/Testcontainers:** next valuable step.
- **API functional tests/WebApplicationFactory:** useful for auth middleware and endpoints.
- **Frontend component/E2E tests (Playwright/Cypress):** useful for login/CRUD flows.

---

## 18. Security and Secrets | الأمان والأسرار

### AR
- لا توجد أسرار داخل Git. `.env.example` يحتوي placeholders فقط.
- مفتاح JWT في development موجود في `appsettings.Development.json` لأنه قيمة تطوير محلية فقط؛ الإنتاج يجب أن يمرره عبر secret store/env.
- كلمات المرور لا تُسجل في logs.
- PBKDF2 يستخدم salt عشوائي و100k iterations.
- التفويض يتم في الخادم، ليس في UI فقط.
- CORS محدود للأصول المعرفة.

### EN
No committed secrets. Dev-only auth key/demo accounts are clearly development config; production must inject secrets. Passwords are hashed with PBKDF2 and never logged. Authorization is enforced server-side. CORS is restricted.

### Production hardening
- Move users to persistent identity store (ASP.NET Identity/OpenIddict/IdentityServer/external IdP).
- Add refresh tokens/revocation/audit logs.
- Add rate limiting for login.
- Use HTTPS, secret manager, key rotation.
- Add security headers and monitoring.

---

## 19. Assumptions, Limitations, Future Work | الافتراضات والحدود

### Assumptions
1. Allowances are taxable.
2. Insurance is based on base salary; cap applies to monthly contribution.
3. Tax brackets are monthly.
4. Hire-date "today" uses server local date through `IClock`.
5. Case-insensitive search relies on SQL Server default collation.
6. Single currency, no symbol.
7. Hard delete employees.
8. Payslip uses current employee salary (no salary history).

### Limitations
- Demo auth users are seeded for convenience; production still needs a full identity/user-management flow.
- No salary history/effective-dated compensation.
- No pro-rating, overtime, leave.
- No payslip export PDF/CSV.
- No DB integration tests in CI.
- No committed frontend E2E/component tests.

### Future work
- Add ASP.NET Identity/OpenIddict + refresh tokens.
- Add Testcontainers integration tests.
- Add audit trail and soft delete option.
- Add salary history and payslip snapshots.
- Add PDF/CSV export.
- Add rate limiting and observability dashboards.
