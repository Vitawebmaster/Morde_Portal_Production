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
    public partial class DisplaySecondarySalesOrder : System.Web.UI.Page
    {
        DisplaySecondarySalesOrderDataAccess dssoda = new DisplaySecondarySalesOrderDataAccess();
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
                Session["DisSecSaleOrder"] = "";
                Session["DisSecSaleOrderName"] = "";
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Display Secondary Sales Order";
                GetSoStatus();
                GetDealerName();
                autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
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
            DataSet ds = dssoda.FillDealerName(userid);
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


        private void GetSoStatus()
        {
          
            DataSet ds = dssoda.FillSoStatus();
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlSOStatus.DataSource = ds;
                    ddlSOStatus.DataTextField = "Status";
                    ddlSOStatus.DataValueField = "SalesOrderStatusID";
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
        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@userid", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetCustomers_Customer360", parameter);
            List<string> parts = new List<string>();
            string cName, Cid;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                cName = row["CustomerName"].ToString();
                Cid = row["CustomerId"].ToString();
                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());
                parts.Add(item);
            }
            return parts;
        }

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            string Cid = hfcustomerID.Value;
            {
                Session["CustomerID"] = Cid;
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            fillgrid();
        }

        protected void gvDisplayPrimaryInvoice_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvDisplayPrimaryInvoice.PageIndex = e.NewPageIndex;
            fillgrid();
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
                    WhereText += "and SalesOrder.WhenEntered between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
                else
                {
                    WhereText = "where SalesOrder.WhenEntered between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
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
            if (txtCustomerName.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += " and CustomerMaster.CustomerID ='" + Session["CustomerID"].ToString() + "'";
                }
                else
                {
                    WhereText = " where CustomerMaster.CustomerID ='" + Session["CustomerID"].ToString() + "'";
                }
            }

            if (ddlSOStatus.SelectedIndex != 0)
            {
                if (WhereText != "")
                {
                    WhereText += " and SalesOrder.SalesOrderStatusID ='" + ddlSOStatus.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = " where SalesOrder.SalesOrderStatusID ='" + ddlSOStatus.SelectedValue.ToString() + "'";
                }
            }

            if (Dealerid == "1")
            {
                str = @"  select DealerMaster.DealerName as [Distributor Name],citymaster.name as [Location],
CustomerMaster.CustomerName as [Customer Name],
Location as [Customer Location],CustomerMaster.Address1 as [Delivery Address],
SalesOrder.SalesOrderNo,convert(varchar,SalesOrder.WhenEntered,106) as [S O Date],
itemmaster.Description as [Product Description],SalesOrderItems.Quantity as [S O Quantity KG],
sum(convert(decimal,SalesOrderBillItems.BilledQty)) as [Invoiced Qty KG],
(SalesOrderItems.Quantity-isnull(sum(convert(decimal,SalesOrderBillItems.BilledQty)),0)) as [Balance Qty KG]
from SalesOrder
left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID
left join statemaster on statemaster.region_code = dealermaster.regionstateid
left join citymaster on citymaster.regioncode = statemaster.region_code and citymaster.citycode=dealermaster.dealercity
left join CustomerMaster on CustomerMaster.CustomerID=SalesOrder.CustomerID
left join SalesOrderItems on SalesOrder.SalesOrderID=SalesOrderItems.SalesOrderID
left join itemmaster on itemmaster.itemid=SalesOrderItems.ModelID
left join SalesOrderBills on SalesOrder.SalesOrderID=SalesOrderBills.SONumber
left join SalesOrderBillItems on SalesOrderItems.salesorderitemid=SalesOrderBillItems.SalesOrderItemId "
                     + WhereText +
                     @" group by DealerMaster.DealerName ,citymaster.name ,
CustomerMaster.CustomerName,
Location ,CustomerMaster.Address1,
SalesOrder.SalesOrderNo,SalesOrder.WhenEntered,
itemmaster.Description ,SalesOrderItems.Quantity ";
            }

            else
            {
                str = @"  select DealerMaster.DealerName as [Distributor Name],citymaster.name as [Location],
CustomerMaster.CustomerName as [Customer Name],
Location as [Customer Location],CustomerMaster.Address1 as [Delivery Address],
SalesOrder.SalesOrderNo,convert(varchar,SalesOrder.WhenEntered,106) as [S O Date],
itemmaster.Description as [Product Description],SalesOrderItems.Quantity as [S O Quantity KG],
sum(convert(decimal,SalesOrderBillItems.BilledQty)) as [Invoiced Qty KG],
(SalesOrderItems.Quantity-isnull(sum(convert(decimal,SalesOrderBillItems.BilledQty)),0)) as [Balance Qty KG]
from SalesOrder
left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID
left join statemaster on statemaster.region_code = dealermaster.regionstateid
left join citymaster on citymaster.regioncode = statemaster.region_code and citymaster.citycode=dealermaster.dealercity
left join CustomerMaster on CustomerMaster.CustomerID=SalesOrder.CustomerID
left join SalesOrderItems on SalesOrder.SalesOrderID=SalesOrderItems.SalesOrderID
left join itemmaster on itemmaster.itemid=SalesOrderItems.ModelID
left join SalesOrderBills on SalesOrder.SalesOrderID=SalesOrderBills.SONumber
left join SalesOrderBillItems on SalesOrderItems.salesorderitemid=SalesOrderBillItems.SalesOrderItemId "
                     + WhereText +
                     @" group by DealerMaster.DealerName ,citymaster.name ,
CustomerMaster.CustomerName,
Location ,CustomerMaster.Address1,
SalesOrder.SalesOrderNo,SalesOrder.WhenEntered,
itemmaster.Description ,SalesOrderItems.Quantity ";
            }
            Session["DisSecSaleOrder"] = str;
            Session["DisSecSaleOrderName"] = ddlDistributor.SelectedItem;
            using (SqlConnection con = new SqlConnection(SqlHelper.ConnectionString()))
            {
                using (SqlCommand cmd = new SqlCommand(str))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter())
                    {
                        cmd.Connection = con;
                        sda.SelectCommand = cmd;
                        using (DataTable dt = new DataTable())
                        {
                            sda.Fill(dt);
                            decimal SOQ = 0;
                            decimal InvQ = 0;
                            decimal BalQ = 0;

                            foreach (DataRow dr in dt.Rows)
                            {
                                
                                dynamic value = dr[8].ToString();
                                if (!string.IsNullOrEmpty(value))
                                {
                                    SOQ += Convert.ToDecimal(value);
                                }
                                dynamic value2 = dr[9].ToString();
                                if (!string.IsNullOrEmpty(value2))
                                {
                                    InvQ += Convert.ToDecimal(value2);
                                }
                                dynamic value3 = dr[10].ToString();
                                if (!string.IsNullOrEmpty(value3))
                                {
                                    BalQ += Convert.ToDecimal(value3);
                                }
                            }
                            //BalQ = -BalQ;
                            

                            lblSO.Text = SOQ.ToString("#,##0.##") + " kg";
                            lblInvoiced.Text = InvQ.ToString("#,##0.##") + " kg";
                            lblBalance.Text = BalQ.ToString("#,##0.##") + " kg";

                        }
                    }
                }
            }


            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);


                        if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
                        {
                            gvDisplayPrimaryInvoice.DataSource = dsDetails;
                            gvDisplayPrimaryInvoice.DataBind();

                            //foreach (GridViewRow row in gvDisplayPrimaryInvoice.Rows)
                            //{
                            //    count++;
                            //    Label lblSOQuantityKG = (Label)row.FindControl("lblSOQuantityKG");
                            //    Label lblInvoicedQtyKG = (Label)row.FindControl("lblInvoicedQtyKG");
                            //    Label lblBalanceQtyKG = (Label)row.FindControl("lblBalanceQtyKG");


                            //    if (lblSOQuantityKG.Text == "")
                            //    {
                            //        lblSOQuantityKG.Text = "0";


                            //    }


                            //    sum1 = Convert.ToDecimal(lblSOQuantityKG.Text) + sum1;
                            //    lblSO.Text = Convert.ToString(sum1);

                            //    if (lblInvoicedQtyKG.Text == "")
                            //    {
                            //        lblInvoicedQtyKG.Text = "0";


                            //    }
                            //    sum = Convert.ToDecimal(lblInvoicedQtyKG.Text) + sum;
                            //    lblInvoiced.Text = Convert.ToString(sum);


                            //    if (lblBalanceQtyKG.Text == "")
                            //    {
                            //        lblBalanceQtyKG.Text = "0";


                            //    }
                            //    sum2 = Convert.ToDecimal(lblBalanceQtyKG.Text) + sum2;
                            //    lblBalance.Text = Convert.ToString(sum2);


                            //    a = Convert.ToDecimal(sum);
                            //    b = Convert.ToDecimal(sum1);
                            //    c = Convert.ToDecimal(sum2);

                            //    lblSO.Text = b.ToString("#,##0.##")+" kg";
                            //    lblInvoiced.Text = a.ToString("#,##0.##") + " kg";
                            //    lblBalance.Text = c.ToString("#,##0.##")+ " kg";                         
            }

            else
            {
                gvDisplayPrimaryInvoice.DataSource = null;
                gvDisplayPrimaryInvoice.DataBind();
                uscMsgBox1.AddMessage("No record found!!!", uscMsgBox.enmMessageType.Attention);
            }
        }

        protected void gvDisplayPrimaryInvoice_Sorting(object sender, GridViewSortEventArgs e)
        {
            fillgrid();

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
            string Query = Session["DisSecSaleOrder"].ToString();
            string Filename = "DisSecSaleOrderRep_("+ Session["DisSecSaleOrderName"].ToString() + ")";
            DownLoadExcelFile obj = new DownLoadExcelFile();
            string Result = obj.DownloadToExcel(Query, Filename);
            string Msg = Result == "No Data Found" ? Result : "Error Occured";
            ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('" + Msg + "');", true);
        }

    }
}