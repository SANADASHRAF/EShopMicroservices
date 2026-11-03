using Catalog.API.Data;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddCarter();

builder.Services.AddMediatR(config =>
{
    // mediator searsh for any class that (IRequestHandler -INotificationHandler) and inject it in DI instead of
    //services.AddScoped<IRequestHandler<CreateOrderCommand, CreateOrderResult>, CreateOrderHandler>();
    //services.AddScoped<IRequestHandler<GetProductQuery, ProductDto>, GetProductHandler>();
    config.RegisterServicesFromAssembly(typeof(Program).Assembly);
    config.AddOpenBehavior(typeof(ValidationBehavior<,>));
    config.AddOpenBehavior(typeof(LoggingBehavior<,>));
});
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

builder.Services.AddMarten(config =>
{
    config.Connection(builder.Configuration.GetConnectionString("Database"));
}).UseLightweightSessions();


if(builder.Environment.IsDevelopment())
    builder.Services.InitializeMartenWith<CatalogInitialData>();


builder.Services.AddExceptionHandler<CustomExceptionHandler>();

//install package AspNetCore.HealthChecks.Npgsql
builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("Database"));
var app = builder.Build();

app.MapCarter();

app.UseExceptionHandler(options => { });

//install packages: HealthChecks.UI.Client
app.MapHealthChecks("/health",
    new HealthCheckOptions{ResponseWriter=UIResponseWriter.WriteHealthCheckUIResponse});

app.Run();
