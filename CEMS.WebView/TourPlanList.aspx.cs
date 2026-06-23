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

namespace CEMS.WebView
{
    public partial class TourPlanList : System.Web.UI.Page
    {
        TourPlanDataAccess tpds = new TourPlanDataAccess();
        TourPlanDTO tpdto = new TourPlanDTO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Tour Plan";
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
                tpdto.UserID = "";
            }
            else
            {
                tpdto.UserID = UID;
            }
            DataSet ds = tpds.FillGridList(tpdto);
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
        protected void btnNewVisit_Click(object sender, EventArgs e)
        {
            Response.Redirect("TourPlan.aspx");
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


                case "View":

                    Response.Redirect("TourPlan.aspx?id=" + commandArgs + "&CommandType=View");
                    break;

                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("TourPlan.aspx?id=" + commandArgs1);
                    break;

            }
        }


        private void Deleted(string id)
        {
            tpdto.HeaderId = id;
            int ds = tpds.DeleteLine(tpdto);
            if (ds > 0)
            {
                Response.Redirect("TourPlanlist.aspx");
            }
        }


        protected void gvTourPlanList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");
             //   LinkButton lnkDelete = (LinkButton)e.Row.FindControl("lnkDelete");


                if (lblStatus.Text == "Approved")
                {
                    lnkEdit.Visible = false;
                }

                if (lblStatus.Text == "Rejected")
                {
                    lnkEdit.Visible = false;
                }


                //if (lblStatus.Text == "Approved")
                //{
                //    lnkDelete.Visible = true;
                //}

                //if (lblStatus.Text == "Rejected")
                //{
                //    lnkDelete.Visible = true;
                //}

            }
        }

        protected void btnPJP_Click(object sender, EventArgs e)
        {
            Response.Redirect("PJPMaster.aspx");
        }
    }
}
