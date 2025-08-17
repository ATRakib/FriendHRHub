using System.Data;
using System.Reflection;

namespace FriendHRHub.Api.Helpers
{
    public static class DataTableConverter
    {
        
        public static DataTable ListToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);

            // Get all the properties by using reflection
            PropertyInfo[] props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            // Setting column names as property names
            foreach (PropertyInfo prop in props)
            {
                dataTable.Columns.Add(prop.Name);
            }

            // Adding rows to the DataTable
            foreach (T item in items)
            {
                var values = new object[props.Length];
                for (int i = 0; i < props.Length; i++)
                {
                    var value = props[i].GetValue(item, null);

                    // If the property is of type DateTime, format it
                    if (value is DateTime dateTimeValue)
                    {
                        // Format the DateTime to "dd-MM-yyyy"
                        values[i] = dateTimeValue.ToString("dd-MM-yyyy");
                    }
                    else
                    {
                        values[i] = value;
                    }
                }
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }
    }
}
