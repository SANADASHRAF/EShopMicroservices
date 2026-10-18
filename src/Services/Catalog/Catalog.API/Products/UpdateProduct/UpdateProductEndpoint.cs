namespace Catalog.API.Products.UpdateProduct
{
    public record UpdateProductRequest(Guid ProductId, string Name, string Description, decimal Price, List<string> Category);
   public record UpdateProductresponse(bool IsSuccess);
    public class UpdateProductEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPut("/products", async (UpdateProductRequest request, ISender sender) =>
            {
                var command = request.Adapt<UpdateProductCommand>();
                var result = await sender.Send(command);
                var response = result.Adapt<UpdateProductresponse>();
                return Results.Ok(response);
            })
                .WithDisplayName("Update Product")
                .Produces<UpdateProductResult>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .WithDescription("Updates an existing product in the catalog.")
                .WithSummary("Updates an existing product in the catalog.");
        }
    }
}
