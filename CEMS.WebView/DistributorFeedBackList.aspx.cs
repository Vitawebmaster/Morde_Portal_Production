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
    public partial class DistributorFeedBackList : System.Web.UI.Page
    {
        DistributorTargetDataAccess distributorTargetDataAccess = new DistributorTargetDataAccess();
        DistributorFeedBackDataAccess dataaccess = new DistributorFeedBackDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Distributor FeedBack List";
                string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                FillGrid(DealerID);
            }
        }

        private void FillGrid(string DealerID)  /*ForEditGrid*/
        {
            DataSet ds = dataaccess.FillDistributorFeedbackListGrid(DealerID.ToString());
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


        protected void gvDistributorTarget_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Create")
            {
                string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
                string idtarget = commandArgs[0];
                string NationalTargetID = commandArgs[1];
                Response.Redirect("CreateDistributorFeedBack.aspx?idtarget=" + idtarget + "&NationalTargetID=" + NationalTargetID);
            }
        }

        protected void gvDistributorTarget_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");
                LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
                if (lblStatus.Text == "Confirm By Distributor")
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