using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ResinArt.Data;
using ResinArt.Models;
using ResinArt.Repositories;
using ResinArt.Resources;
using ResinArt.Services;
using ResinArt.Services.Payments;

// أداة مساعدة: توليد سكربت SQL اللي بيبني قاعدة البيانات على SQL Server.
// الاستخدام:  dotnet run -- --db-script > database/Lam3etRaml-schema.sql
if (args.Contains("--db-script"))
{
    var scriptOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
        .UseSqlServer("Server=localhost;Database=Lam3etRaml;Trusted_Connection=True;TrustServerCertificate=True;")
        .Options;
    using var scriptContext = new ApplicationDbContext(scriptOptions);
    Console.WriteLine(scriptContext.Database.GenerateCreateScript());
    return;
}

var builder = WebApplication.CreateBuilder(args);

// قاعدة البيانات: SQL Server افتراضيًا، ويمكن الرجوع لـ SQLite بمتغير واحد (Database:Provider = "Sqlite").
var databaseProvider = builder.Configuration["Database:Provider"] ?? "SqlServer";
var useSqlite = databaseProvider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? (useSqlite
        ? "Data Source=lam3etraml.db"
        : "Server=localhost;Database=Lam3etRaml;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (useSqlite)
        options.UseSqlite(connectionString);
    else
        options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure());
    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
        options.EnableDetailedErrors();
    }
});

builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 8;
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.SlidingExpiration = true;
    options.Cookie.Name = "Lam3etRaml.Auth";
});

// الترجمة: ملفات .resx في مجلد Resources.
// كلاس SharedResource في namespace ResinArt.Resources، فملف الترجمة لازم يكون Resources/SharedResource.<culture>.resx
// من غير ResourcesPath، عشان الاسم اللي بيدور عليه الـ localizer يطابق اسم الملف.
builder.Services.AddLocalization();

builder.Services.AddControllersWithViews()
    .AddViewLocalization(Microsoft.AspNetCore.Mvc.Razor.LanguageViewLocationExpanderFormat.Suffix)
    .AddDataAnnotationsLocalization(options =>
    {
        options.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(SharedResource));
    });

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var cultures = new[] { new CultureInfo("ar"), new CultureInfo("en") };
    options.DefaultRequestCulture = new RequestCulture("ar", "ar");
    options.SupportedCultures = cultures;
    options.SupportedUICultures = cultures;
    options.RequestCultureProviders = new List<IRequestCultureProvider>
    {
        new CookieRequestCultureProvider(),
        new AcceptLanguageHeaderRequestCultureProvider()
    };
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(6);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = "Lam3etRaml.Session";
});

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<ISettingsService, SettingsService>();
builder.Services.AddScoped<ISlugService, SlugService>();
builder.Services.AddScoped<IFileUploadService, FileUploadService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICartService, CartService>();

// بوابة الدفع: الواجهة موجودة، والمزوّد الافتراضي مقفول (stub).
// Payments:Provider = "none" (الافتراضي) | اسم أي مزوّد هيتعمل بعدين
builder.Services.AddScoped<IPaymentProvider, DisabledPaymentProvider>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // HTTPS إجباري في الإنتاج (MonsterASP بيدي شهادة مجانية)، ومقفول محليًا
    // عشان dotnet run على http://localhost ميعملش redirect loop
    app.UseHsts();
    app.UseHttpsRedirection();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseStaticFiles();
app.UseRouting();
app.UseRequestLocalization(app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value);
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(name: "areas", pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureCreatedAsync();
        await DbInitializer.SeedAsync(services);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "حصل خطأ أثناء تهيئة قاعدة البيانات");

        // في التطوير بنوقف التطبيق بخطأ واضح، عشان لو الـ connection string غلط
        // متبقاش المشكلة مخفية وتظهر كأن الإيميل أو الباسورد غلط في تسجيل الدخول.
        if (app.Environment.IsDevelopment())
            throw;
    }
}

app.Run();
