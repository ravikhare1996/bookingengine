namespace WebApi.Utilities
{
    using System.Data;
    using Microsoft.Data.SqlClient;

    public static class SqlBulkHelper
    {
        public static async Task BulkInsertAsync(
            string connectionString,
            string destinationTable,
            DataTable table)
        {
            using var conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            using var tran = conn.BeginTransaction();

            using var bulkCopy = new SqlBulkCopy(
                conn,
                SqlBulkCopyOptions.TableLock,
                tran)
            {
                DestinationTableName = destinationTable,
                BatchSize = 1000,
                BulkCopyTimeout = 60
            };

            foreach (DataColumn column in table.Columns)
            {
                bulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName);
            }

            await bulkCopy.WriteToServerAsync(table);
            tran.Commit();
        }
    }

}
