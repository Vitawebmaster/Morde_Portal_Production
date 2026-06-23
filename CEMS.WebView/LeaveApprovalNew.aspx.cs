using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Data.OleDb;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using CEMS.DataAccess;

namespace CEMS.WebView
{
    public partial class LeaveApprovalNew : System.Web.UI.Page
    {
        Leave_ApprovalDTO leave_ApprovalDTO = new Leave_ApprovalDTO();
        ILeave_ApprovalPresenter leave_ApprovalPresenter = (new Resolver()).ResolverILeave_ApprovalPresenter();
        Leave_ApprovalDataAccess leave_ApprovalDataAccess = new Leave_ApprovalDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {
                string UName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                FillGrid();
                ApproveMAnager(UID);
                FillGridCompOffApproval();
                divAdminExpenseManagement.Visible = false;
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Leave Approval";
            }
        }

        private void FillGridCompOffApproval()
        {
            string UserId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            DataSet ds = leave_ApprovalDataAccess.FillDatainGridCompOffApproval(UserId);

            if (Common.IsValidDataSet(ds))
            {
                gvCompOffApproval.DataSource = ds;
                gvCompOffApproval.DataBind();
                gvCompOffApproval.UseAccessibleHeader = true;
                gvCompOffApproval.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            else
            {
                gvCompOffApproval.DataSource = null;
                gvCompOffApproval.DataBind();
            }
        }

        private void ApproveMAnager(string UId)
        {
            try
            {
                DataSet ds = leave_ApprovalDataAccess.ApproveMAnager(UId);
                if (Common.IsValidDataSet(ds))
                {
                    gvapprove.DataSource = ds;
                    gvapprove.DataBind();
                    gvapprove.UseAccessibleHeader = true;
                    gvapprove.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvapprove.DataSource = null;
                    gvapprove.DataBind();
                }
                ds = null;
                leave_ApprovalPresenter = null;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void FillGrid()
        {
            string UserId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            DataSet ds = leave_ApprovalPresenter.FillDatainGrid(UserId);

            if (Common.IsValidDataSet(ds))
            {
                gvLeaveApproval.DataSource = ds;
                gvLeaveApproval.DataBind();
                gvLeaveApproval.UseAccessibleHeader = true;
                gvLeaveApproval.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            else
            {
                gvLeaveApproval.DataSource = null;
                gvLeaveApproval.DataBind();
            }
        }

        private void FillDropDown()
        {
            DataSet ds = leave_ApprovalPresenter.FillDD();
            //SqlParameter[] param = new SqlParameter[1];
            //param[0] = new SqlParameter("@Operation", "FillDropDown");
            //ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_LeaveApproval_Web", param);

            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlStatus.DataSource = ds.Tables[0];
                ddlStatus.DataTextField = "Leave_Status";
                ddlStatus.DataValueField = "Leave_Status_Id";
                ddlStatus.DataBind();
            }

            if (ds.Tables[1].Rows.Count > 0)
            {
                ddlDayType.DataSource = ds.Tables[1];
                ddlDayType.DataTextField = "Day_Type";
                ddlDayType.DataValueField = "LeaveDayType_ID";
                ddlDayType.DataBind();
            }

            if (ds.Tables[2].Rows.Count > 0)
            {
                ddlHalfType.DataSource = ds.Tables[2];
                ddlHalfType.DataTextField = "HalfType";
                ddlHalfType.DataValueField = "LeaveHalfType_ID";
                ddlHalfType.DataBind();
            }

            if (ds.Tables[3].Rows.Count > 0)
            {
                ddlLeaveTypes.DataSource = ds.Tables[3];
                ddlLeaveTypes.DataTextField = "TypeOfLeave";
                ddlLeaveTypes.DataValueField = "LeaveType_ID";
                ddlLeaveTypes.DataBind();
            }

            if (ds.Tables[4].Rows.Count > 0)
            {
                ddlMngrStatus.DataSource = ds.Tables[4];
                ddlMngrStatus.DataTextField = "Leave_Status";
                ddlMngrStatus.DataValueField = "Leave_Status_Id";
                ddlMngrStatus.DataBind();
            }

        }

        protected void gvLeaveApproval_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            Control ctrl = e.CommandSource as Control;
            if (ctrl != null)
            {
                GridViewRow gvFill = ctrl.Parent.NamingContainer as GridViewRow;
                Label LeaveID = (Label)gvFill.FindControl("lblLeaveID");
                try
                {
                    Response.Redirect("Leave_Approval.aspx?LeaveID=" + LeaveID.Text);
                }
                catch
                {
                    throw;
                }
            }
        }

        private void VisibleTrueControls()
        {
            lblName.Visible = true;
            txtName.Visible = true;
            txtAppliedDate.Visible = true;
            txtLeaveID.Visible = true;
            //txtDesignation.Visible = true;
            ddlStatus.Visible = true;
            txtLeaveFrom.Visible = true;
            txtLeaveTo.Visible = true;
            txtNoOfDays.Visible = true;
            ddlDayType.Visible = true;
            ddlHalfType.Visible = true;
            ddlLeaveTypes.Visible = true;
            txtComment.Visible = true;
            lblLeaveID.Visible = true;
            lblAppliedDate.Visible = true;
            //lblDesignation.Visible = true;
            lblStatus.Visible = true;
            lblLeaveFrom.Visible = true;
            lblLeaveTo.Visible = true;
            lblNoOfDays.Visible = true;
            lblDayType.Visible = true;
            lblHalfType.Visible = true;
            lblLeaveTypes.Visible = true;
            lblComment.Visible = true;
            btnUpdate.Visible = true;
            btnCancel.Visible = true;

            lblMngrStatus.Visible = true;
            ddlMngrStatus.Visible = true;
            lblManagerComment.Visible = true;
            TxtManagerComment.Visible = true;

            txtShortLeaveFromDate.Visible = true;
            txtShortLeaveFromTime.Visible = true;
            //ddlShortLeaveFromTime.Visible = true;

            txtShortLeaveToDate.Visible = true;
            txtShortLeaveToTime.Visible = true;
            //ddlShortLeaveToTime.Visible = true;

            lblShortLeaveFromDate.Visible = true;
            lblShortLeaveFromTime.Visible = true;
            lblShortLeaveToDate.Visible = true;
            lblShortLeaveToTime.Visible = true;
        }

        private void LeaveBalace()
        {
            //DataSet dsLeaveBalace = new DataSet();
            //SqlParameter[] param = new SqlParameter[2];
            //param[0] = new SqlParameter("@txtName", txtName.Text);
            //param[1] = new SqlParameter("@Operation", "LeaveBalace");
            //dsLeaveBalace = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_LeaveApproval_Web", param);
            //gvLeaveBalace.DataSource = dsLeaveBalace;
            //gvLeaveBalace.DataBind();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {

        }

        private void ClearFields()
        {
            TxtManagerComment.Text = "";
            ddlMngrStatus.SelectedIndex = -1;
        }

        protected void btnShowDetails_Click(object sender, EventArgs e)
        {
            //LeaveBalace();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            VisibleFalseControls();
        }

        private void VisibleFalseControls()
        {
            lblUserLeaveApplication.Visible = false;
            lblManagerApproval.Visible = false;
            lblName.Visible = false;
            txtName.Visible = false;
            txtAppliedDate.Visible = false;
            txtLeaveID.Visible = false;
            //txtDesignation.Visible = false;
            ddlStatus.Visible = false;
            txtLeaveFrom.Visible = false;
            txtLeaveTo.Visible = false;
            txtNoOfDays.Visible = false;
            ddlDayType.Visible = false;
            ddlHalfType.Visible = false;
            ddlLeaveTypes.Visible = false;
            txtComment.Visible = false;
            lblLeaveID.Visible = false;
            lblAppliedDate.Visible = false;
            //lblDesignation.Visible = false;
            lblStatus.Visible = false;
            lblLeaveFrom.Visible = false;
            lblLeaveTo.Visible = false;
            lblNoOfDays.Visible = false;
            lblDayType.Visible = false;
            lblHalfType.Visible = false;
            lblLeaveTypes.Visible = false;
            lblComment.Visible = false;
            btnCancel.Visible = false;
            btnUpdate.Visible = false;
            lblMngrStatus.Visible = false;
            ddlMngrStatus.Visible = false;
            lblManagerComment.Visible = false;
            TxtManagerComment.Visible = false;

            txtShortLeaveFromDate.Visible = false;
            txtShortLeaveFromTime.Visible = false;
            //ddlShortLeaveFromTime.Visible = false;

            txtShortLeaveToDate.Visible = false;
            txtShortLeaveToTime.Visible = false;
            //ddlShortLeaveToTime.Visible = false;

            lblShortLeaveFromDate.Visible = false;
            lblShortLeaveFromTime.Visible = false;
            lblShortLeaveToDate.Visible = false;
            lblShortLeaveToTime.Visible = false;
        }

        protected void gvCompOffApproval_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            Control ctrl = e.CommandSource as Control;
            if (ctrl != null)
            {
                GridViewRow gvFill = ctrl.Parent.NamingContainer as GridViewRow;
                Label lblCompOffID = (Label)gvFill.FindControl("lblCompOffID");
                Label lblNoOfDays = (Label)gvFill.FindControl("lblNoOfDays");
                Label lblUserId = (Label)gvFill.FindControl("lblUserId");

                leave_ApprovalDTO.CompOffID = lblCompOffID.Text;
                leave_ApprovalDTO.NoOfDays = lblNoOfDays.Text;
                leave_ApprovalDTO.UserId = lblUserId.Text;

                try
                {
                    if (e.CommandName == "Approve")
                    {
                        leave_ApprovalDTO.Status = "3";
                        //DataSet ds = leave_ApprovalDataAccess.GetCompOffNoOfdays(leave_ApprovalDTO);
                        //if (Common.IsValidDataSet(ds))
                        //{
                        //    decimal Value = Convert.ToDecimal(ds.Tables[0].Rows[0]["LeaveDays"].ToString());
                        //}
                        bool result1 = leave_ApprovalDataAccess.UpdateCompOff(leave_ApprovalDTO);
                        if (result1 == true)
                        {
                            FillGridCompOffApproval();
                        }
                    }
                    else
                    {
                        leave_ApprovalDTO.Status = "4";
                        bool result1 = leave_ApprovalDataAccess.RejectCompOff(leave_ApprovalDTO);
                        if (result1 == true)
                        {
                            FillGridCompOffApproval();
                        }
                    }
                }
                catch
                {
                    throw;
                }
            }
        }

        protected void gvCompOffApproval_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label Status = (Label)e.Row.FindControl("lblStatus");
                LinkButton lnkApprove = (LinkButton)e.Row.FindControl("lnkApprove");
                LinkButton lnkReject = (LinkButton)e.Row.FindControl("lnkReject");

                if (Status.Text == "Approved"|| Status.Text=="Rejected")
                {
                    lnkApprove.Visible = false;
                    lnkReject.Visible = false;
                }
                else
                {
                    lnkApprove.Visible = true;
                    lnkReject.Visible = true;
                }
            }
        }
    }
}