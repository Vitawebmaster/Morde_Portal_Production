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
    public partial class CustomerType : System.Web.UI.Page
    {
        ICustomerTypePresenter customerTypePresenter = (new Resolver()).ResolverCustomerTypePresenter();
        CustomerTypeDTO customerTypeDTO = new CustomerTypeDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                FillData();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Customer Type";
            }

        }

        private void FillData()
        {
            DataSet ds = customerTypePresenter.CustomerTypeDetails();
            if (Common.IsValidDataSet(ds))
            {
                gvCustomerType.DataSource = ds;
                gvCustomerType.DataBind();
                gvCustomerType.UseAccessibleHeader = true;
                gvCustomerType.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvCustomerType.DataSource = null;
                gvCustomerType.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                //bool result = obj.InsertUOM(txtUOMName.Text, txtUOMDescription.Text);
                customerTypeDTO.SapKey = txtSapKey.Text;
                customerTypeDTO.Description = txtDescription.Text;
                bool result = customerTypePresenter.InsertCustomerType(customerTypeDTO);//txtType.Text, txtUOMDescription.Text
                if (result == true)
                {
                    ClearData();
                    hfchkEdit.Value = "0";
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record inserted successfully", uscMsgBox.enmMessageType.Success);
                    FillData();

                }
                else
                {
                    ClearData();
                    //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occurred", uscMsgBox.enmMessageType.Error);
                    FillData();

                }
            }
            else
            {
                //transportTypeDTO.TransportTypeID = hfUOMId.Value;
                customerTypeDTO.SapKeyID = hfSapId.Value;
                customerTypeDTO.SapKey = txtSapKey.Text;
                customerTypeDTO.Description = txtDescription.Text;
                //bool result = obj.UpdateUOM(hfUOMId.Value, txtUOMName.Text, txtUOMDescription.Text);
                bool result = customerTypePresenter.UpdateCustomerType(customerTypeDTO);
                if (result == true)
                {
                    ClearData();
                    hfchkEdit.Value = "0";
                    btnSubmit.Text = "Submit";
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record updated successfully", uscMsgBox.enmMessageType.Success);
                    FillData();

                    //upRM.Update();
                }
                else
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occurred", uscMsgBox.enmMessageType.Error);
                    FillData();


                }
            }
        }

        public void ClearData()
        {
            txtSapKey.Text = "";
            txtDescription.Text = "";

            //chkboxSelectAll.Checked = false;

        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvCustomerType.Rows.Count;
            string SapId = "";
            Label lblSapKeyID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCustomerType.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblSapKeyID = (Label)gvCustomerType.Rows[i].FindControl("lblSapKeyID");
                    SapId += lblSapKeyID.Text + ",";

                }
            }

            if (SapId != "")
            {
                SapId = SapId.Remove(SapId.Length - 1, 1);
                customerTypeDTO.SapKeyID = SapId;
                customerTypeDTO.status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = customerTypePresenter.ActivateDeactivate(customerTypeDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Deactivated successfully", uscMsgBox.enmMessageType.Success);
                    FillData();

                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No records selected", uscMsgBox.enmMessageType.Attention);
            }
        }

        protected void gvCustomerType_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvCustomerType.PageSize;
                int pageIndex = gvCustomerType.PageIndex;
                int pageAdder = pageSize * pageIndex;



                CheckBox chkbox = new CheckBox();
                int Rows = gvCustomerType.Rows.Count;

                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvCustomerType.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblSapKeyID = (Label)gvCustomerType.Rows[RowIndex].FindControl("lblSapKeyID");
                Label lblSapKey = (Label)gvCustomerType.Rows[RowIndex].FindControl("lblSapKey");
                Label lblDescription = (Label)gvCustomerType.Rows[RowIndex].FindControl("lblDescription");
                hfSapId.Value = lblSapKeyID.Text;
                txtSapKey.Text = lblSapKey.Text;
                txtDescription.Text = lblDescription.Text;
                btnSubmit.Text = "Update";
            }
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvCustomerType.Rows.Count;
            string SapId = "";
            Label lblSapKeyID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCustomerType.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblSapKeyID = (Label)gvCustomerType.Rows[i].FindControl("lblSapKeyID");
                    SapId += lblSapKeyID.Text + ",";

                }
            }

            if (SapId != "")
            {
                SapId = SapId.Remove(SapId.Length - 1, 1);
                customerTypeDTO.SapKeyID = SapId;
                customerTypeDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = customerTypePresenter.ActivateDeactivate(customerTypeDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records activated successfully", uscMsgBox.enmMessageType.Success);
                    FillData();

                }
            }
            else
            {
                //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No records selected", uscMsgBox.enmMessageType.Attention);
            }

        }
    }


}