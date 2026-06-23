using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using CEMS.DTO;
using System.Configuration;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using CEMS.DataAccess;
using System.Net;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class LeaveManagement : System.Web.UI.Page
    {
        Leave_ApplicationDTO leave_ApplicationDTO = new Leave_ApplicationDTO();
        LeaveManagementDataAccess leaveManagementDataAccess = new LeaveManagementDataAccess();
        MyLeaveRequestDataAccess myLeaveRequestDataAccess = new MyLeaveRequestDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Leave Management";
                string UName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                Session["UserID"] = UID.ToString();
                lblUSerName.Text = UName;
                //lblDesignation.Text = "";
                ShowLeaveInfo(UID);
                ShowMyLeaveRequest(UID);
            }
        }

        private void ShowMyLeaveRequest(string uID)
        {
            try
            {
                DataSet ds = leaveManagementDataAccess.MyLeaveRequest(uID);
                if (Common.IsValidDataSet(ds))
                {
                    gvLeaveRequest.DataSource = ds;
                    gvLeaveRequest.DataBind();
                }
                else
                {
                    gvLeaveRequest.DataSource = null;
                    gvLeaveRequest.DataBind();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void ShowLeaveInfo(string uID)
        {
            try
            {
                DataSet ds = leaveManagementDataAccess.LeaveInfo(uID);
                if (Common.IsValidDataSet(ds))
                {
                    gvLeaveInfo.DataSource = ds;
                    gvLeaveInfo.DataBind();
                }
                else
                {
                    gvLeaveInfo.DataSource = null;
                    gvLeaveInfo.DataBind();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void imgHelp_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "LeaveManagementHelp.aspx"));
        }

        protected void gvLeaveRequest_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            Control ctrl = e.CommandSource as Control;
            if (ctrl != null)
            {
                GridViewRow gvFill = ctrl.Parent.NamingContainer as GridViewRow;
                Label LeaveID = (Label)gvFill.FindControl("lblLeaveID");
                Label Status = (Label)gvFill.FindControl("lblStatus");

                try
                {
                    if (LeaveID.ToString() != "")
                    {
                        //Response.Redirect("Leave_Approval.aspx?LeaveID=" + LeaveID.Text);
                        bool result = leaveManagementDataAccess.UpdateLeaveStatus(LeaveID.Text, Status.Text);
                        if(result== true)
                        {
                            uscMsgBox1.AddMessage("Leave id "+ LeaveID.Text + " has been canceled successfully.", uscMsgBox.enmMessageType.Success);
                        }
                        ShowMyLeaveRequest(Session["UserID"].ToString());
                    }
                }
                catch
                {
                    throw;
                }
            }
        }

        protected void gvLeaveRequest_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");

                if (lblStatus.Text == "Rejected" || lblStatus.Text=="Cancel")
                {
                    lnkEdit.Visible = false;
                }

            }
        }
    }
}