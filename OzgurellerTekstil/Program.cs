using Microsoft.EntityFrameworkCore;
using OzgurlerTekstil.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Account/Login";
        options.Cookie.HttpOnly = true;                          // JavaScript çereze erişemez
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // çerez yalnızca https üzerinden gider
        options.Cookie.SameSite = SameSiteMode.Lax;              // başka sitelerden gelen istekte çerez gönderilmez
        options.ExpireTimeSpan = TimeSpan.FromHours(8);          // oturum 8 saat sonra biter
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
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


app.Run();
