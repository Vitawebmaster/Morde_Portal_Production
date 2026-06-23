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
    public partial class ExpenseReportDetails : System.Web.UI.Page
    {
        CreateExpenceRptDTO createExpenceRptDTO = new CreateExpenceRptDTO();
        CreateExpenceRptDataAccess createExpenceRptDataAccess = new CreateExpenceRptDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Expense Report Details";
                if (Session["ExpenseReportID"] != null)
                {
                    GetGrid1(Session["ExpenseReportID"].ToString());

                }
            }
        }

        private void GetGrid1(string ExpenseId)
        {
            DataSet ds = new DataSet();
            ds = createExpenceRptDataAccess.GetMyExpenseDetails(ExpenseId);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                lblCreatedDate.Text = ds.Tables[0].Rows[0]["CreationDate"].ToString();
                lblExpenseDate.Text = ds.Tables[0].Rows[0]["ExpenseDate"].ToString();
                lblTourName.Text = ds.Tables[0].Rows[0]["Tour_Name"].ToString();
                lblTotAmt.Text =Decimal.Round(Convert.ToDecimal( ds.Tables[0].Rows[0]["TotalAmount"].ToString()),2).ToString();
                lblEmpName.Text = ds.Tables[0].Rows[0]["Name"].ToString();
                lblTourType.Text = ds.Tables[0].Rows[0]["TourType"].ToString();
            }

            if (ds != null && ds.Tables[1].Rows.Count > 0)
            {
                gvFood.DataSource = ds.Tables[1];
                gvFood.DataBind();
            }
            else
            {
                gvFood.DataSource = null;
                gvFood.DataBind();
            }
            if (ds != null && ds.Tables[2].Rows.Count > 0)
            {
                gvTempAddExpenseGrid.DataSource = ds.Tables[2];
                gvTempAddExpenseGrid.DataBind();
            }
            else
            {
                gvTempAddExpenseGrid.DataSource =null;
                gvTempAddExpenseGrid.DataBind();
            }
            if (ds != null && ds.Tables[3].Rows.Count > 0)
            {
                gvLodging.DataSource = ds.Tables[3];
                gvLodging.DataBind();
            }
            else
            {
                gvLodging.DataSource = null;
                gvLodging.DataBind();

            }
            if (ds != null && ds.Tables[4].Rows.Count > 0)
            {
                gvOther.DataSource = ds.Tables[4];
                gvOther.DataBind();
            }
            else
            {
                gvOther.DataSource = null;
                gvOther.DataBind();
            }

        }
    }
}