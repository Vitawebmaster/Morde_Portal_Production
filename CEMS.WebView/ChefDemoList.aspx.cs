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
    public partial class ChefDemoList : System.Web.UI.Page
    {
        ChefDemoRequestDataAccess cdrda = new ChefDemoRequestDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetGridList();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Chef Demo Approval";
            }
        }

        private void GetGridList()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            DataSet ds = cdrda.FillGridList(UID);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvChefDemo.DataSource = ds;
                    gvChefDemo.DataBind();

                }
                else
                {
                    gvChefDemo.DataSource = null;
                    gvChefDemo.DataBind();
                }
            }
            catch
            {
                throw;
            }

        }

        protected void gvChefDemo_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();
            switch (e.CommandName)
            {
                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("ChefDemoRequest.aspx?id=" + commandArgs1);
                    break;
            }
        }


    }
}