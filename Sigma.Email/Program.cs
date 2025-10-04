using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Sigma.Email.Infrastructure.Data.SQL;
using Sigma.Email.Infrastructure.Repository.Implementation;
using Sigma.Email.Infrastructure.Repository.Interfaces;
using Sigma.Email.Infrastructure.Services.Implementation;
using Sigma.Email.Infrastructure.Services.Interfaces;
using Sigma.Email.RabbitMQConsumer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<IEmailRepository, EmailRepository>(); 
builder.Services.AddScoped<IEmailService, EmailService>(); 

if (!builder.Environment.IsEnvironment("DesignTime")) 
{ 
    builder.Services.AddHostedService<RabbitMQAuthConsumer>(); 
    builder.Services.AddHostedService<RabbitMQCartConsumer>(); 
    builder.Services.AddHostedService<RabbitMQOrderConsumer>(); 
}

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

ApplyMigrations();

app.Run();

void ApplyMigrations()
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