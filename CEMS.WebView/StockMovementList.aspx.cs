using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.ExtensionMethod;

namespace CEMS.WebView
{
    public partial class StockMovementList : System.Web.UI.Page
    {
        StockMovementDTO stockMovementDTO = new StockMovementDTO();
        IStockMovementPresenter stockMovementPresenter = (new Resolver()).ResolverstockMovementPresenter();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack == true)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Stock Movement List";
                FillStockMovementListGrid();

                if (Request.QueryString["StockMovementNo"] != null)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Stock Transfered From" + Request.QueryString["StockMovementNo"].ToString() + " Successfully')", true);
                    //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Stock Transfered" + Request.QueryString["StockMovementNo"].ToString() + "!!!')", true);

                }

            }


        }

        private void FillStockMovementListGrid()
        {
            var DealerID = CookieInformationExtesionMethod.GetCookieInfo().DealerId;
            stockMovementDTO.DealerID = Convert.ToInt32(DealerID);
            DataSet ds1 = new DataSet();
            try
            {

                ds1 = stockMovementPresenter.GetStockMovementListGrid(stockMovementDTO);
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    gvStockMovement.DataSource = ds1;
                    gvStockMovement.DataBind();
                    gvStockMovement.UseAccessibleHeader = true;
                    gvStockMovement.HeaderRow.TableSection = TableRowSection.TableHeader;
                    gvStockMovement.FooterRow.TableSection = TableRowSection.TableFooter;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("StockMovementMaster.aspx");
        }

        protected void imgHelp_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "StocMovementHelp.aspx"));

        }
    }
}