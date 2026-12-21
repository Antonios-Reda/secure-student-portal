# دليل تشغيل مشروع Secure Student Portal على Windows

هذا الدليل يوضح خطوات تجهيز وتشغيل المشروع بالكامل على جهاز يعمل بنظام Windows باستخدام **SQL Server**، بالإضافة إلى طريقة التشغيل السريعة في المرات التالية، وأهم المشاكل الشائعة وحلولها أثناء العرض (Demo).

---

## 1. المتطلبات الأساسية (Prerequisites)

تأكد من تثبيت الأدوات التالية قبل البدء:

| الأداة | الإصدار المطلوب | الوظيفة | رابط التحميل |
| :--- | :--- | :--- | :--- |
| **.NET SDK** | 8.0 (`8.0.4xx` أو أحدث) | بناء وتشغيل الـ Backend API | [تحميل .NET 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) |
| **Node.js** | 18 LTS أو أحدث (20 ممتاز) | بناء وتشغيل واجهة React | [تحميل Node.js](https://nodejs.org) |
| **SQL Server** | 2019 أو 2022 (Full أو Express) | قاعدة البيانات الرئيسية للمشروع | مثبت مسبقاً على الجهاز |
| **EF Core CLI** | 8.x (`8.0.11`) | إنشاء الجداول وتطبيق الـ Migrations | يُثبّت عبر PowerShell في الخطوات التالية |

للتحقق من تثبيت `.NET` و `Node.js`، افتح PowerShell جديد ونفّذ:

```powershell
dotnet --version      # يجب أن يطبع 8.0.x
node --version        # يجب أن يطبع v18.x أو أحدث
npm --version
```

> **تنبيه:** إذا طبع أمر `dotnet --version` إصدار 6 أو 7، يجب تثبيت **.NET 8 SDK** لأن المشروع مبني على `net8.0`.

---

## 2. تجهيز المشروع لأول مرة (First-Time Setup)

### 2.1 تحميل المشروع
افتح PowerShell في المجلد الذي تضع فيه مشاريعك (تأكد أن المسار لا يحتوي على مسافات مثل `C:\Projects\`) وانسخ المشروع من GitHub:

```powershell
cd C:\Projects
git clone <REPO_URL>
cd secure-student-portal
```

---

### 2.2 ربط المشروع بـ SQL Server
1. افتح الملف `backend\appsettings.json` (وكذلك `backend\appsettings.Development.json` إذا كان يحتوي على قسم `ConnectionStrings`).
2. عدّل قيمة `SqlServer` لتشير إلى السيرفر المثبت على جهازك:

```json
"ConnectionStrings": {
  "SqlServer": "Server=localhost;Database=SecureStudentPortal;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

> **ملاحظات هامة:**
> * إذا كنت تتصل في SQL Server Management Studio (SSMS) باسم Instance محدد مثل `.\SQLEXPRESS`، استبدل `localhost` بـ `.\\SQLEXPRESS` (مع مراعاة كتابة علامتي `\\` داخل ملف JSON).
> * في حال استخدام SQL Server Authentication بدلاً من Windows Authentication، استخدم الصيغة:
>   `Server=localhost;Database=SecureStudentPortal;User Id=sa;Password=YourPassword;MultipleActiveResultSets=true;TrustServerCertificate=True` (ولا تقم برفع كلمة المرور على Git).

---

### 2.3 تثبيت أداة EF Core وإنشاء قاعدة البيانات
انتقل إلى مجلد `backend` ونفّذ الأوامر التالية بالترتيب:

```powershell
cd backend
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet restore
dotnet ef database update
```

* **النتيجة المتوقعة:** سيطبع لك `Applying migration '20261221173418_InitialCreate'.` ثم `Done.`، وستظهر قاعدة بيانات باسم `SecureStudentPortal` داخل SSMS.
* *(ملاحظة: مفتاح التوقيع `Jwt:Key` موجود مسبقاً في `appsettings.Development.json` للعمل المحلي، ولا تحتاج لتعديله إلا في بيئة الإنتاج).*

---

### 2.4 بناء الواجهة الأمامية (Frontend) ودمجها مع الـ Backend
لتشغيل المشروع بالكامل من رابط واحد (`http://localhost:5080`) وهو الوضع المثالي للـ Demo، نفّذ الأوامر التالية:

```powershell
cd ..\frontend
npm install
npm run build

# التأكد من إغلاق أي نسخة قديمة من dotnet قبل النسخ
Get-Process dotnet -ErrorAction SilentlyContinue | Stop-Process -Force
Remove-Item ..\backend\wwwroot -Recurse -Force -ErrorAction SilentlyContinue
Copy-Item dist ..\backend\wwwroot -Recurse
```

---

### 2.5 تشغيل المشروع لأول مرة
ارجع لمجلد `backend` وشغّل السيرفر:

```powershell
cd ..\backend
dotnet run
```

* **النتيجة المتوقعة:** سيظهر في الـ Terminal:
  ```text
  Now listening on: http://localhost:5080
  Application started. Press Ctrl+C to shut down.
  ```
* في أول تشغيل، سيقوم السيرفر تلقائياً بإنشاء الحسابات الافتراضية (Seeding) وتوليد مفتاح التشفير `aes.key`.
* افتح المتصفح على الرابط: **`http://localhost:5080`**

---

## 3. طريقة التشغيل بعد أول مرة (Subsequent Runs)

في المرات التالية بعد انتهاء التجهيز لأول مرة، **لا تحتاج** لإعادة `npm install` أو `dotnet ef database update` أو عمل `build` طالما لم تعدّل في كود الـ Frontend.

### الحالة الأولى: التشغيل العادي (بدون تعديلات في كود Frontend)
افتح PowerShell داخل مجلد المشروع ونفّذ:

```powershell
cd C:\Projects\secure-student-portal\backend
dotnet run
```
ثم افتح المتصفح على **`http://localhost:5080`**.

---

### الحالة الثانية: بعد تعديل كود الـ Frontend (React)
إذا قمت بتعديل أي ملف في `frontend` وتريد تحديث النسخة المدمجة على بورت `5080`:

```powershell
cd C:\Projects\secure-student-portal\frontend
npm run build

Get-Process dotnet -ErrorAction SilentlyContinue | Stop-Process -Force
Remove-Item ..\backend\wwwroot -Recurse -Force -ErrorAction SilentlyContinue
Copy-Item dist ..\backend\wwwroot -Recurse

cd ..\backend
dotnet run
```

---

### الحالة الثالثة: وضع التطوير (تشغيل Backend و Frontend منفصلين)
إذا أردت التطوير مع ميزة التحديث اللحظي (Hot Reload) للـ Frontend:
1. احذف مجلد `backend\wwwroot` (إن وجد):
   ```powershell
   Remove-Item backend\wwwroot -Recurse -Force -ErrorAction SilentlyContinue
   ```
2. افتح **Terminal 1** لتشغيل الـ API:
   ```powershell
   cd backend
   dotnet run
   ```
3. افتح **Terminal 2** لتشغيل React:
   ```powershell
   cd frontend
   npm run dev
   ```
4. افتح المتصفح على **`http://localhost:5173`**.

---

## 4. بديل سريع بدون SQL Server (وضع SQLite)

إذا واجهت أي مشكلة طارئة في SQL Server أثناء العرض، يمكنك التشغيل فوراً باستخدام قاعدة بيانات محلية SQLite:

```powershell
cd backend
$env:Database__Provider = "Sqlite"
dotnet run
```
سيقوم التطبيق بإنشاء ملف `backend\portal.db` وبناء الجداول والحسابات تلقائياً في ثانيتين.

---

## 5. الحسابات الافتراضية (Seeded Accounts)

يتم إنشاء هذه الحسابات تلقائياً في أول تشغيل طالما جدول `Users` فارغ:

| الصلاحية (Role) | البريد الإلكتروني (E-mail) | كلمة المرور (Password) |
| :--- | :--- | :--- |
| **Administrator** | `admin@portal.local` | `Admin@12345` |
| **Student** | `antonios.reda@student.local` | `Student@12345` |
| **Student** | `abanoub.ibrahim@student.local` | `Student@12345` |
| **Student** | `hussein.taha@student.local` | `Student@12345` |
| **Student** | `abdelrahman.elsayed@student.local` | `Student@12345` |
| **Student** | `ahmed.abdelmoneim@student.local` | `Student@12345` |
| **Student** | `mina.romany@student.local` | `Student@12345` |

---

## 6. إدارة مفاتيح التشفير والأسرار (Secrets)

يعتمد النظام على 3 أنواع من الأسرار:

1. **مفتاح تشفير الرقم القومي (AES Key):**
   * يُحفظ تلقائياً عند أول تشغيل في المسار: `%APPDATA%\SecureStudentPortal\aes.key`.
   * **تحذير هام:** إذا نقلت قاعدة البيانات لجهاز آخر أو قمت بمسح هذا الملف، لن يتمكن النظام من فك تشفير الأرقام القومية الموجودة وسيرمي خطأ `CryptographicException`.
   * لنقله لجهاز العرض، انسخ ملف `aes.key` لنفس المسار على الجهاز الآخر، أو مرره كمتغير بيئة قبل التشغيل:
     ```powershell
     # قراءة المفتاح على الجهاز الحالي
     $key = Get-Content "$env:APPDATA\SecureStudentPortal\aes.key"
     
     # تعيينه على الجهاز الآخر قبل dotnet run
     $env:SSP_AES_KEY = $key
     ```
2. **مفتاح توقيع التوكن (JWT Signing Key):** موجود في `appsettings.Development.json`.
3. **كلمات المرور:** تُخزن مشفرة باستخدام `bcrypt` في عمود `Users.PasswordHash`.

---

## 7. خطوات العرض العملي (Demo Checklist)

1. **تسجيل الدخول كأدمن:** ادخل بحساب `admin@portal.local`.
2. **لوحة التحكم (Dashboard):** ابحث عن `Abanoub`، افتح `Edit` لأحد الصفوف، أضف طالباً جديداً ثم احذفه.
3. **عرض الثغرات الأمنية (Security Demo):**
   * **SQL Injection:** أدخل الاستعلام غير الآمن (Unsafe) سيعيد كل الطلاب، بينما الآمن (Safe) لن يعيد شيئاً.
   * **Error Handling & Logs:** اضغط `Trigger a server error` سيظهر كود مرجعي قصير (مثل `8F3A1C9B`). افتح ملف السجلات `backend\logs\app-<today>.log` وابحث عن الكود لعرض الـ Stack Trace.
   * **Encryption Sample:** اعرض النص المشفر بـ Base64 بجانب الرقم القومي بعد فك التشفير.
4. **التحقق من المدخلات (Validation):** سجّل الخروج، وحاول تسجيل طالب جديد ببريد إلكتروني خاطئ، ثم كلمة مرور ضعيفة، ثم رقم جامعي غير صالح لمشاهدة رسائل الخطأ القادمة من السيرفر.
5. **صلاحيات الطالب (Authorization):**
   * في صفحة Profile، غيّر رقم الهاتف واحفظ، ولاحظ عدم وجود أي حقل يسمح بتعديل الـ GPA.
   * حاول فتح الرابط `http://localhost:5080/admin` بحساب طالب؛ سيتم توجيهك تلقائياً لصفحة Profile.

---

## 8. استكشاف الأخطاء وحلها (Troubleshooting)

| المشكلة / رسالة الخطأ | السبب | الحل |
| :--- | :--- | :--- |
| **`Port 5080 already in use`** أو فشل نسخ `wwwroot` | نسخة سابقة من `dotnet` ما زالت تعمل في الخلفية وتغلق الملفات | نفّذ: `Get-Process dotnet -ErrorAction SilentlyContinue \| Stop-Process -Force` |
| **`A network-related or instance-specific error`** | اسم سيرفر SQL غير صحيح أو خدمة SQL Server متوقفة | تأكد من اسم السيرفر في `appsettings.json` (مثل `localhost` أو `.\\SQLEXPRESS`) وتأكد من عمل الخدمة من `services.msc` |
| **`Cannot open database "SecureStudentPortal"`** | لم يتم تطبيق الـ Migrations لإنشاء قاعدة البيانات | ادخل مجلد `backend` ونفّذ `dotnet ef database update` |
| **`The term 'dotnet-ef' is not recognized`** | مسار أدوات `.NET` لم يُحدّث في الجلسة الحالية | أغلق نافذة PowerShell تماماً وافتح نافذة جديدة |
| **`CryptographicException` في صفحة Profile** | ملف `aes.key` تم حذفه أو تغييره مقارنة بالبيانات المسجلة | استرجع ملف `%APPDATA%\SecureStudentPortal\aes.key` الأصلي، أو أعد تهيئة قاعدة البيانات (قسم 9) |
| **`429 Too Many Requests` عند تسجيل الدخول** | تجاوز الحد المسموح لمحاولات الدخول (10 محاولات في الدقيقة) | انتظر دقيقة واحدة ثم أعد المحاولة |

---

## 9. إعادة ضبط قاعدة البيانات من الصفر (Reset Database)

إذا أردت مسح كل التعديلات والعودة للبيانات الافتراضية النظيفة:

```powershell
# 1. أوقف السيرفر أولاً (Ctrl+C) ثم نفّذ:
cd C:\Projects\secure-student-portal\backend
dotnet ef database drop --force
dotnet ef database update

# 2. شغّل السيرفر لإعادة إنشاء الحسابات الافتراضية تلقائياً:
dotnet run
```