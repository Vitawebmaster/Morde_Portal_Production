using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using System.Configuration;
using CEMS.Utility.DataAccessUtility;
using System.Globalization;
using System.IO;
using CEMS.DataAccess;

namespace CEMS.WebView
{
    public partial class ExpenceReport : System.Web.UI.Page
    {
        CreateExpenceRptDTO createExpenceRptDTO = new CreateExpenceRptDTO();
        CreateExpenceRptDataAccess createExpenceRptDataAccess = new CreateExpenceRptDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session.Remove("ExpenseReportID");
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Expense Report";
                string UserId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                FillMyExpenseGrid(UserId, "MyExpense");

                string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
                if (DID == "1" || DID == "13" || DID == "12" || DID == "20" || DID == "21")
                {
                    ddlExpense.Items.Add(new ListItem("Select", "0"));
                    ddlExpense.Items.Add(new ListItem("My Expenses", "1"));
                    ddlExpense.Items.Add(new ListItem("My Team Expenses", "2"));
                    ddlExpense.Items.Add(new ListItem("All Expenses", "3"));

                }
                else
                {
                    //   String UserId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                    DataSet ds = createExpenceRptDataAccess.GetListofTeam(UserId);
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

        private void FillMyExpenseGrid(String UserId, String ExpenseType)
        {
            DataSet ds = new DataSet();
            // string UserId;
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            //if (DID == "1" || DID == "8" || DID == "13" || DID == "22" || DID == "23" || DID == "12")
            //{
            //    UserId = "";
            //}
            //else
            //{

            //}

            ds = createExpenceRptDataAccess.GetMyExpense(UserId, ExpenseType);
            if (ds != null)
            {
                gvexpenses.DataSource = ds.Tables[0];
                gvexpenses.DataBind();
            }
            //throw new NotImplementedException();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string UserId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            if (ddlExpense.SelectedValue == "3")
            {

                FillMyExpenseGrid(UserId, "AllExpense");
            }
            else if (ddlExpense.SelectedValue == "2")
            {

                FillMyExpenseGrid(UserId, "MyTeamExpences");
            }

            else
            {
                FillMyExpenseGrid(UserId, "MyExpense");
            }
        }

        protected void gvexpenses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {

                case "view":
                    string commandArgs3 = e.CommandArgument.ToString();
                    //GetGrid1(commandArgs3);
                    //gvexpenses.DataSource = null;
                    //gvexpenses.DataBind();
                    // btnback.Visible = true;
                    Session["ExpenseReportID"] = commandArgs3;
                    Response.Redirect("ExpenseReportDetails.aspx");
                    break;

            }
        }


    }
}