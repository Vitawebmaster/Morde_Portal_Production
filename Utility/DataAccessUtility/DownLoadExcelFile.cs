using CEMS.Utility.DataAccessUtility;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;

namespace Utility.DataAccessUtility
{
    public class DownLoadExcelFile : System.Web.UI.Page
    {
        public DownLoadExcelFile()
        {

        }

        public string DownloadToExcel(string Query, string FileName)
        {
            string Res = "";
            FileName = FileName.Replace(" ", "_");
            if (Query != "")
            {
                try
                {
                    DataSet ds = GetDataUsingSQL(Query);

                    if (Common.IsValidDataSet(ds))
                    {
                        GetCreateExcel(ds, FileName + "_" + DateTime.Now, FileName);
                    }
                    else { Res = "No Data Found"; }
                }
                catch
                {
                    Res = "Error Occured";
                }
            }
            else
            {
                Res = "No Data Found";
            }
            return Res;
        }

        private void GetCreateExcel(DataSet ds, string Worksheet, string FileName)
        {
            string abc = FileName.Substring(0, 23);
            if (Common.IsValidDataSet(ds))
            {
                var fileInfo = new FileInfo(Path.GetTempPath() + "\\" + FileName + "_" + (DateTime.Now.Date.Day) + "_" + (DateTime.Now.Date.Month) + "_" + (DateTime.Now.Date.Year) + ".xlsx");
                if (fileInfo.Exists)
                    fileInfo.Delete();
                using (var xls = new ExcelPackage(fileInfo))
                {
                    ExcelWorksheet worksheet;

                    try
                    {
                        worksheet = xls.Workbook.Worksheets.Add(Worksheet);
                    }
                    catch (Exception)
                    {
                        xls.Workbook.Worksheets.Delete(Worksheet);
                        worksheet = xls.Workbook.Worksheets.Add(Worksheet);
                    }
                    int incre = 1;
                    foreach (DataTable table in ds.Tables)
                    {
                        if (abc == "SegWisSecSaleAnaReport1")
                        {
                            if (table.Columns.Contains("January")) { table.Columns["January"].ColumnName = "January (%)"; }
                            if (table.Columns.Contains("February")) { table.Columns["February"].ColumnName = "February (%)"; }
                            if (table.Columns.Contains("March")) { table.Columns["March"].ColumnName = "March (%)"; }
                            if (table.Columns.Contains("April")) { table.Columns["April"].ColumnName = "April (%)"; }
                            if (table.Columns.Contains("May")) { table.Columns["May"].ColumnName = "May (%)"; }
                            if (table.Columns.Contains("June")) { table.Columns["June"].ColumnName = "June (%)"; }
                            if (table.Columns.Contains("July")) { table.Columns["July"].ColumnName = "July (%)"; }
                            if (table.Columns.Contains("August")) { table.Columns["August"].ColumnName = "August (%)"; }
                            if (table.Columns.Contains("September")) { table.Columns["September"].ColumnName = "September (%)"; }
                            if (table.Columns.Contains("October")) { table.Columns["October"].ColumnName = "October (%)"; }
                            if (table.Columns.Contains("November")) { table.Columns["November"].ColumnName = "November (%)"; }
                            if (table.Columns.Contains("December")) { table.Columns["December"].ColumnName = "December (%)"; }
                            if (table.Columns.Contains("Total")) { table.Columns["Total"].ColumnName = "Total (%)"; }
                            //Add a new worksheet to workbook with the Datatable name
                            for (int i = 1; i < table.Columns.Count + 1; i++)
                            {
                                worksheet.Cells[incre, i].Value = table.Columns[i - 1].ColumnName;
                            }

                            for (int j = 0; j < table.Rows.Count; j++)
                            {
                                for (int k = 0; k < table.Columns.Count; k++)
                                {
                                    worksheet.Cells[j + incre + 1, k + 1].Value = table.Rows[j].ItemArray[k].ToString();
                                }
                            }
                            incre = incre + table.Rows.Count + 2;
                        }
                        else
                        {
                            if (abc == "SegWisSecSaleAnaReport2")
                            {
                                if (table.Columns.Contains("Description"))
                                {
                                    table.Columns.Remove("Description");
                                }
                                table.Columns["Status"].SetOrdinal(15);
                            }
                            //Add a new worksheet to workbook with the Datatable name
                            for (int i = 1; i < table.Columns.Count + 1; i++)
                            {
                                worksheet.Cells[1, i].Value = table.Columns[i - 1].ColumnName;
                            }

                            for (int j = 0; j < table.Rows.Count; j++)
                            {
                                for (int k = 0; k < table.Columns.Count; k++)
                                {
                                    worksheet.Cells[j + 2, k + 1].Value = table.Rows[j].ItemArray[k].ToString();
                                }
                            }

                        }
                    }


                    xls.Save();
                }

                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename=" + fileInfo.Name);
                HttpContext.Current.Response.WriteFile(fileInfo.FullName);
                HttpContext.Current.Response.Flush();
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "script", "alert('No Data Found');", true);
            }
        }
        public static DataSet GetDataUsingSQL(string str)
        {
            SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand(str, Con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            return ds;
        }

        public string DownloadToExcelDataset(DataSet ds, string FileName)
        {
            string Res = "";
            FileName = FileName.Replace(" ", "_");
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    GetCreateExcel(ds, FileName + "_" + DateTime.Now, FileName);
                }
                else { Res = "No Data Found"; }
            }
            catch
            {
                Res = "Error Occured";
            }
            return Res;
        }
    }
}
