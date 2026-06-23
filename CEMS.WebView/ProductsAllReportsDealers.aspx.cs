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
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class ProductsAllReportsDealers : System.Web.UI.Page
    {

        public string str;
        ProductsAllReportsDTO allReportDTO = new ProductsAllReportsDTO();
        ProductsAllReportsDataAccess allReportDataAccess = new ProductsAllReportsDataAccess();



        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        DataSet ds = new DataSet();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtFromDate.Text = DateTime.Now.AddDays(-7).ToString("dd MMM yyyy");
                txtToDate.Text = DateTime.Now.ToString("dd MMM yyyy");
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "All Report";
                FillStatus();
            }
        }
        

        private void FillStatus()
        {
            DataSet ds1 = new DataSet();
            ds1 = allReportDataAccess.GetPoStatus();
            ddlStatus.DataSource = ds1;
            ddlStatus.DataTextField = "POStatus";
            ddlStatus.DataValueField = "POStatusID";
            ddlStatus.DataBind();
            ddlStatus.Items.Insert(0, "Select");
        }
        protected void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();
            gvProductAllReportD.DataSource = null;
            gvProductAllReportD.DataBind();
            lbltotalpoammount.Text = "";
            ddlDocumnetType.SelectedIndex = -1;
        }
        private void sostatusbind()
        {
            DataSet ds1 = new DataSet();
            ds1 = allReportDataAccess.sostatusbind();
            ddlStatus.DataSource = ds1;
            ddlStatus.DataTextField = "Status";
            ddlStatus.DataValueField = "SalesOrderStatusID";
            ddlStatus.DataBind();
            ddlStatus.Items.Insert(0, "Select");

        }

        private void ClearFields()
        {

            ddlStatus.SelectedIndex = -1;

            gvProductAllReportD.DataSource = null;
            gvProductAllReportD.DataBind();
        }

        protected void ddlDocumnetType_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbl_status.Visible = true;
            ddlStatus.Visible = true;
            lbltotalpoammount.Text = "";
            lbltitle.Visible = true;

            if (ddlDocumnetType.SelectedValue == "2")
            {
                sostatusbind();

            }

            if (ddlDocumnetType.SelectedValue == "4")
            {
                lbl_status.Visible = false;
                ddlStatus.Visible = false;
            }

            if (ddlDocumnetType.SelectedValue == "3")
            {
                lbl_status.Visible = false;
                ddlStatus.Visible = false;
            }
            ClearFields();
        }


        protected void btnsearch_Click(object sender, EventArgs e)
        {
            lbltotalpoammount.Text = "";
            lbltitle.Visible = true;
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
                FilterValuesforBillingList();

            }
            if (ddlDocumnetType.SelectedValue == "4")
            {
                FilterValuesforGRReport();

            }
        }



        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> SearchStudent(string prefixText, int count, string contextKey)
        {

            DataSet dsDetails = new DataSet();


            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@description", prefixText);



            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_PODescriptionItem123", parameter);
            List<string> ItemCodes = new List<string>();
            string items;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                items = row["Description"].ToString();

                ItemCodes.Add(items);
            }

            return ItemCodes;
        }

        private void FilterValuesforPO()
        {
            int count = 0;
            string WhereText = "";

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd"

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (ddlDocumnetType.SelectedValue == "1")
                {
                    if (WhereText != "")
                    {
                        WhereText = "and Convert(varchar,PurchaseOrderItem.WhenEntered,106)  between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                    }
                    else
                    {
                        WhereText = "where Convert(varchar,PurchaseOrderItem.WhenEntered,106)  between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                    }
                }

            }

            if (txtDescription.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and ItemMaster.Description='" + txtDescription.Text + "'";
                }
                else
                {
                    WhereText = "where ItemMaster.Description='" + txtDescription.Text + "'";
                }
            }




            if (ddlStatus.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and POStatusMaster.POStatusID ='" + ddlStatus.SelectedValue + "'";
                }
                else
                {
                    WhereText = "where POStatusMaster.POStatusID ='" + ddlStatus.SelectedValue + "'";
                }
            }




            if (ddlDocumnetType.SelectedValue == "1")
            {
                if (WhereText != "")
                {
                    WhereText += " and DealerMaster.dealerid =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                }
                else
                {
                    WhereText = " where DealerMaster.dealerid =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                }
            }





            if (ddlDocumnetType.SelectedValue == "1")
            {
                str = " select ItemMaster.Description,PurchaseOrder.PONumber,DealerMaster.dealername,StateMaster.State, " +
                       " (CityMaster.Name) as [City Name], " +
                       " Convert(varchar,PurchaseOrderItem.WhenEntered,106) as [PoCreationDate],POItemPriceDLT.SubtotalQty, " +
                       " POStatusMaster.POStatus " +
                       " from PurchaseOrderItem " +
                       " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID " +
                       " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID " +
                       " inner join POItemPriceDLT on POItemPriceDLT.poitemid=PurchaseOrderItem.poitemid " +
                       " left join POStatusMaster on POStatusMaster.POStatusID=PurchaseOrder.POStatusID " +
                       " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID " +
                       " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID " +
                       " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode " +

                        WhereText +
                              " order by PoCreationDate ";


            }

            if (count == 0)
            {
                SqlCommand cmd = new SqlCommand(str, Con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvProductAllReportD.DataSource = ds;
                    gvProductAllReportD.DataBind();

                    DataTable table;
                    table = ds.Tables[0];


                    object sumObject;
                    decimal a;
                    sumObject = table.Compute("Sum(SubtotalQty)", "");
                    lbltotalpoammount.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    lbltitle.Visible = true;
                    lbltotalpoammount.Visible = true;

                    lbltotalpoammount.Text = a.ToString("#,##0.##");


                }
                else
                {
                    uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                    gvProductAllReportD.DataSource = null;
                    gvProductAllReportD.DataBind();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                gvProductAllReportD.DataSource = null;
                gvProductAllReportD.DataBind();
            }
        }



        private void FilterValuesforSO()
        {
            int count = 0;


            string WhereText = "";
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd"

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (ddlDocumnetType.SelectedValue == "2")
                {
                    if (WhereText != "")
                    {
                        WhereText = "and Convert(varchar,SalesOrderItems.WhenEntered,106)  between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                    }
                    else
                    {
                        WhereText = "where Convert(varchar,SalesOrderItems.WhenEntered,106)  between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                    }
                }

            }
            if (ddlStatus.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText = "and SalesOrderStatus.SalesOrderStatusID ='" + ddlStatus.SelectedValue + "'";

                }
                else
                {
                    WhereText = "where SalesOrderStatus.SalesOrderStatusID='" + ddlStatus.SelectedValue + "'";
                }
            }







            if (txtDescription.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and ItemMaster.Description='" + txtDescription.Text + "'";
                }
                else
                {
                    WhereText = "where ItemMaster.Description='" + txtDescription.Text + "'";
                }
            }

            if (ddlStatus.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and SalesOrderStatus.Status='" + ddlStatus.SelectedValue + "'";
                }
                else
                {
                    WhereText = "where SalesOrderStatus.Status='" + ddlStatus.SelectedValue + "'";
                }
            }




            if (ddlDocumnetType.SelectedValue == "2")
            {
                if (WhereText != "")
                {
                    WhereText += " and DealerMaster.dealerid =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                }
                else
                {
                    WhereText = " where DealerMaster.dealerid =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                }
            }




            if (ddlDocumnetType.SelectedValue == "2")
            {
                str = " select SalesOrder.SalesOrderNo,ObjectTypeMaster.ObjectType,ItemMaster.Description,DealerMaster.DealerName,(UserMaster.Name) as [User Name],StateMaster.State,SubTotal,Convert(varchar,SalesOrderItems.WhenEntered,106) as [SoCreationDate], SalesOrderStatus.Status, " +
                      " (CityMaster.Name) as [City Name] " +
                      " from SalesOrderItems " +
                      " left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID " +
                      " left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID " +
                      " left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID " +
                      " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID " +
                      " left join UserMaster on UserMaster.UserID=SalesOrder.UserID " +
                      " left join ObjectTypeMaster on ObjectTypeMaster.ObjectID=SalesOrder.ObjectTypeID " +
                      " left join SalesOrderStatus on SalesOrderStatus.SalesOrderStatusID=SalesOrder.SalesOrderStatusID " +
                       " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode " +
                        WhereText;





            }

            if (count == 0)
            {
                SqlCommand cmd = new SqlCommand(str, Con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvProductAllReportD.DataSource = ds;
                    gvProductAllReportD.DataBind();

                    DataTable table;
                    table = ds.Tables[0];


                    object sumObject;
                    decimal a;
                    sumObject = table.Compute("Sum(SubTotal)", "");
                    lbltotalpoammount.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    lbltitle.Visible = true;
                    lbltotalpoammount.Visible = true;

                    lbltotalpoammount.Text = a.ToString("#,##0.##");
                }
                else
                {
                    uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                    gvProductAllReportD.DataSource = null;
                    gvProductAllReportD.DataBind();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                gvProductAllReportD.DataSource = null;
                gvProductAllReportD.DataBind();
            }


        }



        private void FilterValuesforBillingList()
        {
            int count = 0;
            string WhereText = "";

            string str = "";

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd"

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (ddlDocumnetType.SelectedValue == "3")
                {
                    if (WhereText != "")
                    {
                        WhereText = "and Convert(varchar,SalesOrderBills.WhenCreated,106)  between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                    }
                    else
                    {
                        WhereText = "where Convert(varchar,SalesOrderBills.WhenCreated,106)  between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                    }
                }

            }

            if (txtDescription.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and ItemMaster.Description='" + txtDescription.Text + "'";
                }
                else
                {
                    WhereText = "where ItemMaster.Description='" + txtDescription.Text + "'";
                }
            }

            if (ddlDocumnetType.SelectedValue == "3")
            {
                if (WhereText != "")
                {
                    WhereText += " and DealerMaster.dealerid =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                }
                else
                {
                    WhereText = " where DealerMaster.dealerid =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                }
            }

            if (ddlDocumnetType.SelectedValue == "3")
            {
                str = " select SalesOrderBills.BillNumber,SalesOrder.SalesOrderNo,ItemMaster.Description,CustomerMaster.CustomerName,DealerMaster.DealerName, " +
                      " StateMaster.State, " +
                         " (CityMaster.Name) as [City Name], " +
                      "SalesOrderBillItems.UnitPrice, Convert(varchar, SalesOrderBills.WhenCreated, 106) as [BillingDate] " +
                      " from SalesOrderBillItems " +
                      " left join ItemMaster on ItemMaster.ItemID=SalesOrderBillItems.itemId " +
                      " left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId " +
                      " left join CustomerMaster on CustomerMaster.CustomerID=SalesOrderBills.CustomerId " +
                      " left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID " +
                      " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID " +
                      " left join SalesOrder on SalesOrder.SalesOrderID=SalesOrderBills.SONumber " +
                      " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode " +
                        WhereText;

            }

            if (count == 0)
            {

                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvProductAllReportD.DataSource = ds;
                    gvProductAllReportD.DataBind();

                    DataTable table;
                    table = ds.Tables[0];


                    object sumObject;
                    decimal a;
                    sumObject = table.Compute("Sum(UnitPrice)", "");
                    lbltotalpoammount.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    lbltitle.Visible = true;
                    lbltotalpoammount.Visible = true;

                    lbltotalpoammount.Text = a.ToString("#,##0.##");
                }
                else
                {
                    uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                    gvProductAllReportD.DataSource = null;
                    gvProductAllReportD.DataBind();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                gvProductAllReportD.DataSource = null;
                gvProductAllReportD.DataBind();
            }

        }

        private void FilterValuesforGRReport()
        {
            int count = 0;
            string WhereText = "";

            string str = "";

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd"

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (ddlDocumnetType.SelectedValue == "4")
                {
                    if (WhereText != "")
                    {
                        WhereText = "and Convert(varchar,GoodsReceiptItem.WhenEntered,106)  between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                    }
                    else
                    {
                        WhereText = "where Convert(varchar,GoodsReceiptItem.WhenEntered,106)  between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                    }
                }

            }


            if (txtDescription.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and ItemMaster.Description='" + txtDescription.Text + "'";
                }
                else
                {
                    WhereText = "where ItemMaster.Description='" + txtDescription.Text + "'";
                }
            }

            if (ddlDocumnetType.SelectedValue == "4")
            {
                if (WhereText != "")
                {
                    WhereText += " and DealerMaster.dealerid =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                }
                else
                {
                    WhereText = " where DealerMaster.dealerid =" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                }
            }



            if (ddlDocumnetType.SelectedValue == "4")
            {
                str = " select GoodsReceiptItem.InvoiceNo,GoodReceipt.GoodReceiptNo,DealerMaster.DealerName, " +
                    " StateMaster.State,ItemMaster.Description,GoodsReceiptItem.ReceiptQty, " +
                    " Convert(varchar,GoodsReceiptItem.WhenEntered,106) as [BillingDate],(case when InvoiceHDR.InvoiceAmount is null then '0' else InvoiceHDR.InvoiceAmount end) as [InvoiceAmount], " +
                     " (CityMaster.Name) as [City Name] " +
                    " from GoodsReceiptItem " +
                      " left join ItemMaster on ItemMaster.ItemID=GoodsReceiptItem.Itemid " +
                      " left join GoodReceipt on GoodReceipt.POReceiptID=GoodsReceiptItem.POReceiptID " +
                      " left join DealerMaster on DealerMaster.DealerID=GoodReceipt.DealerID " +
                      " left join InvoiceHDR on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo " +
                      " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateid " +
                      " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode " +
                      WhereText;
            }
            if (count == 0)
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvProductAllReportD.DataSource = ds;
                    gvProductAllReportD.DataBind();

                    DataTable table;
                    table = ds.Tables[0];


                    object sumObject;
                    decimal a;
                    sumObject = table.Compute("Sum(InvoiceAmount)", "");
                    lbltotalpoammount.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    lbltitle.Visible = true;
                    lbltotalpoammount.Visible = true;

                    lbltotalpoammount.Text = a.ToString("#,##0.##");
                }
                else
                {
                    uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                    gvProductAllReportD.DataSource = null;
                    gvProductAllReportD.DataBind();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                gvProductAllReportD.DataSource = null;
                gvProductAllReportD.DataBind();
            }

        }
        protected void btnsearchbyitem_Click(object sender, EventArgs e)
        {
            Response.Redirect("AllReportsForDealers.aspx");
        }


        protected void gvProductAllReportD_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                if (ddlDocumnetType.SelectedValue == "1")
                {
                    e.Row.Cells[6].HorizontalAlign = HorizontalAlign.Right;
                    decimal d = Decimal.Parse(e.Row.Cells[6].Text);
                    decimal rounded = Decimal.Round(d, 2);
                    e.Row.Cells[6].Text = rounded.ToString("#,##0.##");


                }
                if (ddlDocumnetType.SelectedValue == "2")
                {
                    e.Row.Cells[6].HorizontalAlign = HorizontalAlign.Right;
                    decimal d = Decimal.Parse(e.Row.Cells[6].Text);
                    decimal rounded = Decimal.Round(d, 2);
                    e.Row.Cells[6].Text = rounded.ToString("#,##0.##");

                }
                if (ddlDocumnetType.SelectedValue == "3")
                {
                    e.Row.Cells[7].HorizontalAlign = HorizontalAlign.Right;
                    decimal d = Decimal.Parse(e.Row.Cells[7].Text);
                    decimal rounded = Decimal.Round(d, 2);
                    e.Row.Cells[7].Text = rounded.ToString("#,##0.##");

                }
                if (ddlDocumnetType.SelectedValue == "4")
                {
                    e.Row.Cells[5].HorizontalAlign = HorizontalAlign.Right;
                    decimal d = Decimal.Parse(e.Row.Cells[5].Text);
                    decimal rounded = Decimal.Round(d, 2);
                    e.Row.Cells[5].Text = rounded.ToString("#,##0.##");

                    e.Row.Cells[7].HorizontalAlign = HorizontalAlign.Right;
                    decimal d1 = Decimal.Parse(e.Row.Cells[7].Text);
                    decimal rounded1 = Decimal.Round(d1, 2);
                    e.Row.Cells[7].Text = rounded1.ToString("#,##0.##");

                }


            }

        }

        //protected void txtDescription_TextChanged(object sender, EventArgs e)
        //{
        //    if (txtDescription.Text != "" )
        //    {
        //        Session["ItemID"] = hfProductID.Value;
        //    }
        //    else
        //    {
        //        Session["ItemID"] = null;
        //    }
        //}
    }
}