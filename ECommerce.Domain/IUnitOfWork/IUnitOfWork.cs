
using ECommerce;
using ECommerce.Domain;
using ECommerce.Domain.IUnitOfWork;

namespace ECommerce.Domain.IUnitOfWork
{
    public interface IUnitOfWork
    {
        Task CommitChangesAsync();
    }
}