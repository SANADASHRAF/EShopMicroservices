using Basket.API.Models;
using Carter;
using Mapster;
using MediatR;

namespace Basket.API.Basket.GetBasket
{
    // GetBasketRequest 
    public record GetBasketResponse (ShoppingCart ShoppingCart);
    public class GetBasketEndpoints : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/basket/{UserName}", async (string UserName, ISender sender) =>

            { 
                    var result =sender.Send(new GetBasketQuery(UserName));
                    var response = result.Adapt<GetBasketResponse>();

                    return Results.Ok(response);
            })
                .WithName("GetBasket")
                .Produces<GetBasketResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .WithSummary("Get the basket for a user")
                .WithDescription("Get the basket for a user");


        }
    }
}
