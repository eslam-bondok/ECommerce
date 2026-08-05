
namespace ECommerce.Domain.ISoftDeletableInterface
{
    public interface ISoftDeletable
    {
        public bool IsDeleted { get; set; }

        public void Delete()
        {
            this.IsDeleted = true;
        }
    }
}