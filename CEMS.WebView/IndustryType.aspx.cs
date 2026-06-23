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
    public partial class IndustryType : System.Web.UI.Page
    {
        IIndustryTypePresenter industryTypePresenter = (new Resolver()).ResolverIndustryTypePresenter();
        IndustryTypeDTO industryTypeDTO = new IndustryTypeDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                FillData();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Industry Type";
            }

        }

        private void FillData()
        {
            DataSet ds = industryTypePresenter.IndustryTypeDetails();
            if (Common.IsValidDataSet(ds))
            {
                gvIndustryType.DataSource = ds;
                gvIndustryType.DataBind();
                gvIndustryType.UseAccessibleHeader = true;
                gvIndustryType.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvIndustryType.DataSource = null;
                gvIndustryType.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                //bool result = obj.InsertUOM(txtUOMName.Text, txtUOMDescription.Text);
                industryTypeDTO.IndustryType = txtTypeOfIndustry.Text;
                //transportTypeDTO.TransportDes = txtDescription.Text;
                bool result = industryTypePresenter.InsertIndustryType(industryTypeDTO);//txtType.Text, txtUOMDescription.Text
                if (result == true)
                {
                    ClearData();
                    hfchkEdit.Value = "0";
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();

                }
                else
                {
                    ClearData();
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    FillData();

                }
            }
            else
            {
                //transportTypeDTO.TransportTypeID = hfUOMId.Value;
                industryTypeDTO.IndustryTypeID = hfIndustryId.Value;
                industryTypeDTO.IndustryType = txtTypeOfIndustry.Text;
                // transportTypeDTO.TransportDes = txtDescription.Text;
                //bool result = obj.UpdateUOM(hfUOMId.Value, txtUOMName.Text, txtUOMDescription.Text);
                bool result = industryTypePresenter.UpdateIndustryType(industryTypeDTO);
                if (result == true)
                {
                    ClearData();
                    hfchkEdit.Value = "0";
                    btnSubmit.Text = "Submit";
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();

                    //upRM.Update();
                }
                else
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    FillData();


                }
            }
        }

        public void ClearData()
        {
            txtTypeOfIndustry.Text = "";
            // txtDescription.Text = "";

            //chkboxSelectAll.Checked = false;

        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvIndustryType.Rows.Count;
            string IndustryId = "";
            Label lblIndustryTypeID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvIndustryType.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblIndustryTypeID = (Label)gvIndustryType.Rows[i].FindControl("lblIndustryTypeID");
                    IndustryId += lblIndustryTypeID.Text + ",";

                }
            }

            if (IndustryId != "")
            {
                IndustryId = IndustryId.Remove(IndustryId.Length - 1, 1);
                industryTypeDTO.IndustryTypeID = IndustryId;
                industryTypeDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = industryTypePresenter.ActivateDeactivate(industryTypeDTO);//TransportID, false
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

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvIndustryType.Rows.Count;
            string IndustryId = "";
            Label lblIndustryTypeID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvIndustryType.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblIndustryTypeID = (Label)gvIndustryType.Rows[i].FindControl("lblIndustryTypeID");
                    IndustryId += lblIndustryTypeID.Text + ",";

                }
            }

            if (IndustryId != "")
            {
                IndustryId = IndustryId.Remove(IndustryId.Length - 1, 1);
                industryTypeDTO.IndustryTypeID = IndustryId;
                industryTypeDTO.status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = industryTypePresenter.ActivateDeactivate(industryTypeDTO);//TransportID, false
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

        protected void gvIndustryType_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvIndustryType.PageSize;
                int pageIndex = gvIndustryType.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvIndustryType.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvIndustryType.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblIndustryTypeID = (Label)gvIndustryType.Rows[RowIndex].FindControl("lblIndustryTypeID");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblIndustryType = (Label)gvIndustryType.Rows[RowIndex].FindControl("lblIndustryType");
                //Label lblTransportDes = (Label)gvTransportType.Rows[RowIndex].FindControl("lblTransportDes");
                hfIndustryId.Value = lblIndustryTypeID.Text;
                txtTypeOfIndustry.Text = lblIndustryType.Text;
                //txtDescription.Text = lblTransportDes.Text;
                btnSubmit.Text = "Update";
            }
        }
    }
}