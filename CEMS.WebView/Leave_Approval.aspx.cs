using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using CEMS.DataAccess;
using CEMS.WebView.UserControls;

public partial class Leave_Approval : System.Web.UI.Page
{
    Leave_ApprovalDTO leave_ApprovalDTO = new Leave_ApprovalDTO();
    ILeave_ApprovalPresenter leave_ApprovalPresenter = (new Resolver()).ResolverILeave_ApprovalPresenter();
    Leave_ApprovalDataAccess LAD = new Leave_ApprovalDataAccess();

    protected void Page_Load(object sender, EventArgs e)
    {
        uscMsgBox1.MsgBoxAnswered += MessageAnswered1;
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["LeaveID"] != null)
            {
                if (Convert.ToInt32(Request.QueryString["LeaveID"].ToString()) > 0)
                {
                    int LeaveID = Convert.ToInt32(Request.QueryString["LeaveID"].ToString());
                    Session["LeaveID"] = LeaveID.ToString();
                    FillDropDown();
                    DataSet ds = leave_ApprovalPresenter.FillDataInControls(LeaveID.ToString());

                    txtName.Text = ds.Tables[0].Rows[0]["Name"].ToString();
                    txtUID.Text = ds.Tables[0].Rows[0]["USER_ID"].ToString();
                    txtAppliedDate.Text = ds.Tables[0].Rows[0]["Leave_Applied_Date"].ToString();
                    ddlStatus.SelectedItem.Text = ds.Tables[0].Rows[0]["Leave_Status"].ToString();
                    txtLeaveFrom.Text = ds.Tables[0].Rows[0]["Leave_From"].ToString();
                    txtLeaveTo.Text = ds.Tables[0].Rows[0]["Leave_To"].ToString();
                    txtNoOfDays.Text = ds.Tables[0].Rows[0]["NoOfDays"].ToString();
                    ddlDayType.SelectedItem.Text = ds.Tables[0].Rows[0]["Type"].ToString();
                    ddlHalfType.SelectedItem.Text = ds.Tables[0].Rows[0]["Leave_Half"].ToString();
                    ddlLeaveTypes.SelectedItem.Text = ds.Tables[0].Rows[0]["Leave_Type"].ToString();
                    try
                    {
                        ddlLeaveTypes.SelectedValue = ds.Tables[0].Rows[0]["LeaveType_ID"].ToString();
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                    if (ddlLeaveTypes.SelectedItem.Text == "Short Leave")
                    {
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

                    else
                    {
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
                    txtComment.Text = ds.Tables[0].Rows[0]["Comments"].ToString();
                    txtShortLeaveFromDate.Text = ds.Tables[0].Rows[0]["ShortLeaveFromDate"].ToString();
                    txtShortLeaveFromTime.Text = ds.Tables[0].Rows[0]["ShortLeaveFromTime"].ToString();
                    txtShortLeaveToDate.Text = ds.Tables[0].Rows[0]["ShortLeaveToDate"].ToString();
                    txtShortLeaveToTime.Text = ds.Tables[0].Rows[0]["ShortLeaveToTime"].ToString();
                }
            }
        }
    }
    public void MessageAnswered1(object sender, uscMsgBox.MsgBoxEventArgs e)
    {
        if (e.Answer == uscMsgBox.enmAnswer.OK)
        {
            Response.Redirect("LeaveApprovalNew.aspx");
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

    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("LeaveApprovalNew.aspx");
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (ddlMngrStatus.SelectedItem.Text == "Select")
        {
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Status!!!!')", true);
            //MessageBox.Show("Please Select Status!!!!");
            uscMsgBox1.AddMessage("Please Select Status!!!!", uscMsgBox.enmMessageType.Attention);
        }
        else if (TxtManagerComment.Text == "")
        {
            //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Enter Comment')", true);
            uscMsgBox1.AddMessage("Please Enter Comment", uscMsgBox.enmMessageType.Attention);
        }
        else
        {
            try
            {
                leave_ApprovalDTO.LeaveID = Session["LeaveID"].ToString();
                string LID = Session["LeaveID"].ToString();
                leave_ApprovalDTO.MngrStatus = ddlMngrStatus.SelectedItem.Text;
                leave_ApprovalDTO.LeaveStatusID = ddlMngrStatus.SelectedValue;
                leave_ApprovalDTO.ManagerComment = TxtManagerComment.Text;

                if (ddlMngrStatus.SelectedItem.Text == "Approved" && ddlStatus.SelectedItem.Text == "Applied")
                {
                    bool result = leave_ApprovalPresenter.UpdateManagerStatus(leave_ApprovalDTO);
                }

                if (ddlStatus.SelectedItem.Text == "Cancel" && ddlMngrStatus.SelectedItem.Text == "Approved")
                {
                    leave_ApprovalDTO.LeaveType_ID = ddlLeaveTypes.SelectedValue;
                    leave_ApprovalDTO.UserId = txtUID.Text;
                    leave_ApprovalDTO.LeaveID = Session["LeaveID"].ToString();
                    bool result1 = LAD.CancelLeave(leave_ApprovalDTO);
                }
                if (ddlStatus.SelectedItem.Text == "Cancel" && ddlMngrStatus.SelectedItem.Text == "Cancel")
                {
                    uscMsgBox1.AddMessage("This Leave Cancelled by user please Approve this leave.", uscMsgBox.enmMessageType.Attention);
                    return;
                }

                if (ddlStatus.SelectedItem.Text == "Applied" && ddlMngrStatus.SelectedItem.Text=="Cancel")
                {
                    leave_ApprovalDTO.LeaveType_ID = ddlLeaveTypes.SelectedValue;
                    leave_ApprovalDTO.UserId = txtUID.Text;
                    leave_ApprovalDTO.LeaveID = Session["LeaveID"].ToString();
                    bool result1 = LAD.CancelLeave(leave_ApprovalDTO);
                }

                if (ddlMngrStatus.SelectedItem.Text == "Rejected")
                {
                    leave_ApprovalDTO.LeaveType_ID = ddlLeaveTypes.SelectedValue;
                    leave_ApprovalDTO.UserId = txtUID.Text;
                    leave_ApprovalDTO.LeaveID = Session["LeaveID"].ToString();
                    bool result1 = leave_ApprovalPresenter.UpdateLeaveCount(leave_ApprovalDTO);
                    bool result = leave_ApprovalPresenter.UpdateManagerStatus(leave_ApprovalDTO);
                }
                VisibleFalseControls();
                uscMsgBox1.AddMessage1("Record updated successfully!!!!", uscMsgBox.enmMessageType.Success,true,"");
                ClearFields();


            }
            catch (Exception)
            {
                throw;
            }
        }
    }

    private void VisibleFalseControls()
    {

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

    private void ClearFields()
    {
        TxtManagerComment.Text = "";
        ddlMngrStatus.SelectedIndex = -1;
        Session.Remove("LeaveID");
    }

    
}