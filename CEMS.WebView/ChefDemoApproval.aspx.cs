using CEMS.DataAccess;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class ChefDemoApproval : System.Web.UI.Page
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
        
            DataSet ds = cdrda.FillGridListApproval();
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvChefDemoApproval.DataSource = ds;
                    gvChefDemoApproval.DataBind();

                }
                else
                {
                    gvChefDemoApproval.DataSource = null;
                    gvChefDemoApproval.DataBind();
                }
            }
            catch
            {
                throw;
            }

        }

        [WebMethod]
        public static string DisplayInformation(string id)
        {


            DataSet ds = new DataSet();
            ds = ChefDemoRequestDataAccess.BindDetails(id);

            string html = "";
            html = " <div class='row'>";
            html += " <div class='col-md-12'>";
            html += " <div class='modal-dialog'>";
            html += "<div class='modal-content'>";
            html += "  <div class='modal-header'>";
            html += ("<button type='button' class='close' data-dismiss='modal' aria-hidden='true'>&times;</button>");
            html += ("<h4 class='modal-title'> View Details </h4>");
            html += (" </div>");
            html += ("<form action='#' method='post'>");
            html += ("<div class='modal-body'>");

            html += ("<table  class='table table-bordered table-striped' width='100%'><tr>");
            html += "<table Class=" + "\"table table-bordered table - striped\"" + ">";//<col align="+"\"right\""+">
                                                                                       //add header row
            html += "<tr>";
            for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
                html += "<td align=" + "\"center\"" + ">" + ds.Tables[0].Columns[i].ColumnName + "</td>";
            html += "</tr>";
            //add rows
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                html += "<tr>";
                for (int j = 0; j < ds.Tables[0].Columns.Count; j++)
                { html += "<td align=" + "\"right\"" + ">" + ds.Tables[0].Rows[i][j].ToString() + "</td>"; }
                  
               

                html += "</tr>";
            }

            html += ("</tr></table>");


            html += (" </div>");
            html += (" <div class='modal-footer clearfix'>");

            html += ("  <button type='button' class='btn btn-danger' data-dismiss='modal'><i class='fa fa-times'></i> Discard</button>");
            html += ("</div>");
            html += (" </form>");

            html += (" </div>");
            html += ("</div>");
            html += ("</div>");
              html += ("</div>");

            return html;
            // return BindDetailsHTML(ds);

        }

        protected void gvChefDemoApproval_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            { 
                case "Approve":
                    ApproveChefRequest(commandArgs);
                    break;

                case "Reject":
                    RejectChefRequest(commandArgs);
                    break;

            }
        }

        private void RejectChefRequest(string commandArgs)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            int ds = cdrda.rejectrequest(commandArgs, UID);
            if(ds > 0)
            {
                GetGridList();
            }
        }

        private void ApproveChefRequest(string commandArgs)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            int ds = cdrda.approverequest(commandArgs, UID);
            if (ds > 0)
            {
                GetGridList();
            }
        }
    }
}