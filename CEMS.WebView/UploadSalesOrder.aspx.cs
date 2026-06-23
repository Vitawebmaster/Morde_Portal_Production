using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OfficeOpenXml;
using System.IO;
using CEMS.DataAccess;
using System.Data;
using System.Configuration;
using CEMS.WebView.ExtensionMethod;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;
using CEMS.Test.ExtensionMethod;
using CEMS.DTO.QuickSaleUpload;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class UploadSalesOrder : System.Web.UI.Page
    {
        int dealerid;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {

                hfDealerID.Value = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                hfDealerID.Value = dealerid.ToString();
                SetData();
            }
        }

        public void SetData()
        {
            BindDistributor();

        }
        protected void BindDistributor()
        {
            var service = new QuickSaleUploadDataAccess();
            DataSet ds1 = new DataSet();
            ds1 = service.FillDropdown();

            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlDistributor.DataSource = ds1.Tables[0];
                ddlDistributor.DataTextField = "DealerName";
                ddlDistributor.DataValueField = "DealerID";
                ddlDistributor.DataBind();
            }

        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (FileUpload.HasFile)

            {
                if (Path.GetExtension(FileUpload.FileName) == ".xlsx")
                {
                    if (Path.GetExtension(FileUpload.FileName) == ".xlsx")
                    {
                        DataTable dtValidCustomer = new DataTable();
                        DataTable dtInValidCustomer = new DataTable();
                        string Extension = Path.GetExtension(FileUpload.FileName);
                        string FileName = FileUpload.FileName;
                        ExcelPackage package = new ExcelPackage(FileUpload.FileContent);
                        DataTable dt = package.ToDataTable();

                        object[] Data = (object[])ValidateDataTable(dt);
                        int countr = 0;
                        dtValidCustomer = (DataTable)Data[0];
                        dtInValidCustomer = (DataTable)Data[1];
                        if (dtInValidCustomer.Rows.Count > 0)
                        {

                            countr++;
                            lblMessage.Text = "file is not uploaded due to One or mode customer does not exists in portal please correct the list and Upload agein";
                            //uscMsgBox1.AddMessage1("One or mode customer does not exists in portal please click OK to download the list", uscMsgBox.enmMessageType.Success, true, "");

                            gvInvalidCust.DataSource = dtInValidCustomer;
                            gvInvalidCust.DataBind();

                            lblMessage.Visible = true;
                            if (lblMessage.Visible == true)
                            {
                                DownloadToExcel(dtInValidCustomer, "Invalid Customer" + DateTime.Now);
                            }
                            Response.Redirect("UploadSalesOrder.aspx");
                        }

                        else if (dtValidCustomer.Rows.Count > 0)
                        {
                            countr = -1;

                            gvQuickSaleUpload.DataSource = dtValidCustomer;
                            gvQuickSaleUpload.DataBind();
                            UploadExcelData(ExcelPackageExtensions.ValidateAndUploadfromDt(dtValidCustomer), FileName);
                            uscMsgBox1.AddMessage1("Data Uploaded Sucessfully", uscMsgBox.enmMessageType.Success, true, "");
                        }

                        if (countr > 0)
                        {
                            uscMsgBox1.AddMessage1("One or mode customer does not exists in portal please correct the list", uscMsgBox.enmMessageType.Success, true, "");
                        }
                        //else
                        //    if (countr == -1)
                        //{
                        //    uscMsgBox1.AddMessage1("Data Uploaded Sucessfully", uscMsgBox.enmMessageType.Success, true, "");

                        //}
                        //else
                        //{
                        //    uscMsgBox1.AddMessage1("Error Occured", uscMsgBox.enmMessageType.Success, true, "");

                        //}
                    }
                }
            }

        }

        static String ISO_Date()
        {
            return DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff");
        }

        private void DownloadToExcel(DataTable dtInValidCustomer, string Worksheet)
        {

            if (dtInValidCustomer != null && dtInValidCustomer.Rows.Count > 0)
            {
                var fileInfo = new FileInfo(Path.GetTempPath() + "\\" + "Invalid Customer" + "_" + ISO_Date() + ".xlsx");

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


                    //Add a new worksheet to workbook with the Datatable name
                    for (int i = 1; i < dtInValidCustomer.Columns.Count + 1; i++)
                    {
                        worksheet.Cells[1, i].Value = dtInValidCustomer.Columns[i - 1].ColumnName;
                    }

                    for (int j = 0; j < dtInValidCustomer.Rows.Count; j++)
                    {
                        for (int k = 0; k < dtInValidCustomer.Columns.Count; k++)
                        {
                            worksheet.Cells[j + 2, k + 1].Value = dtInValidCustomer.Rows[j].ItemArray[k].ToString();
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

        //public void MessageAnswered1(object sender, uscMsgBox.MsgBoxEventArgs e)
        //{
        //    if (e.Answer == uscMsgBox.enmAnswer.OK)
        //    {


        //    }

        //}
        private object[] ValidateDataTable(DataTable dt)
        {

            object[] data = new object[2];
            DataTable csvData2 = new DataTable();
            DataTable csvData1 = new DataTable();
            /////Valid CustomerData Table//////////////////////////////
            csvData2.Columns.Add("Invoice #");
            csvData2.Columns.Add("CustomerName");
            csvData2.Columns.Add("Ship To Customer");
            csvData2.Columns.Add("OrderType");
            csvData2.Columns.Add("customer Po number");
            csvData2.Columns.Add("Po date");
            csvData2.Columns.Add("Delivery Date");
            csvData2.Columns.Add("So date");
            csvData2.Columns.Add("SAP Code");
            csvData2.Columns.Add("Product Description");
            csvData2.Columns.Add("quantity");
            csvData2.Columns.Add("UOM");
            csvData2.Columns.Add("Basic Sales price");
            csvData2.Columns.Add("MFPL Discount amount");
            csvData2.Columns.Add("Dealer Discount Amount");
            csvData2.Columns.Add("CGST%");
            csvData2.Columns.Add("SGST%");
            csvData2.Columns.Add("IGST%");

            ////////Invalid Customer table/////////////

            csvData1.Columns.Add("Invoice #");
            csvData1.Columns.Add("CustomerName");
            csvData1.Columns.Add("Ship To Customer");
            csvData1.Columns.Add("OrderType");
            csvData1.Columns.Add("customer Po number");
            csvData1.Columns.Add("Po date");
            csvData1.Columns.Add("Delivery Date");
            csvData1.Columns.Add("So date");
            csvData1.Columns.Add("SAP Code");
            csvData1.Columns.Add("Product Description");
            csvData1.Columns.Add("quantity");
            csvData1.Columns.Add("UOM");
            csvData1.Columns.Add("Basic Sales price");
            csvData1.Columns.Add("MFPL Discount amount");
            csvData1.Columns.Add("Dealer Discount Amount");
            csvData1.Columns.Add("CGST%");
            csvData1.Columns.Add("SGST%");
            csvData1.Columns.Add("IGST%");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                bool IsValidCustomer = false;

                IsValidCustomer = CheckCustomer(dt.Rows[i]["CustomerName"].ToString());
                if (IsValidCustomer)
                {
                    DataRow dr = csvData2.NewRow();
                    dr["Invoice #"] = dt.Rows[i]["Invoice #"].ToString();
                    dr["CustomerName"] = dt.Rows[i]["CustomerName"].ToString();
                    dr["Ship To Customer"] = dt.Rows[i]["Ship To Customer"].ToString();
                    dr["OrderType"] = dt.Rows[i]["OrderType"].ToString();
                    dr["customer Po number"] = dt.Rows[i]["customer Po number"].ToString();
                    dr["Po date"] = dt.Rows[i]["Po date"].ToString();
                    dr["Delivery Date"] = dt.Rows[i]["Delivery Date"].ToString();
                    dr["So date"] = dt.Rows[i]["So date"].ToString();
                    dr["SAP Code"] = dt.Rows[i]["SAP Code"].ToString();
                    dr["Product Description"] = dt.Rows[i]["Product Description"].ToString();
                    dr["quantity"] = dt.Rows[i]["quantity"].ToString();
                    dr["UOM"] = dt.Rows[i]["UOM"].ToString();
                    dr["Basic Sales price"] = dt.Rows[i]["Basic Sales price"].ToString();
                    dr["MFPL Discount amount"] = dt.Rows[i]["MFPL Discount amount"].ToString();
                    dr["Dealer Discount Amount"] = dt.Rows[i]["Dealer Discount Amount"].ToString();
                    dr["CGST%"] = dt.Rows[i]["CGST%"].ToString();
                    dr["SGST%"] = dt.Rows[i]["SGST%"].ToString();
                    dr["IGST%"] = dt.Rows[i]["IGST%"].ToString();

                    csvData2.Rows.Add(dr);

                }
                else
                {
                    if (dt.Rows[i]["CustomerName"].ToString() != "")
                    {
                        DataRow dr = csvData1.NewRow();
                        dr["Invoice #"] = dt.Rows[i]["Invoice #"].ToString();
                        dr["CustomerName"] = dt.Rows[i]["CustomerName"].ToString();
                        dr["Ship To Customer"] = dt.Rows[i]["Ship To Customer"].ToString();
                        dr["OrderType"] = dt.Rows[i]["OrderType"].ToString();
                        dr["customer Po number"] = dt.Rows[i]["customer Po number"].ToString();
                        dr["Po date"] = dt.Rows[i]["Po date"].ToString();
                        dr["Delivery Date"] = dt.Rows[i]["Delivery Date"].ToString();
                        dr["So date"] = dt.Rows[i]["So date"].ToString();
                        dr["SAP Code"] = dt.Rows[i]["SAP Code"].ToString();
                        dr["Product Description"] = dt.Rows[i]["Product Description"].ToString();
                        dr["quantity"] = dt.Rows[i]["quantity"].ToString();
                        dr["UOM"] = dt.Rows[i]["UOM"].ToString();
                        dr["Basic Sales price"] = dt.Rows[i]["Basic Sales price"].ToString();
                        dr["MFPL Discount amount"] = dt.Rows[i]["MFPL Discount amount"].ToString();
                        dr["Dealer Discount Amount"] = dt.Rows[i]["Dealer Discount Amount"].ToString();
                        dr["CGST%"] = dt.Rows[i]["CGST%"].ToString();
                        dr["SGST%"] = dt.Rows[i]["SGST%"].ToString();
                        dr["IGST%"] = dt.Rows[i]["IGST%"].ToString();

                        csvData1.Rows.Add(dr);
                    }
                }

            }

            data[0] = csvData2;
            data[1] = csvData1;
            return data;
        }

        private bool CheckCustomer(string CustomerName)
        {
            bool result = false;
            DataSet ds = new DataSet();
            if (CustomerName != "")
            {
                string CommandString = "Select * from CustomerMaster where CustomerName='" + CustomerName + "' and DealerID=" + ddlDistributor.SelectedValue;
                try
                {
                    ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
                }
                catch
                {
                }

                if (Common.IsValidDataSet(ds))
                {
                    result = true;
                }
                else
                {
                    result = false;
                }
            }
            return result;
        }

        private void UploadExcelData(Quickdto quicksale, string FileName)
        {
            try
            {
                var service = new QuickSaleUploadDataAccess();
                service.SaveUploadedData(quicksale, Convert.ToInt32(ddlDistributor.SelectedValue), CookieInformationExtesionMethod.GetCookieInfo().UserId, FileName, ddlWarehouse.SelectedValue);

            }
            catch (Exception ex)
            {

                throw ex;

            }
        }

        protected void ddlDistributor_SelectedIndexChanged(object sender, EventArgs e)
        {
            var service = new QuickSaleUploadDataAccess();
            int dealerID = 0;
            if (ddlDistributor.SelectedIndex > 1)
            {
                dealerID = Convert.ToInt32(ddlDistributor.SelectedValue);
                DataSet ds = service.GetWareHouseForDealer(dealerID);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    ddlWarehouse.DataSource = ds.Tables[0];
                    ddlWarehouse.DataTextField = "WHName";
                    ddlWarehouse.DataValueField = "WHID";
                    ddlWarehouse.DataBind();
                    if (ds.Tables[0].Rows.Count == 1)
                    {
                        ddlWarehouse.SelectedIndex = 1;
                    }
                    lblWareHouse.Visible = true;
                    ddlWarehouse.Visible = true;
                }
                else
                {
                    lblWareHouse.Visible = false;
                    ddlWarehouse.Visible = false;
                }

            }
        }
    }
}