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
using CEMS.WebView.UserControls;

public partial class RoleMaster : System.Web.UI.Page
{
    RoleMasterDTO roleMasterDTO = new RoleMasterDTO();
    IRoleMasterPresenter roleMasterPresenter = (new Resolver()).ResolverRoleMasterPresenter();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Role Master";
            SetData();
        }
    }
    private void SetData()
    {

        FillRoleGrid();
        //FillDealerDD();
    }
    private void FillRoleGrid()
    {

        DataSet ds = roleMasterPresenter.GetRolesDetails();
        if (Common.IsValidDataSet(ds))
        {
            gvRole.DataSource = ds;
            gvRole.DataBind();
            gvRole.UseAccessibleHeader = true;
            gvRole.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        else
        {
            gvRole.DataSource = null;
            gvRole.DataBind();
        }
        ds = null;


    }

    //private void FillDealerDD()
    //{

    //    DataSet ds = roleMasterPresenter.GetDealerID();
    //    if (Common.IsValidDataSet(ds))
    //    {
    //        ddlDealerID.DataSource = ds;
    //        ddlDealerID.DataTextField = "DealerName";
    //        ddlDealerID.DataValueField = "DealerID";
    //        ddlDealerID.DataBind();
    //    }
    //    else
    //    {
    //        ddlDealerID.DataSource = null;
    //        ddlDealerID.DataBind();
    //    }
    //    ddlDealerID.Items.Insert(0, "Select");
    //}

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
       
        //AddRolesManager obj = new AddRolesManager();
        roleMasterDTO.RoleID = hfRoleID.Value;
        roleMasterDTO.RoleName = txtRoleName.Text;
        //roleMasterDTO.DealerID = ddlDealerID.SelectedValue.ToString();
        roleMasterDTO.Description = txtDescription.Text;
        if (btnSubmit.Text == "Submit")
        {
            bool result = roleMasterPresenter.InsertRoleDetails(roleMasterDTO);
            if (result == true)
            {

                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
                FillRoleGrid();
               
                hfchkEdit.Value = "0";
                ClearFields();

            }
            else
            {

                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Attention);
            }
        }
        else
        {
            bool result = roleMasterPresenter.UpdateRoleDetails(roleMasterDTO);//hfRoleID.Value, txtRoleName.Text, ddlDealerID.SelectedValue.ToString(), txtDescription.Text;
            if (result == true)
            {
                ClearFields();
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                FillRoleGrid();
                btnSubmit.Text = "Submit";
                hfchkEdit.Value = "0";
            }
            else
            {

                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
            }
        }
    }


    private void ClearFields()
    {
        //ddlDealerID.SelectedIndex = 0;
        txtDescription.Text = "";
        txtRoleName.Text = "";
        btnSubmit.Text = "Submit";
        chkboxSelectAll.Checked = false;

    }

    //protected void gvRole_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    gvRole.PageIndex = e.NewPageIndex;
    //    FillRoleGrid();
    //}


    protected void btnChange_Click(object sender, EventArgs e)
    {
        hfchkEdit.Value = "1";
        ClientScript.RegisterStartupScript(this.GetType(), "", "$('.table').stop().slideToggle();", true);
        int pageSize = gvRole.PageSize;
        int pageIndex = gvRole.PageIndex;
        int pageAdder = pageSize * pageIndex;

        CheckBox chkbox = new CheckBox();
        int Rows = gvRole.Rows.Count;
        int RowIndex = 0;
        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvRole.Rows[i].FindControl("chboxGrid");
            if (chkbox.Checked)
            {
                RowIndex = i;
            }
        }



        Label lblRoleID = (Label)gvRole.Rows[RowIndex].FindControl("lblRoleID");

        HiddenField hfDealerID = (HiddenField)gvRole.Rows[RowIndex].FindControl("hfDealerID");


        Label lblDescription = (Label)gvRole.Rows[RowIndex].FindControl("lblDescription");
        Label lblRoleName = (Label)gvRole.Rows[RowIndex].FindControl("lblRoleName");


        hfRoleID.Value = lblRoleID.Text;
        // ddlDealerID.SelectedValue = hfDealerID.Value;
        txtRoleName.Text = lblRoleName.Text;
        txtDescription.Text = lblDescription.Text;
        btnSubmit.Text = "Update";
    }

    protected void btnActivate_Click(object sender, EventArgs e)
    {
        hfchkEdit.Value = "0";

        CheckBox chkbox = new CheckBox();
        int Rows = gvRole.Rows.Count;
        string RoleIds = "";
        Label lblRoleID = new Label();
        int RowIndex = 0;

        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvRole.Rows[i].FindControl("chboxGrid");

            if (chkbox.Checked)
            {
                RowIndex = i;
                lblRoleID = (Label)gvRole.Rows[i].FindControl("lblRoleID");
                RoleIds += lblRoleID.Text + ",";
            }
        }
        if (RoleIds != "")
        {
            RoleIds = RoleIds.Remove(RoleIds.Length - 1, 1);

            roleMasterDTO.RoleID = RoleIds;
            roleMasterDTO.status = true;
            bool flag = roleMasterPresenter.ActivateDeactivate(roleMasterDTO);//RoleIds, true
            if (flag == true)
            {

                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                FillRoleGrid();
                ClearFields();
            }
        }
        else
        {

            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
        }
        FillRoleGrid();

    }

    protected void btnDeactivate_Click(object sender, EventArgs e)
    {
        hfchkEdit.Value = "0";
        CheckBox chkbox = new CheckBox();
        int Rows = gvRole.Rows.Count;
        string RoleIds = "";
        Label lblRoleID = new Label();
        int RowIndex = 0;

        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvRole.Rows[i].FindControl("chboxGrid");
            if (chkbox.Checked)
            {
                RowIndex = i;
                lblRoleID = (Label)gvRole.Rows[i].FindControl("lblRoleID");
                RoleIds += lblRoleID.Text + ",";
            }
        }
        if (RoleIds != "")
        {
            RoleIds = RoleIds.Remove(RoleIds.Length - 1, 1);

            roleMasterDTO.RoleID = RoleIds;
            roleMasterDTO.status = false;
            bool flag = roleMasterPresenter.ActivateDeactivate(roleMasterDTO);//RoleIds, false
            if (flag == true)

            {

                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records deactivated successfully!!!')", true);
                uscMsgBox1.AddMessage("Records deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                FillRoleGrid();

            }
        }
        else
        {

            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
        }
        FillRoleGrid();



    }
    protected void gvRole_RowEditing(object sender, GridViewEditEventArgs e)
    {
        hfchkEdit.Value = "1";
        Label lblRoleID = (Label)gvRole.Rows[e.NewEditIndex].FindControl("lblRoleID");
        HiddenField hfDealerID = (HiddenField)gvRole.Rows[e.NewEditIndex].FindControl("hfDealerID");
        Label lblDescription = (Label)gvRole.Rows[e.NewEditIndex].FindControl("lblDescription");
        Label lblRoleName = (Label)gvRole.Rows[e.NewEditIndex].FindControl("lblRoleName");


        hfRoleID.Value = lblRoleID.Text;
        //ddlDealerID.SelectedValue = hfDealerID.Value;
        txtRoleName.Text = lblRoleName.Text;
        txtDescription.Text = lblDescription.Text;
        btnSubmit.Text = "Update";

    }
    public SortDirection dir
    {
        get
        {
            if (ViewState["dirState"] == null)
            {
                ViewState["dirState"] = SortDirection.Ascending;
            }
            return (SortDirection)ViewState["dirState"];
        }
        set
        {
            ViewState["dirState"] = value;
        }
    }
    protected void gvRole_Sorting(object sender, GridViewSortEventArgs e)
    {
        FillRoleGrid();
        //AddRolesManager objUserManager = new AddRolesManager();
        DataSet ds = roleMasterPresenter.GetRolesDetails();
        DataTable dt = new DataTable();
        dt = ds.Tables[0];
        {
            string SortDir = string.Empty;
            if (dir == SortDirection.Ascending)
            {
                dir = SortDirection.Descending;
                SortDir = "Desc";
            }
            else
            {
                dir = SortDirection.Ascending;
                SortDir = "Asc";
            }
            DataView sortedView = new DataView(dt);
            sortedView.Sort = e.SortExpression + " " + SortDir;
            gvRole.DataSource = sortedView;
            gvRole.DataBind();
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ClearFields();
    }

    protected void gvRole_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "cmdEdit")
        {
            hfchkEdit.Value = "1";
            int RowIndex = Convert.ToInt32(e.CommandArgument);

            {
                Label lblRoleID = (Label)gvRole.Rows[RowIndex].FindControl("lblRoleID");
                HiddenField hfDealerID = (HiddenField)gvRole.Rows[RowIndex].FindControl("hfDealerID");
                Label lblDescription = (Label)gvRole.Rows[RowIndex].FindControl("lblDescription");
                Label lblRoleName = (Label)gvRole.Rows[RowIndex].FindControl("lblRoleName");


                hfRoleID.Value = lblRoleID.Text;
                //ddlDealerID.SelectedValue = hfDealerID.Value;
                txtRoleName.Text = lblRoleName.Text;
                txtDescription.Text = lblDescription.Text;
                btnSubmit.Text = "Update";
            }
        }

    }
}