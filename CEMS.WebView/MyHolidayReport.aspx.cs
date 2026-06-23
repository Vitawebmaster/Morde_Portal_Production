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
    public partial class MyHolidayReport : System.Web.UI.Page
    {
        private string FilterState;
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        MyHolidayReportDataAccess myHolidayReportDataAccess = new MyHolidayReportDataAccess();
        MyHolidayReportDTO myHolidayReportDTO = new MyHolidayReportDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SetData();
                Fillstate();
          ddlState.SelectedValue= Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"];
            }
        }

        private void FillGrid()

        {
            myHolidayReportDTO.stateid = ddlState.SelectedValue.ToString();
          
            DataSet ds = myHolidayReportDataAccess.FillGrid(myHolidayReportDTO);
            if (Common.IsValidDataSet(ds))
            {
                gvMyHolidays.DataSource = ds;
                gvMyHolidays.DataBind();
                gvMyHolidays.UseAccessibleHeader = true;
                gvMyHolidays.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvMyHolidays.DataSource = null;
                gvMyHolidays.DataBind();
            }
        }





        private void Fillstate()
        {
            DataSet ds = myHolidayReportDataAccess.FillState();
            if (Common.IsValidDataSet(ds))
            {

                ddlState.DataSource = ds;
                ddlState.DataTextField = "State";
                ddlState.DataValueField = "Region_Code";
                ddlState.DataBind();

            }
            else
            {
                ddlState.DataSource = null;
                ddlState.DataBind();
            }
            ddlState.Items.Insert(0, "Select");
        }

        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "MyHolidayReport";
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnGo_Click(object sender, EventArgs e)
        {

            FillGrid();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            gvMyHolidays.DataSource = null;
            gvMyHolidays.DataBind();
            ddlState.SelectedIndex = -1;
            
        }
    }
}