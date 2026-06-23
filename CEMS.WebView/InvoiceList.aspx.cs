using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using CEMS.Utility.BusinessComponentUtility;
using System.Configuration;
using CEMS.WebView.UserControls;
using CEMS.DataAccess;
namespace CEMS.WebView
{
    public partial class InvoiceList : System.Web.UI.Page
    {
        InvoiceListDTO invoiceListDTO = new InvoiceListDTO();
        IInvoiceListPresenter invoiceListPresenter = (new Resolver()).ResolverInvoiceListPresenter();

        string searchval;
        static string ItemID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                txtFromDate.Text = DateTime.Now.AddDays(-7).ToString("dd MMM yyyy");
                txtToDate.Text = DateTime.Now.ToString("dd MMM yyyy");
                AutoCompleteExtenderDescription.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Primary Invoice List";
            }
        }

        private void FillGrid(string searchval)
        {
            try
            {
                string WhereText = "";
                string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                DataSet ds1 = new DataSet();
                if (DealerID != "")
                {
                    if (WhereText != "")
                    {
                        WhereText += "and  DealerMaster.DealerID= '" + DealerID + "'";
                    }
                    else
                    {
                        WhereText = " where DealerMaster.DealerID= '" + DealerID + "'";
                    }
                }
                if (txtItemNo.Text != "")
                {
                    if (WhereText != "")
                    {
                        WhereText += "and idm.ItemDesc= '" + txtItemNo.Text + "'";
                    }
                    else
                    {
                        WhereText = "where idm.ItemDesc ='" + txtItemNo.Text + "'";
                    }
                }
                if (txtInvoiceNo.Text != "")
                {
                    if (WhereText != "")
                    {
                        WhereText += "and idhr.InvoiceNo ='" + txtInvoiceNo.Text + "'";
                    }
                    else
                    {
                        WhereText = "where idhr.InvoiceNo ='" + txtInvoiceNo.Text + "'";
                    }
                }


                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    if (WhereText != "")


                    {
                        WhereText += "and idhr.InvoiceDate In  (select idhr.InvoiceDate from InvoiceHDR idhr where InvoiceDate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "')";
                    }
                    else
                    {
                        WhereText = "where idhr.InvoiceDate In  (select idhr.InvoiceDate from InvoiceHDR idhr where InvoiceDate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "')";
                    }
                }





                //     string AllFilters = "" + FilterDealerName + " " + FilterCustomerName + " " + FilterStatus + " " + FilterBillNo + " ";


                string str = " select  distinct(idm.InvoiceNo),idhr.InvoiceType,idhr.Payer, idhr.InvoiceDate, Sum(idm.InvoiceQty) as [InvoiceQty] , idm.SAPSalesOrder,idhr.InvoiceAmount as NetValRs " +
                             //" idm.CST, idm.VAT, idm.NetValRs, idm.TaxRs, idm.SAPSalesOrder " +
                             " from InvoiceDetailMaster idm " +
                             " join InvoiceHDR idhr on idhr.InvoiceID=idm.InvoiceID " +
                             " join DealerMaster on DealerMaster.Dealer_SAP_ID=idhr.Payer " + WhereText+

                             " group by (idm.InvoiceNo),idhr.Payer, idhr.InvoiceDate, idm.SAPSalesOrder,idhr.InvoiceAmount,idhr.InvoiceType ";




                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
                if (ds1.Tables[0].Rows.Count > 0 && ds1 != null)
                {
                    gvInvoiceList.DataSource = ds1;
                    gvInvoiceList.DataBind();
                    gvInvoiceList.UseAccessibleHeader = true;
                    gvInvoiceList.HeaderRow.TableSection = TableRowSection.TableHeader;
                    DataTable table;
                    table = ds1.Tables[0];

                    // Declare an object variable.
                    decimal Quantity, NetValue;
                    Quantity = Convert.ToDecimal(table.Compute("Sum(InvoiceQty)", ""));
                    NetValue = Convert.ToDecimal(table.Compute("Sum(NetValRs)", ""));
                    lblTotalQuantity.Text = Quantity.ToString("#,##0.##");
                    lblTotalValue.Text = NetValue.ToString("#,##0.##");
                }
                else
                {
                    uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            UpdatePanel1.Update();
        }


        protected void ddlSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSearchBy.SelectedValue == "Date")
            {
                // txtInvoiceNo.Enabled = false;
                //txtItemNo.Enabled = false;
                txtFromDate.Focus();


            }
            else if (ddlSearchBy.SelectedValue == "ItemNo")
            {
                //  txtFromDate.Enabled = false;
                //   txtToDate.Enabled = false;
                //  txtInvoiceNo.Enabled = false;
                //  txtItemNo.Enabled = true;
                txtItemNo.Focus();
            }
            else if (ddlSearchBy.SelectedValue == "InvoiceNo")
            {

                //    txtFromDate.Enabled = false;
                //     txtToDate.Enabled = false;
                //   txtItemNo.Enabled = false;
                txtInvoiceNo.Focus();
            }

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            FillGrid(searchval);


            //if (ddlSearchBy.SelectedItem.Text == "Invoice No" && txtInvoiceNo.Text == "")
            //{
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter Invoice No!!!')", true);
            //}

            //else if (ddlSearchBy.SelectedItem.Text == "Item No" && txtItemNo.Text == "")
            //{
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter Item No!!!')", true);
            //}
            //else if (ddlSearchBy.SelectedItem.Text == "Date" && txtFromDate.Text == "")
            //{
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter From Date!!!')", true);
            //}

            //else if (ddlSearchBy.SelectedItem.Text == "Date" && txtToDate.Text == "")
            //{
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter To Date!!!')", true);
            //}
            //else
            //{
            //    searchval = ddlSearchBy.SelectedValue;

            //    txtFromDate.Text = "";
            //    txtToDate.Text = "";
            //    txtInvoiceNo.Text = "";
            //    txtItemNo.Text = "";
            //}
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetItems(string prefixText, int count)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetItemsForPO", parameter);
            List<string> ItemCodes = new List<string>();
            string items;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                items = row["ModelNo"].ToString();

                ItemCodes.Add(items);
            }

            return ItemCodes;
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {
            //// int DealerStateId=Convert.ToInt32();
            //DataSet dsDetails = new DataSet();
            //SqlParameter[] parameter = new SqlParameter[3];

            //parameter[0] = new SqlParameter("@prefixText", prefixText);
            //parameter[1] = new SqlParameter("@Product", null);
            //if (contextKey == "6")
            //{
            //    parameter[2] = new SqlParameter("@DealerState", contextKey);
            //}
            //else
            //{
            //    parameter[2] = new SqlParameter("@DealerState", "99");
            //}
            //dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
            //List<string> Desc = new List<string>();
            //string des;
            //foreach (DataRow row in dsDetails.Tables[0].Rows)
            //{
            //    des = row["Description"].ToString();
            //    Desc.Add(des);
            //}

            //return Desc;

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);

            parameter[2] = new SqlParameter("@DealerId", contextKey);

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetProductsForDealer", parameter);
            List<string> Desc = new List<string>();
            string des;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();
                Desc.Add(des);
            }

            return Desc;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            txtFromDate.Text = "";
            txtToDate.Text = "";
            txtInvoiceNo.Text = "";
            txtItemNo.Text = "";
        }

        protected void gvInvoiceList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmdReceipt")
            {
                try
                {
                    int Row = Convert.ToInt32(e.CommandArgument);
                    Label lblInvoiceNo = (Label)gvInvoiceList.Rows[Row].FindControl("lblInvoiceNo");
                    Response.Redirect("GoodsReceipt.aspx?InvoiceNo=" + Crypts.Encrypt( lblInvoiceNo.Text));
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        protected void gvInvoiceList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            InvoiceListDataAccess ILDataAcess = new InvoiceListDataAccess();
            DataSet ds = new DataSet();
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblInvoiceNo = (Label)e.Row.FindControl("lblInvoiceNo");
                LinkButton lnkGr = (LinkButton)e.Row.FindControl("lnkGr");
                ds = ILDataAcess.GetGRDetailForInvoices(lblInvoiceNo.Text);
                if (ds != null && ds.Tables[0].Rows.Count >0)
                {
                    if (Convert.ToInt32(ds.Tables[0].Rows[0]["InvoiceDetails"].ToString()) == Convert.ToInt32(ds.Tables[0].Rows[0]["IsGoodsReceipt"].ToString()))
                    {
                        lnkGr.Visible = false;
                    }
                    else
                    {
                        lnkGr.Visible = true;
                    }
                }
            }
        }

            //protected void Button1_Click(object sender, EventArgs e)
            //{
            //    Response.Redirect("http://dev4.copia21.com/purchaseorderlist.aspx");
            //}

            //protected void Button2_Click(object sender, EventArgs e)
            //{
            //    Response.Redirect("http://dev4.copia21.com/grlist.aspx");
            //}

            //protected void txtItemNo_TextChanged(object sender, EventArgs e)
            //{
            //    DataSet dsDetails = AutoComplete.FetchAutoComplete(null, txtItemNo.Text.Replace("'", "''"), "Proc_CEMSRevamp_GetItemsForPO");
            //    DataTable dt = dsDetails.Tables[0];
            //    if (dt.Rows.Count > 0)
            //    {
            //        ItemID = dt.Rows[0]["ModelID"].ToString();
            //        txtItemNo.Text = dt.Rows[0]["ItemNo"].ToString();


            //    }

            //  }
        }
}