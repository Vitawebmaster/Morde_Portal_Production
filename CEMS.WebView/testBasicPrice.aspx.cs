using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.DTO.BasicPriceExcel;
using CEMS.DTO.ExcelUpoad;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Test.ExtensionMethod;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.ExtensionMethod;
//using NPOI.HSSF.UserModel;
//using NPOI.SS.UserModel;
//using NPOI.XSSF.UserModel;
using OfficeOpenXml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClosedXML.Excel;

namespace CEMS.WebView
{
    public partial class testBasicPrice : System.Web.UI.Page
    {
        BasicPriceDTO basicpricedto = new BasicPriceDTO();
        IBasicPricePresenter basicpricepresenter = (new Resolver()).ResolverBasicPricePresenter();

        int c = 0;
        int count = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //btnExport.Visible = false;
                //btnChangePrice.Visible = true;
                SetData();
                FillGrid();

            }
        }

        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Basic Price";
        }

        private void FillGrid()
        {

            //string ProdNo = txtSearchProd.Text;
            DataSet ds1 = new DataSet();
            try
            {

                ds1 = basicpricepresenter.GetBasicPriceDetails();//ProdNo
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    gvBasicPrice.DataSource = ds1;
                    gvBasicPrice.DataBind();
                    gvBasicPrice.UseAccessibleHeader = true;
                    gvBasicPrice.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }

            catch (Exception ex)
            {
                throw ex;
            }

        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("BasicPriceMaster.aspx?id=0");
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

        protected void gv_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink lnk = (HyperLink)e.Row.FindControl("lnkEdit");
                    Label lblProductId = (Label)e.Row.FindControl("lblID");

                    lnk.NavigateUrl = "BasicPriceMaster.aspx?id=" + lblProductId.Text;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            //// ProductManager obj = new ProductManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvBasicPrice.Rows.Count;
            string IDs = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvBasicPrice.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvBasicPrice.Rows[i].FindControl("lblID");
                    IDs += lblID.Text + ",";
                }
            }
            if (IDs != "")
            {
                IDs = IDs.Remove(IDs.Length - 1, 1);
                basicpricedto.ID = IDs;
                basicpricedto.status = true;
                int flag = basicpricepresenter.ActivateDeactivate(basicpricedto);//ProductIDs, true
                if (flag == 1)
                {

                    FillGrid();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Activated Successfully')", true);
                    FillGrid();

                }
            }
            else
            {

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
            }

        }

        protected void btnDeActivate_Click(object sender, EventArgs e)
        {
            //// ProductManager obj = new ProductManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvBasicPrice.Rows.Count;
            string IDs = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvBasicPrice.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvBasicPrice.Rows[i].FindControl("lblID");
                    IDs += lblID.Text + ",";
                }
            }
            if (IDs != "")
            {
                IDs = IDs.Remove(IDs.Length - 1, 1);
                basicpricedto.ID = IDs;
                basicpricedto.status = false;
                int flag = basicpricepresenter.ActivateDeactivate(basicpricedto);//ProductIDs, true
                if (flag == 1)
                {

                    FillGrid();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('dectivated Successfully')", true);
                    FillGrid();

                }
            }
            else
            {

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
            }

        }

        protected void gvBasicPrice_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            SaveCheckedValues();
            gvBasicPrice.PageIndex = e.NewPageIndex;
            FillGrid();
            PopulateCheckedValues();
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            {
                //ExportFunction( "attachment;filename=filename= BasicPrice" + "_" + ISO_Date() + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                ExportFunction("attachment;filename= BasicPrice" + "_" + ISO_Date() + ".xlsx", "application /vnd.ms-excel");
                //EXPORT();
            }

        }

        static String ISO_Date()
        {
            return DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff");
        }

        private void ExportFunction(string header, string contentType)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            BasicPriceDataAccess BPDA = new BasicPriceDataAccess();
            //SaveCheckedValues();
            //Response.Clear();
            //Response.Buffer = true;
            //Response.AddHeader("content-disposition", header);
            //Response.Charset = "";
            //Response.ContentType = contentType;
            //StringWriter sw = new StringWriter();
            //HtmlTextWriter hw = new HtmlTextWriter(sw);
            //gvBasicPrice.AllowPaging = false;
            ////FillGrid();
            //gvBasicPrice.HeaderRow.Style.Add("background-color", "#FFFFFF");
            //gvBasicPrice.HeaderRow.Cells[0].Visible = false;
            //for (int i = 0; i < gvBasicPrice.HeaderRow.Cells.Count; i++)
            //{
            //    gvBasicPrice.HeaderRow.Cells[i].Style.Add("background-color", "#df5015");
            //    gvBasicPrice.HeaderRow.Cells[i].Style.Add("color", "#FFFFFF");
            //}
            //if (ViewState["CHECKED_ITEMS"] != null)
            //{
            //ArrayList CheckBoxArray = (ArrayList)ViewState["CHECKED_ITEMS"];
            //int rowIdx = 0;
            //for (int i = 0; i < gvBasicPrice.Rows.Count; i++)
            //{
            //    GridViewRow row = gvBasicPrice.Rows[i];
            //    row.Visible = false;
            //    int index = (int)gvBasicPrice.DataKeys[row.RowIndex].Value;

            //    if (CheckBoxArray.Contains(index))
            //    {
            //        Label itemNo = (Label)gvBasicPrice.Rows[index].FindControl("lblItemNo");
            //        string ItemNo = itemNo.Text;
            //        int Update = BPDA.UpdatePriceChangeStatus(ItemNo, UID);

            //        row.Visible = true;
            //        row.Cells[0].Visible = false;
            //    }
            //}
            CheckBox chkbox = new CheckBox();
            int Rows = gvBasicPrice.Rows.Count;
            string IDs = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvBasicPrice.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    Label itemNo = (Label)gvBasicPrice.Rows[i].FindControl("lblItemNo");
                    string ItemNo = itemNo.Text;
                    //int Update = BPDA.UpdatePriceChangeStatus(ItemNo, UID);
                    lblID = (Label)gvBasicPrice.Rows[i].FindControl("lblID");
                    IDs += lblID.Text + ",";
                }
            }
            if (IDs != "")
            {
                IDs = IDs.Remove(IDs.Length - 1, 1);
                basicpricedto.ID = IDs;
                DataSet ds = BPDA.getSelectedBasicPrice(basicpricedto.ID);
                if (Common.IsValidDataSet(ds))
                {
                    DownloadToExcel(ds, "BasicPrice" + DateTime.Now);
                }
            }
            //}
            //    string style = @"<style> TD { mso-number-format:\@; } </style> ";
            //Response.Write(style);
            //gvBasicPrice.RenderControl(hw);
            //Response.Output.Write(sw.ToString());
            //Response.End();
        }


        private void DownloadToExcel(DataSet ds, string Worksheet)
        {
            if (Common.IsValidDataSet(ds))
            {
                var fileInfo = new FileInfo(Path.GetTempPath() + "\\" + "BasicPrice" + "_" + ISO_Date() + ".xlsx");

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
                //  Response.ContentType = "application/vnd.ms-excel";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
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
                foreach (GridViewRow gvrow in gvBasicPrice.Rows)
                {
                    int index = (int)gvBasicPrice.DataKeys[gvrow.RowIndex].Value;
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
            foreach (GridViewRow gvrow in gvBasicPrice.Rows)
            {
                int index = 0;
                index = (int)gvBasicPrice.DataKeys[gvrow.RowIndex].Value;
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
                            //ExcelPackage package = new ExcelPackage(FileUpload.FileContent);
                            ExcelPackage package = new ExcelPackage(FileUpload.FileContent);
                            dt = package.ToDataTable();

                            DataTable dt1 = new DataTable();
                            dt1.Columns.Add("ID", typeof(Int32));
                            dt1.Columns.Add("Material", typeof(string));
                            dt1.Columns.Add("PriceGroup", typeof(string));
                            dt1.Columns.Add("State", typeof(string));
                            dt1.Columns.Add("City", typeof(string));
                            dt1.Columns.Add("BasicPrice", typeof(string));
                            dt1.Columns.Add("Base UOM", typeof(string));
                            // dt1.Columns.Add("Currency", typeof(string));
                            dt1.Columns.Add("Start Date", typeof(string));
                            dt1.Columns.Add("End Date", typeof(string));
                            dt1.Columns.Add("Status", typeof(string));
                            dt1.Columns.Add("ItemNo", typeof(string));
                            dt1.Columns.Add("Previous Basic Price", typeof(string));
                            dt1.Columns.Add("P_Start Date", typeof(string));
                            dt1.Columns.Add("P_End Date", typeof(string));



                            //foreach (DataRow row in dt.Rows.Count)
                            //{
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
                            //verify colunm header count and names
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
                            GridView1.DataSource = dt;
                            GridView1.DataBind();
                            Uploaddata(ExcelPackageExtensions.ValidateUpFromDataTable1(dt), FileName);
                            //ExcelPackage package = new ExcelPackage(FileUploadSO.FileContent);
                            //DataTable dt = package.ToDataTable();
                            //GridView1.DataSource = dt;
                            //GridView1.DataBind();

                            //Uploaddata(ExcelPackageExtensions.ValidateUpFromDataTable1(dt), FileName);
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

                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Please Choose XLSX File..";
            }
            updateFood.Update();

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

        private void Uploaddata(List<BasicpriceuploadDTO> list, string fileName)
        {
            try
            {
                var service = new BasicPriceExceluploadDataAccess();
                service.UploadData(list, CookieInformationExtesionMethod.GetCookieInfo().UserId, fileName);

                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "File Upload successfully";
                FillGrid();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            // throw new NotImplementedException();
        }


        public void EXPORT()
        {


            DataTable dt = new DataTable("GridView_Data");
            foreach (TableCell cell in gvBasicPrice.HeaderRow.Cells)
            {
                dt.Columns.Add(cell.Text);
            }
            foreach (GridViewRow row in gvBasicPrice.Rows)
            {
                dt.Rows.Add();
                for (int i = 0; i < row.Cells.Count; i++)
                {
                    dt.Rows[dt.Rows.Count - 1][i] = row.Cells[i].Text;
                }
            }
            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);

                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=GridView.xlsx");
                using (MemoryStream MyMemoryStream = new MemoryStream())
                {
                    wb.SaveAs(MyMemoryStream);
                    MyMemoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }

        }

        protected void btnChangePrice_Click(object sender, EventArgs e)
        {
            //btnExport.Visible = true;
            //btnChangePrice.Visible = false;
        }
    }
}