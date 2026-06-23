using CEMS.Utility.DataAccessUtility;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.IPresenter;
using CEMS.DTO;
using System.Configuration;
using CEMS.Presenter.Resolver;
using CEMS.WebView.ViewModel;
using System.Web.Services;
using CEMS.WebView.UserControls;
using System.Data.SqlClient;
using System.IO;
using OfficeOpenXml;

namespace CEMS.WebView
{
    public partial class DealerList : System.Web.UI.Page
    {
        DealerMaster2DTO dealermaster2DTO = new DealerMaster2DTO();
        IDealerMaster2Presenter dealerMaster2Presenter = (new Resolver()).ResolverDealerMaster2Presenter();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Dealer Master";

                SetData();
            }
        }

        private void SetData()
        {
            FillDealerMasterGrid();
        }

        private void FillDealerMasterGrid()
        {
            //DataSet ds = dealerMaster2Presenter.GetData();
            //string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            //customermasterDTO.DealerID = Convert.ToInt32(DealerId);
            string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            dealermaster2DTO.DealerID = DealerId;
            DataSet ds = dealerMaster2Presenter.GetData();
            if (Common.IsValidDataSet(ds))
            {
                gvDealer.DataSource = ds;
                gvDealer.DataBind();
                gvDealer.UseAccessibleHeader = true;
                gvDealer.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            else
            {
                gvDealer.DataSource = null;
                gvDealer.DataBind();
            }

            ds = null;
        }


        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes("0");

            string NewCust = System.Convert.ToBase64String(plainTextBytes);
            Response.Redirect("DealerDetailsMaster.aspx?id=" + NewCust);
        }

        protected void gv_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string DealerID = "";

            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink lnk = (HyperLink)e.Row.FindControl("lnkEdit");
                    HiddenField hdnDealerId = (HiddenField)e.Row.FindControl("hdnDealerID");
                    var plainTextBytes2 = System.Text.Encoding.UTF8.GetBytes(hdnDealerId.Value);
                    DealerID = System.Convert.ToBase64String(plainTextBytes2);
                    lnk.NavigateUrl = "DealerDetailsMaster.aspx?id=" + DealerID;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        protected void gvDealer_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string DealerID = "";
            string commandArgs = e.CommandArgument.ToString();
            var plainTextBytes2 = System.Text.Encoding.UTF8.GetBytes(commandArgs);
            DealerID = System.Convert.ToBase64String(plainTextBytes2);
            switch (e.CommandName)
            {
                case "View":


                    Response.Redirect("DealerDetailsMaster.aspx?id=" + DealerID + "&CommandType=View");
                    break;


                case "AddContact":

                    Response.Redirect("DealerContactPerson.aspx?id=" + DealerID + "&FromOtherPage=" + "true");
                    break;

            }
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {

            CheckBox chkbox = new CheckBox();
            int Rows = gvDealer.Rows.Count;
            string DealerIds = "";
            Label lblDealerID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealer.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDealerID = (Label)gvDealer.Rows[i].FindControl("lblDealerID");
                    DealerIds += lblDealerID.Text + ",";

                }
            }

            if (DealerIds != "")
            {
                dealermaster2DTO.DealerID = DealerIds.Remove(DealerIds.Length - 1, 1);
                dealermaster2DTO.Status = true;
                int flag = dealerMaster2Presenter.ActiDeacti(dealermaster2DTO);
                if (flag == 1)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillDealerMasterGrid();
                }
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
            }
        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {

            CheckBox chkbox = new CheckBox();
            int Rows = gvDealer.Rows.Count;
            string DealerIds = "";
            Label lblDealerID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealer.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDealerID = (Label)gvDealer.Rows[i].FindControl("lblDealerID");
                    DealerIds += lblDealerID.Text + ",";
                }
            }

            if (DealerIds != "")
            {
                dealermaster2DTO.DealerID = DealerIds.Remove(DealerIds.Length - 1, 1);
                dealermaster2DTO.DealerID = DealerIds;
                dealermaster2DTO.Status = false;
                int flag = dealerMaster2Presenter.ActiDeacti(dealermaster2DTO);
                if (flag == 0)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillDealerMasterGrid();
                }
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
            }
            FillDealerMasterGrid();
        }

        protected void btnDownloadExcel_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            int DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
            string strQuery = "Proc_DealerMasterExcelDownload";
            SqlParameter[] spname = new SqlParameter[0];
            ds = DBConnection.ExecuteDataSetSPDB(strQuery, spname);
            DownloadToExcel(ds, "DealerDetails");
        }

        static String ISO_Date()
        {
            return DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff");
        }


        private void DownloadToExcel(DataSet ds, string Worksheet)
        {
            if (Common.IsValidDataSet(ds))
            {
                var fileInfo = new FileInfo(Path.GetTempPath() + "\\" + "DealerDetails" + "_" + ISO_Date() + ".xlsx");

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