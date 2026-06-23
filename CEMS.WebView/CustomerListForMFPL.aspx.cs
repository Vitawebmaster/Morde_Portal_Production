using CEMS.Utility.DataAccessUtility;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.IPresenter;
using CEMS.DTO;
using System.Configuration;
using CEMS.Presenter.Resolver;
using CEMS.WebView.ViewModel;
using System.Web.Services;
using CEMS.DataAccess;
using CEMS.WebView.UserControls;
namespace CEMS.WebView
{
    public partial class CustomerListForMFPL : System.Web.UI.Page
    {
        CustomerMasterDTO customermasterDTO = new CustomerMasterDTO();
        ICustomerMasterPresenter customermasterPresenter = (new Resolver()).ResolverCustomerMasterPresenter();
        MFPLCustomerListDataAccess MFPLcustomerlistdataaccess = new MFPLCustomerListDataAccess();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SetData();
            }
        }

        private void SetData()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "MFPL Customer List";
            FillCustomerGrid();
        }

        private void FillCustomerGrid()
        {
            DataSet ds = MFPLcustomerlistdataaccess.FillGrid();
            if (Common.IsValidDataSet(ds))
            {
                gvCustomer.DataSource = ds;
                gvCustomer.DataBind();
                gvCustomer.UseAccessibleHeader = true;
                gvCustomer.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            else
            {
                gvCustomer.DataSource = null;
                gvCustomer.DataBind();
            }

        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("CustomerMaster1.aspx?id=0");
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            hfchkEdit.Value = "0";

            CheckBox chkbox = new CheckBox();
            int Rows = gvCustomer.Rows.Count;
            string CustomerIds = "";
            Label lblCustomerID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCustomer.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblCustomerID = (Label)gvCustomer.Rows[i].FindControl("lblCustomerID");
                    CustomerIds += lblCustomerID.Text + ",";

                }
            }

            if (CustomerIds != "")
            {
                customermasterDTO.CustomerID = CustomerIds.Remove(CustomerIds.Length - 1, 1);
                customermasterDTO.Status = true;
                int flag = customermasterPresenter.ActiDeacti(customermasterDTO);
                if (flag == 1)
                {
                    uscMsgBox1.AddMessage("Records Activated successfully", uscMsgBox.enmMessageType.Success);
                   // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    FillCustomerGrid();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
              //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }
        }

        protected void btnDeActivate_Click(object sender, EventArgs e)
        {
            hfchkEdit.Value = "0";
            CheckBox chkbox = new CheckBox();
            int Rows = gvCustomer.Rows.Count;
            string CustomerIds = "";
            Label lblCustomerID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCustomer.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblCustomerID = (Label)gvCustomer.Rows[i].FindControl("lblCustomerID");
                    CustomerIds += lblCustomerID.Text + ",";
                }
            }

            if (CustomerIds != "")
            {
                customermasterDTO.CustomerID = CustomerIds.Remove(CustomerIds.Length - 1, 1);
                customermasterDTO.CustomerID = CustomerIds;
                customermasterDTO.Status = false;
                int flag = customermasterPresenter.ActiDeacti(customermasterDTO);
                if (flag == 0)
                {
                    uscMsgBox1.AddMessage("Records dectivated successfully", uscMsgBox.enmMessageType.Success);
                   // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records dectivated successfully!!!')", true);
                    FillCustomerGrid();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
               // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }
            FillCustomerGrid();
        }

        protected void gvCustomer_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "View":

                    Response.Redirect("CustomerMaster1.aspx?id=" + commandArgs + "&CommandType=View");
                    break;

                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("CustomerMaster1.aspx?id=" + commandArgs1);
                    break;

                case "AddContact":
                    string commandArgs2 = e.CommandArgument.ToString();
                    Response.Redirect("ContactPerson.aspx?id=" + commandArgs2 + "&FromOtherPage=" + "true");
                    break;
            }
        }
    }
}