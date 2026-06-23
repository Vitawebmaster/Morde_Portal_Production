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

public partial class TaxTypeMaster : System.Web.UI.Page
{
    TaxTypeMasterDTO taxTypeMasterDTO = new TaxTypeMasterDTO();
    ITaxTypeMasterPresenter taxTypeMasterPresenter = (new Resolver()).ResolverTaxTypeMasterPresenter();
    public string searchTerm;
    public string searchType;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            SetData();
        }
    }

    private void SetData()
    {
        //(this.Master as CEMS_Revamp).SetPageName("TaxType Master");
        FillGrid();
    }

    private void FillGrid()
    {
        //TaxTypeManager obj = new TaxTypeManager();
        DataSet ds = taxTypeMasterPresenter.TaxTypeDetails();
        if (Common.IsValidDataSet(ds))
        {
            gvTaxType.DataSource = ds;
            gvTaxType.DataBind();
        }
        else
        {
            gvTaxType.DataSource = null;
            gvTaxType.DataBind();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        taxTypeMasterDTO.searchTerm = txtSearchTerm.Text;
        taxTypeMasterDTO.searchType = cboSearch.Value;

        FillTaxTypeSearch(taxTypeMasterDTO);//searchterm, searchtype
    }


    private void FillTaxTypeSearch(TaxTypeMasterDTO taxTypeMasterDTO)
    {

        //TaxTypeManager obj = new TaxTypeManager();
        DataSet ds = taxTypeMasterPresenter.GetSearchTaxTypeDetails(taxTypeMasterDTO);//searchTerm, searchType
        if (Common.IsValidDataSet(ds))
        {
            gvTaxType.DataSource = ds;
            gvTaxType.DataBind();
        }
        else
        {
            gvTaxType.DataSource = null;
            gvTaxType.DataBind();
        }
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtSearchTerm.Text = "";
        cboSearch.SelectedIndex = -1;
        FillGrid();
    }
    protected void btnActivate_Click(object sender, EventArgs e)
    {
        //TaxTypeManager obj = new TaxTypeManager();
        CheckBox chkbox = new CheckBox();
        int Rows = gvTaxType.Rows.Count;
        string TaxTypeIds = "";
        Label lblTaxTypeID = new Label();
        int RowIndex = 0;
        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvTaxType.Rows[i].FindControl("chboxGrid");
            if (chkbox.Checked)
            {
                RowIndex = i;
                lblTaxTypeID = (Label)gvTaxType.Rows[i].FindControl("lblTaxTypeID");
                TaxTypeIds += lblTaxTypeID.Text + ",";

            }
        }

        if (TaxTypeIds != "")
        {
            TaxTypeIds = TaxTypeIds.Remove(TaxTypeIds.Length - 1, 1);
            taxTypeMasterDTO.TaxTypeID = TaxTypeIds;
            taxTypeMasterDTO.status = true;
            bool flag = taxTypeMasterPresenter.ActivateDeactivate(taxTypeMasterDTO);//TaxTypeIds, true
            if (flag == true)
            {
                //ShowSuccessToast("Records Activated successfully.");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                FillGrid();
                ClearData();
            }
        }
        else
        {
            //ShowUnSuccessTost("No Record Selected.");
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
        }
    }
    protected void btnDeactivate_Click(object sender, EventArgs e)
    {
        //TaxTypeManager obj = new TaxTypeManager();
        CheckBox chkbox = new CheckBox();
        int Rows = gvTaxType.Rows.Count;
        string TaxTypeIds = "";
        Label lblTaxTypeID = new Label();
        int RowIndex = 0;
        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvTaxType.Rows[i].FindControl("chboxGrid");
            if (chkbox.Checked)
            {
                RowIndex = i;
                lblTaxTypeID = (Label)gvTaxType.Rows[i].FindControl("lblTaxTypeID");
                TaxTypeIds += lblTaxTypeID.Text + ",";

            }
        }

        if (TaxTypeIds != "")
        {
            TaxTypeIds = TaxTypeIds.Remove(TaxTypeIds.Length - 1, 1);
            taxTypeMasterDTO.TaxTypeID = TaxTypeIds;
            taxTypeMasterDTO.status = false;
            bool flag = taxTypeMasterPresenter.ActivateDeactivate(taxTypeMasterDTO);//TaxTypeIds, false
            if (flag == true)
            {
                //ShowSuccessToast("Records deactivated successfully.");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records deactivated successfully!!!')", true);
                FillGrid();
                ClearData();
            }
        }
        else
        {
            //ShowUnSuccessTost("No Record Selected.");
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
        }
    }

    public void ClearData()
    {
        txtTaxType.Text = "";
        chkboxSelectAll.Checked = false;

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        taxTypeMasterDTO.TaxType = txtTaxType.Text;
        taxTypeMasterDTO.TaxTypeID = hfTaxTypeId.Value;
        //TaxTypeManager obj = new TaxTypeManager();
        if (btnSubmit.Text == "Submit")
        {
            bool result = taxTypeMasterPresenter.InsertTaxType(taxTypeMasterDTO);//txtTaxType.Text
            if (result == true)
            {
                //ShowSuccessToast("Record Inserted Successfully");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                FillGrid();
                upRM.Update();
            }
            else
            {
                //ShowUnSuccessTost("Oops some error occured");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                FillGrid();
                upRM.Update();
            }
        }
        else
        {
            bool result = taxTypeMasterPresenter.UpdateTaxType(taxTypeMasterDTO);//hfTaxTypeId.Value, txtTaxType.Text
            if (result == true)
            {
                //ShowSuccessToast("Record updated Successfully");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                FillGrid();
                upRM.Update();
            }
            else
            {
                //ShowUnSuccessTost("Oops some error occured");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                FillGrid();
                upRM.Update();
            }
        }
    }

    protected void gvTaxType_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please click on Tax type Master to edit value.')", true);
        if (e.CommandName == "cmdEdit")
        {
            int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
            int pageSize = gvTaxType.PageSize;
            int pageIndex = gvTaxType.PageIndex;
            int pageAdder = pageSize * pageIndex;
            //TaxTypeManager obj = new TaxTypeManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvTaxType.Rows.Count;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvTaxType.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                }
            }

            Label lbltaxttypeID = (Label)gvTaxType.Rows[RowIndex].FindControl("lblTaxTypeID");
            Label lbltaxtype = (Label)gvTaxType.Rows[RowIndex].FindControl("lblTaxType");
            hfTaxTypeId.Value = lbltaxttypeID.Text;
            txtTaxType.Text = lbltaxtype.Text;
            btnSubmit.Text = "Update";
        }
    }
    protected void gvTaxType_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvTaxType.PageIndex = e.NewPageIndex;
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {

    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        txtTaxType.Text = "";
        
    }

}