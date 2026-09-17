using BookRecommendation_Application.Data;
using BookRecommendation_Application.Services;
using BookRecommendation_Application.Services.Interfaces;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        Environment.GetEnvironmentVariable("SqlConnectionString")));

builder.Services.AddScoped<IBookService, BookService>();

builder.Build().Run();