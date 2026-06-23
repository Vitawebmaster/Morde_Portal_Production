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
    public partial class CPCCustomerGroup : System.Web.UI.Page
    {

        ICRCCUSTGROUPPresenter cRCCUSTGROUPPresenter = (new Resolver()).ResolverICRCCUSTGROUPPresenter();
        CRCCUSTGROUPDTO cRCCUSTGROUPDTO = new CRCCUSTGROUPDTO();

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {
                cpccus();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "CPC Customer Group";
            }
        }
        private void cpccus()
        {
            DataSet ds = cRCCUSTGROUPPresenter.cpccus();
            if (Common.IsValidDataSet(ds))
            {
                gvCpcCust.DataSource = ds;
                gvCpcCust.DataBind();
            }
            else
            {
                gvCpcCust.DataSource = null;
                gvCpcCust.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            bool result;
            //bool result = obj.InsertUOM(txtUOMName.Text, txtUOMDescription.Text);

            cRCCUSTGROUPDTO.GroupName = txtgroupname.Text;
            cRCCUSTGROUPDTO.Description = txtDiscription.Text;

            if (btnSubmit.Text == "Submit")
            {
                cRCCUSTGROUPDTO.GroupName = txtgroupname.Text;
                cRCCUSTGROUPDTO.Description = txtDiscription.Text;
                result = cRCCUSTGROUPPresenter.InsertCRCCustomerGroup(cRCCUSTGROUPDTO);//txtUOMName.Text, txtUOMDescription.Text
                if (result == true)
                {
                    //ShowSuccessToast("Record Inserted Successfully");
                    hfchkEdit.Value = "0";
                    uscMsgBox1.AddMessage("Record Inserted Successfully", uscMsgBox.enmMessageType.Success);
                   // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    cpccus();
                    ClearData();

                }
                else
                {
                    //ShowUnSuccessTost("Oops some error occured");
                    uscMsgBox1.AddMessage("Oops some error occured", uscMsgBox.enmMessageType.Error);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    cpccus();
                    ClearData();

                }

            }
            else
            {
                cRCCUSTGROUPDTO.ID = ID.Value;
                cRCCUSTGROUPDTO.GroupName = txtgroupname.Text;
                cRCCUSTGROUPDTO.Description = txtDiscription.Text;
                result = cRCCUSTGROUPPresenter.Update(cRCCUSTGROUPDTO);
            }
            if (result == true)
            {
                //ShowSuccessToast("Record Inserted Successfully");
                hfchkEdit.Value = "0";
                btnSubmit.Text = "Submit";
                uscMsgBox1.AddMessage("Record Updated Successfully", uscMsgBox.enmMessageType.Success);
               // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Updated Successfully!!!')", true);
                cpccus();
                ClearData();

            }
            else
            {
                //ShowUnSuccessTost("Oops some error occured");
                //hfchkEdit.Value = "0";
                uscMsgBox1.AddMessage("Oops some error occured", uscMsgBox.enmMessageType.Error);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                cpccus();
                ClearData();

            }


        }
        public void ClearData()
        {
            txtgroupname.Text = "";
            txtDiscription.Text = "";
            //ddlBuom.SelectedIndex = -1;
            // ddlAUOM.SelectedIndex = -1;
        }
        protected void gvUOM_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvCpcCust.PageIndex = e.NewPageIndex;
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearData();
            // gvUOMConversion.DataSource = null;
            //  gvUOMConversion.DataBind();
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvCpcCust.Rows.Count;
            string ID = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCpcCust.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvCpcCust.Rows[i].FindControl("lblID");
                    ID += lblID.Text + ",";

                }
            }

            if (ID != "")
            {

                ID = ID.Remove(ID.Length - 1, 1);
                cRCCUSTGROUPDTO.ID = ID;
                cRCCUSTGROUPDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, true);
                bool flag = cRCCUSTGROUPPresenter.ActivateDeactivate(cRCCUSTGROUPDTO);//UOMIds, true
                if (flag == true)
                {
                    //ShowSuccessToast("Records Activated successfully.");
                    uscMsgBox1.AddMessage("Records Activated successfully", uscMsgBox.enmMessageType.Success);
                   // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    cpccus();
                    ClearData();
                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
              //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }

        }


        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            //UOMManager obj = new UOMManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvCpcCust.Rows.Count;
            string ID = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCpcCust.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvCpcCust.Rows[i].FindControl("lblID");
                    ID += lblID.Text + ",";

                }
            }

            if (ID != "")
            {
                ID = ID.Remove(ID.Length - 1, 1);
                cRCCUSTGROUPDTO.ID = ID;
                cRCCUSTGROUPDTO.status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = cRCCUSTGROUPPresenter.ActivateDeactivate(cRCCUSTGROUPDTO);//UOMIds, false
                if (flag == true)
                {
                    //ShowSuccessToast("Records deactivated successfully.");
                    uscMsgBox1.AddMessage("Records deactivated successfully", uscMsgBox.enmMessageType.Success);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records deactivated successfully!!!')", true);
                    cpccus();
                    ClearData();
                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
              //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }
        }

        protected void gvCpcCust_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                hfchkEdit.Value = "1";
                int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvCpcCust.PageSize;
                int pageIndex = gvCpcCust.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvCpcCust.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvCpcCust.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblID = (Label)gvCpcCust.Rows[RowIndex].FindControl("lblID");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblStatus = (Label)gvCpcCust.Rows[RowIndex].FindControl("lblGroupName");
                Label lblDescription = (Label)gvCpcCust.Rows[RowIndex].FindControl("lblDescription");
                ID.Value = lblID.Text;
                txtgroupname.Text = lblStatus.Text;
                txtDiscription.Text = lblDescription.Text;
                btnSubmit.Text = "Update";
            }
        }
    }
}