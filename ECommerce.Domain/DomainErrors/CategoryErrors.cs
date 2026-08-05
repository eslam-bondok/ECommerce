
using ECommerce.Domain.Shared;

namespace ECommerce.Domain.DomainErrors
{
    public static class CategoryErrors
    {
        public static readonly Error EmptyName = new("Category.EmptyName", "Category Name cannot be empty", ErrorType.Validation);
        public static readonly Error InvalidId = new("Category.InvalidId", "Category Id is not valid", ErrorType.Validation);
        public static readonly Error NotFound = new("Category.NotFound", "Category with the specified Id is not found", ErrorType.NotFound);
    }
}