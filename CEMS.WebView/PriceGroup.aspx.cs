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
    public partial class PriceGroup : System.Web.UI.Page
    {
        IPriceGroupPresenter priceGroupPresenter = (new Resolver()).ResolverPriceGroupPresenter();
        PriceGroupDTO priceGroupDTO = new PriceGroupDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Price Group";
                FillData();
            }

        }

        private void FillData()
        {
            DataSet ds = priceGroupPresenter.PriceGroupDetails();
            if (Common.IsValidDataSet(ds))
            {
                gvPriceGroup.DataSource = ds;
                gvPriceGroup.DataBind();
                gvPriceGroup.UseAccessibleHeader = true;
                gvPriceGroup.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvPriceGroup.DataSource = null;
                gvPriceGroup.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                //bool result = obj.InsertUOM(txtUOMName.Text, txtUOMDescription.Text);
                priceGroupDTO.PriceGroup = txtPriceGroup.Text;
                priceGroupDTO.Description = txtDescription.Text;
                bool result = priceGroupPresenter.InsertPriceGroup(priceGroupDTO);//txtType.Text, txtUOMDescription.Text
                if (result == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();

                }
                else
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Attention);
                    FillData();

                }
            }
            else
            {
                //transportTypeDTO.TransportTypeID = hfUOMId.Value;
                priceGroupDTO.PriceGroupID = hfPriceId.Value;
                priceGroupDTO.PriceGroup = txtPriceGroup.Text;
                priceGroupDTO.Description = txtDescription.Text;
                //bool result = obj.UpdateUOM(hfUOMId.Value, txtUOMName.Text, txtUOMDescription.Text);
                bool result = priceGroupPresenter.UpdatePriceGroup(priceGroupDTO);
                if (result == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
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
            txtPriceGroup.Text = "";
            txtDescription.Text = "";

            //chkboxSelectAll.Checked = false;

        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvPriceGroup.Rows.Count;
            string PriceId = "";
            Label lblPriceGroupID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvPriceGroup.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                     lblPriceGroupID = (Label)gvPriceGroup.Rows[i].FindControl("lblPriceGroupID");
                    PriceId += lblPriceGroupID.Text + ",";

                }
            }

            if (PriceId != "")
            {
                PriceId = PriceId.Remove(PriceId.Length - 1, 1);
                priceGroupDTO.PriceGroupID = PriceId;
                priceGroupDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = priceGroupPresenter.ActivateDeactivate(priceGroupDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();

                }
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
            }


        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvPriceGroup.Rows.Count;
            string PriceId = "";
            Label lblPriceGroupID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvPriceGroup.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblPriceGroupID = (Label)gvPriceGroup.Rows[i].FindControl("lblPriceGroupID");
                    PriceId += lblPriceGroupID.Text + ",";

                }
            }

            if (PriceId != "")
            {
                PriceId = PriceId.Remove(PriceId.Length - 1, 1);
                priceGroupDTO.PriceGroupID = PriceId;
                priceGroupDTO.status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = priceGroupPresenter.ActivateDeactivate(priceGroupDTO);//TransportID, false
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
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
            }
        }

        protected void gvPriceGroup_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvPriceGroup.PageSize;
                int pageIndex = gvPriceGroup.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvPriceGroup.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvPriceGroup.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblPriceGroupID = (Label)gvPriceGroup.Rows[RowIndex].FindControl("lblPriceGroupID");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblPriceGroup = (Label)gvPriceGroup.Rows[RowIndex].FindControl("lblPriceGroup");
                Label lblDescription = (Label)gvPriceGroup.Rows[RowIndex].FindControl("lblDescription");
                hfPriceId.Value = lblPriceGroupID.Text;
                txtPriceGroup.Text = lblPriceGroup.Text;
                txtDescription.Text = lblDescription.Text;
                btnSubmit.Text = "Update";
            }
        }
    }
}