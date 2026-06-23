using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PaymentTerms : System.Web.UI.Page
{
    PaymentTermsDTO paymentTermsDTO = new PaymentTermsDTO();
    IPaymentTermsPresenter paymentTermsPresenter = (new Resolver()).ResolverPaymentTermsPresenter();
    string searchterm = "";
    string searchtype = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            SetData();
        }
    }

    private void SetData()
    {
        Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
        lblPagetitle.Text = "Payment Terms";
        //(this.Master as CEMS_Revamp).SetPageName("Payment Term Master");
        FillGrid();
    }

    private void FillGrid()
    {
        DataSet ds = paymentTermsPresenter.UOMDetails();
        if (Common.IsValidDataSet(ds))
        {
            gvPT.DataSource = ds;
            gvPT.DataBind();
        }
        else
        {
            gvPT.DataSource = null;
            gvPT.DataBind();
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        searchterm = txtSearchTerm.Text;
        searchtype = cboSearch.Value;

        FillPTSearch(searchterm, searchtype);
    }

    private void FillPTSearch(string searchTerm, string searchType)
    {
        paymentTermsDTO.searchTerm = searchTerm;
        paymentTermsDTO.searchType = searchType;
        DataSet ds = paymentTermsPresenter.GetSearchPT(paymentTermsDTO);
        if (Common.IsValidDataSet(ds))
        {
            gvPT.DataSource = ds;
            gvPT.DataBind();
        }
        else
        {
            gvPT.DataSource = null;
            gvPT.DataBind();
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
       
        CheckBox chkbox = new CheckBox();
        int Rows = gvPT.Rows.Count;
        string PTIds = "";
        Label lblPTID = new Label();
        int RowIndex = 0;
        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvPT.Rows[i].FindControl("chboxGrid");
            if (chkbox.Checked)
            {
                RowIndex = i;
                lblPTID = (Label)gvPT.Rows[i].FindControl("lblPTID");
                PTIds += lblPTID.Text + ",";

            }
        }

        paymentTermsDTO.PTID = PTIds;
        paymentTermsDTO.status = true;

        if (PTIds != "")
        {
            PTIds = PTIds.Remove(PTIds.Length - 1, 1);
            bool flag = paymentTermsPresenter.ActivateDeactivate(paymentTermsDTO); //true
            if (flag == true)
            {
                ShowSuccessToast("Records Activated successfully.");
                FillGrid();
                ClearData();
            }
        }
        else
        {
            ShowUnSuccessTost("No Record Selected.");
        }
    }
    protected void btnDeactivate_Click(object sender, EventArgs e)
    {
      
        CheckBox chkbox = new CheckBox();
        int Rows = gvPT.Rows.Count;
        string PTIds = "";
        Label lblPTID = new Label();
        int RowIndex = 0;
        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvPT.Rows[i].FindControl("chboxGrid");
            if (chkbox.Checked)
            {
                RowIndex = i;
                lblPTID = (Label)gvPT.Rows[i].FindControl("lblPTID");
                PTIds += lblPTID.Text + ",";

            }
        }
        paymentTermsDTO.PTID = PTIds;
        paymentTermsDTO.status = false;

        if (PTIds != "")
        {
            PTIds = PTIds.Remove(PTIds.Length - 1, 1);
            bool flag = paymentTermsPresenter.ActivateDeactivate(paymentTermsDTO);//false
            if (flag == true)
            {
                ShowSuccessToast("Records deactivated successfully.");
                FillGrid();
                ClearData();
            }
        }
        else
        {
            ShowUnSuccessTost("No Record Selected.");
        }
    }


    public void ClearData()
    {
        txtPTtype.Text = "";
        txtPaymentterm.Text = "";
        txtDescription.Text = "";

        chkboxSelectAll.Checked = false;

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        //PaymentTermManager obj = new PaymentTermManager();
        paymentTermsDTO.PTType = txtPTtype.Text;
        paymentTermsDTO.PaymentTerm = txtPaymentterm.Text;
        paymentTermsDTO.Description = txtDescription.Text;
      
        if (btnSubmit.Text == "Submit")
        {
            bool result = paymentTermsPresenter.InsertPT(paymentTermsDTO);//txtPTtype.Text, txtPaymentterm.Text, txtDescription.Text
            if (result == true)
            {
                ShowSuccessToast("Record Inserted Successfully");

                FillGrid();
                //      upRM.Update();
            }
            else
            {
                ShowUnSuccessTost("Oops some error occured");

                FillGrid();
                //        upRM.Update();
            }
        }
        else
        {
            bool result = paymentTermsPresenter.UpdatePT(paymentTermsDTO);//hfPTId.Value, txtPTtype.Text, txtPaymentterm.Text, txtDescription.Text
            if (result == true)
            {
                ShowSuccessToast("Record updated Successfully");

                FillGrid();
                //          upRM.Update();
            }
            else
            {
                ShowUnSuccessTost("Oops some error occured");
                FillGrid();
                //            upRM.Update();
            }
        }
    }

    private void ShowSuccessToast(string Message)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm(); ShowSuccessToast('" + Message + "');", true);
    }

    private void ShowUnSuccessTost(string Message)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm();ShowUnSuccessToast('" + Message + "');", true);
    }

    protected void gvPT_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "cmdEdit")
        {
            int RowIndex = Convert.ToInt32(e.CommandArgument);
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
            int pageSize = gvPT.PageSize;
            int pageIndex = gvPT.PageIndex;
            int pageAdder = pageSize * pageIndex;
            //PaymentTermManager obj = new PaymentTermManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvPT.Rows.Count;
            //int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvPT.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                }
            }

            Label lblPTid = (Label)gvPT.Rows[RowIndex].FindControl("lblPTID");

            Label lblPTtype = (Label)gvPT.Rows[RowIndex].FindControl("lblPTType");
            Label lblPaymentterm = (Label)gvPT.Rows[RowIndex].FindControl("lblPaymentTerm");
            Label lblDes = (Label)gvPT.Rows[RowIndex].FindControl("lblDescription");
            hfPTId.Value = lblPTid.Text;
            txtPTtype.Text = lblPTtype.Text;
            txtPaymentterm.Text = lblPaymentterm.Text;
            txtDescription.Text = lblDes.Text;
            btnSubmit.Text = "Update";
        }
    }
    protected void gvPT_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvPT.PageIndex = e.NewPageIndex;
    }


}