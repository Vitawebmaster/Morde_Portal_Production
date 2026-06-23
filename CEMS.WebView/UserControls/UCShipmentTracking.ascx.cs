using System;
using System.Data;
using System.Web.UI.WebControls;

namespace CEMS.WebView.UserControls
{
    public partial class UCShipmentTracking : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void Bind(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                gvSOPacking.DataSource = dt;
                gvSOPacking.DataBind();
            }
            else
            {
                gvSOPacking.DataSource = null;
                gvSOPacking.DataBind();
            }
        }
    }
}