# لمعة رمل — Lam3et Raml

متجر ريزن فني (ASP.NET Core 10 MVC + EF Core + Identity) بواجهة عربي/إنجليزي RTL/LTR كاملة،
ولوحة تحكم كاملة، ونظام طلب بعربون 50% وتسليم على واتساب.

## التشغيل

```bash
dotnet restore
dotnet run
```

المشروع شغال على **SQL Server** (وشغال على SQLite كمان بمتغير واحد). حط الـ connection string
بتاع جهازك في `appsettings.json` → `ConnectionStrings:DefaultConnection`، والتفاصيل كلها في
`DEPLOY-AR.md`. بعد أول تشغيل، الموقع بيعمل قاعدة البيانات وبيزرعها بالبيانات الأولية:
9 أقسام، 40 منتج، سلايدر، خطوات التصنيع، أسئلة شائعة، وآراء نموذجية.

رابط الموقع: `http://localhost:5008`
لوحة التحكم: `http://localhost:5008/Admin/Dashboard`

الرقم ده جاي من `Properties/launchSettings.json`. لو البورت مشغول، غيّره من هناك أو شغّل:
`dotnet run --urls http://localhost:5090`

## حساب المدير

بيتقرأ من `appsettings.json` → `SeedAdmin`:

- الإيميل: `admin@lam3etraml.com`
- الباسورد: `Lam3etRaml@2026`

**غيّر الباسورد فورًا** من: لوحة التحكم ← أيقونة المفتاح (تغيير الباسورد).
وبعد ما تغيّره، امسح القيمة من `appsettings.json` أو حط باسورد تاني، عشان ملف الإعدادات ميبقاش فيه باسورد معروف.

## الهيكل (نفس أسلوب مشروع الكورس)

```
Areas/
  Admin/        لوحة التحكم (Dashboard, Products, Categories, Orders, Customers, Messages, Content, Settings)
  Identity/     تسجيل الدخول وتغيير الباسورد
Controllers/    الصفحات العامة (Home, Shop, Product, Cart, Checkout, Contact, Track, Language)
Data/           ApplicationDbContext + DbInitializer (البيانات الأولية)
Models/         الكيانات: Product, ProductSize, ProductImage, ProductColorOption, Order, OrderItem, ...
Repositories/   IRepository<T> + Repository<T> + مستودعات متخصصة
Services/       SettingsService, CartService, OrderService, FileUploadService, SlugService
ViewModels/     موديلات الشاشات
Resources/      SharedResource.ar.resx + SharedResource.en.resx (كل نصوص الواجهة)
wwwroot/        css, js, fonts, images (كل حاجة محلية)
```

## الترجمة

كل نص في الواجهة بيتقرأ من `Resources/SharedResource.<culture>.resx`.
عايز تضيف لغة؟ ضيف `SharedResource.fr.resx` وسجّلها في `Program.cs` (SupportedCultures).

## إضافة قسم أو منتج جديد (من غير كود)

1. الأقسام ← "قسم جديد": الاسم بالعربي والإنجليزي + صورة + ترتيب.
2. المنتجات ← "منتج جديد": الاسم والوصف بالعربي والإنجليزي، المقاسات وأسعارها، الألوان، الصور.
3. المعاينة بتظهر أول ما تختار الصورة، قبل الحفظ.

مفيش أي حاجة محتاجة مبرمج عشان تضيف خط منتجات جديد.

## الصور

كل الصور stock من Pexels (رخصة مجانية للاستخدام التجاري) ومحفوظة محليًا في `wwwroot/images`.
قبل البيع، استبدلها بصور القطع الحقيقية. التفاصيل في `CREDITS.md`.

**مهم:** الصور اللي في النسخة المسلّمة **مصغّرة** (أقصى عرض 1400px) عشان حجم المشروع يفضل صغير.
الأصول الأصلية الكاملة مش موجودة جوه المجلد — كل صورة في `CREDITS.md` مكتوب جنبها رابط Pexels
ورقم الصورة، فتقدر تنزّل الأصل بأي مقاس من هناك لو احتجته للطباعة أو للسوشيال.

## معرض صور المنتج

المنتج الواحد بياخد أي عدد صور. أول صورة هي اللي بتظهر في الكارد في المتجر،
والباقي بيظهر في صفحة المنتج كـ thumbnails بتتبدّل بالضغط عليها.
الترتيب من لوحة التحكم: المنتجات ← تعديل ← أسهم ↑ ↓ جنب كل صورة (أو حذف).

## HTTPS

- في التشغيل المحلي (Development) الموقع شغال على http عادي، ومفيش تحويل إجباري — عشان تفتحه بسهولة.
- في أي بيئة تانية (Production) `UseHttpsRedirection` و `UseHsts` مفعّلين: أي طلب http بيتحوّل https،
  والمتصفح بيفضل يفتح https لمدة سنة (`IncludeSubDomains`).
- على سيرفر حقيقي: حط شهادة SSL (Let's Encrypt مجاني) ورا IIS أو Nginx، وخلي الـ proxy يبعت
  `X-Forwarded-Proto` (متظبّط في `Program.cs`).

## الدفع

الموقع دلوقتي **من غير بوابة دفع**: الطلب بيتسجل، والعربون 50% بيتحصّل يدوي، والتأكيد بيمشي على واتساب.

الكود فيه مكان جاهز للبوابة: `Services/Payments/IPaymentProvider.cs` + `DisabledPaymentProvider`
(مقفول افتراضيًا: `Payments:Provider = "none"` في `appsettings.json`). لما تحب تفعّل دفع أونلاين:

- **Paymob** (الأشهر في مصر): محتاج حساب تاجر + `API Key` + `Integration ID` + `iframe_id`،
  وتفعيل الدفع بالمحفظة/الكارت، وشهادة SSL على الدومين، وسجل تجاري أو بطاقة ضريبية للتسجيل.
- **Fawry** (فوري): محتاج تعاقد تاجر، `Merchant Code` + `Security Key`، ومراجعة من فوري قبل التفعيل.

الاتنين محتاجين حساب شركة/سجل تجاري، مش مجرد كود. لما يبقى عندك حساب، اعمل كلاس بيورّث
`IPaymentProvider` وحوّل `Payments:Provider` عليه، من غير ما تلمس باقي المشروع.

## السوشيال ميديا

فيسبوك / إنستجرام / تيك توك / واتساب: لوحة التحكم ← الإعدادات ← السوشيال.
أي لينك فاضي بيتشال أوتوماتيك من الهيدر والفوتر — مفيش أيقونة بتودّي على حاجة فاضية.

## الطلبات

السلة في السيشن (مش في قاعدة البيانات). عند تأكيد الطلب بيتسجل في قاعدة البيانات برقم طلب،
وبعدها بيتبعت على واتساب برسالة فيها التفاصيل والعربون المطلوب.

## قاعدة البيانات

- SQL Server افتراضيًا: `Database:Provider` = `"SqlServer"`، والـ connection string في `appsettings.json`.
- أول تشغيل بيعمل القاعدة والجداول والبيانات لوحده (`EnsureCreated` + `DbInitializer`).
- سكربت SQL جاهز لإنشاء الجداول: `database/Lam3etRaml-schema.sql`، وتقدر تولّده تاني
  بأمر `dotnet run -- --db-script`.
- عايز ترجع SQLite؟ خلّي `Database:Provider` = `"Sqlite"` والـ connection string `Data Source=lam3etraml.db`.
- كل الخطوات والمشاكل الشائعة في `DEPLOY-AR.md`.

## ملاحظات

- عربون 50% وسعر الشحن وشحن مجاني فوق مبلغ معين — كلهم في الإعدادات، مش في الكود.
