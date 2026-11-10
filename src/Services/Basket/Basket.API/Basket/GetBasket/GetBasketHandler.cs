using Basket.API.Models;
using BuldingBlocks.CQRS;

namespace Basket.API.Basket.GetBasket;

public record GetBasketQuery(string UserName) : IQuery<GetBasketResult>;
public record GetBasketResult(ShoppingCart ShoppingCart);

public class GetBasketHandler : IQueryHandler<GetBasketQuery, GetBasketResult>
{
    public async Task<GetBasketResult> Handle(GetBasketQuery request, CancellationToken cancellationToken)
    {
        // step 1: get the basket from the database
        // step 2: if the basket is null, return a new shopping cart
        // step 3: if the basket is not null, return the basket
        
        return new GetBasketResult(new ShoppingCart());
    }
}



