using System;
using System.Data;
using System.Web.UI.WebControls;

namespace CEMS.WebView.UserControls
{
    public partial class UCPacking : System.Web.UI.UserControl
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

        //protected void lnkDelete_Click(object sender, EventArgs e)
        //{
        //    LinkButton ctrl = (LinkButton)sender;
        //    GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
        //    var id = gvSOPacking.DataKeys[grdvw.RowIndex].Value;
        //    //remove from session
        //    DataTable dt = (DataTable)Session["FoodExpense"];

        //    DataView dv = new DataView(dt);
        //    dv.RowFilter = "ID <> '" + id + "'";
        //    DataTable dtNew = dv.ToTable();
        //    Session["ID"] = dtNew;
        //    Bind(dtNew);

        //}
    }
}