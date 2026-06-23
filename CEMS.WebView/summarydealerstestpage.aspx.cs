using CEMS.DataAccess;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class summarydealerstestpage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Summary Report";

                hfdealerid.Value = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Dealerid"];
            }
        }

        #region  BindProductDivision
        [WebMethod]
        public static string BindProductDivision()
        {
            SummaryReportDataAccess objSummary = new SummaryReportDataAccess();
            DataSet ds = objSummary.Productdivision();
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {
               

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    string Value = ds.Tables[0].Rows[i]["Description"].ToString();
                    htmlPrint += @"<li class='liFlterUnCheck' data-id='" + ID + "' data-name = '" + Value + "' > " +
                                    Value + "</li>";
                }
              
            }
            return htmlPrint;

        }

        #endregion

        #region  BindProduct Description
        [WebMethod]
        public static string BindProductDescription(string ProductDivisionID, string dealerid)
        {
            SummaryReportDataAccess objSummary = new SummaryReportDataAccess();
            DataSet ds = objSummary.FillProductDescriptionfordealers(ProductDivisionID.TrimEnd(','), dealerid);
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {
              

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["ItemID"].ToString();
                    string Value = ds.Tables[0].Rows[i]["Description"].ToString();
                    htmlPrint += @"<li class='liFlterUnCheck' data-id='" + ID + "' data-name = '" + Value + "' > " +
                                    Value + "</li>";
                }
               
            }
            return htmlPrint;

        }

        #endregion
    }
}