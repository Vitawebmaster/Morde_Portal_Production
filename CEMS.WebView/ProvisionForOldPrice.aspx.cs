using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using CEMS.WebView.UserControls;
using CEMS.Utility.DataAccessUtility;
using CEMS.DataAccess;

namespace CEMS.WebView
{
    public partial class ProvisionForOldPrice : System.Web.UI.Page
    {
        POPriceDeterminationDataAccess PPDDA = new POPriceDeterminationDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillDealer();
            }
        }

        private void FillDealer()
        {
            DataSet ds = PPDDA.GetDealers();
            if (Common.IsValidDataSet(ds))
            {
                gvDealer.DataSource = ds;
                gvDealer.DataBind();
                gvDealer.UseAccessibleHeader = true;
                gvDealer.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            else
            {
                gvDealer.DataSource = null;
                gvDealer.DataBind();
            }

            ds = null;
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow item in gvDealer.Rows)
            {


                DataSet ds = new DataSet();
                Label lblDealerID = (Label)item.FindControl("lblDealerID");
                CheckBox chboxGrid = (CheckBox)item.FindControl("chboxGrid");
                TextBox txtFromDate = (TextBox)item.FindControl("txtFromDate");
                TextBox txtToDate = (TextBox)item.FindControl("txtToDate");
                CheckBox chkPO = (CheckBox)item.FindControl("chkPO");
                CheckBox chkSO = item.FindControl("chkSO") as CheckBox;


                if (chboxGrid.Checked == true)
                {

                    ds = PPDDA.ActivateProvisionForOldPrice(lblDealerID.Text, txtFromDate.Text, txtToDate.Text, chkPO.Checked == false ? "0" : "1", chkSO.Checked == false ? "0" : "1");
                    if (Common.IsValidDataSet(ds))
                    {
                    }
                }
            }
            FillDealer();
        }

        protected void gvDealer_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataSet ds = new DataSet();
                Label lblDealerID = (Label)e.Row.FindControl("lblDealerID");
                TextBox txtFromDate = (TextBox)e.Row.FindControl("txtFromDate");
                TextBox txtToDate = (TextBox)e.Row.FindControl("txtToDate");
                CheckBox chkPO = (CheckBox)e.Row.FindControl("chkPO");
                CheckBox chkSO = (CheckBox)e.Row.FindControl("chkSO");
                ds = PPDDA.GetExistingProvision(lblDealerID.Text);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    txtFromDate.Text = ds.Tables[0].Rows[0]["FromDate"].ToString();
                    txtToDate.Text = ds.Tables[0].Rows[0]["ToDate"].ToString();
                    chkPO.Checked =Convert.ToBoolean( ds.Tables[0].Rows[0]["IsPOatOldPrice"].ToString());
                    chkSO.Checked = Convert.ToBoolean(ds.Tables[0].Rows[0]["IsSOatOldPrice"].ToString());
                    //txtFromDate.Text = ds.Tables[0].Rows[0][""].ToString();
                    //txtFromDate.Text = ds.Tables[0].Rows[0][""].ToString();
                }
                
            }
        }
    }
}