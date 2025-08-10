using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;
using System.Data;

namespace ProductsProject.Infrastructure.Interceptors
{
    public class CommandInterceptor : DbCommandInterceptor
    {
        public override InterceptionResult<DbDataReader> ReaderExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result)
        {
            Console.WriteLine($"Executing command: {command.CommandText}");

            var modifiedDataReader = ModifyDataReader(result.Result);

            return InterceptionResult<DbDataReader>.SuppressWithResult(modifiedDataReader);
        }

        private DbDataReader ModifyDataReader(DbDataReader originalDataReader)
        {

            var dataTable = new DataTable();
            dataTable.Load(originalDataReader);
            var modifiedDataReader = new DataTableReader(dataTable);

            return modifiedDataReader;
        }

    }
}

