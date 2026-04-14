using Microsoft.EntityFrameworkCore;
using ModelsValidation.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ModelContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));




var app = builder.Build();



app.Run();
