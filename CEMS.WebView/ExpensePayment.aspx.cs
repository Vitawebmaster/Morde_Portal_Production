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
    public partial class ExpensePayment : System.Web.UI.Page
    {
        CreateExpenceRptDTO createExpenceRptDTO = new CreateExpenceRptDTO();
        ExpensePaymentDataAccess expensePaymentDataAccess = new ExpensePaymentDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered1;
            if (!IsPostBack)
            {
                Session.Remove("ExpenseReportID");
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Expense Report";
                string UserId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
           //     FillMyExpenseGrid(UserId, "MyExpense");

                FillMyExpenseGrid("AllExpense");

                string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
                if (DID == "1" || DID == "13" || DID == "12" || DID == "20" || DID == "21" ||DID =="23")
                {
                    ddlExpense.Items.Add(new ListItem("Select", "0"));
                    ddlExpense.Items.Add(new ListItem("My Expenses", "1"));
                    ddlExpense.Items.Add(new ListItem("My Team Expenses", "2"));
                    ddlExpense.Items.Add(new ListItem("All Expenses", "3"));

                }
                else
                {

                    DataSet ds = expensePaymentDataAccess.GetListofTeam(UserId);
                    if (ds != null && ds.Tables[0].Rows.Count > 0)
                        if (ds.Tables[0].Rows[0]["Users"].ToString() == "0")
                        {
                            ddlExpense.Items.Add(new ListItem("Select", "0"));
                            ddlExpense.Items.Add(new ListItem("My Expenses", "1"));

                        }
                        else
                        {
                            ddlExpense.Items.Add(new ListItem("Select", "0"));
                            ddlExpense.Items.Add(new ListItem("My Expenses", "1"));
                            ddlExpense.Items.Add(new ListItem("My Team Expenses", "2"));
                        }


                }
                try
                {
                    ddlExpense.SelectedValue = "1";
                }
                catch
                {

                }
            }

        }

        private void FillMyExpenseGrid(String ExpenseType)
        {
            DataSet ds = new DataSet();

            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];


            ds = expensePaymentDataAccess.GetMyExpense1(ExpenseType);
            if (ds != null)
            {
                gvexpenses.DataSource = ds.Tables[0];
                gvexpenses.DataBind();
            }

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            //string UserId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            //if (ddlExpense.SelectedValue == "3")
            //{

            //    FillMyExpenseGrid(UserId, "AllExpense");
            //}
            //else if (ddlExpense.SelectedValue == "2")
            //{

            //    FillMyExpenseGrid(UserId, "MyTeamExpences");
            //}

            //else
            //{
            //    FillMyExpenseGrid(UserId, "MyExpense");
            //}
        }

        protected void gvexpenses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {

                case "view":
                    string commandArgs3 = e.CommandArgument.ToString();

                    Session["ExpenseReportID"] = commandArgs3;
                    Response.Redirect("ExpenseReportDetails.aspx");
                    break;

                case "pay":
                    string commandArgs1 = e.CommandArgument.ToString();
                    //Control ctrl = e.CommandSource as Control;
                    //if (ctrl != null)
                    //{
                    //    GridViewRow gvRow = ctrl.Parent.NamingContainer as GridViewRow;
                    //    Label lblAmountSpend = (Label)gvRow.FindControl("lblAmountSpend");
                    //    Label lblExpReportID = (Label)gvRow.FindControl("lblExpReportID");
                    //    //   int RowIndex = Convert.ToInt32(e.CommandArgument);
                    //    Session["ExpenseReportID"] = commandArgs1;
                    //    lblExpenseReportId.Text = commandArgs1;
                    //   // Label lblAmountSpend = (Label)gvexpenses.Rows[RowIndex].FindControl("lblAmountSpend");
                    //    lblReportAmount.Text = lblAmountSpend.Text;

                    //    lbl1.Visible = true;
                    //    lbl2.Visible = true;
                    //    lbl3.Visible = true;
                    //    lblExpenseReportId.Visible = true;
                    //    lblReportAmount.Visible = true;
                    //    txtAmountPaid.Visible = true;
                    //    btnMakePayment.Visible = true;

                    //}

                    MakePayment(commandArgs1);
                    break;

            }
        }

        private void MakePayment(string commandArgs1)
        {
            createExpenceRptDTO.UserID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"];
            createExpenceRptDTO.ExpRptID = commandArgs1;
            createExpenceRptDTO.paidstatus = "1";
       
            int ds = expensePaymentDataAccess.ExpensePayment(createExpenceRptDTO);
            if (ds > 0)
            {
                uscMsgBox1.AddMessage1("Payment Done", uscMsgBox.enmMessageType.Success, true, "");


            }
        }

        protected void btnMakePayment_Click(object sender, EventArgs e)
        {
            //createExpenceRptDTO.UserID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"];
            //createExpenceRptDTO.ExpRptID = lblExpenseReportId.Text;
            //createExpenceRptDTO.paidstatus = "1";
            //createExpenceRptDTO.ammountpaid = txtAmountPaid.Text;
            //int ds = expensePaymentDataAccess.ExpensePayment(createExpenceRptDTO);
            //if(ds > 0)
            //{
            //    uscMsgBox1.AddMessage1("Payment Done", uscMsgBox.enmMessageType.Success,true,"");
              

            //}

        }
        public void MessageAnswered1(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("PaymentForAdvanceRequest.aspx");
            }

        }
        protected void txtAmountPaid_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(txtAmountPaid.Text) > Convert.ToDecimal(lblReportAmount.Text))
            {
                uscMsgBox1.AddMessage("Amount Paid cannot be Greater Than requested", uscMsgBox.enmMessageType.Attention);
                txtAmountPaid.Text = "";
            }
        }

        protected void gvexpenses_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                LinkButton lnkpay = (LinkButton)e.Row.FindControl("lnkpay");
                Label lblPaidStatus = (Label)e.Row.FindControl("lblPaidStatus");

                if (lblPaidStatus.Text == "Paid")
                {
                    lnkpay.Visible = false;
                }



            }
        }
    }
}