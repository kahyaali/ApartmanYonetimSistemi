using AparmentProject.Data;
using AparmentProject.Services;
using FluentValidation;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Reflection;



var builder = WebApplication.CreateBuilder(args);

// Fluent Validation ayarları
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

// Add services to the container.
//builder.Services.AddControllersWithViews();
builder.Services.AddControllersWithViews(options =>
{
    // .NET'in kendi "The field is required" mesajlarını tamamen kapatır
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});



// 2. TÜRKÇE DİL DESTEĞİ AYARI
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[] { new CultureInfo("tr-TR") };
    options.DefaultRequestCulture = new RequestCulture("tr-TR");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

// Dbcontex ayarları
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Mail service ayarları
builder.Services.AddScoped<IEmailService, EmailService>();

// Session ayarları
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // 30 dakika işlem yapılmazsa düşer
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Gemini AI Service ayarı
builder.Services.AddHttpClient<GeminiService>();

// Backgroundservice için ekledik
builder.Services.AddHostedService<DuesAutomationService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");

// hatalar türkçe gelsin diye
app.UseRequestLocalization();

app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
   name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");


// Tabloları otomatik oluşturmak için sunucuda
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        context.Database.Migrate(); // Tabloları otomatik oluşturur
    }
    catch (Exception ex)
    {
        // Hata loglanabilir
    }
}

app.Run();
