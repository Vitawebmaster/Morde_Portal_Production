using OfficeOpenXml;
using System;
using System.IO;
using CEMS.Test.ExtensionMethod;
using CEMS.DTO.Invoice;
using CEMS.DataAccess;
using System.Data;
using System.Configuration;
using CEMS.WebView.ExtensionMethod;
using System.Collections.Generic;
using CEMS.DTO.SalesOrderUpload;
using CEMS.DTO.AccountStatement;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;



namespace CEMS.WebView
{
    public partial class UploadDownload : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                hfUserID.Value = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                txtNameOfInvoice.Text = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                txtNameOfSO.Text = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                txtNameOfAccount.Text = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Upload Download";
            }
        }





        // Code for InvoiceUpload

        protected void btnInvoiceSubmit_Click1(object sender, EventArgs e)
        {
          
            if (FileUploadInvoice.HasFile)

            {
                if (Path.GetExtension(FileUploadInvoice.FileName) == ".xlsx" || Path.GetExtension(FileUploadInvoice.FileName) == ".xls")
                {
                    if (Path.GetExtension(FileUploadInvoice.FileName) == ".xlsx")
                    {
                        string Extension = Path.GetExtension(FileUploadInvoice.FileName);
                        string FileName = FileUploadInvoice.FileName;
                        ExcelPackage package = new ExcelPackage(FileUploadInvoice.FileContent);
                        DataTable dt = package.ToDataTable();
                        gvForInvoice.DataSource = dt;
                        gvForInvoice.DataBind();

                        if (dt != null)
                        {
                            SaveExcelData(ExcelPackageExtensions.ValidateAndGenerateListFromDataTable(dt), FileName);

                            DisplayMeassges("Record Uploaded Successfully", "SuccessMessage");
                            // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Uploaded Successfully!!!')", true);
                        }

                        else
                        {
                            DisplayMeassges("Oops some error occured", "FailuerMessage");
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                        }
                    }

                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select the XLSX format file!!!')", true);
                    }

                }
            }

            upInvoiceUpload.Update();

        }


        private void SaveExcelData(InvoiceDto invoice, string FileName)
        {
            try
            {
                var service = new InvoiceUploadDataAccess();
                service.SaveInvoice(invoice, CookieInformationExtesionMethod.GetCookieInfo().UserId, FileName);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        protected void btnInvoiceClear_Click(object sender, EventArgs e)
        {
            gvForInvoice.DataSource = null;
            gvForInvoice.DataBind();
        }

        
        //Code for SoUpload

        protected void btnSoSubmit_Click(object sender, EventArgs e)
        {
            if (FileUploadSO.HasFile)
            {
                if (Path.GetExtension(FileUploadSO.FileName).ToLower() == ".xlsx" || Path.GetExtension(FileUploadSO.FileName).ToLower() == ".xls")
                {
                    if (Path.GetExtension(FileUploadSO.FileName).ToLower() == ".xlsx")
                    {
                        string Extension = Path.GetExtension(FileUploadSO.FileName);
                        string FileName = FileUploadSO.FileName;

                        ExcelPackage package = new ExcelPackage(FileUploadSO.FileContent);
                        DataTable dt = package.ToDataTable();
                        gvForSoUpload.DataSource = dt;
                        gvForSoUpload.DataBind();
                        if (dt != null)
                        {
                            UpdatePOData(ExcelPackageExtensions.ValidateAndUpFromDataTable(dt), FileName);
                            // upSoUpload.Update();
                            DisplayMeassges("Record Uploaded Successfully", "SuccessMessage");
                           // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Uploaded Successfully!!!')", true);
                        }

                        else
                        {
                            DisplayMeassges("Oops some error occured", "FailuerMessage");
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                        }
                    }

                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select the XLSX format file!!!')", true);
                    }
                   

                }
            }
            upSoUpload.Update();
        }


        private void UpdatePOData(List<SODatadto> listOfClosedAccountStatement, string filename)
        {
            try
            {
                var service = new SOUploadingDataAccess();
                service.UpdateData(listOfClosedAccountStatement, CookieInformationExtesionMethod.GetCookieInfo().UserId, filename);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        protected void btnSoClear_Click(object sender, EventArgs e)
        {
            gvForSoUpload.DataSource = null;
            gvForSoUpload.DataBind();
        }

        
        // Code for AccountStatementUpload

        protected void btnASSubmit_Click(object sender, EventArgs e)
        {
            if (FileUploadAccountStatement.HasFile)
            {
                if (Path.GetExtension(FileUploadAccountStatement.FileName).ToLower() == ".xlsx" || Path.GetExtension(FileUploadAccountStatement.FileName).ToLower() == ".xls")
                {

                    if (Path.GetExtension(FileUploadAccountStatement.FileName).ToLower() == ".xlsx")
                    {
                        string Extension = Path.GetExtension(FileUploadAccountStatement.FileName);
                        string FileName = FileUploadAccountStatement.FileName;

                        ExcelPackage package = new ExcelPackage(FileUploadAccountStatement.FileContent);
                        DataTable dt = package.ToDataTable();
                        gvAS.DataSource = dt;
                        gvAS.DataBind();



                        if (dt != null)
                        {

                            if (ddlAS.SelectedValue == "2")
                            {
                                SaveExcelCloseData(ExcelPackageExtensions.ValidateAndGenerateCloseAccountListFromDataTable(dt), FileName);
                            }

                            if (ddlAS.SelectedValue == "3")
                            {
                                SaveExcelOpenData(ExcelPackageExtensions.ValidateAndGenerateOpenAccountListFromDataTable(dt), FileName);
                            }

                            DisplayMeassges("Record Uploaded Successfully", "SuccessMessage");

                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Uploaded Successfully!!!')", true);
                        }
                        else
                        {
                            DisplayMeassges("Oops some error occured", "FailuerMessage");
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                        }
                    }

                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select the XLSX format file!!!')", true);
                    }
                   
                }
            }
            upASUpload.Update();

        }


        private void SaveExcelCloseData(List<AccountStatementForCloseItemDTo> listOfClosedAccountStatement, string FileName)
        {
            try
            {
                var service = new AccountStatementDataAccess();
                var userID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
                service.SaveCloseAccountStatement(listOfClosedAccountStatement, Convert.ToInt32(userID), FileName);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        private void SaveExcelOpenData(List<AccountStatementForOpenItemDto> listOfOpenAccountStatement, string FileName)
        {
            try
            {
                var service = new AccountStatementDataAccess();
                var userID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
                service.SaveOpenAccountStatement(listOfOpenAccountStatement, Convert.ToInt32(userID), FileName);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        protected void btnASClear_Click(object sender, EventArgs e)
        {
            gvAS.DataSource = null;
            gvAS.DataBind();
            ddlAS.SelectedIndex = -1;
        }


        //Code for PO Download


        protected void btnDownloadTemplate_Click(object sender, EventArgs e)
        {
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
                string PONumber, POItemID,POID;
                Session["UpdateTable"] = dt;

                DataTable dtExcel = (DataTable)Session["UpdateTable"];
                for (int i = 0; i < dtExcel.Rows.Count; i++)
                {
                    PONumber = dtExcel.Rows[i]["PO No"].ToString();
                    POItemID = dtExcel.Rows[i]["Portal Item No"].ToString();
                    POID = dtExcel.Rows[i]["Portal ID"].ToString();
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

            upPoDownload.Update();
        }

        static String ISO_Date()
        {
            return DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff");
        }

        private void DownloadToExcel(DataSet ds, string Worksheet)
        {
            if (Common.IsValidDataSet(ds))
            {
                var fileInfo = new FileInfo(Path.GetTempPath() + "\\" + "PurchaseOrder" + "_" + ISO_Date() + ".xlsx");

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


        private void DisplayMeassges(string Message, String Messagetype)
        {
            //construct the message
            if (Messagetype == "SuccessMessage")
            {
                ConstructSuccessMessage(Message);
            }
            else
            {
                ConstructFailiureMessage(Message);
            }

          
            Mp1.Show();
        }


        private void ConstructSuccessMessage(string Message)
        {

            var strMessage = new System.Text.StringBuilder();

            strMessage.Append("<div>");
            strMessage.Append("<strong>");
            strMessage.Append(Message);
            strMessage.Append("</strong>");
            strMessage.Append("</div>");

            lblSuccessMessage.Text = strMessage.ToString();
            panelSuccess.Visible = true;

      }

        private void ConstructFailiureMessage(string Message)
        {

            var strMessage = new System.Text.StringBuilder();

            strMessage.Append("<div>");
            strMessage.Append("<strong>");
            strMessage.Append(Message);
            strMessage.Append("</strong>");
            strMessage.Append("</div>");

            lblFailureMessage.Text = strMessage.ToString();
            panelFailiure.Visible = true;
         

        }

        protected void btnok_Click(object sender, EventArgs e)
        {

        }
    }


}