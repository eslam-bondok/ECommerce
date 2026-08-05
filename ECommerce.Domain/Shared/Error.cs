
using System.Runtime.CompilerServices;

namespace ECommerce.Domain.Shared
{
    public record Error(string Code, string Message, ErrorType ErrorType)
    {
        public static readonly Error None = new(string.Empty, string.Empty, ErrorType.None);
    }

    public class ProductError
    {
        public string ProductName { get; set; }

        public ProductError(string productName)
        {
            this.ProductName = productName;
        }

        public Error OutOfStockError()
        {
            string code = "Product.OutOfStock";
            string message = $"The Product : {this.ProductName} is currently out of stock";
            ErrorType errorType = ErrorType.NotFound;

            return new Error(code, message, errorType);
        }

        public Error QuantityUnavailable(int quantity)
        {
            string code = "Product.QuantityUnavailable";
            string message = $"The Product : {this.ProductName} Quantity is less than the orderd quantity : {quantity}";
            ErrorType errorType = ErrorType.NotFound;

            return new Error(code, message, errorType);
        }
    }
}