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
    public partial class MonthlyEntitlements : System.Web.UI.Page
    {
      IMonthlyEntitlementsPresenter monthlyEntitlementsPresenter = (new Resolver()).ResolverMonthlyEntitlementsPresenter();
      MonthlyEntitlementsDTO monthlyEntitlementsDTO = new MonthlyEntitlementsDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Monthly Entitlements";
                FillData();
            }
        }

        private void FillData()
        {
            DataSet ds = monthlyEntitlementsPresenter.MonthlyEntitlementsDetails();
            if (Common.IsValidDataSet(ds))
            {
                gvMonthlyEntitlements.DataSource = ds;
                gvMonthlyEntitlements.DataBind();
                gvMonthlyEntitlements.UseAccessibleHeader = true;
                gvMonthlyEntitlements.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvMonthlyEntitlements.DataSource = null;
                gvMonthlyEntitlements.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                //bool result = obj.InsertUOM(txtUOMName.Text, txtUOMDescription.Text);
                monthlyEntitlementsDTO.MonthlyEntitlementsType = txtType.Text;
                monthlyEntitlementsDTO.MonthlyEntitlementsDes = txtDescription.Text;
                bool result = monthlyEntitlementsPresenter.InsertMonthlyEntitlements(monthlyEntitlementsDTO);//txtType.Text, txtUOMDescription.Text
                if (result == true)
                {

                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();
                    ClearData();
                    hfchkEdit.Value = "0";

                }
                else
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    FillData();

                }
            }
            else
            {
                //transportTypeDTO.TransportTypeID = hfUOMId.Value;
                monthlyEntitlementsDTO.MonthlyEntitlementsID = hfMonthlyId.Value;
                monthlyEntitlementsDTO.MonthlyEntitlementsType = txtType.Text;
                monthlyEntitlementsDTO.MonthlyEntitlementsDes = txtDescription.Text;
                //bool result = obj.UpdateUOM(hfUOMId.Value, txtUOMName.Text, txtUOMDescription.Text);
                bool result = monthlyEntitlementsPresenter.UpdateMonthlyEntitlements(monthlyEntitlementsDTO);
                if (result == true)
                {

                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();
                    ClearData();
                    btnSubmit.Text = "Submit";
                    hfchkEdit.Value = "0";

                    //upRM.Update();
                }
                else
                {
                    ClearData();
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    FillData();

                }
            }

        }

        public void ClearData()
        {
            txtType.Text = "";
            txtDescription.Text = "";

            //chkboxSelectAll.Checked = false;

        }

     
        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvMonthlyEntitlements.Rows.Count;
            string MonthlyId = "";
            Label lblTransportTypeID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvMonthlyEntitlements.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    Label lblMonthlyEntitlementsID = (Label)gvMonthlyEntitlements.Rows[i].FindControl("lblMonthlyEntitlementsID");
                    MonthlyId += lblMonthlyEntitlementsID.Text + ",";

                }
            }

            if (MonthlyId != "")
            {
                MonthlyId = MonthlyId.Remove(MonthlyId.Length - 1, 1);
                monthlyEntitlementsDTO.MonthlyEntitlementsID = MonthlyId;
                monthlyEntitlementsDTO.status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = monthlyEntitlementsPresenter.ActivateDeactivate(monthlyEntitlementsDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();

                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
            }

        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvMonthlyEntitlements.Rows.Count;
            string MonthlyId = "";
            Label lblMonthlyEntitlementsID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvMonthlyEntitlements.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblMonthlyEntitlementsID = (Label)gvMonthlyEntitlements.Rows[i].FindControl("lblMonthlyEntitlementsID");
                    MonthlyId += lblMonthlyEntitlementsID.Text + ",";

                }
            }

            if (MonthlyId != "")
            {
                MonthlyId = MonthlyId.Remove(MonthlyId.Length - 1, 1);
                monthlyEntitlementsDTO.MonthlyEntitlementsID = MonthlyId;
                monthlyEntitlementsDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = monthlyEntitlementsPresenter.ActivateDeactivate(monthlyEntitlementsDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();

                }
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
            }
        }

        protected void gvMonthlyEntitlements_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvMonthlyEntitlements.PageSize;
                int pageIndex = gvMonthlyEntitlements.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvMonthlyEntitlements.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvMonthlyEntitlements.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblTransportTypeID = (Label)gvMonthlyEntitlements.Rows[RowIndex].FindControl("lblMonthlyEntitlementsID");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblTransportType = (Label)gvMonthlyEntitlements.Rows[RowIndex].FindControl("lblMonthlyEntitlementsType");
                Label lblTransportDes = (Label)gvMonthlyEntitlements.Rows[RowIndex].FindControl("lblMonthlyEntitlementsDes");
                hfMonthlyId.Value = lblTransportTypeID.Text;
                txtType.Text = lblTransportType.Text;
                txtDescription.Text = lblTransportDes.Text;
                btnSubmit.Text = "Update";
            }
        }
    }

}