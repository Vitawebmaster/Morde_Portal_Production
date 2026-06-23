using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DataAccess;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using CEMS.Utility.DataAccessUtility;

namespace CEMS.WebView
{
    public partial class DistributorTargetList : System.Web.UI.Page
    {
        DistributorTargetDataAccess distributorTargetDataAccess = new DistributorTargetDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Distributor Target List";
                FillGrid1();
                string UserID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                FillGrid(UserID);
            }
        }

        private void FillGrid(string UserID)  /*ForEditGrid*/
        {

            DataSet ds = distributorTargetDataAccess.FillDistributorTargetListGrid(Convert.ToInt32(UserID));
            if (Common.IsValidDataSet(ds))
            {
                gvDistributorTarget.DataSource = ds;
                gvDistributorTarget.DataBind();
            }
            else
            {
                gvDistributorTarget.DataSource = null;
                gvDistributorTarget.DataBind();
            }
        }


        private void FillGrid1() /*CreationGrid*/
        {

            DataSet ds = distributorTargetDataAccess.FillGridForDistributionCreation();
            if (Common.IsValidDataSet(ds))
            {
                GridView1.DataSource = ds;
                GridView1.DataBind();
            }
            else
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
        }

        //protected void btnCreate_Click(object sender, EventArgs e)
        //{
        //    Response.Redirect("CreateDistributorTarget.aspx?id=0");
        //}

        protected void gvDistributorTarget_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {

                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("CreateDistributorTarget.aspx?id=" + commandArgs1);
                    break;

            }
        }

        //protected void btnCreateDistributorTarget_Click(object sender, EventArgs e)
        //{
        //    FillGrid1();
        //    gvDistributorTarget.DataSource = null;
        //    gvDistributorTarget.DataBind();
        //}

        //protected void btnEditDistributorTarget_Click(object sender, EventArgs e)
        //{
        //    string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
        //    FillGrid(DealerID);
        //    GridView1.DataSource = null;
        //    GridView1.DataBind();
        //}

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "Create":
                    string commandArg = e.CommandArgument.ToString();
                    Response.Redirect("CreateDistributorTarget.aspx?idtarget=" + commandArgs);
                    break;
            }
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblID = (Label)e.Row.FindControl("lblID");

                string id = lblID.Text;
                DataSet ds = distributorTargetDataAccess.FillGridForDistributionCreation1(id);
                if (ds.Tables[0].Rows.Count > 0 && ds != null)
                {
                    e.Row.Visible = false;
                }
            }
        }

        protected void gvDistributorTarget_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");
                LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
                if (lblStatus.Text == "Released to Distributor" || lblStatus.Text == "Confirm By Distributor")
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