using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CEMS.Utility.DataAccessUtility;
using CEMS.Presenter.Resolver;
using CEMS.IPresenter;
using CEMS.DTO;
using System.Configuration;
using CEMS.DataAccess;
using System.Data.SqlClient;
using System.IO;
using System.Collections;
using OfficeOpenXml;
using CEMS.WebView.ExtensionMethod;
using System.Threading;
using System.Globalization;
//using NPOI.XSSF.UserModel;
//using NPOI.SS.UserModel;
//using NPOI.HSSF.UserModel;
using CEMS.Test.ExtensionMethod;
using CEMS.DTO.BasicsalePriceExcel;
using DataAccess;

namespace CEMS.WebView
{
    public partial class test1 : System.Web.UI.Page
    {

        IBasicSalesPricePresenter basicSalesPricePresenter = (new Resolver()).ResolverBasicSalesPricePresenter();
        BasicSalesPriceDTO basicSalesPriceDTO = new BasicSalesPriceDTO();
        BasicSalesPriceDataAccess basicSalesPriceDataAccess = new BasicSalesPriceDataAccess();
        int c = 0;
        int count = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SetData();
                FillData();
            }
        }
        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Basic Price";
        }
        private void FillData()
        {
            DataSet ds = basicSalesPricePresenter.BasicSalesPriceDetails();
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvBasicSalesPrice.DataSource = ds;
                gvBasicSalesPrice.DataBind();
                gvBasicSalesPrice.UseAccessibleHeader = true;
                gvBasicSalesPrice.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvBasicSalesPrice.DataSource = null;
                gvBasicSalesPrice.DataBind();
            }
        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("BasicSalesPrice.aspx?id=0");
        }
        protected void gvProduct_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();
            switch (e.CommandName)
            {
                case "View":
                    commandArgs = e.CommandArgument.ToString();
                    Response.Redirect("BasicPriceMaster.aspx?id=" + commandArgs + "&CommandType=View");
                    break;
            }
        }
        protected void gvBasicSalesPrice_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {

                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("BasicSalesPrice.aspx?id=" + commandArgs1 + commandArgs);
                    break;

            }

        }
        protected void gv_RowDataBound(object sender, GridViewRowEventArgs e)
        {


            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink lnk = (HyperLink)e.Row.FindControl("lnkEdit");
                    Label lblProductId = (Label)e.Row.FindControl("lblID");

                    lnk.NavigateUrl = "BasicSalesPrice.aspx?id=" + lblProductId.Text;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void btnActivate_Click(object sender, EventArgs e)
        {
            //hfchkEdit.Value = "0";
            CheckBox chkbox = new CheckBox();
            int Rows = gvBasicSalesPrice.Rows.Count;
            string BasicSalesId = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvBasicSalesPrice.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvBasicSalesPrice.Rows[i].FindControl("lblID");
                    BasicSalesId += lblID.Text + ",";

                }
            }

            if (BasicSalesId != "")
            {
                BasicSalesId = BasicSalesId.Remove(BasicSalesId.Length - 1, 1);
                basicSalesPriceDTO.ID = BasicSalesId;
                basicSalesPriceDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = basicSalesPricePresenter.ActivateDeactivate(basicSalesPriceDTO);//TransportID, false
                if (flag == true)
                {
                    //  ClearData();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                   

                }
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }
            FillData();

        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            // hfchkEdit.Value = "0";
            CheckBox chkbox = new CheckBox();
            int Rows = gvBasicSalesPrice.Rows.Count;
            string BasicSaleId = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvBasicSalesPrice.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvBasicSalesPrice.Rows[i].FindControl("lblID");
                    BasicSaleId += lblID.Text + ",";

                }
            }

            if (BasicSaleId != "")
            {
                BasicSaleId = BasicSaleId.Remove(BasicSaleId.Length - 1, 1);
                basicSalesPriceDTO.ID = BasicSaleId;
                basicSalesPriceDTO.status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = basicSalesPricePresenter.ActivateDeactivate(basicSalesPriceDTO);//TransportID, false
                if (flag == true)
                {
                    //  ClearData();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                   

                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }
            FillData();

        }


        //protected void gvCustomer_RowCommand(object sender, GridViewCommandEventArgs e)
        //{

        //    GridView grid = sender as GridView;
        //    string commandArgs = e.CommandArgument.ToString();

        //    switch (e.CommandName)
        //    {

        //        case "Edit":
        //            string commandArgs1 = e.CommandArgument.ToString();
        //            Response.Redirect("BasicSalesPrice.aspx?id=" + commandArgs1);
        //            break;

        //    }


        //}



        protected void gvBasicSalesPrice_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            SaveCheckedValues();
            gvBasicSalesPrice.PageIndex = e.NewPageIndex;
            FillData();
            PopulateCheckedValues();
        }



        protected void btnExport_Click(object sender, EventArgs e)
        {

            {
                ExportFunction("attachment;filename= BasicSalesPrice" + "_" + ISO_Date() + ".xlsx", "application /vnd.ms-excel");
            }
        }

        static String ISO_Date()
        {
            return DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff");
        }

        private void ExportFunction(string header, string contentType)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            BasicSalesPriceDataAccess BSPDA = new BasicSalesPriceDataAccess();
            //SaveCheckedValues();
            //Response.Clear();
            //Response.Buffer = true;
            //Response.AddHeader("content-disposition", header);
            //Response.Charset = "";
            //Response.ContentType = contentType;
            //StringWriter sw = new StringWriter();
            //HtmlTextWriter hw = new HtmlTextWriter(sw);
            //gvBasicSalesPrice.AllowPaging = false;
            //FillData();
            //gvBasicSalesPrice.HeaderRow.Style.Add("background-color", "#FFFFFF");
            //gvBasicSalesPrice.HeaderRow.Cells[0].Visible = false;
            //for (int i = 0; i < gvBasicSalesPrice.HeaderRow.Cells.Count; i++)
            //{
            //    gvBasicSalesPrice.HeaderRow.Cells[i].Style.Add("background-color", "#df5015");
            //    gvBasicSalesPrice.HeaderRow.Cells[i].Style.Add("color", "#FFFFFF");
            //}
            //if (ViewState["CHECKED_ITEMS"] != null)
            //{
            //    ArrayList CheckBoxArray = (ArrayList)ViewState["CHECKED_ITEMS"];
            //    int rowIdx = 0;
            //    for (int i = 0; i < gvBasicSalesPrice.Rows.Count; i++)
            //    {
            //        GridViewRow row = gvBasicSalesPrice.Rows[i];
            //        row.Visible = false;
            //        int index = (int)gvBasicSalesPrice.DataKeys[row.RowIndex].Value;
            //        if (CheckBoxArray.Contains(index))
            //        {
            //            Label itemNo = (Label)gvBasicSalesPrice.Rows[index - 1].FindControl("lblItemNo");
            //            string ItemNo = itemNo.Text;
           // int Update = BSPDA.UpdatePriceChangeStatus(ItemNo, UID);
            //            row.Visible = true;
            //            row.Cells[0].Visible = false;

            //        }

            //    }

            //}
            //string style = @"<style> TD { mso-number-format:\@; } </style> ";
            //Response.Write(style);
            //gvBasicSalesPrice.RenderControl(hw);
            //Response.Output.Write(sw.ToString());
            //Response.Flush();
            //Response.End();

            CheckBox chkbox = new CheckBox();
            int Rows = gvBasicSalesPrice.Rows.Count;
            string IDs = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvBasicSalesPrice.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    Label lblItemId = (Label)gvBasicSalesPrice.Rows[i].FindControl("lblItemID");
                    lblID = (Label)gvBasicSalesPrice.Rows[i].FindControl("lblID");
                    int Update = BSPDA.UpdatePriceChangeStatus(lblItemId.Text, UID);
                    IDs += lblID.Text + ",";
                }
            }
            if (IDs != "")
            {
                IDs = IDs.Remove(IDs.Length - 1, 1);
                basicSalesPriceDTO.ID = IDs;
                DataSet ds = BSPDA.getSelectedBasicSalesPrice(basicSalesPriceDTO.ID);
                if (Common.IsValidDataSet(ds))
                {
                    DownloadToExcel(ds, "BasicPrice" + DateTime.Now);
                }
            }
        }

        private void DownloadToExcel(DataSet ds, string Worksheet)
        {
            if (Common.IsValidDataSet(ds))
            {
                var fileInfo = new FileInfo(Path.GetTempPath() + "\\" + "BasicSalesPrice" + "_" + ISO_Date() + ".xlsx");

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


        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
               server control at run time. */
        }

        private void PopulateCheckedValues()
        {
            ArrayList userdetails = (ArrayList)ViewState["CHECKED_ITEMS"];
            if (userdetails != null && userdetails.Count > 0)
            {
                foreach (GridViewRow gvrow in gvBasicSalesPrice.Rows)
                {
                    int index = (int)gvBasicSalesPrice.DataKeys[gvrow.RowIndex].Value;
                    if (userdetails.Contains(index))
                    {
                        CheckBox myCheckBox = (CheckBox)gvrow.FindControl("chboxGrid");
                        myCheckBox.Checked = true;
                    }
                }
            }
        }
        private void SaveCheckedValues()
        {
            ArrayList userdetails = new ArrayList();
            // int index = 1;
            foreach (GridViewRow gvrow in gvBasicSalesPrice.Rows)
            {
                int index = 0;
                index = (int)gvBasicSalesPrice.DataKeys[gvrow.RowIndex].Value;
                bool result = ((CheckBox)gvrow.FindControl("chboxGrid")).Checked;
                // Check in the Session
                if (ViewState["CHECKED_ITEMS"] != null)
                    userdetails = (ArrayList)ViewState["CHECKED_ITEMS"];
                if (result)
                {
                    //  chboxGrid
                    if (!userdetails.Contains(index))
                        userdetails.Add(index);
                }
                else
                    userdetails.Remove(index);
            }
            if (userdetails != null && userdetails.Count > 0)
                ViewState["CHECKED_ITEMS"] = userdetails;
        }

        //Export Code
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (FileUpload.HasFile.ToString() != " ")
            {
                DataTable dt;
                if (FileUpload.HasFile)
                {
                    //if (Path.GetExtension(FileUploadSO.FileName).ToLower() == ".xlsx" || Path.GetExtension(FileUploadSO.FileName).ToLower() == ".xls")
                    //{

                    string Extension = Path.GetExtension(FileUpload.FileName);
                    string FileName = FileUpload.FileName;
                    string FolderPath = ConfigurationManager.AppSettings["FolderPath"].ToString();
                    string FilePath = Server.MapPath(FolderPath + FileName);
                    FileUpload.SaveAs(FilePath);
                    //    /* string FileName = FileUploadSO.FileName;*/
                    if (Path.GetExtension(FileUpload.FileName).ToLower() == ".xlsx")
                    {
                        if (Path.GetExtension(FileUpload.FileName).ToLower() == ".xls")
                        {
                            ExcelPackage package = new ExcelPackage(FileUpload.FileContent);
                            dt = package.ToDataTable();
                            //dt = ExcelToDataTable(FilePath);
                        }
                        else
                        {
                            ExcelPackage package = new ExcelPackage(FileUpload.FileContent);
                            dt = package.ToDataTable();

                            DataTable dt1 = new DataTable();
                            dt1.Columns.Add("ID", typeof(Int32));
                            dt1.Columns.Add("Material", typeof(string));
                            dt1.Columns.Add("Price Group", typeof(string));
                            dt1.Columns.Add("State", typeof(string));
                            dt1.Columns.Add("City", typeof(string));
                            dt1.Columns.Add("Basic Sales Price", typeof(string));
                            dt1.Columns.Add("Base UOM", typeof(string));
                            dt1.Columns.Add("Currency", typeof(string));
                            dt1.Columns.Add("Start Date", typeof(string));
                            dt1.Columns.Add("End Date", typeof(string));
                            dt1.Columns.Add("Status", typeof(string));
                            dt1.Columns.Add("Previous Basic Sale Price", typeof(string));
                            dt1.Columns.Add("P_Start Date", typeof(string));
                            dt1.Columns.Add("P_End Date", typeof(string));

                            //ds.FillData(dt1);


                            for (int i = 0; i <= dt.Rows.Count - 1; i++)
                            {
                                DateTime a = Convert.ToDateTime(dt.Rows[i]["Start Date"]);
                                DateTime b = Convert.ToDateTime(dt.Rows[i]["End Date"]);
                                if (a >= b)
                                {
                                    //c++;
                                    lblMsg.ForeColor = System.Drawing.Color.Red;
                                    lblMsg.Text = "Please Enter Start date is Less than End Date";
                                }

                                else
                                {
                                    c++;

                                }
                            }


                            if (dt.Columns.Count == dt1.Columns.Count)
                            {
                                for (int i = 0; i < dt.Columns.Count; i++)
                                {
                                    if (dt.Columns[i].ColumnName == dt1.Columns[i].ColumnName)
                                    {
                                        count++;
                                    }
                                    else
                                    {
                                        lblMsg.ForeColor = System.Drawing.Color.Red;
                                        lblMsg.Text = "Mismatch Of Excel Column Header";
                                    }
                                }
                            }
                            else
                            {
                                lblMsg.ForeColor = System.Drawing.Color.Red;
                                lblMsg.Text = "Missing of Column Count";
                            }
                        }
                        if ((c == dt.Rows.Count) && (count == dt.Columns.Count))
                        {

                            //ExcelPackage package = new ExcelPackage(FileUploadSO.FileContent);
                            //DataTable dt = package.ToDataTable();
                            GridView1.DataSource = dt;
                            GridView1.DataBind();

                            Uploaddata(ExcelPackageExtensions.ValidateUpFromDataTable2(dt), FileName);
                            //}
                        }
                    }
                    else
                    {

                        lblMsg.ForeColor = System.Drawing.Color.Red;
                        lblMsg.Text = "Please Select XLSX File..";
                    }
                }
                else
                {

                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    lblMsg.Text = "Please Select XLSX File..";
                }

            }

            else
            {
                lblMsg.Text = "Please Choose XLSX File..";
            }
        }


        //public static DataTable ExcelToDataTable(string filePath)
        //{
        //    DataTable dt = new DataTable();

        //    HSSFWorkbook hssfworkbook;
        //    using (FileStream file = new FileStream(filePath, FileMode.Open, FileAccess.Read))
        //    {
        //        hssfworkbook = new HSSFWorkbook(file);
        //    }
        //    ISheet sheet = hssfworkbook.GetSheetAt(0);
        //    System.Collections.IEnumerator rows = sheet.GetRowEnumerator();

        //    IRow headerRow = sheet.GetRow(0);
        //    int cellCount = headerRow.LastCellNum;

        //    for (int j = 0; j < cellCount; j++)
        //    {
        //        ICell cell = headerRow.GetCell(j);
        //        dt.Columns.Add(cell.ToString());
        //    }

        //    for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
        //    {
        //        IRow row = sheet.GetRow(i);
        //        DataRow dataRow = dt.NewRow();
        //        if (row == null)
        //        {
        //            break;
        //        }
        //        for (int j = row.FirstCellNum; j < cellCount; j++)
        //        {
        //            if (row.GetCell(j) != null)
        //                dataRow[j] = row.GetCell(j).ToString();
        //        }

        //        dt.Rows.Add(dataRow);
        //    }
        //    return dt;
        //}

        //private DataTable xlsxToDT(string fileName)
        //{
        //    var prevCulture = Thread.CurrentThread.CurrentCulture;
        //    Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
        //    try
        //    {
        //        DataTable table = new DataTable();
        //        XSSFWorkbook workbook = new XSSFWorkbook(new FileStream(fileName, FileMode.Open, FileAccess.Read));
        //        ISheet sheet = workbook.GetSheetAt(0);
        //        IRow headerRow = sheet.GetRow(0);
        //        int cellCount = headerRow.LastCellNum;
        //        for (int i = headerRow.FirstCellNum; i < cellCount; i++)
        //        {
        //            DataColumn column = new DataColumn(headerRow.GetCell(i).StringCellValue);
        //            table.Columns.Add(column);
        //        }
        //        int rowCount = sheet.LastRowNum;
        //        for (int i = (sheet.FirstRowNum); i < sheet.LastRowNum; i++)
        //        {
        //            IRow row = sheet.GetRow(i);
        //            DataRow dataRow = table.NewRow();
        //            for (int j = row.FirstCellNum; j < cellCount; j++)
        //            {
        //                if (row.GetCell(j) != null)
        //                {
        //                    //EXCEPTION GENERATING IN THIS CODE
        //                    dataRow[j] = row.GetCell(j).ToString();
        //                    ////////////////////////////
        //                }
        //            }
        //            table.Rows.Add(dataRow);
        //        }
        //        workbook = null;
        //        sheet = null;
        //        return table;
        //    }
        //    finally
        //    {
        //        Thread.CurrentThread.CurrentCulture = prevCulture;
        //    }
        //}

        private void Uploaddata(List<BasicsalepriceuploadDTO> list1, string fileName)
        {
            try
            {
                var service = new BasicSalePriceExceluploadDataAccess();
                service.UploadData(list1, CookieInformationExtesionMethod.GetCookieInfo().UserId, fileName);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            // throw new NotImplementedException();
            lblMsg.ForeColor = System.Drawing.Color.Red;
            FillData();
            lblMsg.Text = "File Upload successfully";
        }

    }
}