using ComponentApp.Data.Models;
using ComponentApp.Services.BackgroundServices;
using ComponentApp.Services.Interfaces;
using ComponentApp.Services.Services;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Runtime.Loader;

var builder = WebApplication.CreateBuilder(args);

// ── DataProtection — key'leri diske kaydet, her deploy'da sıfırlanmasın ──
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(
        Path.Combine(builder.Environment.ContentRootPath, "DataProtection-Keys")))
    .SetApplicationName("OzemApp");


// ── Veritabanı ────────────────────────────────────────────────────────────
builder.Services.AddDbContext<ComponentApp.Data.Context.ComponentAppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Servisler ─────────────────────────────────────────────────────────────
builder.Services.AddScoped(typeof(ComponentApp.Data.Interfaces.IRepository<>), typeof(ComponentApp.Data.Repositories.Repository<>));
builder.Services.AddScoped<IParcaService, ParcaService>();
builder.Services.AddScoped<IKullaniciService, KullaniciService>();
builder.Services.AddScoped<ICihazService, CihazService>();
builder.Services.AddScoped<IHastaneService, HastaneService>();
builder.Services.AddScoped<IIstekService, IstekService>();
builder.Services.AddScoped<IAksiyonService, AksiyonService>();
builder.Services.AddScoped<IStokService, StokService>();
builder.Services.AddScoped<IKullaniciStokService, KullaniciStokService>();
builder.Services.AddScoped<IGecmisIstekService, GecmisIstekService>();
builder.Services.AddScoped<IServisService, ServisService>();
builder.Services.AddScoped<IYedekParcaService, YedekParcaService>();
builder.Services.AddScoped<IParcaHareketService, ParcaHareketService>();
builder.Services.AddScoped<ICagriNedeniService, CagriNedeniService>();
builder.Services.AddScoped<IProblemAciklamaService, ProblemAciklamaService>();
builder.Services.AddScoped<IDurumService, DurumService>();
builder.Services.AddScoped<IMudahaleService, MudahaleService>();
builder.Services.AddScoped<IMudahaleTipiService, MudahaleTipiService>();
builder.Services.AddScoped<IYardimciBirimService, YardimciBirimService>();
builder.Services.AddScoped<IPdfService, PdfService>();
builder.Services.AddScoped<IIsTakvimService, IsTakvimService>();
builder.Services.AddScoped<IYardimciBirimServisService, YardimciBirimServisService>();
builder.Services.AddScoped<IRaporPdfService, RaporPdfService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<INobetService, NobetService>();
builder.Services.AddScoped<ICihazHareketService, CihazHareketService>();
builder.Services.AddScoped<IHastaneKayitService, HastaneKayitService>();
builder.Services.AddScoped<IHastaneKayitExportService, HastaneKayitExportService>();
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();
builder.Services.AddScoped<ICihazBelgeService, CihazBelgeService>();
builder.Services.AddScoped<IYardimciBirimHareketService, YardimciBirimHareketService>();
builder.Services.AddScoped<IEmailService, SmtpEmailService>();
builder.Services.AddScoped<ICihazTanimiService, CihazTanimiService>();
builder.Services.AddHostedService<KargoGecikmeKontrolService>();
builder.Services.AddScoped<IGenelBelgeService, GenelBelgeService>();
builder.Services.AddHostedService<GenelBelgeOtomatikSilmeService>();

// ── Session ───────────────────────────────────────────────────────────────
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.Name = ".OzemApp.Session";
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddControllersWithViews();

// ── PDF ───────────────────────────────────────────────────────────────────
var context = new CustomAssemblyLoadContext();
context.LoadUnmanagedLibrary(Path.Combine(Directory.GetCurrentDirectory(), "libwkhtmltox.dll"));
builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));

// ── Loglama ───────────────────────────────────────────────────────────────
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

// ── Hata yönetimi ─────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// ── Auth middleware ───────────────────────────────────────────────────────
app.Use(async (httpContext, next) =>
{
    var path = httpContext.Request.Path.Value ?? "";

    // Bu path'ler login gerektirmez
    var publicPaths = new[]
    {
        "/Auth/Login",
        "/Auth/Logout",
        "/favicon.ico",
    };

    bool isPublic = publicPaths.Any(p =>
        path.StartsWith(p, StringComparison.OrdinalIgnoreCase));

    // Static dosyalar (css, js, img vb.) login gerektirmez
    bool isStatic = path.StartsWith("/mazer", StringComparison.OrdinalIgnoreCase)
                 || path.StartsWith("/css", StringComparison.OrdinalIgnoreCase)
                 || path.StartsWith("/js", StringComparison.OrdinalIgnoreCase)
                 || path.StartsWith("/fonts", StringComparison.OrdinalIgnoreCase)
                 || path.StartsWith("/images", StringComparison.OrdinalIgnoreCase)
                 || path.StartsWith("/lib", StringComparison.OrdinalIgnoreCase);

    if (!isPublic && !isStatic && !httpContext.Session.Keys.Contains("UserId"))
    {
        httpContext.Response.Redirect("/Auth/Login");
        return;
    }

    await next.Invoke();
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();

public class CustomAssemblyLoadContext : AssemblyLoadContext
{
    public IntPtr LoadUnmanagedLibrary(string absolutePath)
    {
        return LoadUnmanagedDll(absolutePath);
    }

    protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
    {
        return base.LoadUnmanagedDll(unmanagedDllName);
    }

    protected override Assembly Load(AssemblyName assemblyName)
    {
        throw new NotImplementedException();
    }
}