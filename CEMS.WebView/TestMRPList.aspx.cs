using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CEMS.Test.ExtensionMethod;
using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using System.IO;
using System.Collections;
using System.Configuration;
using CEMS.WebView.ExtensionMethod;
//using NPOI.HSSF.UserModel;
//using NPOI.SS.UserModel;
using System.Threading;
using System.Globalization;
//using NPOI.XSSF.UserModel;
//using CEMS.Test.ExtensionMethod;
using CEMS.DTO.ExcelUpoad;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class TestMRPList : System.Web.UI.Page
    {
        // string constr, Query, sqlconn;
        MRPDTO mrpdto = new MRPDTO();
        IMRPPresenter mrppresenter = (new Resolver()).ResolverMRPPresenter();
        MRPDataAccess mrpDataAccess = new MRPDataAccess();
        int c = 0;
        int count = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack == true)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "MRP List";
                FillGrid();


            }

        }

        private void FillGrid()
        {
            //string ProdNo = txtSearchProd.Text;
            DataSet ds1 = new DataSet();
            try
            {
                //purchaseorderDTO.ProdNo = ProdNo;
                ds1 = mrppresenter.GetMRPDetails();//ProdNo
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    gvMRP.DataSource = ds1;
                    gvMRP.DataBind();
                    gvMRP.UseAccessibleHeader = true;
                    gvMRP.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //protected void btnActivate_Click(object sender, EventArgs e)
        //{
        //    CheckBox chkbox = new CheckBox();
        //    int Rows = gvMRP.Rows.Count;
        //    string IDs = "";
        //    Label lblID = new Label();
        //    int RowIndex = 0;
        //    for (int i = 0; i < Rows; i++)
        //    {
        //        chkbox = (CheckBox)gvMRP.Rows[i].FindControl("chboxGrid");
        //        if (chkbox.Checked)
        //        {
        //            RowIndex = i;
        //            lblID = (Label)gvMRP.Rows[i].FindControl("lblID");
        //            IDs += lblID.Text + ",";
        //        }
        //    }
        //    if (IDs != "")
        //    {
        //        IDs = IDs.Remove(IDs.Length - 1, 1);
        //        mrpdto.ID = IDs;
        //        mrpdto.status = true;
        //        int flag = mrppresenter.ActivateDeactivate(mrpdto);
        //        if (flag == 1)
        //        {
        //            FillGrid();
        //            // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Activated Successfully')", true);
        //            uscMsgBox1.AddMessage("Records has been Activated successfully.", uscMsgBox.enmMessageType.Success);
        //        }
        //    }
        //    else
        //    {
        //        uscMsgBox1.AddMessage("No Record Selected.", uscMsgBox.enmMessageType.Attention);
        //        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
        //    }
        //}

        //protected void btnDeActivate_Click(object sender, EventArgs e)
        //{
        //    CheckBox chkbox = new CheckBox();
        //    int Rows = gvMRP.Rows.Count;
        //    string IDs = "";
        //    Label lblID = new Label();
        //    int RowIndex = 0;
        //    for (int i = 0; i < Rows; i++)
        //    {
        //        chkbox = (CheckBox)gvMRP.Rows[i].FindControl("chboxGrid");
        //        if (chkbox.Checked)
        //        {
        //            RowIndex = i;
        //            lblID = (Label)gvMRP.Rows[i].FindControl("lblID");
        //            IDs += lblID.Text + ",";
        //        }
        //    }
        //    if (IDs != "")
        //    {
        //        IDs = IDs.Remove(IDs.Length - 1, 1);
        //        mrpdto.ID = IDs;
        //        mrpdto.status = false;
        //        int flag = mrppresenter.ActivateDeactivate(mrpdto);
        //        if (flag == 1)
        //        {
        //            FillGrid();
        //            // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Deactivated Successfully')", true);
        //            uscMsgBox1.AddMessage("Records has been Deactivated successfully.", uscMsgBox.enmMessageType.Success);
        //        }
        //    }
        //    else
        //    {
        //        uscMsgBox1.AddMessage("No Record Selected.", uscMsgBox.enmMessageType.Attention);
        //        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
        //    }
        //}


        //protected void gvMRP_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    if (e.Row.RowType == DataControlRowType.DataRow)
        //    {
        //        try
        //        {
        //            DropDownList ddlgvbaseuom = (DropDownList)e.Row.FindControl("ddlBaseUOM");
        //            DataSet ds1 = new DataSet();
        //            ds1 = mrppresenter.GetUnitOfMeasure();
        //            ddlgvbaseuom.DataSource = ds1.Tables[0];
        //            ddlgvbaseuom.DataTextField = "UOMName";
        //            ddlgvbaseuom.DataValueField = "UOMID";
        //            ddlgvbaseuom.DataBind();

        //            //ds1 = DBConnection.ExecuteDataSetSPDB(SP_Text, param);
        //        }
        //        catch
        //        {

        //        }
        //    }
        //}

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("MRPMaster.aspx");
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            {
                ExportFunction("attachment;filename=Sheet.xls", "application/vnd.ms-excel");
            }
        }
        private void ExportFunction(string header, string contentType)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            MRPDataAccess MDA = new MRPDataAccess();
            //SaveCheckedValues();
            //Response.Clear();
            //Response.Buffer = true;
            //Response.AddHeader("content-disposition", header);
            //Response.Charset = "";
            //Response.ContentType = contentType;
            //StringWriter sw = new StringWriter();
            //HtmlTextWriter hw = new HtmlTextWriter(sw);
            //gvMRP.AllowPaging = false;
            //FillGrid();
            //gvMRP.HeaderRow.Style.Add("background-color", "#FFFFFF");
            //gvMRP.HeaderRow.Cells[0].Visible = false;
            //for (int i = 0; i < gvMRP.HeaderRow.Cells.Count; i++)
            //{
            //    gvMRP.HeaderRow.Cells[i].Style.Add("background-color", "#df5015");
            //    gvMRP.HeaderRow.Cells[i].Style.Add("color", "#FFFFFF");
            //}
            //if (ViewState["CHECKED_ITEMS"] != null)
            //{
            //    ArrayList CheckBoxArray = (ArrayList)ViewState["CHECKED_ITEMS"];
            //    int rowIdx = 0;
            //    for (int i = 0; i < gvMRP.Rows.Count; i++)
            //    {
            //        GridViewRow row = gvMRP.Rows[i];
            //        row.Visible = false;
            //        int index = (int)gvMRP.DataKeys[row.RowIndex].Value;
            //        if (CheckBoxArray.Contains(index))
            //        {
            //            Label itemNo = (Label)gvMRP.Rows[index].FindControl("lblItemNo");
            //            string ItemNo = itemNo.Text;
            //            int Update = MDA.UpdatePriceChangeStatus(ItemNo, UID);
            //            row.Visible = true;
            //            row.Cells[0].Visible = false;
            //        }
            //    }
            //}
            //string style = @"<style> TD { mso-number-format:\@; } </style> ";
            //Response.Write(style);
            //gvMRP.RenderControl(hw);
            //Response.Output.Write(sw.ToString());
            //Response.End();

            CheckBox chkbox = new CheckBox();
            int Rows = gvMRP.Rows.Count;
            string IDs = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvMRP.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    Label itemNo = (Label)gvMRP.Rows[i].FindControl("lblItemNo");
                    string ItemNo = itemNo.Text;
                    int Update = MDA.UpdatePriceChangeStatus(ItemNo, UID);
                    lblID = (Label)gvMRP.Rows[i].FindControl("lblID");
                    IDs += lblID.Text + ",";
                }
            }
            if (IDs != "")
            {
                IDs = IDs.Remove(IDs.Length - 1, 1);
                mrpdto.ID = IDs;
                DataSet ds = mrpDataAccess.getSelectedMRPPriceList(mrpdto.ID);
                if (Common.IsValidDataSet(ds))
                {
                    DownloadToExcel(ds, "MRP" + DateTime.Now);
                }
            }
            else
            {
                uscMsgBox1.AddMessage("Please select records for Excel download.", uscMsgBox.enmMessageType.Attention);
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
                var fileInfo = new FileInfo(Path.GetTempPath() + "\\" + "MRPPriceList" + "_" + ISO_Date() + ".xlsx");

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

        protected void gvdetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            SaveCheckedValues();
            gvMRP.PageIndex = e.NewPageIndex;
            FillGrid();
            PopulateCheckedValues();
        }

        private void PopulateCheckedValues()
        {
            ArrayList userdetails = (ArrayList)ViewState["CHECKED_ITEMS"];
            if (userdetails != null && userdetails.Count > 0)
            {
                foreach (GridViewRow gvrow in gvMRP.Rows)
                {
                    int index = (int)gvMRP.DataKeys[gvrow.RowIndex].Value;
                    if (userdetails.Contains(index))
                    {
                        CheckBox myCheckBox = (CheckBox)gvrow.FindControl("chboxGrid");
                        myCheckBox.Checked = true;
                    }
                }
            }
        }
        /// <summary>
        /// This method is used to save the checkedstate of checkbox values
        /// </summary>
        private void SaveCheckedValues()
        {
            ArrayList userdetails = new ArrayList();
            // int index = 1;
            foreach (GridViewRow gvrow in gvMRP.Rows)
            {
                int index = 0;
                index = (int)gvMRP.DataKeys[gvrow.RowIndex].Value;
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
                DataTable dt=new DataTable();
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

                          //  dt = ExcelToDataTable(FilePath);
                        }
                        else
                        {
                            ExcelPackage package = new ExcelPackage(FileUpload.FileContent);
                            dt = package.ToDataTable();

                            DataTable dt1 = new DataTable();
                            //dt1.Columns.Add("Price Group", typeof(string));
                            
                            dt1.Columns.Add("ID", typeof(Int32));
                            dt1.Columns.Add("State", typeof(string));
                            dt1.Columns.Add("Material", typeof(string));
                            // dt1.Columns.Add("City", typeof(string));                          
                            dt1.Columns.Add("Base UOM", typeof(string));
                            dt1.Columns.Add("MRP", typeof(string));
                            dt1.Columns.Add("Currency", typeof(string));
                            dt1.Columns.Add("Start Date", typeof(string));
                            dt1.Columns.Add("End Date", typeof(string));
                            dt1.Columns.Add("IsActive", typeof(string));
                            dt1.Columns.Add("Previous MRP", typeof(string));
                            dt1.Columns.Add("P_Start Date", typeof(string));
                            dt1.Columns.Add("P_End Date", typeof(string));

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
                            gvForSoUpload.DataSource = dt;
                            gvForSoUpload.DataBind();

                            Uploaddata(ExcelPackageExtensions.ValidateUpFromDataTable(dt), FileName);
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

        private void Uploaddata(List<ExcelUploadDTO> list, string fileName)
        {
            try
            {
                var service = new ExcelUplaodDataAccess();
                service.UploadData(list, CookieInformationExtesionMethod.GetCookieInfo().UserId, fileName);
                lblMsg.ForeColor = System.Drawing.Color.Red;

                lblMsg.Text = "File Upload successfully";

            }
            catch (Exception ex)
            {
                throw ex;
            }
            // throw new NotImplementedException();

        }
    }


}