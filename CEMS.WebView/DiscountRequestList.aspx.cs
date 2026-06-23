using CEMS.DataAccess;
using CEMS.DTO;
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
    public partial class DiscountRequestList : System.Web.UI.Page
    {
        DiscountRequestDataAccess DRDS = new DiscountRequestDataAccess();
        DiscountRequestDTO DRDTO = new DiscountRequestDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Discount Request";
                setdata();
            }
        }

        private void setdata()
        {
            GetGrid();
        }

        private void GetGrid()
        {
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Dealerid"];
            DRDTO.Dealerid = DID;
            DataSet ds = DRDS.FillGrid(DRDTO);
            try
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvDiscountRequestList.DataSource = ds.Tables[0];
                    gvDiscountRequestList.DataBind();
                    gvDiscountRequestList.UseAccessibleHeader = true;
                    gvDiscountRequestList.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvDiscountRequestList.DataSource = null;
                    gvDiscountRequestList.DataBind();
                }
            }
            catch
            {

            }

        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("DiscountRequest.aspx");
        }
    }
}