using Microsoft.EntityFrameworkCore;
using sutrabackend.Data;

var builder = WebApplication.CreateBuilder(args);

// إضافة DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

var app = builder.Build();

// صفحة رئيسية بسيطة عشان نعرف إن السيرفر شغال
app.MapGet("/", () => "Sutra Backend is running! ✅\n\nPOST to /api/profile/calculate");

app.UseAuthorization();

app.MapControllers();

app.Run();