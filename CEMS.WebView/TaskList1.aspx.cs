using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class TaskList1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //txtTargetDate.Visible = false;
            //lblTargetDate.Visible = false;
        }

        protected void ddlTimeBound_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (ddlTimeBound.SelectedItem.Text == "Yes")
            //{
            //    lblTargetDate.Visible = true;
            //    txtTargetDate.Visible = true;
            //}
        }
    }
}