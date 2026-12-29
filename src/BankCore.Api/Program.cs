
using BankCore.Infrastructure.Data;
using BankCore.Infrastructure.Repositories;
using BankCore.Application.Interfaces;
using BankCore.Application.Services;
using Microsoft.EntityFrameworkCore;
using BankCore.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<BankCoreDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("BankCoreConnection")));

// Dependency Injection
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IBankAccountRepository, BankAccountRepository>();

builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IBankAccountService, BankAccountService>();

builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();

builder.Services.AddScoped<ILedgerRepository, LedgerRepository>();

builder.Services.AddScoped<ITransferService, TransferService>();

builder.Services.AddScoped<IAccountStatementPdfService,AccountStatementPdfService>();

// Controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
