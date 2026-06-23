using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView.UserControls
{
    public partial class CtrlSchemeGrid : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void Bind(DataTable dtPart)
        {
            SchemeTempGrid.DataSource = dtPart;
            SchemeTempGrid.DataBind();
        }
    }
}