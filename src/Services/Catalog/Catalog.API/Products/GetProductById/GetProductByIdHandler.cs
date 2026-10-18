using BuldingBlocks.CQRS;
using Catalog.API.Models;
using Marten;
using Catalog.API.Exceptions;

namespace Catalog.API.Products.GetProductById
{

    public record GetProductByIdQuery(Guid ProductId) : IQuery<GetProductByIdResult>;
    public record GetProductByIdResult(Product Product);


    internal class GetProductByIdHandler
        (IDocumentSession session, ILogger<GetProductByIdHandler> logger)
        : IQueryHandler<GetProductByIdQuery, GetProductByIdResult>
    {
        public async Task<GetProductByIdResult> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling GetProductByIdQuery for ProductId: {ProductId}", query.ProductId);
            var prduct= await session.LoadAsync<Product>(query.ProductId, cancellationToken);
            if (prduct == null)
            {
                throw new ProductNotFoundException();
            }
            return new GetProductByIdResult(prduct);
        }
    }
}
