using CEMS.DataAccess;
using CEMS.DTO;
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
using DataAccess;

namespace CEMS.WebView
{
    public partial class DealerSalesEmployeeAllocation : System.Web.UI.Page
    {

        string DealerID, UserID;
        DealerSalesEmployeeAllocationDataAccess dealerSalesEmployeeAllocationDataAccess = new DealerSalesEmployeeAllocationDataAccess();
        // DealerProductAllocationDTO dealerProductAllocationDTO = new DealerProductAllocationDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillddlDealer();
                FillddlUser();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Sales Employee Allocation To Dealer";                
            }

        }

        private void FillddlUser()
        {

            DataSet ds = new DataSet();
            ds = dealerSalesEmployeeAllocationDataAccess.FillddlUser();

            if (Common.IsValidDataSet(ds))
            {
                ddlUser.DataSource = ds;
                ddlUser.DataTextField = "Name";
                ddlUser.DataValueField = "UserID";
                ddlUser.DataBind();
            }
            else
            {
                ddlUser.DataSource = null;
                ddlUser.DataBind();
            }
        }

        private void FillddlDealer()
        {
            DataSet ds = new DataSet();
            ds = dealerSalesEmployeeAllocationDataAccess.FillddlDealer();

            if (Common.IsValidDataSet(ds))
            {
                ddlDealer.DataSource = ds;
                ddlDealer.DataTextField = "DealerName";
                ddlDealer.DataValueField = "DealerID";
                ddlDealer.DataBind();
            }
            else
            {
                ddlDealer.DataSource = null;
                ddlDealer.DataBind();
            }
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            ViewGrid();
        }

        protected void btnRemove_Click(object sender, EventArgs e)
        {
            bool result;
            DealerID = ddlDealer.SelectedValue.ToString();
            UserID = ddlUser.SelectedValue.ToString();

            result = dealerSalesEmployeeAllocationDataAccess.RemoveRecord(DealerID, UserID);
            if (result == true)
            {
                uscMsgBox1.AddMessage("User Removed Successfully!!!!", uscMsgBox.enmMessageType.Success);
            }
            else
            {
                uscMsgBox1.AddMessage("Unallocated User, Can't be Remove", uscMsgBox.enmMessageType.Attention);
            }
            ViewGrid();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            bool result; 
            DealerID = ddlDealer.SelectedValue.ToString();
            UserID = ddlUser.SelectedValue.ToString();
            DataSet ds = dealerSalesEmployeeAllocationDataAccess.CheckRecord(DealerID, UserID);
          
            if (Common.IsValidDataSet(ds))
            {
                uscMsgBox1.AddMessage("User Already Allocated!!!!", uscMsgBox.enmMessageType.Info);
            }
            else
            {
                result = dealerSalesEmployeeAllocationDataAccess.SubmitRecord(DealerID, UserID,cbapprove.Checked);
                if (result == true)
                {
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!!", uscMsgBox.enmMessageType.Success);
                }
                ViewGrid();
            }
        }

        protected void ddlUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            DealerID = ddlDealer.SelectedValue.ToString();
            UserID = ddlUser.SelectedValue.ToString();
            string getuserid = dealerSalesEmployeeAllocationDataAccess.CheckApprovedUser(DealerID);
            if (UserID == getuserid)
            {
                cbapprove.Checked = true;
            }
            else
            {
                cbapprove.Checked = false;
            }
        }

        private void ViewGrid()
        {
            DataSet ds = dealerSalesEmployeeAllocationDataAccess.GetAllocatedUsersDetails(ddlDealer.SelectedValue.ToString());
            if (Common.IsValidDataSet(ds))
            {
                gvShowAlloUser.DataSource = ds;
                gvShowAlloUser.DataBind();
                gvShowAlloUser.UseAccessibleHeader = true;
                gvShowAlloUser.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            else
            {
                gvShowAlloUser.DataSource = null;
                gvShowAlloUser.DataBind();
            }

            ds = null;
        }
    }
}