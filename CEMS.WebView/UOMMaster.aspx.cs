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

public partial class UOMMaster : System.Web.UI.Page
{
    IUOMMasterPresenter uOMMasterPresenter = (new Resolver()).ResolverUOMMasterPresenter();
    UOMMasterDTO uOMMasterDTO = new UOMMasterDTO();

    string searchterm = "";
    string searchtype = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "UOM Master";
            SetData();
        }
    }

    private void SetData()
    {
        //(this.Master as CEMS_Revamp).SetPageName("UOM Master");
        FillGrid();
    }

    private void FillGrid()
    {
        //UOMManager obj = new UOMManager();
        DataSet ds = uOMMasterPresenter.UOMDetails();
        if (Common.IsValidDataSet(ds))
        {
            gvUOM.DataSource = ds;
            gvUOM.DataBind();
            gvUOM.UseAccessibleHeader = true;
            gvUOM.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        else
        {
            gvUOM.DataSource = null;
            gvUOM.DataBind();
        }
    }


    protected void gvUOM_RowCommand(object sender, GridViewCommandEventArgs e)
    {
   
        
        if (e.CommandName == "cmdEdit")
        {
            hfchkEdit.Value = "1";
            int RowIndex = Convert.ToInt32(e.CommandArgument); //ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
            int pageSize = gvUOM.PageSize;
            int pageIndex = gvUOM.PageIndex;
            int pageAdder = pageSize * pageIndex;

            //UOMManager obj = new UOMManager();

            CheckBox chkbox = new CheckBox();
            int Rows = gvUOM.Rows.Count;
            //int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvUOM.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                }
            }

            Label lblUOMID = (Label)gvUOM.Rows[RowIndex].FindControl("lblUOMID");
            // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
            Label lblStatus = (Label)gvUOM.Rows[RowIndex].FindControl("lblUOMName");
            Label lblDescription = (Label)gvUOM.Rows[RowIndex].FindControl("lblUOMDescription");
            hfUOMId.Value = lblUOMID.Text;
            txtUOMName.Text = lblStatus.Text;
            txtUOMDescription.Text = lblDescription.Text;
            btnSubmit.Text = "Update";
           
        }

    }
    protected void gvUOM_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvUOM.PageIndex = e.NewPageIndex;
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        //UOMManager obj = new UOMManager();
        if (btnSubmit.Text == "Submit")
        {
            //bool result = obj.InsertUOM(txtUOMName.Text, txtUOMDescription.Text);
            uOMMasterDTO.UOMName = txtUOMName.Text;
            uOMMasterDTO.UOMDescription = txtUOMDescription.Text;
            bool result = uOMMasterPresenter.InsertUOM(uOMMasterDTO);//txtUOMName.Text, txtUOMDescription.Text
            if (result == true)
            {
                //ShowSuccessToast("Record Inserted Successfully");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
                FillGrid();
                hfchkEdit.Value = "0";
                ClearData();
                ////upRM.Update();
            }
            else
            {
                //ShowUnSuccessTost("Oops some error occured");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                FillGrid();
                ClearData();
                //upRM.Update();
            }
        }
        else
        {
            uOMMasterDTO.UOMID = hfUOMId.Value;
            uOMMasterDTO.UOMName = txtUOMName.Text;
            uOMMasterDTO.UOMDescription = txtUOMDescription.Text;
            //bool result = obj.UpdateUOM(hfUOMId.Value, txtUOMName.Text, txtUOMDescription.Text);
            bool result = uOMMasterPresenter.UpdateUOM(uOMMasterDTO);
            if (result == true)
            {
                ClearData();
                //ShowSuccessToast("Record updated Successfully");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                FillGrid();
                btnSubmit.Text = "Submit";
                hfchkEdit.Value = "0";

               
                //upRM.Update();
            }
            else
            {
                //ShowUnSuccessTost("Oops some error occured");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                FillGrid();
                ClearData();
                //upRM.Update();
            }
        }
    }
    
  
    public void ClearData()
    {
        txtUOMName.Text = "";
        txtUOMDescription.Text = "";

        //chkboxSelectAll.Checked = false;

    }
    protected void btnActivate_Click(object sender, EventArgs e)
    {
        //UOMManager obj = new UOMManager();
        CheckBox chkbox = new CheckBox();
        int Rows = gvUOM.Rows.Count;
        string UOMIds = "";
        Label lblUOMID = new Label();
        int RowIndex = 0;
        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvUOM.Rows[i].FindControl("chboxGrid");
            if (chkbox.Checked)
            {
                RowIndex = i;
                lblUOMID = (Label)gvUOM.Rows[i].FindControl("lblUOMID");
                UOMIds += lblUOMID.Text + ",";

            }
        }

        if (UOMIds != "")
        {
            
            UOMIds = UOMIds.Remove(UOMIds.Length - 1, 1);
            uOMMasterDTO.UOMID = UOMIds;
            uOMMasterDTO.status = true;
            //bool flag = obj.ActivateDeactivate(UOMIds, true);
            bool flag = uOMMasterPresenter.ActivateDeactivate(uOMMasterDTO);//UOMIds, true
            if (flag == true)
            {
                //ShowSuccessToast("Records Activated successfully.");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                FillGrid();
                ClearData();
            }
        }
        else
        {
            //ShowUnSuccessTost("No Record Selected.");
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
        }
    }
    protected void btnDeactivate_Click(object sender, EventArgs e)
    {
        //UOMManager obj = new UOMManager();
        CheckBox chkbox = new CheckBox();
        int Rows = gvUOM.Rows.Count;
        string UOMIds = "";
        Label lblUOMID = new Label();
        int RowIndex = 0;
        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvUOM.Rows[i].FindControl("chboxGrid");
            if (chkbox.Checked)
            {
                RowIndex = i;
                lblUOMID = (Label)gvUOM.Rows[i].FindControl("lblUOMID");
                UOMIds += lblUOMID.Text + ",";

            }
        }

        if (UOMIds != "")
        {
            UOMIds = UOMIds.Remove(UOMIds.Length - 1, 1);
            uOMMasterDTO.UOMID = UOMIds;
            uOMMasterDTO.status = false;
            //bool flag = obj.ActivateDeactivate(UOMIds, false);
            bool flag = uOMMasterPresenter.ActivateDeactivate(uOMMasterDTO);//UOMIds, false
            if (flag == true)
            {
                //ShowSuccessToast("Records deactivated successfully.");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records deactivated successfully!!!')", true);
                uscMsgBox1.AddMessage("Records deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                FillGrid();
                ClearData();
            }
        }
        else
        {
            //ShowUnSuccessTost("No Record Selected.");
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
        }
    }


    protected void btnSearch_Click(object sender, EventArgs e)
    {
       // hfChkEdit.Value = "0";
        //searchterm = txtSearchTerm.Text;
        //searchtype = cboSearch.Value;

        FillUOMSearch(searchterm, searchtype);
    }


    private void FillUOMSearch(string searchTerm, string searchType)
    {

        //UOMManager obj = new UOMManager();
        //DataSet ds = obj.GetSearchUOMDetails(searchTerm, searchType);
        uOMMasterDTO.searchTerm = searchTerm;
        uOMMasterDTO.searchType = searchType;
        DataSet ds = uOMMasterPresenter.GetSearchUOMDetails(uOMMasterDTO);//searchTerm, searchType
        if (Common.IsValidDataSet(ds))
        {
            gvUOM.DataSource = ds;
            gvUOM.DataBind();
        }
        else
        {
            gvUOM.DataSource = null;
            gvUOM.DataBind();
        }
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
       // hfChkEdit.Value = "0";
        //txtSearchTerm.Text = "";
        //cboSearch.SelectedIndex = -1;
        ClearData();
        FillGrid();
    }
}