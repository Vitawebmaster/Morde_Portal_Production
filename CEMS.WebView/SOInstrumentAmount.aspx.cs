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
    public partial class SOInstrumentAmount : System.Web.UI.Page
    {
        SOInstrumentAmountDTO soInstrumentAmountDTO = new SOInstrumentAmountDTO();
        SOInstrumentAmountDataAccess soInstrumentAmountDataAccess = new SOInstrumentAmountDataAccess();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                FillGrid();


            }
        }

        private void FillGrid()
        {


            DataSet ds1 = new DataSet();
            try
            {

                ds1 = soInstrumentAmountDataAccess.GetAllInstrumentGrid();
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    gvPaymentNotificationSO.DataSource = ds1;
                    gvPaymentNotificationSO.DataBind();
                    gvPaymentNotificationSO.UseAccessibleHeader = true;
                    gvPaymentNotificationSO.HeaderRow.TableSection = TableRowSection.TableHeader;

                }
                else
                {
                    gvPaymentNotificationSO.DataSource = null;
                    gvPaymentNotificationSO.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        protected void btnPaymentNotification_Click(object sender, EventArgs e)
        {
            Response.Redirect("SOPayment.aspx?id=0");
        }
    }
}