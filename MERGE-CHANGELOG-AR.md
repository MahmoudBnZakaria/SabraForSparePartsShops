# سجل الدمج — واجهة v43 + إصلاحات النسخة الأخيرة

**التاريخ:** 17 ديسمبر 2026
**الأساس (اللي فضل زي ما هو):** `v43-phase3zq` — الواجهة اللي اخترتها
**المصدر (اللي اتاخد منه):** `sabra-final-dbe2a24-fixed`
**القاعدة اللي اتمشت عليها:** الواجهة ملمستهاش. صفر ملف تحت `SabraForSpareParts/` اتغير.

---

## الحالة النهائية (نتيجة التحقق)

| البند | v43 قبل الدمج | النسخة المدمجة |
|---|---|---|
| بناء الحل (Build) | 0 أخطاء / 925 تحذير | **0 أخطاء** / 928 تحذير |
| عدد الشاشات | 49 | **49** |
| ملفات طبقة العرض المتغيرة | — | **0** |

تفصيل عدد الشاشات: 40 شاشة في `SabraForSpareParts/Screens` (بدون ملفات `.Designer.cs`) + 9 في جذر المشروع
(`frmLogin`, `frmMain`, `frmCompatibilityEdit`, `frmConnectionSetup`, `frmSupplierEdit`,
`ucTopBar`, `ucMenue`, `ucBottomBar`, `MenuScreen`).

اتأكدت بمقارنة كاملة (diff) إن مجلد `SabraForSpareParts` كله مطابق بالبايت لنسخة v43،
فمفيش شاشة اتضافت ولا اتشالت ولا ملف Designer اتلمس.

> ملاحظة على البناء: تم على .NET 8 SDK بنسخة Windows targeting (بناء فقط، من غير تشغيل).
> التحذيرات الزيادة (3) كلها nullability في ملفات طبقة الأعمال اللي اتغيرت، مفيش ولا تحذير جديد في الواجهة.

---

## 1) اللي اتحمل من النسخة الأخيرة

### أ) مجلد `database/` بالكامل (13 ملف)

| الملف | اللي فيه |
|---|---|
| `01_create_database.sql` | مستوى التوافق بقى 150 على SQL 2019 و160 على 2022+، وشيل `WAIT_STATS_CAPTURE_MODE` اللي كان بيوقف التثبيت على 2019 |
| `02_schema.sql` | إضافة `GO` بين الدفعات (299 → 339)، وتحديث 2 Views: `v_CurrentTreasuryBalance` و`v_NetCashPosition`. **صفر جدول وصفر عمود اتغيروا** (32 جدول زي ما هم، ونفس 28 View) |
| `03_procedures.sql` | إضافة `GO` بعد كل `SET ANSI_NULLS / QUOTED_IDENTIFIER` (121 → 238)، و8 إجراءات اتعدلت. **صفر إجراء اتضاف وصفر اتشال** (120 زي v43) |
| `04_login_and_grants.sql` | مطابق لنسخة v43 |
| `05_seed_reference_data.sql` | مطابق لنسخة v43 |
| `08_partial_receipt.sql` | مطابق لنسخة v43 |
| `09_migrate_permissions.sql` | مطابق لنسخة v43 |
| `06_add_deferred_payment_method.sql` | **جديد** — يضيف طريقة دفع «آجل» (الفاتورة الآجلة كانت بتتسجل «نقدي») |
| `10_audit_fixes.sql` | **جديد** — بند 96 (قفل المرتجع)، بند 97 (منع مدفوع من غير طريقة دفع)، بند 10 (فترة الأكثر مبيعًا)، بند 98 (ترتيب ثابت للمخزون) |
| `11_fix_dashboard_procedures.sql` | **جديد** — إصلاح SQL 8144 في لوحة التحكم + إجراءين كانوا ناقصين في الداتابيز |
| `30_demo_database.sql` | **جديد** — بيانات تجريبية كبيرة (مش جزء من التثبيت العادي، وفيه بوابة تأكيد قبل أي مسح) |
| `31_perf_indexes.sql` | **جديد** — فهارس تغطية على الاستعلامات الفعلية |
| `99_verify.sql` | العدد المتوقع بقى 120 إجراء بدل 117 |

**الإجراءات الـ8 اللي اتعدلت في `03_procedures.sql`:**

| الإجراء | التغيير |
|---|---|
| `sp_Returns_Add` | الأثر المالي كله (رصيد العميل + الرد النقدي) جوه نفس المعاملة، + قفل على القطعة والفاتورة قبل التحقق، + بارامترات جديدة `@RefundCash` / `@PaymentMethodID` / `@NewRefundAmount` (كلها لها Default) |
| `sp_Expense_Delete` | الحذف النهائي اتشال؛ بقى بينادي `sp_Expense_Void` (حركة عكسية + `Is_Voided` + سجل تدقيق). بارامترات `@UserID` و`@Reason` جديدة لها Default |
| `sp_Expense_Reverse` | بقى غلاف على `sp_Expense_Void` كمان، فمش ممكن يرجّع المبلغ مرتين. `@ReversalTransactionTypeID` بقى اختياري |
| `sp_PurchaseOrder_Add` | الدفعة المقدمة بقت تترحّل للخزنة جوه نفس المعاملة، + بارامترين جديدين `@PaymentMethodID` / `@PaymentTransactionTypeID` |
| `sp_SalesInvoice_Add` | مبلغ مدفوع > 0 من غير طريقة دفع/نوع حركة خزنة بقى يترفض بـ THROW 50045 بدل ما يتسجل من غير حركة خزنة |
| `sp_Report_TopSellingParts` | بارامترات فترة اختيارية `@From` / `@To` |
| `sp_Inventory_SearchPaged` | ترتيب ثابت `Part_Name, Part_ID` عشان ترقيم الصفحات |
| `sp_AuditLog_GetAll` | `@To` بقى غير شامل (`<` بدل `<=`) |

### ب) طبقة البيانات والأعمال — 13 ملف C#

**`Sabra_DataLayer` (6 ملفات):**

| الملف | اللي فيه |
|---|---|
| `DataAccess/clsReturnsDAL.cs` | `Add` بقى بيرجّع `out decimal refundAmount` وبيبعت `@RefundCash` و`@PaymentMethodID` للإجراء |
| `DataAccess/clsExpenseDAL.cs` | `Delete(int, int userID)` بدل `Delete(int)` |
| `DataAccess/clsReportsDAL.cs` | `GetTopSellingParts(top, from, to)` + معالجة خطأ 8144 برسالة مفهومة لو الداتابيز قديمة |
| `DataAccess/clsCarCompatibiltyDAL.cs` | `AddRange` — استيراد التوافقات في معاملة واحدة (كان صف-صف) |
| `clsConnectionManager.cs` | مهلة اتصال 5 ثواني، سماح تلقائي بالشهادة الذاتية مع تحذير، الافتراضي `Encrypt=True;TrustServerCertificate=False` |
| `clsLogger.cs` | الكتابة على القرص بقت في الخلفية (مش بتوقف الرسم) |

**`Sabra_LogicLayer` (7 ملفات):**

| الملف | اللي فيه |
|---|---|
| `clsReturnsBusiness.cs` | شال التلات استدعاءات المتسلسلة (رصيد العميل + الخزنة) وخلاهم في الإجراء نفسه |
| `clsExpenseBusiness.cs` | `Delete` بقى «إلغاء» بدل حذف نهائي، و`Reverse` بيعدي على نفس مسار الإلغاء |
| `clsReportsBusiness.cs` | تمرير الفترة لـ `GetTopSellingParts` |
| `clsCompatibilityBusiness.cs` | `AddRange` مع فلترة الصفوف الناقصة والصلاحية |
| `clsOperationResult.cs` | `FailureKind` (Validation / Connection / Permission / NotFound / Unexpected) و`CanRetry` |
| `clsBusinessBase.cs` | بيصنّف الفشل بالـ `FailureKind` بدل نص واحد |
| `clsSalesInvoiceBusiness.cs` | تحقق من وجود نوع حركة التحصيل قبل حفظ فاتورة فيها مدفوع |

### ج) سكريبت التركيب (ملفين)

`setup-and-run.cmd` و`setup-and-run.ps1` — مكانهم في جذر المصدر مش جوه `database/` زي ما كان متوقع،
وبينادوا على `06` و`10` و`11` الجديدة، فلو كنت شلتهم كان التثبيت هيبقى ناقص.
السكريبت مالوش أي علاقة بالواجهة: بيتأكد من SQL، يعمل الداتابيز، يولّد بيانات تجريبية، يبني، ويشغّل.

---

## 2) اللي اتساب عمدًا (مش نسيان)

| الحاجة | السبب |
|---|---|
| كل ملفات `SabraForSpareParts/` (Screens، CustomControls، clsFormShell / clsFormFlow / clsScreenShell / clsScreen / clsScreenHeader / clsScreenLoader / clsScreenRows / clsScreenActions / clsLayoutDiag / clsDialogLayout / clsErrorDetails / clsFilterFields / clsStatCards / clsStatCardView / clsTableLayoutSafe / clsMenuIcons / SabraComboField، Program.cs، كل الـ Designers والـ resx، frmMain، ucTopBar / ucMenue / ucBottomBar) | طبقة العرض — تعليمتك: ملمسهاش |
| `frmCompatibilityEdit.resx` / `frmConnectionSetup.resx` / `frmSupplierEdit.resx` / `frmErrorDetails.cs` / `ucScreenError.cs` | واجهة |
| `SabraForSpareParts.csproj.user` | إعدادات IDE شخصية |
| `SabraForSpareParts.sln` | الفرق سطور CRLF/LF بس، مفيش أي مشروع أو مرجع مختلف |
| `README.md` | الفرق سطر واحد بس (117 → 120 إجراء) — سيبته على نسخة v43، وشوف بند الغامض تحت |
| `FINAL-REPORT.md` / `PERF-REPORT.md` / `CHANGELOG-REVIEW-FIXES.md` | تقارير عن البناء الجديد كله، بتتكلم عن شاشات مش موجودة في v43 |

---

## 3) الملفات الغامضة — محتاج قرارك فيها

دي حاجات **مش واجهة** بس برضه مش داخلة في اللي طلبته حرفيًا، فسِبتها على نسخة v43
بدل ما أقرر لوحدي:

| الملف | اللي جواه | ليه مش واضح | اقتراحي |
|---|---|---|---|
| `README.md` | نفس ملف v43 بالحرف ما عدا سطر واحد: عدد الإجراءات 117 → 120 | توثيق مش كود؛ لو خدته بيبقى مطابق للداتابيز المدمجة | خده، هو أدق |
| `FINAL-REPORT.md`, `PERF-REPORT.md`, `CHANGELOG-REVIEW-FIXES.md` | تقارير عن نسخة `sabra-final` بالكامل | فيها كلام عن شاشات/شِل مش موجود في v43، فلو حطيتها في التسليم هتضلل | اسيبهم بره |
| `clsBackupScheduler.cs` و`clsBackupSettings.cs` | منطق جدولة النسخ الاحتياطي والإعدادات — **مش واجهة** | بس ملفاتهم جوّه مشروع العرض `SabraForSpareParts`، وتعليمتك «ولا ملف واحد من طبقة العرض» | لو عايزهم: ينقلوا لـ `Sabra_LogicLayer` ويعاد ربطهم بالشاشة (شغل واجهة) — أنا ما عملتهاش |

---

## 4) المخاطر والقيود (اقرا الجزء ده قبل التطبيق)

### 4.1 الداتابيز والبرنامج لازم يتنزّلوا مع بعض — إجباري
الكود المدمج بيبعت بارامترات جديدة للإجراءات دي، فلو شغّلت النسخة دي على داتابيز v43 القديمة:

| الحالة | اللي بيحصل |
|---|---|
| تسجيل مرتجع | يفشل بـ SQL 8144 (`@RefundCash` زيادة) |
| إلغاء/حذف مصروف | يفشل بـ SQL 8144 (`@UserID` زيادة) |
| لوحة التحكم والأكثر مبيعًا | شغالة (الكود مش بيبعت الفترة لو مفيش فترة) |
| باقي الشاشات | شغالة |

**الحل:** شغّل `06` و`10` و`11` على الداتابيز الموجودة (كلهم `CREATE OR ALTER` وآمنين للتشغيل أكتر من مرة)،
أو استخدم `setup-and-run.cmd`.

### 4.2 «الدفعة المقدمة بتروح الخزنة» — موجودة في الداتابيز بس، **مش متاحة من واجهة v43**
دي أهم نقطة في تقريرك عن الخطر، والنتيجة:

- `sp_PurchaseOrder_Add` بقى بيرمي **THROW 50046** لو `@PaidAmount > 0` من غير طريقة دفع ونوع حركة خزنة.
- `clsPurshaseOrderDAL.Add` **مش بيبعت** `@PaymentMethodID` ولا `@PaymentTransactionTypeID` — **ولا في النسخة الأخيرة نفسها**. الملف مطابق بالحرف بين النسختين.
- `clsPurchaseOrderBusiness.CreatePO` بياخد `po.PaidAmount` من الشاشة، وشاشة `ucNewPurchaseOrder` في v43 **مبتحددش** `PaidAmount` خالص (بيفضل صفر).

يعني: **مفيش كسر دلوقتي** (كل أوامر الشراء بتتسجل بدفعة صفر، فالإجراء مش بيوصل للفحص)،
بس **الميزة نفسها مش شغالة من الواجهة**. تشغيلها محتاج تعديل في `ucNewPurchaseOrder` (اختيار طريقة دفع)
+ بارامترات في الـ DAL والـ Business — يعني شغل واجهة، وده اللي سيبته لك.
قولي لو عايز أجهّز الطبقتين (DAL + Business) ويسيب الشاشة عليك.

### 4.3 تحقق جديد على فاتورة البيع (تغيير سلوك)
`sp_SalesInvoice_Add` بقى يرفض أي فاتورة فيها مدفوع > 0 من غير طريقة دفع/نوع حركة تحصيل (THROW 50045)،
والـ `clsSalesInvoiceBusiness` بقى يوقفها قبل الداتابيز برسالة عربية لو نوع حركة التحصيل مش موجود في البيانات المرجعية.
v43 بياخد طريقة الدفع من الكومبو، فالمسار العادي سليم؛ بس لو المستخدم كتب مبلغ مدفوع والكومبو فاضي، الحفظ هيفشل برسالة (وده الصح، كان قبل كده بيسجل فلوس من غير حركة خزنة).

### 4.4 حذف المصروف بقى إلغاء
`clsExpenseBusiness.Delete` بقى بيلغي المصروف ويرجّع المبلغ للخزنة، والرسالة اللي بتظهر في الشاشة اتغيرت:
«تم إلغاء المصروف وإرجاع المبلغ للخزنة (الحذف النهائي غير مسموح).» — نفس الزرار، نتيجة مختلفة عن قبل.

### 4.5 سجل التدقيق: `@To` بقى غير شامل
v43 بيبعت `to = آخر اليوم (23:59:59.9999999)`، والإجراء الجديد بيقارن `<`. الفرق العملي صفر إلا لو فيه حركة
مسجلة بالظبط على `.9999999` من الثانية الأخيرة — احتمال نظري بس، مش محتاج تعديل.

### 4.6 `clsConnectionManager` — تغيير سلوك اتصال
الافتراضي بقى `Encrypt=True;TrustServerCertificate=False` مع سماح تلقائي بالشهادة الذاتية + مهلة 5 ثواني.
على SQL Express محلي بيشتغل (بيسمح بالشهادة ويسجل تحذير)، بس ده تغيير في طريقة الاتصال على جهاز العميل.
**لو مش مرتاح له:** رجّع ملف واحد بس من v43 — `Sabra_DataLayer/clsConnectionManager.cs` — والباقي يفضل شغال،
مفيش أي ملف تاني بيعتمد عليه.

### 4.7 حاجات اتحملت وهي غير مستخدمة من واجهة v43 (مش مشكلة، للعلم)
- `clsCompatibilityBusiness.AddRange` / `clsCarCompatibiltyDAL.AddRange`: استيراد التوافقات في معاملة واحدة — موجود بس شاشة الاستيراد القديمة في v43 لسه صف-صف، فمش بتستفيد منه.
- `clsOperationResult.FailureKind` و`CanRetry`: الواجهة مش بتقراهم، فمفيش أي أثر مرئي.
- `GetTopSellingParts(top, from, to)`: شاشة v43 بتنادي من غير فترة، فبترجع الإجمالي زي الأول.

### 4.8 سكريبت التركيب مش بيشغّل `31_perf_indexes.sql`
`setup-and-run.ps1` بيشغّل 01, 02, 03, 05, 06, 08, 10, 11. الفهارس (`31`) اختيارية ومش داخلة،
فلو عايز مكسب الأداء شغّلها مرة يدوي من SSMS (آمنة للتشغيل أكتر من مرة).
و`30_demo_database.sql` بيانات تجريبية بحتة — متشغلهاش على داتابيز فيها شغل حقيقي.

---

## 5) إزاي تطبّق، وإزاي ترجع

**التطبيق:** فك الضغط، وبعدين شغّل `setup-and-run.cmd` (هو بيعمل الداتابيز لو ناقصة ويبني)،
أو لو عندك داتابيز شغالة: شغّل `database/06`, `10`, `11` (و`31` لو عايز) وبعدها `dotnet build`.

**التراجع:** كل التغييرات في 13 ملف C# + مجلد `database`. لو حبيت ترجع أي جزء:
- ترجع الواجهة؟ مفيش حاجة ترجعها، هي أصلًا ملفات v43.
- ترجع الاتصال القديم؟ ملف واحد: `Sabra_DataLayer/clsConnectionManager.cs` من v43.
- ترجع إصلاحات الداتابيز؟ رجّع مجلد `database` من v43 (بس ساعتها لازم ترجّع الـ 13 ملف C# كمان، وإلا المرتجع والمصروف هيفشلوا).
