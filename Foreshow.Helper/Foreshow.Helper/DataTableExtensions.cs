using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;

namespace Foreshow.Helper
{
    #region

    

    #endregion

    public static class DataTableExtensions
    {
        /// <summary>
        ///     DataTable table = ...
        ///     var dynamicTable = table.AsDynamicEnumerable();
        ///     var firstRowsNameField = dynamicTable.First().Name;
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        public static IEnumerable<dynamic> AsDynamicEnumerable(this DataTable table)
        {
            //http://stackoverflow.com/questions/7794818/how-can-i-convert-a-datatable-into-a-dynamic-object
            // Validate argument here..
            //. Add a reference to System.Data.DataSetExtensions to your project 
            //http://stackoverflow.com/questions/3949302/linq-to-dataset-datatable-asenumerable-not-recognized
            return table.AsEnumerable().Select(row => new DynamicRow(row));
        }

        public static List<dynamic> ToDynamic(this DataTable dt)
        {
            var dynamicDt = new List<dynamic>();
            foreach (DataRow row in dt.Rows)
            {
                dynamic dyn = new ExpandoObject();
                dynamicDt.Add(dyn);
                foreach (DataColumn column in dt.Columns)
                {
                    var dic = (IDictionary<string, object>) dyn;
                    dic[column.ColumnName] = row[column];
                }
            }
            return dynamicDt;
        }

        public static DataTable ToDataTable<T>(this IEnumerable<T> source, bool noColumnName = true,
            params string[] lstOfFields)
        {
            if (source == null)
            {
                throw new ArgumentNullException("source");
            }
            var dataTable = new DataTable();

            var enumerable = source as List<T> ?? source.ToList();
            var typeProperty = typeof (T).GetProperties().Select(s => s.Name).ToArray();
            if (lstOfFields.IsNull() || !lstOfFields.Any())
            {
                lstOfFields = typeProperty.OrderBy(s => s).ToArray();
            }
            var Index = 0;
            var fill0 =lstOfFields.Length.GetTotalDigit();
            foreach (var field in lstOfFields)
            {

                var index = Index.ToString().PadLeft(fill0, '0');
                if (noColumnName)
                {
                    dataTable.Columns.Add(
                        new DataColumn($"Column_{index}"));
                }
                else
                {
                    dataTable.Columns.Add(
                        new DataColumn($"{index}_{field}"));
                }
                Index++;
            }

            enumerable.ForEach(item => { dataTable.Rows.Add(item.CreateDataShapedRow(lstOfFields)); });
            return dataTable;
        }

        public static object[] CreateDataShapedRow(this object source, params string[] lstOfFields)
        {
            if (lstOfFields.IsNull() || !lstOfFields.Any())
            {
                var typeProperty = typeof (object).GetProperties().Select(s => s.Name).ToArray();
                lstOfFields = typeProperty.OrderBy(s => s).ToArray();
            }
            var propValue = source.ParseObjectProperties();

            // create a new ExpandoObject & dynamically create the properties for this object

            var values = new object[lstOfFields.Count()];
            var index = 0;
            foreach (var field in lstOfFields)
            {
                var propName = field.Trim();
                // need to include public and instance, b/c specifying a binding flag overwrites the
                // already-existing binding flags.
                if (propValue.ContainsKey(propName))
                {
                    values[index] = propValue[propName];
                }
                else
                {
                    values[index] = string.Empty;
                }
                index++;
            }

            return values;
        }

        private sealed class DynamicRow : DynamicObject
        {
            private readonly DataRow row;

            internal DynamicRow(DataRow row)
            {
                this.row = row;
            }

            // Interprets a member-access as an indexer-access on the 
            // contained DataRow.
            public override bool TryGetMember(GetMemberBinder binder, out object result)
            {
                var retVal = row.Table.Columns.Contains(binder.Name);
                result = retVal ? row[binder.Name] : null;
                return retVal;
            }
        }
    }
}