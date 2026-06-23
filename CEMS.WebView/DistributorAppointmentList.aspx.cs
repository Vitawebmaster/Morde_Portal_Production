using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DTO;
using System.Data;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;
using System.Configuration;
using CEMS.WebView.UserControls;
using DataAccess;
using System.Web.Services;
using System.Text;

namespace CEMS.WebView
{
    public partial class DistributorAppointmentList : System.Web.UI.Page
    {
        DistributorAppointmentDTO distributorDto = new DistributorAppointmentDTO();
        DistributorAppointmentDataAccess distributorDataAccess = new DistributorAppointmentDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session["UID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                FillGrid(Session["UID"].ToString());
            }
        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("DistributorAppointment.aspx");
        }
        public void FillGrid(string UID)
        {
            DataSet ds = distributorDataAccess.FillGrid(UID);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvAppoint.DataSource = ds;
                    gvAppoint.DataBind();
                    gvAppoint.UseAccessibleHeader = true;
                    gvAppoint.HeaderRow.TableSection = TableRowSection.TableHeader;

                }
                else
                {
                    gvAppoint.DataSource = null;
                    gvAppoint.DataBind();
                }
            }
            catch { }
        }

    //    protected void gvAppoint_RowEditing(object sender, GridViewEditEventArgs e)
    //    {

    //    }
    }
}