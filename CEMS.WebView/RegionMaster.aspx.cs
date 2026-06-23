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

public partial class RegionMaster : System.Web.UI.Page
{
    RegionMasterDTO regionMasterDTO = new RegionMasterDTO();
    IRegionMasterPresenter regionMasterPresenter = (new Resolver()).ResolverRegionMasterPresenter();
    string strSearch = "";
    string SearchType = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Region Master";
            SetData();
        }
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
    protected void gvRegion_Sorting(object sender, GridViewSortEventArgs e)
    {
        FillData();
        //RegionManager objRegionManager = new RegionManager();
        DataSet ds = regionMasterPresenter.GetRegionDetails();
        DataTable dt = new DataTable();
        dt = ds.Tables[0];
        {
            string SortDir = string.Empty;
            if (dir == SortDirection.Ascending)
            {
                dir = SortDirection.Ascending;
                SortDir = "Asc";
            }
            else
            {
                dir = SortDirection.Descending;
                SortDir = "Desc";
            }
            DataView sortedView = new DataView(dt);
            sortedView.Sort = e.SortExpression + " " + SortDir;
            gvRegion.DataSource = sortedView;
            gvRegion.DataBind();
          
        }
    }
    private void SetData()
    {
        //(this.Master as CEMS_Revamp).SetPageName("Region Master");
        FillRegionGrid();
    }

    private void FillRegionGrid()
    {
        //RegionManager objRegionManager = new RegionManager();
        DataSet dsRegionDetails = regionMasterPresenter.GetRegionDetails();
        if (Common.IsValidDataSet(dsRegionDetails))
        {
            gvRegion.DataSource = dsRegionDetails;
            gvRegion.DataBind();
            gvRegion.UseAccessibleHeader = true;
            gvRegion.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        else
        {
            gvRegion.DataSource = null;
            gvRegion.DataBind();
        }
  

    }


    private void ClearFields()
    {
        //chkboxSelectAll.Checked = false;
        txtRegionName.Text = "";
        btnSubmit.Text = "Submit";
    }
    protected void gvRegion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //RegionManager objRegionManager = new RegionManager();
        //int RowIndex = Convert.ToInt32(e.CommandArgument);
        // int pageSize = gvRegion.PageSize;
        //int pageIndex = gvRegion.PageIndex;
        //int pageAdder = pageSize * pageIndex;

        //if (e.CommandName == "cmdEdit" || e.CommandName == "cmdIsActive")
        //{

        //  if (e.CommandName == "cmdEdit")
        //{
        //  Label lblRegionID = (Label)gvRegion.Rows[RowIndex].FindControl("lblRegionID");


        //Label lblRegionName = (Label)gvRegion.Rows[RowIndex].FindControl("lblRegionName");



        //hfRegionID.Value = lblRegionID.Text;

        // txtRegionName.Text = lblRegionName.Text;

        //btnSubmit.Text = "Update";
        // }
        /* else if (e.CommandName == "cmdIsActive")
         {
             char ch;
             Button btnIsActive = (Button)gvRegion.Rows[RowIndex].FindControl("btnIsActive");
             Label lblRegionID = (Label)gvRegion.Rows[RowIndex].FindControl("lblRegionID");

             if (btnIsActive.Text == "Deactivate")
             {
                 ch = '0';
                 lblMessage.Text = "Record deactivated successfully";
             }
             else
             {
                 ch = '1';
                 lblMessage.Text = "Record activated successfully";
             }
             bool flag = objRegionManager.ActivateDeactivate(lblRegionID.Text, ch);
             if (flag == true)
             {
                 FillData();
                 ClearData();
             }
         }
     }*/
    }

    private void ClearData()
    {
        txtRegionName.Text = "";
        btnSubmit.Text = "Submit";
        // chkboxSelectAll.Checked = false;
    }
    protected void gvRegion_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvRegion.PageIndex = e.NewPageIndex;
        FillData();
    }

    private void FillData()
    {
        //RegionManager objRegionManager = new RegionManager();
        DataSet dsActivity = regionMasterPresenter.GetRegionDetails();
        if (Common.IsValidDataSet(dsActivity))
        {
            gvRegion.DataSource = dsActivity;
            gvRegion.DataBind();
        }
        else
        {
            gvRegion.DataSource = null;
            gvRegion.DataBind();
        }
        dsActivity = null;
        regionMasterPresenter = null;
    }
    //protected void btnChange_Click(object sender, EventArgs e)
    //{
    //    ClientScript.RegisterStartupScript(this.GetType(), "", "$('.table').stop().slideToggle();", true);

    //    UserManager objUserManager = new UserManager();
    //    CheckBox chkbox = new CheckBox();
    //    int Rows = gvRegion.Rows.Count;
    //    int RowIndex = 0;
    //    for (int i = 0; i < Rows; i++)
    //    {
    //        chkbox = (CheckBox)gvRegion.Rows[i].FindControl("chboxGrid");
    //        if (chkbox.Checked)
    //        {
    //            RowIndex = i;
    //        }
    //    }

    //    int pageSize = gvRegion.PageSize;
    //    int pageIndex = gvRegion.PageIndex;
    //    int pageAdder = pageSize * pageIndex;

    //    Label lblRegionID = (Label)gvRegion.Rows[RowIndex].FindControl("lblRegionID");

    //    Label lblRegionName = (Label)gvRegion.Rows[RowIndex].FindControl("lblRegionName");
    //    hfRegionID.Value = lblRegionID.Text;

    //    txtRegionName.Text = lblRegionName.Text;


    //    btnSubmit.Text = "Update";
    //}

    protected void btnActivate_Click(object sender, EventArgs e)
    {
        hfchkEdit.Value = "0";
        //RegionManager objRegionManager = new RegionManager();
        CheckBox chkbox = new CheckBox();
        int Rows = gvRegion.Rows.Count;
        string RegionIds = "";
        Label lblRegionID = new Label();
        int RowIndex = 0;

        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvRegion.Rows[i].FindControl("chboxGrid");

            if (chkbox.Checked)
            {
                RowIndex = i;
                lblRegionID = (Label)gvRegion.Rows[i].FindControl("lblRegionID");
                RegionIds += lblRegionID.Text + ",";

            }


        }
        if (RegionIds != "")
        {
            RegionIds = RegionIds.Remove(RegionIds.Length - 1, 1);

            regionMasterDTO.RegionID = RegionIds;
            regionMasterDTO.status = true;
            bool flag = regionMasterPresenter.ActivateDeactivate(regionMasterDTO);
            if (flag == true)
            {
                //ShowSuccessToast("Records activated successfully.");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records activated successfully!!!')", true);
                uscMsgBox1.AddMessage("Records activated successfully!!!", uscMsgBox.enmMessageType.Success);
                FillRegionGrid();
                ClearData();
            }
        }
        else
        {
            //ShowUnSuccessTost("No Record Selected");
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
        }
        FillRegionGrid();

    }

    protected void btnDeactivate_Click(object sender, EventArgs e)
    {
        hfchkEdit.Value = "0";
        //RegionManager objRegionManager = new RegionManager();
        CheckBox chkbox = new CheckBox();
        int Rows = gvRegion.Rows.Count;
        string RegionIds = "";
        Label lblRegionID = new Label();
        int RowIndex = 0;

        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvRegion.Rows[i].FindControl("chboxGrid");
            if (chkbox.Checked)
            {
                RowIndex = i;
                lblRegionID = (Label)gvRegion.Rows[i].FindControl("lblRegionID");
                RegionIds += lblRegionID.Text + ",";

            }

        }
        if (RegionIds != "")
        {
            RegionIds = RegionIds.Remove(RegionIds.Length - 1, 1);

            regionMasterDTO.RegionID = RegionIds;
            regionMasterDTO.status = false;
            bool flag = regionMasterPresenter.ActivateDeactivate(regionMasterDTO);//RegionIds, false
            if (flag == true)
            {
                //ShowSuccessToast("Records deactivated successfully.");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records deactivated successfully!!!')", true);
                uscMsgBox1.AddMessage("Records deactivated successfully!!", uscMsgBox.enmMessageType.Success);
                FillRegionGrid();
                ClearData();
            }
        }
        else
        {
            //ShowUnSuccessTost("No Record Selected");
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            uscMsgBox1.AddMessage("No Record Selected!!", uscMsgBox.enmMessageType.Error);
        }
        FillRegionGrid();

    }

    //public void EditCommand(object sender, GridViewEditEventArgs e)
    //{

    //}


    private void FillRegionSearchGrid(RegionMasterDTO regionMasterDTO)//string searchTearm, string searchType
    {
        //RegionManager obj= new RegionManager();
        DataSet dsRegionDetails = regionMasterPresenter.GetSearchRegion(regionMasterDTO);//searchTearm, searchType
        if (Common.IsValidDataSet(dsRegionDetails))
        {
            gvRegion.DataSource = dsRegionDetails;
            gvRegion.DataBind();
        }
        else
        {
            gvRegion.DataSource = null;
            gvRegion.DataBind();
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        hfchkEdit.Value = "0";
        //regionMasterDTO.searchTearm = txtSearchTerm.Text;
        //regionMasterDTO.searchType = cboSearch.Value.ToString();
        FillRegionSearchGrid(regionMasterDTO);//strSearch, SearchType
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        hfchkEdit.Value = "0";
        //txtSearchTerm.Text = "";
        //cboSearch.SelectedIndex = -1;
        FillRegionGrid();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        hfchkEdit.Value = "0";
        //RegionManager objRegionManager = new RegionManager();
        if (btnSubmit.Text == "Submit")
        {
            regionMasterDTO.RegionName = txtRegionName.Text;
            bool result = regionMasterPresenter.InsertRegionDetails(regionMasterDTO);//txtRegionName.Text
            if (result == true)
            {
                //ShowSuccessToast("Record Inserted Successfully");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                uscMsgBox1.AddMessage("Record Inserted Successfully!!", uscMsgBox.enmMessageType.Success);
                ClearFields();
                FillRegionGrid();
               // upRM.Update();
            }
            else
            {
                //ShowUnSuccessTost("Oops some error occured");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                ClearFields();
                FillRegionGrid();
              //  upRM.Update();
            }
        }
        else
        {
            regionMasterDTO.RegionID = hfRegionID.Value;
            regionMasterDTO.RegionName = txtRegionName.Text;
            bool result = regionMasterPresenter.UpdateRegionDetails(regionMasterDTO);//hfRegionID.Value, txtRegionName.Text
            if (result == true)
            {
                //ShowSuccessToast("Record updated Successfully");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                uscMsgBox1.AddMessage("Record updated Successfully!!", uscMsgBox.enmMessageType.Success);
                ClearFields();
                
            //    upRM.Update();
                FillRegionGrid();
            }
            else
            {
                //ShowUnSuccessTost("Oops some error occured");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                uscMsgBox1.AddMessage("Oops some error occured!!!!", uscMsgBox.enmMessageType.Error);
                //   upRM.Update();
            }
        }


    }
    protected void gvRegion_RowEditing(object sender, GridViewEditEventArgs e)
    {
        Label lblstatus = (Label)gvRegion.Rows[e.NewEditIndex].FindControl("lblRegionStatus");
        string status = lblstatus.Text;
        if (status != "Deactive")
        {
            hfchkEdit.Value = "1";
            gvRegion.EditIndex = e.NewEditIndex;

            Label lblRegionID = (Label)gvRegion.Rows[e.NewEditIndex].FindControl("lblRegionID");

            Label lblRegionName = (Label)gvRegion.Rows[e.NewEditIndex].FindControl("lblRegionName");
            hfRegionID.Value = lblRegionID.Text;

            txtRegionName.Text = lblRegionName.Text;
            btnSubmit.Text = "Update";
        }
        else
        {
            hfchkEdit.Value = "0";
            //lblMessage.ForeColor = System.Drawing.Color.Red;
            //ShowUnSuccessTost("Record is Deactivated You Can Not Edit It!");
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record is Deactivated You Can Not Edit It!!!')", true);
            uscMsgBox1.AddMessage("Record is Deactivated You Can Not Edit It!!", uscMsgBox.enmMessageType.Attention);
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        txtRegionName.Text = "";
    }
}