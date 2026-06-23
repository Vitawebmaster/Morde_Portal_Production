using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Configuration;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;

public partial class AdavaceRequestPaymentStatus : System.Web.UI.Page
{
    AdavaceRequestPaymentStatusDTO adavaceRequestPaymentStatusDTO = new AdavaceRequestPaymentStatusDTO();
    IAdavaceRequestPaymentStatusPresenter adavaceRequestPaymentStatusPresenter = (new Resolver()).ResolverAdavaceRequestPaymentStatusPresenter();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            string UName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
            txtUserName.Text = UName.ToString();
            FillGrid();
            SetData();
        }
    }

    private void SetData()
    {

        Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
        lblPagetitle.Text = "Advance Payment Request Status";
    }
    private void FillGrid()
    {
        try
        {
            //AdavaceRequestPaymentStatusManager obj = new AdavaceRequestPaymentStatusManager();
            DataSet ds = adavaceRequestPaymentStatusPresenter.FillDataGrid();
            if (Common.IsValidDataSet(ds))
            {
                gvPaymentStaus.DataSource = ds;
                gvPaymentStaus.DataBind();
            }
            else
            {
                gvPaymentStaus.DataSource = null;
                gvPaymentStaus.DataBind();
            }
            ds = null;
            adavaceRequestPaymentStatusPresenter = null;
        }
        catch (Exception)
        {
            throw;
        }
    }

    private void ShowSuccessToast(string Message)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm(); ShowSuccessToast('" + Message + "');", true);
    }
    protected void gvPaymentStaus_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        VisibleTrueControls();
        FillDataInDropDown();
        try
        {
            Control ctrl = e.CommandSource as Control;
            if (ctrl != null)
            {
                GridViewRow gvRow1 = ctrl.Parent.NamingContainer as GridViewRow;
                Label AdvReqID = (Label)gvRow1.FindControl("lblAdvanceRequestId");
                hfAdvReqId1.Value = AdvReqID.Text;
                adavaceRequestPaymentStatusDTO.AdvReqId = AdvReqID.Text;
                DataSet ds = new DataSet();
                //DataSet ds = adavaceRequestPaymentStatusPresenter.AddDataInControls(adavaceRequestPaymentStatusDTO);
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@AdvReqId", AdvReqID.Text);
                param[1] = new SqlParameter("@Operation", "FillDataInControlsPaymentStatus");
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);

                txtName.Text = ds.Tables[0].Rows[0]["User_Name"].ToString();
                txtDate.Text = ds.Tables[0].Rows[0]["Date"].ToString();
                txtAdvanceAmmountRequest.Text = ds.Tables[0].Rows[0]["AdvAmmountRequest"].ToString();
                ddlStatus.SelectedItem.Text = ds.Tables[0].Rows[0]["Status"].ToString();
                txtReasonforAdvanced.Text = ds.Tables[0].Rows[0]["ReasonforAdvanced"].ToString();
                ddlMngrStatus.SelectedItem.Text = ds.Tables[0].Rows[0]["Manager_Status"].ToString();
                TxtManagerComment.Text = ds.Tables[0].Rows[0]["Manager_Comment"].ToString();
            }
        }
        catch (Exception)
        {

            throw;
        }
        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
    }

    private void VisibleTrueControls()
    {
        lblFinancAppforPayStat.Visible = true;
        lblMngrAppforPaymentStatus.Visible = true;
        lblAdvReqPayStat.Visible = true;
        lblName.Visible = true;
        txtName.Visible = true;
        lblDate.Visible = true;
        txtDate.Visible = true;
        lblAdvanceAmmountRequest.Visible = true;
        txtAdvanceAmmountRequest.Visible = true;
        lblStatus.Visible = true;
        ddlStatus.Visible = true;
        lblReasonforAdvanced.Visible = true;
        txtReasonforAdvanced.Visible = true;
        lblMngrStatus.Visible = true;
        ddlMngrStatus.Visible = true;
        lblManagerComment.Visible = true;
        TxtManagerComment.Visible = true;
        lblFinancialStatus.Visible = true;
        ddlFinancialStatus.Visible = true;
        lblfinanceamount.Visible = true;
        txtfinanceamount.Visible = true;
        lblFinancialComment.Visible = true;
        txtFinancialComment.Visible = true;
        btnUpdate.Visible = true;
        btnCancel.Visible = true;
        btnUpdate.Visible = true;
        btnUpdate.Visible = true;
    }

    private void FillDataInDropDown()
    {
        try
        {
            //AdavaceRequestPaymentStatusManager obj = new AdavaceRequestPaymentStatusManager();
            DataSet ds = adavaceRequestPaymentStatusPresenter.FillDataInDropDown();
            if (Common.IsValidDataSet(ds))
            {

                ddlStatus.DataValueField = ds.Tables[1].Columns["Advanced_Req_Status_ID"].ToString();
                ddlStatus.DataTextField = ds.Tables[1].Columns["Advanced_Req_Status"].ToString();
                ddlStatus.DataSource = ds.Tables[1];
                ddlStatus.DataBind();

                ddlMngrStatus.DataValueField = ds.Tables[3].Columns["Advanced_Req_Status_ID"].ToString();
                ddlMngrStatus.DataTextField = ds.Tables[3].Columns["Advanced_Req_Status"].ToString();
                ddlMngrStatus.DataSource = ds.Tables[3];
                ddlMngrStatus.DataBind();

                ddlFinancialStatus.DataValueField = ds.Tables[3].Columns["Advanced_Req_Status_ID"].ToString();
                ddlFinancialStatus.DataTextField = ds.Tables[3].Columns["Advanced_Req_Status"].ToString();
                ddlFinancialStatus.DataSource = ds.Tables[3];
                ddlFinancialStatus.DataBind();
            }
            else
            {
                ddlStatus.DataSource = null;
                ddlMngrStatus.DataSource = null;
            }
            ds = null;
            adavaceRequestPaymentStatusPresenter = null;
        }
        catch (Exception)
        {

            throw;
        }
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            if (btnUpdate.Text == "Update")
            {
                if (ddlFinancialStatus.SelectedItem.Text == "Select")
                {
                    //ShowSuccessToast("Please select Status First!!!");
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Please select Status First!!!')", true);
                }
                else if (txtFinancialComment.Text == "")
                {
                    //ShowSuccessToast("Please enter comment!!!");
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Please enter comment!!!')", true);
                }
                else if (txtfinanceamount.Text == "")
                {
                    //ShowSuccessToast("Please enter Amount!!!");
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Please enter Amount!!!')", true);
                }
                else
                {
                    //Page.ClientScript.RegisterStartupScript(this.GetType(), null, "getvalue();", true);
                    //string AdvReqId = hfAdvReqId1.Value;
                    adavaceRequestPaymentStatusDTO.AdvReqId = hfAdvReqId1.Value;
                    adavaceRequestPaymentStatusDTO.FinanceStatus = ddlFinancialStatus.SelectedItem.Text;
                    adavaceRequestPaymentStatusDTO.FinanceAmount = txtfinanceamount.Text;
                    adavaceRequestPaymentStatusDTO.FinanceComment = txtFinancialComment.Text;
                    adavaceRequestPaymentStatusDTO.FinanceStatusID = ddlFinancialStatus.Text;
                    //AdavaceRequestPaymentStatusManager obj = new AdavaceRequestPaymentStatusManager();
                    bool result = adavaceRequestPaymentStatusPresenter.UpdateManagerPaymentStatus(adavaceRequestPaymentStatusDTO);
                    //AdvReqId, ddlFinancialStatus.SelectedItem.Text, txtfinanceamount.Text, txtFinancialComment.Text, ddlFinancialStatus.Text
                    if (result == true)
                    {
                        //ShowSuccessToast("Financial status is " + ddlFinancialStatus.SelectedItem.Text + " and updated successfully!!!!");
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Financial status is " + ddlFinancialStatus.SelectedItem.Text + " and updated successfully!!!')", true);
                        FillGrid();
                        ClearFields();
                        VisibleFalseControls();
                        //upRM.Update();
                    }
                    else
                    {
                        //ShowSuccessToast("Oops some error occured");
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);

                        //FillGrid();
                        //upRM.Update();
                    }
                }
            }
        }
        catch (Exception)
        {

            throw;
        }
    }

    private void ClearFields()
    {
        //TxtManagerComment.Text = "";
        //ddlMngrStatus.SelectedIndex = -1;
        //hfAdvReqId1.Value = "";
        ddlFinancialStatus.SelectedIndex = -1;
        txtfinanceamount.Text = "";
        txtFinancialComment.Text = "";
        hfAdvReqId1.Value = "";
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ClearFields();
        VisibleFalseControls();
    }

    private void VisibleFalseControls()
    {
        lblFinancAppforPayStat.Visible = false;
        lblMngrAppforPaymentStatus.Visible = false;
        lblAdvReqPayStat.Visible = false;
        lblName.Visible = false;
        txtName.Visible = false;
        lblDate.Visible = false;
        txtDate.Visible = false;
        lblAdvanceAmmountRequest.Visible = false;
        txtAdvanceAmmountRequest.Visible = false;
        lblStatus.Visible = false;
        ddlStatus.Visible = false;
        lblReasonforAdvanced.Visible = false;
        txtReasonforAdvanced.Visible = false;
        lblMngrStatus.Visible = false;
        ddlMngrStatus.Visible = false;
        lblManagerComment.Visible = false;
        TxtManagerComment.Visible = false;
        lblFinancialStatus.Visible = false;
        ddlFinancialStatus.Visible = false;
        lblfinanceamount.Visible = false;
        txtfinanceamount.Visible = false;
        lblFinancialComment.Visible = false;
        txtFinancialComment.Visible = false;
        btnUpdate.Visible = false;
        btnCancel.Visible = false;
        btnUpdate.Visible = false;
        btnUpdate.Visible = false;
    }
}