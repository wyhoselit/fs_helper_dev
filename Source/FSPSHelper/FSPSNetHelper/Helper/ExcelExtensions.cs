using System;
using System.Collections.Generic;
using System.IO;

namespace FSPSNetHelper.Helper
{
    public static class ExcelExtensions
    {
        public static string[] ConvertAllXLS_XLSX(string folderPath)
        {
            if (Directory.Exists(folderPath))
            {
                var convertFiles = new List<string>();
                var files = Directory.GetFiles(folderPath, "*.xls");
                foreach (var file in files)
                {
                    var convert = file.ConvertXLS_XLSX();
                    if (!string.IsNullOrEmpty(convert))
                    {
                        convertFiles.Add(convert);
                    }
                }

                return convertFiles.ToArray();
            }

            Console.WriteLine($"ConvertAllXLS_XLSX: {folderPath} not found");

            return null;

        }

        public static string ConvertXLS_XLSX(this string path)
        {
            if (File.Exists(path))
            {
                return new FileInfo(path).ConvertXLS_XLSX();
            }

            Console.WriteLine($"ConvertXLS_XLSX: {path} not found");
            return null;
        }

        public static string ConvertXLS_XLSX(this FileInfo file)
        {
            try
            {
                //https://waheedrous.wordpress.com/2014/01/26/error-office-interop-assemblies/
                var app = new Microsoft.Office.Interop.Excel.Application();
                var xlsFile = file.FullName;
                var wb = app.Workbooks.Open(xlsFile);
                var xlsxFile = xlsFile + "x";
                wb.SaveAs(xlsxFile, Microsoft.Office.Interop.Excel.XlFileFormat.xlOpenXMLWorkbook);
                wb.Close();
                app.Quit();
                return xlsxFile;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return null;
            }
        }
    }
}