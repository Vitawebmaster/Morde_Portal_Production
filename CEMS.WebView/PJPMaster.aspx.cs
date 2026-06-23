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
    
    public partial class PJPMaster : System.Web.UI.Page
    {
       PJPMasterDataAccess  pJPMasterDataAccess = new PJPMasterDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            Session["UserID"] = UID.ToString();
            if (!IsPostBack == true)
            {

                FillGrid(Session["UserID"].ToString());
            }
        }

        private void FillGrid(string userid)
        {
            DataSet ds =pJPMasterDataAccess.FillGrid(userid);
            if (Common.IsValidDataSet(ds))
            {
                gvPJPMaster.DataSource = ds;
                gvPJPMaster.DataBind();
                gvPJPMaster.UseAccessibleHeader = true;
                gvPJPMaster.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvPJPMaster.DataSource = null;
                gvPJPMaster.DataBind();
            }
        }

        protected void btnPJP_Click(object sender, EventArgs e)
        {
            Response.Redirect("TourPlanList.aspx");
        }
    }
}