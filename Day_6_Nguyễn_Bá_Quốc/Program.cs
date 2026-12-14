using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Day_6_Nguyễn_Bá_Quốc.Configuration;
using Day_6_Nguyễn_Bá_Quốc.Services;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Day_6_Nguyễn_Bá_QuốcContext") ?? throw new InvalidOperationException("Connection string 'Day_6_Nguyễn_Bá_QuốcContext' not found.");

builder.Services.AddDbContext<Day_6_Nguyễn_Bá_QuốcContext>(options => options.UseSqlServer(connectionString));

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.Configure<GoogleAiOptions>(
    builder.Configuration.GetSection(GoogleAiOptions.SectionName));
builder.Services.AddHttpClient<IProductDescriptionAssistant, GoogleGeminiProductDescriptionAssistant>();

// Đăng ký Identity (có Role)
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<Day_6_Nguyễn_Bá_QuốcContext>()
    .AddDefaultTokenProviders();

// Đường dẫn khi chưa đăng nhập / không đủ quyền
builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.LoginPath = "/Account/Login";
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    foreach (var roleName in new[] { "Admin", "User" })
    {
        if (!await roleManager.RoleExistsAsync(roleName))
            await roleManager.CreateAsync(new IdentityRole(roleName));
    }

    var adminUser = await userManager.FindByEmailAsync("admin@example.com");
    if (adminUser == null)
    {
        adminUser = new IdentityUser { UserName = "admin@example.com", Email = "admin@example.com" };
        await userManager.CreateAsync(adminUser, "Admin@123");
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }
}

app.Run();

