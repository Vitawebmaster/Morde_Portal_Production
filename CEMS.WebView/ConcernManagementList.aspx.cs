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
    public partial class ConcernManagementList : System.Web.UI.Page
    {
        
        ConcernManagementDTO concernManagementDTO = new ConcernManagementDTO();
        ConcernManagementDataAccess concernManagementDataAccess = new ConcernManagementDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            Session["UserID"] = UID.ToString();
            if (!IsPostBack==true)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Product Feedback";

                FillGridBind(Session["UserID"].ToString());
            }
        }

        private void FillGridBind(string userid)
        {
            DataSet ds = concernManagementDataAccess.FillGridBind(userid);
            
            if (Common.IsValidDataSet(ds))
            {
                gvConcernManagement.DataSource = ds;
                gvConcernManagement.DataBind();
                gvConcernManagement.UseAccessibleHeader = true;
                gvConcernManagement.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvConcernManagement.DataSource = null;
                gvConcernManagement.DataBind();
            }
        }

        protected void btnBACK_Click(object sender, EventArgs e)
        {
            Response.Redirect("ConcernManagement.aspx");
        }

        protected void gvConcernManagement_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();
            switch (e.CommandName)
            {
                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("ConcernManagement.aspx?id=" + commandArgs1);
                    break;
            }
        }

        protected void gvConcernManagement_RowDataBound(object sender, GridViewRowEventArgs e)
        {
             if (e.Row.RowType == DataControlRowType.DataRow)
            {
               
                LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");
                Label lblAssignedTo = (Label)e.Row.FindControl("lblAssignedTo");

                //if (lblStatus.Text == "Closed")
                //{
                //    lnkEdit.Visible = false;
                //}
                DataSet ds = concernManagementDataAccess.getUsername(Session["UserID"].ToString());
                string username = ds.Tables[0].Rows[0]["Name"].ToString();
                               
                
                if (lblAssignedTo.Text != username)
                {
                    lnkEdit.Visible = false;
                }
                if (lblStatus.Text == "Open")
                {
                    lnkEdit.Visible = true;
                }

                if (lblStatus.Text != "Open" && lblAssignedTo.Text == username)
                {
                    lnkEdit.Visible = true;
                }



            }

        }
    }
}