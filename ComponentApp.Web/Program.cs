using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using ComponentApp.Services.Services;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Runtime.Loader;

var builder = WebApplication.CreateBuilder(args);

// Veritabanı işlemleri için gerekli servisleri ekleme
builder.Services.AddDbContext<ComponentApp.Data.Context.ComponentAppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Servisleri ekleme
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

builder.Services.AddDistributedMemoryCache();

// Oturum yönetimi için servisleri ekleme
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Oturum süresi
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


builder.Services.AddHttpContextAccessor();
// MVC servisi
builder.Services.AddControllersWithViews();

// PDF işlemleri için gerekli kütüphaneyi yükleme
var context = new CustomAssemblyLoadContext();
context.LoadUnmanagedLibrary(Path.Combine(Directory.GetCurrentDirectory(), "libwkhtmltox.dll"));
builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));

// Loglama ayarları
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

// Hata yönetimi için middleware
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

// Oturum işlemleri için middleware
app.UseSession();

app.Use(async (context, next) =>
{
    if (!context.Session.Keys.Contains("UserId") && !context.Request.Path.Value.Contains("/Auth/Login"))
    {
        context.Response.Redirect("/Auth/Login");
        return;
    }

    await next.Invoke();
});

// Kimlik doğrulama ve yetkilendirme için middleware
app.UseAuthentication();
app.UseAuthorization();

// Oturum kontrolü için middleware ekleme


// Route işlemleri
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
