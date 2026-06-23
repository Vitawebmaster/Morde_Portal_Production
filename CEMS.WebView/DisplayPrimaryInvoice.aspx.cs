using CEMS.DataAccess;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utility.DataAccessUtility;

namespace CEMS.WebView
{
    public partial class DisplayPrimaryInvoice : System.Web.UI.Page
    {
        DisplayPrimaryInvoiceDataAccess DPDA = new DisplayPrimaryInvoiceDataAccess();
        decimal sum = 0;
        decimal sum1 = 0;
        decimal sum2 = 0;
        decimal a = 0;
        decimal b = 0;
        int count = 0;
        decimal add = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["DisPriInvoice"] = "";
                Session["DisPriInvoiceName"] = "";
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Display Primary Invoice";
                GetDealerName();
                GetPOType();
                AutoCompleteExtenderDescription.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

                string Dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
                if (Dealerid != "1")
                {
                    dealer.Visible = false;
                    dealer.Visible = false;
                }
                else
                {
                    dealer.Visible = true;
                    dealer.Visible = true;
                }
                string RoleID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["RoleID"];
                btnDownloadToExcel.Visible = RoleID == "1" ? true : false;
            }

        }

        private void GetDealerName()
        {
            string userid = "";
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            string FunctionalTeamID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["FunctionalTeam"];
            if (DID == "1")
            {
                userid = "";
            }
            else
            {
                userid = UID;
            }
            DataSet ds = DPDA.FillDealerName(userid);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlDistributor.DataSource = ds;
                    ddlDistributor.DataTextField = "DealerName";
                    ddlDistributor.DataValueField = "DealerID";
                    ddlDistributor.DataBind();
                }
                else
                {
                    ddlDistributor.DataSource = null;
                    ddlDistributor.DataBind();
                }
            }
            catch
            {

            }
        }
        private void GetPOType()
        {

            DataSet ds = DPDA.FillPOType();
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlPotype.DataSource = ds;
                    ddlPotype.DataTextField = "POType";
                    ddlPotype.DataValueField = "POTypeID";
                    ddlPotype.DataBind();
                }
                else
                {
                    ddlPotype.DataSource = null;
                    ddlPotype.DataBind();
                }
            }
            catch
            {

            }
        }
        protected void txtProductDescription_TextChanged(object sender, EventArgs e)
        {
            string Cid = hfProductId.Value;
            {
                Session["ProductId"] = Cid;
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
            parameter[2] = new SqlParameter("@userid", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("[Proc_MFPL_GetProducts_DisplayCustomerReturns]", parameter);
            List<string> Desc = new List<string>();
            string des, Id;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();
                Id = row["ItemId"].ToString();
                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["Description"].ToString(), row["ItemId"].ToString());
                Desc.Add(item);
            }
            return Desc;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            FilterValues();
        }

        protected void gvDisplayPrimaryInvoice_Sorting(object sender, GridViewSortEventArgs e)
        {
            FilterValues();

            DataSet ds = (DataSet)gvDisplayPrimaryInvoice.DataSource;
            DataTable dt = new DataTable();
            dt = ds.Tables[0];
            {
                string SortDir = string.Empty;
                if (dir == SortDirection.Ascending)
                {
                    dir = SortDirection.Descending;
                    SortDir = "Desc";
                }
                else
                {
                    dir = SortDirection.Ascending;
                    SortDir = "Asc";
                }

                DataView sortedView = new DataView(ds.Tables[0]);
                sortedView.Sort = e.SortExpression + " " + SortDir;

                DataTable dtSorted = sortedView.ToTable();

                DataSet dsSorted = new DataSet();

                dsSorted.Tables.Add(dtSorted);

                gvDisplayPrimaryInvoice.DataSource = dsSorted;
                gvDisplayPrimaryInvoice.DataBind();
            }

        }

        private void FilterValues()
        {
            int c = 0;
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            string Dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string WhereText = "";
            string status = "";
            string str = "";
            DataSet dsDetails = new DataSet();
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                if (ddlSelectDateCriteriaFor.SelectedIndex != 0)
                {
                    if (ddlSelectDateCriteriaFor.SelectedValue == "1")
                    {
                        if (WhereText != "")
                        {
                            WhereText += "and InvoiceHDR.InvoiceDate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                        }
                        else
                        {
                            WhereText = "where InvoiceHDR.InvoiceDate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                        }
                    }
                    if (ddlSelectDateCriteriaFor.SelectedValue == "2")
                    {
                        if (WhereText != "")
                        {
                            WhereText += "and GoodReceipt.WhenEntered between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                        }
                        else
                        {
                            WhereText = "where GoodReceipt.WhenEntered between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                        }
                    }

                }
                else
                {
                    txtFromDate.Text = "";
                    txtToDate.Text = "";
                    gvDisplayPrimaryInvoice.DataSource = null;
                    gvDisplayPrimaryInvoice.DataBind();
                    c++;

                }


            }
            if (c != 0)
            {
                uscMsgBox1.AddMessage("Select the date Criteria first", uscMsgBox.enmMessageType.Attention);
            }

            if (Dealerid == "1")
            {
                if (DID == "2" || DID == "4" || DID == "7" || DID == "9" || DID == "14" || DID == "5")
                {
                    if (ddlDistributor.SelectedIndex != 0)
                    {
                        if (WhereText != "")
                        {
                            WhereText += "and DealerMaster.DealerId ='" + ddlDistributor.SelectedValue + "'";
                        }
                        else
                        {
                            WhereText = "where DealerMaster.DealerId ='" + ddlDistributor.SelectedValue + "'";
                        }
                    }
                    else
                    {
                        if (WhereText != "")
                        {
                            WhereText += "and DealerMaster.DealerId in(" + "select DealerId from dealermaster where SE_OR_SSE=" + UID.TrimEnd(',') + " or ASM =" + UID.TrimEnd(',') + " or ZSM=" + UID.TrimEnd(',') + " or RSM=" + UID.TrimEnd(',') + " " + ")";
                        }
                        else
                        {
                            WhereText = "where DealerMaster.DealerId in(" + "select DealerId from dealermaster where SE_OR_SSE=" + UID.TrimEnd(',') + " or ASM =" + UID.TrimEnd(',') + " or ZSM=" + UID.TrimEnd(',') + " or RSM=" + UID.TrimEnd(',') + " " + ")";
                        }
                    }

                }
                else
                {
                    if (ddlDistributor.SelectedIndex != 0)
                    {
                        if (WhereText != "")
                        {
                            WhereText += "and DealerMaster.DealerId ='" + ddlDistributor.SelectedValue + "'";
                        }
                        else
                        {
                            WhereText = "where DealerMaster.DealerId ='" + ddlDistributor.SelectedValue + "'";
                        }
                    }


                }

            }
            else
            {
                if (WhereText != "")
                {
                    WhereText += "and DealerMaster.DealerId ='" + Dealerid + "'";
                }
                else
                {
                    WhereText = "where DealerMaster.DealerId ='" + Dealerid + "'";
                }
            }

            if (txtProductDescription.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and itemmaster.ItemId ='" + Session["ProductId"].ToString() + "'";
                }
                else
                {
                    WhereText = "where itemmaster.ItemId ='" + Session["ProductId"].ToString() + "'";
                }
            }
            if (ddlPotype.SelectedIndex != 0)
            {
                if (WhereText != "")
                {
                    WhereText += " and PurchaseOrder.PoTypeid = '" + ddlPotype.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = " where PurchaseOrder.PoTypeid = '" + ddlPotype.SelectedValue.ToString() + "'";
                }
            }
            if (ddlInvoiceStatus.SelectedIndex != 0)
            {
                if (ddlInvoiceStatus.SelectedValue == "1")
                {
                    status = "0";
                }
                else if (ddlInvoiceStatus.SelectedValue == "2")
                {
                    status = "1";
                }
                if (WhereText != "")
                {
                    WhereText += "and InvoiceDetailMaster.IsGoodsReceipt ='" + status + "'";
                }
                else
                {
                    WhereText = "where InvoiceDetailMaster.IsGoodsReceipt ='" + status + "'";
                }
            }
            if (c == 0)
            {
                if (Dealerid == "1")
                {
                    str = @"     select DealerMaster.DealerName,citymaster.Name as Location,InvoiceHDR.InvoiceNo,
                    convert(varchar,InvoiceHDR.InvoiceDate,106) as [Invoice Date],ItemMaster.Description,dbo.udf_NumberToCurrency (sum(InvoiceDetailMaster.InvoiceQty),'IND') 
 as InvoiceQty ,
                    convert(varchar,GoodReceipt.WhenEntered,106) as [Delivery Date],dbo.udf_NumberToCurrency (sum(GoodsReceiptItem.ReceiptQty),'IND')  as ReceiptQty,
                     (select case when PurchaseOrder.POTypeID='2' then customermaster.customername 
                    when PurchaseOrder.POTypeID<>'2' then null end) as [E1 Customer]  from InvoiceHDR
                     left  join InvoiceDetailMaster on InvoiceHDR.InvoiceNo=InvoiceDetailMaster.InvoiceNo
                    left join ItemMaster on InvoiceDetailMaster.ItemID=ItemMaster.ItemNo
                     join DealerMaster on InvoiceHDR.Payer=DealerMaster.Dealer_SAP_ID
                    left join statemaster on statemaster.region_code = dealermaster.regionstateid
                   left  join citymaster on citymaster.regioncode = statemaster.region_code and citymaster.citycode=dealermaster.dealercity 
                    left join GoodReceipt on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo
                    left join GoodsReceiptItem on GoodsReceiptItem.InvoiceDetailID=InvoiceDetailMaster.InvoiceDetailID
                    left join PurchaseOrder on PurchaseOrder.POID=InvoiceHDR.POPortalID 
					left  join customermaster on PurchaseOrder.CustomerID=CustomerMaster.CustomerID   "
        + WhereText +
                           @" group by DealerMaster.DealerName,citymaster.Name ,InvoiceHDR.InvoiceNo,
                    InvoiceHDR.InvoiceDate,ItemMaster.Description,
                    GoodReceipt.WhenEntered,
                     PurchaseOrder.POTypeID,customermaster.customername  ";
                }

                else
                {
                    str = @"     select DealerMaster.DealerName,citymaster.Name as Location,InvoiceHDR.InvoiceNo,
                    convert(varchar,InvoiceHDR.InvoiceDate,106) as [Invoice Date],ItemMaster.Description,dbo.udf_NumberToCurrency (sum(InvoiceDetailMaster.InvoiceQty),'IND') 
 as InvoiceQty ,
                    convert(varchar,GoodReceipt.WhenEntered,106) as [Delivery Date],dbo.udf_NumberToCurrency (sum(GoodsReceiptItem.ReceiptQty),'IND')  as ReceiptQty,
                     (select case when PurchaseOrder.POTypeID='2' then customermaster.customername 
                    when PurchaseOrder.POTypeID<>'2' then null end) as [E1 Customer]  from InvoiceHDR
              left  join InvoiceDetailMaster on InvoiceHDR.InvoiceNo=InvoiceDetailMaster.InvoiceNo
                    left join ItemMaster on InvoiceDetailMaster.ItemID=ItemMaster.ItemNo
                     join DealerMaster on InvoiceHDR.Payer=DealerMaster.Dealer_SAP_ID
                    left join statemaster on statemaster.region_code = dealermaster.regionstateid
                   left  join citymaster on citymaster.regioncode = statemaster.region_code and citymaster.citycode=dealermaster.dealercity 
                    left join GoodReceipt on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo
                    left join GoodsReceiptItem on GoodsReceiptItem.InvoiceDetailID=InvoiceDetailMaster.InvoiceDetailID
                    left join PurchaseOrder on PurchaseOrder.POID=InvoiceHDR.POPortalID 
					left  join customermaster on PurchaseOrder.CustomerID=CustomerMaster.CustomerID   "
+ WhereText +
                  @" group by DealerMaster.DealerName,citymaster.Name ,InvoiceHDR.InvoiceNo,
                    InvoiceHDR.InvoiceDate,ItemMaster.Description,
                    GoodReceipt.WhenEntered,
                     PurchaseOrder.POTypeID,customermaster.customername  ";
                }

                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
                Session["DisPriInvoice"] = str;
                Session["DisPriInvoiceName"] = ddlDistributor.SelectedItem;
                if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
                {
                    gvDisplayPrimaryInvoice.DataSource = dsDetails;
                    gvDisplayPrimaryInvoice.DataBind();
                    foreach (GridViewRow row in gvDisplayPrimaryInvoice.Rows)
                    {
                        count++;
                        Label lblInvoiceQty = (Label)row.FindControl("lblInvoiceQty");
                        Label lblReceiptQty = (Label)row.FindControl("lblReceiptQty");



                        if (lblInvoiceQty.Text == "")
                        {
                            lblInvoiceQty.Text = "0";


                        }


                        sum1 = Convert.ToDecimal(lblInvoiceQty.Text) + sum1;
                        lblInvoiced.Text = Convert.ToString(sum1);

                        if (lblReceiptQty.Text == "")
                        {
                            lblReceiptQty.Text = "0";


                        }
                        sum = Convert.ToDecimal(lblReceiptQty.Text) + sum;
                        lblReciept.Text = Convert.ToString(sum);



                        a = Convert.ToDecimal(sum);
                        b = Convert.ToDecimal(sum1);

                        lblInvoiced.Text = b.ToString("#,##0.##");
                        lblReciept.Text = a.ToString("#,##0.##");




                    }
                }

                else
                {
                    gvDisplayPrimaryInvoice.DataSource = null;
                    gvDisplayPrimaryInvoice.DataBind();
                    uscMsgBox1.AddMessage("No record found!!!", uscMsgBox.enmMessageType.Attention);
                }

            }




        }

        public SortDirection dir
        {
            get
            {
                if (ViewState["dirState"] == null)
                {
                    ViewState["dirState"] = SortDirection.Ascending;
                }
                return (SortDirection)ViewState["dirState"];
            }
            set
            {
                ViewState["dirState"] = value;
            }

        }

        protected void btnDownloadToExcel_Click(object sender, ImageClickEventArgs e)
        {
            string Query = Session["DisPriInvoice"].ToString();
            string Filename = "DisplayPrimaryInvoiceRep_("+ Session["DisPriInvoiceName"].ToString()+")";
            DownLoadExcelFile obj = new DownLoadExcelFile();
            string Result = obj.DownloadToExcel(Query, Filename);
            string Msg = Result == "No Data Found" ? Result : "Error Occured";
            ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('" + Msg + "');", true);
        }
    }
}

