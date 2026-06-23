using CEMS.DataAccess;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utility.DataAccessUtility;

namespace CEMS.WebView
{
    public partial class PrimaryDeliveryPerformanceReport : System.Web.UI.Page
    {
        PrimaryDeliveryPerformanceReportDataAccess PDRDA = new PrimaryDeliveryPerformanceReportDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["PriQuery"] = "";
                Session["PriDistributorName"] = "";
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Primary Delivery Performance Report";
                GetDealerName();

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

        protected void txtProductDescription_TextChanged(object sender, EventArgs e)
        {
            string Cid = hfProductId.Value;
            {
                Session["ProductId"] = Cid;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            fillgrid();
        }

        [WebMethod]
        public static string DisplayInformation(string id,string Dealer,string productDescription,string InvoiceStatus,string FromDateValue,string TodateValue)
        {

           
            DataSet ds = new DataSet();
            ds = PrimaryDeliveryPerformanceReportDataAccess.BindDetails_PreviousMeetings(id, Dealer, productDescription, InvoiceStatus, FromDateValue, TodateValue);

            string html = "";
            html = " <div class='modal-dialog'>";
            html += "<div class='modal-content'>";
            html += "  <div class='modal-header'>";
         html+= ("<button type='button' class='close' data-dismiss='modal' aria-hidden='true'>&times;</button>");
            html+=("<h4 class='modal-title'> View Details </h4>");
            html+=(" </div>");
            html += ("<form action='#' method='post'>");
            html += ("<div class='modal-body'>");

            html += ("<table  class='table table-bordered table-striped' width='100%'><tr>");
            html += "<table Class=" + "\"table table-bordered table - striped\"" + ">";//<col align="+"\"right\""+">
                                                                                      //add header row
            html += "<tr>";
            for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
                html += "<td align=" + "\"center\"" + ">" + ds.Tables[0].Columns[i].ColumnName + "</td>";
            html += "</tr>";
            //add rows
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                html += "<tr>";
                for (int j = 0; j < ds.Tables[0].Columns.Count; j++)
                    //if(ds.Tables[0].Columns.Count==j || ds.Tables[0].Columns.Count == j-1)
                    //{
                    html += "<td align=" + "\"right\"" + ">" + ds.Tables[0].Rows[i][j].ToString() + "</td>";
                //}
                //else
                //{
                //    html += "<td>" + ds.Tables[0].Rows[i][j].ToString() + "</td>";
                //}

                html += "</tr>";
            }

            html += ("</tr></table>");


            html += (" </div>");
            html += (" <div class='modal-footer clearfix'>");

            html += ("  <button type='button' class='btn btn-danger' data-dismiss='modal'><i class='fa fa-times'></i> Discard</button>");
            html += ("</div>");
            html += (" </form>");

            html += (" </div>");
            html += ("</div>");

            return html;
            // return BindDetailsHTML(ds);

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("PrimaryDeliveryPerformanceReport.aspx");
        }

        protected void ddlDistributor_SelectedIndexChanged(object sender, EventArgs e)
        {
            hfDistributorID.Value = ddlDistributor.SelectedValue.ToString();
        }

        protected void ddlInvoiceStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            hfInvoiceStatus.Value = ddlInvoiceStatus.ToString();
        }

        protected void gvPrimaryDeliveryPerformanceReport_Sorting(object sender, GridViewSortEventArgs e)
        {
            fillgrid();

            DataSet ds = (DataSet)gvPrimaryDeliveryPerformanceReport.DataSource;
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

                gvPrimaryDeliveryPerformanceReport.DataSource = dsSorted;
                gvPrimaryDeliveryPerformanceReport.DataBind();
            }
        }

        private void fillgrid()
        {
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            string Dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

            string status = "";
            string WhereText = "";
            string str = "";
            DataSet dsDetails = new DataSet();
            if (txtFromDate.Text != "" && txtToDate.Text != "")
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

            if (ddlInvoiceStatus.SelectedValue != "0")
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
            if (Dealerid == "1")
            {
                str = @"    select  DealerMaster.DealerName as [Distributor Name],citymaster.name as Location,InvoiceHDR.InvoiceNo as id,
                        convert(varchar,InvoiceHDR.InvoiceDate,106) as [Invoice Date],
                        isnull(sum(InvoiceDetailMaster.InvoiceQty),0) as [Invoiced Qty KG],convert(varchar,GoodReceipt.WhenEntered,106) as [Delivery Date],
                        isnull(sum(GoodsReceiptItem.ReceiptQty),0) as [Delivered Qty KG],
                        (select case when PurchaseOrder.POTypeID='2' then customermaster.customername 
                         when PurchaseOrder.POTypeID<>'2' then null end) as [E1 Customer] ,
                          datediff(day,InvoiceHDR.InvoiceDate,GoodReceipt.WhenEntered) as [Delivered in No of Days], 
                        (isnull(sum(InvoiceDetailMaster.InvoiceQty),0)-isnull(sum(GoodsReceiptItem.ReceiptQty),0)) as [Not Delivered Qty KG] from InvoiceHDR
                        left join GoodReceipt on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo
                         join DealerMaster on DealerMaster.Dealer_SAP_ID=InvoiceHDR.payer
                        left join statemaster on statemaster.region_code = dealermaster.regionstateid
                        left join citymaster on citymaster.regioncode = statemaster.region_code and citymaster.citycode=dealermaster.dealercity 
                        left join purchaseorder on invoicehdr.POPortalID=purchaseorder.POID
                        left join InvoiceDetailMaster on InvoiceHDR.InvoiceID=InvoiceDetailMaster.InvoiceID
	                    left join ItemMaster on InvoiceDetailMaster.ItemID=ItemMaster.itemno
                        left join GoodsReceiptItem on InvoiceDetailMaster.InvoiceDetailID=GoodsReceiptItem.InvoiceDetailID
                        left join customermaster on customermaster.customerid=PurchaseOrder.CustomerID "
                           + WhereText + @"group by DealerMaster.DealerName,citymaster.name,InvoiceHDR.InvoiceNo,InvoiceHDR.InvoiceDate,GoodReceipt.WhenEntered
                        ,PurchaseOrder.POTypeID,PurchaseOrder.CustomerID ,customermaster.customername   ";


            }
            else
            {
                str = @"    select  DealerMaster.DealerName as [Distributor Name],citymaster.name as Location,InvoiceHDR.InvoiceNo as id,
                        convert(varchar,InvoiceHDR.InvoiceDate,106) as [Invoice Date],
                        isnull(sum(InvoiceDetailMaster.InvoiceQty),0) as [Invoiced Qty KG],convert(varchar,GoodReceipt.WhenEntered,106) as [Delivery Date],
                        isnull(sum(GoodsReceiptItem.ReceiptQty),0) as [Delivered Qty KG],
                        (select case when PurchaseOrder.POTypeID='2' then customermaster.customername 
                         when PurchaseOrder.POTypeID<>'2' then null end) as [E1 Customer] ,
                          datediff(day,InvoiceHDR.InvoiceDate,GoodReceipt.WhenEntered) as [Delivered in No of Days], 
                        (isnull(sum(InvoiceDetailMaster.InvoiceQty),0)-isnull(sum(GoodsReceiptItem.ReceiptQty),0)) as [Not Delivered Qty KG] from InvoiceHDR
                        left join GoodReceipt on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo
                         join DealerMaster on DealerMaster.Dealer_SAP_ID=InvoiceHDR.payer
                        left join statemaster on statemaster.region_code = dealermaster.regionstateid
                        left join citymaster on citymaster.regioncode = statemaster.region_code and citymaster.citycode=dealermaster.dealercity 
                        left join purchaseorder on invoicehdr.POPortalID=purchaseorder.POID
                        left join InvoiceDetailMaster on InvoiceHDR.InvoiceID=InvoiceDetailMaster.InvoiceID
	                    left join ItemMaster on InvoiceDetailMaster.ItemID=ItemMaster.itemno
                        left join GoodsReceiptItem on InvoiceDetailMaster.InvoiceDetailID=GoodsReceiptItem.InvoiceDetailID
                        left join customermaster on customermaster.customerid=PurchaseOrder.CustomerID "
                           + WhereText + @"group by DealerMaster.DealerName,citymaster.name,InvoiceHDR.InvoiceNo,InvoiceHDR.InvoiceDate,GoodReceipt.WhenEntered
                        ,PurchaseOrder.POTypeID,PurchaseOrder.CustomerID ,customermaster.customername   ";
            }
            Session["PriQuery"] = str;
            Session["PriDistributorName"] = ddlDistributor.SelectedItem;

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);


            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvPrimaryDeliveryPerformanceReport.DataSource = dsDetails;
                gvPrimaryDeliveryPerformanceReport.DataBind();
            }

            else
            {
                uscMsgBox1.AddMessage("No record found!!!", uscMsgBox.enmMessageType.Attention);
                gvPrimaryDeliveryPerformanceReport.DataSource = null;
                gvPrimaryDeliveryPerformanceReport.DataBind();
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
            string Query = Session["PriQuery"].ToString();
            string Filename = "PriDelPerRep_("+ Session["PriDistributorName"].ToString() + ")";
            DownLoadExcelFile obj = new DownLoadExcelFile();
            string Result = obj.DownloadToExcel(Query, Filename);
            string Msg = Result == "No Data Found" ? Result : "Error Occured";
            ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('" + Msg + "');", true);
        }

        //public static string BindDetailsHTML(DataSet ds)
        //{


        //    StringBuilder sb = new StringBuilder();

        //    //sb.Append(" <div class='modal-dialog'>");
        //    //sb.Append("<div class='modal-content'>");
        //    //sb.Append("  <div class='modal-header'>");
        //    //sb.Append("<button type='button' class='close' data-dismiss='modal' aria-hidden='true'>&times;</button>");
        //    //sb.Append("<h4 class='modal-title'> View Details </h4>");
        //    //sb.Append(" </div>");
        //    //sb.Append("<form action='#' method='post'>");
        //    //sb.Append("<div class='modal-body'>");

        //    //sb.Append("<table  class='table table-bordered table-striped' width='100%'><tr>");



        //    //sb.Append("<td align=" + "left" + ">" + "Description" + "</td><td align=" + "left" + ">" + ds.Tables[0].Rows[0]["Description"].ToString() + "</td></tr>");
        //    //sb.Append("<td align=" + "left" + ">" + "Invoice Qty" + "</td><td align=" + "left" + ">" + ds.Tables[0].Rows[0]["Invoice Qty"].ToString() + "</td></tr>");
        //    //sb.Append("<td align=" + "left" + ">" + "Delivery Qty" + "</td><td align=" + "left" + ">" + ds.Tables[0].Rows[0]["Delivery Qty"].ToString() + "</td></tr>");
        //    //sb.Append("<td align=" + "left" + ">" + "Not Delivered Qty" + "</td><td align=" + "left" + ">" + ds.Tables[0].Rows[0]["Not Delivered Qty"].ToString() + "</td></tr>");

        //    ////sb.Append("<td align=" + "left" + ">" + "Previous visit" + "</td><td align=" + "left" + ">" + ds.Tables[0].Rows[0]["previous Date"].ToString() + "</td></tr>");



        //    //sb.Append("</tr></table>");


        //    //sb.Append(" </div>");
        //    //sb.Append(" <div class='modal-footer clearfix'>");

        //    //sb.Append("  <button type='button' class='btn btn-danger' data-dismiss='modal'><i class='fa fa-times'></i> Discard</button>");
        //    //sb.Append("</div>");
        //    //sb.Append(" </form>");

        //    //sb.Append(" </div>");
        //    //sb.Append("</div>");



        //    //return sb.ToString();


        //}

    }
}