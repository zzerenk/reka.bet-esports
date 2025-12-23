using reka.bet_web.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. MVC Servislerini Ekle
builder.Services.AddControllersWithViews();

// 2. HttpContextAccessor Ekle (Session'a servislerden erişmek için ŞART)
// Bunu en başlara eklemek en güvenlisidir.
builder.Services.AddHttpContextAccessor();

// 3. Session Servisini Ekle
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60); // 1 saat oturum süresi
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 4. API Servislerini HttpClient ile Kaydet (Dependency Injection)
builder.Services.AddHttpClient<RekaBetApiService>();
builder.Services.AddHttpClient<AdminApiService>();

var app = builder.Build();

// --- MIDDLEWARE SIRALAMASI (Çok Önemli) ---

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 5. Session Middleware (Auth'dan ÖNCE gelmeli)
app.UseSession();

// 6. Authentication ve Authorization
app.UseAuthentication(); // Identity kullanmasak bile dursun
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();