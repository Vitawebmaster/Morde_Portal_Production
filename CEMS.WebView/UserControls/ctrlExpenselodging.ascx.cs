using System;
using System.Data;
using System.Web.UI.WebControls;

namespace CEMS.WebView.UserControls
{
    public partial class ctrlExpenselodging : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void Bind(DataTable dt)
        {
            gvLodging.DataSource = dt;
            gvLodging.DataBind();
        }

        protected void lnkDelete_Click(object sender, EventArgs e)
        {

            LinkButton ctrl = (LinkButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            var id = gvLodging.DataKeys[grdvw.RowIndex].Value;
            //two things
            //remove from session
            DataTable dt = (DataTable)Session["LodgingExpense"];
            DataView dv = new DataView(dt);
            dv.RowFilter = "ID<>'" + id + "'";
            DataTable dtNew = dv.ToTable();
            Session["LodgingExpense"] = dtNew;
            Bind(dtNew);

        }
    }
}