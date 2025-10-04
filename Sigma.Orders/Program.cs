using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Sigma.Contracts;
using Sigma.Orders.Extensions;
using Sigma.Orders.Helper;
using Sigma.Orders.Infrastructure.Repository.Implementation;
using Sigma.Orders.Infrastructure.Repository.Interfaces;
using Sigma.Orders.Infrastructure.Services.AlienServices;
using Sigma.Orders.Infrastructure.Services.Implementation;
using Sigma.Orders.Infrastructure.Services.Interfaces;
using Sigma.Orders.RabbitMQOrderSender;
using Sigma.Products.Infrastructure.Data.SQL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAutoMapper(typeof(MappingConfig));
builder.Services.AddControllers();

builder.SwaggerTokenAuth();
builder.TokenAutheticationForAPICalls();

builder.Services.AddSwaggerGen();
builder.Services.AddAuthorization();

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IRabbitMQOrderSender, RabbitMQOrderSender>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<BackendApiAuthenicationHttpClientHandler>();

builder.Services.AddHttpClient<ICartClient, CartHttpClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:CartAPI"]!);
}).AddHttpMessageHandler<BackendApiAuthenicationHttpClientHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Cart API V1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

AddMigration();

app.Run();

void AddMigration()
{
    using (var scope = app.Services.CreateScope())
    {
        var _db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (_db.Database.GetPendingMigrations().Any())
        {
            _db.Database.Migrate();
        }
    }
}