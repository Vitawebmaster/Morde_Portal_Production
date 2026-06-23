using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using CEMS.WebView.UserControls;

public partial class AccessModuleMaster : System.Web.UI.Page
{
    AccessModuleMasterDTO accessmodulemasterdto = new AccessModuleMasterDTO();
    IAccessModuleMasterPresenter accessModuleMasterPresenter = (new Resolver()).ResolverAccessModuleMasterPresenter();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            SetData();
            //hfUserID.Value = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
        }
    }

    private void SetData()
    {
        // (this.Master as CEMS_Revamp).SetPageName("Access Module Management");
        Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
        lblPagetitle.Text = "Access Module Management";

        FillAccessModuleGrid();
        FillRoleDD();

    }

    private void FillAccessModuleGrid()
    {
        // AccessModuleManager obj = new AccessModuleManager();
        DataSet ds = accessModuleMasterPresenter.GetModuleGridData();

        if (Common.IsValidDataSet(ds))
        {
            gvAccessModule.DataSource = ds;
            gvAccessModule.DataBind();
        }
        else
        {
            gvAccessModule.DataSource = null;
            gvAccessModule.DataBind();
        }
        // obj = null;
    }

    private void FillRoleDD()
    {
        // AccessModuleManager obj = new AccessModuleManager();
        DataSet ds = accessModuleMasterPresenter.GetRole();

        if (Common.IsValidDataSet(ds))
        {
            ddlRole.DataSource = ds;
            ddlRole.DataValueField = "RoleID";
            ddlRole.DataTextField = "Title";
            ddlRole.DataBind();
        }
        else
        {
            ddlRole.DataSource = null;
            ddlRole.DataBind();
            ddlRole.Items.Clear();
        }

        ddlRole.Items.Insert(0, "Select Role");

    }

    protected void gvAccessModule_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvAccessModule.PageIndex = e.NewPageIndex;
        FillAccessModuleGrid();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (btnSubmit.Text == "Submit")
        {
            CheckBox chkboxWeb = new CheckBox();
            CheckBox chkboxMobile = new CheckBox();
            Label lblparentid = new Label();
            int Rows = gvAccessModule.Rows.Count;
            HiddenField hfgvAccessModuleID = new HiddenField();
            //   AccessModuleManager obj = new AccessModuleManager();
            accessmodulemasterdto.RoleID = ddlRole.SelectedValue;
            bool result = accessModuleMasterPresenter.DeleteRoleAccessRelation(accessmodulemasterdto);//ddlRole.SelectedValue
            for (int i = 0; i < Rows; i++)
            {
                chkboxWeb = (CheckBox)gvAccessModule.Rows[i].FindControl("cbWeb");
                chkboxMobile = (CheckBox)gvAccessModule.Rows[i].FindControl("cbMobile");

                lblparentid = (Label)gvAccessModule.Rows[i].FindControl("lblParentID");
                
                hfgvAccessModuleID = (HiddenField)gvAccessModule.Rows[i].FindControl("hfgvAccessModuleID");

                if (chkboxWeb.Checked)
                {

                    accessmodulemasterdto.AccessModuleID = hfgvAccessModuleID.Value;
                    accessmodulemasterdto.RoleID = ddlRole.SelectedValue;
                    accessmodulemasterdto.IsWeb = chkboxWeb.Checked;
                    accessmodulemasterdto.IsMobile = chkboxMobile.Checked;
                    accessmodulemasterdto.ParentID = Convert.ToInt32(lblparentid.Text);
                    accessModuleMasterPresenter.InsertRoleAccessRelation(accessmodulemasterdto);//hfgvAccessModuleID.Value, ddlRole.SelectedValue, chkboxWeb.Checked, chkboxMobile.Checked

                }

               
            }
            hfchkEdit.Value = "0";
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
            uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
            upTourLimit.Update();

        }
    }


    //private void ShowSuccessToast(string Message)
    //{
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm(); ShowSuccessToast('" + Message + "');", true);
    //}

    protected void ddlRole_SelectedIndexChanged(object sender, EventArgs e)
    {
        // AccessModuleManager AMM = new AccessModuleManager();
        hfchkEdit.Value = "1";
        accessmodulemasterdto.RoleID = ddlRole.SelectedValue;
        DataSet ds = accessModuleMasterPresenter.GetModules(accessmodulemasterdto);//ddlRole.SelectedValue
        CheckBox chkboxGridIsWeb = new CheckBox();
        CheckBox chkboxGridIsMobile = new CheckBox();
        for (int i = 0; i < gvAccessModule.Rows.Count; i++)
        {

            chkboxGridIsWeb = (CheckBox)gvAccessModule.Rows[i].FindControl("cbWeb");
            chkboxGridIsMobile = (CheckBox)gvAccessModule.Rows[i].FindControl("cbMobile");

            chkboxGridIsWeb.Checked = false;
            chkboxGridIsMobile.Checked = false;

        }

        if (Common.IsValidDataSet(ds))
        {
            int Rows = gvAccessModule.Rows.Count;
            HiddenField hfGridAccessModuleID = new HiddenField();
            for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
            {

                for (int i = 0; i < Rows; i++)
                {
                    hfGridAccessModuleID = (HiddenField)gvAccessModule.Rows[i].FindControl("hfgvAccessModuleID");
                    chkboxGridIsWeb = (CheckBox)gvAccessModule.Rows[i].FindControl("cbWeb");
                    chkboxGridIsMobile = (CheckBox)gvAccessModule.Rows[i].FindControl("cbMobile");

                    if (hfGridAccessModuleID.Value == ds.Tables[0].Rows[j]["AccessModuleID"].ToString())
                    {
                        chkboxGridIsWeb.Checked = Convert.ToBoolean(ds.Tables[0].Rows[j]["IsWeb"].ToString());
                        chkboxGridIsMobile.Checked = Convert.ToBoolean(ds.Tables[0].Rows[j]["IsMobile"].ToString());

                    }


                }

            }
         
        }

   

    }

    protected void gvAccessModule_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblIsModule = (Label)e.Row.FindControl("lblIsModule");

            CheckBox cbWeb = (CheckBox)e.Row.FindControl("cbWeb");
            CheckBox cbMobile = (CheckBox)e.Row.FindControl("cbMobile");

            if (lblIsModule.Text == "True")
            {
                cbWeb.Visible = false;
                cbMobile.Visible = false;
            }

            else
            {
                cbWeb.Visible = true;
                cbMobile.Visible = true;
            }



        }
    }
}







