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
    public partial class MonthlyEntitlementLimits : System.Web.UI.Page
    {
        IMonthlyEntitleMentLimitsPresenter monthlyEntitleMentLimitsPresenter = (new Resolver()).ResolverIMonthlyEntitleMentLimits();
        MonthlyEntitleMentLimitsDTO monthlyEntitleMentLimitsDTO = new MonthlyEntitleMentLimitsDTO();


        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Monthly Entitlement Limits";
                FillGrid();
                FillDataInDropdownDesignation();
                FillMonthlyEntitlements();
            }

        }

        private void FillMonthlyEntitlements()
        {
            DataSet ds = monthlyEntitleMentLimitsPresenter.FillMonthlyEntitlements();
            if (Common.IsValidDataSet(ds))
            {
                ddlMonthlyEntitlements.DataSource = ds;
                ddlMonthlyEntitlements.DataTextField = "MonthlyEntitlementsDes";
                ddlMonthlyEntitlements.DataValueField = "MonthlyEntitlementsID";
                ddlMonthlyEntitlements.DataBind();

            }
            else
            {
                ddlMonthlyEntitlements.DataSource = null;
                ddlMonthlyEntitlements.DataBind();
            }
            ddlMonthlyEntitlements.Items.Insert(0, "Select");
        }



        private void FillDataInDropdownDesignation()
        {
            DataSet ds = monthlyEntitleMentLimitsPresenter.FillDesignationDropdown();
            if (Common.IsValidDataSet(ds))
            {
                ddlDesignation.DataSource = ds;
                ddlDesignation.DataTextField = "Designations";
                ddlDesignation.DataValueField = "DesignationID";
                ddlDesignation.DataBind();
            }
            else
            {
                ddlDesignation.DataSource = null;
                ddlDesignation.DataBind();
            }
            ddlDesignation.Items.Insert(0, "Select");
        }

        private void FillGrid()
        {
            DataSet ds = monthlyEntitleMentLimitsPresenter.FillGrid();
            if (Common.IsValidDataSet(ds))
            {
                gvmonthlyEntitlelimits.DataSource = ds;
                gvmonthlyEntitlelimits.DataBind();
                gvmonthlyEntitlelimits.UseAccessibleHeader = true;
                gvmonthlyEntitlelimits.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvmonthlyEntitlelimits.DataSource = null;
                gvmonthlyEntitlelimits.DataBind();

            }
        }
        public void ClearData()
        {
            txtDescription.Text = "";
            txtLimits.Text = "";
            ddlDesignation.SelectedIndex = -1;
            ddlMonthlyEntitlements.SelectedIndex = -1;
        }
        protected void gvUOM_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvmonthlyEntitlelimits.PageIndex = e.NewPageIndex;
        }



        protected void ddlDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillDataInTextControl(ddlDesignation.SelectedItem.Text);

        }

        private void FillDataInTextControl(string DesignationDescription)
        {
            monthlyEntitleMentLimitsDTO.Designation = DesignationDescription;
            //string DescriptionName= DesignationDescription
            DataSet ds = monthlyEntitleMentLimitsPresenter.GetDescription(monthlyEntitleMentLimitsDTO);
            if (Common.IsValidDataSet(ds))
            {
                txtDescription.Text = ds.Tables[0].Rows[0][0].ToString();
            }
            else
            {
                //ddlDistrict.DataSource = null;
                //ddlDistrict.DataBind();
            }
        }

        protected void btnSubmit_Click1(object sender, EventArgs e)
        {
            bool result;
            //monthlyEntitleMentLimitsDTO.Designation = ddlDesignation.SelectedValue.ToString();
            //monthlyEntitleMentLimitsDTO.Description = txtDescription.Text;
            //monthlyEntitleMentLimitsDTO.MonthlyEntitlements = ddlMonthlyEntitlements.SelectedValue.ToString();
            //monthlyEntitleMentLimitsDTO.Limits = txtLimits.Text;

            //if (ddlMonthlyEntitlements.SelectedValue != null)
            //{
            //    monthlyEntitleMentLimitsDTO.MonthlyEntitlements = ddlMonthlyEntitlements.SelectedValue.ToString();
            //}
            //else
            //{
            //    ddlMonthlyEntitlements.SelectedValue = "0";
            //}

            if (btnSubmit.Text == "Submit")
            {
                monthlyEntitleMentLimitsDTO.Designation = ddlDesignation.SelectedValue.ToString();
                monthlyEntitleMentLimitsDTO.Description = txtDescription.Text;
                monthlyEntitleMentLimitsDTO.MonthlyEntitlements = ddlMonthlyEntitlements.SelectedValue.ToString();
                monthlyEntitleMentLimitsDTO.Limits = txtLimits.Text;
                result = monthlyEntitleMentLimitsPresenter.InsertMEL(monthlyEntitleMentLimitsDTO);
                if (result == true)
                {
                    uscMsgBox1.AddMessage("Record inserted successfully!!!", uscMsgBox.enmMessageType.Success);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    FillGrid();
                    hfchkEdit.Value = "0";
                    ClearData();
               
                }
                else
                {
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    FillGrid();
                    ClearData();
                }

            }

            else
            {
                monthlyEntitleMentLimitsDTO.ID = Session["Id"].ToString();
                monthlyEntitleMentLimitsDTO.Designation = ddlDesignation.Text;
                monthlyEntitleMentLimitsDTO.Description = txtDescription.Text;
                monthlyEntitleMentLimitsDTO.MonthlyEntitlements = ddlMonthlyEntitlements.Text;
                monthlyEntitleMentLimitsDTO.Limits = txtLimits.Text;
                result = monthlyEntitleMentLimitsPresenter.UpdateMEL(monthlyEntitleMentLimitsDTO);
                if (result == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillGrid();
                    btnSubmit.Text = "Submit";
                    hfchkEdit.Value = "0";
                }
                else
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    FillGrid();
                    ClearData();
                }
            }
            
        }


        protected void gvmonthlyEntitlelimits_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);
             
                int pageSize = gvmonthlyEntitlelimits.PageSize;
                int pageIndex = gvmonthlyEntitlelimits.PageIndex;
                int pageAdder = pageSize * pageIndex;

              

                CheckBox chkbox = new CheckBox();
                int Rows = gvmonthlyEntitlelimits.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvmonthlyEntitlelimits.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }


                Label lblID = (Label)gvmonthlyEntitlelimits.Rows[RowIndex].FindControl("lblID");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblDesignation = (Label)gvmonthlyEntitlelimits.Rows[RowIndex].FindControl("lblDesignation");
                HiddenField hfDesignationID = (HiddenField)gvmonthlyEntitlelimits.Rows[RowIndex].FindControl("hfDesignationID");
                Label lblDescription = (Label)gvmonthlyEntitlelimits.Rows[RowIndex].FindControl("lblDescription");
                Label lblMonthlyEntitlements = (Label)gvmonthlyEntitlelimits.Rows[RowIndex].FindControl("lblMonthlyEntitlements");
                HiddenField hfMonthlyEntitlements = (HiddenField)gvmonthlyEntitlelimits.Rows[RowIndex].FindControl("hfMonthlyEntitlements");

                Label lblLimits = (Label)gvmonthlyEntitlelimits.Rows[RowIndex].FindControl("lblLimits");

                try
                {
                    ddlDesignation.SelectedValue = hfDesignationID.Value;

                   
                }
                catch (Exception ex)
                {
                    throw ex;

                }
                try
                {
                    ddlMonthlyEntitlements.SelectedValue = hfMonthlyEntitlements.Value;
                }

                catch (Exception ex)
                {
                    throw ex;

                }

                ID = lblID.Text;
                Session["Id"]= lblID.Text;
                ddlDesignation.SelectedItem.Text = lblDesignation.Text;

             

                txtDescription.Text = lblDescription.Text;

                ddlMonthlyEntitlements.SelectedItem.Text = lblMonthlyEntitlements.Text;

                txtLimits.Text = lblLimits.Text;
                btnSubmit.Text = "Update";
            }

        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvmonthlyEntitlelimits.Rows.Count;
            string ID = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvmonthlyEntitlelimits.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvmonthlyEntitlelimits.Rows[i].FindControl("lblID");
                    ID += lblID.Text + ",";

                }
            }

            if (ID != "")
            {

                ID = ID.Remove(ID.Length - 1, 1);
                monthlyEntitleMentLimitsDTO.ID = ID;
                monthlyEntitleMentLimitsDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, true);
                bool flag = monthlyEntitleMentLimitsPresenter.ActivateDeactivate(monthlyEntitleMentLimitsDTO);
                if (flag == true)
                {
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    FillGrid();
                    ClearData();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }

        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {

            //UOMManager obj = new UOMManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvmonthlyEntitlelimits.Rows.Count;
            string ID = "";
            Label lblTransportTypeID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvmonthlyEntitlelimits.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblTransportTypeID = (Label)gvmonthlyEntitlelimits.Rows[i].FindControl("lblID");
                    ID += lblTransportTypeID.Text + ",";

                }
            }

            if (ID != "")
            {
                ID = ID.Remove(ID.Length - 1, 1);
                monthlyEntitleMentLimitsDTO.ID = ID;
                monthlyEntitleMentLimitsDTO.status = false;

                bool flag = monthlyEntitleMentLimitsPresenter.ActivateDeactivate(monthlyEntitleMentLimitsDTO);
                if (flag == true)
                {
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records deactivated successfully!!!')", true);
                    FillGrid();
                    ClearData();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }

        }
    }
}




