

using Catalog.API.Data;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddCarter();

builder.Services.AddMediatR(config =>
{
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
//app.UseExceptionHandler(exeptionHandlerApp =>
//{
//    exeptionHandlerApp.Run(async context =>
//    {
//        var Exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;  
//        if(Exception == null)
//            return;

//        var ProblemDetails = new 
//        {
//            Title = "An error occurred while processing your request.",
//            Status = 500,
//            Detail = Exception.Message
//        };

//        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
//        logger.LogError(Exception, Exception.Message);

//        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
//        context.Response.ContentType = "application/problem+json";

//        await context.Response.WriteAsJsonAsync(ProblemDetails);

//    });
//});
//install packages: HealthChecks.UI.Client
app.MapHealthChecks("/health",
    new HealthCheckOptions
    {
        ResponseWriter=UIResponseWriter.WriteHealthCheckUIResponse
    });
app.Run();
