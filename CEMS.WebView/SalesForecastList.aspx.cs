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
    public partial class SalesForecastList : System.Web.UI.Page
    {
        CreateDistributorForecastDataAccess dataaccess = new CreateDistributorForecastDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Sales ForecastList";
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            string DesignationID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            FillGrid(DealerID,DesignationID);
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            Response.Redirect("CreateSalesTeamForecast.aspx?id=0");
        }

        private void FillGrid(string dealerid, string DesignationID)

        {

            DataSet ds = dataaccess.FillSalesGrid_List(dealerid,DesignationID);
            if (Common.IsValidDataSet(ds))
            {
                gvSalesForecastList.DataSource = ds;
                gvSalesForecastList.DataBind();
            }
            else
            {
                gvSalesForecastList.DataSource = null;
                gvSalesForecastList.DataBind();
            }
        }
        
        

        protected void gvSalesForecastList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {

                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("CreateSalesTeamForecast.aspx?TemplateID=" + commandArgs1);
                    break;

            }
        }

        protected void gvSalesForecastList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");
                LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
                if (lblStatus.Text == "Approve")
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