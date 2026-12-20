using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class Table
    {
        public Table(string schema,string tableName,string  primaryKey) {
            Schema = schema;
            TableName = tableName;
            PrimaryKey = primaryKey;
        }

        public string Schema { get; set; }
        public string TableName { get; set; }
        public string PrimaryKey { get; set; }
    }
}
