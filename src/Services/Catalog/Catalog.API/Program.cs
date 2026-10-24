
using BuldingBlocks.Behavior;
using FluentValidation;
using Marten;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddCarter();

builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssembly(typeof(Program).Assembly);
    config.AddBehavior(typeof(ValidationBehavior<,>));
});

    
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);
builder.Services.AddMarten(config =>
{
    config.Connection(builder.Configuration.GetConnectionString("Database"));
}).UseLightweightSessions();
var app = builder.Build();


app.MapCarter();
app.UseExceptionHandler(exeptionHandlerApp =>
{
    exeptionHandlerApp.Run(async context =>
    {
        var Exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;  
        if(Exception == null)
            return;

        var ProblemDetails = new 
        {
            Title = "An error occurred while processing your request.",
            Status = 500,
            Detail = Exception.Message
        };

        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(Exception, Exception.Message);

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(ProblemDetails);

    });
});
app.Run();
