using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Extensions.Caching.Distributed;
using Subsystem1.Data;

var builder = WebApplication.CreateBuilder(args);

// Read the old MVC 5 config files if present. Environment variables and user secrets win.
var fromFiles = new Dictionary<string, string?>();
foreach (var (file, key, value, prefix) in new[] {
    ("connectionStrings.config", "name", "connectionString", "ConnectionStrings:"),
    ("smtp.secrets.config", "key", "value", "AppSettings:") })
{
    var path = Path.Combine(builder.Environment.ContentRootPath, file);
    if (!File.Exists(path)) continue;
    foreach (var add in System.Xml.Linq.XDocument.Load(path).Descendants("add"))
    {
        var name = prefix + (string?)add.Attribute(key);
        if (string.IsNullOrEmpty(builder.Configuration[name])) fromFiles[name] = (string?)add.Attribute(value);
    }
}
builder.Configuration.AddInMemoryCollection(fromFiles);

Db.Init(builder.Configuration.GetConnectionString("MongoDb")
    ?? throw new InvalidOperationException("Set ConnectionStrings__MongoDb"));

builder.Services.AddControllersWithViews(o => o.ValueProviderFactories.Insert(0, new Subsystem1.Data.JsonBodyValues()))
    .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null); // same casing as MVC 5
builder.Services.AddHttpContextAccessor();
builder.Services.AddDataProtection();
builder.Services.Configure<KeyManagementOptions>(o => o.XmlRepository = new MongoKeyRepository());
builder.Services.AddSingleton<IDistributedCache, MongoSessionCache>();
builder.Services.AddSession(o => { o.Cookie.HttpOnly = true; o.Cookie.IsEssential = true; });

builder.WebHost.ConfigureKestrel(o => o.AllowSynchronousIO = true);
builder.Services.Configure<Microsoft.AspNetCore.Builder.IISServerOptions>(o => o.AllowSynchronousIO = true); // IIS Express / in-process hosting

// gzip / brotli for pages, JS and CSS: much less to download on a slow connection
builder.Services.AddResponseCompression(o => { o.EnableForHttps = true; });

var app = builder.Build();
Compat.Config = app.Configuration;
Compat.Accessor = app.Services.GetRequiredService<IHttpContextAccessor>();
Compat.IsDebug = app.Environment.IsDevelopment();
app.UseResponseCompression();
// Files that carry a ?v= version are cached for a month (a new version = a new URL), so the browser stops
// asking the server "did this change?" for every CSS/JS file on every page. Everything else: one day.
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        bool versioned = ctx.Context.Request.Query.ContainsKey("v");
        ctx.Context.Response.Headers["Cache-Control"] = versioned ? "public,max-age=2592000" : "public,max-age=86400";
    }
});
app.UseRouting();
app.UseSession();
app.MapControllerRoute("areas", "{area:exists}/{controller}/{action=Index}/{id?}");
app.MapControllerRoute("default", "{controller=Login}/{action=login}/{id?}",
    defaults: new { area = "Auth" });
app.Run();
