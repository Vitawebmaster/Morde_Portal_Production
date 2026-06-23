using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OfficeOpenXml;
using System.IO;
using CEMS.Test.ExtensionMethod;
using CEMS.DTO.Invoice;
using CEMS.DataAccess;
using System.Data;
using System.Configuration;
using CEMS.WebView.ExtensionMethod;
using CEMS.DTO.SalesOrderUpload;
using CEMS.DTO.AccountStatement;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;


namespace CEMS.WebView
{
    public partial class QuickSaleDownload : System.Web.UI.Page
    {
        int dealerid;
        protected void Page_Load(object sender, EventArgs e)

        {
            dealerid = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString());
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Quick Sale Download and Upload";
        }


        protected void btnDownloadTemplate_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            DataSet ds = new DataSet();
            string sp_name = "Proc_MFPLQuickSaleDownloadExcel";
            SqlParameter[] Param = new SqlParameter[3];
            Param[0] = new SqlParameter("@FromDate", txtFromDate.Text);
            Param[1] = new SqlParameter("@ToDate", txtToDate.Text);
            Param[2] = new SqlParameter("@dealerid", dealerid);
            ds = DBConnection.ExecuteDataSetSPDB(sp_name, Param);
            dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                string SONumber, SOItemID;
                Session["UpdateTable"] = dt;

                DataTable dtExcel = (DataTable)Session["UpdateTable"];
                for (int i = 0; i < dtExcel.Rows.Count; i++)
                {
                    SONumber = dtExcel.Rows[i]["SalesOrderNo"].ToString();
                    SOItemID = dtExcel.Rows[i]["Item ID"].ToString();
                    SqlParameter[] sp = new SqlParameter[3];
                    sp[0] = new SqlParameter("@SoNumber", SONumber);
                    sp[1] = new SqlParameter("@ItemId", SOItemID);
                    sp[2] = new SqlParameter("@ExcelDownloadStatus", "20");
                    DataSet ds1 = DBConnection.ExecuteDataSetSPDB("Proc_UpdateSOExcelStatus", sp);
                }

                if (Common.IsValidDataSet(ds))
                {
                    // DisplayMeassges("Record Downloaded Successfully", "SuccessMessage");
                    DownloadToExcel(ds, "Quick Sale" + DateTime.Now);
                }

                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('No data found');", true);
                }

            }

            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('Record is Already Downloaded);", true);
            }

        }


        static String ISO_Date()
        {
            return DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff");
        }

        private void DownloadToExcel(DataSet ds, string Worksheet)
        {
            if (Common.IsValidDataSet(ds))
            {
                var fileInfo = new FileInfo(Path.GetTempPath() + "\\" + "QuickSaleDownload" + "_" + ISO_Date() + ".xlsx");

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

                    foreach (DataTable table in ds.Tables)
                    {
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

                    xls.Save();
                }

                Response.Clear();
                Response.ContentType = "application/vnd.ms-excel";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + fileInfo.Name);
                Response.WriteFile(fileInfo.FullName);
                Response.Flush();

                if (fileInfo.Exists)
                    fileInfo.Delete();

            }
            else
            {
                // ClientScript.RegisterStartupScript(this.GetType(), "script", "alert('No Data Found');", true);
            }
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            DataSet ds = new DataSet();
            string sp_name = "Proc_MFPLSaleOrderBillDownloadExcel";
            SqlParameter[] Param = new SqlParameter[3];
            Param[0] = new SqlParameter("@FromDate", txtfromdate1.Text);
            Param[1] = new SqlParameter("@ToDate", txttodate1.Text);
            Param[2] = new SqlParameter("@dealerid", dealerid);
            ds = DBConnection.ExecuteDataSetSPDB(sp_name, Param);
            dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                string BillNumber, ItemId;
                Session["UpdateTable1"] = dt;

                DataTable dtExcel = (DataTable)Session["UpdateTable1"];
                for (int i = 0; i < dtExcel.Rows.Count; i++)
                {
                    BillNumber = dtExcel.Rows[i]["Bill Number"].ToString();
                    ItemId = dtExcel.Rows[i]["itemId"].ToString();
                    SqlParameter[] sp = new SqlParameter[3];
                    sp[0] = new SqlParameter("@BillNumber", BillNumber);
                    sp[1] = new SqlParameter("@Itemid", ItemId);
                    sp[2] = new SqlParameter("@ExcelDownloadStatus", "20");
                    DataSet ds1 = DBConnection.ExecuteDataSetSPDB("Proc_UpdateSObillsExcelStatus", sp);
                }

                if (Common.IsValidDataSet(ds))
                {
                    DownloadToExcel1(ds, "Billing Download" + DateTime.Now);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('No data found');", true);
                }
            }

            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('Record already downloaded');", true);
            }

        }


        static String ISO_Date1()
        {
            return DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff");
        }

        private void DownloadToExcel1(DataSet ds, string Worksheet)
        {
            if (Common.IsValidDataSet(ds))
            {
                var fileInfo1 = new FileInfo(Path.GetTempPath() + "\\" + "'BillingsDownload" + "_" + ISO_Date1() + ".xlsx");

                using (var xls = new ExcelPackage(fileInfo1))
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

                    foreach (DataTable table in ds.Tables)
                    {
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

                    xls.Save();
                }

                Response.Clear();
                Response.ContentType = "application/vnd.ms-excel";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + fileInfo1.Name);
                Response.WriteFile(fileInfo1.FullName);
                Response.Flush();
                if (fileInfo1.Exists)
                    fileInfo1.Delete();
            }
            else
            {
                //ClientScript.RegisterStartupScript(this.GetType(), "script", "alert('No Data Found');", true);
            }
        }

        //private void DisplayMeassges(string Message, String Messagetype)
        //{
        //    //construct the message
        //    if (Messagetype == "SuccessMessage")
        //    {
        //        ConstructSuccessMessage(Message);
        //    }
        //    else
        //    {
        //        ConstructFailiureMessage(Message);
        //    }


        //    Mp1.Show();
        //}


        //private void ConstructSuccessMessage(string Message)
        //{

        //    var strMessage = new System.Text.StringBuilder();

        //    strMessage.Append("<div>");
        //    strMessage.Append("<strong>");
        //    strMessage.Append(Message);
        //    strMessage.Append("</strong>");
        //    strMessage.Append("</div>");

        //    lblSuccessMessage.Text = strMessage.ToString();
        //    panelSuccess.Visible = true;

        //}

        //private void ConstructFailiureMessage(string Message)
        //{

        //    var strMessage = new System.Text.StringBuilder();

        //    strMessage.Append("<div>");
        //    strMessage.Append("<strong>");
        //    strMessage.Append(Message);
        //    strMessage.Append("</strong>");
        //    strMessage.Append("</div>");

        //    lblFailureMessage.Text = strMessage.ToString();
        //    panelFailiure.Visible = true;


        //}

        //protected void btnok_Click(object sender, EventArgs e)
        //{

        //}
    }
}