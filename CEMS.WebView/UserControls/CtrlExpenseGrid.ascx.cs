using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView.UserControls
{
    public partial class CtrlExpenseGrid : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void Bind(DataTable dt)
        {
            gvTempAddExpenseGrid.DataSource = dt;
            gvTempAddExpenseGrid.DataBind();
        }

        protected void lnkDelete_Click(object sender, EventArgs e)
        {
            LinkButton ctrl = (LinkButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            var id = gvTempAddExpenseGrid.DataKeys[grdvw.RowIndex].Value;
            //remove from session
            DataTable dt = (DataTable)Session["TravelData"];

            DataView dv = new DataView(dt);
            dv.RowFilter = "ID <> '" + id + "'";
            DataTable dtNew = dv.ToTable();
            Session["TravelData"] = dtNew;
            Bind(dtNew);
        }

        //protected void gvTempAddExpenseGrid_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //    GridView grid = sender as GridView;

        //    switch (e.CommandName)
        //    {
        //        case "Deleterow":
        //            string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
        //            string pprId = commandArgs[0];
        //            DataTable dt1 = (DataTable)Session["SelectedRecords2"];
        //            List<DataRow> rows_to_remove = new List<DataRow>();
        //            foreach (DataRow row in dt1.Rows)
        //            {
        //                if (row["ID"].ToString() == pprId)
        //                {
        //                    rows_to_remove.Add(row);
        //                }
        //            }

        //            foreach (DataRow row in rows_to_remove)
        //            {
        //                dt1.Rows.Remove(row);
        //                dt1.AcceptChanges();
        //            }

        //            Session["SelectedRecords2"] = dt1;
        //            gvTempAddExpenseGrid.DataSource = dt1;
        //            gvTempAddExpenseGrid.DataBind();

        //            break;
        //    }
        //}
    }


}