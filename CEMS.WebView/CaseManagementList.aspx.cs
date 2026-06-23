using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using CEMS.DataAccess;
namespace CEMS.WebView
{
    public partial class CaseManagementList : System.Web.UI.Page
    {
        CaseManagementDataAccess caseManagementDataAccess = new CaseManagementDataAccess();
        CaseManagementDTO caseManagementDTO = new CaseManagementDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            Session["UID"] = UID.ToString();
            if (!IsPostBack)
            {
                // FillGrid();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Case Management List";
                FillCaseManagementGrid(Session["UID"].ToString());
            }
        }

        private void FillCaseManagementGrid(string userId)
        {
            //string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            //string did = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"].ToString();
            //if (DealerId == "1")
            //{
            //    if (did == "1")
            //    {
            DataSet ds = caseManagementDataAccess.GetCaseManagementDetails(userId);
            if (Common.IsValidDataSet(ds))
            {
                gvCaseManagement.DataSource = ds;
                gvCaseManagement.DataBind();
                gvCaseManagement.UseAccessibleHeader = true;
                gvCaseManagement.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            else
            {
                gvCaseManagement.DataSource = null;
                gvCaseManagement.DataBind();
            }
        }
        //    else
        //    {
        //        string uid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
        //        caseManagementDTO.userid = uid;
        //        DataSet ds = caseManagementDataAccess.GetCustomerDetails2(caseManagementDTO);
        //        if (Common.IsValidDataSet(ds))
        //        {
        //            gvCaseManagement.DataSource = ds;
        //            gvCaseManagement.DataBind();
        //            gvCaseManagement.UseAccessibleHeader = true;
        //            gvCaseManagement.HeaderRow.TableSection = TableRowSection.TableHeader;

        //        }
        //        else
        //        {
        //            gvCaseManagement.DataSource = null;
        //            gvCaseManagement.DataBind();
        //        }
        //    }


        //}
        //else
        //{
        //    caseManagementDTO.DealerId = Convert.ToInt32(DealerId).ToString();
        //    DataSet ds = caseManagementDataAccess.GetCustomerDetails(caseManagementDTO);
        //    if (Common.IsValidDataSet(ds))
        //    {
        //        gvCaseManagement.DataSource = ds;
        //        gvCaseManagement.DataBind();
        //        gvCaseManagement.UseAccessibleHeader = true;
        //        gvCaseManagement.HeaderRow.TableSection = TableRowSection.TableHeader;

        //    }
        //    else
        //    {
        //        gvCaseManagement.DataSource = null;
        //        gvCaseManagement.DataBind();
        //    }
        //    }
        //}

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("CaseManagement.aspx");
        }

        protected void gvCaseManagement_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {


                case "Edit":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("CaseManagement.aspx?id=" + commandArgs);
                    break;

                    //case "AddContact":
                    //    string commandArgs2 = e.CommandArgument.ToString();
                    //    Response.Redirect("ContactPerson.aspx?id=" + commandArgs2 + "&FromOtherPage=" + "true");
                    //    break;


            }
        }

        protected void gvCaseManagement_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
                Label lblCaseStatus = (Label)e.Row.FindControl("lblCaseStatus");
                Label lblAssignedTo = (Label)e.Row.FindControl("lblAssignedTo");

                DataSet ds = caseManagementDataAccess.getUsername(Session["UID"].ToString());
                string username = ds.Tables[0].Rows[0]["Name"].ToString();


                if (lblAssignedTo.Text != username)
                {
                    lnkEdit.Visible = false;
                }
                if (lblCaseStatus.Text == "Created")
                {
                    lnkEdit.Visible = true;
                }

                if (lblCaseStatus.Text != "Created" && lblAssignedTo.Text == username)
                {
                    lnkEdit.Visible = true;
                }

            }
        }
    }
}