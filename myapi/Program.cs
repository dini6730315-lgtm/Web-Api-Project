using Microsoft.EntityFrameworkCore;
using NLog.Web;
using Repository;
using Repository.Models;
using Services;

var builder = WebApplication.CreateBuilder(args);


// ===== כל רישום השירותים לפני Build =====
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddLogging();
builder.Services.AddTransient<IUserService, UserService>();
builder.Services.AddTransient<IUserRepository, UserRepository>();

builder.Services.AddDbContext<MyDataBaseContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Home")),
    ServiceLifetime.Transient);
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Host.UseNLog();
var app = builder.Build();
// ===== הגדרת ה-pipeline אחרי Build =====
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthorization();
app.MapControllers();

app.Run();