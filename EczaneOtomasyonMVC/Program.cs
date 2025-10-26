using Microsoft.EntityFrameworkCore;
using EczaneOtomasyonMVC.Models; // DbContext ve modellerin burada ise


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<EczaneDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EczaneDb")));

// *** SESSION SERVÝSÝ EKLE ***
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session 30 dk boþsa kapanýr
    options.Cookie.HttpOnly = true; // Güvenlik için
    options.Cookie.IsEssential = true;
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// *** SESSION MIDDLEWARE EKLE ***
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Kullanici}/{action=Login}/{id?}");

app.Run();
