
using ECommerce.Domain.Shared;

namespace ECommerce.Domain.DomainErrors
{
    public static class ProductErrors
    {
        public static readonly Error InvalidId = new("Product.InvalidId", "The specified product Id is not valid", ErrorType.Validation);
        public static readonly Error EmptyName = new("Product.EmptyName", "Product name cannot be empty", ErrorType.Validation);
        public static readonly Error EmptyDescription = new("Product.EmptyDescription", "Product description cannot be empty", ErrorType.Validation);
        public static readonly Error NotFound = new("Product.NotFound", "Product with the specified Id is not found", ErrorType.NotFound);
        public static readonly Error InvalidPrice = new("Product.InvalidPrice", "Product price is not valid", ErrorType.Validation);
        public static readonly Error InvalidQuantity = new("Product.InvalidQuantity", "Product quantity is not valid", ErrorType.Validation);
    }
}