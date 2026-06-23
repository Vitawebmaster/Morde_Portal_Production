using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class StockAndSalesForDealers : System.Web.UI.Page
    {
        StockAndSalesForDealersDTO stockAndSalesForDealersDTO = new StockAndSalesForDealersDTO();
        StockAndSalesForDealersDataAccess stockAndSalesForDealersDataAccess = new StockAndSalesForDealersDataAccess();

        decimal total = 0;
        decimal total1 = 0;
        decimal total2 = 0;
        decimal total3 = 0;
        decimal total4 = 0;
        decimal total5 = 0;
        decimal total6 = 0;
        decimal total7 = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtFromDate.Text = DateTime.Now.AddDays(-7).ToString("dd MMM yyyy");
                txtToDate.Text = DateTime.Now.ToString("dd MMM yyyy");
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Stock And Sales Report";

                FillAllPageLoad();
                FillIteMDiscription_PageLoad();
            }
        }

        private void FillIteMDiscription_Division()
        {
            string did = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            stockAndSalesForDealersDTO.division = ddlProductDivision.SelectedValue.ToString();
            stockAndSalesForDealersDTO.dealerid = did;
            DataSet ds = stockAndSalesForDealersDataAccess.IteMDiscription(stockAndSalesForDealersDTO);
            if (Common.IsValidDataSet(ds))
            {
                txtProductDescription.DataSource = ds;
                txtProductDescription.DataTextField = "Description";
                txtProductDescription.DataValueField = "ItemID";
                txtProductDescription.DataBind();
            }
            else
            {
                txtProductDescription.DataSource = null;
                txtProductDescription.DataBind();
            }
        }

        private void FillIteMDiscription_PageLoad()
        {
            string did = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            stockAndSalesForDealersDTO.dealerid = did;
            DataSet ds = stockAndSalesForDealersDataAccess.GET_ItemDiscription(stockAndSalesForDealersDTO);
            if (Common.IsValidDataSet(ds))
            {
                txtProductDescription.DataSource = ds;
                txtProductDescription.DataTextField = "Description";
                txtProductDescription.DataValueField = "ItemID";
                txtProductDescription.DataBind();
            }
            else
            {
                txtProductDescription.DataSource = null;
                txtProductDescription.DataBind();
            }

        }

        private void FillAllPageLoad()
        {
            DataSet ds = stockAndSalesForDealersDataAccess.Productdivision();
            if (Common.IsValidDataSet(ds))
            {
                ddlProductDivision.DataSource = ds;
                ddlProductDivision.DataTextField = "Description";
                ddlProductDivision.DataValueField = "id";
                ddlProductDivision.DataBind();
            }
            else
            {
                ddlProductDivision.DataSource = null;
                ddlProductDivision.DataBind();
            }
        }

        protected void btnsearch_Click(object sender, EventArgs e)
        {
            FilterValues();
        }

        private void FilterValues()
        {
            string WhereText1 = "";
            string WhereText2 = "";
            string WhereText3 = "";
            string WhereText4 = "";
            string WhereText5 = "";
            string WhereText6 = "";
            string wherefromdate = "";
            string wheretodate = "";
            string WhereText7 = "";
            string WhereText8 = "";
            String WhereTextt2 = "";
            DataSet dsDetails = new DataSet();

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                wherefromdate = txtToDate.Text;
                wheretodate = txtFromDate.Text;
            }
            if (txtProductDescription.SelectedIndex >= 0)
            {
                if (txtProductDescription.SelectedValue != "0")
                {
                    WhereText6 += "and im.itemid='" + txtProductDescription.SelectedValue + "'";
                }
            }
            if (ddlProductDivision.SelectedIndex >= 0)
            {
                if (ddlProductDivision.SelectedValue != "0")
                {
                    WhereText7 += "and div.ID='" + ddlProductDivision.SelectedValue + "'";
                }
            }
            WhereText1 += " and dm.DealerID =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            WhereTextt2 += " " + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            #region OLD Query
            //string str = " WITH cte AS " +
            //            " ( " +
            //            " select " +
            //            " ROW_NUMBER() OVER (PARTITION BY sh.partNumber ORDER BY sh.WhenEntered DESC) AS rn,Im.ItemID,Im.Description,sh.stock [Opening Stock] " +
            //            " ,(select isnull(sum(ReceiptQty),0) from GoodsReceiptItem gri, GoodReceipt gr where gri.POReceiptID=gr.POReceiptID " +
            //            " and gri.ItemID=sh.PartNumber and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'  " +
            //            " and dm.DealerID=gr.DealerID) as [Reciept] " +

            //            " ,(select IsNull(sum(idm.InvoiceQty),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr " +
            //            " where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and im.ItemID=poi.ModelID " +
            //            " and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2' " +
            //            " and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'  " +
            //            " and dm.dealer_sap_id=Ihdr.payer) as [Stock In Transit] " +

            //            " ,sh.stock+(select isnull(sum(ReceiptQty),0) from GoodsReceiptItem gri, GoodReceipt gr where gri.POReceiptID=gr.POReceiptID " +
            //            " and gri.ItemID=sh.PartNumber)+(select IsNull(sum(idm.InvoiceQty),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr " +
            //            " where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and im.ItemID=poi.ModelID " +
            //            " and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2' " +
            //            " )as [Total Stock] " +

            //            " ,(select isnull(sum(convert(int,BilledQty)),0) from SalesOrderBillItems sob, SalesOrderBills sobill where sobill.BillId=sob.BillId and sob.itemId=im.ItemID " +
            //            " and Convert (varchar,sobill.BillDate,106) between '" + wheretodate + "'and '" + wherefromdate + "'  " +
            //            " and dm.DealerID=sobill.DealerID) as[Secondary Sale] " +

            //            //" ,sh.stock+(select isnull(sum(ReceiptQty),0) from GoodsReceiptItem gri, GoodReceipt gr where gri.POReceiptID=gr.POReceiptID " +
            //            //" and gri.ItemID=sh.PartNumber)+(select IsNull(sum(idm.InvoiceQty),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr " +
            //            //" where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and im.ItemID=poi.ModelID " +
            //            //" and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2' " +
            //            //" )-(select isnull(sum(convert(int,BilledQty)),0) from SalesOrderBillItems sob, SalesOrderBills sobill where sobill.BillId=sob.BillId and sob.itemId=im.ItemID " +
            //            //" ) as [Closing Stock] "
            //            " ,((sh.stock + (select isnull(sum(ReceiptQty), 0) from GoodsReceiptItem gri, GoodReceipt gr where gri.POReceiptID = gr.POReceiptID " +
            //            " and gri.ItemID = sh.PartNumber)+(select IsNull(sum(idm.InvoiceQty), 0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr " +
            //            " where idm.PortalPOItemNo = poi.POItemID and IHDR.InvoiceNo = idm.InvoiceNo and Ihdr.Payer = dm.Dealer_SAP_ID and im.ItemID = poi.ModelID " +
            //            " and(IsGoodsReceipt is NULL OR IsGoodsReceipt = 0) and Ihdr.InvoiceType = 'f2' " +
            //            " ))-(select isnull(sum(convert(int, BilledQty)), 0) from SalesOrderBillItems sob, SalesOrderBills sobill where sobill.BillId = sob.BillId and sob.itemId = im.ItemID " +
            //            " and Convert (varchar, sobill.BillDate,106) between '" + wheretodate + "'and '" + wherefromdate + "'  " +
            //            " and dm.DealerID = sobill.DealerID)) as [Closing Stock] " +


            //            " ,(select isnull(sum(soi.Quantity),0) as [Quantity] from SalesOrderItems soi, SalesOrder so where so.SalesOrderID=soi.SalesOrderID " +
            //            " and sh.PartNumber=soi.ModelID " +
            //            " and SalesOrderItemStatus is NULL" +
            //            " and Convert (varchar,so.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'  " +
            //            " ) as [Orders in Hand] " +

            //            //" ,(sh.stock+(select isnull(sum(ReceiptQty),0) from GoodsReceiptItem gri, GoodReceipt gr where gri.POReceiptID=gr.POReceiptID " +
            //            //" and gri.ItemID=sh.PartNumber)+(select IsNull(sum(idm.InvoiceQty),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr " +
            //            //" where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and im.ItemID=poi.ModelID " +
            //            //" and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2' " +
            //            //" )-(select isnull(sum(convert(int,BilledQty)),0) from SalesOrderBillItems sob, SalesOrderBills sobill where sobill.BillId=sob.BillId and sob.itemId=im.ItemID) " +
            //            //" -(select isnull(sum(soi.Quantity),0) as [Quantity] from SalesOrderItems soi, SalesOrder so where so.SalesOrderID=soi.SalesOrderID " +
            //            //" and sh.PartNumber=soi.ModelID " +
            //            //" and SalesOrderItemStatus is NULL " +
            //            //" )) as [Closing Stock as on] " +

            //            ",(((sh.stock + (select isnull(sum(ReceiptQty), 0) from GoodsReceiptItem gri, GoodReceipt gr where gri.POReceiptID = gr.POReceiptID " +
            //            " and gri.ItemID = sh.PartNumber)+(select IsNull(sum(idm.InvoiceQty), 0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr " +
            //            " where idm.PortalPOItemNo = poi.POItemID and IHDR.InvoiceNo = idm.InvoiceNo and Ihdr.Payer = dm.Dealer_SAP_ID and im.ItemID = poi.ModelID " +
            //            " and(IsGoodsReceipt is NULL OR IsGoodsReceipt = 0) and Ihdr.InvoiceType = 'f2' " +
            //            " ))-(select isnull(sum(convert(int, BilledQty)), 0) from SalesOrderBillItems sob, SalesOrderBills sobill where sobill.BillId = sob.BillId and sob.itemId = im.ItemID " +
            //            " and Convert (varchar, sobill.BillDate,106) between '" + wheretodate + "'and '" + wherefromdate + "'  " +
            //            " and dm.DealerID = sobill.DealerID))-(select isnull(sum(soi.Quantity), 0) as [Quantity] from SalesOrderItems soi, SalesOrder so where so.SalesOrderID = soi.SalesOrderID " +
            //            " and sh.PartNumber = soi.ModelID " +
            //            " and SalesOrderItemStatus is NULL " +
            //            " and Convert (varchar, so.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' ))as [Closing Stock as on] " +

            //            " from ItemMaster im, StockHisoty sh ,DealerMaster dm,SalesOrderItems soi, SalesOrder so, Division div, StateMaster sm,RegionStateMaster rsm,CityMaster cm,RegionMaster rm" +
            //            " where  " +
            //            " sh.DealerID =dm.DealerID " +
            //            " and sm.Region_Code = dm.RegionStateID " +
            //            " and sm.Region_Code = rsm.StateID " +
            //            " and rsm.ZoneID = rm.RegionID " +
            //            " and sm.Region_Code = cm.RegionCode and dm.DealerCity = cm.CityCode " +
            //            " and sh.partnumber = im.itemid " +
            //            " and im.Division = div.ID "
            //            + WhereText1 + WhereText6 + WhereText7 +
            //            //  " and (dm.ASM =2 or dm.ZSM=2  or dm.SE_OR_SSE=2 or dm.RSM=2) " +
            //            " ) " +
            //            " SELECT * " +
            //            " FROM cte " +
            //            " WHERE rn <2 ";
            #endregion

            #region Old Query
            //string str = "select im.ItemID, im.Description" +
            //            " ,ISNULL((select top 1 ISNULL (stock,0) from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc),0) as [Opening Stock] " +
            //            " ,(select isnull(sum(gri.ReceiptQty),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  where gri.POReceiptID=gr.POReceiptID  and gri.ItemID=dpa.ItemID and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dpa.DealerID=gr.DealerID) as [Reciept] " +
            //            " ,(select IsNull(sum(idm.InvoiceQty),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr  where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.dealer_sap_id=Ihdr.payer) as [Stock In Transit]" +
            //            " ,ISNULL((select top 1 ISNULL (stock,0) from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc)" +
            //            " +" +
            //            " (select isnull(sum(gri.ReceiptQty),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  where gri.POReceiptID=gr.POReceiptID  and gri.ItemID=dpa.ItemID and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dpa.DealerID=gr.DealerID)" +
            //            " +" +
            //            " (select IsNull(sum(idm.InvoiceQty),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr  where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.dealer_sap_id=Ihdr.payer),0) as [Total Stock]" +
            //            " ,(select isnull(sum(convert(int,sob.BilledQty)),0) from SalesOrderBillItems sob, SalesOrderBills sobill where sobill.BillId=sob.BillId and sob.itemId=im.ItemID  and Convert (varchar,sobill.BillDate,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.DealerID=sobill.DealerID) as[Secondary Sale]" +
            //            " ,ISNULL((((select top 1 stock from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc)" +
            //            " + (select isnull(sum(gri.ReceiptQty),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  where gri.POReceiptID=gr.POReceiptID  and gri.ItemID=dpa.ItemID and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dpa.DealerID=gr.DealerID)" +
            //            " + (select IsNull(sum(idm.InvoiceQty),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr  where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.dealer_sap_id=Ihdr.payer) )" +
            //            " -" +
            //            " ((select isnull(sum(convert(int,sob.BilledQty)),0) from SalesOrderBillItems sob, SalesOrderBills sobill where sobill.BillId=sob.BillId and sob.itemId=im.ItemID  and Convert (varchar,sobill.BillDate,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.DealerID=sobill.DealerID))),0) as [Closing Stock]" +
            //            " ,(select isnull(sum(soi.Quantity),0) as [Quantity] from SalesOrderItems soi, SalesOrder so where so.SalesOrderID=soi.SalesOrderID  and dpa.ItemID=soi.ModelID  and SalesOrderItemStatus is NULL and Convert (varchar,so.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "') as [Orders in Hand]" +
            //            " ,ISNULL(((((select top 1 stock from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc)" +
            //            " + (select isnull(sum(gri.ReceiptQty),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  where gri.POReceiptID=gr.POReceiptID  and gri.ItemID=dpa.ItemID and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dpa.DealerID=gr.DealerID)" +
            //            " + (select IsNull(sum(idm.InvoiceQty),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr  where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.dealer_sap_id=Ihdr.payer) )" +
            //            " -((select isnull(sum(convert(int,sob.BilledQty)),0) from SalesOrderBillItems sob, SalesOrderBills sobill where sobill.BillId=sob.BillId and sob.itemId=im.ItemID  and Convert (varchar,sobill.BillDate,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.DealerID=sobill.DealerID)))" +
            //            " -((select isnull(sum(soi.Quantity),0) as [Quantity] from SalesOrderItems soi, SalesOrder so where so.SalesOrderID=soi.SalesOrderID  and dpa.ItemID=soi.ModelID  and SalesOrderItemStatus is NULL and Convert (varchar,so.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'))),0) as [Closing Stock as on]" +
            //            " from DealerProductAllocation dpa, ItemMaster im, DealerMaster dm," +
            //            " Division div, " +
            //            " StateMaster sm," +
            //            " RegionStateMaster rsm," +
            //            " CityMaster cm," +
            //            " RegionMaster rm " +
            //            " where " +
            //            " dpa.ItemID=im.ItemID and dm.DealerID=dpa.DealerID" +
            //            " and sm.Region_Code = dm.RegionStateID  " +
            //            " and sm.Region_Code = rsm.StateID  " +
            //            " and rsm.ZoneID = rm.RegionID  " +
            //            " and sm.Region_Code = cm.RegionCode " +
            //            " and dm.DealerCity = cm.CityCode" +
            //            " and im.Division = div.ID" + WhereText1 + WhereText6 + WhereText7 +
            //            " order by dpa.ItemID";
            #endregion

            #region Old Query[20160519]
            //string str = "select im.ItemID, im.Description" +
            //            " ,ISNULL((select top 1 ISNULL (Convert(decimal(18,2),stock),0) from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc),0) as [Opening Stock] " +
            //            " ,(select isnull(sum(CONVERT(decimal(18,2),gri.ReceiptQty)),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  where gri.POReceiptID=gr.POReceiptID  and gri.ItemID=dpa.ItemID and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dpa.DealerID=gr.DealerID) as [Reciept] " +
            //            " ,(select IsNull(sum(CONVERT(decimal(18,2),idm.InvoiceQty)),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr  where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.dealer_sap_id=Ihdr.payer) as [Stock In Transit]" +
            //            " ,ISNULL((select top 1 ISNULL (Convert(decimal(18,2),stock),0) from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc)" +
            //            " +" +
            //            " (select isnull(sum(CONVERT(decimal(18,2),gri.ReceiptQty)),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  where gri.POReceiptID=gr.POReceiptID  and gri.ItemID=dpa.ItemID and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dpa.DealerID=gr.DealerID)" +
            //            " +" +
            //            " (select IsNull(sum(CONVERT(decimal(18,2),idm.InvoiceQty)),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr  where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.dealer_sap_id=Ihdr.payer),0) as [Total Stock]" +
            //            " ,(select isnull(sum(convert(decimal(18,2),sob.BilledQty)),0) from SalesOrderBillItems sob, SalesOrderBills sobill where sobill.BillId=sob.BillId and sob.itemId=im.ItemID  and Convert (varchar,sobill.BillDate,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.DealerID=sobill.DealerID) as[Secondary Sale]" +
            //            " ,ISNULL((((select top 1 ISNULL (Convert(decimal(18,2),stock),0) from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc)" +
            //            " + (select isnull(sum(CONVERT(decimal(18,2),gri.ReceiptQty)),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  where gri.POReceiptID=gr.POReceiptID  and gri.ItemID=dpa.ItemID and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dpa.DealerID=gr.DealerID)" +
            //            " + (select IsNull(sum(CONVERT(decimal(18,2),idm.InvoiceQty)),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr  where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.dealer_sap_id=Ihdr.payer) )" +
            //            " -" +
            //            " ((select isnull(sum(convert(decimal(18,2),sob.BilledQty)),0) from SalesOrderBillItems sob, SalesOrderBills sobill where sobill.BillId=sob.BillId and sob.itemId=im.ItemID  and Convert (varchar,sobill.BillDate,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.DealerID=sobill.DealerID))),0) as [Closing Stock]" +
            //            " ,(select isnull(sum(soi.Quantity),0) as [Quantity] from SalesOrderItems soi, SalesOrder so where so.SalesOrderID=soi.SalesOrderID  and dpa.ItemID=soi.ModelID  and SalesOrderItemStatus is NULL and Convert (varchar,so.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "') as [Orders in Hand]" +
            //            " ,ISNULL(((((select top 1 ISNULL (Convert(decimal(18,2),stock),0) from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc)" +
            //            " + (select isnull(sum(CONVERT(decimal(18,2),gri.ReceiptQty)),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  where gri.POReceiptID=gr.POReceiptID  and gri.ItemID=dpa.ItemID and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dpa.DealerID=gr.DealerID)" +
            //            " + (select IsNull(sum(CONVERT(decimal(18,2),idm.InvoiceQty)),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr  where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.dealer_sap_id=Ihdr.payer) )" +
            //            " -((select isnull(sum(convert(decimal(18,2),sob.BilledQty)),0) from SalesOrderBillItems sob, SalesOrderBills sobill where sobill.BillId=sob.BillId and sob.itemId=im.ItemID  and Convert (varchar,sobill.BillDate,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.DealerID=sobill.DealerID)))" +
            //            " -((select isnull(sum(soi.Quantity),0) as [Quantity] from SalesOrderItems soi, SalesOrder so where so.SalesOrderID=soi.SalesOrderID  and dpa.ItemID=soi.ModelID  and SalesOrderItemStatus is NULL and Convert (varchar,so.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'))),0) as [Closing Stock as on]" +
            //            " from DealerProductAllocation dpa, ItemMaster im, DealerMaster dm," +
            //            " Division div, " +
            //            " StateMaster sm," +
            //            " RegionStateMaster rsm," +
            //            " CityMaster cm," +
            //            " RegionMaster rm " +
            //            " where " +
            //            " dpa.ItemID=im.ItemID and dm.DealerID=dpa.DealerID" +
            //            " and sm.Region_Code = dm.RegionStateID  " +
            //            " and sm.Region_Code = rsm.StateID  " +
            //            " and rsm.ZoneID = rm.RegionID  " +
            //            " and sm.Region_Code = cm.RegionCode " +
            //            " and dm.DealerCity = cm.CityCode" +
            //            " and im.Division = div.ID" + WhereText1 + WhereText6 + WhereText7 +
            //            " order by dpa.ItemID";
            #endregion

            #region New Query[20160714]
            string str =    " select im.ItemID , im.Description ,ISNULL((select top 1 ISNULL (Convert(decimal(18,2),stock),0) from StockHisoty " +
                            " where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                            " and PartNumber=dpa.ItemID and DealerID=dm.DealerID  " +
                            " order by WhenEntered desc),0 ) as [Opening Stock]  , " +
                            " (select isnull(sum(CONVERT(decimal(18,2),gri.ReceiptQty)),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  " +
                            " where gri.POReceiptID=gr.POReceiptID  and im.ItemID=gri.ItemID and im.ItemID=dpa.ItemID " +
                            " and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                            " and dpa.DealerID=gr.DealerID and dpa.Dealerid=" + WhereTextt2 +
                            " ) as [Reciept] " +                         
                            " ,(select IsNull(sum(CONVERT(decimal(18,2),idm.InvoiceQty)),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr  " +
                            " where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and dpa.ItemID=poi.ModelID  " +
                            " and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  " +
                            " and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                            " and dm.dealer_sap_id=Ihdr.payer) " +
                            " as [Stock In Transit] , " +                          
                            " ISNULL((select top 1 ISNULL (Convert(decimal(18,2),stock),0) " +
                            " from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                            " and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc) " +
                            " + " +                         
                            " (select isnull(sum(CONVERT(decimal(18,2),gri.ReceiptQty)),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  " +
                            " where gri.POReceiptID=gr.POReceiptID  and im.ItemID=gri.ItemID and im.ItemID=dpa.ItemID " +
                            " and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                            " and dpa.DealerID=gr.DealerID and dpa.Dealerid=" + WhereTextt2 +
                            " ) " +
                            "+ " +
                            " (select IsNull(sum(CONVERT(decimal(18,2),idm.InvoiceQty)),0) " +
                            " from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr " +
                            " where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID " +
                            " and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  " +
                            " and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                            "  and dm.dealer_sap_id=Ihdr.payer),0) " +
                            " as [Total Stock] , " +
                            " (select isnull(sum(convert(decimal(18,2),sob.BilledQty)),0) " +
                            " from SalesOrderBillItems sob, SalesOrderBills sobill where sobill.BillId=sob.BillId and sob.itemId=im.ItemID " +
                            " and Convert (varchar,sobill.BillDate,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                            " and dm.DealerID=sobill.DealerID) as[Secondary Sale] , " +
                            " ISNULL((( " +
                            " ISNULL((select top 1 ISNULL (Convert(decimal(18,2),stock),0) " +
                            " from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                            " and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc) " +
                            " + " +                         
                            " (select isnull(sum(CONVERT(decimal(18,2),gri.ReceiptQty)),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  " +
                            " where gri.POReceiptID=gr.POReceiptID  and im.ItemID=gri.ItemID and im.ItemID=dpa.ItemID " +
                            " and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                            " and dpa.DealerID=gr.DealerID and dpa.Dealerid=" + WhereTextt2 +
                            " )" +
                            " + " +
                            " (select IsNull(sum(CONVERT(decimal(18,2),idm.InvoiceQty)),0) " +
                            " from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr " +
                            " where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID " +
                            " and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  " +
                            " and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                            " and dm.dealer_sap_id=Ihdr.payer),0) ) " +
                            " - " +
                            " ((select isnull(sum(convert(decimal(18,2),sob.BilledQty)),0) from SalesOrderBillItems sob, SalesOrderBills sobill " +
                            " where sobill.BillId=sob.BillId and sob.itemId=im.ItemID  and Convert (varchar,sobill.BillDate,106) " +
                            "  between '" + wheretodate + "'and '" + wherefromdate + "' " +
                            " and dm.DealerID=sobill.DealerID))),0) as [Closing Stock] , " +                         
                            " (select isnull(sum(soi.Quantity),0) as [Quantity] from SalesOrderItems soi, SalesOrder so " +
                            " where so.SalesOrderID=soi.SalesOrderID  and dpa.ItemID=soi.ModelID  and SalesOrderItemStatus is NULL " +
                            " and Convert (varchar,so.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                            " ) as [Orders in Hand] , " +
                            " ISNULL(((ISNULL(((" +
                            " ISNULL((select top 1 ISNULL (Convert(decimal(18,2),stock),0) " +
                            " from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                            " and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc) " +
                            " + " +                           
                            " (select isnull(sum(CONVERT(decimal(18,2),gri.ReceiptQty)),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  " +
                            " where gri.POReceiptID=gr.POReceiptID  and im.ItemID=gri.ItemID and im.ItemID=dpa.ItemID " +
                            " and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                            "  and dpa.DealerID=gr.DealerID and dpa.Dealerid=" + WhereTextt2 +
                            " ) " +
                            " + " +
                            " (select IsNull(sum(CONVERT(decimal(18,2),idm.InvoiceQty)),0) " +
                            " from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr " +
                            " where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID " +
                            " and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  " +
                            " and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                            " and dm.dealer_sap_id=Ihdr.payer),0) ) " +
                            " - " +
                            " ((select isnull(sum(convert(decimal(18,2),sob.BilledQty)),0) from SalesOrderBillItems sob, SalesOrderBills sobill " +
                            " where sobill.BillId=sob.BillId and sob.itemId=im.ItemID  and Convert (varchar,sobill.BillDate,106) " +
                            " between '" + wheretodate + "'and '" + wherefromdate + "' " +
                            "   and dm.DealerID=sobill.DealerID))),0)) " +
                            " - " +
                            " ((select isnull(sum(soi.Quantity),0) as [Quantity] from SalesOrderItems soi, SalesOrder so " +
                            " where so.SalesOrderID=soi.SalesOrderID  and dpa.ItemID=soi.ModelID  and SalesOrderItemStatus is NULL " +
                            " and Convert (varchar,so.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                            " ))),0) as [Closing Stock as on] " +
                            " from DealerProductAllocation dpa, ItemMaster im, DealerMaster dm, Division div,  " +
                            " StateMaster sm, RegionStateMaster rsm, CityMaster cm, RegionMaster rm  " +
                            " where  dpa.ItemID=im.ItemID and dm.DealerID=dpa.DealerID and sm.Region_Code = dm.RegionStateID   " +
                            " and sm.Region_Code = rsm.StateID   and rsm.ZoneID = rm.RegionID   and sm.Region_Code = cm.RegionCode  " +
                            " and dm.DealerCity = cm.CityCode and im.Division = div.ID   " + WhereText1 + WhereText6 + WhereText7 +
                            " order by dpa.ItemID ";
            #endregion

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvStockAndSalesDealers.DataSource = dsDetails;
                gvStockAndSalesDealers.DataBind();
            }
            else
            {
                gvStockAndSalesDealers.DataSource = null;
                gvStockAndSalesDealers.DataBind();
            }
        }

        protected void btnclear_Click(object sender, EventArgs e)
        {
            txtProductDescription.SelectedIndex = -1;
            gvStockAndSalesDealers.DataSource = null;
            gvStockAndSalesDealers.DataBind();
        }

        protected void ddlProductDivision_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtProductDescription.Items.Clear();
            if (ddlProductDivision.SelectedValue != "0")
            {
                FillIteMDiscription_Division();
            }
            else
            {
                FillIteMDiscription_PageLoad();
            }
        }

        protected void gvStockAndSalesDealers_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                total += decimal.Round(Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Opening Stock")), 0);
                total1 += decimal.Round(Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Reciept")), 0);
                total2 += decimal.Round(Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Stock In Transit")), 0);
                total3 += decimal.Round(Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Total Stock")), 0);
                total4 += decimal.Round(Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Secondary Sale")), 0);
                total5 += decimal.Round(Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Closing Stock")), 0);
                total6 += decimal.Round(Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Orders in Hand")), 0);
                total7 += decimal.Round(Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Closing Stock as on")), 0);
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                Label lblOpeningStock_ = (Label)e.Row.FindControl("lblOpening_Stock_");
                Label lblReceipts_ = (Label)e.Row.FindControl("lbl_Receipts_");
                Label lblStockInTransit_ = (Label)e.Row.FindControl("lbl_StockInTransit_");
                Label lblTotalStock_ = (Label)e.Row.FindControl("lbl_TotalStock_");
                Label lblSecondarySale_ = (Label)e.Row.FindControl("lbl_SecondarySale_");
                Label lblClosingStock_ = (Label)e.Row.FindControl("lbl_ClosingStock_");
                Label lblOrdersinHand_ = (Label)e.Row.FindControl("lbl_OrdersinHand_");
                Label lblClosingStockon_ = (Label)e.Row.FindControl("lbl_ClosingStockon_");

                lblOpeningStock_.Text = total.ToString();
                lblReceipts_.Text = total1.ToString();
                lblStockInTransit_.Text = total2.ToString();
                lblTotalStock_.Text = total3.ToString();
                lblSecondarySale_.Text = total4.ToString();
                lblClosingStock_.Text = total5.ToString();
                lblOrdersinHand_.Text = total6.ToString();
                lblClosingStockon_.Text = total7.ToString();
            }
        }
    }
}