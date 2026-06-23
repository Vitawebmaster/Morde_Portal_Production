using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Collections;
using System.IO;
using CEMS.WebView.ExtensionMethod;
using System.Threading;
//using NPOI.XSSF.UserModel;
//using NPOI.SS.UserModel;
using System.Globalization;
//using NPOI.HSSF.UserModel;
using CEMS.Test.ExtensionMethod;
using OfficeOpenXml;
using CEMS.DTO.FreightlistExcel;
using DataAccess;

namespace CEMS.WebView
{
    public partial class TestFreightMasterList : System.Web.UI.Page
    {
        FreightDTO freightdto = new FreightDTO();
        IFreightPresenter freightpresenter = (new Resolver()).ResolverFreightPresenter();
        int c = 0;
        int count = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Freight Master";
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
                ds1 = freightpresenter.GetFreightDetails();//ProdNo
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    gvFreight.DataSource = ds1;
                    gvFreight.DataBind();
                    gvFreight.UseAccessibleHeader = true;
                    gvFreight.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("FreightMaster.aspx?id=0");
        }

        protected void gvProduct_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();
            switch (e.CommandName)
            {
                case "View":


                    commandArgs = e.CommandArgument.ToString();
                    Response.Redirect("FreightMaster.aspx?id=" + commandArgs + "&CommandType=View");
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

                    lnk.NavigateUrl = "FreightMaster.aspx?id=" + lblProductId.Text;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }



        }
        protected void btnActivate_Click(object sender, EventArgs e)
        {

            CheckBox chkbox = new CheckBox();
            int Rows = gvFreight.Rows.Count;
            string IDs = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvFreight.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvFreight.Rows[i].FindControl("lblID");
                    IDs += lblID.Text + ",";
                }
            }
            if (IDs != "")
            {
                IDs = IDs.Remove(IDs.Length - 1, 1);
                freightdto.ID = IDs;
                freightdto.status = true;
                int flag = freightpresenter.ActivateDeactivate(freightdto);//ProductIDs, true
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
            CheckBox chkbox = new CheckBox();
            int Rows = gvFreight.Rows.Count;
            string IDs = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvFreight.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvFreight.Rows[i].FindControl("lblID");
                    IDs += lblID.Text + ",";
                }
            }
            if (IDs != "")
            {
                IDs = IDs.Remove(IDs.Length - 1, 1);
                freightdto.ID = IDs;
                freightdto.status = false;
                int flag = freightpresenter.ActivateDeactivate(freightdto);//ProductIDs, true
                if (flag == 1)
                {

                    FillGrid();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('deactivated Successfully')", true);
                    FillGrid();

                }
            }
            else
            {

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            {
                ExportFunction("attachment;filename=Sheet.xls", "application/vnd.ms-excel");
            }
        }
        protected void gvFreight_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            SaveCheckedValues();
            gvFreight.PageIndex = e.NewPageIndex;
            FillGrid();
            PopulateCheckedValues();
        }
        private void ExportFunction(string header, string contentType)
        {
            SaveCheckedValues();
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", header);
            Response.Charset = "";
            Response.ContentType = contentType;
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            gvFreight.AllowPaging = false;
            FillGrid();
            gvFreight.HeaderRow.Style.Add("background-color", "#FFFFFF");
            gvFreight.HeaderRow.Cells[0].Visible = false;
            for (int i = 0; i < gvFreight.HeaderRow.Cells.Count; i++)
            {
                gvFreight.HeaderRow.Cells[i].Style.Add("background-color", "#df5015");
                gvFreight.HeaderRow.Cells[i].Style.Add("color", "#FFFFFF");
            }
            if (ViewState["CHECKED_ITEMS"] != null)
            {
                ArrayList CheckBoxArray = (ArrayList)ViewState["CHECKED_ITEMS"];
                int rowIdx = 0;
                for (int i = 0; i < gvFreight.Rows.Count; i++)
                {
                    GridViewRow row = gvFreight.Rows[i];
                    row.Visible = false;
                    int index = (int)gvFreight.DataKeys[row.RowIndex].Value;
                    if (CheckBoxArray.Contains(index))
                    {
                        row.Visible = true;
                        row.Cells[0].Visible = false;
                    }
                }
            }
            string style = @"<style> TD { mso-number-format:\@; } </style> ";
            Response.Write(style);
            gvFreight.RenderControl(hw);
            Response.Output.Write(sw.ToString());
            Response.End();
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
                foreach (GridViewRow gvrow in gvFreight.Rows)
                {
                    int index = (int)gvFreight.DataKeys[gvrow.RowIndex].Value;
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
            foreach (GridViewRow gvrow in gvFreight.Rows)
            {
                int index = 0;
                index = (int)gvFreight.DataKeys[gvrow.RowIndex].Value;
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


                        //dt1.Columns.Add("Price Group", typeof(string));
                        dt1.Columns.Add("PriceGroup", typeof(string));
                        dt1.Columns.Add("State", typeof(string));
                        dt1.Columns.Add("City", typeof(string));
                        dt1.Columns.Add("Freight", typeof(string));


                        dt1.Columns.Add("Start Date", typeof(string));
                        dt1.Columns.Add("End Date", typeof(string));

                        dt1.Columns.Add("IsActive", typeof(string));

                        dt1.Columns.Add("Previous Freight", typeof(string));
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
                        Uploaddata(ExcelPackageExtensions.ValidateUpFromDataTable3(dt), FileName);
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

        private void Uploaddata(List<FreightlistExcelDTO> list, string fileName)
        {
            try
            {
                var service = new FreightlistUploadExcelDataAccess();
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