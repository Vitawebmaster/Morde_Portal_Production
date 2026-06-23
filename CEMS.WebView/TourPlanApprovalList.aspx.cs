using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;
namespace CEMS.WebView
{
    public partial class TourPlanApprovalList : System.Web.UI.Page
    {
        TourPlanApprovalDataAccess tpads = new TourPlanApprovalDataAccess();
        TourPlanApprovalDTO tpadto = new TourPlanApprovalDTO();

        protected void Page_Load(object sender, EventArgs e)
        {
          
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Tour Plan Approval";
                SetData();
            }
        }

        private void SetData()
        {
            GetGridList();
        }
        private void GetGridList()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];

            if (DID == "1")
            {
                tpadto.userid = "";
            }
            else
            {
                tpadto.userid = UID;
            }
            DataSet ds = tpads.FillGridList(tpadto);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvTourPlanList.DataSource = ds;
                    gvTourPlanList.DataBind();

                }
                else
                {
                    gvTourPlanList.DataSource = null;
                    gvTourPlanList.DataBind();
                }
            }
            catch
            {
                throw;
            }

        }
       
        protected void gvTourPlanList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "Delete":
                    Deleted(commandArgs);
                    break;

                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("TourPlanApproval.aspx?id=" + commandArgs1);
                    break;

            }
        }
        private void Deleted(string id)
        {
            tpadto.HeaderId = id;
            int ds = tpads.DeleteLine(tpadto);
            if (ds > 0)
            {
                Response.Redirect("TourPlanApprovallist.aspx");
            }
        }

        protected void gvTourPlanList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
                LinkButton lnkDelete = (LinkButton)e.Row.FindControl("lnkDelete");
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");

                if (lblStatus.Text == "Created")
                {
                    lnkEdit.Visible = true;
                }

                if (lblStatus.Text == "Approved")
                {
                    lnkDelete.Visible = true;
                }

                if (lblStatus.Text == "Rejected")
                {
                    lnkDelete.Visible = true;
                }

            }
        }

        
    }
}