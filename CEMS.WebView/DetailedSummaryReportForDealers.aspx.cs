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
    public partial class DetailedSummaryReportForDealers : System.Web.UI.Page
    {
        SummaryReportDetailsDataAccess smds = new SummaryReportDetailsDataAccess();
        SummaryReportDTO smdto = new SummaryReportDTO();
        private string FilterStatus;
        private string FilterDate;
        private string FilterDistrubutor;
        private string FilterDesignation;
        private string FilterState;
        private string FilterCity;
        private string FilterEmpName;
        private string FilteruserName1;
        private string FilteruserName;



        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        DataSet ds = new DataSet();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtFromDate.Text = DateTime.Now.AddDays(-7).ToString("dd MMM yyyy");
                txtToDate.Text = DateTime.Now.ToString("dd MMM yyyy");
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Detailed Summary Report";
                setdata();
            }
        }

        public void setdata()
        {
            FillProductdivision();
            FillIteMDiscription_PageLoad();


        }


        private void FillProductdivision()
        {

            DataSet ds = smds.Productdivision();
            try
            {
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
            catch
            {

            }


        }
        private void FillIteMDiscription_PageLoad()
        {
            string did = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            smdto.dealerid = did;
            DataSet ds = smds.GET_ItemDiscription(smdto);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlProductDescription.DataSource = ds;
                    ddlProductDescription.DataTextField = "Description";
                    ddlProductDescription.DataValueField = "ItemID";
                    ddlProductDescription.DataBind();
                }
                else
                {
                    ddlProductDescription.DataSource = null;
                    ddlProductDescription.DataBind();
                }

            }
            catch
            {

            }


        }


        private void FillIteMDiscriptionByDivision()
        {

            string did = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            smdto.division = ddlProductDivision.SelectedValue.ToString();
            smdto.dealerid = did;
            DataSet ds = smds.IteMDiscription1(smdto);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlProductDescription.DataSource = ds;
                    ddlProductDescription.DataTextField = "Description";
                    ddlProductDescription.DataValueField = "ItemID";
                    ddlProductDescription.DataBind();
                }
                else
                {
                    ddlProductDescription.DataSource = null;
                    ddlProductDescription.DataBind();
                }
            }
            catch
            {

            }


        }



        protected void btnsearch_Click(object sender, EventArgs e)
        {
            gvsummaryreport.DataSource = null;
            gvsummaryreport.DataBind();

            lblQuantity.Text = "";
            lbltotalValue.Text = "";

            if (ddlDocumnetType.SelectedValue == "1")
            {
                FilterValuesforPO();

            }
            if (ddlDocumnetType.SelectedValue == "2")
            {
                FilterValuesforSO();
            }
            if (ddlDocumnetType.SelectedValue == "3")
            {
                FilterValuesforBilling();
            }
            if (ddlDocumnetType.SelectedValue == "4")
            {
                FilterValuesforGR();
            }
            if (ddlDocumnetType.SelectedValue == "5")
            {
                FilterValuesforInvoice();
            }

        }

        protected void ddlProductDivision_SelectedIndexChanged(object sender, EventArgs e)
        {

            ddlProductDescription.Items.Clear();
            if (ddlProductDivision.SelectedValue != "0")
            {
                FillIteMDiscriptionByDivision();
            }
            else
            {
                FillIteMDiscription_PageLoad();
            }
        }



        protected void btnclear_Click(object sender, EventArgs e)
        {

            cleardata();

        }

        public void cleardata()
        {

            txtFromDate.Text = DateTime.Now.AddDays(-7).ToString("dd MMM yyyy");
            txtToDate.Text = DateTime.Now.ToString("dd MMM yyyy");

            ddlProductDivision.SelectedIndex = -1;

            lblQuantity.Text = "";
            lbltotalValue.Text = "";
            ddlDocumnetType.SelectedIndex = -1;


            setdata();

            gvsummaryreport.DataSource = null;
            gvsummaryreport.DataBind();

        }

        private void FilterValuesforPO()
        {
            int count = 0;
            string str = "";
            string wheretext = "";



            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd")

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (wheretext != "")
                {
                    wheretext = " and CONVERT(varchar,PurchaseOrder.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }
                else
                {
                    wheretext = " where CONVERT(varchar,PurchaseOrder.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }

            }

            if (ddlProductDivision.SelectedIndex > 0)
            {

                if (wheretext != "")
                {

                    wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
                else
                {

                    wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
            }

            if (ddlProductDescription.SelectedIndex > 0)
            {

                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
            }


            if (wheretext != "")
            {
                wheretext += " and DealerMaster.DealerID =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            }
            else
            {
                wheretext = " Where DealerMaster.DealerID =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            }


            if (ddlDocumnetType.SelectedValue == "1")
            {
                str = " select Division.Description as Division,ItemMaster.Description," +
                        " sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value " +
                        " from PurchaseOrderItem " +
                        " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID " +
                        " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID " +
                        " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID " +
                        " left join CityMaster on DealerMaster.DealerCity=CityMaster.CityCode and DealerMaster.RegionStateID=CityMaster.RegionCode " +
                        " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code " +
                        " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid " +
                        " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID " +
                        " left join POItemPriceDLT on PurchaseOrderItem.POItemID=POItemPriceDLT.POItemID " +
                        " left join Division on Division.ID=ItemMaster.DivisionID " +
                        " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID " +
                        " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID " +
                          wheretext +
                       " group by Division.Description ,ItemMaster.Description ";
            }
            if (count == 0)
            {

                SqlCommand cmd = new SqlCommand(str, Con);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvsummaryreport.DataSource = ds;
                    gvsummaryreport.DataBind();


                    DataTable table;
                    table = ds.Tables[0];


                    object sumObject;
                    decimal a;
                    sumObject = table.Compute("Sum(Value)", "");
                    lbltotalValue.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    lbltotalValue.Text = a.ToString("#,##0.##");

                    object sumObject1;
                    decimal a1;
                    sumObject1 = table.Compute("Sum(Quantity)", "");
                    lblQuantity.Text = sumObject.ToString();
                    a1 = Convert.ToDecimal(sumObject1);
                    lblQuantity.Text = a1.ToString("#,##0.##");


                }




            }

        }

        private void FilterValuesforSO()
        {
            int count = 0;
            string str = "";
            string wheretext = "";




            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd")

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (wheretext != "")
                {
                    wheretext = " and CONVERT(varchar,SalesOrderItems.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }
                else
                {
                    wheretext = " where CONVERT(varchar,SalesOrderItems.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }

            }

            if (ddlProductDivision.SelectedIndex > 0)
            {

                if (wheretext != "")
                {

                    wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
                else
                {

                    wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
            }

            if (ddlProductDescription.SelectedIndex > 0)
            {

                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
            }


            if (wheretext != "")
            {
                wheretext += " and DealerMaster.DealerID =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            }
            else
            {
                wheretext = " Where DealerMaster.DealerID =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            }

            if (ddlDocumnetType.SelectedValue == "2")
            {
                str = " select Division.Description as Division,ItemMaster.Description," +

                      " sum(SalesOrderItems.Quantity) as Quantity,sum(SubTotal) as Value " +
                      " from SalesOrderItems " +
                      " left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID " +
                      " left join Division on Division.ID=ItemMaster.DivisionID " +
                      " left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID " +
                      " left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID " +
                      " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID " +
                      " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID " +
                      " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID " +
                      " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID " +
                      " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID " +
                      " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode " +
                      wheretext +
                     " group by Division.Description ,ItemMaster.Description ";
            }
            if (count == 0)
            {

                SqlCommand cmd = new SqlCommand(str, Con);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvsummaryreport.DataSource = ds;
                    gvsummaryreport.DataBind();

                    DataTable table;
                    table = ds.Tables[0];


                    object sumObject;
                    decimal a;
                    sumObject = table.Compute("Sum(Value)", "");
                    lbltotalValue.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    lbltotalValue.Text = a.ToString("#,##0.##");

                    object sumObject1;
                    decimal a1;
                    sumObject1 = table.Compute("Sum(Quantity)", "");
                    lblQuantity.Text = sumObject.ToString();
                    a1 = Convert.ToDecimal(sumObject1);
                    lblQuantity.Text = a1.ToString("#,##0.##");
                }




            }

        }

        private void FilterValuesforBilling()
        {
            int count = 0;
            string str = "";
            string wheretext = "";




            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd")

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (wheretext != "")
                {
                    wheretext = " and CONVERT(varchar,SalesOrderBills.WhenCreated,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }
                else
                {
                    wheretext = " where CONVERT(varchar,SalesOrderBills.WhenCreated,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }

            }

            if (ddlProductDivision.SelectedIndex > 0)
            {

                if (wheretext != "")
                {

                    wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
                else
                {

                    wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
            }

            if (ddlProductDescription.SelectedIndex > 0)
            {

                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
            }


            if (wheretext != "")
            {
                wheretext += " and DealerMaster.DealerID =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            }
            else
            {
                wheretext = " Where DealerMaster.DealerID =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            }

            if (ddlDocumnetType.SelectedValue == "3")
            {
                str = " select Division.Description as Division,ItemMaster.Description," +

                      " sum(convert(decimal,SalesOrderBillItems.BilledQty)) as Quantity, " +
                      " sum(SalesOrderBillItems.UnitPrice) as Value " +
                      " from SalesOrderBillItems " +
                      " left join ItemMaster on ItemMaster.ItemID=SalesOrderBillItems.itemId " +
                      " left join Division on Division.ID=ItemMaster.DivisionID " +
                      " left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId " +
                      " left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID " +
                      " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID " +
                      " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID " +
                      " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID " +
                      " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID " +
                      " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID " +
                      " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode " +
                      wheretext +
                     " group by Division.Description ,ItemMaster.Description ";
            }
            if (count == 0)
            {

                SqlCommand cmd = new SqlCommand(str, Con);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvsummaryreport.DataSource = ds;
                    gvsummaryreport.DataBind();

                    DataTable table;
                    table = ds.Tables[0];


                    object sumObject;
                    decimal a;
                    sumObject = table.Compute("Sum(Value)", "");
                    lbltotalValue.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    lbltotalValue.Text = a.ToString("#,##0.##");

                    object sumObject1;
                    decimal a1;
                    sumObject1 = table.Compute("Sum(Quantity)", "");
                    lblQuantity.Text = sumObject.ToString();
                    a1 = Convert.ToDecimal(sumObject1);
                    lblQuantity.Text = a1.ToString("#,##0.##");
                }




            }

        }

        private void FilterValuesforGR()
        {
            int count = 0;
            string str = "";
            string wheretext = "";




            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd")

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (wheretext != "")
                {
                    wheretext = " and CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }
                else
                {
                    wheretext = " where CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }

            }

            if (ddlProductDivision.SelectedIndex > 0)
            {

                if (wheretext != "")
                {

                    wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
                else
                {

                    wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
            }

            if (ddlProductDescription.SelectedIndex > 0)
            {

                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
            }


            if (wheretext != "")
            {
                wheretext += " and DealerMaster.DealerID =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            }
            else
            {
                wheretext = " Where DealerMaster.DealerID =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            }







            if (ddlDocumnetType.SelectedValue == "4")
            {
                str = " select Division.Description as Division,itemmaster.Description," +

                      " sum(GoodsReceiptItem.ReceiptQty) as Quantity," +
                      " sum(case when InvoiceHDR.InvoiceAmount is null then '0' else InvoiceHDR.InvoiceAmount end) as [Value] " +
                      " from GoodsReceiptItem " +
                      " left join ItemMaster on ItemMaster.ItemID=GoodsReceiptItem.Itemid " +
                      " left join Division on Division.ID=ItemMaster.DivisionID " +
                      " left join GoodReceipt on GoodReceipt.POReceiptID=GoodsReceiptItem.POReceiptID " +
                      " left join DealerMaster on DealerMaster.DealerID=GoodReceipt.DealerID " +
                      " left join InvoiceHDR on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo " +
                      " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateid " +
                      " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID " +
                      " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID " +
                      " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode " +
                      " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID " +
                      " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID " +
                      wheretext +
                     " group by Division.Description ,ItemMaster.Description ";
            }
            if (count == 0)
            {

                SqlCommand cmd = new SqlCommand(str, Con);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvsummaryreport.DataSource = ds;
                    gvsummaryreport.DataBind();

                    DataTable table;
                    table = ds.Tables[0];


                    object sumObject;
                    decimal a;
                    sumObject = table.Compute("Sum(Value)", "");
                    lbltotalValue.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    lbltotalValue.Text = a.ToString("#,##0.##");

                    object sumObject1;
                    decimal a1;
                    sumObject1 = table.Compute("Sum(Quantity)", "");
                    lblQuantity.Text = sumObject.ToString();
                    a1 = Convert.ToDecimal(sumObject1);
                    lblQuantity.Text = a1.ToString("#,##0.##");
                }




            }

        }

        private void FilterValuesforInvoice()
        {
            int count = 0;
            string str = "";
            string wheretext = "";




            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (wheretext != "")
                {
                    wheretext += " and CONVERT(varchar,idhr.InvoiceDate,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }
                else
                {
                    wheretext = " where CONVERT(varchar,idhr.InvoiceDate,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }

            }

            if (ddlProductDivision.SelectedIndex > 0)
            {

                if (wheretext != "")
                {

                    wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
                else
                {

                    wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
            }

            if (ddlProductDescription.SelectedIndex > 0)
            {

                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
            }




            if (wheretext != "")
            {
                wheretext += " and DealerMaster.DealerID =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            }
            else
            {
                wheretext = " Where DealerMaster.DealerID =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            }





            if (ddlDocumnetType.SelectedValue == "5")
            {
                str = " select  Division.Description as Division,ItemMaster.Description," +

                      " sum(idm.InvoiceQty) as [Quantity] ,sum(idhr.InvoiceAmount) as [Value] " +
                      " from InvoiceDetailMaster idm " +
                      " left join InvoiceHDR idhr on idhr.InvoiceID=idm.InvoiceID " +
                      " left join ItemMaster on ItemMaster.ItemNo=idm.ItemID " +
                      " left join Division on Division.ID=ItemMaster.DivisionID " +
                      " left join DealerMaster on DealerMaster.Dealer_SAP_ID=idhr.Payer " +
                      " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID " +
                      " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code " +
                      " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid " +
                      " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode " +
                      " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID " +
                      " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID " +
                        wheretext +
                      " group by Division.Description ,ItemMaster.Description ";
            }
            if (count == 0)
            {

                SqlCommand cmd = new SqlCommand(str, Con);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvsummaryreport.DataSource = ds;
                    gvsummaryreport.DataBind();

                    DataTable table;
                    table = ds.Tables[0];


                    object sumObject;
                    decimal a;
                    sumObject = table.Compute("Sum(Value)", "");
                    lbltotalValue.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    lbltotalValue.Text = a.ToString("#,##0.##");

                    object sumObject1;
                    decimal a1;
                    sumObject1 = table.Compute("Sum(Quantity)", "");
                    lblQuantity.Text = sumObject.ToString();
                    a1 = Convert.ToDecimal(sumObject1);
                    lblQuantity.Text = a1.ToString("#,##0.##");
                }




            }

        }

        protected void gvsummaryreport_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (ddlDocumnetType.SelectedValue == "1")
                {
                    e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Right;
                    decimal d = Decimal.Parse(e.Row.Cells[2].Text);
                    decimal rounded = Decimal.Round(d, 2);
                    e.Row.Cells[2].Text = rounded.ToString("#,##0.##");

                    e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Right;
                    decimal d1 = Decimal.Parse(e.Row.Cells[3].Text);
                    decimal rounded1 = Decimal.Round(d1, 2);
                    e.Row.Cells[3].Text = rounded1.ToString("#,##0.##");
                }

                if (ddlDocumnetType.SelectedValue == "2")
                {
                    e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Right;
                    decimal d = Decimal.Parse(e.Row.Cells[2].Text);
                    decimal rounded = Decimal.Round(d, 2);
                    e.Row.Cells[2].Text = rounded.ToString("#,##0.##");

                    e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Right;
                    decimal d1 = Decimal.Parse(e.Row.Cells[3].Text);
                    decimal rounded1 = Decimal.Round(d1, 2);
                    e.Row.Cells[3].Text = rounded1.ToString("#,##0.##");

                }

                if (ddlDocumnetType.SelectedValue == "3")
                {
                    e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Right;
                    decimal d = Decimal.Parse(e.Row.Cells[2].Text);
                    decimal rounded = Decimal.Round(d, 2);
                    e.Row.Cells[2].Text = rounded.ToString("#,##0.##");

                    e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Right;
                    decimal d1 = Decimal.Parse(e.Row.Cells[3].Text);
                    decimal rounded1 = Decimal.Round(d1, 2);
                    e.Row.Cells[3].Text = rounded1.ToString("#,##0.##");

                }

                if (ddlDocumnetType.SelectedValue == "4")
                {
                    e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Right;
                    decimal d = Decimal.Parse(e.Row.Cells[2].Text);
                    decimal rounded = Decimal.Round(d, 2);
                    e.Row.Cells[2].Text = rounded.ToString("#,##0.##");

                    e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Right;
                    decimal d1 = Decimal.Parse(e.Row.Cells[3].Text);
                    decimal rounded1 = Decimal.Round(d1, 2);
                    e.Row.Cells[3].Text = rounded1.ToString("#,##0.##");

                }

                if (ddlDocumnetType.SelectedValue == "5")
                {
                    e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Right;
                    decimal d = Decimal.Parse(e.Row.Cells[2].Text);
                    decimal rounded = Decimal.Round(d, 2);
                    e.Row.Cells[2].Text = rounded.ToString("#,##0.##");

                    e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Right;
                    decimal d1 = Decimal.Parse(e.Row.Cells[3].Text);
                    decimal rounded1 = Decimal.Round(d1, 2);
                    e.Row.Cells[3].Text = rounded1.ToString("#,##0.##");

                }
            }
        }

        protected void ddlDocumnetType_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFromDate.Text = DateTime.Now.AddDays(-7).ToString("dd MMM yyyy");
            txtToDate.Text = DateTime.Now.ToString("dd MMM yyyy");

            setdata();
        }
    }
}