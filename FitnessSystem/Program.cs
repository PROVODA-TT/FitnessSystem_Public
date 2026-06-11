using FitnessSystem.Infrastructure.Data;
using FitnessSystem.Infrastructure.Identity;
using FitnessSystem.Infrastructure.Repositories;
using FitnessSystem.Application.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Настройка подключения к базе данных SQL Server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
 ?? "Server=(localdb)\\mssqllocaldb;Database=FitnessSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true";

builder.Services.AddDbContext<FitnessDbContext>(options =>
 options.UseSqlServer(connectionString, b => b.MigrationsAssembly("FitnessSystem.Infrastructure")));

builder.Services
 .AddIdentity<ApplicationUser, IdentityRole<int>>(options =>
 {
 options.User.RequireUniqueEmail = true;
 options.Password.RequireDigit = true;
 options.Password.RequireLowercase = true;
 options.Password.RequireUppercase = false;
 options.Password.RequireNonAlphanumeric = false;
 options.Password.RequiredLength =8;
 })
 .AddEntityFrameworkStores<FitnessDbContext>()
 .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
 options.LoginPath = "/account/login";
 options.AccessDeniedPath = "/account/denied";
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Репозитории и Unit of Work
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Регистрация сервисов
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<ITrainingTypeService, TrainingTypeService>();
builder.Services.AddScoped<ITrainingSessionService, TrainingSessionService>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddScoped<IAdminDashboardService, AdminDashboardService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddHostedService<TrainingReminderService>();

// Настройка SMTP
builder.Services.Configure<SmtpSettings>(
    builder.Configuration.GetSection("SmtpSettings"));

// Создаём приложение
var app = builder.Build();

// Создаём базу данных при первом запуске
await using (var scope = app.Services.CreateAsyncScope())
{
 var services = scope.ServiceProvider;
 try
 {
 var context = services.GetRequiredService<FitnessDbContext>();
        
 // Создаём базу, если её нет
 await context.Database.EnsureCreatedAsync();
        
 // Инициализируем ролями и тестовыми данными
 await DbInitializer.InitializeAsync(services);
 }
 catch (Exception ex)
 {
 var logger = services.GetRequiredService<ILogger<Program>>();
 logger.LogError(ex, "Произошла ошибка при инициализации базы данных");
 }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
 app.UseExceptionHandler("/Home/Error");
}

app.UseRouting();

if (app.Environment.IsDevelopment())
{
 app.UseSwagger();
 app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
 name: "areas",
 pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
 .WithStaticAssets();

app.MapControllerRoute(
 name: "default",
 pattern: "{controller=Home}/{action=Index}/{id?}")
 .WithStaticAssets();


await app.RunAsync();
