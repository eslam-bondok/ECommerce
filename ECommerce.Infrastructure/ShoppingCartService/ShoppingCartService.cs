
using AutoMapper;
using ECommerce.Application.ShoppingCart;
using ECommerce.Application.ShoppingCart.Cart_Item;
using ECommerce.Application.ShoppingCart.IShoppingCartService;
using ECommerce.Domain.IRepositories;
using FluentValidation.Validators;
using StackExchange.Redis;
using System.Diagnostics.Contracts;
using System.Net.Http.Headers;

namespace ECommerce.Infrastructure.ShoppingCart_Service
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly IDatabaseAsync _redisDb;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public ShoppingCartService(IDatabaseAsync redisDb, IProductRepository productRepository,
            IMapper mapper)
        {
            this._redisDb = redisDb;
            this._productRepository = productRepository;
            this._mapper = mapper;
        }

        public async Task AddToShoppingCartAsync(int customerId, int productId)
        {
            RedisKey redisKey = new RedisKey(customerId.ToString());

            RedisValue redisValue = new RedisValue(productId.ToString());

            await _redisDb.ListLeftPushAsync(redisKey, redisValue);
        }

        public async Task RemoveFromShoppingCartAsync(int customerId, int productId)
        {
            RedisKey redisKey = new RedisKey(customerId.ToString());

            RedisValue redisValue = new RedisValue(productId.ToString());

            await _redisDb.ListRemoveAsync(redisKey, redisValue, count: 1);
        }

        public async Task<IEnumerable<CartItem>> GetCartItemsAsync(int customerId)
        {
            RedisKey redisKey = new RedisKey(customerId.ToString());

            var redisValues = await _redisDb.ListRangeAsync(redisKey);

            var productIds = redisValues.Select(redisValue => Convert.ToInt32(redisValue.ToString()));

            var productIdsHashSet = productIds.ToHashSet();

            var cartProducts = await _productRepository.GetProductsWithIdsAsync(productIdsHashSet);

            var ProductIdsWithQuantity = productIds
                .GroupBy(productId => productId,
                (key, group) => new {ProductId = key, Quantity = group.Count()});

            var cartItems = cartProducts.Select(cartProduct => new CartItem
            {
                Product = cartProduct,
                Quantity = ProductIdsWithQuantity.FirstOrDefault(product => product.ProductId == cartProduct.ProductId).Quantity,
                UnitPrice = cartProduct.Price
            });

            return cartItems;
        }

        public async Task<IEnumerable<CartItemDto>> GetCartItemDtosAsync(int customerId)
        {
            var cartItems = await this.GetCartItemsAsync(customerId);

            var cartItemDtos = _mapper.Map<IEnumerable<CartItemDto>>(cartItems);

            return cartItemDtos;
        }

        public async Task ClearCustomerCartAsync(int customerId)
        {
            RedisKey redisKey = new RedisKey(customerId.ToString());

            await _redisDb.KeyDeleteAsync(redisKey);
        }

        public async Task<bool> DoesCustomerHaveCartItemsAsync(int customerId)
        {
            RedisKey redisKey = new RedisKey(customerId.ToString());

            return await _redisDb.KeyExistsAsync(redisKey);
        }
    }
}