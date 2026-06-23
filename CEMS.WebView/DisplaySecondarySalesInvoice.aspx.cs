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
    public partial class DisplaySecondarySalesInvoice : System.Web.UI.Page
    {
        DisplaySecondarySalesInvoiceDataAccess DSSDA = new DisplaySecondarySalesInvoiceDataAccess();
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
            if(!IsPostBack)
            {
                Session["DisSecSaleInvoice"] = "";
                Session["DisSecSaleInvoiceName"] = "";
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Display Secondary Sales Invoice";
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
            DataSet ds = DSSDA.FillDealerName(userid);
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

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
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

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("DisplaySecondarySalesInvoice.aspx");
        }

        protected void gvDisplaySecondarySalesInvoice_Sorting(object sender, GridViewSortEventArgs e)
        {

            fillgrid();

            DataSet ds = (DataSet)gvDisplaySecondarySalesInvoice.DataSource;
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

                gvDisplaySecondarySalesInvoice.DataSource = dsSorted;
                gvDisplaySecondarySalesInvoice.DataBind();
            }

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
                    WhereText += "and SalesOrderBills.BillDate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
                else
                {
                    WhereText = "where SalesOrderBills.BillDate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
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

            if (txtCustomerName.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and CustomerMaster.CustomerID ='" + Session["CustomerID"].ToString() + "'";
                }
                else
                {
                    WhereText = "where CustomerMaster.CustomerID ='" + Session["CustomerID"].ToString() + "'";
                }
            }
            if (Dealerid == "1")
            {
                str = @" select DealerMaster.DealerName as [Distributor Name],citymaster.Name as Location,CustomerMaster.CustomerName as [Customer Name],
                        CustomerMaster.Location as [Customer Location],
                        CustomerMaster.Address1 as [Delivery Address],BillNumber as [Invoice Number],convert(varchar,WhenCreated,106) as [Invoice Date],
                        ItemMaster.Description as [Product Description],SalesOrderBillItems.BilledQty as [Quantity KG],
                        SalesOrderBills.TotalInvoiceAmount as[Total Invoice Amount] from SalesOrderBills
                        left join SalesOrderBillItems on SalesOrderBills.BillId=SalesOrderBillItems.billid
                        left join DealerMaster on DealerMaster.dealerid=SalesOrderBills.dealerid
                        left join CustomerMaster on CustomerMaster.CustomerID=SalesOrderBills.CustomerId
                        left join ItemMaster on ItemMaster.ItemID=SalesOrderBillItems.itemId
                        left join statemaster on statemaster.region_code = dealermaster.regionstateid
                        left join citymaster on citymaster.regioncode = statemaster.region_code and citymaster.citycode=dealermaster.dealercity    " + WhereText;
            }

            else
            {
                str = @" select DealerMaster.DealerName as [Distributor Name],citymaster.Name as Location,CustomerMaster.CustomerName as [Customer Name],
                        CustomerMaster.Location as [Customer Location],
                        CustomerMaster.Address1 as [Delivery Address],BillNumber as [Invoice Number],convert(varchar,WhenCreated,106) as [Invoice Date],
                        ItemMaster.Description as [Product Description],SalesOrderBillItems.BilledQty as [Quantity KG],
                        SalesOrderBills.TotalInvoiceAmount as[Total Invoice Amount] from SalesOrderBills
                        left join SalesOrderBillItems on SalesOrderBills.BillId=SalesOrderBillItems.billid
                        left join DealerMaster on DealerMaster.dealerid=SalesOrderBills.dealerid
                        left join CustomerMaster on CustomerMaster.CustomerID=SalesOrderBills.CustomerId
                        left join ItemMaster on ItemMaster.ItemID=SalesOrderBillItems.itemId
                        left join statemaster on statemaster.region_code = dealermaster.regionstateid
                        left join citymaster on citymaster.regioncode = statemaster.region_code and citymaster.citycode=dealermaster.dealercity     " + WhereText;
            }

            Session["DisSecSaleInvoice"] = str;
            Session["DisSecSaleInvoiceName"] = ddlDistributor.SelectedItem;

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);


            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvDisplaySecondarySalesInvoice.DataSource = dsDetails;
                gvDisplaySecondarySalesInvoice.DataBind();


                foreach (GridViewRow row in gvDisplaySecondarySalesInvoice.Rows)
                {
                    count++;
                    Label lblQuantityKG = (Label)row.FindControl("lblQuantityKG");
                     Label lblTotalInvoiceAmount = (Label)row.FindControl("lblTotalInvoiceAmount");


                    if (lblQuantityKG.Text == "")
                    {
                        lblQuantityKG.Text = "0";
                    }
                    if (lblTotalInvoiceAmount.Text == "")
                    {
                        lblTotalInvoiceAmount.Text = "0";
                    }


                    sum1 = Convert.ToDecimal(lblQuantityKG.Text) + sum1;
                    lblQuantity.Text = Convert.ToString(sum1);
                    a = Convert.ToDecimal(sum1);
                    lblQuantity.Text =a.ToString("#,##0.##")+" kg";


                    sum = Convert.ToDecimal(lblTotalInvoiceAmount.Text) + sum;
                    lblTotalInvoiceAmt.Text = Convert.ToString(sum);
                    b = Convert.ToDecimal(sum);
                    lblTotalInvoiceAmt.Text =b.ToString("#,##0.##");



                }
            }

            else
            {

                gvDisplaySecondarySalesInvoice.DataSource = null;
                gvDisplaySecondarySalesInvoice.DataBind();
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
            string Query = Session["DisSecSaleInvoice"].ToString();
            string Filename = "DisSecSaleInvoiceRep_("+ Session["DisSecSaleInvoiceName"].ToString() + ")";
            DownLoadExcelFile obj = new DownLoadExcelFile();
            string Result = obj.DownloadToExcel(Query, Filename);
            string Msg = Result == "No Data Found" ? Result : "Error Occured";
            ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('" + Msg + "');", true);
        }

    }
}