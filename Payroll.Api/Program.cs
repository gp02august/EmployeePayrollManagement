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

app.MapControllers();

app.Run();
