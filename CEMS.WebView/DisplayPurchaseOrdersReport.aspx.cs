using CEMS.DataAccess;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using CEMS.WebView.UserControls;
using OfficeOpenXml;
using System.IO;
using Utility.DataAccessUtility;

namespace CEMS.WebView
{
    public partial class DisplayPurchaseOrdersReport : System.Web.UI.Page
    {
        DisplayPurchaseOrdersDataAcess dpoda = new DisplayPurchaseOrdersDataAcess();
        decimal sum = 0;
        decimal sum1 = 0;
        decimal sum2 = 0;
        decimal a = 0;
        decimal b = 0;
        int count = 0;
        decimal add = 0;
        decimal c = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack)
            {
                Session["DisPurOrderReport"] = "";
                Session["DistributorName"] = "";
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Display Purchase Orders Report";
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

                GetPOStatus();
                GetPONumber();
                //   GetPOMonth();
                //GetPODate();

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
            DataSet ds = dpoda.FillDealerName(userid);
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

        private void GetPOStatus()
        {
            string Designation = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            string Dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Dealerid"];
            string Userid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Userid"];
            DataSet ds = dpoda.FillPOStatus();
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlPOStatus.DataSource = ds;
                    ddlPOStatus.DataTextField = "POStatus";
                    ddlPOStatus.DataValueField = "POStatusID";
                    ddlPOStatus.DataBind();
                }
                else
                {
                    ddlPOStatus.DataSource = null;
                    ddlPOStatus.DataBind();
                }
            }
            catch
            {

            }
        }

        private void GetPOType()
        {

            DataSet ds = dpoda.FillPOType();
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

        private void GetPONumber()
        {
            string Designation = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            string Dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Dealerid"];
            string Userid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Userid"];
            DataSet ds = dpoda.FillPONumber(Designation, Dealerid, Userid, "");
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlPONumber.DataSource = ds;
                    ddlPONumber.DataTextField = "PONumber";
                    ddlPONumber.DataValueField = "poid";
                    ddlPONumber.DataBind();
                }
                else
                {
                    ddlPONumber.DataSource = null;
                    ddlPONumber.DataBind();
                }
            }
            catch
            {

            }
        }

        //private void GetPOMonth()
        //{

        //    DataSet ds = dpoda.FillPOMonth();
        //    try
        //    {
        //        if (Common.IsValidDataSet(ds))
        //        {
        //            ddlPOMonth.DataSource = ds;
        //            ddlPOMonth.DataTextField = "Month";
        //            ddlPOMonth.DataValueField = "MonthID";
        //            ddlPOMonth.DataBind();
        //        }
        //        else
        //        {
        //            ddlPOMonth.DataSource = null;
        //            ddlPOMonth.DataBind();
        //        }
        //    }
        //    catch
        //    {

        //    }
        //}

        //private void GetPODate()
        //{
        //    string Designation = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
        //    string Dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Dealerid"];
        //    string Userid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Userid"];
        //    DataSet ds = dpoda.FillPODate(Designation, Dealerid, Userid);
        //    try
        //    {
        //        if (Common.IsValidDataSet(ds))
        //        {
        //            ddlPODate.DataSource = ds;
        //            ddlPODate.DataTextField = "WhenEntered";
        //           // ddlPODate.DataValueField = "poid";
        //            ddlPODate.DataBind();
        //        }
        //        else
        //        {
        //            ddlPODate.DataSource = null;
        //            ddlPODate.DataBind();
        //        }
        //    }
        //    catch
        //    {

        //    }
        //}

        protected void btnSearch_Click(object sender, EventArgs e)
        {
           
            FilterValues();
        }

        protected void ddlDistributor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlDistributor.SelectedValue == "0")
            {
                GetPONumber();
            }
            else
            {
                string Designation = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
                string Dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Dealerid"];
                string Userid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Userid"];
                DataSet ds = dpoda.FillPONumber(Designation, Dealerid, Userid, ddlDistributor.SelectedValue);
                try
                {
                    if (Common.IsValidDataSet(ds))
                    {
                        ddlPONumber.DataSource = ds;
                        ddlPONumber.DataTextField = "PONumber";
                        ddlPONumber.DataValueField = "poid";
                        ddlPONumber.DataBind();
                    }
                    else
                    {
                        ddlPONumber.DataSource = null;
                        ddlPONumber.DataBind();
                    }
                }
                catch
                {

                }
            }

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
            //if (ddlPODate.SelectedIndex!=0)
            //{
            //    if (WhereText != "")
            //    {
            //        WhereText += "and convert(varchar,PurchaseOrder.WhenEntered,106) = '" + ddlPODate.SelectedItem.Text + "'";
            //    }
            //    else
            //    {
            //        WhereText = "where convert(varchar,PurchaseOrder.WhenEntered,106) = '" + ddlPODate.SelectedItem.Text + "'";
            //    }
            //}


            //if (ddlPOMonth.SelectedIndex != 0)
            //{
            //    if (WhereText != "")
            //    {
            //        WhereText += "and PurchaseOrder.WhenEntered between '" + ddlPOMonth.SelectedValue.ToString() + "'";
            //    }
            //    else
            //    {
            //        WhereText = "where PurchaseOrder.WhenEntered between '" + ddlPOMonth.SelectedValue.ToString() + "'";
            //    }
            //}

            if (ddlPONumber.SelectedIndex != 0)
            {
                if (WhereText != "")
                {
                    WhereText += " and PurchaseOrder.poNumber = '" + ddlPONumber.SelectedItem.Text + "'";
                }
                else
                {
                    WhereText = " where PurchaseOrder.poNumber = '" + ddlPONumber.SelectedItem.Text + "'";
                }
            }



            if (ddlPOStatus.SelectedIndex != 0)
            {
                if (WhereText != "")
                {
                    WhereText += " and PurchaseOrder.POStatusID = '" + ddlPOStatus.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = " where PurchaseOrder.POStatusID = '" + ddlPOStatus.SelectedValue.ToString() + "'";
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

            if (Dealerid == "1")
            {
                if (DID == "2" || DID == "4" || DID == "7" || DID == "9" || DID == "5" || DID == "14")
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
                    WhereText += " and DealerMaster.DealerId ='" + Dealerid + "'";
                }
                else
                {
                    WhereText = " where DealerMaster.DealerId ='" + Dealerid + "'";
                }
            }

            if (txtProductDescription.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += " and itemmaster.ItemId ='" + Session["ProductId"].ToString() + "'";
                }
                else
                {
                    WhereText = " where itemmaster.ItemId ='" + Session["ProductId"].ToString() + "'";
                }
            }


            if (Dealerid == "1")
            {
                str = @"select  DealerMaster.DealerName,citymaster.name as Location, PONumber,
convert(varchar,purchaseorder.WhenEntered,106) as [PO Date],ItemMaster.Description as [Product Description],
isnull((PurchaseOrderItem.Qty),0) as [P O Quantity KG],
isnull(Sum(InvoiceDetailMaster.InvoiceQty),0) as [Invoiced Qty KG],
( isnull((PurchaseOrderItem.Qty),0)-isnull(Sum(InvoiceDetailMaster.InvoiceQty),0) ) as [Balance Qty KG],POStatus,
(select case when PurchaseOrder.POTypeID='2' then customermaster.CustomerName 
when PurchaseOrder.POTypeID<>'2' then null end) as [E1 Customer] from purchaseorder
left join PurchaseOrderItem on PurchaseOrderItem.poid=PurchaseOrder.poid
left join ItemMaster on PurchaseOrderItem.ModelID=ItemMaster.ItemID
left join DealerMaster on purchaseorder.DealerID=DealerMaster.DealerID
left join statemaster on statemaster.region_code = dealermaster.regionstateid
left join citymaster on citymaster.regioncode = statemaster.region_code and citymaster.citycode=dealermaster.dealercity 
left join InvoiceHDR on InvoiceHDR.POPortalID=PurchaseOrder.POID
left join InvoiceDetailMaster on InvoiceDetailMaster.PortalPOItemNo=PurchaseOrderItem.POItemId
left join customermaster on PurchaseOrder.CustomerID=CustomerMaster.CustomerID 
left join POStatusMaster on POStatusMaster.postatusid=PurchaseOrder.postatusid "
                     + WhereText +
                     @"    group by DealerMaster.DealerName,citymaster.name , PONumber,
    purchaseorder.WhenEntered,ItemMaster.Description,PurchaseOrder.POTypeID
	,customermaster.CustomerName
	,PurchaseOrderItem.Qty,POStatus";
            }

            else
            {
                str = @"select  DealerMaster.DealerName,citymaster.name as Location, PONumber,
convert(varchar,purchaseorder.WhenEntered,106) as [PO Date],ItemMaster.Description as [Product Description],
isnull((PurchaseOrderItem.Qty),0) as [P O Quantity KG],
isnull(Sum(InvoiceDetailMaster.InvoiceQty),0) as [Invoiced Qty KG],
( isnull((PurchaseOrderItem.Qty),0)-isnull(Sum(InvoiceDetailMaster.InvoiceQty),0) ) as [Balance Qty KG],POStatus,
(select case when PurchaseOrder.POTypeID='2' then customermaster.CustomerName 
when PurchaseOrder.POTypeID<>'2' then null end) as [E1 Customer] from purchaseorder
left join PurchaseOrderItem on PurchaseOrderItem.poid=PurchaseOrder.poid
left join ItemMaster on PurchaseOrderItem.ModelID=ItemMaster.ItemID
left join DealerMaster on purchaseorder.DealerID=DealerMaster.DealerID
left join statemaster on statemaster.region_code = dealermaster.regionstateid
left join citymaster on citymaster.regioncode = statemaster.region_code and citymaster.citycode=dealermaster.dealercity 
left join InvoiceHDR on InvoiceHDR.POPortalID=PurchaseOrder.POID
left join InvoiceDetailMaster on InvoiceDetailMaster.PortalPOItemNo=PurchaseOrderItem.POItemId
left join customermaster on PurchaseOrder.CustomerID=CustomerMaster.CustomerID 
left join POStatusMaster on POStatusMaster.postatusid=PurchaseOrder.postatusid"
                     + WhereText +
                     @"    group by DealerMaster.DealerName,citymaster.name , PONumber,
    purchaseorder.WhenEntered,ItemMaster.Description,PurchaseOrder.POTypeID
	,customermaster.CustomerName
	,PurchaseOrderItem.Qty,POStatus";
            }


            Session["DisPurOrderReport"] = str;
            Session["DistributorName"] = ddlDistributor.SelectedItem;
                
            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);


            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvDisplayPrimaryInvoice.DataSource = dsDetails;
                gvDisplayPrimaryInvoice.DataBind();


                foreach (GridViewRow row in gvDisplayPrimaryInvoice.Rows)
                {
                    count++;
                    Label lblPOQuantityKG = (Label)row.FindControl("lblPOQuantityKG");
                    Label lblInvoicedQtyKG = (Label)row.FindControl("lblInvoicedQtyKG");
                    Label lblBalanceQtyKG = (Label)row.FindControl("lblBalanceQtyKG");


                    if (lblPOQuantityKG.Text == "")
                    {
                        lblPOQuantityKG.Text = "0";


                    }

                    sum1 = Convert.ToDecimal(lblPOQuantityKG.Text) + sum1;
                    lblPOQuantity.Text = Convert.ToString(sum1);

                    if (lblInvoicedQtyKG.Text == "")
                    {
                        lblInvoicedQtyKG.Text = "0";


                    }
                    sum = Convert.ToDecimal(lblInvoicedQtyKG.Text) + sum;
                    lblInvoiced.Text = Convert.ToString(sum);

                    if (lblBalanceQtyKG.Text == "")
                    {
                        lblBalanceQtyKG.Text = "0";


                    }
                    sum2 = Convert.ToDecimal(lblBalanceQtyKG.Text) + sum2;
                    lblBalance.Text = Convert.ToString(sum2);

                    a = Convert.ToDecimal(sum);
                    b = Convert.ToDecimal(sum1);
                    c = Convert.ToDecimal(sum2);
                    lblInvoiced.Text = a.ToString("#,##0.##");
                    lblPOQuantity.Text = b.ToString("#,##0.##");
                    lblBalance.Text = c.ToString("#,##0.##");



                }
            }

            else
            {
                gvDisplayPrimaryInvoice.DataSource = null;
                gvDisplayPrimaryInvoice.DataBind();
                uscMsgBox1.AddMessage("No record found!!!", uscMsgBox.enmMessageType.Attention);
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
            string Query = Session["DisPurOrderReport"].ToString();
            string Filename = "DisplayPurchaseOrderRep_(" + Session["DistributorName"].ToString() + ")";
            DownLoadExcelFile obj = new DownLoadExcelFile();
            string Result = obj.DownloadToExcel(Query, Filename);
            string Msg = Result == "No Data Found" ? Result : "Error Occured";
            ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('" + Msg + "');", true);
        }
    }
}
