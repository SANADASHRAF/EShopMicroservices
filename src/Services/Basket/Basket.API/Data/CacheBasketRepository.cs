using Basket.API.Models;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace Basket.API.Data
{
    public class CacheBasketRepository (IbasketRepository repository,IDistributedCache cache): IbasketRepository
    {


        public async Task<ShoppingCart> GetBasket(string userName, CancellationToken cancellationToken = default)
        {
           var cachebasket= await cache.GetStringAsync(userName, cancellationToken);
           if (!string.IsNullOrEmpty(cachebasket))
                return JsonSerializer.Deserialize<ShoppingCart>(cachebasket)!;


            var basket = await repository.GetBasket(userName, cancellationToken);
            await cache.SetStringAsync(userName, JsonSerializer.Serialize(basket), cancellationToken);
            return basket;
        }

        public async Task<ShoppingCart> StoreBasket(ShoppingCart basket, CancellationToken cancellationToken = default)
        {
            await repository.StoreBasket(basket, cancellationToken);
            await cache.SetStringAsync(basket.UserName, JsonSerializer.Serialize(basket), cancellationToken);

            return basket;
        }
        public async Task<bool> DeleteBasket(string userName, CancellationToken cancellationToken = default)
        {
            await repository.DeleteBasket(userName, cancellationToken);
            await cache.RemoveAsync(userName, cancellationToken);
            return true;
        }

    }
}
