
using ECommerce.Domain.ISoftDeletableInterface;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Interceptors
{
    public class SoftDeleteInterceptor : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            var entries = eventData.Context.ChangeTracker.Entries();

            foreach (var entry in entries)
            {
                if (entry.Entity != null && entry.Entity is ISoftDeletable entity && entry.State is EntityState.Deleted)
                {
                    entry.State = EntityState.Modified;

                    entity.Delete();
                }
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
} 