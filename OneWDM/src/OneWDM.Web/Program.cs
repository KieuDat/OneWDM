using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using OneWDM.Application.Interfaces;
using OneWDM.Domain.Interfaces;
using OneWDM.Infrastructure;
using OneWDM.Infrastructure.Persistence;
using OneWDM.Infrastructure.Services;
using OneWDM.Web.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddControllers();

// ── Swagger / OpenAPI ────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("his", new OpenApiInfo
    {
        Title       = "OneWDM - API",
        Version     = "v1",
        Description = """ """,
        //Contact = new OpenApiContact { Name = "OneNet IT", Email = "it@onenet.vn" }
    });

    c.SwaggerDoc("internal", new OpenApiInfo
    {
        Title       = "OneWDM – Internal API",
        Version     = "v1",
        Description = "API nội bộ (CaLamViec, PhongBan, Permissions…) dùng cho giao diện web."
    });

    // Phân loại controller vào đúng document
    c.DocInclusionPredicate((docName, apiDesc) =>
    {
        var relativePath = apiDesc.RelativePath ?? "";
        return docName == "his"
            ? relativePath.StartsWith("api/HIS/", StringComparison.OrdinalIgnoreCase)
            : !relativePath.StartsWith("api/HIS/", StringComparison.OrdinalIgnoreCase)
              && relativePath.StartsWith("api/", StringComparison.OrdinalIgnoreCase);
    });

    // Đọc XML comment để hiện description
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);

    // Header API-Key (optional)
    c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        Name        = "X-HIS-ApiKey",
        In          = ParameterLocation.Header,
        Type        = SecuritySchemeType.ApiKey,
        Description = "API Key để HIS xác thực (nếu được bật)"
    });
});

// Add Infrastructure (EF, services)
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<IUserRepository, OneWDM.Infrastructure.Repositories.UserRepository>();
builder.Services.AddScoped<IRoleRepository, OneWDM.Infrastructure.Repositories.RoleRepository>();
builder.Services.AddScoped<IPhongBanRepository, OneWDM.Infrastructure.Repositories.PhongBanRepository>();
builder.Services.AddScoped<ICongNhatRepository, OneWDM.Infrastructure.Repositories.CongNhatRepository>();
builder.Services.AddScoped<ICongKyRepository, OneWDM.Infrastructure.Repositories.CongKyRepository>();

// Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });

// Authorization
builder.Services.AddScoped<IAuthorizationHandler, PermissionRequirementHandler>();

builder.Services.AddAuthorization(options =>
{
    var perms = typeof(PermissionCodes).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
                    .Select(f => f.GetValue(null)?.ToString())
                    .Where(v => v != null).ToList();

    foreach (var perm in perms)
    {
        options.AddPolicy(perm!, policy => policy.Requirements.Add(new PermissionRequirement(perm!)));
    }
});

var app = builder.Build();

// Seed / migrate database
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    // Bước 1: Migrate database
    try
    {
        var ctx = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        ctx.Database.Migrate();
        logger.LogInformation("Database migration completed successfully.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Database migration failed: {Message} | Inner: {Inner}",
            ex.Message, ex.InnerException?.Message);
        // Không throw — tiếp tục chạy app dù migrate thất bại
    }

    // Bước 2: Seed admin user
    try
    {
        var ctx = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        if (!await ctx.User.AnyAsync())
        {
            var authSvc = scope.ServiceProvider.GetRequiredService<IAuthService>();
            ctx.User.Add(new OneWDM.Domain.Entities.User
            {
                Id = Guid.NewGuid().ToString(),
                Username = "admin",
                FullName = "Quản trị viên",
                Email = "admin@onenet.vn",
                PasswordHash = authSvc.HashPassword("1"),
                IsActive = true,
                TaoVao = DateTime.Now
            });
            await ctx.SaveChangesAsync();

            var adminUser = await ctx.User.FirstAsync(u => u.Username == "admin");
            var adminRole = await ctx.Role.FirstOrDefaultAsync(r => r.Name == "Admin");
            if (adminRole != null)
            {
                ctx.UserRole.Add(new OneWDM.Domain.Entities.UserRole
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = adminUser.Id,
                    RoleId = adminRole.Id
                });
                await ctx.SaveChangesAsync();
            }
            logger.LogInformation("Admin user seeded successfully.");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Database seeding failed: {Message} | Inner: {Inner}",
            ex.Message, ex.InnerException?.Message);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// ── Swagger UI ───────────────────────────────────────────────────────────────
// Luôn bật để HIS team có thể tra cứu (có thể giới hạn bằng IP/Auth nếu cần)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/his/swagger.json",      "HIS Integration API v1");
    c.SwaggerEndpoint("/swagger/internal/swagger.json", "Internal API v1");
    c.RoutePrefix          = "swagger";   // Truy cập tại: /swagger
    c.DocumentTitle        = "OneWDM API Docs";
    c.DefaultModelsExpandDepth(2);          // Hiện schema models
    c.DisplayRequestDuration();             // Hiện thời gian response
    c.EnableFilter();                       // Cho phép tìm kiếm endpoint
    c.EnableDeepLinking();                  // URL fragment theo endpoint
});

// Chỉ redirect HTTPS khi chạy trực tiếp (không qua IIS reverse proxy)
if (!app.Environment.IsDevelopment())
{
    // Bỏ comment dòng dưới nếu server chạy HTTPS trực tiếp (không qua IIS SSL offload)
    // app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=CongNhat}/{action=Index}/{id?}");

app.Run();
