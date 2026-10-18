namespace Catalog.API.Products.DeleteProduct
{
    public record DeleteProductresponse(bool IsSuccess);
    public class DeleteProductEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapDelete("/products/{id}", async (Guid id, ISender sender) =>
            {
                var result = await sender.Send(new DeleteProductCommand(id));
                var response = result.Adapt<DeleteProductresponse>();
                return Results.Ok(response);
            })
                .WithDisplayName("Delete Product")
                .Produces<DeleteProductresponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .WithDescription("Deletes an existing product from the catalog.")
                .WithSummary("Deletes an existing product from the catalog.");
        }
    }
}
