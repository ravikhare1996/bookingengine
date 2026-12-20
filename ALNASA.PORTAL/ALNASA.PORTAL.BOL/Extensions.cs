using System;
using System.Collections.Generic;
using System.Linq;

using System.Data;
using System.Reflection;
using System.ComponentModel;

namespace ALNASA.PORTAL.BOL
{
    public static class Extensions
    {
        public static List<T> ToList<T>(this DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }

        private static T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name.ToLower() == column.ColumnName.ToLower() && dr[column.ColumnName] != DBNull.Value)
                    {
                        //if(column.DataType==typeof(DateTime))
                        //    pro.SetValue(obj, dr[column.ColumnName].ToString(), null);
                        //else
                        //    pro.SetValue(obj, dr[column.ColumnName], null);
                        pro.SetValue(obj, dr[column.ColumnName], null);
                        break;
                    }
                    else
                        continue;
                }
            }
            return obj;
        }

        public static DataTable ToDataTable<T>(this IList<T> data)
        {
            PropertyDescriptorCollection properties =
                TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new DataTable();
            foreach (PropertyDescriptor prop in properties)
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            foreach (T item in data)
            {
                DataRow row = table.NewRow();
                foreach (PropertyDescriptor prop in properties)
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                table.Rows.Add(row);
            }
            return table;
        }
    }
}
