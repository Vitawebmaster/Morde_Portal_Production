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
using System.Configuration;
using System.Data.SqlClient;
using CEMS.WebView.UserControls;

public partial class GoodsReceiptReversal : System.Web.UI.Page
{
    GoodsReceiptReversalDTO goodsreceiptreversaldto = new GoodsReceiptReversalDTO();
    IGoodsReceiptReversalPresenter goodsreceiptreversalPresenter = (new Resolver()).ResolverGoodsReceiptReversalPresenter();
    string strSearch = "";
    string SearchType = "";
    string PONumber, ItemID, Description, WareHouseID, UOM, Quantity, reverse, InvoiceNo, InvoiceDate, GResvDate;
    int POReceiptID;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            btnReverse.Visible = false;
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Purchase Return";
            //FillGIReversalGrid();
            // fillWareHouseDropdown();
        }
    }

    //private void FillGrid()
    //{
    //    string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
    //    goodsreceiptreversaldto.dealerID = DealerID;
    //    DataSet ds = goodsreceiptreversalPresenter.POPaymentDetails(goodsreceiptreversaldto);
    //    if (Common.IsValidDataSet(ds))
    //    {
    //        gvReceiptReversal.DataSource = ds;
    //        gvReceiptReversal.DataBind();
    //        gvReceiptReversal.UseAccessibleHeader = true;
    //        gvReceiptReversal.HeaderRow.TableSection = TableRowSection.TableHeader;
    //    }
    //    else
    //    {
    //        gvReceiptReversal.DataSource = null;
    //        gvReceiptReversal.DataBind();
    //    }
    //}
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        strSearch = txtReversalBy.Text;
        SearchType = ddlReversal.SelectedValue.ToString();
        SearchRecieptReversal(strSearch, SearchType);
        btnReverse.Visible = true;
    }


    private void SearchRecieptReversal(string searchTearm, string searchType)
    {
        // GoodReceiptManager obj = new GoodReceiptManager();
        goodsreceiptreversaldto.searchTearm = searchTearm;
        goodsreceiptreversaldto.searchType = searchType;
        DataSet ds = goodsreceiptreversalPresenter.GetReceiptReversalSearch(goodsreceiptreversaldto);//searchTearm, searchType
        if (Common.IsValidDataSet(ds))
        {
            gvReceiptReversal.DataSource = ds;
            gvReceiptReversal.DataBind();
        }
        else
        {
            gvReceiptReversal.DataSource = null;
            gvReceiptReversal.DataBind();
            uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
        }
    }

    private void fillWareHouseDropdown()
    {
        //  POManager obj = new POManager();
        foreach (GridViewRow row in gvReceiptReversal.Rows)
        {

            DropDownList dp1 = (DropDownList)row.FindControl("ddlWhereHouse");
            DataSet ds1 = goodsreceiptreversalPresenter.getWareHouse();
            if (ds1.Tables[0].Rows.Count > 0)
            {
                dp1.DataSource = ds1;
                dp1.DataTextField = "WareHouseName";
                dp1.DataValueField = "WHID";
                dp1.DataBind();
                dp1.Items.Insert(0, "Select");
            }

        }
    }
    protected void btnReverse_Click(object sender, EventArgs e)
    {
        int counter = 0;
        CheckBox chkbox = new CheckBox();
        int Rows = gvReceiptReversal.Rows.Count;
        int RowIndex = 0;
        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvReceiptReversal.Rows[i].FindControl("chboxGrid");

            if (chkbox.Checked)
            {
                RowIndex = i;
                counter++;

            }
        }

        if (counter < 1)
        {
            uscMsgBox1.AddMessage("Please Select Checkbox!!!", uscMsgBox.enmMessageType.Attention);
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Checkbox')", true);
            //btnSubmit.Visible = false;
        }

        else
        {

            if (btnReverse.Text == "Submit")
            {

                foreach (GridViewRow gv in gvReceiptReversal.Rows)
                {
                    CheckBox ck = (CheckBox)gv.FindControl("chboxGrid");

                    if (ck.Checked == true)
                    {
                        //Label lblPOReceiptID = (Label)gv.Cells[0].FindControl("lblPOReceiptID");
                        Label lblInvoiceNo = (Label)gv.Cells[0].FindControl("lblInvoiceNo");
                        Label lblInvoiceDate = (Label)gv.Cells[0].FindControl("lblInvoiceDate");
                        Label lblGResvDate = (Label)gv.Cells[0].FindControl("lblGResvDate");
                        Label lblPONumber = (Label)gv.Cells[1].FindControl("lblPONumber");

                        Label lblItemID = (Label)gv.Cells[2].FindControl("lblItemID");
                        Label lblDescription = (Label)gv.Cells[3].FindControl("lblDescription");
                        Label lblwarehouseID = (Label)gv.Cells[4].FindControl("lblwarehouseID");
                        Label lblUOMID = (Label)gv.Cells[5].FindControl("lblUOMID");
                        //Label lblQuantity = (Label)gv.Cells[6].FindControl("lblQuantity");
                        TextBox txtreverse = (TextBox)gv.Cells[7].FindControl("txtReverseQty");
                        Label lblPOReceiptID = (Label)gv.Cells[0].FindControl("lblPOReceiptID");

                        // POReceiptID = Convert.ToInt32(lblPOReceiptID.Text);
                        PONumber = lblPONumber.Text;
                        ItemID = lblItemID.Text;
                        Description = lblDescription.Text;
                        WareHouseID = lblwarehouseID.Text;
                        UOM = lblUOMID.Text;
                        InvoiceNo = lblInvoiceNo.Text;
                        InvoiceDate = lblInvoiceDate.Text;
                        GResvDate = lblGResvDate.Text;

                        // Quantity = lblQuantity.Text;
                        reverse = "-" + txtreverse.Text;

                        //SqlParameter[] param = new SqlParameter[9];
                        //param[0] = new SqlParameter("@PONumber", PONumber);
                        //param[1] = new SqlParameter("@PartNumber", ItemID);
                        //param[2] = new SqlParameter("@Description", Description);
                        //param[3] = new SqlParameter("@WareHouseNo", WareHouseID);
                        //param[4] = new SqlParameter("@UOM", UOM);
                        //param[5] = new SqlParameter("@ReversalQty", reverse);
                        //param[6] = new SqlParameter("@InvoiceNo", InvoiceNo);
                        //param[7] = new SqlParameter("@InvoiceDate", InvoiceDate);
                        //param[8] = new SqlParameter("@GResvDate", GResvDate);
                        //// param[6] = new SqlParameter("@POReceiptID", POReceiptID);

                        //DataSet ds = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GoodReciptReversal", param);
                        goodsreceiptreversaldto.PONumber = lblPONumber.Text;
                        goodsreceiptreversaldto.ItemID = lblItemID.Text;
                        goodsreceiptreversaldto.Description = lblDescription.Text;
                        goodsreceiptreversaldto.WHID = lblwarehouseID.Text;
                        goodsreceiptreversaldto.UOM = lblUOMID.Text;
                        goodsreceiptreversaldto.InvoiceNo = lblInvoiceNo.Text;
                        goodsreceiptreversaldto.InvoiceDate = lblInvoiceDate.Text;
                        goodsreceiptreversaldto.GResvDate = lblGResvDate.Text;
                        goodsreceiptreversaldto.reverse = "-" + txtreverse.Text;

                        int DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
                        goodsreceiptreversaldto.DealerID = Convert.ToInt32(DealerID);
                        goodsreceiptreversaldto.POReceiptID = lblPOReceiptID.Text;

                        DataSet ds = goodsreceiptreversalPresenter.GoodReciptReversal(goodsreceiptreversaldto);
                        DataSet ds1 = goodsreceiptreversalPresenter.GETMAP(goodsreceiptreversaldto);
                        if (ds != null)
                        {
                            uscMsgBox1.AddMessage("Goods Receipt Reversal Successfully!!!", uscMsgBox.enmMessageType.Success);
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Goods Receipt Reversal Successfully')", true);
                            gvReceiptReversal.DataSource = null;
                            gvReceiptReversal.DataBind();
                            btnReverse.Visible = false;
                        }
                        else
                        {
                            uscMsgBox1.AddMessage("Ooops some issue occured!!!", uscMsgBox.enmMessageType.Attention);
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error is occur')", true);
                            btnReverse.Visible = false;
                        }


                    }
                }
            }
        }
    }

    protected void gvReceiptReversal_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        decimal Stock;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            try
            {
                // fillWareHouseDropdown();
                Label lblwarehouseID = (Label)e.Row.FindControl("lblwarehouseID");
                Label lblItemID = (Label)e.Row.FindControl("lblItemID");
                Label lblStockQty = (Label)e.Row.FindControl("lblStockQty");

                DataSet dsStockQty = new DataSet();
                SqlParameter[] sp = new SqlParameter[2];
                sp[0] = new SqlParameter("@ItemID", lblItemID.Text);
                sp[1] = new SqlParameter("@WHID", lblwarehouseID.Text);
                dsStockQty = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_StockDispay", sp);
                if (dsStockQty.Tables[0].Rows.Count > 0)
                {
                    DataRow drStock = dsStockQty.Tables[0].Rows[0];
                    Stock = Convert.ToDecimal(drStock["Stock"].ToString());
                    lblStockQty.Text = Stock.ToString();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}