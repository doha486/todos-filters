using tp_TODO.Mappers;
using tp_TODO.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".tp_TODO.Session";
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<TodoMapper>();
builder.Services.AddScoped<TodoService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AuthMapper>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseSession();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Todos}/{action=List}/{id?}"
);

app.Run();
