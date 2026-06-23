using CEMS.DataAccess;
using CEMS.Utility.DataAccessUtility;
using DataAccess;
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
    public partial class DistributorForecastList : System.Web.UI.Page
    {
        CreateDistributorForecastDataAccess dataaccess = new CreateDistributorForecastDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
         
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Distributor ForecastList";
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            
            FillGrid(DealerID);
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            Response.Redirect("CreateDistributorForecast.aspx?id=0");
        }

        private void FillGrid(string dealerid )

        {

            DataSet ds = dataaccess.FillGrid_List(dealerid);
            if (Common.IsValidDataSet(ds))
            {
                gvDistributorForecastList.DataSource = ds;
                gvDistributorForecastList.DataBind();
            }
            else
            {
                gvDistributorForecastList.DataSource = null;
                gvDistributorForecastList.DataBind();
            }
        }

        protected void gvDistributorForecastList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {

                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("CreateDistributorForecast.aspx?TemplateID=" + commandArgs1);
                    break;

            }
        }

        protected void gvDistributorForecastList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");
                LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
                if (lblStatus.Text == "Submitted")
                {
                    lnkEdit.Visible = false;

                }
                else
                {
                    lnkEdit.Visible = true;
                }
            }
        }
    }
}