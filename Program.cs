using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopAppClean.Data;
using ShopAppClean.Services;

var builder = WebApplication.CreateBuilder(args);

// =========================
// База данных для Identity
// =========================
builder.Services.AddDbContext<UserContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// =========================
// База данных для товаров
// =========================
builder.Services.AddDbContext<ProductContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// =========================
// Identity
// =========================
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<UserContext>();

// =========================
// Сервисы
// =========================
builder.Services.AddScoped<IServiceProduct, ServiceProduct>();

// =========================
// MVC
// =========================
builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// =========================
// ВАЖНО: добавляем маршруты для Identity (Razor Pages)
// =========================
app.MapRazorPages();  // <--- ЭТА СТРОКА ОБЯЗАТЕЛЬНА!

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    // Создаём роль admin, если её нет
    if (!await roleManager.RoleExistsAsync("admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("admin"));
    }

    // Назначаем роль admin пользователю admin@shop.com
    var adminUser = await userManager.FindByEmailAsync("admin@gmail.com");
    if (adminUser != null)
    {
        await userManager.AddToRoleAsync(adminUser, "admin");
    }
}

app.Run();