using CEMS.DataAccess;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utility.DataAccessUtility;

namespace CEMS.WebView
{
    public partial class PO_TAT_PerformanceTillDeliveryReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["PO_TATPerTilDel"] = "";
                Session["PO_TATPerTilDelName"] = "";
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "PO TAT Performance Till Delivery Report";
                GetDealerName();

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
            PrimaryDeliveryPerformanceReportDataAccess PDRDA = new PrimaryDeliveryPerformanceReportDataAccess();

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
            DataSet ds = PDRDA.FillDealerName(userid);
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

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("PO_TAT_PerformanceTillDeliveryReport.aspx");
        }
        private void fillgrid()
        {
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            string Dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string WhereText = "";
            string str = "";
            DataSet dsDetails = new DataSet();
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and PurchaseOrder.WhenEntered between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
                else
                {
                    WhereText = "where PurchaseOrder.WhenEntered between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
            }

            if (Dealerid == "1")
            {
                if (DID == "2" || DID == "4" || DID == "7" || DID == "5" || DID == "9" || DID == "14")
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




            if (Dealerid == "1")
            {
                str = @"select DealerMaster.DealerName,citymaster.name as Location,PONumber,
                        convert(varchar,PurchaseOrder.WhenEntered,106) as [P O Creation Date],
                        (case when POStatusID='2' then convert(varchar,PurchaseOrder.poraiseddate,106) else null end) as [P O Raise Date],
                        (case when InvoiceHDR.InvoiceType='F6' then convert(varchar,InvoiceHDR.InvoiceDate,106) else null end) as [Proforma Date],
                        convert(varchar,POPaymentMaster.WhenEntered,106) as [Payment Notification Date],
                        (case when InvoiceHDR.InvoiceType='F2' then convert(varchar,InvoiceHDR.InvoiceDate,106) else null end) as [Invoice Date],
                        convert(varchar,GoodReceipt.WhenEntered,106) as [Delivery Date],
                        sum(PurchaseOrderItem.Qty) as [P O Quantity KG],
                        (case when InvoiceHDR.InvoiceType='F6' then sum(InvoiceDetailMaster.InvoiceQty) else null end  ) as [Proforma Quantity Kg],
                        sum(InvoiceDetailMaster.InvoiceQty) as [Invoice Quantity Kg],
                        sum(GoodsReceiptItem.ReceiptQty) as [Delivery Quantity Kg],
                        datediff(day,PurchaseOrder.WhenEntered,PurchaseOrder.poraiseddate)as [PO Creation to Raise PO],
                        datediff(day,PurchaseOrder.poraiseddate,(select case when InvoiceHDR.InvoiceType='F6' then convert(varchar,InvoiceHDR.InvoiceDate,106) else null end )) as [Raise PO to Proforma Invoice],
                        datediff(day,InvoiceHDR.InvoiceDate,POPaymentMaster.WhenEntered) as [Proforma Invoice to Payment Notification], 
                        datediff(day,POPaymentMaster.WhenEntered,InvoiceHDR.InvoiceDate) as [Payment to Invoice],
                        datediff(day,InvoiceHDR.InvoiceDate,GoodReceipt.WhenEntered) as [Invoice to Delivery],
                        datediff(day,PurchaseOrder.WhenEntered,InvoiceHDR.InvoiceDate) as [PO to Invoice],
                        (case when InvoiceHDR.InvoiceType='F6' then sum(InvoiceHDR.InvoiceAmount) else null end) as [Proforma Invoice Amt Rs],
                        sum(POPaymentMaster.SettlementAmount) as [Payment Notification Amt] from PurchaseOrder	
                        left join DealerMaster on PurchaseOrder.dealerid=DealerMaster.DealerID
                        left join statemaster on statemaster.region_code = dealermaster.regionstateid
                        left join citymaster on citymaster.regioncode = statemaster.region_code and citymaster.citycode=dealermaster.dealercity
                        left join InvoiceHDR on PurchaseOrder.POID=InvoiceHDR.POPortalID 
                        left join PurchaseOrderItem on PurchaseOrder.poid=PurchaseOrderItem.poid
                        left join GoodReceipt on GoodReceipt.InvoiceNo=InvoiceHDR.InvoiceNo
                        left join InvoiceDetailMaster on InvoiceDetailMaster.InvoiceID=InvoiceHDR.InvoiceID
                        left join GoodsReceiptItem on InvoiceDetailMaster.InvoiceDetailID=GoodsReceiptItem.InvoiceDetailID
                        left join POPaymentMaster on InvoiceHDR.InvoiceNo=POPaymentMaster.InvoiceNo "
                            + WhereText +
                           @"group by DealerName,name,PONumber,PurchaseOrder.WhenEntered,InvoiceHDR.InvoiceDate,
                            GoodReceipt.WhenEntered,
                            POPaymentMaster.WhenEntered,InvoiceHDR.InvoiceType,PurchaseOrder.poraiseddate,POStatusID
                            order by DealerName ";
            }

            else
            {
                str = @"select DealerMaster.DealerName,citymaster.name as Location,PONumber,
                        convert(varchar,PurchaseOrder.WhenEntered,106) as [P O Creation Date],
                        (case when POStatusID='2' then convert(varchar,PurchaseOrder.poraiseddate,106) else null end) as [P O Raise Date],
                        (case when InvoiceHDR.InvoiceType='F6' then convert(varchar,InvoiceHDR.InvoiceDate,106) else null end) as [Proforma Date],
                        convert(varchar,POPaymentMaster.WhenEntered,106) as [Payment Notification Date],
                        (case when InvoiceHDR.InvoiceType='F2' then convert(varchar,InvoiceHDR.InvoiceDate,106) else null end) as [Invoice Date],
                        convert(varchar,GoodReceipt.WhenEntered,106) as [Delivery Date],
                        sum(PurchaseOrderItem.Qty) as [P O Quantity KG],
                        (case when InvoiceHDR.InvoiceType='F6' then sum(InvoiceDetailMaster.InvoiceQty) else null end  ) as [Proforma Quantity Kg],
                        sum(InvoiceDetailMaster.InvoiceQty) as [Invoice Quantity Kg],
                        sum(GoodsReceiptItem.ReceiptQty) as [Delivery Quantity Kg],
                        datediff(day,PurchaseOrder.WhenEntered,PurchaseOrder.poraiseddate)as [PO Creation to Raise PO],
                        datediff(day,PurchaseOrder.poraiseddate,(select case when InvoiceHDR.InvoiceType='F6' then convert(varchar,InvoiceHDR.InvoiceDate,106) else null end )) as [Raise PO to Proforma Invoice],
                        datediff(day,InvoiceHDR.InvoiceDate,POPaymentMaster.WhenEntered) as [Proforma Invoice to Payment Notification], 
                        datediff(day,POPaymentMaster.WhenEntered,InvoiceHDR.InvoiceDate) as [Payment to Invoice],
                        datediff(day,InvoiceHDR.InvoiceDate,GoodReceipt.WhenEntered) as [Invoice to Delivery],
                        datediff(day,PurchaseOrder.WhenEntered,InvoiceHDR.InvoiceDate) as [PO to Invoice],
                        (case when InvoiceHDR.InvoiceType='F6' then sum(InvoiceHDR.InvoiceAmount) else null end) as [Proforma Invoice Amt Rs],
                        sum(POPaymentMaster.SettlementAmount) as [Payment Notification Amt] from PurchaseOrder	
                        left join DealerMaster on PurchaseOrder.dealerid=DealerMaster.DealerID
                        left join statemaster on statemaster.region_code = dealermaster.regionstateid
                        left join citymaster on citymaster.regioncode = statemaster.region_code and citymaster.citycode=dealermaster.dealercity
                        left join InvoiceHDR on PurchaseOrder.POID=InvoiceHDR.POPortalID 
                        left join PurchaseOrderItem on PurchaseOrder.poid=PurchaseOrderItem.poid
                        left join GoodReceipt on GoodReceipt.InvoiceNo=InvoiceHDR.InvoiceNo
                        left join InvoiceDetailMaster on InvoiceDetailMaster.InvoiceID=InvoiceHDR.InvoiceID
                        left join GoodsReceiptItem on InvoiceDetailMaster.InvoiceDetailID=GoodsReceiptItem.InvoiceDetailID
                        left join POPaymentMaster on InvoiceHDR.InvoiceNo=POPaymentMaster.InvoiceNo "
                           + WhereText +
                        @"group by DealerName,name,PONumber,PurchaseOrder.WhenEntered,InvoiceHDR.InvoiceDate,
                        GoodReceipt.WhenEntered,
                        POPaymentMaster.WhenEntered,InvoiceHDR.InvoiceType,PurchaseOrder.poraiseddate,POStatusID
                        order by DealerName ";
            }


            Session["PO_TATPerTilDel"] = str;
            Session["PO_TATPerTilDelName"] = ddlDistributor.SelectedItem;
            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);


            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvPO_TAT_PerformanceTillDeliveryReport.DataSource = dsDetails;
                gvPO_TAT_PerformanceTillDeliveryReport.DataBind();
            }

            else
            {
                gvPO_TAT_PerformanceTillDeliveryReport.DataSource = null;
                gvPO_TAT_PerformanceTillDeliveryReport.DataBind();
                uscMsgBox1.AddMessage("No record found!!!", uscMsgBox.enmMessageType.Attention);
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            fillgrid();
        }

        protected void gvPO_TAT_PerformanceTillDeliveryReport_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPO_TAT_PerformanceTillDeliveryReport.PageIndex = e.NewPageIndex;
            fillgrid();
        }

        protected void gvPO_TAT_PerformanceTillDeliveryReport_Sorting(object sender, GridViewSortEventArgs e)
        {
            fillgrid();

            DataSet ds = (DataSet)gvPO_TAT_PerformanceTillDeliveryReport.DataSource;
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

                gvPO_TAT_PerformanceTillDeliveryReport.DataSource = dsSorted;
                gvPO_TAT_PerformanceTillDeliveryReport.DataBind();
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
            string Query = Session["PO_TATPerTilDel"].ToString();
            string Filename = "PO_TATPerTilDelRep_("+ Session["PO_TATPerTilDelName"].ToString() + ")";
            DownLoadExcelFile obj = new DownLoadExcelFile();
            string Result = obj.DownloadToExcel(Query, Filename);
            string Msg = Result == "No Data Found" ? Result : "Error Occured";
            ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('" + Msg + "');", true);
        }

    }
}