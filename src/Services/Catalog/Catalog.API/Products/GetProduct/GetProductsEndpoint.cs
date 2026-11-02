
namespace Catalog.API.Products.GetProduct
{
    public record GetProductRequest (int? pageNumber=1, int? pageSize=10);
    public record GetProductsResponse(IEnumerable<Product> Products);

    public class GetProductsEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/products", async ([AsParameters] GetProductRequest request , ISender sender) =>
            {
                var Query= request.Adapt<GetProductsQuery>();
                var result=await sender.Send(Query);
                var response = result.Adapt<GetProductsResponse>();
                return Results.Ok(response);
            })
             .WithDisplayName("GetProducts")
             .Produces<GetProductsResponse>(StatusCodes.Status200OK)
             .ProducesProblem(StatusCodes.Status400BadRequest)
             .WithSummary("Get all products from the catalog")
             .WithDescription("Get all products from the catalog");
        }
    }
}
