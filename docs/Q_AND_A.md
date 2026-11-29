# الأسئلة والأجوبة | Q&A

<div dir="rtl">

هذا الملف يحتوي على أسئلة متوقعة وإجابات مفصلة.

الهدف هو شرح المشروع بطريقة بسيطة وواضحة.

## طريقة القراءة

- الإجابة العربية مكتوبة من اليمين إلى اليسار.
- كل فكرة في سطر منفصل.
- أسماء الكود والملفات والأوامر تبقى بالإنجليزية.
- يوجد رسومات وFlows لتوضيح الفكرة.

</div>

This file contains detailed expected questions and answers.

Arabic answers are placed in RTL blocks for readability.

---

## خريطة سريعة للنظام | System Map

```mermaid
flowchart LR
    classDef ui fill:#E3F2FD,stroke:#1565C0,color:#0D47A1;
    classDef api fill:#E8F5E9,stroke:#2E7D32,color:#1B5E20;
    classDef data fill:#FFF3E0,stroke:#EF6C00,color:#E65100;
    classDef sec fill:#FCE4EC,stroke:#C2185B,color:#880E4F;

    U[User]:::ui --> FE[React Frontend]:::ui
    FE -->|Bearer JWT| API[ASP.NET Core API]:::api
    API --> AUTH[Auth / RBAC]:::sec
    API --> APP[Application Services]:::api
    APP --> DOM[Domain Rules]:::api
    APP --> INF[EF Core / Infrastructure]:::data
    INF --> DB[(SQL Server)]:::data
```

---

## 1) المعمارية | Architecture

### Q1: ما هي معمارية المشروع؟ ولماذا؟

<div dir="rtl">

**الإجابة:**

المشروع يستخدم معمارية طبقات (Layered Architecture).

وهي قريبة من Clean Architecture و Onion Architecture.

الطبقات هي:

1. <code>Domain</code>
2. <code>Application</code>
3. <code>Infrastructure</code>
4. <code>API</code>

**لماذا اخترناها؟**

لأن المشروع يحتوي قواعد عمل مهمة.

مثل: التحقق، حساب الرواتب، والصلاحيات.

هذه القواعد يجب أن تُختبر بدون قاعدة بيانات.

**قبل:**

لو كتبنا كل شيء داخل Controller،

سيصبح الكود صعب الاختبار والصيانة.

**بعد:**

أصبح لكل جزء مكان واضح.

وأصبح من السهل اختبار المنطق.

</div>

**EN:**

The project uses a pragmatic layered architecture close to Clean/Onion.

It separates Domain, Application, Infrastructure, and API.

This keeps business rules testable and isolated from HTTP/EF details.

```mermaid
flowchart TD
    classDef a fill:#E8F5E9,stroke:#2E7D32;
    classDef b fill:#E3F2FD,stroke:#1565C0;
    classDef c fill:#FFF3E0,stroke:#EF6C00;
    classDef d fill:#F3E5F5,stroke:#7B1FA2;
    API[API]:::d --> APP[Application]:::b
    INF[Infrastructure]:::c --> APP
    APP --> DOM[Domain]:::a
```

### Q2: لماذا لم نستخدم Microservices؟

<div dir="rtl">

**الإجابة:**

Microservices مفيدة عندما يكون النظام كبيرًا جدًا.

وعندما توجد فرق متعددة وخدمات مستقلة.

لكن هذا المشروع نطاقه واضح ومحدود.

إضافة Microservices كانت ستزيد:

- تعقيد النشر.
- تعقيد التواصل بين الخدمات.
- تعقيد المراقبة.
- تعقيد الاختبار.

**القرار:**

استخدمنا حلًا أبسط وأوضح.

Monolith منظم جيدًا.

</div>

**EN:**

Microservices add operational complexity.

For this assessment scope, a well-structured modular monolith is the right choice.

### Q3: أين يوضع Business Logic؟

<div dir="rtl">

**الإجابة:**

المنطق الأساسي يوضع في:

- <code>Domain</code> للقواعد الأساسية.
- <code>Application</code> لحالات الاستخدام.

أمثلة:

- <code>PayrollCalculator</code> لحساب الراتب.
- <code>EmployeeValidator</code> للتحقق.
- <code>AuthService</code> لتسجيل الدخول.
- <code>AdminService</code> لإدارة المستخدمين.

الـ <code>Controller</code> دوره التنسيق فقط.

</div>

**EN:**

Business rules live in Domain/Application.

Controllers only handle HTTP concerns.

---

## 2) قاعدة البيانات و EF Core | Database & EF Core

### Q4: لماذا SQL Server و EF Core؟

<div dir="rtl">

**الإجابة:**

البيانات هنا علائقية.

يوجد موظفون، مستخدمون، أدوار، صلاحيات، وسجلات نشاط.

**SQL Server**

مناسب للجداول والعلاقات والقيود.

**EF Core**

يسهل:

- كتابة CRUD.
- إدارة Migrations.
- إعداد العلاقات.
- تتبع التغييرات.

**بدائل:**

- Dapper: أسرع في بعض الاستعلامات، لكن يحتاج SQL أكثر.
- ADO.NET: تحكم كامل، لكن كود كثير.

**الاختيار:**

EF Core مناسب لهذا المشروع.

</div>

**EN:**

SQL Server fits relational data.

EF Core provides productive data access, migrations, and model configuration.

### Q5: ما هي الجداول المهمة؟

<div dir="rtl">

**الإجابة:**

الجداول الأساسية:

- <code>Employees</code>: بيانات الموظفين.
- <code>AppUsers</code>: حسابات الدخول.
- <code>Roles</code>: الأدوار.
- <code>Permissions</code>: الصلاحيات.
- <code>UserRoles</code>: ربط المستخدم بالأدوار.
- <code>RolePermissions</code>: ربط الدور بالصلاحيات.
- <code>Modules</code>: تجميع الصفحات.
- <code>Pages</code>: صفحات النظام.
- <code>UserActivityLogs</code>: سجل النشاط.

</div>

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

### Q6: لماذا يوجد Unique Index على البريد الإلكتروني؟

<div dir="rtl">

**الإجابة:**

لأن البريد يجب ألا يتكرر.

لو اعتمدنا فقط على كود التطبيق،

قد يحدث Race Condition.

يعني طلبان يصلان في نفس اللحظة.

**الحل:**

- فحص في التطبيق لرسالة واضحة.
- Unique Index في قاعدة البيانات كحماية نهائية.

</div>

**EN:**

App check gives friendly errors.

DB unique index guarantees integrity under concurrency.

---

## 3) التحقق من البيانات | Validation

### Q7: لماذا التحقق في الواجهة والخادم؟

<div dir="rtl">

**الإجابة:**

الواجهة تعطي تجربة أفضل.

لكن الخادم هو المرجع الحقيقي.

**الواجهة:**

- تظهر الخطأ بسرعة.
- تقلل الطلبات الخاطئة.

**الخادم:**

- يحمي النظام من الطلبات اليدوية.
- يفرض القواعد دائمًا.

**قاعدة مهمة:**

لا تثق أبدًا في بيانات العميل فقط.

</div>

**EN:**

Client validation improves UX.

Server validation enforces security and correctness.

### Q8: ما هي قواعد التحقق المهمة؟

<div dir="rtl">

**الإجابة:**

أهم القواعد:

- الاسم الكامل: مطلوب، 3 إلى 100 حرف، كلمتان على الأقل.
- البريد الإلكتروني: مطلوب، صحيح، بلا تكرار، حد أقصى 254.
- المسمى الوظيفي: مطلوب، 2 إلى 100.
- القسم: مطلوب، 2 إلى 100.
- تاريخ التعيين: ليس في المستقبل، وليس قبل 1900.
- الراتب: أكبر من 0، وبحد أقصى خانتين عشريتين.

</div>

| Field | Rule | Why |
|---|---|---|
| Full name | 3-100, 2 words, letters/space/hyphen/apostrophe | يمنع قيم غير واقعية |
| Email | valid, normalized, unique, max 254 | يمنع التكرار والأخطاء |
| Job title | 2-100, limited chars | يحافظ على جودة البيانات |
| Department | 2-100, limited chars | يمنع رموز غريبة |
| Hire date | not future, >= 1900-01-01 | يمنع تواريخ مستحيلة |
| Salary | > 0, <= 1B, 2 decimals | يمنع قيم مالية خاطئة |

---

## 4) الرواتب | Payroll

### Q9: كيف يتم حساب الراتب؟

<div dir="rtl">

**الإجابة:**

الحساب يتم في <code>PayrollCalculator</code>.

**المعادلة:**

- إجمالي الراتب = الأساسي + البدلات.
- الضريبة = مجموع ضريبة الشرائح.
- التأمين = نسبة من الأساسي، مع Cap.
- الصافي = الإجمالي - الضريبة - التأمين - الخصومات.

**مهم:**

الحاسبة Pure Function.

لا تعتمد على قاعدة البيانات.

ولا تعتمد على API.

</div>

```mermaid
flowchart TD
    classDef in fill:#E3F2FD,stroke:#1565C0;
    classDef calc fill:#E8F5E9,stroke:#2E7D32;
    classDef out fill:#FFF3E0,stroke:#EF6C00;
    I[Employee + Month + Payroll Config]:::in --> G[Gross]:::calc
    G --> T[Marginal Tax]:::calc
    G --> S[Insurance]:::calc
    G --> N[Net Salary]:::out
    T --> N
    S --> N
    D[Other Deductions]:::in --> N
```

### Q10: لماذا decimal وليس double؟

<div dir="rtl">

**الإجابة:**

المال يحتاج دقة.

<code>double</code> قد يسبب أخطاء تقريب.

مثلاً قد تظهر أرقام مثل 0.30000000000004.

<code>decimal</code> مناسب أكثر للقيم المالية.

**قاعدة المشروع:**

- استخدم <code>decimal</code>.
- قرّب كل مكون مالي مرة واحدة.
- استخدم <code>AwayFromZero</code>.

</div>

**EN:**

`decimal` preserves base-10 financial precision better than `double`.

Each monetary component is rounded once with `MidpointRounding.AwayFromZero`.

---

## 5) Authentication و Authorization

### Q11: كيف يعمل تسجيل الدخول؟

<div dir="rtl">

**الإجابة:**

1. المستخدم يرسل اسم المستخدم وكلمة المرور.
2. الخادم يبحث في جدول <code>AppUsers</code>.
3. يتم التحقق من كلمة المرور بـ PBKDF2.
4. إذا نجح الدخول، يتم إنشاء JWT.
5. الواجهة ترسل الـ JWT مع كل طلب محمي.

</div>

```mermaid
sequenceDiagram
    participant User
    participant Frontend
    participant API
    participant DB
    User->>Frontend: username + password
    Frontend->>API: POST /api/auth/login
    API->>DB: Find user + roles + permissions
    DB-->>API: User record
    API->>API: Verify PBKDF2 hash
    API-->>Frontend: JWT + roles + permissions
    Frontend->>API: Authorization: Bearer token
    API-->>Frontend: 200 / 401 / 403
```

### Q12: ما الفرق بين Authentication و Authorization؟

<div dir="rtl">

**Authentication:**

من أنت؟

يعني إثبات الهوية.

**Authorization:**

ماذا يسمح لك أن تفعل؟

يعني الصلاحيات.

**في المشروع:**

- HR: كل شيء.
- Employee: Payslip الخاص به فقط.

</div>

**EN:**

Authentication proves identity.

Authorization decides allowed actions.

### Q13: لماذا لا نكتفي بإخفاء الأزرار في React؟

<div dir="rtl">

**الإجابة:**

إخفاء الزر ليس حماية.

المستخدم يمكنه فتح DevTools.

أو إرسال طلب مباشر إلى API.

**الحماية الحقيقية:**

على الخادم.

باستخدام:

- <code>[Authorize]</code>
- <code>[Authorize(Roles="HR")]</code>
- فحص ملكية Payslip.

</div>

**EN:**

UI hiding is UX, not security.

Server-side authorization is mandatory.

### Q14: أين يتم تخزين المستخدمين الآن؟

<div dir="rtl">

**الإجابة:**

المستخدمون الآن في قاعدة البيانات.

في جدول <code>AppUsers</code>.

ويوجد أيضًا جداول RBAC:

- Roles
- Permissions
- UserRoles
- RolePermissions

**قبل:**

كانت حسابات demo في config.

**بعد:**

أصبحت في DB مع hash/salt وعلاقات وأدوار.

</div>

**EN:**

Users are DB-backed now (`AppUsers` + RBAC tables), not config-only users.

---

## 6) Admin Dashboard

### Q15: ماذا تستطيع لوحة HR Admin أن تفعل؟

<div dir="rtl">

**الإجابة:**

لوحة Admin متاحة لدور HR.

تستطيع:

- عرض المستخدمين.
- إنشاء مستخدم جديد.
- تعديل مستخدم.
- تفعيل أو تعطيل مستخدم.
- ربط المستخدم بموظف.
- تعيين Roles.
- عرض Roles و Permissions.
- عرض Activity Log.

**ملاحظة:**

إدارة CRUD كاملة لكل Role/Permission ممكنة مستقبلًا.

لكن الأساس موجود في قاعدة البيانات والـ API.

</div>

```mermaid
flowchart TD
    classDef hr fill:#FCE4EC,stroke:#C2185B;
    classDef page fill:#E3F2FD,stroke:#1565C0;
    classDef api fill:#E8F5E9,stroke:#2E7D32;
    HR[HR User]:::hr --> AD[Admin Dashboard]:::page
    AD --> UAPI[/api/admin/users/]:::api
    AD --> RAPI[/api/admin/roles/]:::api
    AD --> AAPI[/api/admin/activity/]:::api
    UAPI --> DB[(DB)]:::api
    RAPI --> DB
    AAPI --> DB
```

---

## 7) معالجة الأخطاء | Error Handling

### Q16: ما هو RFC 7807؟ ولماذا استخدمناه؟

<div dir="rtl">

**الإجابة:**

RFC 7807 هو شكل قياسي لأخطاء HTTP API.

يعني بدل ما كل خطأ يرجع بشكل مختلف،

يرجع بنفس الهيكل.

**الفائدة:**

- الواجهة تفهم الخطأ بسهولة.
- الـ logs أسهل.
- التوثيق أوضح.

**شكل الخطأ:**

- <code>type</code>
- <code>title</code>
- <code>status</code>
- <code>detail</code>
- <code>traceId</code>
- <code>errors</code>

</div>

**EN:**

RFC 7807 (`ProblemDetails`) gives consistent machine-readable API errors.

### Q17: ماذا يحدث عند 401 و 403؟

<div dir="rtl">

**401 Unauthorized:**

المستخدم غير مسجل دخول.

أو الـ token غير صالح.

**403 Forbidden:**

المستخدم مسجل دخول.

لكن لا يملك الصلاحية.

**في المشروع:**

تم توحيد الاثنين عبر <code>ProblemStatusMiddleware</code>.

</div>

**EN:**

401 = not authenticated.

403 = authenticated but not allowed.

---

## 8) Logging و Health Check

### Q18: ما فائدة Structured Logging؟

<div dir="rtl">

**الإجابة:**

اللوج المنظم يسجل بيانات كخصائص.

ليس مجرد نص.

**مثال:**

بدل:

"User logged in"

نسجل:

- Username
- Roles
- EmployeeId
- TraceId

**الفائدة:**

- بحث أسهل.
- تحليل أسرع.
- مراقبة أفضل.

</div>

**EN:**

Structured logs are queryable and easier to monitor than plain text logs.

### Q19: لماذا يوجد /health؟

<div dir="rtl">

**الإجابة:**

نقطة <code>/health</code> تستخدمها الأنظمة لمعرفة:

هل الخدمة شغالة؟

هل قاعدة البيانات متصلة؟

**مهمة لـ:**

- Docker healthcheck.
- Kubernetes probes.
- Monitoring.

</div>

```mermaid
flowchart LR
    classDef ok fill:#E8F5E9,stroke:#2E7D32;
    classDef bad fill:#FFEBEE,stroke:#C62828;
    P[Probe] --> H["GET /health"]
    H --> DB[(Database)]
    DB -->|Connected| OK[Healthy]:::ok
    DB -->|Failed| BAD[Unhealthy]:::bad
```

---

## 9) Docker و CI

### Q20: لماذا Docker؟

<div dir="rtl">

**الإجابة:**

Docker يجعل التشغيل متكررًا.

نفس البيئة تعمل على أجهزة مختلفة.

**بدون Docker:**

- ثبت .NET
- ثبت Node
- ثبت SQL Server
- اضبط الإعدادات

**مع Docker:**

أمر واحد تقريبًا يشغل البيئة.

</div>

**EN:**

Docker reduces environment drift and simplifies local setup.

### Q21: ماذا يفعل docker-compose؟

<div dir="rtl">

**الإجابة:**

يشغل أكثر من خدمة معًا:

- SQL Server
- API
- Frontend

ويربط بينهم في شبكة واحدة.

ويحدد:

- ports
- volumes
- environment variables
- healthchecks

</div>

```mermaid
flowchart LR
    classDef c fill:#E3F2FD,stroke:#1565C0;
    FE[frontend container]:::c --> API[api container]:::c
    API --> DB[(sqlserver container)]:::c
```

### Q22: ماذا يفعل CI؟

<div dir="rtl">

**الإجابة:**

CI يعمل تلقائيًا عند Push أو Pull Request.

يتأكد أن:

- Backend يبني.
- Unit tests تعمل.
- Frontend يبني.
- Lint يمر.
- Docker files صالحة.

**الفائدة:**

يكتشف المشاكل قبل الدمج.

</div>

**EN:**

CI validates build, tests, lint, and Docker configuration automatically.

---

## 10) Frontend

### Q23: كيف تعمل الواجهة؟

<div dir="rtl">

**الإجابة:**

الواجهة مبنية بـ React + TypeScript.

**الخطوات:**

1. المستخدم يسجل الدخول.
2. الواجهة تخزن الجلسة.
3. ترسل JWT مع الطلبات.
4. تعرض الموظفين أو الرواتب حسب الدور.
5. HR يستطيع فتح Admin Dashboard.

</div>

### Q24: لماذا الواجهة لا تحسب الراتب؟

<div dir="rtl">

**الإجابة:**

لأن الحساب المالي يجب أن يكون موحدًا.

لو حسبته الواجهة والخادم بشكل منفصل،

قد تختلف النتائج.

**الحل:**

الخادم يحسب.

الواجهة تعرض فقط.

</div>

**EN:**

The server is the single source of truth for payroll calculations.

### Q25: كيف تم تحسين البحث؟

<div dir="rtl">

**الإجابة:**

تم استخدام Debounce.

بدل إرسال طلب مع كل حرف،

ننتظر 350ms.

هذا يقلل الضغط على الخادم.

</div>

---

## 11) الاختبارات | Testing

### Q26: ما نوع الاختبارات الموجودة؟

<div dir="rtl">

**الإجابة:**

يوجد Unit Tests باستخدام xUnit.

تغطي:

- حساب الرواتب.
- التحقق من البيانات.
- خدمات الموظفين.
- خدمات الرواتب.
- المصادقة.

**النتيجة الحالية:**

138 اختبار ناجح.

</div>

### Q27: لماذا لا توجد اختبارات DB حقيقية؟

<div dir="rtl">

**الإجابة:**

Unit Tests يجب أن تكون سريعة ومعزولة.

لذلك لا نستخدم DB حقيقية فيها.

**البديل لاحقًا:**

Integration Tests باستخدام SQL Server أو Testcontainers.

</div>

**EN:**

Current tests are fast isolated unit tests.

Integration/E2E tests are good future additions.

---

## 12) الأمان | Security

### Q28: كيف يتم تخزين كلمات المرور؟

<div dir="rtl">

**الإجابة:**

لا يتم تخزين كلمة المرور كنص واضح.

يتم استخدام:

- PBKDF2
- Salt عشوائي
- Hash

عند تسجيل الدخول:

يتم حساب hash للكلمة المدخلة ومقارنتها.

</div>

### Q29: هل demo users آمنة للإنتاج؟

<div dir="rtl">

**الإجابة:**

لا.

حسابات demo للتجربة فقط.

قبل الإنتاج:

- غيّر JWT key.
- غيّر كلمات المرور.
- استخدم Secret Manager.
- فعّل HTTPS.
- أضف Rate Limiting.

</div>

**EN:**

Demo credentials are for development/testing only.

Production needs secret management, HTTPS, and stronger identity controls.

---

## 13) قرارات وبدائل | Decisions & Alternatives

### Q30: ما أهم القرارات التقنية؟

| Area | Decision | Why | Alternative |
|---|---|---|---|
| Architecture | Layered/Clean-ish | testability, separation | N-Tier, Vertical Slice |
| DB access | EF Core | productivity, migrations | Dapper |
| Money | `decimal` | precision | `double` (bad for money) |
| Auth | JWT + RBAC | fits SPA/API | Cookie session |
| User store | DB-backed users | real persistence | Config-only users |
| Logging | Serilog structured | searchable logs | plain text logs |
| Health | `/health` DB check | ops readiness | no health endpoint |
| Container | Docker Compose | reproducible setup | manual install |
| CI | GitHub Actions | automated checks | manual testing only |

<div dir="rtl">

**الخلاصة:**

تم اختيار حلول بسيطة وواضحة ومناسبة لنطاق المشروع.

مع إمكانية التطوير مستقبلًا بدون إعادة كتابة كل شيء.

</div>
