using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.ExtensionMethod;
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
    public partial class BasicSalesPriceForCustomersList : System.Web.UI.Page
    {
        BasicSalesPriceForCustomersDataAccess BSPForCustomersDataAccess = new BasicSalesPriceForCustomersDataAccess();
        BasicSalesPriceForCustomersDTO BSPForCustomersDTO = new BasicSalesPriceForCustomersDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                SetData();
            }
        }

        private void SetData()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Basic Sales Price For Customer";

            FillProductGrid1();
        }

        private void FillProductGrid1()
        {
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            BSPForCustomersDTO.dealerid = DealerID;
          

            DataSet ds = BSPForCustomersDataAccess.GetGridList(BSPForCustomersDTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvBasicSPCustomersList.DataSource = ds;
                    gvBasicSPCustomersList.DataBind();
                    gvBasicSPCustomersList.UseAccessibleHeader = true;
                    gvBasicSPCustomersList.HeaderRow.TableSection = TableRowSection.TableHeader;

                }
                else
                {
                    gvBasicSPCustomersList.DataSource = null;
                    gvBasicSPCustomersList.DataBind();
                }
            }
            catch
            {

            }


        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            Response.Redirect("BasicSalesPriceForCustomers.aspx?id=0");
        }

        protected void gvBasicSPCustomersList_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "View":

                    Response.Redirect("BasicSalesPriceForCustomers.aspx?id=" + commandArgs + "&CommandType=View");
                    break;
            }
        }

        protected void imgHelp_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "BasicSalesPriceForCustomersHelp.aspx"));
        }
    }
    }
