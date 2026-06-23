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
using CEMS.WebView.UserControls;

using System.Web.UI.WebControls.WebParts;


namespace CEMS.WebView
{
    public partial class DistributorAppointmentNewList : System.Web.UI.Page
    {
        DistributorAppointmentNewDTO distributorAppointmentNewDTO = new DistributorAppointmentNewDTO();
        DistributorAppointmentNewDataAccess distributorAppointmentNewDataAccess = new DistributorAppointmentNewDataAccess();
        DataSet ds = new DataSet();
        protected void Page_Load(object sender, EventArgs e)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            Session["UserID"] = UID.ToString();
            if (!IsPostBack == true)
            {
                FillGridBind(Session["UserID"].ToString());
            }
        }

        private void FillGridBind(string userid)
        {
            DataSet ds = distributorAppointmentNewDataAccess.FillGridBind(userid);
            if (Common.IsValidDataSet(ds))
            {
                gvDistributorAppointment.DataSource = ds;
                gvDistributorAppointment.DataBind();
                gvDistributorAppointment.UseAccessibleHeader = true;
                gvDistributorAppointment.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvDistributorAppointment.DataSource = null;
                gvDistributorAppointment.DataBind();
            }

        }

        //protected void btnBACK_Click(object sender, EventArgs e)
        //{
        //    Response.Redirect("DistributorAppointmentNew.aspx");
        //}

        protected void gvDistributorAppointment_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();
            switch (e.CommandName)
            {
                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("DistributorAppointmentNew.aspx?id=" + commandArgs1);
                    break;
            }
        }

        protected void gvDistributorAppointment_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");

                if (lblStatus.Text == "Rejected")
                {
                    lnkEdit.Visible = false;
                }
            }
        }

        protected void btnBACK_Click1(object sender, EventArgs e)
        {
            Response.Redirect("DistributorAppointmentNew.aspx");
        }
    }
}