using Payroll.Api.Exceptions;
using Payroll.Api.Data;
using Payroll.Api.Repositories.Implementations;
using Payroll.Api.Repositories.Interfaces;
using Payroll.Api.Services.Implementations;
using Payroll.Api.Services.Interfaces;
using QuestPDF.Infrastructure;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();

//Register CORS....
builder.Services.AddCors(options =>
{
    options.AddPolicy("PayrollFrontend", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5500",
                "http://127.0.0.1:5500"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

//Register PostgreSQL connection factory
builder.Services.AddSingleton<
    IDbConnectionFactory,
    NpgsqlConnectionFactory>();

// Register repositories
builder.Services.AddScoped<
    IEmployeeRepository,
    EmployeeRepository>();

builder.Services.AddScoped<
    IPayrollRepository,
    PayrollRepository>();

// Register services
builder.Services.AddScoped<
    IEmployeeService,
    EmployeeService>();

builder.Services.AddScoped<
    IPayrollService,
    PayrollService>();

builder.Services.AddScoped<
    IPayslipPdfService,
    PayslipPdfService>();

// Register Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Global exception handling
app.UseMiddleware<GlobalExceptionHandler>();

// Swagger configuration
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//Enable CORS
app.UseCors("PayrollFrontend");

app.MapControllers();

app.Run();
