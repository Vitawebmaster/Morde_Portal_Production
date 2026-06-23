using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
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
using System.Configuration;

public partial class AdvanceRequest : System.Web.UI.Page
{
    AdvanceRequestDTO advanceRequestDTO = new AdvanceRequestDTO();
    IAdvanceRequestPresenter advanceRequestPresenter = (new Resolver()).ResolverAdvanceRequestPresenter();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            string UName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
            txtName.Text = UName.ToString();
            //txtDate.Text = Convert.ToString(System.DateTime.Now.ToShortDateString());
            string Date = System.DateTime.Now.ToString();
            DateTime Dt = DateTime.Parse(Date);
            string ProperDate = Dt.ToString("dd MMM yyyy");
            txtDate.Text = ProperDate.ToString();
            FillDataInDropDown();
            SetData();
         //   fillGrid();
            //FillTourType();
            //    fillGrid();

            //FillGridApproveReject();
        }
    }

    private void SetData()
    {

        Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
        lblPagetitle.Text = "Advance Request";
    }
    private void fillGrid()
    {
        try {
            DataSet ds = advanceRequestPresenter.fillGrid1();
            if (Common.IsValidDataSet(ds))
            {
                gvAdvanceRequest.DataSource = ds;
                gvAdvanceRequest.DataBind();
            }
            else
            {
                gvAdvanceRequest.DataSource = null;
                gvAdvanceRequest.DataBind();
            }
        }
        catch
        {
            throw;
        }

    }


    private void FillTourType()
    {
       
    }

    //private void FillGridApproveReject()
    //{
    //    try
    //    {
    //        AdvanceRequestManager obj = new AdvanceRequestManager();
    //        DataSet ds = obj.FillDataGrid();
    //        if (Common.IsValidDataSet(ds))
    //        {
    //            gvFillGridApproveReject.DataSource = ds;
    //            gvFillGridApproveReject.DataBind();
    //        }
    //        else
    //        {
    //            gvFillGridApproveReject.DataSource = null;
    //            gvFillGridApproveReject.DataBind();
    //        }
    //        ds = null;
    //        obj = null;
    //    }
    //    catch (Exception)
    //    {
    //        throw;
    //    }
    //}
    private void ShowSuccessToast(string Message)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm(); ShowSuccessToast('" + Message + "');", true);
    }

    private void FillDataInDropDown()
    {
        try
        {
            //AdvanceRequestManager obj = new AdvanceRequestManager();
            DataSet ds = advanceRequestPresenter.FillDataInDropDown();
            if (Common.IsValidDataSet(ds))
            {

                ddlStatus.DataValueField = ds.Tables[0].Columns["Advanced_Req_Status_ID"].ToString();
                ddlStatus.DataTextField = ds.Tables[0].Columns["Advanced_Req_Status"].ToString();
                ddlStatus.DataSource = ds;
                ddlStatus.DataBind();
                //ddlTourType.DataValueField=ds.Tables[4].Columns["ID"].ToString();
                //ddlTourType.DataTextField = ds.Tables[4].Columns["TourDescription"].ToString();
                //ddlTourType.DataSource = ds.Tables[4];
                //ddlTourType.DataBind();
                //ddlTourType.Items.Insert(0, "Select");
            }
            else
            {
                ddlStatus.DataSource = null;

            }
            ds = null;
            advanceRequestPresenter = null;
        }
        catch (Exception)
        {

            throw;
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        //AdvanceRequestManager obj = new AdvanceRequestManager();
        if (btnSubmit.Text == "Submit")
        {
            //if (txtDate.Text == "")
            //{
            //    ShowSuccessToast("Please select Date for Advanced Request");
            //}
            //else if (txtAdvanceAmmountRequest.Text == "")
            //{
            //    ShowSuccessToast("Please Enter Advanced Amount");
            //}
            //else if (ddlStatus.SelectedItem.Text == "Select")
            //{
            //    ShowSuccessToast("Please select status for Advanced Request");
            //}
            //else if (txtReasonforAdvanced.Text == "")
            //{
            //    ShowSuccessToast("Please Mention Reason for Advanced Request");
            //}
            //else
            {
                advanceRequestDTO.Name = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"];
                advanceRequestDTO.Date = txtDate.Text;
                advanceRequestDTO.AdvanceAmmountRequest = txtAdvanceAmmountRequest.Text;
                advanceRequestDTO.Status = ddlStatus.SelectedValue.ToString();
                advanceRequestDTO.ReasonforAdvanced = txtReasonforAdvanced.Text;
                advanceRequestDTO.ddlStatusId = ddlStatus.SelectedValue.ToString();
                advanceRequestDTO.TourName = txtTourName.Text;
                bool result = advanceRequestPresenter.InsertAdvanceRequest(advanceRequestDTO);//txtName.Text, txtDate.Text, txtAdvanceAmmountRequest.Text, ddlStatus.SelectedItem.Text, txtReasonforAdvanced.Text, ddlStatus.Text
                if (result == true)
                {
                    //ShowSuccessToast("Advance Request has been " + ddlStatus.SelectedItem.Text + " successfully!!!");
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Advance Request has been " + ddlStatus.SelectedItem.Text + " successfully!!!')", true);
                    ClearFields();
                    fillGrid();
                    //upRM.Update();
                }
                else
                {
                    //ShowSuccessToast("Oops some error occured");
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    //upRM.Update();
                }
            }
        }
    }

    //private void FillGrid()
    //{
    //    try
    //    {
    //        AdvanceRequestManager obj = new AdvanceRequestManager();
    //        DataSet ds = obj.FillDataInGrid();
    //        if (Common.IsValidDataSet(ds))
    //        {
    //            gvAdvanceRequestStatus.DataSource = ds;
    //            gvAdvanceRequestStatus.DataBind();
    //        }
    //        else
    //        {
    //            gvAdvanceRequestStatus.DataSource = null;
    //            gvAdvanceRequestStatus.DataBind();
    //        }
    //        ds = null;
    //        obj = null;
    //    }
    //    catch (Exception)
    //    {
    //        throw;
    //    }
    //}

    private void ClearFields()
    {
        //txtDate.Text = "";
        txtAdvanceAmmountRequest.Text = "";
        ddlStatus.SelectedIndex = -1;
        txtReasonforAdvanced.Text = "";
        ddlStatus.DataValueField = null;
        txtTourName.Text = "";
    }
    protected void btnBACK_Click(object sender, EventArgs e)
    {
        Response.Redirect("ExpenceManagement.aspx");
    }

    protected void imgHelp_Click(object sender, ImageClickEventArgs e)
    {
        Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "ExpenceManagementHelp.aspx"));
    }
    //protected void ddlTourType_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (ddlTourType.SelectedItem.Text == "Select")
    //    {
    //        txtTourName.Enabled = false;
    //    }
    //    else if (ddlTourType.SelectedItem.Text == "Advanced")
    //    {
    //        txtTourName.Enabled = true;
    //    }
    //}
}