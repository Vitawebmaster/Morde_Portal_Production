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
    public partial class MyFavourites : System.Web.UI.Page
    {
        FrequentlyUsedTransactionsDataAccess FTDS = new FrequentlyUsedTransactionsDataAccess();
        FrequentlyUsedTransactionsDTO FTDTO = new FrequentlyUsedTransactionsDTO();
        LandingPageDataAccess landingPageDataAccess = new LandingPageDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                FillFav();
            }
        }

        private void FillFav()
        {

          
            String UId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            DataSet ds = landingPageDataAccess.FillFav_Grid(UId);
            if (Common.IsValidDataSet(ds))
            {
                try
                {
                    childRepeater.DataSource = ds;
                    childRepeater.DataBind();

                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                childRepeater.DataSource = null;
                childRepeater.DataBind();
            }
        }

        protected void btnShowMyProfile_Click(object sender, EventArgs e)
        {
            Response.Redirect("FrequentlyUsedTransactions.aspx");
        }
    }
}