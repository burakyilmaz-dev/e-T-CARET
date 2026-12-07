using Microsoft.EntityFrameworkCore;
using Eticaret2.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. MVC Servisleri
builder.Services.AddControllersWithViews();

// 2. Veritabanı Bağlantısı
builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseSqlite("Data Source=eticaret.db"));

// 3. Session ve HttpContext Servisleri
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// 4. Veritabanını Otomatik Oluşturma
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // EnsureCreated, AppDbContext'teki HasData (20 ürün) kısmını otomatik basar
    context.Database.EnsureCreated(); 
}

// 5. Middleware Sıralaması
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
app.UseStaticFiles(); // Resimlerin görünmesi için şart!

app.UseRouting();
app.UseSession(); 
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();