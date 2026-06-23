using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{

    public partial class PurchaseOrderList : System.Web.UI.Page
    {
        PurchaseOrderListDTO purchaseorderlistdto = new PurchaseOrderListDTO();
        IPurchaseOrderListPresenter purchaseorderlistpresenter = (new
            Resolver()).ResolverPurchaseOrderListPresenter();
        string searchval;
        protected void Page_Load(object sender, EventArgs e)
        {
            // FillGrid();
            if (!IsPostBack)
            {

                txtFromDate.Text = DateTime.Now.AddDays(-7).ToString("dd MMM yyyy");
                txtToDate.Text = DateTime.Now.ToString("dd MMM yyyy");
                FillStatus();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Purchase Order List";

                FillGrid(searchval);
                lblTotalValue.Text = "";
                lblTotalQuantity.Text = "";
                decimal sum = 0;
                decimal sum1 = 0;
                decimal a;
                decimal b;
                decimal c;
                decimal add = 0;

                 foreach (GridViewRow row in gvPOList.Rows)
                {
                    Label lblQuantity = (Label)row.FindControl("lblQuantity");

                    Label lblTotalPrice = (Label)row.FindControl("lblTotalPrice");

                    if (lblTotalPrice.Text == "")
                    {
                        lblTotalPrice.Text = "0";


                    }

                    sum1 = Convert.ToDecimal(lblTotalPrice.Text) + sum1;
                    lblTotalValue.Text = Convert.ToString(sum1);

                    if (lblQuantity.Text == "")
                    {
                        lblQuantity.Text = "0";



                    }
                    sum = Convert.ToDecimal(lblQuantity.Text) + sum;
                    lblTotalQuantity.Text = Convert.ToString(sum);


                    a = Convert.ToDecimal(sum);
                    b = Convert.ToDecimal(sum1);


                    lblTotalQuantity.Text = a.ToString("#,##0.##");
                    lblTotalValue.Text = b.ToString("#,##0.##");

                    add = Convert.ToDecimal(sum + sum1);
                    c = Convert.ToDecimal(add);


                }



            }

        }

        private void FillStatus()
        {

            DataSet ds1 = new DataSet();
            ds1 = purchaseorderlistpresenter.GetPoStatus();
            ddlPOStatus1.DataSource = ds1;
            ddlPOStatus1.DataTextField = "POStatus";
            ddlPOStatus1.DataValueField = "POStatusID";
            ddlPOStatus1.DataBind();
        }
        private void FillGrid(string searchval)
        {
            try

            {

                if (ddlPOStatus1.SelectedValue != "0")
                    purchaseorderlistdto.searchtearm = ddlPOStatus1.SelectedItem.Text;
                purchaseorderlistdto.Fromdate = Convert.ToDateTime(txtFromDate.Text);
                purchaseorderlistdto.Todate = Convert.ToDateTime(txtToDate.Text);
                if (txtPoNo.Text != "")
                    purchaseorderlistdto.searchtearm1 = txtPoNo.Text;
                DataSet ds1 = new DataSet();
                string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                purchaseorderlistdto.DealerId = DealerID;

                ds1 = purchaseorderlistpresenter.GetPOlistDetails(purchaseorderlistdto);
                if (ds1.Tables[0].Rows.Count > 0 && ds1 != null)
                {
                    gvPOList.DataSource = ds1;
                    gvPOList.DataBind();
                    gvPOList.UseAccessibleHeader = true;
                    gvPOList.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvPOList.DataSource = null;
                    gvPOList.DataBind();

                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        protected void gvPOList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmdEdit")
            {
                hfchkEdit.Value = "1";
                int RowIndex = Convert.ToInt32(e.CommandArgument);


                Label lblPONumber = (Label)gvPOList.Rows[RowIndex].FindControl("lblPOID");
                try
                {
                    Response.Redirect("POForMFPL.aspx?PONumber=" + lblPONumber.Text);
                }

                catch
                {
                    throw;
                }

            }

            if (e.CommandName == "cmdView")
            {
                hfchkEdit.Value = "1";
                int RowIndex = Convert.ToInt32(e.CommandArgument);


                Label lblPONumber = (Label)gvPOList.Rows[RowIndex].FindControl("lblPOID");
                try
                {
                    Response.Redirect("POForMFPL.aspx?PONumber=" + lblPONumber.Text+ "&CommandType=View");
                }

                catch
                {
                    throw;
                }

            }
        }



        protected void ddlSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSearchBy.SelectedValue == "Date")
            {
                // txtInvoiceNo.Enabled = false;
                //txtItemNo.Enabled = false;
                txtFromDate.Focus();


            }
            else if (ddlSearchBy.SelectedValue == "PONO")
            {
                //  txtFromDate.Enabled = false;
                //   txtToDate.Enabled = false;
                //  txtInvoiceNo.Enabled = false;
                //  txtItemNo.Enabled = true;
                txtPoNo.Focus();
            }
            else if (ddlSearchBy.SelectedValue == "Status")
            {

                //    txtFromDate.Enabled = false;
                //     txtToDate.Enabled = false;
                //   txtItemNo.Enabled = false;
                // txtStatus.Focus();

            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            FillGrid(searchval);
            lblTotalValue.Text = "";
            lblTotalQuantity.Text = "";
            decimal sum = 0;
            decimal sum1 = 0;
            decimal a;
            decimal b;
            decimal c;
            decimal add = 0;

            foreach (GridViewRow row in gvPOList.Rows)
            {
                Label lblQuantity = (Label)row.FindControl("lblQuantity");

                Label lblTotalPrice = (Label)row.FindControl("lblTotalPrice");

                if (lblTotalPrice.Text == "")
                {
                    lblTotalPrice.Text = "0";


                }

                sum1 = Convert.ToDecimal(lblTotalPrice.Text) + sum1;
                lblTotalValue.Text = Convert.ToString(sum1);

                if (lblQuantity.Text == "")
                {
                    lblQuantity.Text = "0";



                }
                sum = Convert.ToDecimal(lblQuantity.Text) + sum;
                lblTotalQuantity.Text = Convert.ToString(sum);


                a = Convert.ToDecimal(sum);
                b = Convert.ToDecimal(sum1);


                lblTotalQuantity.Text = a.ToString("#,##0.##");
                lblTotalValue.Text = b.ToString("#,##0.##");

                add = Convert.ToDecimal(sum + sum1);
                c = Convert.ToDecimal(add);


            }

            //    uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("POForMFPL.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string urlPath = Common.GetBaseURL() + "/InvoiceList.aspx";
            Response.Redirect(urlPath);
        }

        protected void gvPOList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string WhereText = "";
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblPOID = (Label)e.Row.FindControl("lblPOID");


                Label lblQuantity = (Label)e.Row.FindControl("lblQuantity");

                Label lblTotalPrice = (Label)e.Row.FindControl("lblTotalPrice");

                WhereText = " Where PurchaseOrderItem.POID='" + lblPOID.Text + "'";
                string str = " select sum(qty) as Quantity from PurchaseOrderItem " + WhereText;
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblQuantity.Text = ds.Tables[0].Rows[0]["Quantity"].ToString();
                }

             
                //  decimal temp = 0;
             
            }
          
        }

        protected void btnclear_Click(object sender, EventArgs e)
        {
            lblTotalQuantity.Text = "";
            lblTotalValue.Text = "";
            txtPoNo.Text = "";
            ddlPOStatus1.SelectedIndex = -1;
            gvPOList.DataSource = null;
            gvPOList.DataBind();
        }

        protected void gvPOList_Sorting(object sender, GridViewSortEventArgs e)
        {
            FillGrid(searchval);
            DataSet ds = (DataSet)gvPOList.DataSource;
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

                gvPOList.DataSource = dsSorted;
                gvPOList.DataBind();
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
    }
}