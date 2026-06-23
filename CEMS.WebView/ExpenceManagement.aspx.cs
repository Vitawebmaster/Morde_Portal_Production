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


namespace CEMS.WebView
{
    public partial class ExpenceManagement : System.Web.UI.Page
    {
        CreateExpenceRptDTO createExpenceRptDTO = new CreateExpenceRptDTO();
        CreateExpenceRptDataAccess createExpenceRptDataAccess = new CreateExpenceRptDataAccess();
        int ExpReportID;
        DataTable dtPart = new DataTable();
        DataTable dtTaxDetails = new DataTable();
        DataTable dtTax = new DataTable();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string Date = System.DateTime.Now.ToString();
                DateTime Dt = DateTime.Parse(Date);
                string ProperDate = Dt.ToString("dd/MM/yyyy");
                txtReportDate.Text = ProperDate.ToString();
                lblExpenseDate.Text = ProperDate;
                string UName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                // string Location = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Location"];
                txtEmployeeName.Text = UName.ToString();
                lblEmployeeName.Text = UName.ToString();
                lblStatus.Text = "New Report";
                //  txtlocation.Text = Location.ToString();
                txtUserID.Text = UID.ToString();
                Session["UID"] = UID.ToString();
                FillDesignation(createExpenceRptDTO);
                FillLocation(createExpenceRptDTO);
                fillGrid(UID);
                SetPageName();


            }
        }

        private void SetPageName()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Expense Management";
        }

        private void fillGrid(string Uid)

        {
            DataSet ds = createExpenceRptDataAccess.MyExpenceGrid(Uid);
            if (Common.IsValidDataSet(ds))
            {
                gvexpenses.DataSource = ds;
                gvexpenses.DataBind();
                gvexpenses.UseAccessibleHeader = true;
                gvexpenses.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvexpenses.DataSource = null;
                gvexpenses.DataBind();
            }
        }

        private void FillLocation(CreateExpenceRptDTO createExpenceRptDTO)
        {
            DataSet ds = createExpenceRptDataAccess.SearchLocation(createExpenceRptDTO);
            if (Common.IsValidDataSet(ds))
            {
                createExpenceRptDTO.UserID = txtUserID.Text;
                createExpenceRptDTO.EmployeeName = txtEmployeeName.Text;
                txtlocation.Text = ds.Tables[0].Rows[0]["Location"].ToString();
                lblLocation.Text = ds.Tables[0].Rows[0]["Location"].ToString();
            }
        }

        private void FillDesignation(CreateExpenceRptDTO createExpenceRptDTO)
        {
            createExpenceRptDTO.UserID = Session["UID"].ToString();
            DataSet ds = createExpenceRptDataAccess.SearchDesignation(createExpenceRptDTO);
            if (Common.IsValidDataSet(ds))
            {
                //createExpenseReportDTO.UserID = txtUserID.Text;
                createExpenceRptDTO.EmployeeName = txtEmployeeName.Text;
                txtDesignation.Text = ds.Tables[0].Rows[0]["Designations"].ToString();
                lblDesignation.Text = ds.Tables[0].Rows[0]["Designations"].ToString();
            }
        }

        protected void btnCreateExpenceReport_Click(object sender, EventArgs e)
        {
            Response.Redirect("CreateExpenceRpt.aspx");
        }
        

        protected void btnApplyForAdvance_Click(object sender, EventArgs e)
        {
            Response.Redirect("AdvanceRequest.aspx");
        }

        protected void imgHelp_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "ExpenceManagementHelp.aspx"));
        }
    }
}