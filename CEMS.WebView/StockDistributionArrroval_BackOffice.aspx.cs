using CEMS.DataAccess;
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

namespace CEMS.WebView
{
    public partial class StockDistributionArrroval_BackOffice : System.Web.UI.Page
    {
        StockDispositionApprovalDTO stockDispositionApprovalDTO = new StockDispositionApprovalDTO();
        IStockDespositionApprovePresenter stockDispositionApprovalPresenter = (new Resolver()).ResolverStockDespositionApprovePresenter();
        StockDispositionRequestDataAccess stockDispositionRequestDataAccess = new StockDispositionRequestDataAccess();
        string strSearch = "";
        string SearchType = "";
        static string StockAppID;
        DataTable dtPart = new DataTable();
        int hfItemIDs;
        public static int UserId;
        public static int SDID;
        static string ItemID;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {
                //fillWareHouseDropdown();
                //fillUOM();
                //fillUOM1();
                UserId = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"]);
                fillReason();
                fillStockDispose();
                FillApprovalStockDispositioninGrid();
                FillStatus();
                collapseTwo.Visible = false;
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Stock Dispostion Approval";
            }
        }

        private void FillApprovalStockDispositioninGrid()
        {
            DataSet ds = new DataSet();

            if (UserId == 43)
            {
                ds = stockDispositionRequestDataAccess.StockDisposeApprovedDispay1_BackOffice();

                if (ds.Tables[0].Rows.Count > 0)
                {


                    gvApprovalStockDisposition.DataSource = ds;
                    gvApprovalStockDisposition.DataBind();
                    gvApprovalStockDisposition.UseAccessibleHeader = true;
                    gvApprovalStockDisposition.HeaderRow.TableSection = TableRowSection.TableHeader;

                }
                else
                {
                    gvApprovalStockDisposition.DataSource = null;
                    gvApprovalStockDisposition.DataBind();
                }
            }
            else
            {
                Response.Redirect("LandingPage.aspx");
            }

        }

        //private void searchStockDispose(string searchTearm, string searchType)
        //{


        //    DataSet ds = new DataSet();
        //    //SqlParameter[] sp = new SqlParameter[2];
        //    //sp[0] = new SqlParameter("@searchType", searchType);
        //    //sp[1] = new SqlParameter("@searchTearm", searchTearm);
        //    //try
        //    //{
        //    //    ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMS_StockDisposeSearch", sp);
        //    ds=stockDispositionApprovalPresenter.StockDisposeSearch();
        //        if (ds.Tables[0].Rows.Count > 0)
        //        {
        //            gvStockDesposeList.DataSource = ds;
        //            gvStockDesposeList.DataBind();


        //        }
        //        else
        //        {
        //            gvStockDesposeList.DataSource = null;
        //            gvStockDesposeList.DataBind();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //}
        //private void fillWareHouseDropdown()
        //{
        //    //  POManager obj = new POManager();

        //    DataSet ds1 = stockDispositionApprovalPresenter.getWareHouse();
        //    if (ds1.Tables[0].Rows.Count > 0)
        //    {
        //        ddlWHName.DataSource = ds1;
        //        ddlWHName.DataTextField = "WHName";
        //        ddlWHName.DataValueField = "WHID";
        //        ddlWHName.DataBind();
        //        ddlWHName.Items.Insert(0, "Select");
        //    }

        //}


        private void FillStatus()
        {
            DataSet ds = new DataSet();
            ds = stockDispositionRequestDataAccess.GetStatus();
            if (Common.IsValidDataSet(ds))
            {
                ddlstatus.DataSource = ds;
                ddlstatus.DataTextField = "StatusName";
                ddlstatus.DataValueField = "statusID";
                ddlstatus.DataBind();
            }
            else
            {
                ddlstatus.DataSource = null;
                ddlstatus.DataBind();
            }

        }
        private void fillStockDispose()
        {

            DataSet ds = new DataSet();
           
            if(UserId==43)
            {
                ds = stockDispositionRequestDataAccess.StockDisposeDispay1_BackOffice();

                if (ds.Tables[0].Rows.Count > 0)
                {


                    gvStockDesposeList.DataSource = ds;
                    gvStockDesposeList.DataBind();
                    gvStockDesposeList.UseAccessibleHeader = true;
                    gvStockDesposeList.HeaderRow.TableSection = TableRowSection.TableHeader;

                }
                else
                {
                    gvStockDesposeList.DataSource = null;
                    gvStockDesposeList.DataBind();
                }
            }
            else
            {
                Response.Redirect("LandingPage.aspx");
            }
           

        }
        //private void fillUOM()
        //{
        //    // POManager obj = new POManager();
        //    DataSet ds = stockDispositionApprovalPresenter.GetUOM();
        //    if (Common.IsValidDataSet(ds))
        //    {
        //        ddlUOM.DataSource = ds;
        //        ddlUOM.DataTextField = "UOMNAME";
        //        ddlUOM.DataValueField = "UOMID";
        //        ddlUOM.DataBind();
        //    }
        //    else
        //    {
        //        ddlUOM.DataSource = null;
        //        ddlUOM.DataBind();
        //    }
        //    ddlUOM.Items.Insert(0, "Select");
        //}


        private void fillReason()
        {
            DataSet ds;
            //SqlParameter[] param = new SqlParameter[0];

            try
            {
                //  ds = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetReasonCode", param);

                ds = stockDispositionApprovalPresenter.GetReasonCode();
                if (Common.IsValidDataSet(ds))
                {
                    ddlReason.DataSource = ds;
                    ddlReason.DataTextField = "ReasonName";
                    ddlReason.DataValueField = "ReasonID";
                    ddlReason.DataBind();
                }
                else
                {
                    ddlReason.DataSource = null;
                    ddlReason.DataBind();
                }
            }
            catch (Exception ex)
            {

            }
            ddlReason.Items.Insert(0, "Select");

        }
        //private void fillUOM1()
        //{
        //    // POManager obj = new POManager();
        //    DataSet ds = stockDispositionApprovalPresenter.GetUOM();
        //    if (Common.IsValidDataSet(ds))
        //    {
        //        ddlUOM1.DataSource = ds;
        //        ddlUOM1.DataTextField = "UOMNAME";
        //        ddlUOM1.DataValueField = "UOMID";
        //        ddlUOM1.DataBind();
        //    }
        //    else
        //    {
        //        ddlUOM1.DataSource = null;
        //        ddlUOM1.DataBind();
        //    }
        //    ddlUOM.Items.Insert(0, "Select");
        //}





        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetItems(string prefixText, int count)
        {

            DataSet dsDetails = new DataSet();
            //SqlParameter[] parameter = new SqlParameter[2];

            //parameter[0] = new SqlParameter("@prefixText", prefixText);
            //parameter[1] = new SqlParameter("@ItemCode", null);
            dsDetails = AutoComplete.FetchAutoComplete(@prefixText, null, "Proc_CEMSRevamp_StockDispose");

            List<string> ItemCodes = new List<string>();
            string items;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                items = row["ItemNo"].ToString();

                ItemCodes.Add(items);
            }

            return ItemCodes;
        }

        protected void gvStockDesposeList_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            //hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);
                Session["StockDisposeID"] = RowIndex;
                SDID = Convert.ToInt32(Session["StockDisposeID"]);
                Response.Redirect("StockDispositionForm_BackOffice.aspx");

                ////int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                //int pageSize = gvStockDesposeList.PageSize;
                //int pageIndex = gvStockDesposeList.PageIndex;
                //int pageAdder = pageSize * pageIndex;

                //Label lblStockSDisposeID = (Label)gvStockDesposeList.Rows[RowIndex].FindControl("lblStockSDisposeID");
                ////Response.Redirect("StockDispositionRequestForm.aspx");
                //// HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                //Label lblStockSDisposeNo = (Label)gvStockDesposeList.Rows[RowIndex].FindControl("lblStockSDisposeNo");
                //Label lblWareHouseName = (Label)gvStockDesposeList.Rows[RowIndex].FindControl("lblWareHouseName");
                //Label lblItemNo = (Label)gvStockDesposeList.Rows[RowIndex].FindControl("lblItemNo");
                //Label lblDescription = (Label)gvStockDesposeList.Rows[RowIndex].FindControl("lblDescription");
                ////Label lblCurrentStock = (Label)gvStockDesposeList.Rows[RowIndex].FindControl("lblCurrentStock");
                ////Label lblStockUOM = (Label)gvStockDesposeList.Rows[RowIndex].FindControl("lblStockUOM");
                //Label lblDisposeQty = (Label)gvStockDesposeList.Rows[RowIndex].FindControl("lblDisposeQty");
                //Label lblDisposeUOM = (Label)gvStockDesposeList.Rows[RowIndex].FindControl("lblDisposeUOM");
                //Label lblReasonCode = (Label)gvStockDesposeList.Rows[RowIndex].FindControl("lblReasonCode");
                //Label lblStatus = (Label)gvStockDesposeList.Rows[RowIndex].FindControl("lblStatus");
                //Label lblRequestDate = (Label)gvStockDesposeList.Rows[RowIndex].FindControl("lblRequestDate");
                //Label lblItemID = (Label)gvStockDesposeList.Rows[RowIndex].FindControl("lblItemID");
                //Label lblWareHouseID = (Label)gvStockDesposeList.Rows[RowIndex].FindControl("lblWareHouseID");
                //// hfStockUOMID.Value = lblStockUOM.Text;         //lblStockSDisposeID.Text;

                //ddlWHName.Text = lblWareHouseName.Text;
                ////ddlBaseUOM.SelectedValue = hfBasicSalesId.Value;
                //txtItemNo.Text = lblItemNo.Text;
                //txtdesc.Text = lblDescription.Text;
                //// txtCurrStock.Text = lblCurrentStock.Text;
                //txtRequestDate.Text = lblRequestDate.Text;
                //txtUOM1.Text = lblDisposeUOM.Text;
                //txtQtyDespose.Text = lblDisposeQty.Text;
                ////txtUOM.Text = lblStockUOM.Text;
                //Session["ItemID"] = lblItemID.Text;
                //Session["StockSDisposeID"] = lblStockSDisposeID.Text;
                //Session["WareHouseID"] = lblWareHouseID.Text;

                //try
                //{
                //    //hfStockUOMID.Value;
                //    ddlReason.SelectedItem.Text = lblReasonCode.Text;           // hfStockUOMID.Value;

                //}
                //catch
                //{

                //}
                //btnUpdate.Text = "Update";
                //collapseTwo.Visible = true;

            }

            //Control ctrl = e.CommandSource as Control;
            //if (ctrl != null)
            //{
            //    GridViewRow gvRow = ctrl.Parent.NamingContainer as GridViewRow;
            //    Label lblStockDisposeID = (Label)gvRow.FindControl("lblStockSDisposeID");

            //    switch (e.CommandName)
            //    {
            //        case "SelectRow":
            //            string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ';' });
            //            string tempStockDisposeID = commandArgs[0];


            //            string StockDisposeID;
            //            StockDisposeID = lblStockDisposeID.Text;


            //            if (StockDisposeID == tempStockDisposeID)
            //            {
            //                SelectItemDetails(StockDisposeID);

            //            }
            //            // ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);

            //            break;

            //    }

            //}
        }

        private void SelectItemDetails(string StockDisposeID)
        {
            //string sp_name = "CEMS_Revamp_StockApproveDisplay";
            //DataSet ds;
            //SqlParameter[] param = new SqlParameter[1];
            //param[0] = new SqlParameter("@StockDisposeID", StockDisposeID);

            //try
            //{

            //    ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);

            //    if (ds.Tables[0].Rows.Count > 0)
            //    {
            //        Session["ItemID"] = ds.Tables[0].Rows[0]["ItemID"].ToString();
            //        StockAppID = ds.Tables[0].Rows[0]["StockDisposeID"].ToString();
            //        // txtCurrStock.Text = ds.Tables[0].Rows[0]["Stock"].ToString();
            //        txtdesc.Text = ds.Tables[0].Rows[0]["Description"].ToString();
            //        txtItemNo.Text = ds.Tables[0].Rows[0]["ItemNo"].ToString();
            //        txtRequestDate.Text = ds.Tables[0].Rows[0]["RequestDate"].ToString();
            //        txtQtyDespose.Text = ds.Tables[0].Rows[0]["QtyDispose"].ToString();
            //        ddlReason.SelectedItem.Text = ds.Tables[0].Rows[0]["ReasonName"].ToString();
            //        // txtUOM.Text = ds.Tables[0].Rows[0]["StockUOM"].ToString();
            //        txtUOM1.Text = ds.Tables[0].Rows[0]["DisposeUOM"].ToString();
            //        //ddlstatus.SelectedItem.Text = ds.Tables[0].Rows[0]["Status"].ToString();
            //        ddlWHName.Text = ds.Tables[0].Rows[0]["WHName"].ToString();
            //        Session["WHID"] = ds.Tables[0].Rows[0]["WareHouseID"].ToString();
            //        Session["StockUOMID"] = ds.Tables[0].Rows[0]["StockUOMID"].ToString();
            //        Session["DisposeUOMID"] = ds.Tables[0].Rows[0]["DisposeUOMID"].ToString();
            //    }
            //}
            //catch
            //{
            //    throw;
            //}
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            DataSet resultppr = new DataSet();
            string status, ApproveComment;
            status = ddlstatus.SelectedItem.Text;
            ApproveComment = txtApprove.Text;

            if (ddlstatus.SelectedItem.Text == "Reject the Request")
            {
                stockDispositionApprovalDTO.status = status;
                if (txtApprove.Text != "")
                {
                    stockDispositionApprovalDTO.ApproveComment = txtApprove.Text;
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Enter Approve Comment')", true);
                }

                stockDispositionApprovalDTO.ItemID = Convert.ToInt32(Session["ItemID"].ToString());
                stockDispositionApprovalDTO.StockAppID = Convert.ToInt32(Session["StockSDisposeID"].ToString());
                stockDispositionApprovalDTO.WarehouseNo = Convert.ToInt32(Session["WareHouseID"].ToString());

                resultppr = stockDispositionApprovalPresenter.StockDispositionRequestReject(stockDispositionApprovalDTO);

                if (resultppr != null)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Item has been Rejected SuccessFully')", true);
                    ClereFiled();
                    collapseTwo.Visible = false;
                    fillStockDispose();
                    FillApprovalStockDispositioninGrid();
                    Application.Clear();
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops Some Error Occured!!!')", true);
                    ClereFiled();
                    collapseTwo.Visible = false;
                }
            }
            else
            {
                if (status != "Select")
                {
                    stockDispositionApprovalDTO.status = status;
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Status')", true);
                }
                if (txtApprove.Text != "")
                {
                    stockDispositionApprovalDTO.ApproveComment = txtApprove.Text;
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Enter Approve Comment')", true);
                }
                stockDispositionApprovalDTO.ItemID = Convert.ToInt32(Session["ItemID"].ToString());
                stockDispositionApprovalDTO.StockAppID = Convert.ToInt32(Session["StockSDisposeID"].ToString());
                stockDispositionApprovalDTO.WarehouseNo = Convert.ToInt32(Session["WareHouseID"].ToString());

                resultppr = stockDispositionApprovalPresenter.StockDispositionRequestAprrove(stockDispositionApprovalDTO);


                resultppr = stockDispositionApprovalPresenter.GETMAP(stockDispositionApprovalDTO);

                if (resultppr != null)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Item has been Approved SuccessFully')", true);
                    //ShowSuccessToast("Record has been Approved");
                    ClereFiled();
                    collapseTwo.Visible = false;
                    fillStockDispose();
                    FillApprovalStockDispositioninGrid();
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oopa Some Error Occured')", true);
                    ClereFiled();
                    collapseTwo.Visible = false;
                }
            }
        }

        protected void ClereFiled()
        {
            ddlWHName.Text = "";
            txtItemNo.Text = "";
            txtdesc.Text = "";
            //txtCurrStock.Text = "";
            //txtUOM.Text = "";
            txtQtyDespose.Text = "";
            txtUOM1.Text = "";
            ddlReason.SelectedIndex = 0;
            txtRequestDate.Text = "";
            ddlstatus.SelectedIndex = 0;
            txtApprove.Text = "";
        }
        protected void gvStockDesposeList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (e.Row.Cells[9].Text == "Reject")
            //    e.Row.Visible = false;

            foreach (GridViewRow rw in gvStockDesposeList.Rows)
            {
                Label lblStatus = (Label)rw.FindControl("lblStatus");

                if (lblStatus.Text == "Reject")
                    rw.Visible = false;

            }
        }

    }
}