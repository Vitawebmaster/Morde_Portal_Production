using CEMS.DataAccess;
using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class InstrumentBalance : System.Web.UI.Page
    {
        InstrumentBalanceDTO instrumentBalanceDTO = new InstrumentBalanceDTO();
        InstrumentBalanceDataAccess instrumentBalanceDataAccess = new InstrumentBalanceDataAccess();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Instrument Balance";
                FillGrid();


            }
        }

        private void FillGrid()
        {


            DataSet ds1 = new DataSet();
            try
            {

                ds1 = instrumentBalanceDataAccess.GetAllInstrumentGrid();
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    gvPaymentNotification.DataSource = ds1;
                    gvPaymentNotification.DataBind();
                    gvPaymentNotification.UseAccessibleHeader = true;
                    gvPaymentNotification.HeaderRow.TableSection = TableRowSection.TableHeader;

                }
                else
                {
                    gvPaymentNotification.DataSource = null;
                    gvPaymentNotification.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        protected void btnPaymentNotification_Click(object sender, EventArgs e)
        {
            Response.Redirect("DealerPOPayment.aspx?id=0");
        }
    }
}