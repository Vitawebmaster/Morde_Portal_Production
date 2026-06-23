using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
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
    public partial class ExpenseAccountStatement : System.Web.UI.Page
    {
        ExpenseAccountStatementDataAccess EASDS = new ExpenseAccountStatementDataAccess();
        ExpenseAccountStatementDTO EASDTO = new ExpenseAccountStatementDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered1;
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Account Statement";
            }
        }

        protected void btnSaerch_Click(object sender, EventArgs e)
        {
            FilterValues();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("ExpenseAccountStatement.aspx");
        }

        public void MessageAnswered1(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("ExpenseAccountStatement.aspx");
            }

        }

        private void FilterValues()
        {
            string UserId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"];
            string WhereText = "";
            string WhereText1 = "";
            DataSet dsDetails = new DataSet();


            if (UserId != "")
            {
               
                    WhereText += " and Expense_Report.User_Id='" + UserId + "'";
            

            }

            if (UserId != "")
            {
               
                    WhereText1 += " and Advance_Request.User_Name='" + UserId + "'";
              

            }

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += " and Expense_Report.Report_Name between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }

            }

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                if (WhereText1 != "")
                {
                    WhereText1 += " and Advance_Request.WhenEntered between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }


            }


            string str = " select Report_Name as Date, " +
                         " (select case when AmountPaid is not null then 'Expense Reimbursement from MFPL' " +
                         " end) as Particulars, " +
                         " sum(Expense_Report_Details.Amount_Spend) as [Debit], " +
                         " AmountPaid as [Credit] " +
                         " from Expense_Report " +
                         " left join Expense_Report_Details on Expense_Report_Details.Exp_Report_ID=Expense_Report.Exp_Report_ID " +
                         " Where AmountPaid is not null " + WhereText +
                         " group by Report_Name  ,AmountPaid " +
                         " union " +
                         " select convert(varchar,WhenEntered,106) as Date,'Advance Request' as Particulars,AdvAmmountRequest as  [Debit], " +
                         " Financial_Amount as [Credit] " +
                         " from Advance_Request where Financial_Amount is not null " + WhereText1;



            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);

            //    return dsDetails;
            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvExpenseAccountStatement.DataSource = dsDetails;
                gvExpenseAccountStatement.DataBind();
            }

            else
            {
                uscMsgBox1.AddMessage1("There is no record found!!!", uscMsgBox.enmMessageType.Attention,true,"");

            }

        }
    }
}