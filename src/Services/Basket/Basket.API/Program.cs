using Basket.API.Models;
using BuldingBlocks.Behavior;
using Carter;
using Marten;

var assemply=typeof(Program).Assembly;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCarter();
builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssembly(assemply);
    config.AddOpenBehavior(typeof(ValidationBehavior<,>));
    config.AddOpenBehavior(typeof(LoggingBehavior<,>));
});

builder.Services.AddMarten(options =>
{
    options.Connection(builder.Configuration.GetConnectionString("DataBase"));
    options.Schema.For<ShoppingCart>().Identity(x=>x.UserName);
}).UseLightweightSessions();
var app = builder.Build();

app.MapCarter();
app.Run();
