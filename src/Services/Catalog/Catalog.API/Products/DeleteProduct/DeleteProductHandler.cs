namespace Catalog.API.Products.DeleteProduct
{
    public record DeleteProductCommand(Guid id) : ICommand<DeleteProductResult>;
    public record DeleteProductResult(bool IsSuccess);
    public class DeleteProductCommandValidator :AbstractValidator<DeleteProductCommand>
    {
        public DeleteProductCommandValidator()
        {
            RuleFor(x => x.id).NotEmpty().WithMessage("Product id is required.");
        }
    }
    internal class DeleteProductHandler(IDocumentSession session, ILogger<DeleteProductHandler> logger)
        : ICommandHandler<DeleteProductCommand, DeleteProductResult>
    {
        public async Task<DeleteProductResult> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {

           logger.LogInformation("Deleting product with id {ProductId}", request.id);
            var product =await session.LoadAsync<Product>(request.id);
            if (product is null)
            {
                logger.LogWarning("Product with id {ProductId} not found", request.id);
                throw new ProductNotFoundException(request.id);
            }
            session.Delete(product);
           await session.SaveChangesAsync(cancellationToken);     
            return new DeleteProductResult(true);
        }
    }
}
