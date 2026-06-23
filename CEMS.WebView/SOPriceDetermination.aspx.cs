using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;
using System.Configuration;

namespace CEMS.WebView
{
    public partial class SOPriceDetermination : System.Web.UI.Page
    {
        ISalesOrderCreationPresenter salesOrderCreationPresenter = (new Resolver()).ResolveSalesOrderPresenter();
        SOPriceDeterminationDataAccess spda = new SOPriceDeterminationDataAccess();
        SalesOrderCreationDataAccess SODA = new SalesOrderCreationDataAccess();
        SalesOrderDTO SODTO = new SalesOrderDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                setdata();
            }
        }

        private void setdata()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "SO Price Determination";
            autofillDesc.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            // GetDealerName();
            BindSalesOrderStatusData();
        }

        //private void GetDealerName()
        //{
        //    Dealer_360DataAccess d360ds = new Dealer_360DataAccess();
        //    Dealer_360DTO d360DTO = new Dealer_360DTO();

        //    d360DTO.UserId = "";

        //    DataSet ds = d360ds.FillDealerName(d360DTO);
        //    try
        //    {
        //        if (Common.IsValidDataSet(ds))
        //        {
        //            ddlDistributorName.DataSource = ds;
        //            ddlDistributorName.DataTextField = "DealerName";
        //            ddlDistributorName.DataValueField = "DealerID";
        //            ddlDistributorName.DataBind();
        //        }
        //        else
        //        {
        //            ddlDistributorName.DataSource = null;
        //            ddlDistributorName.DataBind();
        //        }
        //    }
        //    catch
        //    {

        //    }

        //}

        protected void txtdesc_TextChanged(object sender, EventArgs e)
        {
            if (txtdesc.Text != "")
            {
                DataSet ds = new DataSet();
                string Cid = hfitemid.Value;

                ds = spda.getitemdescription(Cid);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    Session["PartNumber"] = ds.Tables[0].Rows[0]["ItemID"].ToString();
                    txtdesc.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                }
            }
            else
            {
                Session.Remove("PartNumber");
            }

        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {


            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);

            parameter[2] = new SqlParameter("@DealerID", contextKey);

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetProducts_SO", parameter);
            List<string> Desc = new List<string>();
            string des, Cid;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                //des = row["Description"].ToString();

                //Cid = row["ItemID"].ToString();

                //string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem( row["ItemID"].ToString(),row["Description"].ToString());

                des = row["Description"].ToString();
                Cid = row["ItemID"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["Description"].ToString(), row["ItemID"].ToString());
                Desc.Add(item);


            }

            return Desc;

        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {

            //DataSet dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "Proc_CEMSRevamp_GetCustomersForSO");
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);

            List<string> customers = new List<string>();

            string CName;
            String Cid;
            string Html = "";

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                CName = row["CustomerName"].ToString();
                Cid = row["CustomerId"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());
                //CName = row["CustomerName"].ToString();
                customers.Add(item);
            }

            return customers;
        }

        protected void txtCustName_TextChanged(object sender, EventArgs e)
        {

            if (txtCustName.Text != "")
            {
                DataSet dsDetails = new DataSet();
                string CustId = hfCustomerId.Value;
                string contextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();


                SqlParameter[] parameter = new SqlParameter[3];

                parameter[0] = new SqlParameter("@prefixText", null);
                parameter[1] = new SqlParameter("@selectDetails", CustId);
                parameter[2] = new SqlParameter("@DealerID", contextKey);
                dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);
                if (dsDetails.Tables[0] != null)
                {
                    DataTable dt = dsDetails.Tables[0];
                    if (dt.Rows.Count > 0)
                    {

                        txtCustName.Text = dt.Rows[0]["CustomerName"].ToString();
                        Session["CustomerID"] = dt.Rows[0]["CustomerID"].ToString();
                        Session["SEZCustomer"] = dt.Rows[0]["SEZCustomer"].ToString();
                    }

                    else
                    {
                        Session.Remove("CustomerState");
                        Session.Remove("CustomerID");

                    }
                }
            }
            else
            {
                hfCustomerId.Value = "0";

                Session.Remove("CustomerState");
                Session.Remove("CustomerID");
                Session.Remove("SEZCustomer");

            }


        }


        private void BindSalesOrderStatusData()
        {
            DataSet ds = new DataSet();
            ds = spda.GetSalesOrderStatus();
            try
            {
                if (ds.Tables[0].Rows.Count > 0 && ds != null)
                {
                    ddlSOStatus.DataSource = ds.Tables[0];
                    ddlSOStatus.DataValueField = "SalesOrderStatusID";
                    ddlSOStatus.DataTextField = "Status";
                    ddlSOStatus.DataBind();
                }
                else
                {
                    ddlSOStatus.DataSource = null;
                    ddlSOStatus.DataBind();
                }
            }
            catch
            {
                throw;
            }



        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            FilterValues();
        }

        private void FilterValues()
        {
            string WhereText = "";
            DataSet dsDetails = new DataSet();


            //if (ddlDistributorName.SelectedIndex > 0)
            //{

            //    WhereText += " and DM.DealerID = '" + ddlDistributorName.SelectedValue.ToString() + "'";



            //}
            if (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"]] != null && (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"] != ""))
            {
                WhereText += " and DM.DealerID = " + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            }
            else
            {
                Response.Redirect("NewLogIn.aspx");
            }

            if (ddlSOStatus.SelectedIndex > 0)
            {

                WhereText += " and SOI.SalesOrderItemStatus = '" + ddlSOStatus.SelectedValue.ToString() + "'";



            }

            if (txtPoNo.Text != "")
            {

                WhereText += " and SO.SalesOrderNo ='" + txtPoNo.Text + "'";



            }
            if (txtCustName.Text != "" && Session["CustomerID"] != null)
            {

                WhereText += " and SO.CustomerID ='" + Session["CustomerID"].ToString() + "'";



            }

            if (txtdesc.Text != "")
            {

                WhereText += " and IM.itemid ='" + Session["PartNumber"].ToString() + "'";


            }

            string str = " select SOI.SalesOrderItemID,SO.SalesOrderNo,DM.DealerName,CustomerMaster.CustomerName," +
                        " IM.Description,Isnull(SOI.Quantity,0) as Quantity,Isnull(SOBI.BilledQty,0) as BilledQty,Convert(decimal(18,2), Isnull(SOPLI.MRP,0)) as [MRP] ," +
                        "Convert(decimal(18,2), Isnull(SOPLI.BasicPrice,0)) as [BasicPrice],Convert(decimal(18,2), Isnull(SOI.SubTotal,0)) as [SubTotal],Convert(decimal(18,2), Isnull(SOI.NetAmountPerUnit,0)) as [NetAmountPerUnit]," +
                        " (case when SOI.SalesOrderItemStatus is null then 'Created' when SOI.SalesOrderItemStatus =1 then 'Created' " +
                        " when SOI.SalesOrderItemStatus =2 then 'Partially Billed' end ) as SalesOrderItemStatus " +
                        " from SalesOrder SO " +
                        " join SalesOrderItems SOI on SOI.SalesOrderID=SO.SalesOrderID " +
                        " left join DealerMaster DM on DM.DealerID=SO.DealerID " +
                        " left Join ItemMaster IM on IM.ItemId=SOI.ModelID " +
                        " left join SOPriceListMaster SOPLI on  SOPLI.SOItemId=SOI.SalesOrderItemId " +
                        " left join CustomerMaster on CustomerMaster.CustomerID=SO.CustomerID " +
                        " left join SalesOrderBillItems  SOBI on SOBI.SalesOrderItemId=SOI.SalesOrderItemID " +
                        " left join SalesOrderStatus on SOI.SalesOrderItemStatus=SalesOrderStatus.SalesOrderStatusID " +
                        " where ((SOI.SalesOrderItemStatus is null) or SOI.SalesOrderItemStatus in (1,2)) " + WhereText +
                        "order by salesOrderNo desc";



            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);

            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvSOItemList.DataSource = dsDetails;
                gvSOItemList.DataBind();
            }
            else
            {
                gvSOItemList.DataSource = null;
                gvSOItemList.DataBind();


            }

        }

        protected void btnChangePrice_Click(object sender, EventArgs e)
        {
            int Result = 0,CntCheckedBox=0;
            foreach (GridViewRow item in gvSOItemList.Rows)
            {
                bool IsNewItem = false;
                string Qty = "";
                ItemPriceDTO itemPriceDTO = new ItemPriceDTO();
                DataSet ds = new DataSet();
                Label lblSOItemID = (Label)item.FindControl("lblSOItemID");
                CheckBox chboxGrid = (CheckBox)item.FindControl("chboxGrid");
                if (chboxGrid.Checked == true)
                {
                    CntCheckedBox++;
                       Label lblQuantity = (Label)item.FindControl("lblQuantity");
                    Label lblBilledQuantity = (Label)item.FindControl("lblBilledQuantity");
                    if (Convert.ToDecimal(lblBilledQuantity.Text) > 0)//Convert.ToDecimal(lblQuantity.Text) == 
                    {
                        IsNewItem = true;
                    }

                    //CountItemChecked++;
                    ds = spda.GetSOItemDetails(lblSOItemID.Text);
                    if (Common.IsValidDataSet(ds))
                    {

                        string SalesOrderID = ds.Tables[0].Rows[0]["SalesOrderID"].ToString();
                        string SalesOrderItemID = ds.Tables[0].Rows[0]["SalesOrderItemID"].ToString();
                        string SOPLID = ds.Tables[0].Rows[0]["SOPLID"].ToString();
                        string DealerID = ds.Tables[0].Rows[0]["DealerID"].ToString();
                        string PriceGroup = ds.Tables[0].Rows[0]["PriceGroup"].ToString();
                        string RegionStateID = ds.Tables[0].Rows[0]["RegionStateID"].ToString();
                        string DealerCity = ds.Tables[0].Rows[0]["DealerCity"].ToString();
                        string CustomerID = ds.Tables[0].Rows[0]["CustomerID"].ToString();
                        string ModelID = ds.Tables[0].Rows[0]["ModelID"].ToString();
                        string TaxValue = ds.Tables[0].Rows[0]["TaxValue"].ToString();
                        string MFPLDiscType = ds.Tables[0].Rows[0]["MFPLDiscType"].ToString();
                        string MFPLDiscValue = ds.Tables[0].Rows[0]["MFPLDiscValue"].ToString();
                        string DealerDiscType = ds.Tables[0].Rows[0]["DealerDiscType"].ToString();
                        string DealerDiscValue = ds.Tables[0].Rows[0]["DealerDiscValue"].ToString();
                        string SalesTypeId = ds.Tables[0].Rows[0]["SalesTypeId"].ToString();
                        string CustomerState = ds.Tables[0].Rows[0]["Region"].ToString();
                        string SEZCustomer = ds.Tables[0].Rows[0]["SEZCustomer"].ToString();
                        if (IsNewItem == false)
                        {
                            Qty = ds.Tables[0].Rows[0]["Quantity"].ToString();
                        }
                        else
                        {
                            Qty = Convert.ToString(Convert.ToDecimal(lblQuantity.Text) - Convert.ToDecimal(lblBilledQuantity.Text));
                        }
                        itemPriceDTO = SODA.FindItemPrice(Convert.ToInt32(ModelID), Convert.ToInt32(RegionStateID), Convert.ToInt32(DealerCity), PriceGroup, PurchaseOrderType.MFPLPurchase, TransactionType.SalesOrder, DealerID, CustomerID);
                        int i = SetsalesorderDTO(itemPriceDTO, SalesTypeId, MFPLDiscType, MFPLDiscValue, DealerDiscType, DealerDiscValue, Qty, SalesOrderID, SalesOrderItemID, SOPLID, ModelID, TaxValue, IsNewItem, CustomerState, SEZCustomer);

                        if (i == 1)
                        {
                            Result++;
                        }
                        if (Result == CntCheckedBox)
                        {
                            uscMsgBox1.AddMessage1("Price Updated  Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");
                            FilterValues();
                        }
                        else
                        {
                            uscMsgBox1.AddMessage1("Some Error Occured!!!", uscMsgBox.enmMessageType.Success, true, "");
                        }
                    }
                }

            }
        }

        private int SetsalesorderDTO(ItemPriceDTO itemPriceDTO, string SalesTypeId, string MFPLDiscType, string MFPLDiscValue, string DealerDiscType, string DealerDiscValue, string Qty, string SalesOrderID, string SalesOrderItemID, string SOPLID, string ModelID, string TaxValue, bool IsNewItem,string CustomerState,string SEZCustomer)
        {
            int Result = 0;
            try
            {
                SODTO.ItemQuantity = Qty;
                SODTO.taxvalue = Convert.ToDecimal(TaxValue);
                SODTO.SalesOrdrNo = SalesOrderID;
                SODTO.SalesOrderItemID = Convert.ToInt32(SalesOrderItemID);
                SODTO.SalesPriceID = SOPLID;
                SODTO.Subtotal = itemPriceDTO.Subtotal;
                SODTO.MRP = itemPriceDTO.MRP;
                SODTO.ModelID = ModelID;
                SODTO.DLP = itemPriceDTO.DLP;
                //Commented For GST
                //if (SalesTypeId == "3")
                //{
                //    SODTO.Basicprice = itemPriceDTO.DealerE1SalesPrice;
                //}
                //else
                //{
                //    SODTO.Basicprice = itemPriceDTO.Basicprice;
                //}
                if (SalesTypeId == "6")
                {
                    SODTO.Basicprice = itemPriceDTO.DealerE1SalesPrice;
                }
                else
                {
                    SODTO.Basicprice = itemPriceDTO.Basicprice;
                }
                SODTO.ExciseDuty = 0;
                SODTO.E1Commission = (itemPriceDTO.E1CommissionPer / 100);
                SODTO.DealerMarginValue = (SODTO.DLP) * (itemPriceDTO.DealerMarginPrec / 100);

             

                //SODTO.DLP = SODTO.Basicprice;

             

                try
                {

                    SODTO.DiscountType = Convert.ToInt32(MFPLDiscType);
                }
                catch
                {
                }

           
                SODTO.DiscountValue = Convert.ToDecimal(MFPLDiscValue);
                if (MFPLDiscType == "1")
                {
                    SODTO.DiscountAmount = Convert.ToString(SODTO.DiscountValue);
                }
                else
                {

                    SODTO.DiscountAmount = Convert.ToString(SODTO.DLP * ((SODTO.DiscountValue / 100)));

                }

              SODTO.Dealerdisctype =Convert.ToDecimal( DealerDiscType);
                if (DealerDiscType == "1")
                {
                    SODTO.DealerDiscountAmount = Convert.ToDecimal(DealerDiscValue);
                }
                else
                {

                    SODTO.DealerDiscountAmount = SODTO.DLP * (Convert.ToDecimal(DealerDiscValue) / 100);

                }

              //  SODTO.Dealerdisctype = itemPriceDTO.Dealerdisctype;

                SODTO.DealerDiscValue =Convert.ToDecimal( DealerDiscValue);
                SODTO.TotalDiscount = Convert.ToDecimal(SODTO.DealerDiscountAmount) + Convert.ToDecimal(SODTO.DiscountAmount);
              

                SODTO.BPAD = Convert.ToDecimal(SODTO.Basicprice) - SODTO.TotalDiscount;


                if (SEZCustomer == "1")
                {
                    SODTO.CGST = 0;
                    SODTO.SGST = 0;
                    SODTO.IGST = 0;
                    SODTO.UGST = 0;
                }
                else
                {
                    SODTO.CGST = itemPriceDTO.CGST;
                    SODTO.SGST = itemPriceDTO.SGST;
                    SODTO.IGST = itemPriceDTO.IGST;
                    SODTO.UGST = itemPriceDTO.UGST;


                }
                if (CustomerState == Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString())
                {
                    SODTO.SGSTValue = (Convert.ToDecimal((SODTO.BPAD) * (itemPriceDTO.SGST / 100)));
                    SODTO.CGSTValue = (Convert.ToDecimal((SODTO.BPAD) * (itemPriceDTO.CGST / 100)));
                    SODTO.IGST = 0;
                    SODTO.IGSTValue = 0;
                }
                else
                {
                    SODTO.SGSTValue = 0;
                    SODTO.CGSTValue = 0;
                    SODTO.IGSTValue = (Decimal.Round(Convert.ToDecimal((SODTO.BPAD) * (itemPriceDTO.IGST / 100)), 2));
                }
                SODTO.CGSTValueQty = (SODTO.CGSTValue) * Convert.ToDecimal(SODTO.ItemQuantity);
                SODTO.SGSTValueQty = (SODTO.SGSTValue) * Convert.ToDecimal(SODTO.ItemQuantity);
                SODTO.IGSTValueQty = (SODTO.IGSTValue) * Convert.ToDecimal(SODTO.ItemQuantity);
                SODTO.UGSTValueQty = (SODTO.UGSTValue) * Convert.ToDecimal(SODTO.ItemQuantity);

                //if (SalesTypeId == "4")
                //{
                //    itemPriceDTO.AbateValue = Convert.ToDecimal((SODTO.MRP) * (itemPriceDTO.AbatementPercent / 100));

                //    itemPriceDTO.AbatementMRP = (Convert.ToDecimal(SODTO.MRP - itemPriceDTO.AbateValue));

                //    itemPriceDTO.ExciseDuty1 = (Convert.ToDecimal((itemPriceDTO.AbatementMRP) * (itemPriceDTO.ExciseDuty / 100)));//

                //    SODTO.AbatementMRP = itemPriceDTO.AbatementMRP;
                //    SODTO.AbatementPercent = itemPriceDTO.AbatementPercent;
                //    SODTO.Abatement = itemPriceDTO.AbateValue;

                //    SODTO.ExciseDuty = itemPriceDTO.ExciseDuty1;

                //    SODTO.Basicprice = Decimal.Round(SODTO.BPAD + SODTO.ExciseDuty, 2);
                //    SODTO.BPAD = SODTO.Basicprice;
                //}



                string DSalesPrice = Convert.ToString(SODTO.BPAD);

                SODTO.itemprice = Convert.ToString(Decimal.Round(Convert.ToDecimal(DSalesPrice) * Convert.ToDecimal(Qty), 2));
                string totalTax= Convert.ToString(Decimal.Round(((SODTO.CGSTValueQty) + (SODTO.SGSTValueQty) + (SODTO.IGSTValue)), 2));
                SODTO.MRPVAlue =Convert.ToString(Convert.ToDecimal(totalTax) + Convert.ToDecimal(SODTO.itemprice));
                string ItemPrice = SODTO.MRPVAlue;
                SODTO.SubTotal = Convert.ToString(ItemPrice);
                SODTO.BPAD = Convert.ToDecimal(DSalesPrice);
                SODTO.BasicPrice = Convert.ToString(SODTO.Basicprice);

                //txtSPWV.Text = SODTO.MRPVAlue;
                // SODTO.TotalDiscount = Convert.ToDecimal((txtDiscount.Text).Replace(",", ""));
                //SODTO.MFPLDiscId = itemPriceDTO.MFPLDiscId;
                // lblItemTax.Text = Convert.ToString(Decimal.Round((Convert.ToDecimal(txtTaxValue.Text) / 100) * Convert.ToDecimal(SODTO.MRPVAlue), 2));
                //if (ddlTaxType.SelectedValue != "3")
                //{
                //lblItemTax.Text = Convert.ToString(Decimal.Round((Convert.ToDecimal(txtTaxValue.Text) / 100) * Convert.ToDecimal(SODTO.MRPVAlue), 2));
                //}
                //else
                //{
                //    lblItemTax.Text = "0";
                //}

                SODTO.Mode = "inserSOItems";

                DataSet result = spda.InsertSalesOrderItems(SODTO, IsNewItem);

                if (IsNewItem == true)
                {
                    SODTO.SalesOrdrNo = result.Tables[0].Rows[0]["SalesOrderID"].ToString();
                    SODTO.SalesOrderItemID = Convert.ToInt32(result.Tables[0].Rows[0]["SalesOrderItemID"].ToString());

                }

                DataSet resultSOPrice = spda.InsertSalesOderPrice(SODTO, IsNewItem);

                //int resultSO = spda.UpdateSalesOrder(SODTO)

                if (resultSOPrice != null && result != null)
                {
                    Result = 1;
                }

            }
            catch (Exception)
            {

                throw;
            }
            return Result;
        }
    }
}