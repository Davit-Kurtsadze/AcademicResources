using AcademicResources.Infrastructure;
using AcademicResources.Repositories;
using AcademicResources.Services;
using AcademicResources.Services.Storage;
using AcademicResources.Services.Workflow;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(o => o.Filters.Add<ServiceExceptionFilter>());
builder.Services.AddHttpContextAccessor();

var dataDir = Path.Combine(builder.Environment.ContentRootPath, "App_Data");

builder.Services.AddSingleton<IUserRepository>(_ => new UserRepository(Path.Combine(dataDir, "users.json")));
builder.Services.AddSingleton<IResourceRepository>(_ => new ResourceRepository(Path.Combine(dataDir, "resources.json")));
builder.Services.AddSingleton<IAuditLogRepository>(_ => new AuditLogRepository(Path.Combine(dataDir, "audit-log.json")));
builder.Services.AddSingleton<IFileStorageService>(_ => new LocalFileStorageService(Path.Combine(dataDir, "uploads")));
builder.Services.AddSingleton<IResourceWorkflow, ResourceWorkflow>(); // stateless წესების ცხრილი

// Service Layer: Scoped, თითო HTTP მოთხოვნაზე ერთი ინსტანცია.
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IResourceService, ResourceService>();

builder.Services
    .AddAuthentication(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Account/Login";
        o.AccessDeniedPath = "/Account/AccessDenied";
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
    });
builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<IAuthService>().Seed();

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Home/Error");

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
