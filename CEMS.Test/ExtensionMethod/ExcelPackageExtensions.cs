using OfficeOpenXml;
using System.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using CEMS.DTO.Invoice;

namespace CEMS.Test.ExtensionMethod
{
    public static class ExcelPackageExtensions
    {
        public static DataTable ToDataTable(this ExcelPackage package)
        {
            ExcelWorksheet workSheet = package.Workbook.Worksheets.First();
            DataTable table = new DataTable();
            var totalRows = workSheet.Dimension.End.Row;
            bool isFirstRowIdentify =false;
            
            
           // return table;

            for (int i = 1; i <= totalRows; i++)
            {
                if(isFirstRowIdentify == false)
                {
                    foreach (var firstRowCell in workSheet.Cells[i, 1, i, workSheet.Dimension.End.Column])
                    {
                        var count = firstRowCell.Count(r => r.Text != "");
                        if (count > 0)
                        {
                            var cellValue = firstRowCell.Text.ToUpper().Trim();
                            if ((cellValue != "INVOICE HEADER DATA" && cellValue != "INVOICE DETAIL DATA") && cellValue != "")
                            {
                                isFirstRowIdentify = true;
                                table.Columns.Add(firstRowCell.Text);
                            }
                                
                        }
                        else
                        {
                            isFirstRowIdentify = false;
                        }
                    }
                }
               
            }
            

            for (var rowNumber = 2; rowNumber <= workSheet.Dimension.End.Row; rowNumber++)
            {
                var row = workSheet.Cells[rowNumber, 1, rowNumber, workSheet.Dimension.End.Column];
                var newRow = table.NewRow();
                foreach (var cell in row)
                {
                    var cellValue = cell.Text.ToUpper().Trim();
                    if ((cellValue != "INVOICE HEADER DATA" && cellValue != "INVOICE DETAIL DATA") && cellValue != "") 
                        newRow[cell.Start.Column - 1] = cell.Text;
                }
                table.Rows.Add(newRow);
            }
            return table;
        }

       
    }
}