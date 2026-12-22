

1. `backend/Program.cs` — الـ architecture وترتيب الـ middleware، والـ rate limiter والـ CORS (سكشن ٣ و١١).
2. `backend/Controllers/AuthController.cs` — التسجيل والدخول، ورسالة الخطأ الموحّدة، والـ DummyHash (سكشن ٦ و١١ و١٢).
3. `backend/Services/TokenService.cs` — الـ JWT والـ roles وجوه الصلاحية (١١ و١٢).
4. `backend/Services/PasswordHasher.cs` — bcrypt بـ work factor ١٢ (١٠).
5. `backend/Services/EncryptionService.cs` — AES-256-GCM للرقم القومي (١٠). ومعاه `KeyProvider.cs` لو هتتكلم عن مصدر المفاتيح.
6. `backend/Validation/InputValidator.cs` — كل قواعد التحقق والـ regex (٧).
7. `backend/Middleware/ExceptionHandlingMiddleware.cs` — الخطأ بيطلع رسالة قصيرة والتفاصيل في اللوج (٨).
8. `backend/Controllers/SecurityDemoController.cs` — الاستعلام الغلط جنب الصح، و`/crash` (٩ و٨).
9. `backend/Data/AppDbContext.cs` — الجداول والعلاقات، والـ parameterization، وأعمدة الهاش والتشفير (٤ و٩ و١٠).
10. `backend/Controllers/AdminController.cs` — `[Authorize(Roles = Admin)]` والـ IDOR في `ProfileController.cs` (١١).

وكمل عليهم ملفين فرونت لو هتشرح الشاشات ورحلة الدخول: `frontend/src/api.js` و `frontend/src/pages/Register.jsx` (٣ و٧ و١٢).

بكده كل سكشن من ٣ لـ ١٣ ليه ملف مسؤول عنه، والسكشن ١ و٢ و١٤ و١٥ كلام وصفي مفيش له كود.