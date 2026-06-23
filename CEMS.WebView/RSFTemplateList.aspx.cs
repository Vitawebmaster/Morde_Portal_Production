using CEMS.DataAccess;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class RSFTemplateList : System.Web.UI.Page
    {
        CreateRSFTemplateDataAccess createRSFTemplateDataAccess = new CreateRSFTemplateDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            FillGrid();
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "RSF TemplateList";
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            Response.Redirect("CreateRSFTemplate.aspx?id=0");
           
        }

        private void FillGrid()
        {

            DataSet ds = createRSFTemplateDataAccess.FillGrid();
            if (Common.IsValidDataSet(ds))
            {
                gvRSFTemplateList.DataSource = ds;
                gvRSFTemplateList.DataBind();
            }
            else
            {
                gvRSFTemplateList.DataSource = null;
                gvRSFTemplateList.DataBind();
            }
        }

        protected void gvRSFTemplateList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {

                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("CreateRSFTemplate.aspx?id=" + commandArgs1);
                    break;

            }
        }
    }
}