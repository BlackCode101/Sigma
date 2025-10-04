using Microsoft.EntityFrameworkCore;
using Sigma.Auth.Services.RabbitMQSender;
using Sigma.Contracts;
using Sigma.ShoppingCart.Extensions;
using Sigma.ShoppingCart.Helper;
using Sigma.ShoppingCart.Infrastructure.Data.SQL;
using Sigma.ShoppingCart.Infrastructure.Repository.Implementation;
using Sigma.ShoppingCart.Infrastructure.Repository.Interfaces;
using Sigma.ShoppingCart.Infrastructure.Services.AlienServices;
using Sigma.ShoppingCart.Infrastructure.Services.Implementation;
using Sigma.ShoppingCart.Infrastructure.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.SwaggerTokenAuth();
builder.TokenAutheticationForAPICalls();

builder.Services.AddSwaggerGen();
builder.Services.AddAuthorization();

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAutoMapper(typeof(MappingConfig));

builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ICartServices, CartServices>();
builder.Services.AddScoped<IRabbitMQCartSender, RabbitMQCartSender>();

builder.Services.AddHttpClient<IProductClient, ProductClient>(client =>
{
    client.BaseAddress = new Uri("https://localhost:1000");
});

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