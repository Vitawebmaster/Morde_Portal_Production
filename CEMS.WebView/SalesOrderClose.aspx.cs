using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using CEMS.DataAccess;


namespace CEMS.WebView
{
    public partial class SalesOrderClose : System.Web.UI.Page
    {
        SalesOrderDTO siDTO = new SalesOrderDTO();
        SalesOrderBillingDataAccess SOBillingDataAccess = new SalesOrderBillingDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Sales Order Closing";


                if (Request.QueryString["SalesOrderNumber"] != null)
                {
                    int SalesOrderNo = Convert.ToInt32(Request.QueryString["SalesOrderNumber"].ToString());
                    txtSearchSalesOrderNo.Text = Convert.ToInt32(SalesOrderNo).ToString();
                    txtSearchSalesOrderNo.Enabled = false;

                }

            }
        }

        protected void btnsearch_Click(object sender, EventArgs e)
        {
            String DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            Session["SONO"] = txtSearchSalesOrderNo.Text;
            GetSalesOrderDetails(Session["SONO"].ToString(), DealerId);
        }

        private void GetSalesOrderDetails(string SalesOrderNo, string DealerID)
        {
            try
            {
                DataSet ds = new DataSet();

                siDTO.SOBilling = SalesOrderNo;
                siDTO.DealerID = Convert.ToInt32(DealerID);
                ds = SOBillingDataAccess.getSOBillingDetails(siDTO);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvSOItemsGrid.DataSource = ds.Tables[0];
                    gvSOItemsGrid.DataBind();
                }
                else
                {
                    gvSOItemsGrid.DataSource = null;
                    gvSOItemsGrid.DataBind();
                }

            }
            catch
            {
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {


        }
    }
}