using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.ISoftDeletableInterface;
using ECommerce.Domain.Shared;
using System.Xml.Serialization;

namespace ECommerce.Domain.Entities
{
    public class Category : ISoftDeletable
    {
        public int CategoryId { get; private set; }
        public string Name { get; private set; }
        public ICollection<Product> Products { get; private set; }
        public bool IsDeleted { get; set; }

        private Category() { }

        private Category(string name)
        {
            this.Name = name;
        }

        public static Result<Category> Create(CategoryDetails categoryDetails)
        {
            if (string.IsNullOrEmpty(categoryDetails.Name))
                return Result<Category>.Failure(CategoryErrors.EmptyName);

            return Result<Category>.Success(new Category(categoryDetails.Name));
        }

        public Result Update(CategoryDetails categoryUpdateDetails)
        {
            if (string.IsNullOrEmpty(categoryUpdateDetails.Name))
                return Result.Failure(CategoryErrors.EmptyName);

            this.Name = categoryUpdateDetails.Name;

            return Result.Success();
        }
    }

    public class CategoryDetails
    {
        public string Name { get; set; }
    }
}