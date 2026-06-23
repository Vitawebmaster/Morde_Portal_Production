using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.Utility.DataAccessUtility;
using System.Data;
using CEMS.IPresenter;
using CEMS.DTO;
using CEMS.Presenter.Resolver;
using CEMS.WebView.ViewModel;
using System.Web.Services;
using System.Configuration;
using System.Data.SqlClient;
using CEMS.DataAccess;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class StockDispositionRequestForm : System.Web.UI.Page
    {
        StockDispositionApprovalDTO stockDispositionApprovalDTO = new StockDispositionApprovalDTO();
        IStockDespositionApprovePresenter stockDispositionApprovalPresenter = (new Resolver()).ResolverStockDespositionApprovePresenter();
        StockDispositionRequestDataAccess stockDispositionRequestDataAccess = new StockDispositionRequestDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                FillStatus();
                fillReason();
                if (StockDispositionApprovalNew.SDID > 0)
                {
                    GetDetails(StockDispositionApprovalNew.SDID);
                }
            }
        }

        private void GetDetails(int StockDispositionID)
        {
            try
            {
                DataSet ds;
                ds = stockDispositionRequestDataAccess.GetStockDispositionIDDetails(StockDispositionID);
                txtWHName.Text = ds.Tables[0].Rows[0]["WHName"].ToString();
                txtItemNo.Text = ds.Tables[0].Rows[0]["ItemNo"].ToString();
                txtdesc.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                txtQtyDespose.Text = ds.Tables[0].Rows[0]["QtyDispose"].ToString();
                txtUOM1.Text = ds.Tables[0].Rows[0]["StockUOM"].ToString();
                try
                {
                    ddlReason.SelectedValue = ds.Tables[0].Rows[0]["ReasonCodeID"].ToString();
                }
                catch
                {

                }
                txtRequestDate.Text = ds.Tables[0].Rows[0]["RequestDate"].ToString();

                Session["ItemID"] = ds.Tables[0].Rows[0]["ItemID"].ToString();
                Session["StockSDisposeID"] = ds.Tables[0].Rows[0]["StockDisposeID"].ToString();
                Session["WareHouseID"] = ds.Tables[0].Rows[0]["WareHouseID"].ToString();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void fillReason()
        {
            try
            {
                DataSet ds;
                ds = stockDispositionRequestDataAccess.GetReasonCode();
                if (Common.IsValidDataSet(ds))
                {
                    ddlReason.DataSource = ds.Tables[0];
                    ddlReason.DataTextField = "ReasonName";
                    ddlReason.DataValueField = "ReasonID";//ReasonName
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

        private void FillStatus()
        {
            try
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
            catch (Exception)
            {
                throw;
            }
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
                 //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Enter Approve Comment')", true);
                    uscMsgBox1.AddMessage("Please Enter Approve Comment", uscMsgBox.enmMessageType.Attention);
                }

                stockDispositionApprovalDTO.ItemID = Convert.ToInt32(Session["ItemID"].ToString());
                stockDispositionApprovalDTO.StockAppID = Convert.ToInt32(Session["StockSDisposeID"].ToString());
                stockDispositionApprovalDTO.WarehouseNo = Convert.ToInt32(Session["WareHouseID"].ToString());
                stockDispositionApprovalDTO.ReasonCode = Convert.ToString(ddlReason.SelectedValue);
                //----------------------------------------Need----------------------------------------------------------------------
                resultppr = stockDispositionApprovalPresenter.StockDispositionRequestReject(stockDispositionApprovalDTO);
                //--------------------------------------------------------------------------------------------------------------
                if (resultppr != null)
                {
                    ClearFields();
                    Response.Redirect("StockDispositionApprovalNew.aspx");
                    //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Item has been Rejected SuccessFully!!!')", true);
                    uscMsgBox1.AddMessage("item rejected successfully", uscMsgBox.enmMessageType.Success);
                }
                else
                {
                    //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops Some Error Occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured", uscMsgBox.enmMessageType.Error);
                    ClearFields();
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
                    //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Status')", true);
                    uscMsgBox1.AddMessage("Please select status", uscMsgBox.enmMessageType.Attention);
                }
                if (txtApprove.Text != "")
                {
                    stockDispositionApprovalDTO.ApproveComment = txtApprove.Text;
                }
                else
                {
                    //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Enter Approve Comment')", true);
                    uscMsgBox1.AddMessage("Please enter approve comment", uscMsgBox.enmMessageType.Attention);
                }
                stockDispositionApprovalDTO.ItemID = Convert.ToInt32(Session["ItemID"].ToString());
                stockDispositionApprovalDTO.StockAppID = Convert.ToInt32(Session["StockSDisposeID"].ToString());
                stockDispositionApprovalDTO.WarehouseNo = Convert.ToInt32(Session["WareHouseID"].ToString());
                stockDispositionApprovalDTO.ReasonCode = ddlReason.SelectedValue;
                //-------------------------------------------------Need-------------------------------------------------------
                resultppr = stockDispositionApprovalPresenter.StockDispositionRequestAprrove(stockDispositionApprovalDTO);
                resultppr = stockDispositionApprovalPresenter.GETMAP(stockDispositionApprovalDTO);
                //--------------------------------------------------------------------------------------------------------------
                if (resultppr != null)
                {
                    ClearFields();
                    Response.Redirect("StockDispositionApprovalNew.aspx");
                    //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Item has been approved SuccessFully!!!')", true);
                    uscMsgBox1.AddMessage("Item has been approved successfully", uscMsgBox.enmMessageType.Success);
                }
                else
                {
                    //     ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops Some Error Occured')", true);
                    uscMsgBox1.AddMessage("Oops some error occured", uscMsgBox.enmMessageType.Error);
                    ClearFields();
                }
            }
        }

        private void ClearFields()
        {
            txtWHName.Text = "";
            txtItemNo.Text = "";
            txtdesc.Text = "";
            txtQtyDespose.Text = "";
            txtUOM1.Text = "";
            ddlReason.SelectedIndex = -1;
           // ddlReason.Items.Insert(0, "Select");
            txtRequestDate.Text = "";
            ddlstatus.SelectedIndex = -1;
            txtApprove.Text = "";
            Session.Remove("ItemID");
            Session.Remove("StockSDisposeID");
            Session.Remove("WareHouseID");
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            ClearFields();
            Response.Redirect("StockDispositionApprovalNew.aspx");
        }
    }
}