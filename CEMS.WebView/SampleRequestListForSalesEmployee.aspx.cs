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
    public partial class SampleRequestListForSalesEmployee : System.Web.UI.Page
    {
        SampleRequestForSalesEmployeeDataAccess srds = new SampleRequestForSalesEmployeeDataAccess();
        SampleRequestForSalesEmployeeDTO srdto = new SampleRequestForSalesEmployeeDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Sample Request";
                SetData();
            }
        }

        private void SetData()
        {
           // GetGrid();

            GetGridHeader();
        }


        private void GetGridHeader()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            srdto.userid = UID;
            DataSet ds = srds.FillGridHeader(srdto);
            try
            {
                if (ds.Tables[2].Rows.Count > 0)
                {
                    gvSampleRequestHeader.DataSource = ds.Tables[2];
                    gvSampleRequestHeader.DataBind();
                    gvSampleRequestHeader.UseAccessibleHeader = true;
                    gvSampleRequestHeader.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvSampleRequestHeader.DataSource = null;
                    gvSampleRequestHeader.DataBind();
                }
            }
            catch
            {

            }

        }


        private void GetGrid(string id)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            srdto.userid = UID;
            DataSet ds = srds.FillGrid(srdto, id);
            try
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvSRListSalesRep.DataSource = ds.Tables[0];
                    gvSRListSalesRep.DataBind();
                    gvSRListSalesRep.UseAccessibleHeader = true;
                    gvSRListSalesRep.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvSRListSalesRep.DataSource = null;
                    gvSRListSalesRep.DataBind();
                }
            }
            catch
            {

            }

        }

        protected void btnNewVisit_Click(object sender, EventArgs e)
        {
            Response.Redirect("SampleRequestForSalesEmployee.aspx");
        }

        protected void gvSRListSalesRep_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "SampledUsed":
                    Response.Redirect("SampleUsed_SampleReqForSE.aspx?id=" + commandArgs + "");

                    break;

            }
        }

        protected void gvSRListSalesRep_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
               
                LinkButton lnkSampledUsed = (LinkButton)e.Row.FindControl("lnkSampledUsed");
                Label lblStatusName = (Label)e.Row.FindControl("lblStatusName");
                Label lblRemainingSamples=(Label)e.Row.FindControl("lblRemainingSamples");
                if (lblStatusName.Text == "Assigned Back To Sales Team")
                {
                    lnkSampledUsed.Visible = true;

                    if (lblRemainingSamples.Text == "0")
                    {
                        lnkSampledUsed.Visible = false;
                    }
                }

                
            }
        }

        protected void gvSampleRequestHeader_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "Details":

                    gvSampleRequestHeader.DataSource = null;
                    gvSampleRequestHeader.DataBind();
                    btnNewVisit.Visible = false;
                    btnBack.Visible = true;
                    GetGrid(commandArgs);
                    break;

            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("SampleRequestListForSalesEmployee.aspx");
        }
    }
}