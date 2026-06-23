using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;
namespace CEMS.WebView
{
    public partial class CustomerGroup : System.Web.UI.Page
    {
        ICustomerGroupPresenter customerGroupPresenter = (new Resolver()).ResolverCustomerGroupPresenter();
        CustomerGroupDTO customerGroupDTO = new CustomerGroupDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                SetData();
                FillData();

            }

        }


        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Customer Group ";
        }
        private void FillData()
        {
            DataSet ds = customerGroupPresenter.CustomerGroupDetails();
            if (Common.IsValidDataSet(ds))
            {
                gvCustomerGroup.DataSource = ds;
                gvCustomerGroup.DataBind();
                gvCustomerGroup.UseAccessibleHeader = true;
                gvCustomerGroup.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvCustomerGroup.DataSource = null;
                gvCustomerGroup.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                //bool result = obj.InsertUOM(txtUOMName.Text, txtUOMDescription.Text);

                string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
                customerGroupDTO.DealerID = Convert.ToInt32(DealerId);
                customerGroupDTO.CustomerGroupName = txtCustomerGroupName.Text;
                customerGroupDTO.CustomerName = txtCustomerName.Text;
                customerGroupDTO.MobileNumber = txtMobileNumber.Text;
                customerGroupDTO.EmailID = txtEmailID.Text;
                bool result = customerGroupPresenter.InsertCustomerGroup(customerGroupDTO);//txtType.Text, txtUOMDescription.Text
                if (result == true)
                {
                    ClearData();
                    uscMsgBox1.AddMessage("Record Inserted Successfully", uscMsgBox.enmMessageType.Success);
                //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    FillData();

                }
                else
                {
                    ClearData();
                    uscMsgBox1.AddMessage("Oops some error occured", uscMsgBox.enmMessageType.Error);
                 //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    FillData();

                }
            }
            else
            {
                string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
                customerGroupDTO.DealerID = Convert.ToInt32(DealerId);
                //transportTypeDTO.TransportTypeID = hfUOMId.Value;
                customerGroupDTO.CustomerGroupID = hfCustomerGpId.Value;
                customerGroupDTO.CustomerGroupName = txtCustomerGroupName.Text;
                customerGroupDTO.CustomerName = txtCustomerName.Text;
                customerGroupDTO.MobileNumber = txtMobileNumber.Text;
                customerGroupDTO.EmailID = txtEmailID.Text;
                //bool result = obj.UpdateUOM(hfUOMId.Value, txtUOMName.Text, txtUOMDescription.Text);
                bool result = customerGroupPresenter.UpdateCustomerGroup(customerGroupDTO);
                if (result == true)
                {
                    ClearData();
                    uscMsgBox1.AddMessage("Record updated Successfully", uscMsgBox.enmMessageType.Success);
                  //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    hfchkEdit.Value = "0";
                    btnSubmit.Text = "Submit";
                    FillData();

                    //upRM.Update();
                }
                else
                {
                    ClearData();
                    uscMsgBox1.AddMessage("Oops some error occured", uscMsgBox.enmMessageType.Error);
               //     ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    FillData();


                }
            }



        }

        public void ClearData()
        {
            txtCustomerGroupName.Text = "";
            txtCustomerName.Text = "";
            txtMobileNumber.Text = "";
            txtEmailID.Text = "";

            //chkboxSelectAll.Checked = false;

        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvCustomerGroup.Rows.Count;
            string CustomerGpId = "";
            Label lblCustomerGroupID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCustomerGroup.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblCustomerGroupID = (Label)gvCustomerGroup.Rows[i].FindControl("lblCustomerGroupID");
                    CustomerGpId += lblCustomerGroupID.Text + ",";

                }
            }

            if (CustomerGpId != "")
            {
                CustomerGpId = CustomerGpId.Remove(CustomerGpId.Length - 1, 1);
                customerGroupDTO.CustomerGroupID = CustomerGpId;
                customerGroupDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = customerGroupPresenter.ActivateDeactivate(customerGroupDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    uscMsgBox1.AddMessage("Records Activated successfully", uscMsgBox.enmMessageType.Success);
                   // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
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
            int Rows = gvCustomerGroup.Rows.Count;
            string CustomerGpId = "";
            Label lblCustomerGroupID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCustomerGroup.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblCustomerGroupID = (Label)gvCustomerGroup.Rows[i].FindControl("lblCustomerGroupID");
                    CustomerGpId += lblCustomerGroupID.Text + ",";

                }
            }

            if (CustomerGpId != "")
            {
                CustomerGpId = CustomerGpId.Remove(CustomerGpId.Length - 1, 1);
                customerGroupDTO.CustomerGroupID = CustomerGpId;
                customerGroupDTO.status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = customerGroupPresenter.ActivateDeactivate(customerGroupDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    uscMsgBox1.AddMessage("Records Deactivated successfully", uscMsgBox.enmMessageType.Success);
                 //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                    FillData();

                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
              //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }

        }

        protected void gvCustomerGroup_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvCustomerGroup.PageSize;
                int pageIndex = gvCustomerGroup.PageIndex;
                int pageAdder = pageSize * pageIndex;



                CheckBox chkbox = new CheckBox();
                int Rows = gvCustomerGroup.Rows.Count;

                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvCustomerGroup.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblCustomerGroupID = (Label)gvCustomerGroup.Rows[RowIndex].FindControl("lblCustomerGroupID");
                Label lblCustomerGroupName = (Label)gvCustomerGroup.Rows[RowIndex].FindControl("lblCustomerGroupName");
                Label lblCustomerName = (Label)gvCustomerGroup.Rows[RowIndex].FindControl("lblCustomerName");
                Label lblMobileNumber = (Label)gvCustomerGroup.Rows[RowIndex].FindControl("lblMobileNumber");
                Label lblEmailID = (Label)gvCustomerGroup.Rows[RowIndex].FindControl("lblEmailID");
                hfCustomerGpId.Value = lblCustomerGroupID.Text;
                txtCustomerGroupName.Text = lblCustomerGroupName.Text;
                txtCustomerName.Text = lblCustomerName.Text;
                txtMobileNumber.Text = lblMobileNumber.Text;
                txtEmailID.Text = lblEmailID.Text;
                btnSubmit.Text = "Update";
            }
        }
    }
}