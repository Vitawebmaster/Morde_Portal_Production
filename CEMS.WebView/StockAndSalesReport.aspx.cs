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
    public partial class StockAndSalesReport : System.Web.UI.Page
    {
        StockAndSalesReportDTO stockAndSalesReportDTO = new StockAndSalesReportDTO();
        StockAndSalesReportDataAccess stockAndSalesReportDataAccess = new StockAndSalesReportDataAccess();

        int total = 0;
        int total1 = 0;
        int total2 = 0;
        int total3 = 0;
        int total4 = 0;
        int total5 = 0;
        int total6 = 0;
        int total7 = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtFromDate.Text = DateTime.Now.AddDays(-7).ToString("dd MMM yyyy");
                txtToDate.Text = DateTime.Now.ToString("dd MMM yyyy");
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Stock And Sales Report";

                //  Filldistrubutor();


                Filldistrubutor();

                FillAllDropdown();
                FillProductCategory();
                FillProductdivision();
                FillDesignation();

                ddlDesignation.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
                FillDDEmployee();


                ddlAsm.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

                FillDDEmployeeuser();
                // ddlRegion.SelectedValue= Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Zone"];

                
            }
        }
        private void FillBindstateRegion()
        {
            DataSet ds = new DataSet();
            string uid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            stockAndSalesReportDTO.userid = uid;
            stockAndSalesReportDTO.zoneid = ddlRegion.SelectedValue.ToString();
            ds = stockAndSalesReportDataAccess.AllstateRegion(stockAndSalesReportDTO);//SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMSRevamp_POMaster");
            if (ds.Tables[0].Rows.Count > 0)
            {

                ddlstate.DataSource = ds.Tables[0]; ;
                ddlstate.DataTextField = "State";
                ddlstate.DataValueField = "Region_Code";
                ddlstate.DataBind();


            }
            else
            {
                ddlstate.DataSource = null;
                ddlstate.DataBind();
            }

            if (ds.Tables[1].Rows.Count > 0)
            {

                ddlDealer.DataSource = ds.Tables[1]; ;
                ddlDealer.DataTextField = "DealerName";
                ddlDealer.DataValueField = "DealerID";
                ddlDealer.DataBind();


            }
            else
            {
                ddlDealer.DataSource = null;
                ddlDealer.DataBind();
            }
        }
        private void FillDesignation()
        {
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            stockAndSalesReportDTO.desinationId = DID;
            DataSet ds = stockAndSalesReportDataAccess.FillDesignation(stockAndSalesReportDTO);
            if (Common.IsValidDataSet(ds))
            {
                ddlDesignation.DataSource = ds;
                ddlDesignation.DataTextField = "Designations";
                ddlDesignation.DataValueField = "DesignationID";
                ddlDesignation.DataBind();
            }
            else
            {
                ddlDesignation.DataSource = null;
                ddlDesignation.DataBind();
            }

        }

        private void FillIteMDiscription_Division()
        {

            stockAndSalesReportDTO.division = ddlProductDivision.SelectedValue.ToString();
            DataSet ds = stockAndSalesReportDataAccess.IteMDiscription(stockAndSalesReportDTO);
            if (Common.IsValidDataSet(ds))
            {
                txtProductDescription.DataSource = ds;
                txtProductDescription.DataTextField = "ItemNo";
                txtProductDescription.DataValueField = "ItemID";
                txtProductDescription.DataBind();
            }
            else
            {
                txtProductDescription.DataSource = null;
                txtProductDescription.DataBind();
            }

        }

       
        private void FillAllDropdown()
        {
            DataSet ds = new DataSet();
            string uid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            stockAndSalesReportDTO.userid = uid;

            ds = stockAndSalesReportDataAccess.AllDropdown(stockAndSalesReportDTO);//SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMSRevamp_POMaster");
            if (ds.Tables[0].Rows.Count > 0)
            {

                ddlRegion.DataSource = ds.Tables[0]; ;
                ddlRegion.DataTextField = "RegionName";
                ddlRegion.DataValueField = "RegionID";
                ddlRegion.DataBind();


            }
            else
            {
                ddlRegion.DataSource = null;
                ddlRegion.DataBind();
            }

            if (ds.Tables[1].Rows.Count > 0)
            {

                ddlstate.DataSource = ds.Tables[1]; ;
                ddlstate.DataTextField = "State";
                ddlstate.DataValueField = "Region_Code";
                ddlstate.DataBind();


            }
            else
            {
                ddlstate.DataSource = null;
                ddlstate.DataBind();
            }

            if (ds.Tables[2].Rows.Count > 0)
            {

                ddlDealer.DataSource = ds.Tables[2]; ;
                ddlDealer.DataTextField = "DealerName";
                ddlDealer.DataValueField = "DealerID";
                ddlDealer.DataBind();


            }
            else
            {
                ddlDealer.DataSource = null;
                ddlDealer.DataBind();
            }

            if (ds.Tables[3].Rows.Count > 0)
            {

                txtProductDescription.DataSource = ds.Tables[3]; ;
                txtProductDescription.DataTextField = "ItemNo";
                txtProductDescription.DataValueField = "ItemID";
                txtProductDescription.DataBind();


            }
            else
            {
                txtProductDescription.DataSource = null;
                txtProductDescription.DataBind();
            }





        }
        private void FillDDEmployee()
        {
            DataSet ds = stockAndSalesReportDataAccess.FillDDEmployee(ddlDesignation.SelectedValue);
            if (Common.IsValidDataSet(ds))
            {
                ddlAsm.DataSource = ds;
                ddlAsm.DataTextField = "Name";
                ddlAsm.DataValueField = "UserID";
                ddlAsm.DataBind();
            }
            else
            {
                ddlAsm.DataSource = null;
                ddlAsm.DataBind();
            }



        }
        private void FillDDEmployeeuser()
        {
            DataSet ds = stockAndSalesReportDataAccess.FillDDUser(ddlAsm.SelectedValue);
            if (Common.IsValidDataSet(ds))
            {
                ddlSSE.DataSource = ds;
                ddlSSE.DataTextField = "UserName";
                ddlSSE.DataValueField = "UserID";
                ddlSSE.DataBind();
            }
            else
            {
                ddlSSE.DataSource = null;
                ddlSSE.DataBind();
            }

        }

        private void FillAllDropdown_ByState()
        {

            DataSet ds = new DataSet();
            stockAndSalesReportDTO.StateID = ddlstate.SelectedValue.ToString();
            ds = stockAndSalesReportDataAccess.AllDropdown_Bydealer(stockAndSalesReportDTO);



            //if (ds.Tables[0].Rows.Count > 0)
            //{

            //    ddlAsm.DataSource = ds.Tables[0]; ;
            //    ddlAsm.DataTextField = "Name";
            //    ddlAsm.DataValueField = "UserID";
            //    ddlAsm.DataBind();


            //}
            //else
            //{
            //    ddlAsm.DataSource = null;
            //    ddlAsm.DataBind();
            // }

            if (ds.Tables[0].Rows.Count > 0)
            {

                ddlDealer.DataSource = ds.Tables[0];
                ddlDealer.DataTextField = "DealerName";
                ddlDealer.DataValueField = "DealerID";
                ddlDealer.DataBind();


            }
            else
            {
                ddlDealer.DataSource = null;
                ddlDealer.DataBind();
            }

            //if (ds.Tables[2].Rows.Count > 0)
            //{

            //    ddlSSE.DataSource = ds.Tables[2]; ;
            //    ddlSSE.DataTextField = "Name";
            //    ddlSSE.DataValueField = "UserID";
            //    ddlSSE.DataBind();


            //}
            //else
            //{
            //    ddlSSE.DataSource = null;
            //    ddlSSE.DataBind();
            //}

        }
        private void Filldistrubutor()
        {

            stockAndSalesReportDTO.DealerCity = ddlLocation.SelectedValue.ToString();
            string uid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            stockAndSalesReportDTO.userid = uid;
            DataSet ds = stockAndSalesReportDataAccess.distrubutor(stockAndSalesReportDTO);
            if (Common.IsValidDataSet(ds))
            {
                ddlDealer.DataSource = ds;
                ddlDealer.DataTextField = "DealerName";
                ddlDealer.DataValueField = "DealerID";
                ddlDealer.DataBind();
            }
            else
            {
                ddlDealer.DataSource = null;
                ddlDealer.DataBind();
            }

        }

        private void FillProductCategory()
        {

            DataSet ds = stockAndSalesReportDataAccess.ProductCategory();
            if (Common.IsValidDataSet(ds))
            {
                ddlProductCategory.DataSource = ds;
                ddlProductCategory.DataTextField = "MaterialGroup";
                ddlProductCategory.DataValueField = "id";
                ddlProductCategory.DataBind();
            }
            else
            {
                ddlProductCategory.DataSource = null;
                ddlProductCategory.DataBind();
            }

        }

        private void FillProductdivision()
        {

            DataSet ds = stockAndSalesReportDataAccess.Productdivision();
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

        private void FillState()
        {
            DataSet ds = stockAndSalesReportDataAccess.State();
            if (Common.IsValidDataSet(ds))
            {
                ddlstate.DataSource = ds;
                ddlstate.DataTextField = "State";
                ddlstate.DataValueField = "Region_Code";
                ddlstate.DataBind();
            }
            else
            {
                ddlstate.DataSource = null;
                ddlstate.DataBind();
            }

        }

        private void FillCity(string StateRegionCode, string userid)
        {
            DataSet ds1 = new DataSet();
            ds1 = stockAndSalesReportDataAccess.FillCity(StateRegionCode, userid);
            if (Common.IsValidDataSet(ds1))
            {
                ddlLocation.DataSource = ds1.Tables[0];
                ddlLocation.DataTextField = "Name";
                ddlLocation.DataValueField = "CityCode";
                ddlLocation.DataBind();
            }
            else
            {
                ddlLocation.DataSource = null;
                ddlLocation.DataBind();
            }


        }

        private void FillASM()
        {
            //stockAndSalesReportDTO.dealerid = ddlDealer.SelectedValue.ToString();
            //DataSet ds = stockAndSalesReportDataAccess.ASM(stockAndSalesReportDTO);
            //if (Common.IsValidDataSet(ds))
            //{
            //    ddlAsm.DataSource = ds;
            //    ddlAsm.DataTextField = "Name";
            //    ddlAsm.DataValueField = "userid";
            //    ddlAsm.DataBind();
            //}
            //else
            //{
            //    ddlAsm.DataSource = null;
            //    ddlAsm.DataBind();
            //}

        }

        private void FillSE_SSE()
        {
            //stockAndSalesReportDTO.userid = ddlAsm.SelectedValue.ToString();
            //DataSet ds = stockAndSalesReportDataAccess.SE_SSE(stockAndSalesReportDTO);
            //if (Common.IsValidDataSet(ds))
            //{
            //    ddlSSE.DataSource = ds;
            //    ddlSSE.DataTextField = "UserName";
            //    ddlSSE.DataValueField = "UserID";
            //    ddlSSE.DataBind();
            //}
            //else
            //{
            //    ddlSSE.DataSource = null;
            //    ddlSSE.DataBind();
            //}

        }

        private void FillSE_SSE_Dealer()
        {
            stockAndSalesReportDTO.dealerid = ddlDealer.SelectedValue.ToString();
            DataSet ds = stockAndSalesReportDataAccess.SE_SSE_Dealer(stockAndSalesReportDTO);
            if (Common.IsValidDataSet(ds))
            {
                ddlSSE.DataSource = ds;
                ddlSSE.DataTextField = "Name";
                ddlSSE.DataValueField = "UserID";
                ddlSSE.DataBind();
            }
            else
            {
                ddlSSE.DataSource = null;
                ddlSSE.DataBind();
            }

        }


        protected void ddlDealer_SelectedIndexChanged(object sender, EventArgs e)
        {

            ddlDesignation.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            FillDDEmployee();


            ddlAsm.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

            FillDDEmployeeuser();




            //if (ddlDealer.SelectedValue == "1")
            //{
            //    ddlAsm.Enabled = true;

            //}
            //else
            //{
            //    ddlAsm.Enabled = false;
            //    ddlSSE.SelectedIndex = -1;
            //    ddlSSE.Items.Clear();
            //    FillSE_SSE_Dealer();
            //}
        }

        protected void ddlAsm_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlSSE.SelectedIndex = -1;
            ddlSSE.Items.Clear();

            FillDDEmployeeuser();

        }

        protected void ddlstate_SelectedIndexChanged(object sender, EventArgs e)
        {

            ddlDesignation.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            FillDDEmployee();


            ddlAsm.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

            FillDDEmployeeuser();




            ddlLocation.Items.Clear();
            if (ddlstate.SelectedIndex != 0)
            {
                FillCity(ddlstate.SelectedValue.ToString(), Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
                FillAllDropdown_ByState();


            }

        }

        protected void ddlLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlDesignation.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            FillDDEmployee();


            ddlAsm.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

            FillDDEmployeeuser();




            if (ddlLocation.SelectedIndex != 0)
            {
                Filldistrubutor();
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
            DataSet dsDetails = new DataSet();

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                wherefromdate = txtToDate.Text;
                wheretodate = txtFromDate.Text;
            }
            if (ddlDealer.SelectedIndex >= 0)
            {
                if (ddlDealer.SelectedValue != "0")
                {


                    WhereText1 += " and dm.DealerID='" + ddlDealer.SelectedValue.ToString() + "' ";



                }

            }

            if (ddlLocation.SelectedIndex >= 0)
            {
                if (ddlLocation.SelectedValue != "0")
                {

                    WhereText2 += " and cm.CityCode='" + ddlLocation.SelectedValue.ToString() + "' ";



                }

            }

            if (ddlstate.SelectedIndex >= 0)
            {
                if (ddlstate.SelectedValue != "0")
                {

                    WhereText3 += " and sm.Region_Code='" + ddlstate.SelectedValue + "' ";

                }

            }



            if (ddlDesignation.SelectedValue == "5")
            {
                if (ddlSSE.SelectedIndex > 0)
                {

                    WhereText5 += " and dm.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";


                }
                else
                {

                    WhereText4 += " and dm.asm='" + ddlAsm.SelectedValue + "' ";


                }
            }

            else if (ddlDesignation.SelectedValue == "1")
            {
                if (ddlSSE.SelectedIndex > 0)
                {

                    WhereText5 += " and dm.RSM='" + ddlSSE.SelectedValue + "' ";


                }
                else
                {

                    WhereText4 += " ";


                }
            }

            else if (ddlDesignation.SelectedValue == "14")
            {
                if (ddlSSE.SelectedIndex > 0)
                {

                    WhereText5 += " and dm.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";


                }
                else
                {

                    WhereText4 += " and dm.asm='" + ddlAsm.SelectedValue + "' ";


                }
            }
            else if (ddlDesignation.SelectedValue == "2")
            {
                if (ddlSSE.SelectedIndex > 0)
                {

                    WhereText5 += " and dm.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";


                }
                else
                {

                    WhereText4 += " and dm.asm='" + ddlAsm.SelectedValue + "' ";


                }
            }

            else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
            {

                WhereText4 += " and dm.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";


            }
            else
            {
                int count = 0;
            }




            if (txtProductDescription.SelectedIndex >= 0)
            {
                if (txtProductDescription.SelectedValue != "0")
                {

                    WhereText6 += " and im.itemid='" + txtProductDescription.SelectedValue + "' ";



                }

            }
            if (ddlProductDivision.SelectedIndex >= 0)
            {
                if (ddlProductDivision.SelectedValue != "0")
                {

                    WhereText7 += " and div.ID='" + ddlProductDivision.SelectedValue + "' ";



                }

            }

            if (ddlRegion.SelectedIndex >= 0)
            {
                if (ddlRegion.SelectedValue != "0")
                {

                    WhereText8 += " and rm.RegionID='" + ddlRegion.SelectedValue + "' ";



                }

            }


            #region Old Query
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

            //            " , sh.stock+((select isnull(sum(ReceiptQty), 0) from GoodsReceiptItem gri, GoodReceipt gr "+
            //            " where gri.POReceiptID = gr.POReceiptID  and gri.ItemID = sh.PartNumber " +
            //            " and Convert(varchar, gri.WhenEntered, 106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
            //            " and dm.DealerID = gr.DealerID))+ " +
            //            "  ((select IsNull(sum(idm.InvoiceQty), 0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr " +
            //            " where idm.PortalPOItemNo = poi.POItemID and IHDR.InvoiceNo = idm.InvoiceNo and Ihdr.Payer = dm.Dealer_SAP_ID " +
            //            " and im.ItemID = poi.ModelID  and(IsGoodsReceipt is NULL OR IsGoodsReceipt = 0) and Ihdr.InvoiceType = 'f2' " +
            //            " and Convert (varchar, idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
            //            " and dm.dealer_sap_id = Ihdr.payer) ) " +
            //            " as [Total Stock] " +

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
            //            + WhereText1 + WhereText2 + WhereText3 + WhereText4 + WhereText5 + WhereText6 + WhereText7 + WhereText8 +
            //            //  " and (dm.ASM =2 or dm.ZSM=2  or dm.SE_OR_SSE=2 or dm.RSM=2) " +
            //            " ) " +
            //            " SELECT * " +
            //            " FROM cte " +
            //            " WHERE rn <2 ";

            #endregion

            #region New Query

            //string str = " select im.ItemID, im.Description " +
            //        " ,ISNULL((select top 1 ISNULL (Convert(decimal(18,2),stock),0) from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc),0) as [Opening Stock] " +
            //        " ,(select isnull(sum(CONVERT(decimal(18,2),gri.ReceiptQty)),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  where gri.POReceiptID=gr.POReceiptID  and gri.ItemID=dpa.ItemID and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dpa.DealerID=gr.DealerID) as [Reciept] " +
            //        " ,(select IsNull(sum(CONVERT(decimal(18,2),idm.InvoiceQty)),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr  where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.dealer_sap_id=Ihdr.payer) as [Stock In Transit] " +
            //        " ,ISNULL((select top 1 ISNULL (Convert(decimal(18,2),stock),0) from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc) " +
            //        " + " +
            //        " (select isnull(sum(CONVERT(decimal(18,2),gri.ReceiptQty)),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  where gri.POReceiptID=gr.POReceiptID  and gri.ItemID=dpa.ItemID and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dpa.DealerID=gr.DealerID) " +
            //        " + " +
            //        " (select IsNull(sum(CONVERT(decimal(18,2),idm.InvoiceQty)),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr  where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.dealer_sap_id=Ihdr.payer),0) as [Total Stock] " +
            //        " ,(select isnull(sum(convert(decimal(18,2),sob.BilledQty)),0) from SalesOrderBillItems sob, SalesOrderBills sobill where sobill.BillId=sob.BillId and sob.itemId=im.ItemID  and Convert (varchar,sobill.BillDate,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.DealerID=sobill.DealerID) as[Secondary Sale] " +
            //        " ,ISNULL((((select top 1 ISNULL (Convert(decimal(18,2),stock),0) from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc) " +
            //        " + (select isnull(sum(CONVERT(decimal(18,2),gri.ReceiptQty)),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  where gri.POReceiptID=gr.POReceiptID  and gri.ItemID=dpa.ItemID and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dpa.DealerID=gr.DealerID) " +
            //        " + (select IsNull(sum(CONVERT(decimal(18,2),idm.InvoiceQty)),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr  where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.dealer_sap_id=Ihdr.payer) ) " +
            //        " - " +
            //        " ((select isnull(sum(convert(decimal(18,2),sob.BilledQty)),0) from SalesOrderBillItems sob, SalesOrderBills sobill where sobill.BillId=sob.BillId and sob.itemId=im.ItemID  and Convert (varchar,sobill.BillDate,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.DealerID=sobill.DealerID))),0) as [Closing Stock] " +
            //        " ,(select isnull(sum(soi.Quantity),0) as [Quantity] from SalesOrderItems soi, SalesOrder so where so.SalesOrderID=soi.SalesOrderID  and dpa.ItemID=soi.ModelID  and SalesOrderItemStatus is NULL and Convert (varchar,so.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "') as [Orders in Hand] " +
            //        " ,ISNULL(((((select top 1 ISNULL (Convert(decimal(18,2),stock),0) from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc) " +
            //        " + (select isnull(sum(CONVERT(decimal(18,2),gri.ReceiptQty)),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  where gri.POReceiptID=gr.POReceiptID  and gri.ItemID=dpa.ItemID and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dpa.DealerID=gr.DealerID) " +
            //        " + (select IsNull(sum(CONVERT(decimal(18,2),idm.InvoiceQty)),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr  where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.dealer_sap_id=Ihdr.payer) ) " +
            //        " -((select isnull(sum(convert(decimal(18,2),sob.BilledQty)),0) from SalesOrderBillItems sob, SalesOrderBills sobill where sobill.BillId=sob.BillId and sob.itemId=im.ItemID  and Convert (varchar,sobill.BillDate,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.DealerID=sobill.DealerID))) " +
            //        " -((select isnull(sum(soi.Quantity),0) as [Quantity] from SalesOrderItems soi, SalesOrder so where so.SalesOrderID=soi.SalesOrderID  and dpa.ItemID=soi.ModelID  and SalesOrderItemStatus is NULL and Convert (varchar,so.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'))),0) as [Closing Stock as on] " +
            //        " from DealerProductAllocation dpa, ItemMaster im, DealerMaster dm, " +
            //        " Division div, " +
            //        " StateMaster sm," +
            //        " RegionStateMaster rsm," +
            //        " CityMaster cm," +
            //        " RegionMaster rm " +
            //        " where " +
            //        " dpa.ItemID=im.ItemID and dm.DealerID=dpa.DealerID " +
            //        " and sm.Region_Code = dm.RegionStateID  " +
            //        " and sm.Region_Code = rsm.StateID  " +
            //        " and rsm.ZoneID = rm.RegionID  " +
            //        " and sm.Region_Code = cm.RegionCode " +
            //        " and dm.DealerCity = cm.CityCode " +
            //        " and im.Division = div.ID " + WhereText1 + WhereText2 + WhereText3 + WhereText4 + WhereText5 + WhereText6 + WhereText7 + WhereText8 +
            //        " order by dpa.ItemID ";
            #endregion

            string str= " select im.ItemID , im.Description ,ISNULL((select top 1 ISNULL (Convert(decimal(18,2),stock),0) from StockHisoty " +
                        " where convert(varchar,WhenEntered,106)  between '" + wheretodate + "'and '" + wherefromdate + "' and PartNumber=dpa.ItemID and DealerID=dm.DealerID " +
                        " order by WhenEntered desc),0 ) as [Opening Stock]  , " +
                        " (select isnull(sum(CONVERT(decimal(18,2),gri.ReceiptQty)),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  " +
                        " where gri.POReceiptID=gr.POReceiptID  and im.ItemID=gri.ItemID and im.ItemID=dpa.ItemID " +
                        " and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dpa.DealerID=gr.DealerID ) as [Reciept] " +
                      
                        " ,(select IsNull(sum(CONVERT(decimal(18,2),idm.InvoiceQty)),0) from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr  " +
                        " where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID and dpa.ItemID=poi.ModelID  " +
                        " and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  " +
                        " and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.dealer_sap_id=Ihdr.payer) " +
                        " as [Stock In Transit] , " +
                       
                        " ISNULL((select top 1 ISNULL (Convert(decimal(18,2),stock),0) " +
                        " from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                        " and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc) " +
                        " + " +
                      
                        " (select isnull(sum(CONVERT(decimal(18,2),gri.ReceiptQty)),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  " +
                        " where gri.POReceiptID=gr.POReceiptID  and im.ItemID=gri.ItemID and im.ItemID=dpa.ItemID  " +
                        " and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dpa.DealerID=gr.DealerID ) " +
                        " + " +
                        " (select IsNull(sum(CONVERT(decimal(18,2),idm.InvoiceQty)),0) " +
                        " from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr " +
                        " where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID " +
                        " and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  " +
                        " and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dm.dealer_sap_id=Ihdr.payer),0) " +
                        " as [Total Stock] , " +
                        " (select isnull(sum(convert(decimal(18,2),sob.BilledQty)),0) " +
                        " from SalesOrderBillItems sob, SalesOrderBills sobill where sobill.BillId=sob.BillId and sob.itemId=im.ItemID " +
                        " and Convert (varchar,sobill.BillDate,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                        " and dm.DealerID=sobill.DealerID) as[Secondary Sale] ," +
                        " ISNULL((( " +
                        " ISNULL((select top 1 ISNULL (Convert(decimal(18,2),stock),0) " +
                        " from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                        " and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc) " +
                        " + " +
                      
                        " (select isnull(sum(CONVERT(decimal(18,2),gri.ReceiptQty)),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  " +
                        " where gri.POReceiptID=gr.POReceiptID  and im.ItemID=gri.ItemID and im.ItemID=dpa.ItemID " +
                        " and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'   and dpa.DealerID=gr.DealerID ) " +
                        " + " +
                        " (select IsNull(sum(CONVERT(decimal(18,2),idm.InvoiceQty)),0) " +
                        " from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr " +
                        " where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID " +
                        " and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  " +
                        " and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'  and dm.dealer_sap_id=Ihdr.payer),0) ) " +
                        " - " +
                        " ((select isnull(sum(convert(decimal(18,2),sob.BilledQty)),0) from SalesOrderBillItems sob, SalesOrderBills sobill " +
                        " where sobill.BillId=sob.BillId and sob.itemId=im.ItemID  and Convert (varchar,sobill.BillDate,106)  " +
                        " between '" + wheretodate + "'and '" + wherefromdate + "'  and dm.DealerID=sobill.DealerID))),0) as [Closing Stock] , " +
                      
                        " (select isnull(sum(soi.Quantity),0) as [Quantity] from SalesOrderItems soi, SalesOrder so " +
                        " where so.SalesOrderID=soi.SalesOrderID  and dpa.ItemID=soi.ModelID  and SalesOrderItemStatus is NULL " +
                        " and Convert (varchar,so.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "') as [Orders in Hand] ," +
                        " ISNULL(((ISNULL((( " +
                        " ISNULL((select top 1 ISNULL (Convert(decimal(18,2),stock),0) " +
                        " from StockHisoty where convert(varchar,WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "' " +
                        " and PartNumber=dpa.ItemID and DealerID=dm.DealerID order by WhenEntered desc) " +
                        " + " +
                     
                        " (select isnull(sum(CONVERT(decimal(18,2),gri.ReceiptQty)),0) from GoodsReceiptItem gri, GoodReceipt gr,DealerProductAllocation dpa  " +
                        " where gri.POReceiptID=gr.POReceiptID  and im.ItemID=gri.ItemID and im.ItemID=dpa.ItemID " +
                        " and Convert (varchar,gri.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'  and dpa.DealerID=gr.DealerID ) " +
                        " + " +
                        " (select IsNull(sum(CONVERT(decimal(18,2),idm.InvoiceQty)),0) " +
                        " from InvoiceDetailMaster idm, PurchaseOrderItem poi, InvoiceHDR Ihdr " +
                        " where idm.PortalPOItemNo=poi.POItemID and IHDR.InvoiceNo=idm.InvoiceNo and Ihdr.Payer=dm.Dealer_SAP_ID " +
                        " and dpa.ItemID=poi.ModelID  and (IsGoodsReceipt is NULL OR IsGoodsReceipt=0 ) and Ihdr.InvoiceType='f2'  " +
                        " and Convert (varchar,idm.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'  and dm.dealer_sap_id=Ihdr.payer),0) ) " +
                        " - " +
                        " ((select isnull(sum(convert(decimal(18,2),sob.BilledQty)),0) from SalesOrderBillItems sob, SalesOrderBills sobill " +
                        " where sobill.BillId=sob.BillId and sob.itemId=im.ItemID  and Convert (varchar,sobill.BillDate,106) " +
                        " between '" + wheretodate + "'and '" + wherefromdate + "'  and dm.DealerID=sobill.DealerID))),0)) " +
                        " - " +
                        " ((select isnull(sum(soi.Quantity),0) as [Quantity] from SalesOrderItems soi, SalesOrder so " +
                        " where so.SalesOrderID=soi.SalesOrderID  and dpa.ItemID=soi.ModelID  and SalesOrderItemStatus is NULL " +
                        " and Convert (varchar,so.WhenEntered,106) between '" + wheretodate + "'and '" + wherefromdate + "'))),0) as [Closing Stock as on] " +
                        " from DealerProductAllocation dpa, ItemMaster im, DealerMaster dm, Division div,  " +
                        " StateMaster sm, RegionStateMaster rsm, CityMaster cm, RegionMaster rm  " +
                        " where  dpa.ItemID=im.ItemID and dm.DealerID=dpa.DealerID and sm.Region_Code = dm.RegionStateID   " +
                        " and sm.Region_Code = rsm.StateID   and rsm.ZoneID = rm.RegionID   and sm.Region_Code = cm.RegionCode  " +
                        " and dm.DealerCity = cm.CityCode and im.Division = div.ID " + WhereText1 + WhereText2 + WhereText3 + WhereText4 + WhereText5 + WhereText6 + WhereText7 + WhereText8 +
                        " order by dpa.ItemID ";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);


            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvStockAndSales.DataSource = dsDetails;
                gvStockAndSales.DataBind();

            }

            else
            {

                gvStockAndSales.DataSource = null;
                gvStockAndSales.DataBind();
            }

        }



        protected void btnclear_Click(object sender, EventArgs e)
        {
            ddlDealer.SelectedIndex = -1;
            ddlstate.SelectedIndex = -1;
            ddlLocation.SelectedIndex = -1;

            txtProductDescription.SelectedIndex = -1;
            gvStockAndSales.DataSource = null;
            gvStockAndSales.DataBind();
        }

        protected void ddlDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlAsm.Items.Clear();
            ddlSSE.Items.Clear();

            if (ddlDesignation.SelectedValue == Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"])
            {
                ddlAsm.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                ddlAsm.Enabled = false;

            }
            else
            {
                ddlAsm.Enabled = true;

            }

           
            FillDDEmployee();

            FillDDEmployeeuser();
        }

        protected void ddlRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlstate.SelectedIndex = -1;
            ddlDealer.SelectedIndex = -1;
            if (ddlRegion.SelectedValue == "0")
            {
                FillAllDropdown();
            }
            else
            {
                FillBindstateRegion();
            }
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
                FillAllDropdown();
            }
        }



        protected void gvStockAndSales_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                total += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Opening Stock"));
                total1 += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Reciept"));
                total2 += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Stock In Transit"));
                total3 += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Total Stock"));
                total4 += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Secondary Sale"));
                total5 += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Closing Stock"));
                total6 += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Orders in Hand"));
                total7 += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Closing Stock as on"));
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                Label lblOpeningStock = (Label)e.Row.FindControl("lblOpening_Stock");
                Label lblReceipts = (Label)e.Row.FindControl("lbl_Receipts");
                Label lblStockInTransit = (Label)e.Row.FindControl("lbl_StockInTransit");
                Label lblTotalStock = (Label)e.Row.FindControl("lbl_TotalStock");
                Label lblSecondarySale = (Label)e.Row.FindControl("lbl_SecondarySale");
                Label lblClosingStock = (Label)e.Row.FindControl("lbl_ClosingStock");
                Label lblOrdersinHand = (Label)e.Row.FindControl("lbl_OrdersinHand");
                Label lblClosingStockon = (Label)e.Row.FindControl("lbl_ClosingStockon");

                lblOpeningStock.Text = total.ToString();
                lblReceipts.Text = total1.ToString();
                lblStockInTransit.Text = total2.ToString();
                lblTotalStock.Text = total3.ToString();
                lblSecondarySale.Text = total4.ToString();
                lblClosingStock.Text = total5.ToString();
                lblOrdersinHand.Text = total6.ToString();
                lblClosingStockon.Text = total7.ToString();
            }
        }
    }
}