namespace Foreshow.Helper
{
    #region

    using System.Collections.Generic;
    using System.Data;
    using System.Dynamic;
    using System.Linq;

    #endregion

    public static class DataTableExtensions
    {
        /// <summary>
        ///  DataTable table = ...
        /// var dynamicTable = table.AsDynamicEnumerable();
        /// var firstRowsNameField = dynamicTable.First().Name;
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
                var retVal = this.row.Table.Columns.Contains(binder.Name);
                result = retVal ? this.row[binder.Name] : null;
                return retVal;
            }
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
                    var dic = (IDictionary<string, object>)dyn;
                    dic[column.ColumnName] = row[column];
                }
            }
            return dynamicDt;
        }
    }
}