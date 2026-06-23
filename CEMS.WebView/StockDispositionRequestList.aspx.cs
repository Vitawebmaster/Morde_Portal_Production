using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Services;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
namespace CEMS.WebView
{
    public partial class StockDispositionRequestList : System.Web.UI.Page
    {
        StockDispositionRequestDTO stockdispositionrequestdto = new StockDispositionRequestDTO();
        IStockDispositionRequestPresenter stockdispositionrequestPresenter = (new Resolver()).ResolverStockDispositionRequestPresenter();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Stock Disposition Request";
                fillStockDispose();
            }
        }

        private void fillStockDispose()
        {

            string dealerid;
            DataSet ds = new DataSet();


            Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            dealerid = Session["DealerID"].ToString();
            stockdispositionrequestdto.DealerID = dealerid;
            try
            {

                ds = stockdispositionrequestPresenter.StockDisposeDispay(stockdispositionrequestdto);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvStockDesposeList.DataSource = ds;
                    gvStockDesposeList.DataBind();
                    gvStockDesposeList.UseAccessibleHeader = true;
                    gvStockDesposeList.HeaderRow.TableSection = TableRowSection.TableHeader;

                }
                else
                {
                    gvStockDesposeList.DataSource = null;
                    gvStockDesposeList.DataBind();
                }


                ds = null;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        protected void gvStockDesposeList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                Label lblStatus = (Label)e.Row.FindControl("lblStatus");
                if (lblStatus.Text == "Reject")
                {
                    e.Row.BackColor = Color.Gainsboro;

                }
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Response.Redirect("StockDispositionRequest.aspx");
        }

        protected void imgHelp_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "StockDispositionHelp.aspx"));
            upnorange.Update();
        }

        protected void gvStockDesposeList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmdView")
            {

                int RowIndex = Convert.ToInt32(e.CommandArgument);


                Label lblStockSDisposeID = (Label)gvStockDesposeList.Rows[RowIndex].FindControl("lblStockSDisposeID");
                try
                {
                    Response.Redirect("StockDispositionRequest.aspx?SDReqID=" + lblStockSDisposeID.Text + "&CommandType=View");
                }

                catch
                {
                    throw;
                }

            }
        }
    }
}