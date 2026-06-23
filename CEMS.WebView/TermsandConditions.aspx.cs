using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DataAccess;
using CEMS.DTO;
using System.Data;
using System.Data.SqlClient;
using CEMS.Utility.DataAccessUtility;
using System.Configuration;
using CEMS.WebView;
using CEMS.WebView.ExtensionMethod;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class TermsandConditions : System.Web.UI.Page
    {
        TermsAndConditionsDataAccess termsAndConditionsDataAccess = new TermsAndConditionsDataAccess();
        TermsAndConditionsDTO termsAndConditionsDTO = new TermsAndConditionsDTO();
        string DealerID;
        public static string DealerId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                //var dealerId = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Secondary Invoice Declarations";
                FillData();
               
            }

        }

        private void FillData()
        {
            DataSet ds = termsAndConditionsDataAccess.TermsnConditionsDetails();
            if (Common.IsValidDataSet(ds))
            {
                gvTermsandConditions.DataSource = ds;
                gvTermsandConditions.DataBind();
                gvTermsandConditions.UseAccessibleHeader = true;
                gvTermsandConditions.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvTermsandConditions.DataSource = null;
                gvTermsandConditions.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                termsAndConditionsDTO.DealerId = Session["DealerID"].ToString();

                termsAndConditionsDTO.TermsAndConditions = txttermsandconditions.Text;
                //termsAndConditionsDTO.DealerId = txtDealerId.Text;
                DataSet result = termsAndConditionsDataAccess.InsertTermsnConditions(termsAndConditionsDTO);//txtType.Text, txtUOMDescription.Text
                if (result!=null)
                {
                    uscMsgBox1.AddMessage("Record Inserted Successfully", uscMsgBox.enmMessageType.Attention);
                    //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    FillData();
                    hfchkEdit.Value = "0";
                   // ClearData();

                }
                else
                {
                    //ClearData();
                    uscMsgBox1.AddMessage("Oops some error occured", uscMsgBox.enmMessageType.Attention);
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    FillData();

                }
            }
            else
            {
                //transportTypeDTO.TransportTypeID = hfUOMId.Value;
                termsAndConditionsDTO.ID = hfTermsnConditions.Value;
                termsAndConditionsDTO.TermsAndConditions = txttermsandconditions.Text;
                termsAndConditionsDTO.DealerId = txtDealerId.Text;
                //bool result = obj.UpdateUOM(hfUOMId.Value, txtUOMName.Text, txtUOMDescription.Text);
                bool result = termsAndConditionsDataAccess.UpdateTermsnConditions(termsAndConditionsDTO);
                if (result == true)
                {
                    // ClearData();
                    uscMsgBox1.AddMessage("Record updated Successfully", uscMsgBox.enmMessageType.Attention);
                   // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    FillData();
                    btnSubmit.Text = "Submit";
                    hfchkEdit.Value = "0";

                    //upRM.Update();
                }
                else
                {
                    //ClearData();
                    uscMsgBox1.AddMessage("Oops some error occured", uscMsgBox.enmMessageType.Attention);
                 //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    FillData();


                }
            }
        }

        protected void gvTermsandConditions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvTermsandConditions.PageSize;
                int pageIndex = gvTermsandConditions.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvTermsandConditions.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvTermsandConditions.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblTermsandConditionID = (Label)gvTermsandConditions.Rows[RowIndex].FindControl("lblTermsandConditionID");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblDealerID = (Label)gvTermsandConditions.Rows[RowIndex].FindControl("lblDealerID");
                Label lblTermsAndConditions = (Label)gvTermsandConditions.Rows[RowIndex].FindControl("lblTermsAndConditions");
                hfTermsnConditions.Value = lblTermsandConditionID.Text;
                txtDealerId.Text = lblDealerID.Text;
                txttermsandconditions.Text = lblTermsAndConditions.Text;
                btnSubmit.Text = "Update";
            }
        }

        public void ClearData()
        {
            txttermsandconditions.Text = "";
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvTermsandConditions.Rows.Count;
            string TermsnCondiID = "";
            Label lblTermsandConditionID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvTermsandConditions.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblTermsandConditionID = (Label)gvTermsandConditions.Rows[i].FindControl("lblTermsandConditionID");
                    TermsnCondiID += lblTermsandConditionID.Text + ",";

                }
            }

            if (TermsnCondiID != "")
            {
                TermsnCondiID = TermsnCondiID.Remove(TermsnCondiID.Length - 1, 1);
                termsAndConditionsDTO.ID = TermsnCondiID;
                termsAndConditionsDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = termsAndConditionsDataAccess.ActivateDeactivate(termsAndConditionsDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    uscMsgBox1.AddMessage("Records Activated successfully", uscMsgBox.enmMessageType.Attention);
                  //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    FillData();

                }
            }
            else
            {
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
              //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }

        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvTermsandConditions.Rows.Count;
            string TermsnCondiID = "";
            Label lblTermsandConditionID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvTermsandConditions.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblTermsandConditionID = (Label)gvTermsandConditions.Rows[i].FindControl("lblTermsandConditionID");
                    TermsnCondiID += lblTermsandConditionID.Text + ",";

                }
            }

            if (TermsnCondiID != "")
            {
                TermsnCondiID = TermsnCondiID.Remove(TermsnCondiID.Length - 1, 1);
                termsAndConditionsDTO.ID = TermsnCondiID;
                termsAndConditionsDTO.status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = termsAndConditionsDataAccess.ActivateDeactivate(termsAndConditionsDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    uscMsgBox1.AddMessage("Records Deactivated successfully", uscMsgBox.enmMessageType.Attention);
                 //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                    FillData();

                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
               // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }

        }
    }
}