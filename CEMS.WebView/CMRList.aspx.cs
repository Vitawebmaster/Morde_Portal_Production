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
    public partial class CMRList : System.Web.UI.Page
    {
        CMRDataAccess CMRDS = new CMRDataAccess();
        CMRDTO cMRDTO = new CMRDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "CMR";
                SetData();
            }
        }

        private void SetData()
        {
            GetCustomerPurchase();
        }

        private void GetCustomerPurchase()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];

            if (DID == "1")
            {
                cMRDTO.UserID = "";
            }
            else
            {
                cMRDTO.UserID = UID;
            }
            DataSet ds = CMRDS.FillCustomerPurchaseGrid(cMRDTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvCMRlist.DataSource = ds;
                    gvCMRlist.DataBind();
                    gvCMRlist.UseAccessibleHeader = true;
                    gvCMRlist.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvCMRlist.DataSource = null;
                    gvCMRlist.DataBind();
                }
            }
            catch
            {

            }

        }

        protected void btnNewVisit_Click(object sender, EventArgs e)
        {
            Response.Redirect("CMR.aspx");
        }



        protected void gvCMRlist_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "View":

                    Response.Redirect("CMR.aspx?id=" + commandArgs + "&CommandType=View");
                    break;

                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("CMR.aspx?id=" + commandArgs1);
                    break;

            }
        }

        protected void gvCMRlist_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");

                if(lblStatus.Text== "Save And Submit")
                {
                    lnkEdit.Visible = false;
                }
            }
        }
    }
}