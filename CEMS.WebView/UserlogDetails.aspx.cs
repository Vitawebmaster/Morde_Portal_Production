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
    public partial class UserlogDetails : System.Web.UI.Page
    {
        UserlogDetailsDataAccess userlogDetailsDataAccess = new UserlogDetailsDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack==true)
            {
                SetData();
                FillUserLog();
            }

        }
        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "User Log Details";
        }
        private void FillUserLog()
        {
            DataSet ds = userlogDetailsDataAccess.FillUserLog();
            if (Common.IsValidDataSet(ds))
            {
                gvUserlogDeatils.DataSource = ds;
                gvUserlogDeatils.DataBind();
                gvUserlogDeatils.UseAccessibleHeader = true;
                gvUserlogDeatils.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvUserlogDeatils.DataSource = null;
                gvUserlogDeatils.DataBind();
            }
        }
    }
}