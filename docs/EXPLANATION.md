# الشرح التفصيلي للمشروع | Detailed Project Explanation

<div dir="rtl">

هذا الملف يشرح كل نقطة تم تنفيذها في مشروع
**Employee Management & Payroll**.

الشرح مكتوب بالعربية والإنجليزية.

لكل نقطة ستجد:

- ما الذي تم تنفيذه؟
- كيف تم تنفيذه؟
- لماذا اخترنا هذا الحل؟
- كيف كان الوضع قبل هذه التقنية؟
- ماذا تغير بعد تطبيقها؟
- ما المشاكل التي حلّها؟
- ما البدائل الموجودة؟
- متى نستخدم كل بديل؟

</div>

This document explains **every implemented point** in the Employee Management & Payroll project.

For each topic it covers:

- What was implemented
- How it was implemented
- Why it was chosen
- What existed before
- What changed after
- Which problems it solved
- Alternatives and when to use them

> Arabic sections are wrapped in RTL blocks. Code, commands, paths, and identifiers stay in English.

> Requested phrase included verbatim: EVERY THING EVERY THING

<div dir="rtl">

تمت إضافة العبارة المطلوبة حرفيًا: `EVERY THING EVERY THING`.

</div>

---

## دليل القراءة | How to Read

<div dir="rtl">

- النص العربي مكتوب من اليمين إلى اليسار.
- كل فكرة مهمة في سطر مستقل.
- الكلمات التقنية موضوعة داخل `<code>` حتى لا تختلط بالجملة.
- الجداول بالإنجليزية لأنها أسهل في عرض البيانات التقنية.
- الرسومات مكتوبة بالإنجليزية حتى تعمل في كل عارض.

</div>

- Arabic prose is placed in `<div dir="rtl">` blocks.
- Tables and diagrams are written in English.
- Technical names are always in code spans.

---

## خريطة المحتويات | Table of Contents

1. [Assessment scope and delivery](#1-assessment-scope-and-delivery--نطاق-المتطلبات-والتسليم)
2. [Solution topology](#2-solution-topology--خريطة-الحل)
3. [Backend architecture](#3-backend-architecture--معمارية-الخلفية)
4. [Dependency injection](#4-dependency-injection--حقن-الاعتماديات)
5. [Domain layer](#5-domain-layer--طبقة-النطاق)
6. [Application layer](#6-application-layer--طبقة-التطبيق)
7. [Infrastructure layer](#7-infrastructure-layer--طبقة-البنية-التحتية)
8. [API layer and pipeline](#8-api-layer-and-pipeline--طبقة-الـ-api)
9. [Employee CRUD](#9-employee-crud--عمليات-الموظفين)
10. [Validation in depth](#10-validation-in-depth--التحقق-من-البيانات-بالتفصيل)
11. [Payroll in depth](#11-payroll-in-depth--حساب-الرواتب-بالتفصيل)
12. [Money and rounding](#12-money-and-rounding--المال-والتقريب)
13. [Database, EF Core, migrations, seed](#13-database-ef-core-migrations-seed--قاعدة-البيانات)
14. [Authentication](#14-authentication--المصادقة)
15. [Authorization and RBAC](#15-authorization-and-rbac--التفويض-والصلاحيات)
16. [Admin dashboard](#16-admin-dashboard--لوحة-الإدارة)
17. [Error handling and RFC 7807](#17-error-handling-and-rfc-7807--معالجة-الأخطاء)
18. [Structured logging](#18-structured-logging--السجلات-المنظمة)
19. [Health check](#19-health-check--فحص-الصحة)
20. [Docker deep dive](#20-docker-deep-dive--دوكر-بالتفصيل)
21. [CI pipeline](#21-ci-pipeline--خط-التكامل-المستمر)
22. [Frontend step by step](#22-frontend-step-by-step--الواجهة-خطوة-بخطوة)
23. [Testing strategy](#23-testing-strategy--استراتيجية-الاختبارات)
24. [Security and secrets](#24-security-and-secrets--الأمان-والأسرار)
25. [Configuration reference](#25-configuration-reference--مرجع-الإعدادات)
26. [Assumptions, limits, future work](#26-assumptions-limits-future-work--الافتراضات-والحدود)
27. [Troubleshooting](#27-troubleshooting--استكشاف-الأعطال)
28. [Glossary and file map](#28-glossary-and-file-map--المصطلحات-وخريطة-الملفات)
29. [Verification evidence](#29-verification-evidence--أدلة-التحقق)

---

## 1) Assessment scope and delivery | نطاق المتطلبات والتسليم

<div dir="rtl">

### ما الذي كان مطلوبًا؟

كان المطلوب بناء نظام لإدارة الموظفين والرواتب.

النظام يجب أن يشمل:

- واجهة برمجية بـ `.NET 8+`.
- قاعدة بيانات `SQL Server`.
- الوصول للبيانات باستخدام `EF Core`.
- واجهة مستخدم بـ `React` و `TypeScript`.
- عمليات إنشاء وقراءة وتعديل وحذف للموظفين.
- قواعد تحقق صارمة على حقول الموظف.
- بحث وتصفية وصفحات للنتائج.
- حساب كشف راتب شهري.
- توثيق API باستخدام `Swagger`.
- اختبارات `xUnit`.
- ملف `README`.
- شرح استخدام الذكاء الاصطناعي.
- عدم وجود أسرار داخل المستودع.
- تاريخ `Git` واضح.

### ما الذي تم تسليمه؟

تم تنفيذ المتطلبات الأساسية بالكامل.

ثم تمت إضافة التحسينات التالية:

- تحقق أقوى بكثير على الحقول.
- مصادقة `JWT`.
- تفويض حسب الدور.
- تخزين المستخدمين في قاعدة البيانات.
- جداول صلاحيات كاملة.
- لوحة إدارة للموظفين الإداريين.
- `Docker` و `Docker Compose`.
- `CI` باستخدام `GitHub Actions`.
- سجلات منظمة باستخدام `Serilog`.
- نقطة فحص صحة.
- إزالة التعليقات من ملفات الكود.
- ملفات شرح ثنائية اللغة.

</div>

### Requirement → Evidence

| Requirement | Implementation | Evidence |
|---|---|---|
| .NET Web API | ASP.NET Core Web API | `src/EmployeeManagement.API` |
| SQL Server + EF Core | EF Core SQL Server provider | `src/EmployeeManagement.Infrastructure` |
| React + TypeScript | Vite + React 19 + TS 7 | `frontend/` |
| Employee CRUD | 6 HR endpoints + ownership payslip | `EmployeesController` |
| Field rules | Regex + ranges + unique email | `EmployeeValidator` |
| Pagination / search / filter | Query object + paged repository query | `EmployeeQuery`, `EmployeeRepository` |
| Payroll | Pure calculator + config | `PayrollCalculator`, `appsettings.json` |
| RFC 7807 errors | Middleware + ProblemDetails | `ExceptionHandlingMiddleware` |
| Swagger | Swashbuckle + bearer filter | `Program.cs`, `BearerSecurityOperationFilter` |
| xUnit | 138 isolated tests | `tests/EmployeeManagement.UnitTests` |
| Docker | Multi-stage images + Compose | `Dockerfile`, `frontend/Dockerfile`, `docker-compose.yml` |
| CI | 3 jobs on GitHub Actions | `.github/workflows/ci.yml` |
| Structured logging | Serilog with `UserId` / `ClientIp` | `Program.cs` |
| Health check | `/health` with DB check | `DatabaseHealthCheck` |
| RBAC | 8 DB tables + HR admin API/UI | `AppDbContext`, `AdminController`, `AdminUsersPage` |

### Before / After

| Before | After |
|---|---|
| المتطلبات كانت وصفًا فقط. | النظام يعمل وموثق ومختبر. |
| لا يوجد تدفق واضح من الواجهة إلى قاعدة البيانات. | التدفق كامل: UI → API → Application → Domain / Infrastructure → DB. |
| المستخدمون كانوا في الإعدادات. | المستخدمون في قاعدة البيانات مع تشفير كلمات المرور. |
| لا توجد صلاحيات حقيقية. | أدوار وصلاحيات محفوظة في جداول علائقية. |
| لا يوجد تشغيل موحد. | `docker compose up --build` يشغل كل شيء. |
| الأخطاء كانت مختلفة الشكل. | كل الأخطاء بصيغة `application/problem+json`. |

---

## 2) Solution topology | خريطة الحل

```mermaid
flowchart LR
    classDef ui fill:#E3F2FD,stroke:#1565C0,color:#0D47A1;
    classDef api fill:#E8F5E9,stroke:#2E7D32,color:#1B5E20;
    classDef app fill:#F3E5F5,stroke:#7B1FA2,color:#4A148C;
    classDef data fill:#FFF3E0,stroke:#EF6C00,color:#E65100;
    classDef ops fill:#FCE4EC,stroke:#C2185B,color:#880E4F;

    U["Browser / User"]:::ui --> FE["React + TypeScript SPA"]:::ui
    FE -->|"Bearer JWT"| API["ASP.NET Core API"]:::api
    API --> APP["Application Services"]:::app
    APP --> DOM["Domain Rules + Value Objects"]:::app
    APP --> INF["EF Core + Repositories"]:::data
    INF --> DB[("SQL Server")]:::data
    API --> LOG["Serilog Console Logs"]:::ops
    API --> HC["GET /health"]:::ops
    CI["GitHub Actions"]:::ops --> API
    CI --> FE
    CI --> DK["Docker Build"]:::ops
```

### Request lifecycle

```mermaid
sequenceDiagram
    participant C as Client
    participant M as Middleware
    participant K as Controller
    participant S as Application Service
    participant V as Validator / Domain
    participant R as Repository / EF
    participant D as SQL Server

    C->>M: HTTP request + Bearer token
    M->>M: Exception, Serilog, CORS, Problem status
    M->>K: Authenticated / authorized request
    K->>S: DTO
    S->>V: Validate + normalize
    V-->>S: Valid / errors
    S->>R: Query or Save
    R->>D: SQL
    D-->>R: Rows
    R-->>S: Entity / entities
    S-->>K: DTO
    K-->>C: 200 / 201 / 204
```

<div dir="rtl">

### لماذا هذا الترتيب مهم؟

الطلب يمر عبر طبقات واضحة.

كل طبقة لها وظيفة واحدة.

لو حدث خطأ، نعرف أين حدث.

لو احتجنا تغيير قاعدة البيانات، لا نلمس الواجهة.

لو احتجنا تغيير الواجهة، لا نلمس منطق الرواتب.

</div>

---

## 3) Backend architecture | معمارية الخلفية

<div dir="rtl">

### ما المعمارية المستخدمة؟

المشروع يستخدم معمارية طبقات عملية.

هي قريبة من:

- `Clean Architecture`.
- `Onion Architecture`.

أسماء الطبقات الأربع:

1. `Domain`.
2. `Application`.
3. `Infrastructure`.
4. `API`.

### لماذا اخترناها؟

لأن قواعد الرواتب والتحقق والصلاحيات حساسة.

هذه القواعد يجب أن تُختبر بدون قاعدة بيانات.

ويجب أن تُختبر بدون خادم HTTP.

الفصل بين الطبقات يحقق ذلك.

### ماذا كان قبلها؟

كان يمكن كتابة كل المنطق داخل الـ `Controller`.

أو داخل استعلامات `EF Core`.

هذا يسبب:

- اختبارات صعبة.
- تكرار الكود.
- اقترانًا قويًا بـ `ASP.NET`.
- أخطاء يصعب تتبعها.

### ماذا بعدها؟

أصبح لكل جزء مكان معلوم.

وأصبحت القواعد قابلة للاختبار المباشر.

</div>

### Dependency rule

```mermaid
flowchart TD
    classDef a fill:#F3E5F5,stroke:#7B1FA2;
    classDef b fill:#E3F2FD,stroke:#1565C0;
    classDef c fill:#FFF3E0,stroke:#EF6C00;
    classDef d fill:#E8F5E9,stroke:#2E7D32;
    API["API Layer"]:::d --> APP["Application Layer"]:::b
    INF["Infrastructure Layer"]:::c --> APP
    APP --> DOM["Domain Layer"]:::a
    API -.->|"composition only"| INF
```

<div dir="rtl">

**القاعدة الذهبية:**

- `Domain` لا يعرف `ASP.NET` ولا `EF Core`.
- `Application` يعرف حالات الاستخدام والواجهات.
- `Infrastructure` ينفذ التفاصيل التقنية.
- `API` يستقبل HTTP ويربط كل شيء في `Program.cs`.

السهم من `Infrastructure` إلى `Application` وليس العكس.

هذا هو عكس المعمارية التقليدية.

</div>

### Solution projects

| Project | Depends on | Contains |
|---|---|---|
| `EmployeeManagement.Domain` | Nothing | Entities, value objects, enums, exceptions, interfaces |
| `EmployeeManagement.Application` | Domain | Services, DTOs, validators, payroll calculator, options |
| `EmployeeManagement.Infrastructure` | Application, Domain | DbContext, configurations, migrations, repositories, JWT, clock |
| `EmployeeManagement.API` | All above | Controllers, middleware, Swagger, CORS, Serilog, composition |
| `EmployeeManagement.UnitTests` | Domain, Application | xUnit tests and fakes |

### Architecture comparison

| Option | Pros | Cons | When to use | Decision |
|---|---|---|---|---|
| Traditional N-Tier | بسيط ومألوف | غالبًا يربط المنطق بالبيانات مباشرة | CRUD صغير جدًا | غير كافٍ لقواعد الرواتب |
| Clean / Onion (pragmatic) | اختبار أسهل، فصل واضح | يحتاج انضباطًا | عندما تكون القواعد مهمة | **مختار** |
| Hexagonal | Ports و Adapters صريحة جدًا | ملفات وتسمية أكثر | تكاملات خارجية كثيرة | قريب منه عمليًا |
| Vertical Slice | كل ميزة في ملفاتها | قد يتكرر الكود | ميزات كثيرة ومستقلة | ليس ضروريًا هنا |
| Modular Monolith | نشر واحد وحدود واضحة | يحتاج ضبط حدود الوحدات | فريق صغير ومتوسط | **مطبق فعليًا** |
| Microservices | نشر وتوسع مستقل | تعقيد تشغيلي كبير | أنظمة ضخمة متعددة الفرق | مبالغ فيه هنا |

<div dir="rtl">

### لماذا لا Microservices؟

لأن المشروع يحتاج نظامًا واحدًا واضحًا.

التكامل مع قاعدة بيانات واحدة.

ونطاق التقييم محدد.

الـ Monolith المنظم أسرع وأسهل في التشغيل.

ويمكن تحويله لاحقًا إلى خدمات عند الحاجة.

</div>

---

## 4) Dependency Injection | حقن الاعتماديات

<div dir="rtl">

### ما هو DI ببساطة؟

الكلاس لا ينشئ الأشياء التي يحتاجها بنفسه.

هو يطلبها من المنشئ `Constructor`.

الحاوية `Container` تعطيه إياها.

### أين تم تطبيقه؟

في ثلاثة أماكن:

- `Application/DependencyInjection.cs`
- `Infrastructure/DependencyInjection/DependencyInjection.cs`
- `Program.cs`

### لماذا؟

- يسهل الاختبار.
- يقلل الاقتران.
- يسمح بتبديل التنفيذ.
- يوضح عمر الكائن.

### قبل DI

كان الكود سيكتب:

`new AppDbContext()`

`new EmployeeRepository()`

`DateTime.UtcNow`

وهذا يمنع الاختبار المعزول.

### بعد DI

نحقن:

`IEmployeeRepository`

`IClock`

`IUserStore`

`ITokenGenerator`

`ILogger<T>`

</div>

### Registrations

| Registration | Lifetime | Purpose |
|---|---|---|
| `AppDbContext` | Scoped | وحدة عمل لكل طلب |
| `IEmployeeRepository` | Scoped | الوصول للموظفين |
| `IUserStore` | Scoped | قراءة المستخدمين من DB |
| `IAdminStore` | Scoped | عمليات الإدارة |
| `IEmployeeService` | Scoped | حالات استخدام الموظفين |
| `IPayrollService` | Scoped | حالات استخدام الرواتب |
| `IAuthService` | Scoped | تسجيل الدخول |
| `IAdminService` | Scoped | إدارة المستخدمين |
| `EmployeeValidator` | Transient/Scoped | تحقق بدون حالة |
| `IClock` | Singleton | وقت قابل للتبديل في الاختبارات |
| `AuthOptions` | Singleton | إعدادات ثابتة |
| `ITokenGenerator` | Singleton | توليد JWT بدون حالة |
| `PayrollOptions` | Singleton | إعدادات الرواتب |
| `IPayrollConfigurationProvider` | Singleton | تحويل الإعدادات إلى Domain |

### Lifetime comparison

| Lifetime | Meaning | Here |
|---|---|---|
| Transient | نسخة جديدة كل طلب استخدام | أدوات خفيفة بلا حالة |
| Scoped | نسخة واحدة لكل طلب HTTP | DbContext والمستودعات والخدمات |
| Singleton | نسخة واحدة للتطبيق كله | الوقت والإعدادات ومولد التوكن |

### Alternatives

| Container | Verdict |
|---|---|
| Built-in .NET DI | **Chosen** — كافٍ وواضح |
| Autofac | قوي لكنه زائد هنا |
| Scrutor | مفيد للـ assembly scanning، غير ضروري الآن |

---

## 5) Domain layer | طبقة النطاق

<div dir="rtl">

### ماذا تحتوي؟

- كيانات `Employee`, `AppUser`, `Role`, `Permission`, وغيرها.
- Value Objects مثل `Money` و `PayrollMonth`.
- قواعد مثل `TaxBracket`.
- Exceptions خاصة بالمجال.
- واجهات مثل `IEmployeeRepository` و `IClock`.

### لماذا Value Objects؟

لأنها تحمل قاعدة صغيرة داخلها.

`Money.Round` يطبق نفس التقريب في كل مكان.

`PayrollMonth` يمنع شهرًا غير صالح.

### ماذا كان قبلها؟

كانت القيم ستكون `decimal` و `string` عادية.

وستتكرر قواعد التقريب والتحقق في أكثر من مكان.

### ماذا بعدها؟

أصبحت القاعدة مكتوبة مرة واحدة.

وأصبحت قابلة للاختبار مباشرة.

</div>

### Key domain types

| Type | Responsibility |
|---|---|
| `Employee` | بيانات الموظف + `Update` + `IsActive` |
| `PayrollMonth` | تحليل `yyyy-MM` والتحقق منه |
| `Money` | `Round(value, 2, AwayFromZero)` |
| `TaxBracket` | حساب الجزء الخاضع للضريبة داخل شريحة |
| `PayrollConfiguration` | التحقق من صحة كل إعدادات الرواتب |
| `EmployeeStatus` | `Active = 1`, `Inactive = 2` |
| `IClock` | `UtcNow` و `Today` قابلان للتبديل |
| `IEmployeeRepository` | عقد الوصول للموظفين |
| `IUserStore` | عقد قراءة المستخدمين |

### Employee invariants

```mermaid
flowchart LR
    classDef d fill:#E8F5E9,stroke:#2E7D32;
    classDef r fill:#FFEBEE,stroke:#C62828;
    A["Create Employee"]:::d --> B["Private setters + constructor"]:::d
    B --> C["Update method changes fields + UpdatedAtUtc"]:::d
    C --> D["IsActive = Status == Active"]:::d
    X["Invalid status / negative salary"]:::r --> Y["Domain / validation error"]:::r
```

---

## 6) Application layer | طبقة التطبيق

<div dir="rtl">

### ماذا تفعل؟

تنفذ حالات الاستخدام.

تنسق بين الـ `Controller` والدومان والبنية التحتية.

لا تعرف شيئًا عن HTTP.

ولا تعرف شيئًا عن `DbContext`.

### الخدمات الأساسية

- `EmployeeService`
- `PayrollService`
- `AuthService`
- `AdminService`

### DTOs

- `EmployeeRequest`
- `EmployeeDto`
- `EmployeeQuery`
- `PagedResult<T>`
- `PayslipDto`
- `LoginRequest`
- `LoginResponse`
- `CreateUserRequest`
- `UpdateUserRequest`
- `RoleDto`
- `PermissionDto`
- `UserActivityLogDto`

### لماذا DTO منفصل عن الكيان؟

لأن الكيان يحتوي قواعد وحالة داخلية.

والـ DTO يحتوي فقط ما يريد العميل رؤيته.

هذا يمنع تسريب حقول مثل `PasswordHash`.

</div>

### EmployeeService flow

```mermaid
sequenceDiagram
    participant C as Controller
    participant S as EmployeeService
    participant V as EmployeeValidator
    participant R as IEmployeeRepository
    participant L as ILogger

    C->>S: CreateAsync(request)
    S->>V: Validate(request)
    V-->>S: ValidationResult
    S->>S: NormalizeEmail
    S->>R: ExistsByEmailAsync
    R-->>S: false / true
    S->>R: AddAsync + SaveChangesAsync
    S->>L: LogInformation with EmployeeId
    S-->>C: EmployeeDto
```

<div dir="rtl">

### لماذا الفحص مرتين على البريد؟

فحص التطبيق يعطي رسالة واضحة.

وفهرس `Unique` في قاعدة البيانات يمنع التكرار في حالة تزامن.

</div>

---

## 7) Infrastructure layer | طبقة البنية التحتية

<div dir="rtl">

### ماذا تحتوي؟

- `AppDbContext`.
- `EntityTypeConfiguration` لكل جدول.
- Migrations.
- Repositories.
- `SystemClock`.
- `PayrollConfigurationProvider`.
- `DbUserStore`.
- `JwtTokenGenerator`.
- `PasswordHasher`.
- `DatabaseHealthCheck`.

### لماذا هذه الطبقة منفصلة؟

لأنها هي الجزء الذي يعرف `SQL Server` و `EF Core` و `System.IdentityModel`.

لو تغييرت قاعدة البيانات، نتغير هنا فقط.

</div>

### Key infrastructure components

| Component | File | Role |
|---|---|---|
| `AppDbContext` | `Persistence/AppDbContext.cs` | 9 `DbSet` + تطبيق الإعدادات |
| `EmployeeRepository` | `Repositories/EmployeeRepository.cs` | استعلامات الموظفين |
| `AdminStore` | `Repositories/AdminStore.cs` | استعلامات المستخدمين والأدوار |
| `DbUserStore` | `Auth/DbUserStore.cs` | البحث عن المستخدم وتحقق كلمة المرور |
| `JwtTokenGenerator` | `Auth/JwtTokenGenerator.cs` | توليد التوكن |
| `PasswordHasher` | `../../Application/Auth/PasswordHasher.cs` | PBKDF2 |
| `SystemClock` | `Configuration/SystemClock.cs` | وقت النظام الحقيقي |
| `DatabaseHealthCheck` | `Health/DatabaseHealthCheck.cs` | فحص الاتصال |

---

## 8) API layer and pipeline | طبقة الـ API

<div dir="rtl">

### ما مسؤوليتها؟

- استقبال HTTP.
- تطبيق `Authentication` و `Authorization`.
- توحيد الأخطاء.
- توثيق `Swagger`.
- ضبط `CORS`.
- ربط الحاوية في `Program.cs`.

### ترتيب الـ Pipeline مهم جدًا

1. `ExceptionHandlingMiddleware` — outermost.
2. `Serilog request logging`.
3. `Swagger`.
4. `CORS`.
5. `ProblemStatusMiddleware`.
6. `Authentication`.
7. `Authorization`.
8. `Controllers`.
9. `Health checks`.

</div>

### Program.cs phases

```mermaid
flowchart TD
    classDef c fill:#E3F2FD,stroke:#1565C0;
    classDef s fill:#E8F5E9,stroke:#2E7D32;
    classDef r fill:#FFF3E0,stroke:#EF6C00;
    B["CreateBuilder"]:::c --> C["Serilog + Log.Logger"]:::c
    C --> D["Bind AuthOptions"]:::c
    D --> E["AddApplication + AddInfrastructure"]:::c
    E --> F["PayrollOptions + JWT + MVC JSON"]:::c
    F --> G["Swagger + CORS + HealthChecks"]:::c
    G --> H["Build"]:::c
    H --> I["Validate payroll config"]:::s
    I --> J["Migrate + Seed"]:::s
    J --> K["Middleware pipeline"]:::r
    K --> L["MapControllers + MapHealthChecks"]:::r
    L --> M["Run"]:::r
```

### Startup behavior

| Step | Code | Failure behavior |
|---|---|---|
| Read connection string | `ResolveConnectionString` | throws with clear message |
| Validate `AuthOptions` | `AuthOptions.Validate()` | throws if key shorter than 32 |
| Validate payroll config | `GetConfiguration().Validate()` | throws with exact config error |
| Migrate | `Database.MigrateAsync()` | throws on DB failure |
| Seed | `DbSeeder.SeedAsync` | only inside `AutoMigrate` branch |

### Controllers

| Controller | Base route | Auth |
|---|---|---|
| `AuthController` | `/api/auth` | `[AllowAnonymous]` |
| `EmployeesController` | `/api/employees` | `[Authorize]`, HR for most routes |
| `AdminController` | `/api/admin` | `[Authorize(Roles = "HR")]` |

### JSON enum policy

```csharp
AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(allowIntegerValues: false)));
```

<div dir="rtl">

النتيجة:

`Status` يظهر كنص.

الرقم `1` مرفوض في JSON.

هذا يمنع قيمًا غير صحيحة.

</div>

---

## 9) Employee CRUD | عمليات الموظفين

<div dir="rtl">

### ما الذي تم تنفيذه؟

- عرض قائمة بالموظفين مع صفحات.
- عرض موظف واحد.
- إنشاء موظف.
- تعديل موظف.
- حذف موظف.
- عرض الأقسام.
- عرض كشف الراتب.

### حقول الموظف

- الاسم الكامل.
- البريد الإلكتروني.
- المسمى الوظيفي.
- القسم.
- تاريخ التعيين.
- الراتب الأساسي الشهري.
- الحالة: `Active` أو `Inactive`.

### قواعد مهمة

- البريد يُطبع بـ `Trim + LowerInvariant`.
- البريد يجب أن يكون فريدًا.
- الحذف نهائي `Hard Delete` حسب افتراض التقييم.
- الموظف غير النشط لا يحصل على كشف راتب.

</div>

### Endpoints

| Verb | Route | Role | Success | Main errors |
|---|---|---|---:|---|
| GET | `/api/employees` | HR | 200 | 400, 401, 403 |
| GET | `/api/employees/{id}` | HR | 200 | 404 |
| POST | `/api/employees` | HR | 201 | 400, 409 |
| PUT | `/api/employees/{id}` | HR | 200 | 400, 404, 409 |
| DELETE | `/api/employees/{id}` | HR | 204 | 404 |
| GET | `/api/employees/departments` | HR | 200 | 401 |
| GET | `/api/employees/{id}/payslip?month=YYYY-MM` | HR or owner | 200 | 400, 403, 404, 409 |

### Example request

```http
POST /api/employees
Authorization: Bearer <token>
Content-Type: application/json

{
  "fullName": "Ahmed Tarek",
  "email": "  Ahmed.Tarek@Example.COM ",
  "jobTitle": "Payroll Specialist",
  "department": "Finance",
  "hireDate": "2021-04-06",
  "baseMonthlySalary": 19500.00,
  "status": "Active"
}
```

<div dir="rtl">

البريد سيُخزن هكذا:

`ahmed.tarek@example.com`

</div>

### Pagination and filtering

| Query key | Default | Rule |
|---|---:|---|
| `pageNumber` | `1` | يجب أن يكون `>= 1` |
| `pageSize` | `10` | من `1` إلى `100` |
| `search` | null | حتى 100 حرف، يُقلم، بحث بالاسم |
| `department` | null | حتى 100 حرف، تطابق تام |
| `status` | null | `Active` أو `Inactive` |

### Repository query details

```text
AsNoTracking()
  → FullName.Contains(search)
  → Department == department
  → Status == status
  → Count()
  → OrderBy(FullName).ThenBy(Id)
  → Skip((page - 1) * size).Take(size)
```

<div dir="rtl">

### لماذا `AsNoTracking`؟

لأن النتائج للعرض فقط.

لا يوجد تعديل عليها.

هذا يقلل استهلاك الذاكرة ويزيد السرعة.

### لماذا الترتيب بالاسم ثم المعرف؟

حتى تكون الصفحات ثابتة.

لو رتبنا بمعرف فقط، قد تختلف النتائج عند الإدراج.

</div>

### Duplicate email protection

```mermaid
flowchart TD
    classDef a fill:#E3F2FD,stroke:#1565C0;
    classDef b fill:#E8F5E9,stroke:#2E7D32;
    classDef c fill:#FFEBEE,stroke:#C62828;
    A["Create / Update"]:::a --> B["Normalize email"]:::a
    B --> C["App check: ExistsByEmailAsync"]:::a
    C -->|"Exists"| D["409 + errors.email"]:::c
    C -->|"Free"| E["SaveChangesAsync"]:::a
    E --> F{"Unique index UX_Employees_Email"}:::b
    F -->|"Race conflict"| D
    F -->|"OK"| G["201 / 200"]:::b
```

---

## 10) Validation in depth | التحقق من البيانات بالتفصيل

<div dir="rtl">

### أين يتم التحقق؟

- في الواجهة لتحسين التجربة.
- في الخادم وهو المرجع الحقيقي.
- في قاعدة البيانات كخط دفاع أخير.
- في الإعدادات عند بدء التشغيل.

### لماذا لا تكفي الواجهة؟

لأن أي شخص يمكنه إرسال طلب مباشر.

`curl` أو `Postman` يتجاوزان الواجهة تمامًا.

### لماذا لا تكفي قاعدة البيانات؟

لأن رسائلها غير مناسبة للمستخدم.

ولأن بعض القواعد أسهل في الكود.

</div>

### EmployeeValidator constants

| Constant | Value |
|---|---:|
| `MinFullNameLength` | 3 |
| `MaxFullNameLength` | 100 |
| `MinJobTitleLength` | 2 |
| `MaxJobTitleLength` | 100 |
| `MinDepartmentLength` | 2 |
| `MaxDepartmentLength` | 100 |
| `MaxEmailLength` | 254 |
| `MaxMonthlySalary` | 1,000,000,000 |

### Full name rules

| Check | Exact message |
|---|---|
| Empty | `Full name is required.` |
| Length < 3 | `Full name must contain at least 3 characters.` |
| Length > 100 | `Full name must not exceed 100 characters.` |
| Pattern fail | `Full name must contain at least two words of letters, separated by a single space.` |

Pattern:

```text
^[\p{L}][\p{L}'\-]*(?: [\p{L}][\p{L}'\-]*)+$
```

<div dir="rtl">

الشرح:

- حرف أو أكثر.
- مسافة واحدة بالضبط.
- كلمتان على الأقل.
- يُسمح بـ `-` و `'`.
- لا تُسمح الأرقام.

</div>

### Email rules

| Check | Exact message |
|---|---|
| Empty | `Email is required.` |
| Length > 254 | `Email must not exceed 254 characters.` |
| Invalid | `Email format is invalid.` |

Implementation details:

```text
Trim()
→ reject whitespace
→ reject ".."
→ MailAddress(address).Address == input (OrdinalIgnoreCase)
→ Host must contain "."
→ ToLowerInvariant()
```

### Job title and department

| Field | Message | Pattern / chars |
|---|---|---|
| Job title | `Job title is required.` | letters, digits, `& . , / + -`, spaces |
| Job title | `Job title must contain at least 2 characters.` | 2–100 |
| Job title | `Job title must not exceed 100 characters.` | 2–100 |
| Department | `Department is required.` | letters, spaces, `& ' -` |
| Department | `Department must contain at least 2 characters.` | 2–100 |
| Department | `Department must not exceed 100 characters.` | 2–100 |

### Hire date rules

| Check | Message |
|---|---|
| Default value | `Hire date is required.` |
| Future | `Hire date cannot be in the future.` |
| Before 1900 | `Hire date cannot be before 1900-01-01.` |

<div dir="rtl">

التاريخ يُقارن بـ `IClock.Today`.

في الاختبارات نحقن `FixedClock`.

هذا يجعل الاختبار ثابتًا لا يتغير مع الوقت.

</div>

### Salary and status

| Check | Message |
|---|---|
| `<= 0` | `Base monthly salary must be greater than zero.` |
| `> 1,000,000,000` | `Base monthly salary must not exceed 1,000,000,000.` |
| More than 2 decimals | `Base monthly salary must have a at most two decimal places.` |
| Undefined enum | `Status must be Active or Inactive.` |

> The actual source message is `Base monthly salary must have at most two decimal places.`

### Query validation

| Key | Message |
|---|---|
| `pageNumber` | `Page number must be 1 or greater.` |
| `pageSize` | `Page size must be between 1 and 100.` |
| `status` | `Status must be Active or Inactive.` |
| `search` | `Search must not exceed 100 characters.` |
| `department` | `Department must not exceed 100 characters.` |

### Login validation

| Key | Message |
|---|---|
| `username` | `Username is required and must not exceed 100 characters.` |
| `password` | `Password is required and must not exceed 100 characters.` |

### Payroll month validation

```text
yyyy-MM
length = 7
index 4 = '-'
year 1..9999
month 1..12
```

Error:

```text
Payroll month must be in yyyy-MM format with a valid year and month (for example 2026-03).
```

### Payroll configuration validation

| Check | Error |
|---|---|
| No brackets | `At least one tax bracket must be configured.` |
| First bracket not from 0 | `The first tax bracket must start at 0.` |
| Last bracket closed | `The last tax bracket must be open-ended (no ToAmount).` |
| Negative threshold | `Tax bracket thresholds cannot be negative.` |
| Rate outside 0..1 | `Tax bracket '...' has an invalid rate. Rates are fractions between 0 and 1.` |
| Gap / overlap | `Tax brackets must be contiguous and must not overlap or leave gaps (around '...').` |
| Insurance rate invalid | `Payroll:InsuranceRate must be a fraction between 0 and 1 (for example 0.11 for 11%).` |
| Negative cap | `Payroll:InsuranceCap cannot be negative. Omit the value to disable the cap.` |
| Duplicate code | `Duplicate allowance code '...' in payroll configuration.` |
| Blank code | `Every allowance must have a non-empty code.` |
| Negative amount | `The allowance '...' has a negative amount. Use a separate deduction instead.` |

### Validation flow

```mermaid
flowchart LR
    classDef ui fill:#E3F2FD,stroke:#1565C0;
    classDef srv fill:#E8F5E9,stroke:#2E7D32;
    classDef err fill:#FFEBEE,stroke:#C62828;
    UI["React form"]:::ui --> API["API request"]:::ui
    API --> VAL["EmployeeValidator / query / month"]:::srv
    VAL -->|"invalid"| P400["400 ValidationProblemDetails"]:::err
    VAL -->|"valid"| APP["Application service"]:::srv
    APP --> DB["DB constraints"]:::srv
    DB -->|"conflict"| P409["409 ProblemDetails"]:::err
    DB -->|"OK"| OK["200 / 201 / 204"]:::srv
```

### Alternatives

| Tool | Pros | Cons | Verdict |
|---|---|---|---|
| Manual validator | كامل التحكم، سهل الاختبار | يحتاج كتابة يدوية | **Chosen** |
| Data Annotations | بسيط ومألوف | أقل مرونة للقواعد المركبة | ممكن |
| FluentValidation | قوي وقابل للقراءة | حزمة إضافية | بديل ممتاز |
| DB constraints فقط | حماية نهائية | رسائل غير ودية | غير كافٍ |

---

## 11) Payroll in depth | حساب الرواتب بالتفصيل

<div dir="rtl">

### ما المطلوب؟

حساب كشف راتب شهري بناءً على:

- الراتب الأساسي.
- البدلات.
- الضريبة التراكمية حسب الشرائح.
- التأمين الاجتماعي.
- الخصومات الأخرى.
- صافي الراتب.

### أين يتم الحساب؟

داخل `PayrollCalculator`.

هذا الكلاس `Pure`.

لا يستخدم قاعدة بيانات.

لا يستخدم `HttpContext`.

لا يستخدم الوقت الحقيقي.

### لماذا؟

لأن الحساب المالي يجب أن يكون متوقعًا.

وقابلاً للتكرار.

وسهل الاختبار.

</div>

### Payroll flow

```mermaid
flowchart TD
    classDef in fill:#E3F2FD,stroke:#1565C0;
    classDef calc fill:#E8F5E9,stroke:#2E7D32;
    classDef out fill:#FFF3E0,stroke:#EF6C00;
    classDef bad fill:#FFEBEE,stroke:#C62828;
    A["Month + EmployeeId"]:::in --> B["PayrollMonth.Parse"]:::calc
    B --> C["Load employee"]:::calc
    C --> D{"Active?"}:::calc
    D -->|"No"| X["409 InactiveEmployeeException"]:::bad
    D -->|"Yes"| E["PayrollConfigurationProvider"]:::calc
    E --> F["Calculate"]:::calc
    F --> G["Gross"]:::out
    F --> H["Tax breakdown"]:::out
    F --> I["Insurance"]:::out
    F --> J["Net"]:::out
    G --> K["PayslipDto"]:::out
    H --> K
    I --> K
    J --> K
```

### Formulas

```text
Allowance[i]      = Money(config.Allowances[i].Amount)
TotalAllowances   = Money(sum(Allowance[i]))
BaseSalary        = Money(employee.BaseMonthlySalary)
GrossSalary       = Money(BaseSalary + TotalAllowances)
TaxableIncome     = GrossSalary

For each bracket:
    TaxablePortion = Max(0, Min(TaxableIncome, Bracket.ToAmount ?? TaxableIncome) - Bracket.FromAmount)
    TaxAmount      = Money(TaxablePortion * Bracket.Rate)

TotalIncomeTax    = Money(sum(TaxAmount))

InsuranceBasis    = BaseSalary
Uncapped          = InsuranceBasis * InsuranceRate
CapReached        = InsuranceCap.HasValue && Uncapped > InsuranceCap
SocialInsurance   = Money(CapReached ? InsuranceCap.Value : Uncapped)

Deduction[i]      = Money(config.OtherDeductions[i].Amount)
TotalDeductions   = Money(sum(Deduction[i]))

NetSalary         = Money(Gross - TotalIncomeTax - SocialInsurance - TotalDeductions)
```

### Configured values

| Setting | Value |
|---|---:|
| Bracket 1 | 0 → 10,000 at 0% |
| Bracket 2 | 10,000 → 20,000 at 10% |
| Bracket 3 | 20,000 → open at 20% |
| Insurance rate | 0.11 |
| Insurance cap | 2,500 |
| Allowance `TRANSPORT` | 1,200 |
| Allowance `HOUSING` | 2,500 |
| Deduction `LOAN` | 500 |

<div dir="rtl">

ملاحظة مهمة:

البدلات في ملف الإعدادات الحالي هي `1,200` و `2,500` وليس `3,000`.

</div>

### Worked example

Employee: `Ahmed Tarek`, base salary `19,500`.

```text
BaseSalary        = 19,500.00
Allowances        = 1,200 + 2,500 = 3,700.00
GrossSalary       = 23,200.00
TaxableIncome     = 23,200.00

Bracket 1: 0 → 10,000      at 0%   => 0.00
Bracket 2: 10,000 → 20,000  at 10%  => 1,000.00
Bracket 3: above 20,000     at 20%  => 640.00
TotalIncomeTax    = 1,640.00

InsuranceBasis    = 19,500.00
Uncapped          = 19,500 * 0.11 = 2,145.00
Cap               = 2,500.00
CapReached        = false
SocialInsurance   = 2,145.00

OtherDeductions   = 500.00

NetSalary = 23,200 - 1,640 - 2,145 - 500 = 18,915.00
```

### Cap example

```text
BaseSalary = 30,000
Uncapped   = 30,000 * 0.11 = 3,300
Cap        = 2,500
CapReached = true
Insurance  = 2,500
```

<div dir="rtl">

ملاحظة دقيقة:

العلامة `CapReached` تظهر فقط إذا كان `Uncapped > Cap`.

إذا تساوى الرقم مع الحد، فالعلامة `false`.

</div>

### PayslipDto fields

| Field | Meaning |
|---|---|
| `EmployeeId`, `EmployeeName`, `Department` | هوية الموظف |
| `PayrollMonth` | الشهر بصيغة `yyyy-MM` |
| `BaseSalary` | الأساسي بعد التقريب |
| `Allowances`, `TotalAllowances` | البدلات مفصلة والإجمالي |
| `GrossSalary` | الإجمالي |
| `TaxableIncome` | الدخل الخاضع للضريبة |
| `TaxBreakdown` | كل شريحة مع المبلغ والضريبة |
| `TotalIncomeTax` | إجمالي الضريبة |
| `InsuranceRate`, `InsuranceBasis`, `InsuranceCap` | بيانات التأمين |
| `InsuranceCapReached` | هل وصلنا للحد؟ |
| `SocialInsurance` | قيمة التأمين |
| `OtherDeductions`, `TotalOtherDeductions` | الخصومات |
| `NetSalary` | الصافي |

### Why marginal tax?

```mermaid
flowchart LR
    classDef a fill:#E3F2FD,stroke:#1565C0;
    classDef b fill:#E8F5E9,stroke:#2E7D32;
    I["Income 23,200"]:::a --> B1["0-10,000 => 0%"]:::b
    I --> B2["10,000-20,000 => 1,000"]:::b
    I --> B3["20,000+ => 640"]:::b
    B1 --> T["Total 1,640"]:::b
    B2 --> T
    B3 --> T
```

<div dir="rtl">

لو حسبنا 20% على كل الدخل لكانت الضريبة `4,640`.

هذا خطأ كبير.

الضريبة التراكمية تحسب كل شريحة على حدة.

</div>

### Alternatives

| Approach | Pros | Cons | Verdict |
|---|---|---|---|
| Pure calculator | سريع، قابل للاختبار، بلا تبعيات | يحتاج ضبط صحة الإعدادات | **Chosen** |
| Calc in DB stored procedure | قريب من البيانات | صعب الاختبار، منطق مخفي | مرفوض |
| Calc in frontend | استجابة فورية | غير موثوق، قابل للتلاعب | مرفوض |
| 3rd-party payroll engine | ميزات كثيرة | معقد ومكلف لهذا النطاق | future |

---

## 12) Money and rounding | المال والتقريب

<div dir="rtl">

### لماذا `decimal`؟

لأن المال يعتمد على الأساس 10.

`double` يخزن أرقامًا ثنائية.

قد ينتج `0.30000000000000004`.

هذا غير مقبول في الرواتب.

### قاعدة التقريب

- كل مكون مالي يُقرب مرة واحدة.
- عدد الخانات العشرية: 2.
- طريقة التقريب: `MidpointRounding.AwayFromZero`.
- الصافي يُحسب من القيم المقربة النهائية.

### لماذا مرة واحدة؟

لأن التقريب المتكرر يسبب فروقًا صغيرة.

هذه الفروق تتراكم وتكسر التسوية.

</div>

### Rounding rule

```text
Money(x) = Math.Round(x, 2, MidpointRounding.AwayFromZero)
Net = Money(Gross) - Money(Tax) - Money(Insurance) - Money(Deductions)
```

### Comparison

| Type | Good for | Bad for | Decision |
|---|---|---|---|
| `decimal` | الأموال والفواتير والرواتب | الحوسبة العلمية عالية الأداء | **Chosen** |
| `double` | الرسوم والعلوم | الدقة العشرية | Rejected |
| `int` cents | أنظمة مالية ضخمة | يحتاج تحويلًا وعرضًا يدويًا | Alternative |
| `float` | رسوم ثلاثية الأبعاد | أي عمل مالي | Rejected |

### Reconciliation test

<div dir="rtl">

الاختبارات تتأكد أن:

- كل حقل مالي له خانتان عشريتان على الأكثر.
- الإجماليات تساوي مجموع التفاصيل.
- الصافي يساوي المعادلة بالضبط.
- التقريب عند `0.005` يذهب إلى الأعلى.

</div>

---

## 13) Database, EF Core, migrations, seed | قاعدة البيانات

<div dir="rtl">

### لماذا `SQL Server` و `EF Core`؟

لأن البيانات علائقية.

الموظفون والمستخدمون والأدوار والصلاحيات مرتبطة ببعضها.

`EF Core` يسهل:

- الـ CRUD.
- الـ Migrations.
- إعداد العلاقات والفهارس.
- تتبع التغييرات.

### لماذا Migrations؟

لأنها تجعل تغيير قاعدة البيانات جزءًا من الكود.

نفس البنية يمكن إعادة بنائها في أي بيئة.

### لماذا Seed؟

حتى لا تبدأ بقاعدة فارغة.

يوجد 14 موظفًا تجريبيًا.

ويوجد مستخدمان تجريبيان.

</div>

### Tables

| Table | Purpose |
|---|---|
| `Employees` | بيانات الموظفين |
| `AppUsers` | حسابات الدخول و hash/salt |
| `Roles` | الأدوار |
| `Permissions` | الصلاحيات |
| `RolePermissions` | علاقة Roles ↔ Permissions |
| `UserRoles` | علاقة AppUsers ↔ Roles |
| `Modules` | تجميعات الصفحات |
| `Pages` | صفحات النظام |
| `UserActivityLogs` | سجل عمليات الإدارة |

### Employees columns

| Column | Type | Notes |
|---|---|---|
| `Id` | `int` identity | PK |
| `FullName` | `nvarchar(100)` | required |
| `Email` | `nvarchar(254)` | unique index |
| `JobTitle` | `nvarchar(100)` | required |
| `Department` | `nvarchar(100)` | indexed |
| `HireDate` | `date` | required |
| `BaseMonthlySalary` | `decimal(18,2)` | check `> 0` |
| `Status` | `nvarchar(20)` | stored as string, check constraint |
| `CreatedAtUtc` | `datetime2` | required |
| `UpdatedAtUtc` | `datetime2` | required |

Constraints:

```text
UX_Employees_Email
IX_Employees_Department
CK_Employees_BaseMonthlySalary_Positive
CK_Employees_Status_Valid
```

### AppUsers columns

| Column | Type | Notes |
|---|---|---|
| `Id` | `int` identity | PK |
| `Username` | `nvarchar(100)` | unique index |
| `DisplayName` | `nvarchar(150)` | required |
| `PasswordHash` | `nvarchar(512)` | PBKDF2 |
| `PasswordSalt` | `nvarchar(512)` | random salt |
| `IsActive` | `bit` | account enabled |
| `EmployeeId` | `int` nullable | FK to Employees, RESTRICT |
| `CreatedAtUtc` | `datetime2` | required |
| `UpdatedAtUtc` | `datetime2` | required |

### RBAC columns summary

| Table | Key columns | Constraints |
|---|---|---|
| `Roles` | `Name`, `Description`, `IsSystem` | `UX_Roles_Name` |
| `Permissions` | `Code`, `Name`, `Description`, `Module` | `UX_Permissions_Code` |
| `RolePermissions` | `RoleId`, `PermissionId` | composite PK, 2 FKs |
| `UserRoles` | `UserId`, `RoleId` | composite PK, 2 FKs |
| `Modules` | `Code`, `Name`, `Description` | `UX_Modules_Code` |
| `Pages` | `ModuleId`, `Code`, `Name`, `Route` | `UX_Pages_Code`, FK CASCADE |
| `UserActivityLogs` | `UserId`, `Username`, `Action`, `EntityType`, `EntityId`, `Details`, `CreatedAtUtc` | FK SET NULL, indexes on time and user |

### ERD

```mermaid
erDiagram
    EMPLOYEES ||--o{ APPUSERS : "optional link"
    APPUSERS ||--o{ USERROLES : has
    ROLES ||--o{ USERROLES : assigned
    ROLES ||--o{ ROLEPERMISSIONS : has
    PERMISSIONS ||--o{ ROLEPERMISSIONS : granted
    MODULES ||--o{ PAGES : contains
    APPUSERS ||--o{ USERACTIVITYLOGS : creates
```

### Migration story

| Migration | What it did |
|---|---|
| `AddAppUsers` | أضاف جدول المستخدمين بعمود `Role` قديم |
| `AddRbacAndAdmin` | أضاف كل جداول RBAC، نسخ قيم `Role` إلى `UserRoles`، ثم حذف العمود القديم والقيود |

<div dir="rtl">

لماذا نسخنا القيم قبل الحذف؟

لأن المستخدمين الحاليين يجب ألا يفقدوا أدوارهم.

هذا هو `data migration` داخل نفس الـ migration.

</div>

### Seeded demo users

| Username | Password | Role | Employee link |
|---|---|---|---|
| `hr` | `Demo.HR.2026!` | HR | none |
| `emp` | `Demo.Employee.2026!` | Employee | `ahmed.tarek@example.com` |

<div dir="rtl">

كلمات المرور ليست مخزنة كنص.

يتم تخزين `PasswordHash` و `PasswordSalt`.

الدخول يتم بمقارنة PBKDF2.

</div>

### EF vs alternatives

| Option | Pros | Cons | Verdict |
|---|---|---|---|
| EF Core | إنتاجية عالية، migrations، tracks | يحتاج ضبط أداء | **Chosen** |
| Dapper | أداء عالٍ وتحكم SQL | SQL أكثر يدويًا | بديل للتقارير |
| ADO.NET | تحكم كامل | كود كثير | غير مناسب |

### Collation note

<div dir="rtl">

البحث بالاسم يعتمد على `Collation` في `SQL Server`.

الإعداد الافتراضي غالبًا غير حساس لحالة الأحرف.

إذا احتجنا بحثًا عربيًا متقدمًا، نحتاج collation مناسب أو `Normalization`.

</div>

---

## 14) Authentication | المصادقة

<div dir="rtl">

### ما الذي تم تنفيذه؟

تسجيل دخول باسم مستخدم وكلمة مرور.

المستخدمون محفوظون في `AppUsers`.

كلمة المرور محفوظة كـ PBKDF2 hash + salt.

وعند النجاح يتم إصدار `JWT`.

### لماذا JWT؟

لأن الواجهة تطبيق SPA.

والخادم API بدون جلسات حالة.

التوكن يُرسل في كل طلب.

### ما الذي يحمله التوكن؟

- `sub` و `uid`.
- `username`.
- `jti`.
- `employeeId`.
- الأدوار.
- الصلاحيات.

</div>

### Login flow

```mermaid
sequenceDiagram
    participant U as User
    participant FE as React
    participant API as AuthController
    participant DB as AppUsers
    U->>FE: username + password
    FE->>API: POST /api/auth/login
    API->>DB: Find by normalized username
    DB-->>API: Hash + Salt + Roles + Permissions
    API->>API: PBKDF2 verify
    API->>API: Generate HMAC-SHA256 JWT
    API-->>FE: LoginResponse
    FE->>FE: Store token + session
    FE->>API: Authorization: Bearer <token>
    API-->>FE: 200 / 401 / 403
```

### PBKDF2 settings

| Setting | Value |
|---|---:|
| Hash algorithm | SHA-256 |
| Iterations | 100,000 |
| Key size | 32 bytes |
| Salt size | 16 bytes |
| Encoding | Base64 |
| Comparison | fixed-time |

<div dir="rtl">

### لماذا salt عشوائي؟

لأن مستخدمين بنفس كلمة المرور يجب ألا يكون لهما نفس الـ hash.

هذا يمنع هجمات القواعد الجاهزة `Rainbow Tables`.

### لماذا 100,000 تكرار؟

لإبطاء محاولات تخمين كلمة المرور.

</div>

### JWT validation settings

| Setting | Value |
|---|---|
| Scheme | `Bearer` |
| Validate issuer | true |
| Validate audience | true |
| Validate lifetime | true |
| Validate signing key | true |
| Clock skew | `TimeSpan.Zero` |
| Role claim type | `ClaimTypes.Role` |
| Algorithm | HMAC-SHA256 |
| Expiry | 60 minutes default |
| Issuer | `EmployeeManagement.Api` |
| Audience | `EmployeeManagement.Client` |

### AuthOptions validation

```text
Key.Length >= 32
ExpiryMinutes between 1 and 1440
```

<div dir="rtl">

إذا كانت المفاتيح غير صحيحة، فالتطبيق لا يعمل.

هذا أفضل من running بكلمات سر ضعيفة.

</div>

### LoginResponse

| Field | Meaning |
|---|---|
| `Token` | JWT |
| `TokenType` | `Bearer` |
| `ExpiresAt` | وقت الانتهاء |
| `UserId` | معرف المستخدم |
| `Username` | اسم المستخدم |
| `DisplayName` | الاسم المعروض |
| `Roles` | الأدوار |
| `Permissions` | الصلاحيات |
| `EmployeeId` | رابط الموظف إن وجد |

### Auth alternatives

| Option | Pros | Cons | When |
|---|---|---|---|
| JWT | بسيط، مناسب لـ SPA | إلغاء التوكن أصعب | **Chosen** |
| Cookie session | إلغاء أسهل | CSRF + إعدادات cookie | تطبيقات ويب تقليدية |
| ASP.NET Identity | نظام كامل | أكبر وأثقل | نظام مستخدمين متكامل |
| OAuth / OpenIddict | معيار SSO | تعقيد أعلى | عدة عملاء و SSO |

---

## 15) Authorization and RBAC | التفويض والصلاحيات

<div dir="rtl">

### الفرق بين المصادقة والتفويض؟

المصادقة: من أنت؟

التفويض: ماذا يسمح لك أن تفعل؟

### الأدوار الموجودة

- `HR`: وصول كامل.
- `Employee`: كشف الراتب الخاص به فقط.

### أين يُفرض التفويض؟

على الخادم.

إخفاء الأزرار في الواجهة ليس أمانًا.

أي عميل يمكنه استدعاء API مباشرة.

### القواعد

- كل endpoints الموظفين تتطلب `HR`.
- لوحة الإدارة تتطلب `HR`.
- كشف الراتب يسمح لـ `HR` أو صاحب الموظف.
- الملكية تُتحقق من claim `employeeId`.

</div>

### Authorization matrix

| Endpoint | HR | Employee |
|---|---|---|
| `GET /api/employees` | Yes | No |
| `GET /api/employees/{id}` | Yes | No |
| `POST /api/employees` | Yes | No |
| `PUT /api/employees/{id}` | Yes | No |
| `DELETE /api/employees/{id}` | Yes | No |
| `GET /api/employees/departments` | Yes | No |
| `GET /api/employees/{id}/payslip` | Yes | Only own `employeeId` |
| `/api/admin/*` | Yes | No (403) |

### Payslip ownership check

```csharp
if (!User.IsInRole("HR") && !OwnsEmployee(id))
{
    return Forbid();
}
```

```csharp
var claim = User.FindFirst("employeeId")?.Value;
return int.TryParse(claim, out var claimedId) && claimedId == id;
```

### Permission codes

| Code | Module | HR | Employee |
|---|---|---|---:|
| `employees.read` | Employees | Yes | No |
| `employees.write` | Employees | Yes | No |
| `payroll.read` | Payroll | Yes | Yes |
| `users.read` | Admin | Yes | No |
| `users.write` | Admin | Yes | No |
| `roles.read` | Admin | Yes | No |
| `activity.read` | Admin | Yes | No |

<div dir="rtl">

ملاحظة تقنية مهمة:

الصلاحيات محفوظة في التوكن وتُعرض في `LoginResponse`.

لكن التفويض الفعلي يعتمد على الأدوار + فحص الملكية.

لا يوجد `Policy` مخصص لكل صلاحية بعد.

هذا تطوير مستقبلي.

</div>

### 401 vs 403

| Code | Meaning | Example |
|---:|---|---|
| 401 | لا يوجد توكن صالح | توكن منتهي |
| 403 | التوكن صالح لكن الصلاحية غير كافية | `emp` يستدعي `/api/admin/users` |

```mermaid
flowchart TD
    classDef a fill:#E3F2FD,stroke:#1565C0;
    classDef ok fill:#E8F5E9,stroke:#2E7D32;
    classDef no fill:#FFEBEE,stroke:#C62828;
    R["Request"]:::a --> T{"Valid token?"}:::a
    T -->|"No"| P401["401 ProblemDetails"]:::no
    T -->|"Yes"| ROLE{"Role allowed?"}:::a
    ROLE -->|"No"| P403["403 ProblemDetails"]:::no
    ROLE -->|"Yes"| OK["Handler"]:::ok
```

---

## 16) Admin dashboard | لوحة الإدارة

<div dir="rtl">

### ما هي؟

صفحة React مخصصة لدور `HR`.

المسار: `/admin/users`.

الواجهة تستدعي `/api/admin/*`.

الخادم يرفض أي مستخدم ليس `HR`.

### ماذا تستطيع؟

- عرض المستخدمين.
- إنشاء مستخدم.
- تعديل مستخدم.
- تغيير كلمة المرور.
- تفعيل أو تعطيل الحساب.
- ربط المستخدم بموظف.
- تعيين الأدوار.
- عرض الأدوار والصلاحيات.
- عرض آخر 20 عملية.

</div>

### Admin endpoints

| Verb | Route | Purpose |
|---|---|---|
| GET | `/api/admin/users` | قائمة المستخدمين |
| GET | `/api/admin/users/{id}` | تفاصيل مستخدم |
| POST | `/api/admin/users` | إنشاء مستخدم |
| PUT | `/api/admin/users/{id}` | تعديل مستخدم |
| GET | `/api/admin/roles` | الأدوار مع صلاحياتها |
| GET | `/api/admin/permissions` | كل الصلاحيات |
| GET | `/api/admin/activity?take=100` | سجل النشاط |

### AdminService rules

```text
Username: 3..100 chars, unique case-insensitive
DisplayName: 3..150 chars
Password: required on create, >= 8 chars
NewPassword: optional on update, >= 8 chars if present
RoleIds: at least one, all must exist
EmployeeId: must exist and not be linked to another user
Roles are replaced on update
Create/update write UserActivityLog
```

### Activity log values

| Action | EntityType | EntityId | Details |
|---|---|---|---|
| `seed` | `System` | `rbac` | `Seeded default demo users.` |
| `create` | `User` | user id | `Created user {username}` |
| `update` | `User` | user id | `Updated user {username}` |

### Dashboard flow

```mermaid
flowchart TD
    classDef ui fill:#E3F2FD,stroke:#1565C0;
    classDef api fill:#E8F5E9,stroke:#2E7D32;
    classDef db fill:#FFF3E0,stroke:#EF6C00;
    HR["HR user"]:::ui --> PAGE["AdminUsersPage"]:::ui
    PAGE --> U["GET /api/admin/users"]:::api
    PAGE --> R["GET /api/admin/roles"]:::api
    PAGE --> A["GET /api/admin/activity?take=20"]:::api
    U --> DB[("SQL Server")]:::db
    R --> DB
    A --> DB
    PAGE --> FORM["Create / Edit modal"]:::ui
    FORM --> POST["POST / PUT /api/admin/users"]:::api
    POST --> DB
```

### Before / After

| Before | After |
|---|---|
| المستخدمون في `appsettings`. | المستخدمون في `AppUsers`. |
| دور واحد لكل مستخدم في عمود `Role`. | أدوار متعددة عبر `UserRoles`. |
| لا يوجد سجل نشاط. | `UserActivityLogs` يسجل الإنشاء والتعديل. |
| لا توجد واجهة إدارة. | لوحة `HR` كاملة. |

---

## 17) Error handling and RFC 7807 | معالجة الأخطاء

<div dir="rtl">

### المشكلة قبل التوحيد؟

كل endpoint كان يمكن أن يرجع شكل خطأ مختلف.

هذا يربك الواجهة.

ويصعب الدعم والتصحيح.

### الحل؟

استخدام `ProblemDetails`.

و`ValidationProblemDetails`.

و Content-Type = `application/problem+json`.

### لماذا RFC 7807؟

لأنه معيار.

يجعل الخطأ قابلًا للقراءة آليًا.

ويحتوي على `traceId` للربط بالسجلات.

</div>

### Standard shape

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Employee not found.",
  "status": 404,
  "detail": "Employee with id '99' was not found.",
  "instance": "/api/employees/99",
  "traceId": "0HN..."
}
```

### Validation shape

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "detail": "See the errors field for details.",
  "errors": {
    "fullName": ["Full name must contain at least two words of letters, separated by a single space."],
    "email": ["Email format is invalid."]
  },
  "traceId": "0HN..."
}
```

### Exception mapping

| Exception | Status | Title |
|---|---:|---|
| `DuplicateEmailException` | 409 | `Email already in use.` |
| `ValidationException` | 400 | `One or more validation errors occurred.` |
| `UnauthorizedException` | 401 | `Authentication failed.` |
| `EmployeeNotFoundException` | 404 | `Employee not found.` |
| `NotFoundException` | 404 | `Not found.` |
| `ConflictException` | 409 | `Conflict.` |
| `InactiveEmployeeException` | 409 | `Employee is inactive.` |
| `InvalidPayrollConfigurationException` | 500 | `Payroll configuration is invalid.` |
| `DbUpdateException` | 409 | `The request conflicts with an existing record.` |
| `DomainException` | 400 | `The request could not be processed.` |
| Other | 500 | `An unexpected error occurred.` |

### Middleware responsibilities

| Middleware | Job |
|---|---|
| `ExceptionHandlingMiddleware` | catches exceptions → ProblemDetails |
| `ProblemStatusMiddleware` | rewrites 401/403 → ProblemDetails |
| `InvalidModelStateResponseFactory` | model binding errors → 400 |
| `UseSerilogRequestLogging` | logs method/path/status/elapsed |

<div dir="rtl">

### لماذا `ProblemStatusMiddleware`؟

لأن `ASP.NET` يرجع 401/403 بجسم فارغ.

الواجهة تريد نفس شكل الخطأ دائمًا.

هذا الـ middleware يحافظ على الهيدرات ويستبدل الجسم.

</div>

---

## 18) Structured logging | السجلات المنظمة

<div dir="rtl">

### المشكلة في اللوج العادي؟

النص الحر مثل:

`User logged in`

لا يمكن البحث فيه بسهولة.

ولا يمكن تحليله آليًا.

### الحل؟

`Serilog` مع خصائص منظمة.

كل حدث له خصائص مثل:

- `Username`
- `Roles`
- `EmployeeId`
- `StatusCode`
- `Elapsed`
- `TraceId`
- `UserId`
- `ClientIp`

</div>

### Serilog setup

```text
MinimumLevel from Logging:MinimumLevel (default Information)
Enrich.FromLogContext()
Enrich.WithProperty("Application", "EmployeeManagement")
WriteTo.Console with custom output template
```

### Output template

```text
[{Timestamp:o} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}
```

### Request logging

```text
HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms
```

### Enrichers

| Property | Source |
|---|---|
| `UserId` | `ClaimTypes.NameIdentifier` or `anonymous` |
| `ClientIp` | `RemoteIpAddress` or `unknown` |
| `Application` | constant `EmployeeManagement` |

### Example logs

```text
[2026-11-28T10:00:00Z INF] Login succeeded for {Username} with roles {Roles} and employee {EmployeeId}.
[2026-11-28T10:00:01Z INF] Employee created with {EmployeeId}, email {Email} and department {Department}.
[2026-11-28T10:00:02Z WRN] User is not allowed to view employee {EmployeeId}.
[2026-11-28T10:00:03Z INF] HTTP GET /api/employees responded 200 in 12.3456 ms
```

### Alternatives

| Option | Verdict |
|---|---|
| `Console.WriteLine` | مرفوض للإنتاج |
| Default `ILogger` | جيد، لكن Serilog أسهل في الـ sinks |
| Serilog | **Chosen** |
| OpenTelemetry + ELK | ممتاز للمقاييس الكبيرة، زائد هنا |

---

## 19) Health check | فحص الصحة

<div dir="rtl">

### ما هو؟

نقطة `GET /health`.

تخبرنا هل التطبيق يعمل.

وهل يستطيع الاتصال بقاعدة البيانات.

### لماذا؟

تستخدمها:

- Docker.
- Kubernetes.
- Load balancer.
- أنظمة المراقبة.

### لماذا هي عامة؟

لأنها لا تحتوي بيانات سرية.

وفحص الجاهزية يجب ألا يحتاج توكن.

</div>

### Implementation

```csharp
builder.Services
    .AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database");

app.MapHealthChecks("/health");
```

```csharp
await scope.ServiceProvider
    .GetRequiredService<AppDbContext>()
    .Database.CanConnectAsync(cancellationToken);
```

### Responses

| DB state | Status | Body |
|---|---:|---|
| Connected | 200 | `Healthy` |
| Not connected | 503 | `Unhealthy` |
| Exception | 503 | `Unhealthy` + exception text |

### Health flow

```mermaid
flowchart LR
    classDef ok fill:#E8F5E9,stroke:#2E7D32;
    classDef bad fill:#FFEBEE,stroke:#C62828;
    P["Docker / Probe"] --> H["GET /health"]
    H --> C["DatabaseHealthCheck"]
    C --> DB[("SQL Server")]
    DB -->|"CanConnect = true"| OK["Healthy 200"]:::ok
    DB -->|"false / exception"| BAD["Unhealthy 503"]:::bad
```

<div dir="rtl">

### لماذا `IServiceScopeFactory`؟

لأن `HealthCheck` يعمل خارج نطاق طلب عادي.

إنشاء scope يدويًا يمنع تسرب الـ `DbContext`.

</div>

---

## 20) Docker deep dive | دوكر بالتفصيل

<div dir="rtl">

### المشكلة قبل Docker؟

كل مطور يحتاج تثبيت:

- .NET SDK.
- Node.
- SQL Server.
- إعدادات بيئة.

وقد يعمل على جهاز ولا يعمل على آخر.

### الحل؟

صورتان مع `docker-compose.yml`.

صورة للـ API.

وصورة للواجهة مع `nginx`.

### لماذا multi-stage؟

لأن صورة البناء كبيرة.

وصورة التشغيل يجب أن تكون صغيرة.

نبني في مرحلة، ثم ننسخ الناتج فقط.

</div>

### API Dockerfile stages

```mermaid
flowchart TD
    classDef b fill:#E3F2FD,stroke:#1565C0;
    classDef f fill:#E8F5E9,stroke:#2E7D32;
    A["sdk:10.0 build stage"]:::b --> B["WORKDIR /src"]:::b
    B --> C["COPY . ."]:::b
    C --> D["dotnet restore EmployeeManagement.slnx"]:::b
    D --> E["dotnet publish -c Release"]:::b
    E --> F["aspnet:10.0 final stage"]:::f
    F --> G["apt-get install curl"]:::f
    G --> H["useradd appuser + chown /app"]:::f
    H --> I["USER appuser"]:::f
    I --> J["ENV 8080 + HEALTHCHECK"]:::f
    J --> K["ENTRYPOINT dotnet API.dll"]:::f
```

### Why curl?

<div dir="rtl">

نحتاج أداة داخل الحاوية لتنفيذ فحص الصحة.

`curl` يرسل طلبًا إلى `http://localhost:8080/health`.

</div>

### Why non-root?

<div dir="rtl">

التطبيق لا يحتاج صلاحيات root.

تشغيله بمستخدم عادي يقلل الخطر.

</div>

### The real Docker bug and fix

<div dir="rtl">

المشكلة التي ظهرت في `CI` كانت:

`adduser: not found`

السبب:

صورة `aspnet:10.0` مبنية على `Ubuntu Noble`.

أداة `adduser` غير موجودة فيها.

أداة `useradd` موجودة.

الحل:

استبدلنا `adduser` بـ `useradd --user-group --create-home appuser`.

وتم التحقق ببناء حقيقي في `CI`.

</div>

```dockerfile
RUN useradd --user-group --create-home appuser \
    && chown -R appuser:appuser /app
USER appuser
```

### Frontend Dockerfile

```text
node:22-alpine  → npm ci → npm run build
nginx:1.27-alpine → copy nginx.conf + dist → EXPOSE 80
```

### nginx.conf

| Location | Behavior |
|---|---|
| `/api/` | `proxy_pass http://api:8080/api/` |
| `/health` | `proxy_pass http://api:8080/health` |
| `/` | `try_files ... /index.html` for SPA |

### Compose services

| Service | Image / build | Port | Notes |
|---|---|---:|---|
| `sqlserver` | `mssql/server:2022-latest` | 1433 | volume + healthcheck |
| `api` | root `Dockerfile` | 5080:8080 | waits for DB healthy |
| `frontend` | `frontend/Dockerfile` | 3000:80 | proxies `/api` |

### Compose environment

| Variable | Value |
|---|---|
| `ACCEPT_EULA` | `Y` |
| `MSSQL_SA_PASSWORD` | dev password |
| `ConnectionStrings__DefaultConnection` | `Server=sqlserver;...` |
| `Auth__Key` | dev signing key |
| `Auth__Issuer` | `EmployeeManagement.Api` |
| `Auth__Audience` | `EmployeeManagement.Client` |
| `Auth__ExpiryMinutes` | `60` |
| `Database__AutoMigrate` | `true` |
| `Database__Seed` | `true` |
| `Cors__AllowedOrigins__0` | `http://localhost:5173` |
| `Cors__AllowedOrigins__1` | `http://localhost:3000` |

### Commands

```bash
docker compose config --quiet
docker compose up --build
docker compose down
docker compose down -v
```

### Alternatives

| Option | When |
|---|---|
| Docker Compose | **Chosen** — محلي وتقييم |
| Kubernetes | إنتاج كبير وتوسع |
| Local install only | بسيط لكن غير قابل للتكرار |

---

## 21) CI pipeline | خط التكامل المستمر

<div dir="rtl">

### ما فائدة CI؟

بدل الاعتماد على "اشتغل عندي"،

كل `push` و `pull request` يُختبر تلقائيًا.

### الملف؟

`.github/workflows/ci.yml`

### لماذا ثلاث وظائف منفصلة؟

لأن كل جزء له أدوات مختلفة.

الخلفية تستخدم `dotnet`.

الواجهة تستخدم `node`.

الدوكر يستخدم `docker`.

التوازي يسرع النتيجة.

</div>

### CI flow

```mermaid
flowchart TD
    classDef t fill:#E3F2FD,stroke:#1565C0;
    classDef s fill:#E8F5E9,stroke:#2E7D32;
    P["Push / PR"]:::t --> B["Backend job"]:::s
    P --> F["Frontend job"]:::s
    P --> D["Docker job"]:::s
    B --> B1["restore → build → test"]:::s
    F --> F1["npm ci → build → lint"]:::s
    D --> D1["compose config → build API → build frontend"]:::s
```

### Jobs

| Job | Steps |
|---|---|
| `backend` | `dotnet restore`, `dotnet build --no-restore`, `dotnet test --no-build` |
| `frontend` | `npm ci`, `npm run build`, `npm run lint` |
| `docker` | `docker compose config --quiet`, build both images |

### Triggers

```yaml
on:
  push:
    branches: [master, main]
  pull_request:
```

### What CI actually caught

<div dir="rtl">

الـ CI كشف خطأ حقيقيًا في صورة الـ API.

الخطأ كان `adduser: not found`.

تم تشخيصه بسحب سجل البناء من وظيفة مؤقتة.

ثم تم إصلاحه وتأكيد نجاح البناء.

هذا مثال عملي على قيمة الـ CI.

</div>

### Future improvements

- Cache NuGet packages.
- Cache Docker layers.
- Add integration tests with SQL container.
- Add `npm audit`.
- Add code coverage upload.

---

## 22) Frontend step by step | الواجهة خطوة بخطوة

<div dir="rtl">

### الخطوة 1: إنشاء المشروع

تم إنشاء مشروع `Vite` بـ `React` و `TypeScript`.

الـ `package.json` يحتوي على:

- `dev`: `vite`
- `build`: `tsc -b && vite build`
- `lint`: `oxlint`

### الخطوة 2: إعداد TypeScript

- `tsconfig.json`solution references.
- `tsconfig.app.json` للكود.
- `tsconfig.node.json` لإعداد `vite`.
- `strict` مفعّل.
- `noUnusedLocals` مفعّل.

### الخطوة 3: نقطة الدخول

`main.tsx` يركب:

- `StrictMode`.
- `AuthProvider`.
- `App`.
- ملف التنسيقات العام.

### الخطوة 4: المسارات

- `/login` عام.
- `/` يعيد التوجيه إلى `/payroll`.
- `/employees` لـ `HR`.
- `/payroll` لكل مستخدم مسجل.
- `/admin/users` لـ `HR`.

### الخطوة 5: الجلسة

- التوكن يُحفظ في `localStorage`.
- الجلسة تُحفظ في `localStorage`.
- عند `401` يُمسح التوكن.
- يُطلق حدث `auth:expired`.

### الخطوة 6: عميل API

- Base URL من `VITE_API_BASE_URL`.
- الافتراضي `http://localhost:5080`.
- كل طلب يضيف `Authorization: Bearer`.
- الأخطاء تُحوّل إلى `ApiError`.

### الخطوة 7: الصفحات

- `LoginPage`.
- `EmployeesPage`.
- `PayrollPage`.
- `AdminUsersPage`.

### الخطوة 8: المكونات

- `Layout`.
- `Modal`.
- `Pagination`.
- `StatusBadge`.
- `Spinner`.
- `FormField`.
- `ErrorAlert`.
- `EmptyState`.
- `Icons`.

### الخطوة 9: ميزات الموظفين

- `EmployeeForm`.
- `EmployeeTable`.
- `DeleteEmployeeDialog`.

### الخطوة 10: ميزة الرواتب

- `PayslipView`.
- عرض مفصل للبدلات والخصومات والضرائب.

</div>

### Frontend structure

| Path | Role |
|---|---|
| `src/main.tsx` | Entry point |
| `src/App.tsx` | Routes |
| `src/auth/*` | Context, guard, token |
| `src/api/*` | API wrappers |
| `src/types/api.ts` | DTO types |
| `src/components/*` | Shared UI |
| `src/features/employees/*` | Employee feature |
| `src/features/payroll/*` | Payslip view |
| `src/hooks/useDebouncedValue.ts` | Search debounce |
| `src/utils/format.ts` | Money/date formatting |
| `src/styles/global.css` | Hand-written CSS |

### API base URL

```ts
const API_BASE_URL =
  (import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5080')
    .replace(/\/+$/, '');
```

### Auth state

| Function | Meaning |
|---|---|
| `login()` | استدعاء API وتخزين الجلسة |
| `logout()` | مسح التوكن والجلسة |
| `isAuthenticated` | هل يوجد جلسة؟ |
| `isHr` | هل الدور `HR`؟ |
| `hasPermission()` | فحص صلاحية من التوكن |

<div dir="rtl">

ملاحظة:

`hasPermission` متوفر لكن لا يوجد مستهلك له حاليًا.

القرار الحقيقي يبقى على الخادم.

</div>

### Route guards

```mermaid
flowchart TD
    classDef a fill:#E3F2FD,stroke:#1565C0;
    classDef ok fill:#E8F5E9,stroke:#2E7D32;
    classDef no fill:#FFEBEE,stroke:#C62828;
    R["Route request"]:::a --> A{"Authenticated?"}:::a
    A -->|"No"| L["Redirect /login"]:::no
    A -->|"Yes"| H{"Requires HR?"}:::a
    H -->|"No"| P["Render page"]:::ok
    H -->|"Yes"| HR{"Role = HR?"}:::a
    HR -->|"Yes"| P
    HR -->|"No"| R2["Redirect /payroll"]:::no
```

### Employee form rules (frontend mirror)

| Field | Frontend rule |
|---|---|
| `fullName` | required, 3–100, two words, letters/`'`/`-` |
| `email` | required, 254 max, no whitespace, no `..` |
| `jobTitle` | required, 2–100, limited chars |
| `department` | required, 2–100, limited chars |
| `hireDate` | required, not future, >= 1900-01-01 |
| `baseMonthlySalary` | > 0, <= 1,000,000,000, max 2 decimals |
| `status` | `Active` / `Inactive` only |

<div dir="rtl">

الواجهة تستخدم `noValidate`.

التحقق مكتوب في دالة `validate()`.

أخطاء الخادم تُعرض inline بعد تحويل مفاتيح `errors`.

</div>

### Search debounce

```text
user types → 350 ms wait → GET /api/employees?search=...
```

<div dir="rtl">

الهدف تقليل الطلبات.

بدل طلب لكل حرف، نرسل طلبًا واحدًا بعد التوقف.

</div>

### Employee table actions

| Action | Result |
|---|---|
| Payslip | `/payroll?employeeId={id}` |
| Edit | فتح `Modal` مع `EmployeeForm` |
| Delete | فتح `DeleteEmployeeDialog` |

### PayrollPage behavior

| Role | Behavior |
|---|---|
| HR | اختيار أي موظف + `?employeeId=` |
| Employee | مُثبّت على `employeeId` من الجلسة |

<div dir="rtl">

الواجهة لا تحسب الراتب أبدًا.

كل الأرقام تأتي من API.

هذا يمنع اختلاف الحساب بين العميل والخادم.

</div>

### Styling

| Token | Value |
|---|---|
| `--bg` | `#f4f6fb` |
| `--surface` | `#ffffff` |
| `--primary` | `#4f46e5` |
| `--danger` | `#dc2626` |
| `--success` | `#15803d` |
| `--warning` | `#b45309` |
| Font | `Segoe UI`, `Inter`, system fonts |

<div dir="rtl">

التنسيقات مكتوبة يدويًا بـ CSS.

لا يوجد framework للواجهة.

يوجد تصميم متجاوب عند `960px` و `760px`.

</div>

### Accessibility details

- `Modal` له `role="dialog"` و `aria-modal`.
- الإغلاق بـ `Escape`.
- `Spinner` له `role="status"` و `aria-live`.
- `FormField` يربط الخطأ بـ `aria-describedby` ضمنيًا عبر id.
- الأيقونات `aria-hidden`.

### Lint status

<div dir="rtl">

`npm run lint` يمر مع تحذيرات `set-state-in-effect`.

هذه تحذيرات غير حرجة.

يمكن معالجتها لاحقًا بتحويل الحالة إلى Derived State.

</div>

---

## 23) Testing strategy | استراتيجية الاختبارات

<div dir="rtl">

### ما النوع الموجود؟

`Unit Tests` باستخدام `xUnit`.

العدد الحالي: **138 اختبار ناجح**.

### لماذا Unit Tests؟

لأنها سريعة.

وتختبر القواعد مباشرة.

ولا تحتاج قاعدة بيانات أو شبكة.

### كيف تحققنا من العزلة؟

استخدمنا:

- `FixedClock`.
- `FakeEmployeeRepository`.
- `FakeUserStore`.
- `FakeTokenGenerator`.
- `FixedPayrollConfigurationProvider`.

</div>

### Test files

| File | Cases | Coverage |
|---|---:|---|
| `EmployeeValidatorTests` | 41 | الحقول، الأطوال، التعابير، البريد، التاريخ، الراتب |
| `EmployeeServiceTests` | 15 | الإنشاء، التعديل، الحذف، التكرار، الصفحات، الفلاتر |
| `PayrollCalculatorTests` | 28 | البدلات، الشرائح، التأمين، الخصومات، التقريب، التسوية |
| `PayrollConfigurationTests` | 17 | إعدادات غير صالحة وصحيحة |
| `PayrollMonthTests` | 18 | صيغة الشهر والحالات الخاطئة |
| `PayrollServiceTests` | 13 | موظف غير نشط، شهر خاطئ، إعدادات |
| `AuthServiceTests` | 6 | دخول HR و Employee، كلمات سر خاطئة، PBKDF2 |

### Test pyramid

```mermaid
flowchart TB
    classDef a fill:#E8F5E9,stroke:#2E7D32;
    classDef b fill:#FFF3E0,stroke:#EF6C00;
    classDef c fill:#FFEBEE,stroke:#C62828;
    E2E["E2E - future"]:::c
    INT["Integration - future"]:::b
    UNIT["Unit - 138 current"]:::a
    UNIT --> INT --> E2E
```

### Commands

```bash
dotnet test tests/EmployeeManagement.UnitTests/EmployeeManagement.UnitTests.csproj --nologo -v minimal
```

### Future tests

- Integration tests مع SQL Server حقيقي.
- Testcontainers.
- Playwright E2E.
- اختبارات مكونات React.

---

## 24) Security and secrets | الأمان والأسرار

<div dir="rtl">

### ما الذي تم مراعاته؟

- لا أسرار حقيقية في Git.
- كلمات المرور ليست نصًا واضحًا.
- مفتاح JWT يجب أن يكون 32 حرفًا على الأقل.
- التفويض على الخادم.
- `401` و `403` موحدان.
- `CORS` مضبوط على أصول معروفة.

### قبل الإنتاج

- غيّر `Auth__Key`.
- غيّر حسابات demo.
- استخدم Secret Manager.
- فعّل HTTPS.
- أضف Rate Limiting.
- أضف Refresh Token إن لزم.

</div>

### Security checklist

| Item | Status |
|---|---|
| PBKDF2 password hashing | Done |
| Random salt | Done |
| JWT signing | Done |
| Issuer / audience validation | Done |
| Key length validation | Done |
| Role authorization | Done |
| Ownership check | Done |
| RFC 7807 401/403 | Done |
| CORS allowlist | Done |
| Secrets in `.env.example` only | Done |
| HTTPS | Deployment concern |
| Rate limiting | Future |

---

## 25) Configuration reference | مرجع الإعدادات

### appsettings.json keys

| Key | Default |
|---|---|
| `ConnectionStrings:DefaultConnection` | localhost SQL Server |
| `Cors:AllowedOrigins` | `http://localhost:5173` |
| `Database:AutoMigrate` | `true` |
| `Database:Seed` | `true` |
| `Payroll:TaxBrackets` | 3 brackets |
| `Payroll:InsuranceRate` | `0.11` |
| `Payroll:InsuranceCap` | `2500` |
| `Payroll:Allowances` | `TRANSPORT`, `HOUSING` |
| `Payroll:OtherDeductions` | `LOAN` |
| `Auth:Key` | empty, must be overridden |
| `Auth:Issuer` | `EmployeeManagement.Api` |
| `Auth:Audience` | `EmployeeManagement.Client` |
| `Auth:ExpiryMinutes` | `60` |
| `Logging:MinimumLevel` | `Information` |

### Environment variable mapping

```text
Auth__Key  → Auth:Key
Cors__AllowedOrigins__0 → Cors:AllowedOrigins[0]
ConnectionStrings__DefaultConnection → ConnectionStrings:DefaultConnection
```

<div dir="rtl">

الشرطة المزدوجة `__` تستخدم بدل النقطتين في متغيرات البيئة.

</div>

### Dev vs Compose

| Setting | Dev | Compose |
|---|---|---|
| DB server | localhost | sqlserver |
| Auth key | dev key in appsettings.Development | env var |
| Frontend API | `http://localhost:5080` | `/api` via nginx |
| CORS | 5173 | 5173 + 3000 |

---

## 26) Assumptions, limits, future work | الافتراضات والحدود

<div dir="rtl">

### الافتراضات

- حذف الموظف نهائي وليس حذفًا ناعمًا.
- البحث بالاسم يعتمد على collation.
- المستخدم `emp` مرتبط بموظف موجود.
- إعدادات الرواتب تأتي من configuration.
- التوكن صالح لمدة ساعة.
- Demo users للتجربة فقط.

### الحدود الحالية

- لا يوجد Refresh Token.
- لا يوجد إلغاء فوري للتوكن.
- لا يوجد CRUD كامل للأدوار والصلاحيات من الواجهة.
- لا يوجد سجل لكل عمليات تسجيل الدخول.
- لا يوجد E2E tests.
- لا يوجد PDF export.

### عمل مستقبلي

- ASP.NET Identity أو OpenIddict.
- Refresh tokens.
- Soft delete + audit كامل.
- صلاحيات دقيقة بـ Policies.
- Integration tests بـ Testcontainers.
- Playwright E2E.
- Observability بـ OpenTelemetry.
- تصدير PDF و CSV.

</div>

---

## 27) Troubleshooting | استكشاف الأعطال

<div dir="rtl">

### المشكلة: `docker build` يفشل بـ `adduser: not found`

السبب:

صورة `aspnet:10.0` لا تحتوي `adduser`.

الحل:

استخدم `useradd`.

تم تطبيق الحل بالفعل.

### المشكلة: 401 عند كل الطلبات

تحقق من:

- وجود التوكن.
- أن `Auth__Key` لا يقل عن 32 حرفًا.
- أن التوكن لم ينتهي.

### المشكلة: 403 على `/api/admin`

المستخدم يجب أن يكون دوره `HR`.

المستخدم `emp` مرفوض بشكل صحيح.

### المشكلة: `/health` يرجع 503

تحقق من اتصال API بقاعدة البيانات.

تحقق من أن `sqlserver` صحي في Compose.

### المشكلة: لا توجد بيانات في الواجهة

تحقق من:

- `VITE_API_BASE_URL`.
- أن API يعمل على `5080`.
- أن CORS يسمح بمنشأ الواجهة.

### المشكلة: migration لا تعمل

تحقق من:

- connection string.
- أن SQL Server جاهز.
- سجلات بدء التشغيل.

</div>

---

## 28) Glossary and file map | المصطلحات وخريطة الملفات

### Glossary

| Term | Meaning |
|---|---|
| Domain | قواعد العمل الأساسية |
| Application | حالات الاستخدام |
| Infrastructure | تفاصيل التقنية والبيانات |
| DI | حقن الاعتماديات |
| RBAC | تفويض حسب الدور |
| JWT | توكن موقّع يحمل الهوية |
| PBKDF2 | طريقة اشتقاق مفتاح من كلمة المرور |
| RFC 7807 | شكل قياسي لأخطاء API |
| ProblemDetails | تنفيذ .NET لـ RFC 7807 |
| Payslip | كشف راتب شهري |
| Marginal tax | ضريبة تحسب لكل شريحة على حدة |
| Cap | حد أقصى |
| Reconciliation | تطابق الحسابات |

### File map

```text
src/
  EmployeeManagement.Domain/
    Entities/            Employee, AppUser, Role, Permission, ...
    ValueObjects/        Money, PayrollMonth
    Payroll/             TaxBracket, PayrollConfiguration
    Interfaces/          IEmployeeRepository, IClock, IUserStore, IAdminStore
  EmployeeManagement.Application/
    Employees/           EmployeeService
    Payroll/             PayrollService, PayrollCalculator
    Auth/                AuthService, AuthOptions, PasswordHasher
    Admin/               AdminService
    Validators/          EmployeeValidator
    DTOs/                EmployeeDto, PayslipDto, AuthDto, AdminDto
  EmployeeManagement.Infrastructure/
    Persistence/         AppDbContext, Configurations, Migrations, DbSeeder
    Repositories/        EmployeeRepository, AdminStore
    Auth/                DbUserStore, JwtTokenGenerator
    Health/              DatabaseHealthCheck
    Configuration/       SystemClock, PayrollConfigurationProvider
  EmployeeManagement.API/
    Controllers/         Auth, Employees, Admin
    Middleware/          ExceptionHandling, ProblemStatus
    Program.cs           Composition + pipeline
frontend/
  src/api/               client, auth, employees, payroll, admin
  src/auth/              context, guard, token
  src/pages/             Login, Employees, Payroll, AdminUsers
  src/components/        Layout, Modal, Pagination, ...
  src/features/          Employee form/table, Payslip view
docs/                   EXPLANATION.md, Q_AND_A.md
```

---

## 29) Verification evidence | أدلة التحقق

### Local commands

```bash
dotnet build EmployeeManagement.slnx --nologo
dotnet test tests/EmployeeManagement.UnitTests/EmployeeManagement.UnitTests.csproj --nologo -v minimal
cd frontend && npm run build && npm run lint
```

### Results

| Check | Result |
|---|---|
| Backend build | 0 warnings, 0 errors |
| Unit tests | 138 passed |
| Frontend build | passed |
| Frontend lint | passed with warnings |
| CI run | all 3 jobs green |
| Docker build | fixed and verified |

### CI run

<https://github.com/eslamee1/EmployeeManagement/actions/runs/46237746102>

### Repository

<https://github.com/eslamee1/EmployeeManagement>

---

<div dir="rtl">

الخلاصة:

المشروع يغطي المتطلبات الأساسية والتحسينات كلها.

المنطق واضح ومقسم.

الاختبارات تغطي القواعد.

الواجهة تستخدم API حقيقيًا.

النشر موحد عبر Docker.

والجودة محمية عبر CI.

</div>

## Final summary

The project covers the original assessment plus all requested enhancements.

The code is layered and testable.

The API is the single source of truth for validation, payroll, and authorization.

The UI consumes real endpoints.

Docker and CI make the setup reproducible and protected.
