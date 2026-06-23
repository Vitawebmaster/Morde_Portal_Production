using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using System.Data;
using System.Data.SqlClient;
using CEMS.Utility.DataAccessUtility;
using System.Web.UI.WebControls;
using System.Configuration;
//using Highchart.UI;
//using Highchart.Core;
//using Highchart.Core.Data.Chart;
//using Highchart.Core.PlotOptions;
using CEMS.DataAccess;
using CEMS.WebView.UserControls;


namespace CEMS.WebView
{
    public partial class StockvarianceReport : System.Web.UI.Page
    {
        //StockvarianceReport st = new StockvarianceReport();
        StockVarianceDTO stockvariancedto = new StockVarianceDTO();
        IStockVariencePresenter istockvariance = (new Resolver()).ResolverStockVariancePresenter();
        StockVarianceDataAccess stockVarianceDataAccess = new StockVarianceDataAccess();
        string searchval;
        string graphval;
        int searchWH;
        int searchPD;
        DateTime fromdate;
        DateTime todate;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session["UserID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                stockvariancedto.UserID = Convert.ToInt32(Session["UserID"].ToString());

                Session["RegionStateID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"];

                AutoCompleteExtenderDescription.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];

                Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];

                //string regionStateID = Session["RegionStateID"].ToString();                              

                FillddlWHN(stockvariancedto);

                GetChartType();

            }
            SetData();
        }

        private void SetData()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Stock Variance Report";
        }

        private void FillddlWHN(StockVarianceDTO stockvariancedto)
        {
            DataSet ddlWHN = new DataSet();
            try
            {
                ddlWHN = istockvariance.FillddlWHN(stockvariancedto);

                ddlWareHouseName.DataSource = ddlWHN.Tables[0];
                ddlWareHouseName.DataTextField = "WHName";
                ddlWareHouseName.DataValueField = "WHID";
                ddlWareHouseName.DataBind();


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void FillSTVGrid(string WareHouseId, string Product, string FromDate, string ToDate, string UserID)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = stockVarianceDataAccess.FillGrid(WareHouseId, Product, FromDate, ToDate, UserID);

                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvStockVariance.DataSource = ds;
                    gvStockVariance.DataBind();
                    //gvStockVariance.UseAccessibleHeader = true;
                    //gvStockVariance.HeaderRow.TableSection = TableRowSection.TableHeader;
                    //ddlGraphList.Visible = true;
                    //btGraph.Visible = true;
                }
                else
                {
                    gvStockVariance.DataSource = null;
                    gvStockVariance.DataBind();
                    ddlGraphList.Visible = false;
                    btGraph.Visible = false;
                    uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Info);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            upTourLimit.Update();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {

            Session["UserInfo"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
            int UserID = Convert.ToInt32(Session["UserInfo"].ToString());

            string df = ddlWareHouseName.SelectedValue.ToString();

            //string Date = System.DateTime.Now.ToString();
            DateTime FDt = DateTime.Parse(txtFromDate.Text);
            string ProperFromDate = FDt.ToString("yyyyMMdd");
            string Fdate = ProperFromDate.ToString();

            DateTime TDt = DateTime.Parse(txtToDate.Text);
            string ProperToDate = TDt.ToString("yyyyMMdd");
            string Tdate = ProperToDate.ToString();

            //if (ddlWareHouseName.SelectedItem.Text!= "Select" && txtProduct.Text == "" && txtFromDate.Text == "" && txtToDate.Text == "")
            //{
            //    stockvariancedto.searchTerm = Convert.ToInt32(ddlWareHouseName.SelectedValue);

            //    stockvariancedto.UserID = Convert.ToInt32(Session["UserInfo"].ToString());
            //    FillSTVGrid(stockvariancedto);
            //  //  ClearData();
            //}
            //else if (txtProduct.Text != "" && ddlWareHouseName.SelectedItem.Text == "Select" && txtFromDate.Text == "" && txtToDate.Text == "")
            //{
            //    stockvariancedto.searchTerm1 = txtProduct.Text;
            //    stockvariancedto.UserID = Convert.ToInt32(Session["UserInfo"].ToString());
            //    FillSTVGrid(stockvariancedto);
            //   // ClearData();
            //}
            //else if (txtProduct.Text != "" && ddlWareHouseName.SelectedItem.Text != "Select" && txtFromDate.Text == "" && txtToDate.Text == "")
            //{
            //    stockvariancedto.searchTerm = Convert.ToInt32(ddlWareHouseName.SelectedValue);
            //    stockvariancedto.searchTerm1 = txtProduct.Text;
            //    stockvariancedto.UserID = Convert.ToInt32(Session["UserInfo"].ToString());
            //    FillSTVGrid(stockvariancedto);
            //   // ClearData();
            //}
            //else if (txtFromDate.Text != "" && txtToDate.Text != "" && ddlWareHouseName.SelectedItem.Text != "Select" && txtProduct.Text == "")
            //{
            //    //stockvariancedto.FromDate = Convert.ToDateTime(txtFromDate.Text);
            //    //stockvariancedto.ToDate = Convert.ToDateTime(txtToDate.Text);
            //    stockvariancedto.FromDate1 = txtFromDate.Text;
            //    stockvariancedto.ToDate1 = txtToDate.Text;
            //    stockvariancedto.searchTerm = Convert.ToInt32(ddlWareHouseName.SelectedValue);
            //    stockvariancedto.UserID = Convert.ToInt32(Session["UserInfo"].ToString());
            //    FillSTVGrid(stockvariancedto);
            //   // ClearData();
            //}
            //else if (txtFromDate.Text != "" && txtToDate.Text != "" && ddlWareHouseName.SelectedItem.Text == "Select" && txtProduct.Text == "")
            //{
            //    //stockvariancedto.FromDate = Convert.ToDateTime(txtFromDate.Text);
            //    //stockvariancedto.ToDate = Convert.ToDateTime(txtToDate.Text);                 
            //    stockvariancedto.FromDate1 =txtFromDate.Text;
            //    stockvariancedto.ToDate1 = txtToDate.Text;
            //    stockvariancedto.UserID = Convert.ToInt32(Session["UserInfo"].ToString());
            //    FillSTVGrid(stockvariancedto);
            //   // ClearData();
            //}
            //else if (txtFromDate.Text != "" && txtToDate.Text != "" && ddlWareHouseName.SelectedItem.Text == "Select" && txtProduct.Text != "")
            //{
            //    //stockvariancedto.FromDate = Convert.ToDateTime(txtFromDate.Text);
            //    //stockvariancedto.ToDate = Convert.ToDateTime(txtToDate.Text);
            //    stockvariancedto.FromDate1 = txtFromDate.Text;
            //    stockvariancedto.ToDate1 = txtToDate.Text;
            //    stockvariancedto.searchTerm1 = txtProduct.Text;
            //    stockvariancedto.UserID = Convert.ToInt32(Session["UserInfo"].ToString());
            //    FillSTVGrid(stockvariancedto);
            //   // ClearData();
            //}
            //else if (txtFromDate.Text != "" && txtToDate.Text != "" && ddlWareHouseName.SelectedItem.Text != "Select" && txtProduct.Text != "")
            //{
            //    stockvariancedto.FromDate = Convert.ToDateTime(txtFromDate.Text);
            //    stockvariancedto.ToDate = Convert.ToDateTime(txtToDate.Text);
            //    stockvariancedto.searchTerm = Convert.ToInt32(ddlWareHouseName.SelectedValue);
            //    stockvariancedto.searchTerm1 = txtProduct.Text;
            //    stockvariancedto.UserID = Convert.ToInt32(Session["UserInfo"].ToString());
            //    FillSTVGrid(stockvariancedto);
            //  //  ClearData();
            //}

            //if (ddlWareHouseName.SelectedItem.Text == "Select" && txtProduct.Text == "" && txtFromDate.Text == "" && txtToDate.Text == "")
            //{
            FillSTVGrid(ddlWareHouseName.SelectedValue, txtProduct.Text, Fdate, Tdate, UserID.ToString());
            //}
            //else
            //{
            //    FillSTVGridCombineSearch(ddlWareHouseName.SelectedValue,txtProduct.Text,txtFromDate.Text,txtToDate.Text);
            //}

            //if (gvStockVariance.Rows.Count > 0)
            //{


            //    int count = 0;
            //    foreach (GridViewRow row in gvStockVariance.Rows)
            //    {

            //        Label lblSystemStock = (Label)row.FindControl("lblSystemStock");

            //        if (lblSystemStock.Text == "")
            //        {
            //            lblSystemStock.Text = "0";
            //        }

            //    }
            //}

        }

        //private void FillSTVGridCombineSearch(string WareHouseId, string Product, string FromDate, string ToDate)
        //{
        //    DataSet ds = new DataSet();
        //    string WhereText = "";
        //    if (WareHouseId!=null || WareHouseId!="Select")
        //    {

        //    }
        //}

        private void ClearData()
        {
            ddlWareHouseName.SelectedIndex = -1;
            txtProduct.Text = "";
            txtFromDate.Text = "";
            txtToDate.Text = "";
            gvStockVariance.DataSource = null;
            gvStockVariance.DataBind();
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetItemDescription(string prefixText, int count, string contextKey)
        {

            // int DealerStateId=Convert.ToInt32();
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

        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> GetWareHouseName(string prefixText, int count, string contextKey)
        //{


        //    DataSet dsDetails = new DataSet();
        //    SqlParameter[] parameter = new SqlParameter[3];
        //    parameter[0] = new SqlParameter("@prefixText1", prefixText);
        //    parameter[1] = new SqlParameter("@selectDetails", null);
        //    parameter[2] = new SqlParameter("@DealerID", contextKey);
        //    dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetWareHouseName", parameter);
        //    List<string> WHName = new List<string>();
        //    string cName;
        //    foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {

        //        cName = row["WHName"].ToString();
        //        WHName.Add(cName);
        //    }

        //    return WHName;
        //}

        protected void btGraph_Click(object sender, EventArgs e)
        {

            //Chart1.Visible = true;

            //Session["UserInfo"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
            //stockvariancedto.UserID = Convert.ToInt32(Session["UserInfo"].ToString());

            //string df = ddlWareHouseName.SelectedValue.ToString();

            //if (ddlWareHouseName.SelectedItem.Text != "Select" && txtProduct.Text == "" && txtFromDate.Text == "" && txtToDate.Text == "")
            //{
            //    stockvariancedto.searchTerm = Convert.ToInt32(ddlWareHouseName.SelectedValue);

            //    stockvariancedto.UserID = Convert.ToInt32(Session["UserInfo"].ToString());
            //    FillSTVGrid(stockvariancedto);
            //}
            //else if (txtProduct.Text != "" && ddlWareHouseName.SelectedItem.Text == "Select" && txtFromDate.Text == "" && txtToDate.Text == "")
            //{
            //    stockvariancedto.searchTerm1 = txtProduct.Text;
            //    stockvariancedto.UserID = Convert.ToInt32(Session["UserInfo"].ToString());
            //    FillSTVGrid(stockvariancedto);
            //}
            //else if (txtProduct.Text != "" && ddlWareHouseName.SelectedItem.Text != "Select" && txtFromDate.Text == "" && txtToDate.Text == "")
            //{
            //    stockvariancedto.searchTerm = Convert.ToInt32(ddlWareHouseName.SelectedValue);
            //    stockvariancedto.searchTerm1 = txtProduct.Text;
            //    stockvariancedto.UserID = Convert.ToInt32(Session["UserInfo"].ToString());
            //    FillSTVGrid(stockvariancedto);
            //}
            //else if (txtFromDate.Text != "" && txtToDate.Text != "" && ddlWareHouseName.SelectedItem.Text != "Select" && txtProduct.Text == "")
            //{
            //    //stockvariancedto.FromDate = Convert.ToDateTime(txtFromDate.Text);
            //    //stockvariancedto.ToDate = Convert.ToDateTime(txtToDate.Text);
            //    stockvariancedto.FromDate1 = txtFromDate.Text;
            //    stockvariancedto.ToDate1 = txtToDate.Text;
            //    stockvariancedto.searchTerm = Convert.ToInt32(ddlWareHouseName.SelectedValue);
            //    stockvariancedto.UserID = Convert.ToInt32(Session["UserInfo"].ToString());
            //    FillSTVGrid(stockvariancedto);
            //}
            //else if (txtFromDate.Text != "" && txtToDate.Text != "" && ddlWareHouseName.SelectedItem.Text == "Select" && txtProduct.Text == "")
            //{
            //    //stockvariancedto.FromDate = Convert.ToDateTime(txtFromDate.Text);
            //    //stockvariancedto.ToDate = Convert.ToDateTime(txtToDate.Text);                 
            //    stockvariancedto.FromDate1 = txtFromDate.Text;
            //    stockvariancedto.ToDate1 = txtToDate.Text;
            //    stockvariancedto.UserID = Convert.ToInt32(Session["UserInfo"].ToString());
            //    FillSTVGrid(stockvariancedto);
            //}
            //else if (txtFromDate.Text != "" && txtToDate.Text != "" && ddlWareHouseName.SelectedItem.Text == "Select" && txtProduct.Text != "")
            //{
            //    //stockvariancedto.FromDate = Convert.ToDateTime(txtFromDate.Text);
            //    //stockvariancedto.ToDate = Convert.ToDateTime(txtToDate.Text);
            //    stockvariancedto.FromDate1 = txtFromDate.Text;
            //    stockvariancedto.ToDate1 = txtToDate.Text;
            //    stockvariancedto.searchTerm1 = txtProduct.Text;
            //    stockvariancedto.UserID = Convert.ToInt32(Session["UserInfo"].ToString());
            //    FillSTVGrid(stockvariancedto);
            //}
            //else if (txtFromDate.Text != "" && txtToDate.Text != "" && ddlWareHouseName.SelectedItem.Text != "Select" && txtProduct.Text != "")
            //{
            //    stockvariancedto.FromDate = Convert.ToDateTime(txtFromDate.Text);
            //    stockvariancedto.ToDate = Convert.ToDateTime(txtToDate.Text);
            //    stockvariancedto.searchTerm = Convert.ToInt32(ddlWareHouseName.SelectedValue);
            //    stockvariancedto.searchTerm1 = txtProduct.Text;
            //    stockvariancedto.UserID = Convert.ToInt32(Session["UserInfo"].ToString());
            //    FillSTVGrid(stockvariancedto);
            //}

            //else if (ddlWareHouseName.SelectedItem.Text == "Select" && txtProduct.Text == "" && txtFromDate.Text == "" && txtToDate.Text == "")
            //{
            //    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert Message", "alert('Please select the search value')", true);
            //    FillSTVGrid(stockvariancedto);
            //}

            //if (ddlGraphList.SelectedValue.Equals("Select Graph Type"))
            //{
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert Message", "alert('Please select the GRAPH TYPE')", true);
            //}
            //else
            //{
            //    DataSet chartds = new DataSet();
            //    try
            //    {
            //        chartds = istockvariance.FillChart(stockvariancedto);

            //        if (chartds != null)
            //        {
            //            gvStockVariance.DataSource = chartds;
            //            gvStockVariance.DataBind();

            //            Chart1.DataSource = chartds;

            //            Chart1.Series["series1"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
            //            Chart1.Series["series2"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
            //            Chart1.Series["series3"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);


            //            for (int i = 0; i < chartds.Tables[0].Rows.Count; i++)
            //            {
            //                Chart1.Series["series1"].Points.AddXY(chartds.Tables[0].Rows[i]["Product No"].ToString(), chartds.Tables[0].Rows[i]["System Stock"].ToString());
            //                Chart1.Series["series2"].Points.AddXY(chartds.Tables[0].Rows[i]["Product No"].ToString(), chartds.Tables[0].Rows[i]["Count Stock"].ToString());
            //                Chart1.Series["series3"].Points.AddXY(chartds.Tables[0].Rows[i]["Product No"].ToString(), chartds.Tables[0].Rows[i]["Variance"].ToString());
            //            }
            //            Chart1.ChartAreas["ChartArea1"].AxisX.MajorGrid.Enabled = false;
            //            Chart1.ChartAreas["ChartArea1"].AxisY.MajorGrid.Enabled = false;

            //            Chart1.Series["series1"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
            //            Chart1.Series["series2"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
            //            Chart1.Series["series3"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);

            //            Chart1.Series["series1"].MarkerStyle = MarkerStyle.Circle;
            //            Chart1.Series["series1"].MarkerSize = 14;
            //            Chart1.Series["series2"].MarkerStyle = MarkerStyle.Circle;
            //            Chart1.Series["series2"].MarkerSize = 14;
            //            Chart1.Series["series3"].MarkerStyle = MarkerStyle.Circle;
            //            Chart1.Series["series3"].MarkerSize = 14;

            //            // Chart1.DataSource = chartds;
            //            Chart1.Series["series1"].IsValueShownAsLabel = true;
            //            Chart1.Series["series2"].IsValueShownAsLabel = true;
            //            Chart1.Series["series3"].IsValueShownAsLabel = true;
            //            Chart1.DataBind();
            //        }
            //        else
            //        {
            //            gvStockVariance.DataSource = null;
            //            gvStockVariance.DataBind();
            //        }


            //    }
            //    catch (Exception ex)
            //    {
            //        throw ex;
            //    }
            //}
        }

        private void GetChartType()
        {

            ddlGraphList.Items.Add("Select Graph Type");

            foreach (int chartType in Enum.GetValues(typeof(SeriesChartType)))
            {
                if (chartType == 3 || chartType == 4 || chartType == 7 || chartType == 10 || chartType == 13 || chartType == 14 || chartType == 15 || chartType == 16 || chartType == 17 || chartType == 18 || chartType == 19 || chartType == 21)
                {
                    ListItem Li = new ListItem(Enum.GetName(typeof(SeriesChartType), chartType), chartType.ToString());
                    ddlGraphList.Items.Add(Li);

                }
            }

        }

        protected void txtProduct_TextChanged(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            ClearData();
        }

        //protected void ddlSortdirection_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    Session["UserInfo"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
        //    stockvariancedto.DealerID = Convert.ToInt32(Session["UserInfo"].ToString());




        //    if (txtWareHouseNo.Text != "" && txtProduct.Text == "" && txtFromDate.Text == "" && txtToDate.Text == "")
        //    {
        //        stockvariancedto.searchTerm = (txtWareHouseNo.Text);

        //        stockvariancedto.DealerID = Convert.ToInt32(Session["DealerID"].ToString());
        //        FillSTVGrid(stockvariancedto);
        //    }
        //    else if (txtProduct.Text != "" && txtWareHouseNo.Text == "" && txtFromDate.Text == "" && txtToDate.Text == "")
        //    {
        //        stockvariancedto.searchTerm1 = txtProduct.Text;
        //        stockvariancedto.DealerID = Convert.ToInt32(Session["DealerID"].ToString());
        //        FillSTVGrid(stockvariancedto);
        //    }
        //    else if (txtProduct.Text != "" && txtWareHouseNo.Text != "" && txtFromDate.Text == "" && txtToDate.Text == "")
        //    {
        //        stockvariancedto.searchTerm = (txtWareHouseNo.Text);
        //        stockvariancedto.searchTerm1 = txtProduct.Text;
        //        stockvariancedto.DealerID = Convert.ToInt32(Session["DealerID"].ToString());
        //        FillSTVGrid(stockvariancedto);
        //    }
        //    else if (txtFromDate.Text != "" && txtToDate.Text != "" && txtWareHouseNo.Text != "" && txtProduct.Text == "")
        //    {
        //        stockvariancedto.FromDate = Convert.ToDateTime(txtFromDate.Text);
        //        stockvariancedto.ToDate = Convert.ToDateTime(txtToDate.Text);
        //        stockvariancedto.searchTerm = (txtWareHouseNo.Text);
        //        stockvariancedto.DealerID = Convert.ToInt32(Session["DealerID"].ToString());
        //        FillSTVGrid(stockvariancedto);
        //    }
        //    else if (txtFromDate.Text != "" && txtToDate.Text != "" && txtWareHouseNo.Text == "" && txtProduct.Text == "")
        //    {
        //        stockvariancedto.FromDate = Convert.ToDateTime(txtFromDate.Text);
        //        stockvariancedto.ToDate = Convert.ToDateTime(txtToDate.Text);
        //        stockvariancedto.DealerID = Convert.ToInt32(Session["DealerID"].ToString());
        //        FillSTVGrid(stockvariancedto);
        //    }
        //    else if (txtFromDate.Text != "" && txtToDate.Text != "" && txtWareHouseNo.Text == "" && txtProduct.Text != "")
        //    {
        //        stockvariancedto.FromDate = Convert.ToDateTime(txtFromDate.Text);
        //        stockvariancedto.ToDate = Convert.ToDateTime(txtToDate.Text);
        //        stockvariancedto.searchTerm1 = txtProduct.Text;
        //        stockvariancedto.DealerID = Convert.ToInt32(Session["DealerID"].ToString());
        //        FillSTVGrid(stockvariancedto);
        //    }
        //    else if (txtFromDate.Text != "" && txtToDate.Text != "" && txtWareHouseNo.Text != "" && txtProduct.Text != "")
        //    {
        //        stockvariancedto.FromDate = Convert.ToDateTime(txtFromDate.Text);
        //        stockvariancedto.ToDate = Convert.ToDateTime(txtToDate.Text);
        //        stockvariancedto.searchTerm = txtWareHouseNo.Text;
        //        stockvariancedto.searchTerm1 = txtProduct.Text;
        //        stockvariancedto.DealerID = Convert.ToInt32(Session["DealerID"].ToString());
        //        FillSTVGrid(stockvariancedto);
        //    }

        //    if (ddlGraphList.SelectedValue.Equals("Select"))
        //    {
        //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Alert Message", "alert('Please select the GRAPH TYPE')", true);
        //    }
        //    else
        //    {
        //        DataSet chartds = new DataSet();
        //        try
        //        {
        //            chartds = istockvariance.FillChart(stockvariancedto);

        //            if (chartds != null)
        //            {
        //                gvStockVariance.DataSource = chartds;
        //                gvStockVariance.DataBind();

        //                Chart1.Series["series1"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
        //                Chart1.Series["series2"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);
        //                Chart1.Series["series3"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlGraphList.SelectedValue);

        //                Chart1.Series["series1"].MarkerStyle = MarkerStyle.Circle;
        //                Chart1.Series["series1"].MarkerSize = 14;
        //                Chart1.Series["series2"].MarkerStyle = MarkerStyle.Circle;
        //                Chart1.Series["series2"].MarkerSize = 14;
        //                Chart1.Series["series3"].MarkerStyle = MarkerStyle.Circle;
        //                Chart1.Series["series3"].MarkerSize = 14;

        //                Chart1.DataSource = chartds;
        //                Chart1.Series["series1"].IsValueShownAsLabel = true;
        //                Chart1.Series["series2"].IsValueShownAsLabel = true;
        //                Chart1.Series["series3"].IsValueShownAsLabel = true;
        //                Chart1.DataBind();

        //                //DataView dv = chartds.Tables[0].DefaultView;
        //                //dv.Sort = string.IsNullOrEmpty(sort);
        //            }
        //            else
        //            {
        //                gvStockVariance.DataSource = null;
        //                gvStockVariance.DataBind();
        //            }


        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex;
        //        }
        //    }


        //}

        //protected void ddlSortby_SelectedIndexChanged(object sender, EventArgs e)
        //{

        //}
    }

}