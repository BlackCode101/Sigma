using Microsoft.EntityFrameworkCore;
using Sigma.Suppliers.Helper;
using Sigma.Suppliers.Infrastructure.Data.SQL;
using Sigma.Suppliers.Infrastructure.Repository.Implementation;
using Sigma.Suppliers.Infrastructure.Repository.Interfaces;
using Sigma.Suppliers.Infrastructure.Services.Implementation;
using Sigma.Suppliers.Infrastructure.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.AddAutoMapper(typeof(MappingConfig));
builder.Services.AddScoped<ISupplierRepository, SupplierRespository>();
builder.Services.AddScoped<ISupplierService, SupplierService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Order API V1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
    });
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
