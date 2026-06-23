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
using CEMS.WebView.UserControls;

public partial class Leave_Application : System.Web.UI.Page
{
    Leave_ApplicationDTO leave_ApplicationDTO = new Leave_ApplicationDTO();
    ILeave_ApplicationPresenter leave_ApplicationPresenter = (new Resolver()).ResolverLeave_ApplicationPresenter();
    Leave_ApplicationDataAccess leave_ApplicationDataAccess = new Leave_ApplicationDataAccess();

    string LeaveDays;
    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
    protected void Page_Load(object sender, EventArgs e)
    {
        uscMsgBox1.MsgBoxAnswered += MessageAnswered;
        if (!Page.IsPostBack)
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Leave Application";
            FillDropDown();
            string UName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string Date = System.DateTime.Now.ToString();
            DateTime Dt = DateTime.Parse(Date);
            string ProperDate = Dt.ToString("dd/MM/yyyy");
            txtAppliedDate.Text = ProperDate.ToString();
            txtUID.Text = UID.ToString();
            ShowLeaveBalance();
            if (UID != "")
            {
                DataSet ds = new DataSet();
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@UID", UID);
                param[1] = new SqlParameter("@Operation", "FillGrid");
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_LeaveApplication_Web", param);
                gvCalculateLeave.DataSource = ds;
                gvCalculateLeave.DataBind();
            }
            else
            {
                gvCalculateLeave.DataSource = null;
                gvCalculateLeave.DataBind();
            }
        }
    }

    private void ShowLeaveBalance()
    {
        try
        {
            if (txtName.Text != "")
            {
                DataSet ds = new DataSet();
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@UID", txtUID.Text);
                param[1] = new SqlParameter("@Operation", "FillGrid");
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_LeaveApplication_Web", param);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvCalculateLeave.DataSource = ds;
                    gvCalculateLeave.DataBind();
                    gvCalculateLeave.UseAccessibleHeader = true;
                    gvCalculateLeave.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvCalculateLeave.DataSource = null;
                    gvCalculateLeave.DataBind();
                }
            }
            else
            {
                gvCalculateLeave.DataSource = null;
                gvCalculateLeave.DataBind();
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
    {
        if (e.Answer == uscMsgBox.enmAnswer.OK)
        {
            Response.Redirect("LeaveManagement.aspx");
        }
    }

    private void FillDropDown()
    {
        DataSet ds = leave_ApplicationPresenter.FillDD();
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
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (ddlLeaveTypes.SelectedItem.Text == "Comp Off")
        {
            DataSet dsCompOffCount = leave_ApplicationDataAccess.CheckTotalCompOffBalance(txtUID.Text, ddlLeaveTypes.SelectedValue);
            if (dsCompOffCount.Tables[0] != null && dsCompOffCount.Tables[0].Rows.Count > 0)
            {
                int CompOffCount = Convert.ToInt32(dsCompOffCount.Tables[0].Rows[0]["CompOffCount"].ToString());
                if (CompOffCount >= 6)
                {
                    uscMsgBox1.AddMessage("System Cannot allowed to take comp off your comp off limit is 6.", uscMsgBox.enmMessageType.Info);
                    return;
                }
            }
        }
        if (ddlLeaveTypes.SelectedItem.Text == "LWP")
        {
            InsertLeaveApplication();
            return;
        }
        if (txtLeaveFrom.Text == "" && txtLeaveTo.Text == "")
        {
            leave_ApplicationDTO.txtLeaveFrom = txtLeaveFrom.Text;
            leave_ApplicationDTO.txtLeaveTo = txtLeaveTo.Text;
        }
        else
        {
            string LFrom = txtLeaveFrom.Text;
            DateTime LF = DateTime.Parse(LFrom);
            string ProeprLF = LF.ToString("yyyyMMdd");

            string LTo = txtLeaveTo.Text;
            DateTime LT = DateTime.Parse(LTo);
            string ProeprLT = LT.ToString("yyyyMMdd");
            leave_ApplicationDTO.txtLeaveFrom = ProeprLF;
            leave_ApplicationDTO.txtLeaveTo = ProeprLT;
        }

        leave_ApplicationDTO.UserName = txtName.Text;
        DataSet ds = leave_ApplicationPresenter.CheckData(leave_ApplicationDTO);
        if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
        {
            string FromDate = ds.Tables[0].Rows[0]["Leave_From"].ToString();
            DateTime FDate = DateTime.Parse(FromDate);
            string ProperFromDate = FDate.ToString("dd/MM/yyyy");
            string ToDate = ds.Tables[0].Rows[0]["leave_to"].ToString();
            DateTime TDate = DateTime.Parse(ToDate);
            string ProperToDate = TDate.ToString("dd/MM/yyyy");
            uscMsgBox1.AddMessage("You are already on Leave, between " + ProperFromDate + " to " + ProperToDate + "!!!", uscMsgBox.enmMessageType.Info);

        }
        else
        {
            if (ddlDayType.SelectedItem.Text == "Select")
            {
                uscMsgBox1.AddMessage("Please select Day Type for Leave Application!!!", uscMsgBox.enmMessageType.Attention);
            }
            else if (ddlHalfType.SelectedItem.Text == "Select")
            {
                uscMsgBox1.AddMessage("Please select Day Format Leave Application!!!", uscMsgBox.enmMessageType.Attention);
            }
            else if (txtComment.Text == "")
            {
                uscMsgBox1.AddMessage("Please enter Comment for Leave Application!!!", uscMsgBox.enmMessageType.Attention);
            }

            else
            {
                int i = gvCalculateLeave.Rows.Count;
                if (i == 0)
                {
                    InsertLeaveApplication();
                }
                else
                {
                    if (ddlDayType.SelectedItem.Text == "Half Day")
                    {
                        InsertLeaveApplication();
                    }
                    if (Convert.ToInt32(ddlLeaveTypes.SelectedValue) != 0)
                    {

                        DataSet dsBalance = leave_ApplicationDataAccess.CheckBalance(txtUID.Text);
                        if (dsBalance.Tables[0] != null && dsBalance.Tables[0].Rows.Count > 0)
                        {
                            int count = 0;
                            for (int j = 0; j < dsBalance.Tables[0].Rows.Count; j++)
                            {
                                if (ddlLeaveTypes.SelectedValue == dsBalance.Tables[0].Rows[j]["LeaveType_ID"].ToString())
                                {
                                    Session["Eligible"] = dsBalance.Tables[0].Rows[j]["Eligible"];
                                    Session["Availed"] = dsBalance.Tables[0].Rows[j]["Availed"];
                                    Session["Balance"] = dsBalance.Tables[0].Rows[j]["Balance"];
                                    count++;
                                }
                            }
                            if (count == 1)
                            {
                                if (Convert.ToInt32(Session["Eligible"]) == (Convert.ToInt32(Session["Availed"]) + Convert.ToInt32(Session["Balance"])) && (txtNoOfDays.Text != "" && Convert.ToInt32(txtNoOfDays.Text) != 0) && Convert.ToInt32(txtNoOfDays.Text) <= Convert.ToInt32(Session["Balance"]))
                                {
                                    InsertLeaveApplication();

                                }
                                else
                                {
                                    uscMsgBox1.AddMessage("Insufficient leaves for " + ddlLeaveTypes.SelectedItem.Text + ", Your leave balance is " + Session["Balance"].ToString() + " !!!", uscMsgBox.enmMessageType.Info);
                                    return;
                                }
                            }
                            else
                            {
                                uscMsgBox1.AddMessage("You are not authorised for leave type " + ddlLeaveTypes.SelectedItem.Text, uscMsgBox.enmMessageType.Info);
                                return;
                            }
                        }
                    }

                }
            }
        }
        Session.Remove("Eligible");
        Session.Remove("Availed");
        Session.Remove("Balance");
    }

    private void InsertLeaveApplication()
    {
        Con.Open();
        SqlCommand cmd = new SqlCommand("proc_CEMSRevamp_DML_LeaveApplication_Web", Con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@LeaveType1", ddlLeaveTypes.SelectedItem.Text);
        cmd.Parameters.AddWithValue("@Operation", "ReadLeaveDays");
        SqlDataReader dr = cmd.ExecuteReader();
        if (dr.HasRows == true)
        {
            while (dr.Read())
            {
                LeaveDays = dr["LeaveDays"].ToString();
            }
        }
        Con.Close();
        try
        {
            if (btnSubmit.Text == "Submit")
            {
                leave_ApplicationDTO.txtName = txtName.Text;
                DateTime dt = DateTime.Parse(txtAppliedDate.Text);
                string AppliedDate = dt.ToString("yyyy-MM-dd");
                leave_ApplicationDTO.txtAppliedDate = AppliedDate.ToString();
                leave_ApplicationDTO.txtDesignation = null;
                leave_ApplicationDTO.ddlStatus = ddlStatus.SelectedItem.Text;
                leave_ApplicationDTO.StatusID = ddlStatus.SelectedValue;
                leave_ApplicationDTO.txtLeaveFrom = txtLeaveFrom.Text;
                leave_ApplicationDTO.txtLeaveTo = txtLeaveTo.Text;

                leave_ApplicationDTO.txtNoOfDays = txtNoOfDays.Text;
                leave_ApplicationDTO.ddlDayType = ddlDayType.SelectedItem.Text;
                leave_ApplicationDTO.ddlHalfType = ddlHalfType.SelectedItem.Text;
                leave_ApplicationDTO.ddlLeaveTypes = ddlLeaveTypes.SelectedItem.Text;
                leave_ApplicationDTO.ddlLeaveTypesID = ddlLeaveTypes.SelectedValue;
                leave_ApplicationDTO.txtComment = txtComment.Text;
                leave_ApplicationDTO.LeaveDays = LeaveDays;
                leave_ApplicationDTO.UID = txtUID.Text;
                leave_ApplicationDTO.ShortLeaveFromDate = txtShortLeaveFromDate.Text;
                leave_ApplicationDTO.ShortLeaveToDate = txtShortLeaveToDate.Text;

                leave_ApplicationDTO.ShortLeaveFromTime = "" + txtShortLeaveFromTime.Text + " " + ddlShortLeaveFromTime.Text + "";

                leave_ApplicationDTO.ShortLeaveToTime = "" + txtShortLeaveToTime.Text + " " + ddlShortLeaveToTime.Text + "";

                bool result = leave_ApplicationPresenter.InsLeaveApplication(leave_ApplicationDTO);

                Clearfields();
                EnabledControls();
                ddlLeaveTypes.SelectedItem.Text = "Select";
                uscMsgBox1.AddMessage1("Leave Application has been submitted successfully!!!", uscMsgBox.enmMessageType.Success, true, "");

            }
        }
        catch (Exception)
        {
            throw;
        }
        finally
        {
            Con.Close();
        }
    }

    private void EnabledControls()
    {
        txtLeaveFrom.Enabled = true;
        txtLeaveTo.Enabled = true;
        ddlHalfType.Enabled = true;
        ddlLeaveTypes.Enabled = true;
        ddlLeaveTypes.Visible = true;
        ddlLeaveTypes.SelectedIndex = -1;
    }

    private void Clearfields()
    {

        lblFirstorSecondhalf.Visible = true;
        ddlHalfType.Visible = true;
        ddlStatus.SelectedIndex = -1;
        txtLeaveFrom.Text = "";
        txtLeaveTo.Text = "";
        txtNoOfDays.Text = "";
        ddlDayType.SelectedIndex = -1;
        ddlHalfType.SelectedIndex = -1;
        ddlLeaveTypes.SelectedIndex = -1;
        txtComment.Text = "";
        lblShortLeaveFromDate.Visible = false;
        txtShortLeaveFromDate.Visible = false;
        lblShortLeaveToDate.Visible = false;
        txtShortLeaveToDate.Visible = false;
        txtShortLeaveFromDate.Text = "";
        txtShortLeaveToDate.Text = "";

        lblShortLeaveFromTime.Visible = false;
        txtShortLeaveFromTime.Visible = false;
        txtShortLeaveFromTime.Text = "";
        ddlShortLeaveFromTime.Visible = false;

        lblShortLeaveToTime.Visible = false;
        txtShortLeaveToTime.Visible = false;
        txtShortLeaveToTime.Text = "";
        ddlShortLeaveToTime.Visible = false;
    }

    protected void txtLeaveTo_TextChanged(object sender, EventArgs e)
    {
        ddlDayType.SelectedIndex = -1;
        CountNoOfDays();
    }

    private void CountNoOfDays()
    {
        if (txtLeaveFrom.Text == txtLeaveTo.Text)
        {
            txtNoOfDays.Text = "1";
        }
        else
        {
            string LFrom = txtLeaveFrom.Text;
            DateTime LF = DateTime.Parse(LFrom);
            string ProeprLF = LF.ToString("yyyyMMdd");

            string LTo = txtLeaveTo.Text;
            DateTime LT = DateTime.Parse(LTo);
            string ProeprLT = LT.ToString("yyyyMMdd");
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@LeaveFrom", ProeprLF);
            param[1] = new SqlParameter("@LeaveTo", ProeprLT);
            param[2] = new SqlParameter("@Operation", "NoOfDays");
            ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_LeaveApplication_Web", param);
            txtNoOfDays.Text = ds.Tables[0].Rows[0][0].ToString();
            decimal counter = 0;
            counter = Convert.ToDecimal(txtNoOfDays.Text);
            counter = counter + 1;
            if (counter <= 0)
            {
                uscMsgBox1.AddMessage("Please Select Proper Date Range for taking Leave!!!", uscMsgBox.enmMessageType.Attention);
                txtLeaveFrom.Text = "";
                txtLeaveTo.Text = "";
                txtNoOfDays.Text = "";
            }
            else
            {
                txtNoOfDays.Text = counter.ToString();
            }
        }
    }

    protected void txtName_TextChanged(object sender, EventArgs e)
    {

    }

    protected void ddlDayType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlDayType.SelectedItem.Text == "Half Day")
        {
            ddlLeaveTypes.Visible = false;
            if (txtLeaveFrom.Text == "" & txtLeaveTo.Text == "")
            {
                uscMsgBox1.AddMessage("Please enter Comment for Leave Application!!!", uscMsgBox.enmMessageType.Attention);
                ddlDayType.SelectedIndex = -1;
            }
            else
            {
                FillDayformat();
                txtLeaveTo.Text = txtLeaveFrom.Text;
                ddlHalfType.Enabled = true;
                txtLeaveTo.Enabled = false;
                lblFirstorSecondhalf.Visible = true;
                txtNoOfDays.Text = "0.5";
            }
        }


        else if (ddlDayType.SelectedItem.Text == "Full Day")
        {
            ddlLeaveTypes.Visible = true;
            if (txtLeaveFrom.Text == "" & txtLeaveTo.Text == "")
            {
                uscMsgBox1.AddMessage("Please select date Leave From and Leave To!!!", uscMsgBox.enmMessageType.Attention);
                ddlDayType.SelectedIndex = -1;
            }
            else
            {
                FillDayformat();
                txtLeaveTo.Enabled = true;
                CountNoOfDays();
            }
        }

        else if (ddlDayType.SelectedItem.Text == "Short Leave")
        {
            FillDayformat();
            txtShortLeaveFromDate.Visible = true;
            txtShortLeaveToDate.Visible = true;
            lblShortLeaveFromDate.Visible = true;
            lblShortLeaveToDate.Visible = true;
            lblShortLeaveFromTime.Visible = true;
            txtShortLeaveFromTime.Visible = true;
            lblShortLeaveToTime.Visible = true;
            txtShortLeaveToTime.Visible = true;
            ddlShortLeaveFromTime.Visible = true;
            ddlShortLeaveToTime.Visible = true;
            txtLeaveFrom.Enabled = false;
            txtLeaveTo.Enabled = false;
            ddlHalfType.Enabled = true;
            ddlLeaveTypes.Enabled = false;
            ddlLeaveTypes.SelectedItem.Text = "Short Leave";
            txtLeaveFrom.Text = "";
            txtLeaveTo.Text = "";
        }
        else
        {

            txtShortLeaveFromDate.Text = "";
            txtShortLeaveToDate.Text = "";
            txtShortLeaveFromDate.Visible = false;
            txtShortLeaveToDate.Visible = false;
            lblShortLeaveFromDate.Visible = false;
            lblShortLeaveToDate.Visible = false;
            lblShortLeaveFromTime.Visible = false;
            txtShortLeaveFromTime.Visible = false;
            lblShortLeaveToTime.Visible = false;
            txtShortLeaveToTime.Visible = false;
            ddlShortLeaveFromTime.Visible = false;
            ddlShortLeaveToTime.Visible = false;
            txtLeaveFrom.Enabled = true;
            txtLeaveTo.Enabled = true;
            ddlHalfType.Enabled = true;
            ddlLeaveTypes.Enabled = true;
            ddlLeaveTypes.SelectedIndex = -1;
            txtNoOfDays.Text = "";
            ddlHalfType.Visible = true;
            ddlHalfType.Enabled = true;

        }
    }

    private void FillDayformat()
    {
        leave_ApplicationDTO.DayType = ddlDayType.SelectedItem.Text;
        DataSet ds = leave_ApplicationDataAccess.FillDayFormat(leave_ApplicationDTO.DayType);
        if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
        {
            ddlHalfType.DataSource = ds;
            ddlHalfType.DataTextField = "Day_Format";
            ddlHalfType.DataValueField = "LeaveDayType_ID";
            ddlHalfType.DataBind();
        }
    }

    protected void btnCalculateLeave_Click(object sender, EventArgs e)
    {
    }

    protected void txtShortLeaveFromDate_TextChanged(object sender, EventArgs e)
    {
        txtShortLeaveToDate.Text = txtShortLeaveFromDate.Text;
        txtShortLeaveToDate.Enabled = false;
    }

    protected void txtShortLeaveToDate_TextChanged(object sender, EventArgs e)
    {
        string ShortLeaveFromDate = txtShortLeaveFromDate.Text.Substring(0, 10);
        string ShortLeaveToDate = txtShortLeaveToDate.Text.Substring(0, 10);
        if (ShortLeaveFromDate == ShortLeaveToDate)
        {

        }
        else
        {
            uscMsgBox1.AddMessage("Please Select Proper Date Range for taking short Leave!!!", uscMsgBox.enmMessageType.Attention);
            txtShortLeaveFromDate.Text = "";
            txtShortLeaveToDate.Text = "";
        }
    }

    protected void txtLeaveFrom_TextChanged(object sender, EventArgs e)
    {
        txtLeaveTo.Enabled = true;
        ddlDayType.SelectedIndex = -1;
        txtNoOfDays.Text = "";
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Clearfields();
    }

    protected void ddlHalfType_SelectedIndexChanged(object sender, EventArgs e)
    {
    }

    protected void ddlLeaveTypes_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (ddlLeaveTypes.SelectedItem.Text == "Comp Off")
        {
            if (txtLeaveFrom.Text == "" && txtLeaveTo.Text == "")
            {
                uscMsgBox1.AddMessage("Please select date!!!", uscMsgBox.enmMessageType.Attention);
                return;
            }
            else
            {
                DateTime CurrentDate = Convert.ToDateTime(System.DateTime.Now.ToString());
                string LeaveFrom = txtLeaveFrom.Text;
                DateTime CompOffLeaveFrom = DateTime.Parse(LeaveFrom);
                string ProperCompOffLeaveFrom = CompOffLeaveFrom.ToString("dd M yyyy 23:59:59.999");

                string LeaveTo = txtLeaveTo.Text;
                DateTime CompOffLeaveTo = DateTime.Parse(LeaveTo);
                string ProperCompOffLeaveTo = CompOffLeaveTo.ToString("dd M yyyy 23:59:59.999");

                if (Convert.ToDateTime(CurrentDate) <= Convert.ToDateTime(ProperCompOffLeaveFrom) || Convert.ToDateTime(CurrentDate) <= Convert.ToDateTime(ProperCompOffLeaveTo))
                {
                    uscMsgBox1.AddMessage("Invalid Date for Comp Off, Please select previous date!!!", uscMsgBox.enmMessageType.Attention);
                    return;
                }
            }
        }
        else
        {
            CountNoOfDays();
        }
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("LeaveManagement.aspx");
    }

    protected void imgHelp_Click1(object sender, ImageClickEventArgs e)
    {
        Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "LeaveManagementHelp.aspx"));
    }
}