
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.ISoftDeletableInterface;
using ECommerce.Domain.Shared;

namespace ECommerce.Domain.Entities
{
    public class Product : ISoftDeletable
    {
        public int ProductId { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int Quantity { get; private set; }
        public string Description { get; private set; }
        public int CategoryId { get; private set; }
        public Category Category { get;}
        public bool IsDeleted { get; set; }

        private Product() { }

        private Product(string name, decimal price, int quantity, string description, int categoryId)
        {
            this.Name = name;
            this.Price = price;
            this.Quantity = quantity;
            this.Description = description;
            this.CategoryId = categoryId;
        }

        private static Result IsValidProductInfo(ProductDetails productDetails)
        {
            if (string.IsNullOrEmpty(productDetails.Name))
                return Result.Failure(ProductErrors.EmptyName);

            if (productDetails.Price < 1)
                return Result.Failure(ProductErrors.InvalidPrice);

            if (productDetails.CategoryId < 1)
                return Result.Failure(CategoryErrors.InvalidId);

            return Result.Success();
        }

        public static Result<Product> Create(ProductDetails productDetails)
        {
            Result validationResult = IsValidProductInfo(productDetails);

            if (validationResult.IsFailure)
                return Result<Product>.Failure(validationResult.Error);

            var product = new Product(productDetails.Name, productDetails.Price, productDetails.Quantity,
                productDetails.Description, productDetails.CategoryId);

            return Result<Product>.Success(product);
        }

        private void UpdateProductInfo(ProductDetails productDetails)
        {
            this.Name = productDetails.Name;
            this.Price = productDetails.Price;
            this.Quantity = productDetails.Quantity;
            this.Description = productDetails.Description;
            this.CategoryId = productDetails.CategoryId;
        }

        public Result Update(ProductDetails productDetails)
        {
            Result validationResult = IsValidProductInfo(productDetails);

            if (validationResult.IsFailure)
                return Result.Failure(validationResult.Error);

            UpdateProductInfo(productDetails);

            return Result.Success();
        }

        public bool IsOutOfStock()
        {
            return this.Quantity == 0;
        }

        public bool IsQuantityAvailable(int quantity)
        {
            return this.Quantity >= quantity;
        }

        public void DecreaseQuantity(int numberOfUnits)
        {
            if (numberOfUnits <= 0 || numberOfUnits > this.Quantity)
                return;

            this.Quantity -= numberOfUnits;
        }

        public void IncreaseQuantity(int numberOfUnits)
        {
            if (numberOfUnits <= 0)
                return;

            this.Quantity += numberOfUnits;
        }
    }

    public class ProductDetails
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
    }
}