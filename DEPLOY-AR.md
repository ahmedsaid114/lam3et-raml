# لمعة رمل — التشغيل والنشر (SQL Server)

المشروع بقى شغال على **SQL Server**، وممكن ترجع لـ SQLite بمتغير واحد لو حبيت.

## اللي محتاجه على جهازك

1. **.NET 10 SDK** — `dotnet --version` لازم يطلع 10.x
2. **SQL Server** — أي نسخة: Developer / Express / LocalDB (اللي بييجي مع Visual Studio)
3. اختياري: **SSMS** أو Azure Data Studio لو عايز تشوف الجداول بعينك

## أول حاجة: connection string

افتح `appsettings.json` وغيّر `ConnectionStrings:DefaultConnection` لواحد من دول
(كلهم شغالين زي ما هما، بس اختار اللي يطابق النسخة اللي عندك):

**1) النسخة الافتراضية (MSSQLSERVER) + Windows Authentication — الأكثر شيوعًا**
```
Server=localhost;Database=Lam3etRaml;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```

**2) SQL Server Express**
```
Server=.\SQLEXPRESS;Database=Lam3etRaml;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```

**3) LocalDB (بييجي مع Visual Studio، ومش محتاج أي إعداد)**
```
Server=(localdb)\MSSQLLocalDB;Database=Lam3etRaml;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```

**4) SQL Authentication (يوزر وباسورد)**
```
Server=localhost;Database=Lam3etRaml;User Id=sa;Password=الباسورد_بتاعك;TrustServerCertificate=True;MultipleActiveResultSets=true
```

القيمة اللي في الملف دلوقتي هي رقم 1. مش محتاج تعمل Database بإيدك — التطبيق بيعملها.

## التشغيل

```bash
dotnet restore
dotnet run
```

أول تشغيل بيعمل كل حاجة لوحده: ينشئ قاعدة `Lam3etRaml`، يعمل الجداول، ويزرع البيانات
(9 أقسام، 40 منتج، سلايدر، خطوات التصنيع، أسئلة شائعة، آراء نموذجية، إعدادات الموقع).

- الموقع: `http://localhost:5008`
- لوحة التحكم: `http://localhost:5008/Admin/Dashboard`
- حساب المدير من `appsettings.json` → `SeedAdmin`. غيّر الباسورد من لوحة التحكم بعد أول دخول، وبعدها امسح `SeedAdmin` من الملف.

## لو عايز تعمل القاعدة بالسكربت بدل ما التطبيق يعملها

في `database/Lam3etRaml-schema.sql` سكربت SQL جاهز: بيعمل قاعدة `Lam3etRaml` وكل الجداول (20 جدول).
افتحه في SSMS واضغط Execute، وبعدها شغّل التطبيق — هيزرع البيانات في القاعدة الموجودة.

عايز تولّد السكربت تاني بعد أي تعديل في الموديلات؟
```bash
dotnet run -- --db-script > database/Lam3etRaml-schema.sql
```

## الرجوع لـ SQLite (لو حصلت مشكلة على جهازك)

في `appsettings.json`:
```json
"Database": { "Provider": "Sqlite" },
"ConnectionStrings": { "DefaultConnection": "Data Source=lam3etraml.db" }
```

## النشر على هوست

1. `dotnet publish -c Release -o publish`
2. ارفع محتويات `publish` على الهوست (ASP.NET Core 10 على IIS أو لينكس).
3. حط نفس الـ connection string بتاع السيرفر في `appsettings.json` على الهوست
   (أو في Environment Variable اسمه `ConnectionStrings__DefaultConnection`).
4. الهوست لازم يكون عنده SQL Server، ومستخدم التطبيق لازم يكون عنده صلاحية إنشاء قاعدة
   (أو اعمل القاعدة بنفسك بالسكربت وادّيله صلاحية عليها).
5. HTTPS: الكود بيعمل تحويل تلقائي في Production. على IIS بياخد البورت من الـ binding،
   ورا proxy بيفصل SSL بيقرا `X-Forwarded-Proto`. لو الموقع فضل http حدد `ASPNETCORE_HTTPS_PORT=443`.

## مشاكل شائعة

| الرسالة | السبب والحل |
|---|---|
| `A network-related or instance-specific error` | اسم السيرفر غلط. جرّب `localhost` أو `.\SQLEXPRESS` أو `(localdb)\MSSQLLocalDB` |
| `Login failed for user` | لو بتستخدم `Trusted_Connection` يبقى لازم تشغل بـ Windows user عنده صلاحية، أو استخدم connection string رقم 4 |
| `The certificate chain was issued by an authority that is not trusted` | موجود في الـ strings اللي فوق `TrustServerCertificate=True` — لو شلته هترجع |
| التطبيق بيفتح بس مفيش داتا | لو عملت القاعدة بالسكربت قبل كده وفاضية، شغّل التطبيق مرة وهو هيزرعها |
