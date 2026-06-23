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

namespace CEMS.WebView
{
    public partial class StateMaster : System.Web.UI.Page
    {
        StateMasterDTO stateMasterDTO = new StateMasterDTO();
        IStateMasterPresenter stateMasterPresenter = (new Resolver()).ResolverStateMasterPresenter();
        string strSearch = "";
        string SearchType = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                FillStateGrid();
                ClearData();

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "State Master";
            }
        }

        private void FillStateGrid()
        {
            DataSet dsRegionDetails = stateMasterPresenter.GetStateDetails();
            if (Common.IsValidDataSet(dsRegionDetails))
            {
                gvState.DataSource = dsRegionDetails;
                gvState.DataBind();
                gvState.UseAccessibleHeader = true;
                gvState.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvState.DataSource = null;
                gvState.DataBind();
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            //hfStateID.Value = "0";
            //stateMasterDTO.searchTearm = txtSearchTerm.Text;
            //stateMasterDTO.searchType = cboSearch.Value.ToString();
            stateMasterDTO.StateID = hfStateID.Value.ToString();
            FillStateSearchGrid(stateMasterDTO);//regionMasterDTO
        }

        private void FillStateSearchGrid(StateMasterDTO stateMasterDTO)
        {
            DataSet dsRegionDetails = stateMasterPresenter.GetSearchState(stateMasterDTO);//searchTearm, searchType
            if (Common.IsValidDataSet(dsRegionDetails))
            {
                gvState.DataSource = dsRegionDetails;
                gvState.DataBind();
            }
            else
            {
                gvState.DataSource = null;
                gvState.DataBind();
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {

            //txtSearchTerm.Text = "";
            //cboSearch.SelectedIndex = -1;
            FillStateGrid();
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            //hfchkEdit.Value = "0";
            //RegionManager objRegionManager = new RegionManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvState.Rows.Count;
            string StateIds = "";
            Label lblStateID = new Label();
            int RowIndex = 0;

            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvState.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblStateID = (Label)gvState.Rows[i].FindControl("lblStateID");
                    StateIds += lblStateID.Text + ",";
                }
            }
            if (StateIds != "")
            {
                StateIds = StateIds.Remove(StateIds.Length - 1, 1);

                stateMasterDTO.StateID = StateIds;
                stateMasterDTO.status = true;
                bool flag = stateMasterPresenter.ActivateDeactivate(stateMasterDTO);
                if (flag == true)
                {
                    //ShowSuccessToast("Records activated successfully.");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records activated successfully!!", uscMsgBox.enmMessageType.Success);
                    FillStateGrid();
                    ClearData();
                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
            }
            FillStateGrid();
        }

        private void ClearData()
        {
            txtStateName.Text = "";
            txtRegioncode.Text = "";
            btnSubmit.Text = "Submit";
        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            //hfchkEdit.Value = "0";
            //RegionManager objRegionManager = new RegionManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvState.Rows.Count;
            string StateIds = "";
            Label lblSateID = new Label();
            int RowIndex = 0;

            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvState.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblSateID = (Label)gvState.Rows[i].FindControl("lblStateID");
                    StateIds += lblSateID.Text + ",";
                }

            }
            if (StateIds != "")
            {
                StateIds = StateIds.Remove(StateIds.Length - 1, 1);

                stateMasterDTO.StateID = StateIds;
                stateMasterDTO.status = false;
                bool flag = stateMasterPresenter.ActivateDeactivate(stateMasterDTO);//RegionIds, false
                if (flag == true)
                {
                    //ShowSuccessToast("Records deactivated successfully.");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records deactivated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillStateGrid();
                    ClearData();
                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
            }
            FillStateGrid();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //hfchkEdit.Value = "0";
            //RegionManager objRegionManager = new RegionManager();
            if (btnSubmit.Text == "Submit")
            {

                stateMasterDTO.StateName = txtStateName.Text;
                stateMasterDTO.Regioncode = txtRegioncode.Text;
                bool result = stateMasterPresenter.InsertStateDetails(stateMasterDTO);//txtRegionName.Text
                if (result == true)
                {
                    //ShowSuccessToast("Record Inserted Successfully");

                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillStateGrid();
                    hfchkEdit.Value = "0";
                    ClearData();
                    //upRM.Update();
                }
                else
                {
                    ClearData();
                    //ShowUnSuccessTost("Oops some error occured");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    FillStateGrid();
                    
                    //upRM.Update();
                }
            }
            else
            {
                stateMasterDTO.StateID = hfStateID.Value;
                stateMasterDTO.StateName = txtStateName.Text;
                stateMasterDTO.Regioncode = txtRegioncode.Text;
                bool result = stateMasterPresenter.UpdateStateDetails(stateMasterDTO);//hfRegionID.Value, txtRegionName.Text
                if (result == true)
                {
                    //ShowSuccessToast("Record updated Successfully");
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillStateGrid();
                    btnSubmit.Text = "Submit";
                    hfchkEdit.Value = "0";
                  
                   
                    //upRM.Update();
                }
                else
                {
                    ClearData();
                    //ShowUnSuccessTost("Oops some error occured");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    //upRM.Update();
                }
            }
            UpdatePanel1.Update();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            txtStateName.Text = "";
        }

        protected void gvState_RowEditing(object sender, GridViewEditEventArgs e)
        {
            Label lblstatus = (Label)gvState.Rows[e.NewEditIndex].FindControl("lblStateStatus");
            LinkButton lnkbtn = (LinkButton)gvState.Rows[e.NewEditIndex].FindControl("imbtngvprospectus");
            //hfchkEdit.Value = "1";
            upRM.Triggers.Add(new PostBackTrigger { ControlID = lnkbtn.UniqueID });
          

            string status = lblstatus.Text;
            if (status != "Deactive")
            {
                //hfchkEdit.Value = "1";
                gvState.EditIndex = e.NewEditIndex;

                Label lblStateID = (Label)gvState.Rows[e.NewEditIndex].FindControl("lblStateID");
                Label lblRegionCode = (Label)gvState.Rows[e.NewEditIndex].FindControl("lblReasonCode");
                Label lblRegionName = (Label)gvState.Rows[e.NewEditIndex].FindControl("lblStateName");
                hfStateID.Value = lblStateID.Text;

                txtStateName.Text = lblRegionName.Text;
                txtRegioncode.Text = lblRegionCode.Text;
                

                btnSubmit.Text = "Update";
            }
            else
            {
                //hfchkEdit.Value = "0";
                //lblMessage.ForeColor = System.Drawing.Color.Red;
                //ShowUnSuccessTost("Record is Deactivated You Can Not Edit It!");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record is Deactivated You Can Not Edit It!!!')", true);
                uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
            }
        
        
           upRM.Update();
        }

        //protected void gvState_RowEditing(object sender, GridViewEditEventArgs e)
        //{
        //    Label lblstatus = (Label)gvState.Rows[e.NewEditIndex].FindControl("lblRegionStatus");
        //    string status = lblstatus.Text;
        //    if (status != "Deactive")
        //    {
        //        hfchkEdit.Value = "1";
        //        gvState.EditIndex = e.NewEditIndex;

        //        Label lblStateID = (Label)gvState.Rows[e.NewEditIndex].FindControl("lblStateID");

        //        Label lblRegionName = (Label)gvState.Rows[e.NewEditIndex].FindControl("lblStateName");
        //        hfStateID.Value = lblStateID.Text;

        //        txtStateName.Text = lblRegionName.Text;
        //        btnSubmit.Text = "Update";
        //    }
        //    else
        //    {
        //        hfchkEdit.Value = "0";
        //        //lblMessage.ForeColor = System.Drawing.Color.Red;
        //        //ShowUnSuccessTost("Record is Deactivated You Can Not Edit It!");
        //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record is Deactivated You Can Not Edit It!!!')", true);
        //    }
        //}

        //protected void gvState_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //    Label lblstatus = (Label)gvState.Rows[e.NewEditIndex].FindControl("lblRegionStatus");
        //    string status = lblstatus.Text;
        //    if (status != "Deactive")
        //    {
        //        hfchkEdit.Value = "1";
        //        gvState.EditIndex = e.NewEditIndex;

        //        Label lblStateID = (Label)gvState.Rows[e.NewEditIndex].FindControl("lblStateID");

        //        Label lblRegionName = (Label)gvState.Rows[e.NewEditIndex].FindControl("lblStateName");
        //        hfStateID.Value = lblStateID.Text;

        //        txtStateName.Text = lblRegionName.Text;
        //        btnSubmit.Text = "Update";
        //    }
        //    else
        //    {
        //        hfchkEdit.Value = "0";
        //        //lblMessage.ForeColor = System.Drawing.Color.Red;
        //        //ShowUnSuccessTost("Record is Deactivated You Can Not Edit It!");
        //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record is Deactivated You Can Not Edit It!!!')", true);
        //    }
        //}
    }
}