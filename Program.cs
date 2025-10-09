using Microsoft.EntityFrameworkCore;
using Lab1_WebProgramming.Models;
using Lab1_WebProgramming.Data;

var builder = WebApplication.CreateBuilder(args);
// Đăng ký SchoolContext là một DbContext của ứng dụng
builder.Services.AddDbContext<SchoolDb>(options => options
  .UseSqlServer(builder.Configuration.GetConnectionString("SchoolDb")));


// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Khởi tạo dữ liệu mẫu
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    DbInitializer.Initialize(services);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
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


app.Run();
