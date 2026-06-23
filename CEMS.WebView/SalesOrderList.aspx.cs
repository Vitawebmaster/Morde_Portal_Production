using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DTO;
using System.Data;
using CEMS.DataAccess;
using System.Data.SqlClient;
using CEMS.Utility.DataAccessUtility;
using System.Configuration;
using System.Web.UI.DataVisualization.Charting;
using CEMS.WebView.UserControls;
using System.Globalization;

namespace CEMS.WebView
{
    public partial class SalesOrderList : System.Web.UI.Page
    {
        SalesOrderListDataAccess salesOrderListDataAccess = new SalesOrderListDataAccess();
        SalesOrderListDTO salesOrderListDTO = new SalesOrderListDTO();
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        DataSet ds = new DataSet();
        //string Dealername;
        //string customername;
        string searchval;
        int numberval;
        int createdby;
        int salesorderno;
        int billno;
        int userID;
        int range;
        DateTime fromdate;
        DateTime todate;

        private string FilterDealerName;
        private string FilterCustomerName;
        private string FilterStatus;
        private string FilterSalesOrderNo;
        private string FilterDate;
        private string FilterBillNo;
        private string FilterObjectType;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //txtCreatedBy.Text = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                GetChartType();
                FillddlStatus();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Sales Order List";

                FillddlObjectType();
            }
        }

        private void FillddlObjectType()
        {
            DataSet ds1 = new DataSet();
            try
            {
                ds1 = salesOrderListDataAccess.GetObjectType();
                ddlObjectType.DataSource = ds1;
                ddlObjectType.DataValueField = "ObjectID";
                ddlObjectType.DataTextField = "ObjectType";
                ddlObjectType.DataBind();


            }
            catch
            {
                ddlObjectType.DataSource = null;
                ddlObjectType.DataBind();
            }
        }

        private void FillddlStatus()
        {
            DataSet ddlDS = new DataSet();
            try
            {
                ddlDS = salesOrderListDataAccess.FillStatus(salesOrderListDTO);
                if (ddlDS != null)
                {
                    string[] ddlarray = new string[ddlDS.Tables[0].Rows.Count];

                    for (int i = 0; i < ddlarray.Length; i++)
                    {
                        if (i.Equals(0))
                        {
                            ddlarray[i] = "Select";
                        }
                        else
                        {
                            int j = 1;
                            ddlarray[i - j] = ddlDS.Tables[0].Rows[i - j]["Status"].ToString();
                        }
                    }
                    DDLStatus.DataSource = ddlDS;
                    DDLStatus.DataValueField = "SalesOrderStatusID";
                    DDLStatus.DataTextField = "Status";
                    DDLStatus.DataBind();
                }
                else
                {
                    DDLStatus.DataSource = null;
                    DDLStatus.DataBind();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //private void FillddlStatus(string ddlStatus)
        //{

        //}


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Session["UserInfo"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
            salesOrderListDTO.userID = Convert.ToInt32(Session["UserInfo"].ToString());
            //CheckValue();
            FilterValues();

            lblTotalValue.Text = "";
            lblTotalQuantity.Text = "";
            decimal sum = 0;
            decimal sum1 = 0;
            decimal a;
            decimal b;
            decimal c;
            decimal add = 0;
            //  decimal temp = 0;
            foreach (GridViewRow row in gvSalesOrderList.Rows)
            {

                Label lblSOTotal = (Label)row.FindControl("lblSOTotal");
                Label lblQuantity = (Label)row.FindControl("lblQuantity");


                if (lblSOTotal.Text == "")
                {
                    lblSOTotal.Text = "0";


                }

                sum1 = Convert.ToDecimal(lblSOTotal.Text) + sum1;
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

        private void FilterValues()
        {
            //if (txtDealerName.Text != "")
            //{
            //    //salesOrderListDTO.Dealername = txtDealerName.Text;
            //    FilterDealerName = "and dm.DealerName='" + txtDealerName.Text + "'";
            //}
            //else
            //{
            //    FilterDealerName = "";
            //}

            ddlGraphList.Visible = true;
            btGraph.Visible = true;
            lblSelectGraph.Visible = true;
            String DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];

            FilterDealerName = "and dm.DealerID='" + DealerId + "'";



            if (txtCustomerName.Text != "")
            {
                FilterCustomerName = "and cm.CustomerName='" + txtCustomerName.Text + "'";
            }
            else
            {
                FilterCustomerName = "";
            }
            if (DDLStatus.SelectedIndex > 0)
            {
                FilterStatus = "and sst.SalesOrderStatusID='" + DDLStatus.SelectedValue + "'";
            }
            else
            {
                FilterStatus = "";
            }

            if (txtSalesOrderNo.Text != "")
            {
                FilterSalesOrderNo = "and so.SalesOrderNO='" + txtSalesOrderNo.Text + "'";
            }
            else
            {
                FilterSalesOrderNo = "";
            }
            if (txtFromDate.Text != "" || txtToDate.Text != "")
            {
                string fromdate, todate;
                if (txtToDate.Text == "")
                {
                    todate = DateTime.Now.ToString("dd MMM yyyy");
                }
                else
                {
                    todate = txtToDate.Text;
                }
                if (txtFromDate.Text == "")
                {
                    fromdate = DateTime.Now.ToString("dd MMM yyyy");
                }
                else
                {
                    fromdate = txtFromDate.Text;
                }

                FilterDate = "and cast(so.SODate as date) between '" + fromdate + "' and '" + todate + "'";
            }
            else
            {
                FilterDate = "";
            }
            if (ddlObjectType.SelectedIndex > 0)
            {
                FilterObjectType += "and otm.ObjectID='" + ddlObjectType.SelectedValue + "'";
            }
            else
            {
                FilterObjectType = "";
            }



            string AllFilters = "" + FilterDealerName + " " + FilterCustomerName + " " + FilterStatus + " " + FilterSalesOrderNo + " " + FilterDate + " " + FilterObjectType + " ";
            //DataSet ds = salesOrderListDataAccess.FilterwiseSOList(AllFilters);

            string str = " select so.SalesOrderID as [SONo],so.SalesOrderNO, CONVERT( varchar,so.SODate,106) as [SODate], " +
                         " cm.CustomerName as [CustomerName], sst.Status as [Status],sst.SalesOrderStatusID, so.TotalPrice " +
                         " as [SOTotal],'' as Quantity,um.UserID, dm.DealerName as [DealerName], " +
                         " so.ObjectTypeID,otm.ObjectType,cm.Location " +
                         " from SalesOrder so,CustomerMaster cm, SalesOrderStatus sst,UserMaster um,DealerMaster dm, ObjectTypeMaster otm " +
                         " where so.CustomerID=cm.CustomerID and sst.SalesOrderStatusID=so.SalesOrderStatusID " +
                         " and um.UserID=so.UserID and dm.DealerID=so.DealerID and so.ObjectTypeID=otm.ObjectID " + AllFilters + " order by so.whenentered desc ";

            SqlCommand cmd = new SqlCommand(str, Con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
            {
                gvSalesOrderList.DataSource = ds;
                gvSalesOrderList.DataBind();
            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
            }
            UpdatePanel2.Update();
        }

        private void FillGrid(string name, int userID)
        {

            DataSet ds1 = new DataSet();
            try
            {
                ds1 = salesOrderListDataAccess.FillSOLGrid(salesOrderListDTO);
                if (ds1 != null)
                {
                    gvSalesOrderList.DataSource = ds1;
                    gvSalesOrderList.DataBind();
                }
                else
                {
                    gvSalesOrderList.DataSource = null;
                    gvSalesOrderList.DataBind();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void FillGrid(int numberval, int userID)
        {
            DataSet ds1 = new DataSet();
            try
            {
                ds1 = salesOrderListDataAccess.FillSOLGrid(salesOrderListDTO);
                if (ds1 != null)
                {
                    gvSalesOrderList.DataSource = ds1;
                    gvSalesOrderList.DataBind();
                }
                else
                {
                    gvSalesOrderList.DataSource = null;
                    gvSalesOrderList.DataBind();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void FillGrid(DateTime? Date, int userID)
        {
            DataSet ds1 = new DataSet();
            try
            {
                ds1 = salesOrderListDataAccess.FillSOLGrid(salesOrderListDTO);
                if (ds1 != null)
                {
                    gvSalesOrderList.DataSource = ds1;
                    gvSalesOrderList.DataBind();
                }
                else
                {
                    gvSalesOrderList.DataSource = null;
                    gvSalesOrderList.DataBind();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void FillGrid(DateTime? FromDate, DateTime? ToDate, int userID)
        {
            DataSet ds1 = new DataSet();
            try
            {
                ds1 = salesOrderListDataAccess.FillSOLGrid(salesOrderListDTO);
                if (ds1 != null)
                {
                    gvSalesOrderList.DataSource = ds1;
                    gvSalesOrderList.DataBind();
                }
                else
                {
                    gvSalesOrderList.DataSource = null;
                    gvSalesOrderList.DataBind();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void CheckValue()
        {
            ddlGraphList.Visible = true;
            btGraph.Visible = true;
            lblSelectGraph.Visible = true;

            //if (txtDealerName.Text != "")
            //{
            //    salesOrderListDTO.Dealername = txtDealerName.Text;
            //    FillGrid(salesOrderListDTO.Dealername, salesOrderListDTO.userID);
            //}

            if (txtCustomerName.Text != "")
            {
                salesOrderListDTO.Customername = txtCustomerName.Text;
                FillGrid(salesOrderListDTO.Customername, salesOrderListDTO.userID);
            }

            else if (txtSalesOrderNo.Text != "")
            {
                salesOrderListDTO.Salesorderno = Convert.ToInt32(txtSalesOrderNo.Text);
                FillGrid(salesOrderListDTO.Salesorderno, salesOrderListDTO.userID);
            }

            //else if (txtBillNo.Text != "")
            //{
            //    salesOrderListDTO.Billno = Convert.ToInt32(txtBillNo.Text);
            //    FillGrid(salesOrderListDTO.Billno, salesOrderListDTO.userID);
            //}

            else if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                salesOrderListDTO.FromDate = Convert.ToDateTime(txtFromDate.Text);
                salesOrderListDTO.ToDate = Convert.ToDateTime(txtToDate.Text);
                FillGrid(salesOrderListDTO.FromDate, salesOrderListDTO.ToDate, salesOrderListDTO.userID);
            }

            else if (txtFromDate.Text != "" && txtToDate.Text == null)
            {
                salesOrderListDTO.FromDate = Convert.ToDateTime(txtFromDate.Text);
                FillGrid(salesOrderListDTO.FromDate, salesOrderListDTO.userID);
            }

            else if (txtToDate.Text != "" && txtFromDate.Text == null)
            {
                salesOrderListDTO.ToDate = Convert.ToDateTime(txtToDate.Text);
                FillGrid(salesOrderListDTO.ToDate, salesOrderListDTO.userID);
            }

            else if (DDLStatus.SelectedValue != "0")
            {
                salesOrderListDTO.Status = Convert.ToInt32(DDLStatus.SelectedValue.ToString());
                FillGrid(salesOrderListDTO.Status, salesOrderListDTO.userID);
            }
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> PromptDealerName(string prefixText)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            //parameter[1] = new SqlParameter("@selectDetails", null);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSAutoComplete_GetDealerName", parameter);
            List<string> Dealername = new List<string>();
            string cName;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {

                cName = row["DealerName"].ToString();
                Dealername.Add(cName);
            }

            return Dealername;
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomerName(string prefixText, int count)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomerName", parameter);
            List<string> customername = new List<string>();
            string cName;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {

                cName = row["CustomerName"].ToString();
                customername.Add(cName);
            }

            return customername;
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetSalesOrderNo(int prefixText, int count)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText1", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetSalesOrderNo", parameter);
            List<string> SalesOrderNo = new List<string>();
            string cName;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {

                cName = row["SalesOrderID"].ToString();
                SalesOrderNo.Add(cName);
            }

            return SalesOrderNo;
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetBillNo(int prefixText, int count)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText1", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetGetBillNo", parameter);
            List<string> BillNo = new List<string>();
            string cName;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {

                cName = row["BillId"].ToString();
                BillNo.Add(cName);
            }

            return BillNo;
        }

        private void GetChartType()
        {
            ddlGraphList.Items.Add("Select");
            foreach (int chartType in Enum.GetValues(typeof(SeriesChartType)))
            {
                if (chartType == 3 || chartType == 4 || chartType == 7 || chartType == 10 || chartType == 13 || chartType == 14 || chartType == 15 || chartType == 17 || chartType == 18 || chartType == 19 || chartType == 21)
                {
                    ListItem Li = new ListItem(Enum.GetName(typeof(SeriesChartType), chartType), chartType.ToString());
                    ddlGraphList.Items.Add(Li);
                }
            }

        }

        protected void btGraph_Click(object sender, EventArgs e)
        {
            //Session["UserInfo"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
            //salesOrderListDTO.userID = Convert.ToInt32(Session["UserInfo"].ToString());
            // CheckValueForChart();

        }

        protected void gvSalesOrderList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmdEdit")
            {
                //hfchkEdit.Value = "1";
                int RowIndex = Convert.ToInt32(e.CommandArgument);

                Label SONumber = (Label)gvSalesOrderList.Rows[RowIndex].FindControl("lblSONo");
                try
                {
                    Response.Redirect("CreateSalesOrder.aspx?SalesOrderNumber=" + SONumber.Text);
                }
                catch (Exception)
                {
                    throw;
                }
            }

            if (e.CommandName == "cmdBill")
            {
                try
                {
                    int Row = Convert.ToInt32(e.CommandArgument);
                    Label SONo = (Label)gvSalesOrderList.Rows[Row].FindControl("lbl_SONo");
                    Response.Redirect("SalesOrderBilling.aspx?SalesOrderNumber=" + SONo.Text);
                }
                catch (Exception)
                {
                    throw;
                }
            }

            if (e.CommandName == "cmdClose")
            {
                try
                {
                    int Row = Convert.ToInt32(e.CommandArgument);
                    Label SONo = (Label)gvSalesOrderList.Rows[Row].FindControl("lbl_SONo");
                    Response.Redirect("SalesOrderClose.aspx?SalesOrderNumber=" + SONo.Text);
                }
                catch (Exception)
                {
                    throw;
                }
            }

            if (e.CommandName == "cmdView")
            {

                int RowIndex = Convert.ToInt32(e.CommandArgument);


                Label lblBillId = (Label)gvSalesOrderList.Rows[RowIndex].FindControl("lblBillId");
                Label lblSONo = (Label)gvSalesOrderList.Rows[RowIndex].FindControl("lblSONo");
                Label lblObjectType = (Label)gvSalesOrderList.Rows[RowIndex].FindControl("lblObjectType");
                try
                {
                    if (lblObjectType.Text=="Sales Order")
                    {
                        Response.Redirect("CreateSalesOrder.aspx?SOID=" + lblSONo.Text + "&ObjectType=" + lblObjectType.Text + "&CommandType=View");
                    }
                    if (lblObjectType.Text == "Quick Sales")
                    {
                        Response.Redirect("QuickSale.aspx?SOID=" + lblSONo.Text + "&ObjectType=" + lblObjectType.Text + "&CommandType=View");
                    }
                  
                }

                catch
                {
                    throw;
                }

            }
        }

        //private void CheckValueForChart()
        //{

        //    {
        //        //if (txtDealerName.Text != "")
        //        //{
        //        //    salesOrderListDTO.Dealername = txtDealerName.Text;
        //        //    FillChart(salesOrderListDTO.Dealername, salesOrderListDTO.userID);
        //        //}

        //        //else 
        //        if (txtCustomerName.Text != "")
        //        {
        //            salesOrderListDTO.Customername = txtCustomerName.Text;
        //            FillChart(salesOrderListDTO.Customername, salesOrderListDTO.userID);
        //        }

        //        else if (txtSalesOrderNo.Text != "")
        //        {
        //            salesOrderListDTO.Salesorderno = Convert.ToInt32(txtSalesOrderNo.Text);
        //            FillChart(salesOrderListDTO.Salesorderno, salesOrderListDTO.userID);
        //        }

        //        //else if (txtBillNo.Text != "")
        //        //{
        //        //    salesOrderListDTO.Billno = Convert.ToInt32(txtBillNo.Text);
        //        //    FillChart(salesOrderListDTO.Billno, salesOrderListDTO.userID);
        //        //}

        //        else if (txtFromDate.Text != "" && txtToDate.Text != "")
        //        {
        //            salesOrderListDTO.FromDate = Convert.ToDateTime(txtFromDate.Text);
        //            salesOrderListDTO.ToDate = Convert.ToDateTime(txtToDate.Text);
        //            FillChart(salesOrderListDTO.FromDate, salesOrderListDTO.ToDate, salesOrderListDTO.userID);
        //        }

        //        else if (txtFromDate.Text != "" && txtToDate.Text == null)
        //        {
        //            salesOrderListDTO.FromDate = Convert.ToDateTime(txtFromDate.Text);
        //            FillChart(salesOrderListDTO.FromDate, salesOrderListDTO.userID);
        //        }

        //        else if (txtToDate.Text != "" && txtFromDate.Text == null)
        //        {
        //            salesOrderListDTO.ToDate = Convert.ToDateTime(txtToDate.Text);
        //            FillChart(salesOrderListDTO.ToDate, salesOrderListDTO.userID);
        //        }

        //        else if (DDLStatus.SelectedItem.ToString() != "")
        //        {
        //            salesOrderListDTO.Status = Convert.ToInt32(DDLStatus.SelectedValue.ToString());
        //            FillChart(salesOrderListDTO.Status, salesOrderListDTO.userID);
        //        }
        //        else if (ddlObjectType.SelectedItem.ToString() != "")
        //        {
        //            salesOrderListDTO.ObjectType = ddlObjectType.SelectedValue.ToString();
        //            FillChart(salesOrderListDTO.ObjectType, salesOrderListDTO.userID);
        //        }
        //    }
        //}

        //private void FillChart(string name, int userID)
        //{
        //    DataSet chartds = new DataSet();
        //    try
        //    {
        //        chartds = salesOrderListDataAccess.FillSOLGrid(salesOrderListDTO);

        //        if (chartds != null)
        //        {
        //            gvSalesOrderList.DataSource = chartds;
        //            gvSalesOrderList.DataBind();

        //            Chart1.Series["series1"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
        //            //Chart1.Series["series2"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
        //            //Chart1.Series["series3"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
        //            Chart1.DataSource = chartds;
        //            //Chart1.DataSource = ds;
        //            Chart1.DataBind();
        //        }
        //        else
        //        {
        //            gvSalesOrderList.DataSource = null;
        //            gvSalesOrderList.DataBind();
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //private void FillChart(int numberval, int userID)
        //{
        //    DataSet chartds = new DataSet();
        //    try
        //    {
        //        chartds = salesOrderListDataAccess.FillSOLGrid(salesOrderListDTO);

        //        if (chartds != null)
        //        {
        //            gvSalesOrderList.DataSource = chartds;
        //            gvSalesOrderList.DataBind();

        //            Chart1.Series["series1"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
        //            //Chart1.Series["series2"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
        //            //Chart1.Series["series3"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
        //            //Chart1.DataSource = chartds;
        //            Chart1.DataSource = ds;

        //            Chart1.DataBind();
        //        }
        //        else
        //        {
        //            gvSalesOrderList.DataSource = null;
        //            gvSalesOrderList.DataBind();
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //private void FillChart(DateTime? FromDate, DateTime? ToDate, int userID)
        //{
        //    DataSet chartds = new DataSet();
        //    try
        //    {
        //        chartds = salesOrderListDataAccess.FillSOLGrid(salesOrderListDTO);

        //        if (chartds != null)
        //        {
        //            gvSalesOrderList.DataSource = chartds;
        //            gvSalesOrderList.DataBind();

        //            Chart1.Series["series1"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
        //            //Chart1.Series["series2"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
        //            //Chart1.Series["series3"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
        //            //Chart1.DataSource = chartds;
        //            Chart1.DataSource = ds;
        //            Chart1.DataBind();
        //        }
        //        else
        //        {
        //            gvSalesOrderList.DataSource = null;
        //            gvSalesOrderList.DataBind();
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //private void FillChart(DateTime? Date, int userID)
        //{
        //    DataSet chartds = new DataSet();
        //    try
        //    {
        //        chartds = salesOrderListDataAccess.FillSOLGrid(salesOrderListDTO);

        //        if (chartds != null)
        //        {
        //            gvSalesOrderList.DataSource = chartds;
        //            gvSalesOrderList.DataBind();

        //            Chart1.Series["series1"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
        //            //Chart1.Series["series2"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
        //            //Chart1.Series["series3"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
        //            //Chart1.DataSource = chartds;
        //            Chart1.DataSource = ds;

        //            Chart1.DataBind();
        //        }
        //        else
        //        {
        //            gvSalesOrderList.DataSource = null;
        //            gvSalesOrderList.DataBind();
        //        }

        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}

        protected void Button1_Click(object sender, EventArgs e)
        {
            txtFromDate.Text = "";
            txtToDate.Text = "";
            ddlObjectType.SelectedIndex = 0;
            txtSalesOrderNo.Text = "";
            txtCustomerName.Text = "";
            DDLStatus.SelectedIndex = 0;


        }

        protected void gvSalesOrderList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string WhereText = "";
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblSONo = (Label)e.Row.FindControl("lblSONo");

                Label lblObjectType = (Label)e.Row.FindControl("lblObjectType");
                LinkButton lnkBills = (LinkButton)e.Row.FindControl("lnkBills");
                LinkButton imbtngvprospectus = (LinkButton)e.Row.FindControl("imbtngvprospectus");
                Label lblQuantity = (Label)e.Row.FindControl("lblQuantity");

                Label lblStatus = (Label)e.Row.FindControl("lblStatus");

                if (lblObjectType.Text == "Quick Sales")
                {
                    lnkBills.Visible = false;
                    imbtngvprospectus.Visible = false;
                }
                else
                {
                    lnkBills.Visible = true;
                    imbtngvprospectus.Visible = true;
                }



                WhereText = " Where SalesOrderItems.SalesOrderID='" + lblSONo.Text + "'";
                string str = " select Sum(Quantity) as Quantity from SalesOrderItems " + WhereText;
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblQuantity.Text = ds.Tables[0].Rows[0]["Quantity"].ToString();
                }


            }


        }

        protected void gvSalesOrderList_Sorting(object sender, GridViewSortEventArgs e)
        {
            FilterValues();
            DataSet ds = (DataSet)gvSalesOrderList.DataSource;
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

                gvSalesOrderList.DataSource = dsSorted;
                gvSalesOrderList.DataBind();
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

        protected void gvSalesOrderList_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvSalesOrderList.PageIndex = e.NewPageIndex;
            FilterValues();
        }
    }
}