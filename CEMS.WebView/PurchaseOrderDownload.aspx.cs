using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using OfficeOpenXml;
using CEMS.WebView.ExtensionMethod;

namespace CEMS.WebView
{
    public partial class PurchaseOrderDownload : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                //lblPagetitle.Text = "Download PO";
            }
        }

        protected void btnDownloadTemplate_Click(object sender, EventArgs e)
        {
            //var UserID = CookieInformationExtesionMethod.GetCookieInfo().UserId;
            //DataTable dt = new DataTable();
            //DataSet ds = new DataSet();
            //string sp_name = "Proc_MFPLPODownloadExcel";
            //SqlParameter[] Param = new SqlParameter[2];
            //Param[0] = new SqlParameter("@FromDate", txtFromDate.Text);
            //Param[1] = new SqlParameter("@ToDate", txtToDate.Text);
            //ds = DBConnection.ExecuteDataSetSPDB(sp_name, Param);
            //dt = ds.Tables[0];
            //if (dt.Rows.Count > 0)
            //{
            //    string filename = "Purchase Order.xls";
            //    System.IO.StringWriter tw = new System.IO.StringWriter();
            //    System.Web.UI.HtmlTextWriter hw = new System.Web.UI.HtmlTextWriter(tw);
            //    DataGrid dgGrid = new DataGrid();
            //    dgGrid.DataSource = dt;
            //    dgGrid.DataBind();
            //    string PONumber, POItemID;
            //    Session["UpdateTable"] = dt;

            //    DataTable dtExcel = (DataTable)Session["UpdateTable"];
            //    for (int i = 0; i < dtExcel.Rows.Count; i++)
            //    {
            //        PONumber = dtExcel.Rows[i]["PONumber"].ToString();
            //        POItemID = dtExcel.Rows[i]["POItemID"].ToString();
            //        SqlParameter[] sp = new SqlParameter[4];
            //        sp[0] = new SqlParameter("@PONumber", PONumber);
            //        sp[1] = new SqlParameter("@POItemID", POItemID);
            //        sp[2] = new SqlParameter("@ExcelDownloadStatus", "20");
            //        sp[3] = new SqlParameter("@UserID", UserID);
            //        DataSet ds1 = DBConnection.ExecuteDataSetSPDB("Proc_MFPLUpdatePOExcelStatus", sp);
            //    }

            //    //Get the HTML for the control.
            //    dgGrid.RenderControl(hw);
            //    //Write the HTML back to the browser.
            //    //Response.ContentType = application/vnd.ms-excel;
            //    Response.ContentType = "application/vnd.ms-excel";
            //    Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename + "");
            //    this.EnableViewState = false;
            //    Response.Write(tw.ToString());
            //    Response.End();


            //}


            var UserID = CookieInformationExtesionMethod.GetCookieInfo().UserId;
            DataTable dt = new DataTable();
            DataSet ds = new DataSet();
            string sp_name = "Proc_MFPLPODownloadExcel";
            SqlParameter[] Param = new SqlParameter[2];
            Param[0] = new SqlParameter("@FromDate", txtFromDate.Text);
            Param[1] = new SqlParameter("@ToDate", txtToDate.Text);
            ds = DBConnection.ExecuteDataSetSPDB(sp_name, Param);
            dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                string PONumber, POItemID;
                Session["UpdateTable"] = dt;

                DataTable dtExcel = (DataTable)Session["UpdateTable"];
                for (int i = 0; i < dtExcel.Rows.Count; i++)
                {
                    PONumber = dtExcel.Rows[i]["PO No"].ToString();
                    POItemID = dtExcel.Rows[i]["Portal Item No"].ToString();
                    SqlParameter[] sp = new SqlParameter[4];
                    sp[0] = new SqlParameter("@PONumber", PONumber);
                    sp[1] = new SqlParameter("@POItemID", POItemID);
                    sp[2] = new SqlParameter("@ExcelDownloadStatus", "20");
                    sp[3] = new SqlParameter("@UserID", UserID);
                    DataSet ds1 = DBConnection.ExecuteDataSetSPDB("Proc_MFPLUpdatePOExcelStatus", sp);
                }

                if (Common.IsValidDataSet(ds))
                {
                    DownloadToExcel(ds, "PurchaseOrder" + DateTime.Now);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('No data found');", true);
                }
            }
        }


        private void DownloadToExcel(DataSet ds, string Worksheet)
        {
            if (Common.IsValidDataSet(ds))
            {
                var fileInfo = new FileInfo(Path.GetTempPath() + "\\" + "PurchaseOrder" + (DateTime.Now.Date.Day) + "_" + (DateTime.Now.Date.Month) + "_" + (DateTime.Now.Date.Year) + ".xlsx");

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
                ClientScript.RegisterStartupScript(this.GetType(), "script", "alert('No Data Found');", true);
            }
        }


        private void UpdateExcelDownload()
        {

        }


    }
}