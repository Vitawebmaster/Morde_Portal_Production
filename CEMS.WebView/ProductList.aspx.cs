using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;
using OfficeOpenXml;
using System.IO;
using System.Data.SqlClient;

namespace CEMS.WebView
{
    public partial class ProductList : System.Web.UI.Page
    {
        ProductMasterDTO productmasterDTO = new ProductMasterDTO();
        IProductMasterPresenter productMasterPresenter = (new Resolver()).ResolverProductMasterPresenter();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Products Master";
                SetData();

            }
        }
        private void SetData()
        {
            FillProductGrid();
        }




        private void FillProductGrid()
        {

            DataSet ds = productMasterPresenter.GetProductDetails();
            if (Common.IsValidDataSet(ds))
            {
                gvProduct.DataSource = ds;
                gvProduct.DataBind();
                gvProduct.UseAccessibleHeader = true;
                gvProduct.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            else
            {
                gvProduct.DataSource = null;
                gvProduct.DataBind();
            }

            ds = null;
        }

        #region Manage Header Button
        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("ProductMaster1.aspx?id=0");
        }


        protected void btnActivate_Click(object sender, EventArgs e)
        {
            //// ProductManager obj = new ProductManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvProduct.Rows.Count;
            string ProductIDs = "";
            Label lblProductID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvProduct.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblProductID = (Label)gvProduct.Rows[i].FindControl("lblProductID");
                    ProductIDs += lblProductID.Text + ",";
                }
            }
            if (ProductIDs != "")
            {
                ProductIDs = ProductIDs.Remove(ProductIDs.Length - 1, 1);
                productmasterDTO.ProductID = ProductIDs;
                productmasterDTO.status = true;
                int flag = productMasterPresenter.ActivateDeactivate(productmasterDTO);//ProductIDs, true
                if (flag == 1)
                {

                    FillProductGrid();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('The Product Has Been Activated')", true);
                    uscMsgBox1.AddMessage("The Product Has Been Activated", uscMsgBox.enmMessageType.Success);
                    FillProductGrid();

                }
            }
            else
            {

                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Error);
            }

        }

        protected void btnDeActivate_Click(object sender, EventArgs e)
        {
            //// ProductManager obj = new ProductManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvProduct.Rows.Count;
            string ProductIDs = "";
            Label lblProductID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvProduct.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblProductID = (Label)gvProduct.Rows[i].FindControl("lblProductID");
                    ProductIDs += lblProductID.Text + ",";
                }
            }
            if (ProductIDs != "")
            {
                ProductIDs = ProductIDs.Remove(ProductIDs.Length - 1, 1);
                productmasterDTO.ProductID = ProductIDs;
                productmasterDTO.status = false;
                int flag = productMasterPresenter.ActivateDeactivate(productmasterDTO);//ProductIDs, true
                if (flag == 1)
                {

                    FillProductGrid();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('The Product Has Been deactivated')", true);
                    uscMsgBox1.AddMessage("The Product Has Been deactivated", uscMsgBox.enmMessageType.Success);
                    FillProductGrid();

                }
            }
            else
            {

                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
                uscMsgBox1.AddMessage("No Record Selected!", uscMsgBox.enmMessageType.Error);
            }
        }




        #endregion

        protected void gvProduct_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();
            switch (e.CommandName)
            {
                case "View":


                    commandArgs = e.CommandArgument.ToString();
                    Response.Redirect("ProductMaster1.aspx?id=" + commandArgs + "&CommandType=View");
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
                    Label lblProductId = (Label)e.Row.FindControl("lblProductID");

                    lnk.NavigateUrl = "ProductMaster1.aspx?id=" + lblProductId.Text;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }



        }

        protected void btnDownloadExcel_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            int DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
            string strQuery = "Proc_ProductDownloadExcel";
            SqlParameter[] spname = new SqlParameter[0];
            ds = DBConnection.ExecuteDataSetSPDB(strQuery, spname);
            DownloadToExcel(ds, "ProductMaster");

        }

        static String ISO_Date()
        {
            return DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff");
        }


        private void DownloadToExcel(DataSet ds, string Worksheet)
        {
            if (Common.IsValidDataSet(ds))
            {
                var fileInfo = new FileInfo(Path.GetTempPath() + "\\" + "ProductMaster" + "_" + ISO_Date() + ".xlsx");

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
    }
}
