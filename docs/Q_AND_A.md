# أسئلة وأجوبة مقترحة | Suggested Q&A

هذا الملف يحتوي أسئلة متوقعة مع إجابات ثنائية اللغة (عربي/إنجليزي) تغطي المشروع بالكامل: المعمارية، الـ Backend، الـ Frontend، الأمان، Docker، CI، Logging، Health Check، الاختبارات، والقرارات التقنية.

This file contains likely questions with bilingual answers (Arabic/English) covering the whole project: architecture, backend, frontend, security, Docker, CI, logging, health checks, testing, and technical decisions.

---

## 1) Architecture | المعمارية

### Q: Why did you choose this architecture?
**AR:** اخترت Layered Architecture بشكل قريب من Clean/Onion لأن المشروع يحتوي قواعد عمل مهمة (validation, payroll, auth) ويجب اختبارها بدون قاعدة بيانات أو HTTP. فصلت Domain وApplication وInfrastructure وAPI حتى تكون المسؤوليات واضحة.

**EN:** I used a pragmatic layered architecture close to Clean/Onion because the project has important business rules (validation, payroll, auth) that must be testable without DB or HTTP. Domain, Application, Infrastructure, and API keep responsibilities clear.

### Q: Why not N-Tier / Microservices / Vertical Slice?
**AR:** N-Tier التقليدي غالبًا يربط الأعمال بالبيانات بشكل أقوى ويصعّب الاختبار. Microservices ثقيلة لهذا النطاق. Vertical Slice مناسبة للمشاريع الكبيرة جدًا؛ هنا الطبقات الأربع أوضح وأسهل.

**EN:** Traditional N-Tier often couples business and data too tightly. Microservices are too heavy for this scope. Vertical slices fit larger feature-heavy systems; four clear layers are enough here.

### Q: Where does business logic live?
**AR:** قواعد المجال في Domain/Application. مثال: حساب الراتب في `PayrollCalculator`, التحقق في `EmployeeValidator`, قواعد تسجيل الدخول في `AuthService`. الـ Controllers تنسق HTTP فقط.

**EN:** Business rules live in Domain/Application. Payroll calculation is in `PayrollCalculator`, validation in `EmployeeValidator`, login rules in `AuthService`. Controllers only coordinate HTTP.

---

## 2) Backend & API | الخلفية وواجهة الـ API

### Q: Why ASP.NET Core Web API?
**AR:** لأنه مناسب لبناء REST APIs، يدعم DI وMiddleware وValidation وAuthentication وSwagger بشكل قوي، ويتكامل جيدًا مع EF Core وSQL Server.

**EN:** ASP.NET Core Web API is strong for REST APIs, with built-in DI, middleware, validation, authentication, Swagger integration, and excellent EF Core/SQL Server support.

### Q: How are errors returned?
**AR:** كل الأخطاء ترجع RFC 7807 `application/problem+json` مع `traceId`. هناك `ExceptionHandlingMiddleware` للأخطاء، و`ProblemStatusMiddleware` لـ 401/403، وإعداد `InvalidModelStateResponseFactory` لأخطاء model binding.

**EN:** All errors return RFC 7807 `application/problem+json` with `traceId`. `ExceptionHandlingMiddleware` handles exceptions, `ProblemStatusMiddleware` handles 401/403, and `InvalidModelStateResponseFactory` standardizes model binding errors.

### Q: Why RFC 7807?
**AR:** لأنه معيار معروف يجعل شكل الخطأ ثابتًا عبر كل endpoints، ويسهل على frontend والـ API clients التعامل معه.

**EN:** It is a standard format that keeps errors consistent across endpoints and easy for frontend/API clients to handle.

---

## 3) Validation | التحقق

### Q: Why validate on both client and server?
**AR:** العميل يعطي تجربة سريعة، لكن الخادم هو المرجع النهائي. أي شخص يمكنه تجاوز الواجهة واستدعاء API مباشرة.

**EN:** Client validation gives fast UX, but server validation is authoritative. Anyone can bypass the UI and call the API directly.

### Q: What new validations were added?
**AR:** الاسم يجب أن يكون 3 أحرف على الأقل، كلمتين على الأقل، حروف مع `-` أو `'` فقط. البريد بلا نقاط متتالية وبحد أقصى 254. المسمى الوظيفي 2-100 مع رموز محدودة. القسم 2-100. تاريخ التعيين ليس قبل 1900 ولا في المستقبل. الراتب أكبر من 0، حتى خانتين عشريتين، وبحد أقصى.

**EN:** Full name must be at least 3 chars, at least two words, letters/hyphen/apostrophe only. Email max 254 and no consecutive dots. Job title 2-100 with limited punctuation. Department 2-100. Hire date not before 1900 and not in future. Salary > 0, max 2 decimals, upper limit.

### Q: How is email uniqueness guaranteed?
**AR:** أولًا فحص في الخدمة لرسالة واضحة، ثم Unique Index `UX_Employees_Email` في قاعدة البيانات كحماية نهائية ضد race conditions.

**EN:** First a service check for a clear message, then DB unique index `UX_Employees_Email` as the final race-condition guard.

---

## 4) Payroll | الرواتب

### Q: How is payroll calculated?
**AR:** `Gross = Base + Allowances`. الضريبة progressive marginal على الشرائح. التأمين = `min(BaseSalary * Rate, Cap)` والـ cap يُعتبر مستهلكًا فقط إذا التجاوز أكبر من cap وليس مساويًا له. `Net = Gross - Tax - Insurance - OtherDeductions`.

**EN:** `Gross = Base + Allowances`. Tax is progressive marginal by bracket. Insurance = `min(BaseSalary * Rate, Cap)` and cap is reached only when uncapped contribution is strictly greater than cap. `Net = Gross - Tax - Insurance - OtherDeductions`.

### Q: Why is PayrollCalculator a pure function?
**AR:** لأنه سهل الاختبار، لا يعتمد على DB/HTTP/Clock، ويعطي نفس النتيجة لنفس المدخلات. هذا يقلل bugs في منطق مالي حساس.

**EN:** It is easy to test, has no DB/HTTP/clock dependency, and returns the same output for the same input. That reduces bugs in sensitive financial logic.

### Q: Why decimal and not double?
**AR:** `decimal` مناسب للمال لأنه يحافظ على الدقة العشرية. `double/float` قد يسبب أخطاء تقريب ثنائية.

**EN:** `decimal` is appropriate for money because it preserves decimal precision. `double/float` can introduce binary rounding errors.

---

## 5) Authentication & Authorization | المصادقة والتفويض

### Q: How does JWT auth work here?
**AR:** المستخدم يرسل username/password إلى `/api/auth/login`. الخادم يتحقق من كلمة المرور باستخدام PBKDF2 hash+salt. إذا صحيحة، يصدر JWT فيه role وemployeeId ومدة انتهاء. الطلبات التالية ترسل `Authorization: Bearer <token>`.

**EN:** User posts username/password to `/api/auth/login`. Server verifies password using PBKDF2 hash+salt. On success it issues a JWT with role, employeeId, expiry. Next requests send `Authorization: Bearer <token>`.

### Q: What can HR and Employee do?
**AR:** HR يمكنه كل عمليات الموظفين وأي payslip. Employee يمكنه فقط payslip الخاص به (`employeeId` في التوكن يجب أن يساوي id المطلوب).

**EN:** HR can do all employee operations and view any payslip. Employee can only view their own payslip (`employeeId` claim must match requested id).

### Q: Why not only hide buttons in React?
**AR:** لأن إخفاء الزر ليس أمانًا. أي شخص يمكنه إرسال طلب مباشر للـ API. لذلك التفويض الحقيقي في الخادم باستخدام `[Authorize]` وفحص ملكية payslip.

**EN:** Hiding buttons is not security. Anyone can call the API directly. Real authorization is enforced server-side with `[Authorize]` and payslip ownership checks.

### Q: Why JWT instead of sessions?
**AR:** JWT مناسب لـ API/SPA وSwagger وتجربة بسيطة stateless. الجلسات بديل جيد خصوصًا مع cookies وCSRF، لكن JWT كان أوضح لمتطلبات التقييم.

**EN:** JWT fits API/SPA/Swagger and simple stateless demos. Cookie sessions are a good alternative, especially with CSRF protections, but JWT was clearer for this assessment.

---

## 6) Dependency Injection | حقن الاعتماديات

### Q: What is DI in simple words?
**AR:** بدل ما الكلاس يصنع أدواته بنفسه، يطلبها من الخارج. هذا يجعل الكود أسهل في الاختبار والتغيير.

**EN:** Instead of a class creating its own tools, it asks for them from outside. This makes code easier to test and change.

### Q: Where is DI configured?
**AR:** في `Application/DependencyInjection.cs`, `Infrastructure/DependencyInjection/DependencyInjection.cs`, و`Program.cs`.

**EN:** In `Application/DependencyInjection.cs`, `Infrastructure/DependencyInjection/DependencyInjection.cs`, and `Program.cs`.

### Q: What lifetimes did you use?
**AR:** Scoped للخدمات وDbContext وRepository. Singleton للـ clock وJWT generator وuser store وoptions لأنها stateless أو config ثابت.

**EN:** Scoped for services/DbContext/repository. Singleton for clock, JWT generator, user store, and options because they are stateless or fixed config.

---

## 7) Docker & Docker Compose | دوكر

### Q: Why Docker?
**AR:** لتشغيل نفس البيئة على أي جهاز بدون تثبيت يدوي لكل الاعتماديات. يقلل مشكلة "يعمل على جهازي فقط".

**EN:** To run the same environment on any machine without manual dependency setup. It reduces "works on my machine" problems.

### Q: What does docker-compose do?
**AR:** يشغل عدة خدمات معًا: SQL Server، API، Frontend. يربطهم بشبكة داخلية، يضبط env vars، ports، volumes، ويجعل API ينتظر صحة SQL Server.

**EN:** It runs multiple services together: SQL Server, API, frontend. It wires networks, env vars, ports, volumes, and makes API wait for SQL Server health.

### Q: Why multi-stage Dockerfile for API?
**AR:** مرحلة build تحتوي SDK لبناء التطبيق، ومرحلة runtime تحتوي ASP.NET فقط. النتيجة صورة أصغر وأكثر أمانًا.

**EN:** Build stage has SDK to compile/publish; runtime stage has only ASP.NET runtime. Result is smaller and safer.

### Q: Why nginx for frontend?
**AR:** nginx خفيف وممتاز لملفات static. كما يعمل reverse proxy لـ `/api` فيسهل نفس الأصل ويخفي تفاصيل port الداخلية.

**EN:** nginx is lightweight and ideal for static files. It also reverse-proxies `/api`, simplifying same-origin behavior and hiding internal ports.

---

## 8) CI | التكامل المستمر

### Q: What does CI check?
**AR:** يبني Backend، يشغل الاختبارات، يبني Frontend، يشغل lint، ويتحقق من docker compose ويبني صور Docker.

**EN:** It builds backend, runs tests, builds frontend, runs lint, validates docker compose, and builds Docker images.

### Q: Why is CI important?
**AR:** يكتشف المشاكل مبكرًا قبل merge، ويجعل حالة المشروع واضحة في GitHub.

**EN:** It catches issues early before merge and makes project health visible on GitHub.

---

## 9) Structured Logging & Health | السجلات وفحص الصحة

### Q: Why structured logging?
**AR:** لأنه يسجل خصائص مثل `EmployeeId` و`Role` و`StatusCode` بشكل قابل للبحث والتحليل، وليس نصًا حرًا فقط.

**EN:** It logs properties like `EmployeeId`, `Role`, and `StatusCode` in a queryable form, not just free text.

### Q: Why health check?
**AR:** `/health` يسمح لـ Docker أو orchestrator بمعرفة هل الخدمة شغالة وقادرة على الاتصال بقاعدة البيانات.

**EN:** `/health` lets Docker or an orchestrator know whether the service is up and can connect to the database.

### Q: Is /health public?
**AR:** نعم، عن قصد، لأنه probe تشغيلي. لكنه لا يكشف أسرار؛ فقط حالة صحية.

**EN:** Yes, intentionally. It is an operational probe. It does not expose secrets, only health status.

---

## 10) Frontend | الواجهة الأمامية

### Q: How does the frontend start?
**AR:** `npm install` ثم `npm run dev`. نقطة الدخول `main.tsx` تركب `AuthProvider` و`App`. `App.tsx` يحدد routes وguards.

**EN:** `npm install` then `npm run dev`. `main.tsx` mounts `AuthProvider` and `App`. `App.tsx` defines routes and guards.

### Q: How does frontend handle auth?
**AR:** يخزن token/session بعد login، يضيف Bearer header في `api/client.ts`, يحمي routes بـ `RequireAuth`, وعند 401 يمسح الجلسة.

**EN:** It stores token/session after login, injects Bearer header in `api/client.ts`, protects routes with `RequireAuth`, and clears session on 401.

### Q: Does frontend calculate payroll?
**AR:** لا. يعرض فقط القيم القادمة من API. هذا يمنع اختلاف الحسابات بين الواجهة والخادم.

**EN:** No. It renders values returned by API only. This prevents UI/server calculation mismatch.

### Q: How is search optimized?
**AR:** باستخدام debounce 350ms في `useDebouncedValue` حتى لا يرسل طلب مع كل حرف.

**EN:** With a 350ms debounce in `useDebouncedValue` so it doesn't send a request on every keystroke.

---

## 11) Testing | الاختبارات

### Q: What kind of tests exist?
**AR:** Unit tests بـ xUnit تغطي payroll, validation, employee service, auth. لا تستخدم DB أو شبكة أو وقت حقيقي.

**EN:** xUnit unit tests cover payroll, validation, employee service, and auth. No DB/network/real clock.

### Q: Why no DB in unit tests?
**AR:** لجعلها سريعة وحتمية ولتركيزها على قواعد العمل. اختبارات integration مع SQL Server/Testcontainers يمكن إضافتها لاحقًا.

**EN:** To keep them fast and deterministic and focused on business rules. SQL Server/Testcontainers integration tests can be added later.

### Q: How many tests pass?
**AR:** 138 اختبار Unit ناجح.

**EN:** 138 unit tests passing.

---

## 12) Tradeoffs & Future Improvements | المفاضلات والتحسينات

### Q: What are the main tradeoffs?
**AR:** المستخدمون التجريبيون يتم seeding لهم في قاعدة البيانات للتسهيل، لكن ليس هذا نظام هوية كامل للإنتاج. لا يوجد salary history. لا يوجد integration tests في CI. الـ frontend بدون E2E tests.

**EN:** Demo users are seeded into the database for convenience, but this is still not a full production identity system. No salary history. No integration tests in CI. No frontend E2E tests.

### Q: What would you improve next?
**AR:** ASP.NET Identity/OpenIddict, refresh tokens, rate limiting, salary history/snapshots, Testcontainers integration tests, Playwright E2E, audit logs, export PDF/CSV.

**EN:** ASP.NET Identity/OpenIddict, refresh tokens, rate limiting, salary history/snapshots, Testcontainers integration tests, Playwright E2E, audit logs, PDF/CSV export.

### Q: What was the most sensitive part?
**AR:** منطق الرواتب لأنه مالي ويحتاج دقة في الشرائح والتقريب والتطابق. لذلك تم عزله كدالة نقية وتغطيته باختبارات كثيرة.

**EN:** Payroll logic, because it is financial and needs precision in brackets, rounding, and reconciliation. That's why it was isolated as a pure function and heavily tested.
