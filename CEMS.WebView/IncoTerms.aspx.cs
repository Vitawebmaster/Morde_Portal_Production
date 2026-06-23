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

namespace CEMS.WebView
{
    public partial class IncoTerms : System.Web.UI.Page
    {
        IncoTermsDTO incotermsDTO = new IncoTermsDTO();
        IIncoTermsPresenter incoTermPresenter = (new Resolver()).ResolverIncoTermsPresenter();
        string searchterm = "";
        string searchtype = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Inco Terms";
                SetData();
            }
        }
        private void SetData()
        {
            // (this.Master as CEMS_Revamp).SetPageName("Inco Terms");
            FillGrid();
        }

        private void FillGrid()
        {
            //IncoTermsManager obj = new IncoTermsManager();
            DataSet ds = incoTermPresenter.IncoTermsDetails();
            if (Common.IsValidDataSet(ds))
            {
                gvIncoTerms.DataSource = ds;
                gvIncoTerms.DataBind();
            }
            else
            {
                gvIncoTerms.DataSource = null;
                gvIncoTerms.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            searchterm = txtSearchTerm.Text;
            searchtype = cboSearch.Value;
            FillIncoSearch(searchterm, searchtype);
        }

        private void FillIncoSearch(string searchTerm, string searchType)
        {

            //IncoTermsManager obj = new IncoTermsManager();

            incotermsDTO.searchTerm = searchTerm;
            incotermsDTO.searchType = searchType;

            DataSet ds = incoTermPresenter.GetSearchInco(incotermsDTO); //searchTerm, searchType
            if (Common.IsValidDataSet(ds))
            {
                gvIncoTerms.DataSource = ds;
                gvIncoTerms.DataBind();
            }
            else
            {
                gvIncoTerms.DataSource = null;

                gvIncoTerms.DataBind();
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

            //IncoTermsManager obj = new IncoTermsManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvIncoTerms.Rows.Count;
            string IncoIds = "";
            Label lblIncoID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvIncoTerms.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblIncoID = (Label)gvIncoTerms.Rows[i].FindControl("lblIncoID");
                    IncoIds += lblIncoID.Text + ",";

                }
            }

            incotermsDTO.IncoID = IncoIds;
            incotermsDTO.status = true;
            if (IncoIds != "")


            {
                IncoIds = IncoIds.Remove(IncoIds.Length - 1, 1);
                bool flag = incoTermPresenter.Actideacti(incotermsDTO); //IncoIds, true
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

            //IncoTermsManager obj = new IncoTermsManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvIncoTerms.Rows.Count;
            string IncoIds = "";
            Label lblIncoID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvIncoTerms.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblIncoID = (Label)gvIncoTerms.Rows[i].FindControl("lblIncoID");
                    IncoIds += lblIncoID.Text + ",";

                }
            }
            incotermsDTO.IncoID = IncoIds;
            incotermsDTO.status = false;
            if (IncoIds != "")

            {
                IncoIds = IncoIds.Remove(IncoIds.Length - 1, 1);
                bool flag = incoTermPresenter.Actideacti(incotermsDTO);//IncoIds, false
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
        protected void gvIncoTerms_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvIncoTerms.PageSize;
                int pageIndex = gvIncoTerms.PageIndex;
                int pageAdder = pageSize * pageIndex;
                // PaymentTermManager obj = new PaymentTermManager();
                CheckBox chkbox = new CheckBox();
                int Rows = gvIncoTerms.Rows.Count;

                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvIncoTerms.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblPTid = (Label)gvIncoTerms.Rows[RowIndex].FindControl("lblIncoID");

                Label lblIncotype = (Label)gvIncoTerms.Rows[RowIndex].FindControl("lblIncoType");
                Label lblIncoterm = (Label)gvIncoTerms.Rows[RowIndex].FindControl("lblPaymentTerm");
                Label lblDes = (Label)gvIncoTerms.Rows[RowIndex].FindControl("lblDescription");
                hfIncoId.Value = lblPTid.Text;
                txtIncotype.Text = lblIncotype.Text;
                txtIncoterm.Text = lblIncoterm.Text;
                txtDescription.Text = lblDes.Text;
                btnSubmit.Text = "Update";
            }
        }
        protected void gvIncoTerms_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvIncoTerms.PageIndex = e.NewPageIndex;
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            incotermsDTO.IncoType = txtIncotype.Text;
            incotermsDTO.IncoTerm = txtIncoterm.Text;
            incotermsDTO.Description = txtDescription.Text;
            incotermsDTO.IncoID = hfIncoId.Value;
            // IncoTermsManager obj = new IncoTermsManager();
            if (btnSubmit.Text == "Submit")


            {
                bool result = incoTermPresenter.InsertInco(incotermsDTO); //txtIncotype.Text, txtIncoterm.Text, txtDescription.Text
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
                bool result = incoTermPresenter.UpdateInco(incotermsDTO);//hfIncoId.Value, txtIncotype.Text, txtIncoterm.Text, txtDescription.Text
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

        public void ClearData()
        {
            txtIncotype.Text = "";
            txtIncoterm.Text = "";
            txtDescription.Text = "";

            chkboxSelectAll.Checked = false;

        }
        private void ShowSuccessToast(string Message)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm(); ShowSuccessToast('" + Message + "');", true);
        }

        private void ShowUnSuccessTost(string Message)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm();ShowUnSuccessToast('" + Message + "');", true);
        }

    }
}