using CEMS.DataAccess;
using CEMS.DTO;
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
    public partial class DisplayCustomerReturns : System.Web.UI.Page
    {
        DisplayCustomerReturnsDataAccess DCRDA = new DisplayCustomerReturnsDataAccess();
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
                Session["DisCustRetData"] = "";
                Session["DisCustRetName"] = "";

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Display Customer Returns";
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
            DataSet ds = DCRDA.FillDealerName(userid);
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

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            fillgrid();
        }

        protected void txtProductDescription_TextChanged(object sender, EventArgs e)
        {
            string Cid = hfProductId.Value;
            {
                Session["ProductId"] = Cid;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("DisplayCustomerReturns.aspx");
        }

        protected void gvDisplayCustomerReturns_Sorting(object sender, GridViewSortEventArgs e)
        {
            fillgrid();

            DataSet ds = (DataSet)gvDisplayCustomerReturns.DataSource;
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

                gvDisplayCustomerReturns.DataSource = dsSorted;
                gvDisplayCustomerReturns.DataBind();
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
                    WhereText += "and CustReturnDate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
                else
                {
                    WhereText = "where CustReturnDate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
            }

            if (Dealerid == "1")
            {
                if (DID == "2" || DID == "4" || DID == "7" || DID=="5" || DID == "9" || DID == "14")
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
                str = @"    select distinct DealerMaster.DealerName as [Distributor Name], 
  citymaster.name as Location,
  CustomerMaster.CustomerName as [Customer Name],
CustomerMaster.location as [Customer Location],
SalesOrderBills.BillNumber as [Invoice Number],
convert(varchar,SalesOrderBills.BillDate,106) as [Invoice Date],
itemmaster.description as [Product Description],
dbo.udf_NumberToCurrency (sum(convert(decimal,SalesOrderBillItems.billedqty)),'IND')  as [Invoiced Quantity KG],
convert(varchar,CustReturnDate,106) as [Return Date],
dbo.udf_NumberToCurrency (CustomerReturnDTL.ReturnQty,'IND')  as [Returned Quantity KG] from CutomerReturnHDR
left join CustomerReturnDTL on CutomerReturnHDR.CustomerReturnID=CustomerReturnDTL.CustomerReturnID
left join DealerMaster on DealerMaster.DealerID=CutomerReturnHDR.DealerID
left join CustomerMaster on CustomerMaster.CustomerID=CutomerReturnHDR.CustomerID
left join SalesOrderBills on SalesOrderBills.BillNumber=CutomerReturnHDR.BillID and salesorderbills.dealerid=CutomerReturnHDR.DealerID
left join itemmaster on itemmaster.itemid=CustomerReturnDTL.itemid
left join SalesOrderBillItems on SalesOrderBillItems.billid=SalesOrderBills.billid
left join statemaster on statemaster.region_code = dealermaster.regionstateid
left join citymaster on citymaster.regioncode = statemaster.region_code and citymaster.citycode=dealermaster.dealercity 
 " + WhereText
+ @"group by   DealerMaster.DealerName, 
  citymaster.name ,
  CustomerMaster.CustomerName,
CustomerMaster.location ,
SalesOrderBills.BillNumber ,
SalesOrderBills.BillDate,
itemmaster.description ,
CustReturnDate,
CustomerReturnDTL.ReturnQty ";
               
            }

            else
            {
                str = @"    select distinct DealerMaster.DealerName as [Distributor Name], 
  citymaster.name as Location,
  CustomerMaster.CustomerName as [Customer Name],
CustomerMaster.location as [Customer Location],
SalesOrderBills.BillNumber as [Invoice Number],
convert(varchar,SalesOrderBills.BillDate,106) as [Invoice Date],
itemmaster.description as [Product Description],
dbo.udf_NumberToCurrency (sum(convert(decimal,SalesOrderBillItems.billedqty)),'IND')  as [Invoiced Quantity KG],
convert(varchar,CustReturnDate,106) as [Return Date],
dbo.udf_NumberToCurrency (CustomerReturnDTL.ReturnQty,'IND')  as [Returned Quantity KG] from CutomerReturnHDR
left join CustomerReturnDTL on CutomerReturnHDR.CustomerReturnID=CustomerReturnDTL.CustomerReturnID
left join DealerMaster on DealerMaster.DealerID=CutomerReturnHDR.DealerID
left join CustomerMaster on CustomerMaster.CustomerID=CutomerReturnHDR.CustomerID
left join SalesOrderBills on SalesOrderBills.BillNumber=CutomerReturnHDR.BillID and salesorderbills.dealerid=CutomerReturnHDR.DealerID
left join itemmaster on itemmaster.itemid=CustomerReturnDTL.itemid
left join SalesOrderBillItems on SalesOrderBillItems.billid=SalesOrderBills.billid
left join statemaster on statemaster.region_code = dealermaster.regionstateid
left join citymaster on citymaster.regioncode = statemaster.region_code and citymaster.citycode=dealermaster.dealercity 
 " + WhereText
+ @"group by   DealerMaster.DealerName, 
  citymaster.name ,
  CustomerMaster.CustomerName,
CustomerMaster.location ,
SalesOrderBills.BillNumber ,
SalesOrderBills.BillDate,
itemmaster.description ,
CustReturnDate,
CustomerReturnDTL.ReturnQty ";
            }


            Session["DisCustRetData"] = str;
            Session["DisCustRetName"] = ddlDistributor.SelectedItem;
           dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);

           
            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvDisplayCustomerReturns.DataSource = dsDetails;
                gvDisplayCustomerReturns.DataBind();
                foreach (GridViewRow row in gvDisplayCustomerReturns.Rows)
                {
                    count++;
                    Label lblInvoicedQuantityKG = (Label)row.FindControl("lblInvoicedQuantityKG");
                    Label lblReturnedQuantityKG = (Label)row.FindControl("lblReturnedQuantityKG");


                    if (lblInvoicedQuantityKG.Text == "")
                    {
                        lblInvoicedQuantityKG.Text = "0";

                    }


                    sum1 = Convert.ToDecimal(lblInvoicedQuantityKG.Text) + sum1;
                    lblInvoiced.Text = Convert.ToString(sum1);

                    a = Convert.ToDecimal(sum1);

                    lblInvoiced.Text = a.ToString("#,##0.##");

                    if (lblReturnedQuantityKG.Text == "")
                    {
                        lblReturnedQuantityKG.Text = "0";

                    }


                    sum = Convert.ToDecimal(lblReturnedQuantityKG.Text) + sum;
                    lblReturned.Text = Convert.ToString(sum);

                    b = Convert.ToDecimal(sum);

                    lblReturned.Text = b.ToString("#,##0.##");



                }
            }

            else
            {
                gvDisplayCustomerReturns.DataSource = null;
                gvDisplayCustomerReturns.DataBind();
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
            string Query = Session["DisCustRetData"].ToString();
            string Filename = "DisplayCustomerReturnsRep_("+ Session["DisCustRetName"].ToString()+")";
            DownLoadExcelFile obj = new DownLoadExcelFile();
            string Result = obj.DownloadToExcel(Query, Filename);
            string Msg = Result == "No Data Found" ? Result : "Error Occured";
            ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('" + Msg + "');", true);
        }
    }
    }
