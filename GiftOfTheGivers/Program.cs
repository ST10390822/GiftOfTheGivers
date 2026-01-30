using GiftOfTheGivers.Data;
using GiftOfTheGivers.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<WebAppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("WebAppDbConString")));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var signInManager = scope.ServiceProvider.GetRequiredService<SignInManager<IdentityUser>>();

    string emailAddress = "Chantel@gmail.com";
    string password = "ChantelPassword1245";

    // Seed Identity user (existing logic)
    var identityUser = await userManager.FindByEmailAsync(emailAddress);
    if (identityUser == null)
    {
        identityUser = new IdentityUser { UserName = emailAddress, Email = emailAddress, EmailConfirmed = true };
        await userManager.CreateAsync(identityUser, password);
    }

    // Seed WebAppDbContext user record (in-memory DB)
    var db = scope.ServiceProvider.GetRequiredService<WebAppDbContext>();
    if (!db.Users.Any(u => u.EmailAddress == emailAddress))
    {
        var appUser = new User
        {
            FirstName = "Chantel",
            LastName = "Seed",
            EmailAddress = emailAddress,
            // store a password hash consistent with your Users table column
            PasswordHash = ComputeSha256Hash(password)
        };

        db.Users.Add(appUser);
        await db.SaveChangesAsync();
    }

    var httpContextAccessor = scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>();
    var httpContext = httpContextAccessor.HttpContext;
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Use(async (context, next) =>
{
    var signInManager = context.RequestServices.GetRequiredService<SignInManager<IdentityUser>>();
    var userManager = context.RequestServices.GetRequiredService<UserManager<IdentityUser>>();

    if (!context.User.Identity.IsAuthenticated)
    {
        var loggedInUser = await userManager.FindByEmailAsync("Chantel@gmail.com");
        if (loggedInUser != null)
        {
            await signInManager.SignInAsync(loggedInUser, isPersistent: false);
        }
    }

    await next();
});

app.MapRazorPages()
   .WithStaticAssets();

app.Run();

static string ComputeSha256Hash(string rawData)
{
    using var sha256 = SHA256.Create();
    byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
#if NET6_0_OR_GREATER
    return Convert.ToHexString(bytes).ToLowerInvariant();
#else
    var sb = new StringBuilder();
    foreach (var b in bytes)
        sb.Append(b.ToString("x2"));
    return sb.ToString();
#endif
}
