using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.WebView.UserControls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class ExpenseApproval_BackOffice : System.Web.UI.Page
    {
        CreateExpenceRptDTO createExpenceRptDTO = new CreateExpenceRptDTO();
        ExpensePaymentDataAccess expensePaymentDataAccess = new ExpensePaymentDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Expense Report";
                setdata();
            }
        }

        private void setdata()
        {
            FillGrid();
        }

        private void FillGrid()
        {
            DataSet ds = new DataSet();
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            ds = expensePaymentDataAccess.FillGrid_BackOffice();
            try
            {
                if (ds != null)
                {
                    gvexpensesBO.DataSource = ds.Tables[0];
                    gvexpensesBO.DataBind();
                }
                else
                {
                    gvexpensesBO.DataSource = null;
                    gvexpensesBO.DataBind();
                }
            }
            catch
            {
                throw;
            }
        }

        protected void gvexpensesBO_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();
            Session["ExpenseReportID"] = commandArgs;

            switch (e.CommandName)
            {

                case "view":
                    string commandArgs3 = e.CommandArgument.ToString();

                    Session["ExpenseReportID"] = commandArgs3;
                    Response.Redirect("ExpenseReportDetails.aspx");
                    break;

                case "Reject":
                    string commandArgs2 = e.CommandArgument.ToString();
                    Control ctrl1 = e.CommandSource as Control;
                    if (ctrl1 != null)
                    {
                        GridViewRow gvRow = ctrl1.Parent.NamingContainer as GridViewRow;
                        Label lblAmountSpend = (Label)gvRow.FindControl("lblAmountSpend");
                        Label lblExpReportID = (Label)gvRow.FindControl("lblExpReportID");
                        txtExpenseReportId.Text = lblExpReportID.Text;
                        lblRequestedAmount.Text = lblAmountSpend.Text;

                        btnApprove.Visible = true;
                        btnApprove.Text = "Reject";

                        lbl3.Visible = true;
                        txtExpenseReportId.Visible = true;
                        lbl2.Visible = true;
                        lblRequestedAmount.Visible = true;
                     
                        Label1.Visible = true;
                        txtComment.Visible = true;

                    }


                    break;

                case "Approve":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Control ctrl = e.CommandSource as Control;
                    if (ctrl != null)
                    {
                        GridViewRow gvRow = ctrl.Parent.NamingContainer as GridViewRow;
                        Label lblAmountSpend = (Label)gvRow.FindControl("lblAmountSpend");
                        Label lblExpReportID = (Label)gvRow.FindControl("lblExpReportID");

                        txtExpenseReportId.Text = lblExpReportID.Text;
                        lblRequestedAmount.Text = lblAmountSpend.Text;
                        lbl3.Visible = true;
                        txtExpenseReportId.Visible = true;
                        lbl2.Visible = true;
                        lblRequestedAmount.Visible = true;
                        lbl1.Visible = true;
                        txtApprovedAmount.Visible = true;
                        Label1.Visible = true;
                        txtComment.Visible = true;
                        btnApprove.Visible = true;
                    }
                    break;
            }
        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            if (btnApprove.Text== "Reject")
            {
                int result = 0;
             
                createExpenceRptDTO.BackOfficeApprovedStatus = "2";
                createExpenceRptDTO.BackOfficeComment = txtComment.Text;
                createExpenceRptDTO.ExpRptID = Session["ExpenseReportID"].ToString();

                result = expensePaymentDataAccess.BOReject(createExpenceRptDTO);

                if (result > 0)
                {
                    uscMsgBox1.AddMessage1("Rejected", uscMsgBox.enmMessageType.Success, true, "");
                }
                else
                {
                    uscMsgBox1.AddMessage("Some Error Occured", uscMsgBox.enmMessageType.Error);
                }
            }

            else
            {
                int result = 0;
                createExpenceRptDTO.BackOfficeApprovedAmount = txtApprovedAmount.Text;
                createExpenceRptDTO.BackOfficeApprovedStatus = "1";
                createExpenceRptDTO.BackOfficeComment = txtComment.Text;
                createExpenceRptDTO.ExpRptID = Session["ExpenseReportID"].ToString();

                result = expensePaymentDataAccess.BOApproval(createExpenceRptDTO);

                if (result > 0)
                {
                    uscMsgBox1.AddMessage1("Approved", uscMsgBox.enmMessageType.Success, true, "");
                }
                else
                {
                    uscMsgBox1.AddMessage("Some Error Occured", uscMsgBox.enmMessageType.Error);
                }
            }
            
        }

        public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("ExpenseApproval_BackOffice.aspx");
            }
        }
    }
}