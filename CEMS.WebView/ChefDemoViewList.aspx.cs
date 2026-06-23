using CEMS.DataAccess;
using CEMS.Utility.DataAccessUtility;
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
    public partial class ChefDemoViewList : System.Web.UI.Page
    {
        ChefDemoRequestDataAccess cdrda = new ChefDemoRequestDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                GetGridList();
            }
        }

        private void GetGridList()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            DataSet ds = cdrda.FillGridList_VIEW(UID);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvChefDemoViewList.DataSource = ds;
                    gvChefDemoViewList.DataBind();

                }
                else
                {
                    gvChefDemoViewList.DataSource = null;
                    gvChefDemoViewList.DataBind();
                }
            }
            catch
            {
                throw;
            }

        }

        protected void gvChefDemoViewList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "View":
                    Response.Redirect("ChefDemoView.aspx?id=" + commandArgs);
                    break;
            }
        }
    }
}