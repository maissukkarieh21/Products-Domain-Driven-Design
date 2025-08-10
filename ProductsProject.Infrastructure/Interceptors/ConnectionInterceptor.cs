using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;

namespace ProductsProject.Infrastructure.Interceptors
{
    public class ConnectionInterceptor : DbConnectionInterceptor
    {
        public override InterceptionResult ConnectionOpening(
        DbConnection connection,
        ConnectionEventData eventData,
        InterceptionResult result)
        {
            Console.WriteLine("Connection is opening...");

            return result; 
        }

        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(
            DbConnection connection,
            ConnectionEventData eventData,
            InterceptionResult result,
            CancellationToken cancellationToken = default)
        {
            Console.WriteLine("Connection is opening asynchronously...");

            return new ValueTask<InterceptionResult>(result); 
        }

        public override async Task ConnectionOpenedAsync(
        DbConnection connection,
        ConnectionEndEventData eventData,
        CancellationToken cancellationToken = default)
        {
            Console.WriteLine("Connection is opened...");
        }
    }
}
