namespace Catalog.API.Products.CreateProduct
{
    public record CreateProductCommand(string Name, List<string> Category, string Description, string ImageUrl, decimal Price)
    : ICommand<CreateProductResult>;

    public record CreateProductResult(Guid Id);
    public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x=>x.Name).NotEmpty().WithMessage("Product name is required.");
            RuleFor(x => x.Category).NotEmpty().WithMessage("Product category is required.");
            RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("ImageUrl is required.");
            RuleFor(x=>x.Price).GreaterThan(0).WithMessage("Price must be greater than zero.");
        }
    }

    internal class CreateProductCommandHandler(IDocumentSession session,IValidator<CreateProductCommand>validator) 
        : ICommandHandler<CreateProductCommand, CreateProductResult>
    {
        public async Task<CreateProductResult> Handle(CreateProductCommand Command, CancellationToken cancellationToken)
        {
            var results= await validator.ValidateAsync(Command, cancellationToken);
            var errors = results.Errors.Select(x => x.ErrorMessage).ToList();
            if (errors.Any())         
                throw new ValidationException(errors.FirstOrDefault());
            
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = Command.Name,
                Category = Command.Category,
                Description = Command.Description,
                ImageUrl = Command.ImageUrl,
                Price = Command.Price
            };
            session.Store(product);
            await session.SaveChangesAsync(cancellationToken);
            return new CreateProductResult(product.Id);
        }
    }
}
