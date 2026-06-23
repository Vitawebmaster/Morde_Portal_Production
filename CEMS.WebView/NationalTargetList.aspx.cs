using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DataAccess;
using System.Data.SqlClient;
using System.Data;
using CEMS.Utility.DataAccessUtility;

namespace CEMS.WebView
{
    public partial class NationalTargetList : System.Web.UI.Page
    {

        CreateNationalTargetDataAccess createNationalTargetDataAccess = new CreateNationalTargetDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillGrid();
                SetData();
            }
        }

        private void SetData()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "National Target List";
        }


        private void FillGrid()
        {

            DataSet ds = createNationalTargetDataAccess.FillGridDetails();
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvNationalTarget.DataSource = ds;
                    gvNationalTarget.DataBind();
                }
                else
                {
                    gvNationalTarget.DataSource = null;
                    gvNationalTarget.DataBind();
                }
            }
            catch
            {

            }

        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            Response.Redirect("CreateNationalTarget.aspx?id=0");
        }

        protected void gvNationalTarget_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();
            switch (e.CommandName)
            {
                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("CreateNationalTarget.aspx?id=" + commandArgs1);
                    break;
            }
        }

    }
}