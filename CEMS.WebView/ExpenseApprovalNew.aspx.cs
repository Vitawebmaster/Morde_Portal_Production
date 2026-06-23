using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.HtmlControls;
using System.Data.OleDb;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using CEMS.DataAccess;
using System.Configuration;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class ExpenseApprovalNew : System.Web.UI.Page
    {
        //public string EID;
        ExpenseApproveRejectDTO expenseApproveRejectDTO = new ExpenseApproveRejectDTO();
        IExpenseApproveRejectPresenter expenseApproveRejectPresenter = (new Resolver()).ResolveExpenseApproveRejectPresenter();
        AdvanseRequestApproveRejectDataAccess advanseRequestApproveRejectDataAccess = new AdvanseRequestApproveRejectDataAccess();


        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {
                string ManagerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Approve Expence";
                FillGrid(ManagerID);
                Expenseapprovegrid();
            }
        }

        private void Expenseapprovegrid()
        {
            try
            {
                //ExpenseApproveRejectManager obj = new ExpenseApproveRejectManager();
                DataSet ds = ExpenseApproveRejectDataAccess.Expenseapprovegrid();
                if (Common.IsValidDataSet(ds))
                {
                    gvexpapprove.DataSource = ds;
                    gvexpapprove.DataBind();
                    gvexpapprove.UseAccessibleHeader = true;
                    gvexpapprove.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvexpapprove.DataSource = null;
                    gvexpapprove.DataBind();
                }
                ds = null;
                expenseApproveRejectPresenter = null;
            }
            catch (Exception)
            {
                throw;
            }

        }

        private void FillGrid(string ManagerID)
        {
            try
            {
                //ExpenseApproveRejectManager obj = new ExpenseApproveRejectManager();


             DataSet ds = expenseApproveRejectPresenter.FillDataInGrid(ManagerID);
                if (Common.IsValidDataSet(ds))
                {
                    gvExpenseApproveReject.DataSource = ds;
                    gvExpenseApproveReject.DataBind();
                    gvExpenseApproveReject.UseAccessibleHeader = true;
                    gvExpenseApproveReject.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvExpenseApproveReject.DataSource = null;
                    gvExpenseApproveReject.DataBind();
                }
                ds = null;
                expenseApproveRejectPresenter = null;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void ShowSuccessToast(string Message)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm(); ShowSuccessToast('" + Message + "');", true);
        }

        protected void gvExpenseApproveReject_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            VisibleTrueControls();
            FillDropDown();
            try
            {
                Control ctrl = e.CommandSource as Control;
                if (ctrl != null)
                {
                    GridViewRow gvrow = ctrl.Parent.NamingContainer as GridViewRow;
                    Label EXPRPRID = (Label)gvrow.FindControl("lblExpReportID");

                    DataSet ds = new DataSet();
                    SqlParameter[] param = new SqlParameter[2];
                    param[0] = new SqlParameter("@EXPRPRID", EXPRPRID.Text);
                    param[1] = new SqlParameter("@Operation", "FillGridERD");
                    ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);

                    gvExpenseApproveRejectMngrUpStatus.DataSource = ds;
                    gvExpenseApproveRejectMngrUpStatus.DataBind();
                }
            }
            catch (Exception)
            {

                throw;
            }
            //FillDataInDropDown();
            //try
            //{
            //    Control ctrl = e.CommandSource as Control;
            //    if (ctrl != null)
            //    {
            //        GridViewRow gvFill = ctrl.Parent.NamingContainer as GridViewRow;
            //        Label ExpReportID = (Label)gvFill.FindControl("lblExpReportID");
            //        hfExpReportID.Value = ExpReportID.Text;

            //        DataSet ds = new DataSet();
            //        SqlParameter[] param = new SqlParameter[2];
            //        param[0] = new SqlParameter("@ExpReportID", hfExpReportID.Value);
            //        param[1] = new SqlParameter("@Operation", "FillDataInTextOrDropDown");
            //        ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);

            //        txtReportID.Text = ds.Tables[0].Rows[0]["Exp_Report_ID"].ToString();
            //        txtTravelDestinationName.Text = ds.Tables[0].Rows[0]["Travel_Destination_Name"].ToString();
            //        txtEmployeeName.Text = ds.Tables[0].Rows[0]["Emp_Name"].ToString();
            //        txtReportDate.Text = ds.Tables[0].Rows[0]["Report_Date"].ToString();
            //        ddlExpnseType.SelectedItem.Text = ds.Tables[0].Rows[0]["Expense_Type"].ToString();
            //        ddlExpenseDetails.SelectedItem.Text = ds.Tables[0].Rows[0]["Expense_Details"].ToString();
            //        txtAmount.Text = ds.Tables[0].Rows[0]["Amount"].ToString();
            //        ddlReciept.SelectedItem.Text = ds.Tables[0].Rows[0]["Reciept"].ToString();
            //        txtVendor.Text = ds.Tables[0].Rows[0]["Vendor_Name"].ToString();
            //        ddlPaidFrom.SelectedItem.Text = ds.Tables[0].Rows[0]["PaidFrom"].ToString();
            //        ddlStatus.SelectedItem.Text = ds.Tables[0].Rows[0]["Expense_Status"].ToString();
            //        txtDiscription.Text = ds.Tables[0].Rows[0]["Expense_Discription"].ToString();
            //    }
            //}
            //catch (Exception)
            //{

            //    throw;
            //}
            ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
        }

        private void VisibleTrueControls()
        {
            lblExpenseReportDetails.Visible = true;
            lblManagerApprovalForm1.Visible = true;
            btnUpdate.Visible = true;
            btnCancel.Visible = true;
            lblMngrStatus.Visible = true;
            ddlMngrStatus.Visible = true;
            lblManagerComment.Visible = true;
            TxtManagerComment.Visible = true;
        }

        private void FillDropDown()
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Operation", "DDLManagerStatus");
            ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);

            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlMngrStatus.DataSource = ds.Tables[0];
                ddlMngrStatus.DataValueField = "Expense_Status_ID";
                ddlMngrStatus.DataTextField = "Expense_Status";
                ddlMngrStatus.DataBind();
            }
        }

        private void FillDataInDropDown()
        {
            //try
            //{
            //    DataSet ds = new DataSet();
            //    SqlParameter[] param = new SqlParameter[1];
            //    param[0] = new SqlParameter("@Operation", "FillDataInDropDown");
            //    ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);
            //    if (ds.Tables[0].Rows.Count > 0)
            //    {
            //        ddlExpnseType.DataValueField = ds.Tables[0].Columns["Expense_Type"].ToString();
            //        ddlExpnseType.DataTextField = ds.Tables[0].Columns["Expense_Type"].ToString();
            //        ddlExpnseType.DataSource = ds.Tables[0];
            //        ddlExpnseType.DataBind();
            //    }

            //    if (ds.Tables[2].Rows.Count > 0)
            //    {
            //        ddlPaidFrom.DataValueField = ds.Tables[2].Columns["PaidFromId"].ToString();
            //        ddlPaidFrom.DataTextField = ds.Tables[2].Columns["PaidFrom"].ToString();
            //        ddlPaidFrom.DataSource = ds.Tables[2];
            //        ddlPaidFrom.DataBind();
            //    }

            //    if (ds.Tables[3].Rows.Count > 0)
            //    {
            //        ddlStatus.DataValueField = ds.Tables[3].Columns["Expense_Status_ID"].ToString();
            //        ddlStatus.DataTextField = ds.Tables[3].Columns["Expense_Status"].ToString();
            //        ddlStatus.DataSource = ds.Tables[3];
            //        ddlStatus.DataBind();
            //    }
            //    if (ds.Tables[4].Rows.Count > 0)
            //    {
            //        ddlMngrStatus.DataValueField = ds.Tables[4].Columns["Expense_Status_ID"].ToString();
            //        ddlMngrStatus.DataTextField = ds.Tables[4].Columns["Expense_Status"].ToString();
            //        ddlMngrStatus.DataSource = ds.Tables[4];
            //        ddlMngrStatus.DataBind();
            //    }
            //    if (ds.Tables[5].Rows.Count > 0)
            //    {
            //        ddlExpenseDetails.DataValueField = ds.Tables[5].Columns["Expense_ID"].ToString();
            //        ddlExpenseDetails.DataTextField = ds.Tables[5].Columns["Expense_Details"].ToString();
            //        ddlExpenseDetails.DataSource = ds.Tables[5];
            //        ddlExpenseDetails.DataBind();
            //    }

            //}
            //catch (Exception)
            //{
            //    throw;
            //}
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string ManagerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

            for (int i = 0; i < gvExpenseApproveRejectMngrUpStatus.Rows.Count; i++)
            {
                Label EXPID = (Label)gvExpenseApproveRejectMngrUpStatus.Rows[i].FindControl("lblExpID1");
                if (btnUpdate.Text == "Update")
                {
                    expenseApproveRejectDTO.ReportID = EXPID.Text;
                    expenseApproveRejectDTO.MngrStatus = ddlMngrStatus.SelectedItem.Text;
                    expenseApproveRejectDTO.ManagerComment = TxtManagerComment.Text;
                    if (TxtManagerComment.Text != "" && ddlMngrStatus.SelectedItem.Text != "Select")
                    {

                        //ExpenseApproveRejectManager obj = new ExpenseApproveRejectManager();
                        bool result = expenseApproveRejectPresenter.UpdateManagerStatus(expenseApproveRejectDTO);//EXPID.Text, ddlMngrStatus.SelectedItem.Text, TxtManagerComment.Text
                        if (result == true)
                        {
                            //ShowSuccessToast("Manager status has been " + ddlMngrStatus.SelectedItem.Text + " successfully!!!");
                            // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Manager status has been " + ddlMngrStatus.SelectedItem.Text + " successfully!!!')", true);
                            uscMsgBox1.AddMessage("Manager status selected successfully", uscMsgBox.enmMessageType.Success);
                            FillGrid(ManagerID);
                            //ddlMngrStatus.SelectedIndex = -1;
                            //TxtManagerComment.Text = "";
                            //upRM.Update();
                            ClearFields();
                            VisibleFalseControls();
                        }
                        else
                        {
                            //ShowSuccessToast("Oops some error occured");
                            //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                            uscMsgBox1.AddMessage("Oops some error occurred", uscMsgBox.enmMessageType.Error);
                            //FillGrid();
                            //upRM.Update();
                        }
                    }
                    else
                    {
                        //ShowSuccessToast("Please enter commennt for Approval Or Reject!!!");
                        //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select status and enter commennt for Approval Or Reject!!!')", true);
                        uscMsgBox1.AddMessage("Please select status and enter comment for Approval or reject", uscMsgBox.enmMessageType.Attention);
                    }
                }
            }

        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearFields();
            VisibleFalseControls();
        }

        private void ClearFields()
        {
            TxtManagerComment.Text = "";
            ddlMngrStatus.SelectedIndex = -1;
        }

        private void VisibleFalseControls()
        {
            lblExpenseReportDetails.Visible = false;
            lblManagerApprovalForm1.Visible = false;
            btnUpdate.Visible = false;
            btnCancel.Visible = false;
            lblMngrStatus.Visible = false;
            ddlMngrStatus.Visible = false;
            lblManagerComment.Visible = false;
            TxtManagerComment.Visible = false;
            gvExpenseApproveRejectMngrUpStatus.DataSource = null;
            gvExpenseApproveRejectMngrUpStatus.DataBind();
        }
    }

}
