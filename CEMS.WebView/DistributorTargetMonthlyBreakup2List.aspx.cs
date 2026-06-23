using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DataAccess;
using System.Data;
using CEMS.Utility.DataAccessUtility;

namespace CEMS.WebView
{
    public partial class DistributorTargetMonthlyBreakup2List : System.Web.UI.Page
    {
        DistributorTargetMonthlyBreakupDataAccess dataaccess = new DistributorTargetMonthlyBreakupDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                SetData();
                string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                FillGrid(DealerID);

            }
        }

        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Distribute Target - Monthly BreakUp List";
        }


        private void FillGrid(string DealerID)
        {

            DataSet ds = dataaccess.GetGridList(DealerID);
            if (Common.IsValidDataSet(ds))
            {
                gvDistributorTargetMonthlyBreakup.DataSource = ds;
                gvDistributorTargetMonthlyBreakup.DataBind();
            }
            else
            {
                gvDistributorTargetMonthlyBreakup.DataSource = null;
                gvDistributorTargetMonthlyBreakup.DataBind();
            }
        }


        protected void btnCreate_Click(object sender, EventArgs e)
        {
            Response.Redirect("DistributorTargetMonthlyBreakup2.aspx?id=0");
        }

        protected void gvDistributorTargetMonthlyBreakup_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {

                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("DistributorTargetMonthlyBreakup2.aspx?id=" + commandArgs1);
                    break;

            }
        }
    }
}