# الأسئلة والأجوبة | Questions and Answers

<div dir="rtl">

هذا الملف يجمع أسئلة متوقعة من المراجع أو المطور أو المستخدم.

الإجابات مكتوبة بالعربية والإنجليزية.

الهدف هو شرح القرارات، لا سرد الكود فقط.

كل سؤال يجيب على:

- ماذا يحدث؟
- كيف يحدث؟
- لماذا تم اختيار هذا الحل؟
- ماذا كان البديل؟
- ماذا يفعل المستخدم أو المطور عمليًا؟

</div>

This document answers likely reviewer, developer, and user questions.

It explains **decisions, behaviour, alternatives, and practical usage** in both Arabic and English.

> Arabic prose is placed in RTL blocks. Commands, paths, and identifiers stay in English.

> Requested phrase included verbatim: EVERY THING EVERY THING

<div dir="rtl">

تمت إضافة العبارة المطلوبة حرفيًا: `EVERY THING EVERY THING`.

</div>

---

## Table of Contents

1. [Project and assessment](#1-project-and-assessment--المشروع-والتقييم)
2. [Architecture](#2-architecture--المعمارية)
3. [Employee CRUD and validation](#3-employee-crud-and-validation--الموظفون-والتحقق)
4. [Payroll](#4-payroll--الرواتب)
5. [Database and EF Core](#5-database-and-ef-core--قاعدة-البيانات)
6. [Authentication and authorization](#6-authentication-and-authorization--المصادقة-والتفويض)
7. [Admin dashboard and RBAC](#7-admin-dashboard-and-rbac--لوحة-الإدارة-والصلاحيات)
8. [Errors and logging](#8-errors-and-logging--الأخطاء-والسجلات)
9. [Frontend](#9-frontend--الواجهة)
10. [Docker, CI, and operations](#10-docker-ci-and-operations--دوكر-والتكامل-المستمر)
11. [Testing](#11-testing--الاختبارات)
12. [Setup and troubleshooting](#12-setup-and-troubleshooting--التشغيل-واستكشاف-الأعطال)
13. [Reviewer questions](#13-reviewer-questions--أسئلة-المراجع)
14. [Final checklist](#14-final-checklist--القائمة-النهائية)

---

## 1) Project and assessment | المشروع والتقييم

### Q1. What was the goal of the project?

**EN:** Build a practical Employee Management and Payroll system. It needed an ASP.NET Core Web API, SQL Server, EF Core, React + TypeScript, validation, pagination, monthly payslips, Swagger, xUnit, and documentation.

<div dir="rtl">

**AR:** الهدف كان بناء نظام لإدارة الموظفين والرواتب. كان يجب أن يحتوي على Web API وSQL Server وEF Core وواجهة React مع TypeScript، بالإضافة إلى التحقق والصفحات وكشوف الرواتب والتوثيق والاختبارات.

</div>

### Q2. What was added beyond the original assessment?

**EN:** Stronger validation, JWT authentication, server-side RBAC, database-backed users/roles/permissions, an HR admin dashboard, Docker Compose, GitHub Actions CI, Serilog structured logging, and a health endpoint.

<div dir="rtl">

**AR:** تمت إضافة تحقق أقوى، ومصادقة JWT، وصلاحيات على الخادم، ومستخدمون وأدوار محفوظون في قاعدة البيانات، ولوحة إدارة للموظفين الإداريين، وتشغيل بـ Docker، وخط CI، وسجلات منظمة، ونقطة فحص صحة.

</div>

### Q3. Where is the source code?

<https://github.com/eslamee1/EmployeeManagement>

**Branch:** `master`

### Q4. What technology versions were used?

| Area | Version |
|---|---|
| .NET | `net10.0` |
| EF Core | `10.0.15` |
| ASP.NET JWT bearer | `10.0.15` |
| Swashbuckle | `10.3.1` |
| React | `^19.3.1` |
| React Router | `^7.18.7` |
| TypeScript | `~7.0.2` |
| Vite | `^8.4.0` |
| Node in CI / Docker build | `22` |
| SQL Server image | `2022-latest` |

<div dir="rtl">

**AR:** تم استخدام `.NET 10` لأنه متاح ومتوافق مع المتطلب الذي يقول `.NET 8+`. بقية الحزم اختيرت من نفس العائلة لتجنب تعارض الإصدارات.

</div>

---

## 2) Architecture | المعمارية

### Q5. What architecture does the backend use?

**EN:** A pragmatic layered architecture close to Clean/Onion architecture: `Domain`, `Application`, `Infrastructure`, and `API`.

<div dir="rtl">

**AR:** الخلفية تستخدم معمارية طبقات عملية قريبة من Clean وOnion. الطبقات هي: Domain وApplication وInfrastructure وAPI.

</div>

### Q6. Why not put everything in controllers?

**EN:** Controllers would become large, payroll rules would be hard to test, and business logic would depend on HTTP.

<div dir="rtl">

**AR:** الـ Controllers كانت ستصبح كبيرة جدًا. قواعد الرواتب كانت ستصعب اختبارها. وسترتبط منطق الأعمال بـ HTTP، وهذا يقلل جودة الحل.

</div>

### Q7. How do layers depend on each other?

```mermaid
flowchart TD
    classDef a fill:#F3E5F5,stroke:#7B1FA2;
    classDef b fill:#E3F2FD,stroke:#1565C0;
    classDef c fill:#FFF3E0,stroke:#EF6C00;
    classDef d fill:#E8F5E9,stroke:#2E7D32;
    API["API"]:::d --> APP["Application"]:::b
    INF["Infrastructure"]:::c --> APP
    APP --> DOM["Domain"]:::a
```

- `Domain` has no dependency on ASP.NET or EF Core.
- `Application` defines use cases and interfaces.
- `Infrastructure` implements persistence and technical details.
- `API` performs HTTP concerns and composition.

### Q8. Why is Infrastructure pointing to Application?

<div dir="rtl">

هذه هي قاعدة عكس التبعية.

`Application` يحدد العقود مثل `IEmployeeRepository`.

`Infrastructure` ينفذها.

لذلك لا يحتاج `Application` أن يعرف `EF Core`.

</div>

**EN:** This is dependency inversion. `Application` owns the interfaces. `Infrastructure` implements them.

### Q9. Why use DTOs instead of returning entities directly?

| Risk | How DTOs help |
|---|---|
| Leaking `PasswordHash` / `PasswordSalt` | DTO contains only public fields |
| Client depending on DB model | API contract is explicit |
| Circular references | DTO shape is controlled |
| Security changes | Internal entity can change without contract break |

<div dir="rtl">

**AR:** الـ DTO يمنع تسريب حقول حساسة مثل hash وسالت كلمة المرور. كما يفصل شكل API عن شكل قاعدة البيانات.

</div>

---

## 3) Employee CRUD and validation | الموظفون والتحقق

### Q10. What employee endpoints exist?

| Verb | Route | Role |
|---|---|---|
| GET | `/api/employees` | HR |
| GET | `/api/employees/{id}` | HR |
| POST | `/api/employees` | HR |
| PUT | `/api/employees/{id}` | HR |
| DELETE | `/api/employees/{id}` | HR |
| GET | `/api/employees/departments` | HR |
| GET | `/api/employees/{id}/payslip` | HR or owner |

### Q11. What does pagination support?

| Parameter | Default | Rule |
|---|---:|---|
| `pageNumber` | `1` | `>= 1` |
| `pageSize` | `10` | `1..100` |

**Example:**

```text
GET /api/employees?pageNumber=2&pageSize=10&department=Finance&status=Active
```

### Q12. What search and filter behavior is implemented?

**EN:** Search uses `FullName.Contains(search)`. Department uses exact equality. Status uses exact enum equality. Results are ordered by `FullName`, then `Id`.

<div dir="rtl">

**AR:** البحث يتم على الاسم الكامل. القسم يتم بمطابقة تامة. الحالة بمطابقة تامة. الترتيب بالاسم ثم المعرف حتى تكون الصفحات ثابتة.

</div>

### Q13. Why is `AsNoTracking()` used?

**EN:** List results are read-only. No tracking reduces memory and avoids unnecessary change detection.

<div dir="rtl">

**AR:** نتائج القائمة للعرض فقط. إيقاف التتبع يقلل الذاكرة ويزيد السرعة.

</div>

### Q14. What are the name validation rules?

| Rule | Message |
|---|---|
| Required | `Full name is required.` |
| Minimum 3 chars | `Full name must contain at least 3 characters.` |
| Maximum 100 chars | `Full name must not exceed 100 characters.` |
| Two words | `Full name must contain at least two words of letters, separated by a single space.` |

Pattern:

```text
^[\p{L}][\p{L}'\-]*(?: [\p{L}][\p{L}'\-]*)+$
```

<div dir="rtl">

**AR:** الاسم يجب أن يكون كلمتين على الأقل، تفصلهما مسافة واحدة، ومكونًا من حروف. يُسمح بـ `-` و `'` فقط كرموز إضافية.

</div>

### Q15. Why require two words in a full name?

**EN:** The assessment asked for stronger name validation. A single short value like `A` is not a realistic full employee name.

<div dir="rtl">

**AR:** المتطلب طلب تحققًا أقوى على الاسم. الاسم المكوّن من حرف واحد أو كلمة واحدة لا يمثل اسم موظف واقعيًا.

</div>

### Q16. What are the email rules?

- Required.
- Maximum 254 characters.
- No whitespace.
- No `..`.
- Must be parsable by `MailAddress`.
- Host must contain `.`.
- Stored as `Trim().ToLowerInvariant()`.

**Duplicate response:**

```json
{
  "status": 409,
  "title": "Email already in use.",
  "errors": {
    "email": ["An employee with the email 'x@example.com' already exists."]
  }
}
```

### Q17. Why check duplicate email twice?

```mermaid
flowchart LR
    A["Normalize"] --> B["Application check"] --> C["Save"] --> D["Unique index"]
```

**EN:** The application check gives a friendly message. The unique index protects against concurrent requests.

<div dir="rtl">

**AR:** فحص التطبيق يعطي رسالة واضحة للمستخدم. والفهرس الفريد في قاعدة البيانات يمنع تكرارًا يحدث بسبب طلبين متزامنين.

</div>

### Q18. What salary rules exist?

| Condition | Result |
|---|---|
| `<= 0` | `Base monthly salary must be greater than zero.` |
| `> 1,000,000,000` | `Base monthly salary must not exceed 1,000,000,000.` |
| More than 2 decimals | `Base monthly salary must have at most two decimal places.` |
| SQL check | `[BaseMonthlySalary] > 0` |

### Q19. Why is salary `decimal(18,2)` in SQL?

**EN:** It prevents storing more than two decimals and protects financial data from floating-point errors.

<div dir="rtl">

**AR:** يمنع تخزين أكثر من خانتين عشريتين. ويحمي البيانات المالية من أخطاء الأرقام العائمة.

</div>

### Q20. What date rules exist?

- Required.
- Cannot be in the future.
- Cannot be before `1900-01-01`.
- Backend uses injected `IClock.Today`.
- Frontend uses browser local date.

### Q21. Why inject `IClock`?

<div dir="rtl">

لأن اختبار "تاريخ في المستقبل" يحتاج تاريخًا ثابتًا.

لو استخدمنا `DateTime.Now` مباشرة، لكان الاختبار يتغير مع الوقت.

`FixedClock` يجعل الاختبار حتميًا.

</div>

**EN:** It makes time-dependent tests deterministic.

### Q22. Why does validation run on both frontend and backend?

| Layer | Purpose |
|---|---|
| Frontend | Fast feedback and better UX |
| Backend | Real authority and security |
| Database | Final integrity guard |

<div dir="rtl">

الواجهة تتحقق لتحسين التجربة.

الخادم هو المرجع الحقيقي.

قاعدة البيانات هي خط الدفاع الأخير.

لا يمكن الاعتماد على الواجهة فقط لأن العميل يستطيع إرسال طلب مباشر.

</div>

---

## 4) Payroll | الرواتب

### Q23. How is a payslip generated?

```mermaid
sequenceDiagram
    participant C as Client
    participant S as PayrollService
    participant V as PayrollMonth
    participant E as Employee
    participant Cfg as PayrollConfiguration
    participant Calc as PayrollCalculator

    C->>S: GeneratePayslipAsync(id, month)
    S->>V: Parse(month)
    S->>E: Load employee
    S->>S: Check Active
    S->>Cfg: GetConfiguration().Validate()
    S->>Calc: Calculate(employee, month, config)
    Calc-->>C: PayslipDto
```

### Q24. What happens for an inactive employee?

**EN:** `InactiveEmployeeException` is thrown and mapped to HTTP `409`.

<div dir="rtl">

**AR:** يتم إلقاء `InactiveEmployeeException`، ويُترجم إلى استجابة HTTP برقم `409`.

</div>

### Q25. What month format is accepted?

**EN:** Only `yyyy-MM`, for example `2026-03`.

**Error:**

```text
Payroll month must be in yyyy-MM format with a valid year and month (for example 2026-03).
```

<div dir="rtl">

**AR:** الشهر يجب أن يكون بصيغة سنة-شهر، مثل `2026-03`. أي صيغة أخرى مرفوضة.

</div>

### Q26. Is tax calculated as one flat rate?

**EN:** No. It is marginal. Each bracket is taxed separately.

<div dir="rtl">

**AR:** لا. الضريبة تراكمية. كل شريحة تحسب على حدة.

</div>

### Q27. What are the configured tax brackets?

| Bracket | Rate |
|---|---:|
| 0 → 10,000 | 0% |
| 10,000 → 20,000 | 10% |
| 20,000 → open-ended | 20% |

### Q28. Show a tax example.

```text
Gross = 24,200

0 → 10,000       => 0
10,000 → 20,000  => 1,000
20,000 → 24,200  => 840

Total tax = 1,840
```

<div dir="rtl">

لو حسبنا 20% على كل المبلغ لكانت الضريبة 4,840.

هذا خطأ. الحساب الصحيح هو التراكمي.

</div>

### Q29. How is social insurance calculated?

```text
Basis = BaseSalary
Uncapped = Basis * InsuranceRate
CapReached = Uncapped > InsuranceCap
Insurance = CapReached ? Cap : Uncapped
```

| Setting | Value |
|---|---:|
| Rate | `0.11` |
| Cap | `2500` |

### Q30. Does the cap flag become true at equality?

**EN:** No. The flag is true only when uncapped contribution is strictly greater than the cap.

<div dir="rtl">

**AR:** لا. العلامة تصبح `true` فقط إذا كان المبلغ قبل الحد أكبر من الحد. إذا تساوى المبلغ مع الحد فالعلامة `false`.

</div>

### Q31. Are allowances taxable?

**EN:** Yes. `TaxableIncome = GrossSalary`, and gross includes allowances.

<div dir="rtl">

**AR:** نعم. الدخل الخاضع للضريبة يساوي الإجمالي. والإجمالي يشمل البدلات.

</div>

### Q32. What is the insurance basis?

**EN:** Base salary only, not gross salary.

<div dir="rtl">

**AR:** أساس التأمين هو الراتب الأساسي فقط، وليس الإجمالي.

</div>

### Q33. What allowances and deductions are configured?

| Type | Code | Amount |
|---|---|---:|
| Allowance | `TRANSPORT` | 1,200 |
| Allowance | `HOUSING` | 2,500 |
| Deduction | `LOAN` | 500 |

### Q34. Why not calculate payroll in the frontend?

| Option | Problem |
|---|---|
| Frontend calculation | Can be manipulated |
| SQL stored procedure | Hard to test |
| Pure backend calculator | Deterministic and testable |

**EN:** Payroll is money. The server must be the authority.

<div dir="rtl">

**AR:** الرواتب تتعلق بالمال. يجب أن يكون الخادم هو المصدر الوحيد للحساب.

</div>

### Q35. Why round each component once?

<div dir="rtl">

لأن التقرب المتعدد يولد فروقًا صغيرة.

هذه الفروق قد تظهر في التسوية.

نقرب كل عنصر مرة واحدة، ثم نحسب الإجمالي من القيم المقربة.

</div>

**EN:** `Money.Round` uses `Math.Round(value, 2, MidpointRounding.AwayFromZero)`.

### Q36. Can net salary become negative?

**EN:** The code does not clamp it to zero. If deductions exceed gross, the result is negative. This is visible and testable rather than hidden.

<div dir="rtl">

**AR:** الكود لا يفرض صفرًا كحد أدنى. إذا زادت الخصومات عن الإجمالي، سيكون الصافي سالبًا. هذا سلوك واضح وليس مخفيًا.

</div>

### Q37. Where are payroll settings validated?

**EN:** At startup and again on every calculation through `PayrollConfiguration.Validate()`.

<div dir="rtl">

**AR:** يتم التحقق عند بدء التشغيل، ومرة أخرى داخل كل عملية حساب، حتى لا يعمل النظام بإعدادات تالفة.

</div>

---

## 5) Database and EF Core | قاعدة البيانات

### Q38. What tables exist?

```text
Employees
AppUsers
Roles
Permissions
RolePermissions
UserRoles
Modules
Pages
UserActivityLogs
```

### Q39. Why is there a separate `AppUsers` table?

**EN:** Employee data and login identity are different concerns. An employee may not need a login. A user may be an admin without an employee record.

<div dir="rtl">

**AR:** بيانات الموظف تختلف عن بيانات حساب الدخول. الموظف قد لا يحتاج حساب دخول. والمستخدم قد يكون إداريًا دون أن يكون موظفًا.

</div>

### Q40. Why is `EmployeeId` nullable in `AppUsers`?

<div dir="rtl">

لأن المستخدمين الإداريين لا يحتاجون إلى موظف مرتبط.

المستخدم `hr` ليس له `EmployeeId`.

المستخدم `emp` له رابط إلى موظف.

</div>

### Q41. What are the RBAC relationships?

```mermaid
erDiagram
    APPUSERS ||--o{ USERROLES : ""
    ROLES ||--o{ USERROLES : ""
    ROLES ||--o{ ROLEPERMISSIONS : ""
    PERMISSIONS ||--o{ ROLEPERMISSIONS : ""
    MODULES ||--o{ PAGES : ""
    APPUSERS ||--o{ USERACTIVITYLOGS : ""
```

### Q42. Why join tables instead of a role column?

| Before | After |
|---|---|
| One role per user | Multiple roles per user |
| Hard to add permissions | `RolePermissions` is flexible |
| Role changes require code | Role data can be managed from DB |

<div dir="rtl">

**AR:** عمود `Role` يسمح بدور واحد فقط. الجداول العلائقية تسمح بأدوار متعددة وصلاحيات متعددة، ويمكن إدارتها من قاعدة البيانات.

</div>

### Q43. What does migration `AddRbacAndAdmin` do?

- Adds `DisplayName` and `IsActive`.
- Creates all RBAC tables.
- Creates indexes and foreign keys.
- Seeds roles, permissions, modules, pages.
- Copies old `AppUsers.Role` values into `UserRoles`.
- Drops the old `Role` column.

<div dir="rtl">

**AR:** المigration ينشئ كل جداول الصلاحيات. كما ينقل الأدوار القديمة من عمود `Role` إلى جدول `UserRoles` قبل حذف العمود، حتى لا يفقد المستخدمون أدوارهم.

</div>

### Q44. Why seed demo data?

**EN:** So the API and UI can be tested immediately without manual data entry.

<div dir="rtl">

**AR:** حتى يمكن تجربة النظام فورًا دون إدخال بيانات يدويًا.

</div>

### Q45. What demo accounts exist?

| Username | Password | Role |
|---|---|---|
| `hr` | `Demo.HR.2026!` | HR |
| `emp` | `Demo.Employee.2026!` | Employee |

<div dir="rtl">

**AR:** كلمة المرور محفوظة كـ hash وسالت، وليست نصًا واضحًا في قاعدة البيانات.

</div>

### Q46. Are passwords stored as plain text?

**EN:** No. `PasswordHasher` uses PBKDF2 SHA-256 with 100,000 iterations, 16-byte salt, and 32-byte key.

<div dir="rtl">

**AR:** لا. يتم استخدام PBKDF2 مع SHA-256 و100,000 تكرار وسالت عشوائي بطول 16 بايت ومفتاح بطول 32 بايت.

</div>

### Q47. Why use a random salt?

**EN:** Two users with the same password must not have the same hash.

<div dir="rtl">

**AR:** حتى لا يكون لمستخدمين لهما نفس كلمة المرور نفس الـ hash. هذا يمنع هجمات القواعد الجاهزة.

</div>

### Q48. Why does `Pages` reference `Modules`?

<div dir="rtl">

لأن الصفحات منطقيًا تنتمي إلى وحدات نظام.

مثلاً:

- `admin.users` ينتمي إلى `admin`.
- `hr.payroll` ينتمي إلى `hr`.

هذا يمهد الطريق لصلاحيات دقيقة لاحقًا.

</div>

### Q49. Are `Pages` used for authorization now?

**EN:** No. They are seeded catalog data for structure and future fine-grained UI permissions. Actual authorization is role-based on the server.

<div dir="rtl">

**AR:** لا تستخدم صفحات `Pages` في القرار الحالي. هي بيانات هيكلية للاستخدام المستقبلي. التفويض الحالي يعتمد على الأدوار في الخادم.

</div>

---

## 6) Authentication and authorization | المصادقة والتفويض

### Q50. What is the login endpoint?

```http
POST /api/auth/login
```

```json
{
  "username": "hr",
  "password": "Demo.HR.2026!"
}
```

### Q51. What does the login response contain?

| Field | Example |
|---|---|
| `Token` | JWT string |
| `TokenType` | `Bearer` |
| `ExpiresAt` | UTC time |
| `UserId` | database user id |
| `Username` | `hr` |
| `DisplayName` | `HR Administrator` |
| `Roles` | `["HR"]` |
| `Permissions` | list of permission codes |
| `EmployeeId` | `null` or number |

### Q52. What claims are inside the JWT?

```text
sub
uid
username
jti
employeeId
role (ClaimTypes.Role)
permission
```

<div dir="rtl">

**AR:** التوكن يحمل معرف المستخدم واسمه وأدواره وصلاحياته ومعرّف الموظف المرتبط إن وجد.

</div>

### Q53. Why are permissions in the token if authorization uses roles?

**EN:** They are exposed to the client for display and future policy-based authorization. They are not yet enforced as individual permissions.

<div dir="rtl">

**AR:** الصلاحيات مُضافة للعرض وللاستخدام المستقبلي. حاليًا لا يوجد `Policy` مستقل لكل صلاحية. التفويض الفعلي ما زال بالأدوار.

</div>

### Q54. Can an Employee view another employee's payslip?

**EN:** No.

**Server check:**

```csharp
if (!User.IsInRole("HR") && !OwnsEmployee(id))
    return Forbid();
```

<div dir="rtl">

**AR:** لا. الموظف يستطيع عرض كشف راتبه فقط. الخادم يقارن `employeeId` الموجود في التوكن مع المعرف المطلوب.

</div>

### Q55. Is hiding UI buttons enough?

**EN:** No. UI hiding is only user experience. Authorization must be enforced server-side.

<div dir="rtl">

**AR:** لا. إخفاء الأزرار تحسين للتجربة فقط. أي عميل يمكنه استدعاء API مباشرة. لذلك التفويض موجود على الخادم.

</div>

### Q56. What is the difference between 401 and 403?

| Status | Meaning | Example |
|---:|---|---|
| 401 | Missing or invalid token | expired JWT |
| 403 | Valid token but not allowed | `emp` calling `/api/admin/users` |

### Q57. Why return ProblemDetails for 401/403?

<div dir="rtl">

لأن الواجهة تتعامل مع شكل خطأ واحد.

`ProblemStatusMiddleware` يحوّل استجابة `ASP.NET` الفارغة إلى:

`application/problem+json`

</div>

### Q58. How long is a token valid?

**EN:** 60 minutes by default. `Auth:ExpiryMinutes` can be changed from 1 to 1440.

<div dir="rtl">

**AR:** التوكن صالح لمدة 60 دقيقة افتراضيًا. يمكن تغيير الإعداد من دقيقة إلى 1440 دقيقة.

</div>

### Q59. Why require a 32-character auth key?

**EN:** Short HMAC keys are weak. The application refuses to start with a short key.

<div dir="rtl">

**AR:** المفتاح القصير ضعيف أمنيًا. التطبيق يرفض التشغيل إذا كان المفتاح أقل من 32 حرفًا.

</div>

### Q60. Is there token revocation?

**EN:** No. There is no refresh token or revocation list yet. This is documented as a limitation.

<div dir="rtl">

**AR:** لا يوجد حاليًا إلغاء فوري للتوكن ولا Refresh Token. هذا مذكور ضمن الحدود الحالية.

</div>

---

## 7) Admin dashboard and RBAC | لوحة الإدارة والصلاحيات

### Q61. What can the HR admin dashboard do?

- View users.
- Create users.
- Edit users.
- Change passwords.
- Activate/deactivate accounts.
- Link users to employees.
- Assign roles.
- View roles and permissions.
- View recent activity.

<div dir="rtl">

**AR:** لوحة الإدارة تسمح بعرض المستخدمين وإنشائهم وتعديلهم، وتغيير كلمة المرور، وتفعيل الحساب أو تعطيله، وربط المستخدم بموظف، وتعيين الأدوار، وعرض الصلاحيات وسجل النشاط.

</div>

### Q62. Where is the dashboard?

**Route:** `/admin/users`

**Component:** `frontend/src/pages/AdminUsersPage.tsx`

**API:** `/api/admin/*`

### Q63. What admin endpoints exist?

| Verb | Route |
|---|---|
| GET | `/api/admin/users` |
| GET | `/api/admin/users/{id}` |
| POST | `/api/admin/users` |
| PUT | `/api/admin/users/{id}` |
| GET | `/api/admin/roles` |
| GET | `/api/admin/permissions` |
| GET | `/api/admin/activity?take=100` |

### Q64. Can an Employee call admin endpoints?

**EN:** No. `AdminController` has `[Authorize(Roles = "HR")]`.

<div dir="rtl">

**AR:** لا. الكنترولر كامل يتطلب دور `HR`. المستخدم `emp` يحصل على `403`.

</div>

### Q65. What validation exists for admin user forms?

```text
Username: 3..100, unique case-insensitive
DisplayName: 3..150
Password on create: required, >= 8
NewPassword on update: optional, >= 8 if supplied
RoleIds: at least one and all must exist
EmployeeId: must exist and not already linked
```

### Q66. What is logged in `UserActivityLogs`?

| Action | EntityType | Details |
|---|---|---|
| `seed` | `System` | `Seeded default demo users.` |
| `create` | `User` | `Created user {username}` |
| `update` | `User` | `Updated user {username}` |

<div dir="rtl">

**AR:** يتم تسجيل إنشاء المستخدم وتعديله بواسطة لوحة الإدارة. لا توجد حاليًا سجلات لعمليات الدخول والخروج.

</div>

### Q67. Can roles and permissions be edited from the dashboard?

**EN:** Not yet. The dashboard displays them. User role assignments can be edited. Editing roles/permissions themselves is future work.

<div dir="rtl">

**AR:** لا يمكن حاليًا تعديل الأدوار والصلاحيات نفسها من الواجهة. يمكن عرضها، ويمكن تغيير أدوار المستخدمين. تعديل الأدوار والصلاحيات نفسه تطوير مستقبلي.

</div>

### Q68. Why not use ASP.NET Identity?

| Option | Verdict |
|---|---|
| Custom DB RBAC | سهل التوثيق، يغطي المتطلب |
| ASP.NET Identity | أقوى لكن أكبر وأكثر تعقيدًا |
| Identity + OpenIddict | مناسب لـ SSO، زائد هنا |

<div dir="rtl">

اخترنا RBAC مخصصًا لأن المتطلب يريد جداول واضحة في قاعدة البيانات وشرحًا مباشرًا للعلاقات.

</div>

---

## 8) Errors and logging | الأخطاء والسجلات

### Q69. What error format is used?

**EN:** RFC 7807 Problem Details with `application/problem+json`.

<div dir="rtl">

**AR:** الأخطاء بصيغة `ProblemDetails` القياسية، مع نوع المحتوى `application/problem+json`.

</div>

### Q70. What does a 404 look like?

```json
{
  "title": "Employee not found.",
  "status": 404,
  "detail": "Employee with id '99' was not found.",
  "instance": "/api/employees/99",
  "traceId": "0HN..."
}
```

### Q71. What does a validation error look like?

```json
{
  "status": 400,
  "title": "One or more validation errors occurred.",
  "errors": {
    "email": ["Email format is invalid."],
    "status": ["Status must be Active or Inactive."]
  },
  "traceId": "0HN..."
}
```

### Q72. Why include `traceId`?

<div dir="rtl">

حتى نربط الخطأ الذي يراه المستخدم بالسجلات الموجودة على الخادم.

</div>

**EN:** It connects the client error to server logs.

### Q73. What is logged?

- Login result.
- Employee create/update/delete.
- Forbidden payslip access.
- HTTP method, path, status, elapsed time.
- `UserId` or `anonymous`.
- `ClientIp` or `unknown`.

### Q74. Where do logs go?

**EN:** Serilog console sink.

<div dir="rtl">

**AR:** السجلات تُكتب إلى الـ console. هذا مناسب لـ Docker وCI. يمكن إضافة sinks أخرى مستقبلاً مثل Elasticsearch أو Seq.

</div>

---

## 9) Frontend | الواجهة

### Q75. How does the frontend call the API?

**EN:** Through typed wrappers in `src/api/*`, built on `fetch`.

<div dir="rtl">

**AR:** الواجهة تستدعي API عبر دوال مكتوبة في المجلد `src/api`، وكلها تعتمد على `fetch`.

</div>

### Q76. How is the API URL configured?

```text
VITE_API_BASE_URL
Default: http://localhost:5080
```

**In Docker:** `/api` through nginx proxy.

### Q77. How is the token stored?

| Key | Value |
|---|---|
| `employee-management.token` | JWT |
| `employee-management.session` | full session JSON |

<div dir="rtl">

التوكن والجلسة محفوظان في `localStorage`.

عند `401` يتم مسح التوكن.

ويُطلق حدث `auth:expired` لتحديث الواجهة.

</div>

### Q78. What happens when the token expires?

```mermaid
flowchart LR
    A["API returns 401"] --> B["client.ts clears token"]
    B --> C["dispatch auth:expired"]
    C --> D["AuthContext clears session"]
    D --> E["User returns to login flow"]
```

### Q79. Which routes are protected?

| Route | Access |
|---|---|
| `/login` | public |
| `/employees` | HR |
| `/payroll` | authenticated |
| `/admin/users` | HR |

### Q80. How does the employee see only their payslip?

**EN:** The Employee UI is locked to `session.employeeId`. The server independently verifies the same claim.

<div dir="rtl">

**AR:** الواجهة تثبت اختيار الموظف على `employeeId` من الجلسة. والخادم يتحقق بشكل مستقل من نفس الـ claim.

</div>

### Q81. Does the frontend calculate money?

**EN:** No. `PayslipView` only formats API numbers.

<div dir="rtl">

**AR:** لا. الواجهة تعرض الأرقام القادمة من API وتنسقها فقط.

</div>

### Q82. Why debounce the search?

**EN:** To avoid one request per keystroke. Delay is 350 ms.

<div dir="rtl">

**AR:** لتقليل عدد الطلبات. بدل إرسال طلب مع كل حرف، ننتظر 350 مللي ثانية بعد توقف المستخدم.

</div>

### Q83. Why mirror validation in React?

**EN:** Faster user feedback. Backend validation remains authoritative.

<div dir="rtl">

**AR:** لإعطاء المستخدم ملاحظة فورية. لكن التحقق الحقيقي يبقى على الخادم.

</div>

### Q84. What styling approach is used?

**EN:** Hand-written vanilla CSS with design tokens.

<div dir="rtl">

**AR:** تم استخدام CSS عادي مكتوب يدويًا مع متغيرات ألوان موحدة. لا يوجد إطار عمل للواجهة.

</div>

### Q85. Are there lint warnings?

**EN:** Yes. Three `react-hooks/set-state-in-effect` warnings. Build and lint still pass.

<div dir="rtl">

**AR:** توجد ثلاثة تحذيرات غير حرجة. الفحص ينجح، ويمكن تحسينها لاحقًا.

</div>

---

## 10) Docker, CI, and operations | دوكر والتكامل المستمر

### Q86. Why Docker Compose?

<div dir="rtl">

لأن التشغيل يحتاج ثلاث خدمات:

- SQL Server.
- API.
- Frontend.

`docker compose up --build` يشغلهم بضبط واحد.

</div>

### Q87. What are the exposed ports?

| Service | Host port | Internal |
|---|---:|---:|
| API | 5080 | 8080 |
| Frontend | 3000 | 80 |
| SQL Server | 1433 | 1433 |

### Q88. How does API wait for SQL Server?

```yaml
depends_on:
  sqlserver:
    condition: service_healthy
```

**EN:** SQL Server healthcheck must pass before API starts.

### Q89. What happened with `adduser: not found`?

<div dir="rtl">

الصورة `aspnet:10.0` مبنية على Ubuntu ولا تحتوي أداة `adduser`.

الـ CI فشل عند بناء الصورة.

تم تعديل `Dockerfile` واستخدام:

`useradd --user-group --create-home appuser`

ثم أعيد بناء الصورة بنجاح.

</div>

### Q90. Why non-root container user?

**EN:** Least privilege. The app does not need root inside the container.

<div dir="rtl">

**AR:** مبدأ الأقل صلاحية. التطبيق لا يحتاج صلاحيات الجذر داخل الحاوية.

</div>

### Q91. What does the frontend nginx do?

| Path | Action |
|---|---|
| `/api/` | proxy to `http://api:8080/api/` |
| `/health` | proxy to API |
| others | serve React `index.html` |

<div dir="rtl">

هذا يحل مشكلة CORS في الحاوية.

الواجهة تستدعي نفس الـ origin، ثم nginx يمرر الطلب للخلفية.

</div>

### Q92. What does CI check?

| Job | Commands |
|---|---|
| backend | restore, build, test |
| frontend | `npm ci`, build, lint |
| docker | compose config, build API image, build frontend image |

### Q93. Did CI actually catch a bug?

**EN:** Yes. It caught the `adduser` failure in the Docker build.

<div dir="rtl">

**AR:** نعم. كشف خطأ `adduser` أثناء بناء صورة API.

</div>

### Q94. Where is the successful CI run?

<https://github.com/eslamee1/EmployeeManagement/actions/runs/46237746102>

### Q95. Why no local Docker test?

<div dir="rtl">

Docker Desktop لم يكن مثبتًا في بيئة التطوير المحلية.

لذلك تم التحقق من البناء في GitHub Actions.

وهذا كافٍ لإثبات أن `Dockerfile` يعمل.

</div>

---

## 11) Testing | الاختبارات

### Q96. How many tests exist?

**EN:** 138 unit tests.

<div dir="rtl">

**AR:** يوجد 138 اختبارًا وحديًا.

</div>

### Q97. Do tests use a real database?

**EN:** No. They use fakes. No DB and no network are required.

<div dir="rtl">

**AR:** لا. تستخدم الاختبارات كائنات وهمية. لا تحتاج قاعدة بيانات ولا شبكة.

</div>

### Q98. What do payroll tests cover?

- Allowances and gross.
- Marginal brackets and boundaries.
- Insurance rate, basis, cap, equality, disabled cap.
- Deductions.
- Net formula.
- Half-away-from-zero rounding.
- Reconciliation and two-decimal limits.

### Q99. What do validation tests cover?

- Required fields.
- Length limits.
- Two-word name.
- Email format and normalization.
- Hire date boundaries.
- Salary bounds and decimals.
- Invalid status.
- Multiple errors at once.

### Q100. What is missing from the test suite?

| Missing | Why |
|---|---|
| Integration tests | need SQL container |
| E2E tests | need Playwright or Cypress |
| React component tests | not added yet |
| CI coverage upload | future improvement |

---

## 12) Setup and troubleshooting | التشغيل واستكشاف الأعطال

### Q101. How to run locally with Docker?

```bash
docker compose up --build
```

| URL | Service |
|---|---|
| <http://localhost:3000> | Frontend |
| <http://localhost:5080/swagger> | Swagger |
| <http://localhost:5080/health> | Health |

### Q102. How to run backend locally?

```bash
dotnet restore EmployeeManagement.slnx
dotnet build EmployeeManagement.slnx --nologo
dotnet run --project src/EmployeeManagement.API
```

### Q103. How to run frontend locally?

```bash
cd frontend
npm ci
npm run dev
```

### Q104. How to run tests?

```bash
dotnet test tests/EmployeeManagement.UnitTests/EmployeeManagement.UnitTests.csproj --nologo -v minimal
```

### Q105. What must be configured before production?

- Replace `Auth:Key`.
- Remove or disable demo users.
- Use secret storage.
- Enable HTTPS.
- Restrict CORS.
- Add rate limiting.
- Review payroll rules with finance.

<div dir="rtl">

**AR:** قبل الإنتاج يجب تغيير مفتاح التوقيع، وإزالة المستخدمين التجريبيين، واستخدام مخزن أسرار، وتفعيل HTTPS، وتضييق CORS، وإضافة تحديد معدل الطلبات، ومراجعة قواعد الرواتب مع المالية.

</div>

### Q106. Why is `Auth:Key` empty in `appsettings.json`?

**EN:** To avoid committing a secret. Development and Compose provide a dev-only key.

<div dir="rtl">

**AR:** حتى لا نضع سرًا حقيقيًا في المستودع. بيئة التطوير وCompose توفران مفتاحًا تجريبيًا فقط.

</div>

### Q107. What if `/health` returns 503?

1. Check SQL Server container status.
2. Check connection string.
3. Check `sqlserver` healthcheck.
4. Check startup logs.

### Q108. What if Swagger shows no lock icon?

**EN:** The `Bearer` security requirement is added by `BearerSecurityOperationFilter` for non-anonymous endpoints.

<div dir="rtl">

**AR:** فلتر `BearerSecurityOperationFilter` يضيف قفل التفويض لكل endpoint غير عام.

</div>

### Q109. What if login returns 401?

- Check username and password.
- Check user is active.
- Check `Auth:Key` is long enough.
- Check token has not expired.

### Q110. What if payslip returns 403 for `emp`?

<div dir="rtl">

تأكد أن المستخدم `emp` مرتبط بموظف، وأن المعرف المطلوب هو نفس `employeeId` في الجلسة.

إذا طلب موظفًا آخر، فالرفض صحيح.

</div>

---

## 13) Reviewer questions | أسئلة المراجع

### Q111. Is this production-ready?

**EN:** It is assessment-ready and strongly structured. Production still needs secret management, HTTPS, rate limiting, monitoring, and deeper authorization policies.

<div dir="rtl">

**AR:** النظام مناسب للتقييم ومنظم بشكل قوي. لكن الإنتاج يحتاج إدارة أسرار وHTTPS وتحديد طلبات ومراقبة وصلاحيات أدق.

</div>

### Q112. What is the strongest part?

- Pure payroll calculator.
- Strong validation.
- Server-side authorization.
- DB-backed RBAC.
- Reproducible Docker setup.
- CI protection.

### Q113. What is the weakest part?

- No integration/E2E tests.
- Permissions are present but not policy-enforced individually.
- No refresh token.
- No full role/permission CRUD UI.

### Q114. Why not use a third-party payroll library?

<div dir="rtl">

لأن قواعد التقييم بسيطة ومحددة.

مكتبة خارجية ستضيف تعقيدًا.

القواعد الحالية موثقة وقابلة للاختبار.

</div>

### Q115. Why is `Money.Round` centralized?

**EN:** One rounding rule prevents inconsistent financial numbers.

<div dir="rtl">

**AR:** قاعدة تقريب واحدة تمنع أرقامًا مالية متعارضة بين الأجزاء المختلفة.

</div>

### Q116. Why keep `Modules` and `Pages` if not used yet?

<div dir="rtl">

لأنها توضح الهيكل الكامل للنظام.

ومن السهل لاحقًا ربط الصفحات بصلاحيات دقيقة.

الوجود الحالي لا يؤثر على الأداء.

</div>

### Q117. Why does `Permissions.Module` use a string, not FK?

**EN:** The current scope needs a module label only. A true FK can be added when permission management is expanded.

<div dir="rtl">

**AR:** النطاق الحالي يحتاج اسمًا وصفًا للوحدة فقط. يمكن تحويله إلى مفتاح خارجي عند تطوير إدارة الصلاحيات.

</div>

### Q118. What is the single source of truth for payroll?

**EN:** `PayrollCalculator` on the backend.

<div dir="rtl">

**AR:** المصدر الوحيد لحساب الراتب هو `PayrollCalculator` على الخادم.

</div>

### Q119. What is the single source of truth for authorization?

**EN:** The server. JWT role claims, admin controller attributes, and the payslip ownership check.

<div dir="rtl">

**AR:** الخادم. أدوار JWT، وسمات الكنترولر، وفحص ملكية كشف الراتب.

</div>

### Q120. What would you improve next?

1. Refresh token and revocation.
2. Permission policies with handlers.
3. Role and permission management UI.
4. Integration tests with Testcontainers.
5. Playwright E2E.
6. OpenTelemetry.
7. PDF/CSV payslip export.
8. Audit log for login attempts.

---

## 14) Final checklist | القائمة النهائية

| Item | Status |
|---|---|
| ASP.NET Core Web API | Done |
| SQL Server + EF Core | Done |
| Layered architecture | Done |
| Employee CRUD | Done |
| Strong validation | Done |
| Case-insensitive unique email | Done |
| Pagination / search / filter | Done |
| Payroll calculator | Done |
| Marginal tax | Done |
| Insurance cap | Done |
| Money rounding policy | Done |
| Swagger | Done |
| RFC 7807 errors | Done |
| Global exception middleware | Done |
| xUnit tests | 138 passed |
| React + TypeScript frontend | Done |
| Real API usage | Done |
| JWT authentication | Done |
| Role-based authorization | Done |
| Ownership check for payslip | Done |
| DB-backed users and RBAC | Done |
| HR admin dashboard | Done |
| Structured logging | Done |
| Health check | Done |
| Docker + Compose | Done |
| CI pipeline | Done |
| README + docs | Done |
| `.env.example` | Done |
| No committed real secrets | Done |
| Meaningful Git history | Done |
| CI verified | Done |

---

<div dir="rtl">

الخلاصة:

المشروع لا ينفذ المتطلبات فقط.

بل يشرح لماذا نُفذت كل نقطة، وكيف تعمل، وما البدائل.

الواجهة سهلة التجربة.

الخادم هو مصدر الحقيقة.

وقاعدة البيانات تحتوي النماذج والصلاحيات.

</div>

## Final summary

The project implements the assessment and the requested enhancements.

The API is the authority for validation, payroll, and authorization.

The database stores employee data, users, roles, permissions, pages, and activity.

The frontend consumes real endpoints.

Docker, CI, logging, and health checks make it reproducible and observable.
