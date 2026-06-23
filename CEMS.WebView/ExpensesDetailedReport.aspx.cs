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
    public partial class ExpensesDetailedReport : System.Web.UI.Page
    {
        CreateExpenceRptDTO createExpenceRptDTO = new CreateExpenceRptDTO();
        CreateExpenceRptDataAccess createExpenceRptDataAccess = new CreateExpenceRptDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Expense Report";
                FillTourType();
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

            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];


            ds = createExpenceRptDataAccess.GetDetailedExpense(UserId, ExpenseType);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                gvexpenses.DataSource = ds.Tables[0];
                gvexpenses.DataBind();
            }
            //throw new NotImplementedException();
        }

        protected void gvexpenses_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvexpenses.PageIndex = e.NewPageIndex;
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

        protected void gvexpenses_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Image lblgvPhotoooo = (Image)e.Row.FindControl("lblgvPhotoooo");
                Label lblExpenseLimit = (Label)e.Row.FindControl("lblExpenseLimit");
                Label lblAmountSpend = (Label)e.Row.FindControl("lblAmountSpend");
                Label lblAmountSpendType = (Label)e.Row.FindControl("lblAmountSpendType");

                if (lblgvPhotoooo.ImageUrl.Length > 15)
                {
                    lblgvPhotoooo.Visible = true;
                }
                else
                {
                    lblgvPhotoooo.Visible = false;
                }
                if (lblExpenseLimit.Text != "" && Convert.ToDecimal(lblExpenseLimit.Text) < Convert.ToDecimal(lblAmountSpend.Text))
                {
                    lblAmountSpendType.Text = "Over the Limit";
                }
                else if (lblExpenseLimit.Text != "" && Convert.ToDecimal(lblExpenseLimit.Text) >= Convert.ToDecimal(lblAmountSpend.Text))
                {
                    lblAmountSpendType.Text = "As per Limit";
                }
                else
                {
                    lblAmountSpendType.Text = "";
                }
            }
        }


        private void FillTourType()
        {
            DataSet ds = createExpenceRptDataAccess.FillTourType();
            if (Common.IsValidDataSet(ds))
            {

                ddlTourType.DataSource = ds;
                ddlTourType.DataTextField = "TourDescription";
                ddlTourType.DataValueField = "ID";
                ddlTourType.DataBind();

                //foreach (DataRow tr in ds.Tables[0].Rows)
                //{
                //      rdbTourType.Items.Add(new ListItem( tr["TourDescription"].ToString(),tr["ID"].ToString()));
                //}
            }
            else
            {
                ddlTourType.DataSource = null;
                ddlTourType.DataBind();
            }
            ddlTourType.Items.Insert(0, "Select");
        }
    }
}