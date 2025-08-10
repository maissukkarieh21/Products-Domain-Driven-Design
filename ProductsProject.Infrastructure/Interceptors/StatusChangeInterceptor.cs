using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ProductsProject.Infrastructure.Interceptors
{
    public class StatusChangeInterceptor : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
        {
            LogEntityOperations(eventData.Context.ChangeTracker.Entries());
            return base.SavingChanges(eventData, result);
        }

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            LogEntityOperations(eventData.Context.ChangeTracker.Entries());
            return await base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void LogEntityOperations(IEnumerable<EntityEntry> entries)
        {
            foreach (var entry in entries)
            {
                Console.WriteLine($"Entity of type {entry.Metadata.Name} with state {entry.State}");

                if (entry.State == EntityState.Modified)
                {
                    var entity = entry.Entity;
                }
                else if (entry.State == EntityState.Deleted)
                {
                    var entity = entry.Entity;
                }
            }
        }
    }
}
