using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Web.UI.DataVisualization.Charting;
using System.Data.SqlClient;
using System.Data.OleDb;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using System.Web.Services;
using CEMS.Utility.DataAccessUtility;
using CEMS.DataAccess;
using System.Globalization;
using System.Threading;

public partial class LandingPage : System.Web.UI.Page
{
    public static int DealerID;
    public static int UID;
    public static int Designation;
    LandingPageDataAccess landingPageDataAccess = new LandingPageDataAccess();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            UID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
            Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            Designation = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"].ToString());
            DealerID = Convert.ToInt32(Session["DealerID"].ToString());
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Home";
            DashBoard();
            FillFav();

        }
    }

    private void DashBoard()
    {
        if (DealerID == 1 && (Designation != 2 && Designation != 5 && Designation != 7 && Designation != 9 && Designation != 14))
        {
            Trend(DealerID);
            Sale(DealerID);
            Purchase(DealerID);
            FillDataInCoupons(DealerID);
            DrawMonthLineChart(DealerID);
        }
        else if (UID != 0 && DealerID == 1)
        {
            TrendDesignation(UID);
            SaleDesignation(UID);
            PurchaseDesignation(UID);
            FillDataInCouponsDesignation(UID);
            DrawMonthLineChartDesignation(UID);
        }
        else
        {
            Trend(DealerID);
            Sale(DealerID);
            Purchase(DealerID);
            FillDataInCoupons(DealerID);
            DrawMonthLineChart(DealerID);
        }

    }

    private void DrawMonthLineChartDesignation(int UID)
    {
        try
        {
            if (UID != 0)
            {
                DataSet ds = LandingPageDataAccess.GetMonthLineChartDesignation(UID);
                DataView dv = ds.Tables[0].DefaultView;
                if (ds != null)
                {
                    Chart1.DataSource = dv;
                    Chart1.Series["series1"].MarkerStyle = MarkerStyle.Circle;
                    Chart1.Series["series1"].MarkerSize = 10;
                    Chart1.Series["series1"].IsValueShownAsLabel = true;
                    Chart1.DataBind();
                }
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    #region Product chart
    [WebMethod]
    private void DrawMonthLineChart(int DealerID)
    {
        try
        {
            DataSet ds = LandingPageDataAccess.GetMonthLineChart(DealerID);
            DataView dv = ds.Tables[0].DefaultView;
            //dv.Sort = "System Stock ASC";
            if (ds != null)
            {
                Chart1.DataSource = dv;
                //Chart1.Series["series1"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType));
                //Chart1.Series["series2"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType));
                //Chart1.Series["series3"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType));

                Chart1.Series["series1"].MarkerStyle = MarkerStyle.Circle;
                Chart1.Series["series1"].MarkerSize = 14;
                //Chart1.Series["series2"].MarkerStyle = MarkerStyle.Circle;
                //Chart1.Series["series2"].MarkerSize = 14;
                //Chart1.Series["series3"].MarkerStyle = MarkerStyle.Circle;
                //Chart1.Series["series3"].MarkerSize = 14;


                Chart1.Series["series1"].IsValueShownAsLabel = true;
                //Chart1.Series["series2"].IsValueShownAsLabel = true;
                //Chart1.Series["series3"].IsValueShownAsLabel = true;
                Chart1.DataBind();



            }
            else
            {

            }
        }
        catch (Exception)
        {
            throw;
        }

    }

    public class MonthLineChart
    {
        public string RegionName { get; set; }
        public string LeadCount { get; set; }
    }
    #endregion

    private void FillDataInCouponsDesignation(int UID)
    {
        try
        {
            DataSet ds = landingPageDataAccess.FillDataInCouponsDesignation(UID);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0 && ds.Tables[0].Rows[0]["Purchase This Month"].ToString() != "")
            {
                //lblPurchaseThisMonth.Text = ds.Tables[0].Rows[0]["Purchase This Month"].ToString();
                lblPurchaseThisMonth.Text = decimal.Round(Convert.ToDecimal(ds.Tables[0].Rows[0]["Purchase This Month"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
            }
            else
            {
                lblPurchaseThisMonth.Text = "";
            }

            if (ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0 && ds.Tables[1].Rows[0]["Open PO"].ToString() != "")
            {
                //lblOpenPORupees.Text = ds.Tables[1].Rows[0]["Open PO"].ToString();
                lblOpenPORupees.Text = decimal.Round(Convert.ToDecimal(ds.Tables[1].Rows[0]["Open PO"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
            }
            else
            {
                lblOpenPORupees.Text = "";
            }

            if (ds.Tables[2] != null && ds.Tables[2].Rows.Count > 0 && ds.Tables[2].Rows[0]["Sales This Month"].ToString() != "")
            {
                //lblSalesThisMonth.Text = ds.Tables[2].Rows[0]["Sales This Month"].ToString();
                lblSalesThisMonth.Text = decimal.Round(Convert.ToDecimal(ds.Tables[2].Rows[0]["Sales This Month"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
            }
            else
            {
                lblSalesThisMonth.Text = "";
            }

            if (ds.Tables[3] != null && ds.Tables[3].Rows.Count > 0 && ds.Tables[3].Rows[0]["Open SO"].ToString() != "")
            {
                //lblOpenSO.Text = ds.Tables[3].Rows[0]["Open SO"].ToString();
                lblOpenSO.Text = decimal.Round(Convert.ToDecimal(ds.Tables[3].Rows[0]["Open SO"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
            }
            else
            {
                lblOpenSO.Text = "";
            }

            if (ds.Tables[4] != null && ds.Tables[4].Rows.Count > 0 && ds.Tables[4].Rows[0]["Stock Value"].ToString() != "")
            {
                //lblStockValue.Text = ds.Tables[4].Rows[0]["Stock Value"].ToString();
                lblStockValue.Text = decimal.Round(Convert.ToDecimal(ds.Tables[4].Rows[0]["Stock Value"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
            }
            else
            {
                lblStockValue.Text = "";
            }

            if (ds.Tables[5] != null && ds.Tables[5].Rows.Count > 0 && ds.Tables[5].Rows[0]["AR Balance"].ToString() != "")
            {
                //lblARBalance.Text = ds.Tables[5].Rows[0]["AR Balance"].ToString();
                lblARBalance.Text = decimal.Round(Convert.ToDecimal(ds.Tables[5].Rows[0]["AR Balance"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
            }
            else
            {
                lblARBalance.Text = "";
            }

            if (ds.Tables[6] != null && ds.Tables[6].Rows.Count > 0 && ds.Tables[6].Rows[0]["AP Balance"].ToString() != "")
            {
                //lblAPBalance.Text = ds.Tables[6].Rows[0]["AP Balance"].ToString();
                lblAPBalance.Text = decimal.Round(Convert.ToDecimal(ds.Tables[6].Rows[0]["AP Balance"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
            }
            else
            {
                lblAPBalance.Text = "";
            }
            if (ds.Tables[7] != null && ds.Tables[7].Rows.Count > 0 && ds.Tables[7].Rows[0]["Open PO"].ToString() != "")
            {
                //lblOpenPO.Text = ds.Tables[7].Rows[0]["Open PO"].ToString();
                lblOpenPO.Text = decimal.Round(Convert.ToDecimal(ds.Tables[7].Rows[0]["Open PO"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
            }
            else
            {
                lblOpenPO.Text = "";
            }
            if (ds.Tables[8] != null && ds.Tables[8].Rows.Count > 0 && ds.Tables[8].Rows[0]["Open SO"].ToString() != "")
            {
                //lblOpenSONo.Text = ds.Tables[8].Rows[0]["Open SO"].ToString();
                lblOpenSONo.Text = decimal.Round(Convert.ToDecimal(ds.Tables[8].Rows[0]["Open SO"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
            }
            else
            {
                lblOpenSONo.Text = "";
            }
            if (ds.Tables[9] != null && ds.Tables[9].Rows.Count > 0 && ds.Tables[9].Rows[0]["Month Collection"].ToString() != "")
            {
                //lblMonthCollection.Text = ds.Tables[9].Rows[0]["Month Collection"].ToString();
                lblMonthCollection.Text = decimal.Round(Convert.ToDecimal(ds.Tables[9].Rows[0]["Month Collection"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
            }
            else
            {
                lblMonthCollection.Text = "";
            }
        }
        catch (Exception)
        {

            throw;
        }
    }

    private void PurchaseDesignation(int UID)
    {
        DataSet ds = landingPageDataAccess.FillPurchaseDesignationinGrid(UID);
        if (Common.IsValidDataSet(ds))
        {
            gvPurchase.DataSource = ds;
            gvPurchase.DataBind();
            gvPurchase.UseAccessibleHeader = true;
            gvPurchase.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        else
        {
            gvPurchase.DataSource = null;
            gvPurchase.DataBind();
        }
    }

    private void SaleDesignation(int UID)
    {
        DataSet ds = landingPageDataAccess.FillSaleDesignationinGrid(UID);
        if (Common.IsValidDataSet(ds))
        {
            gvSales.DataSource = ds;
            gvSales.DataBind();
            gvSales.UseAccessibleHeader = true;
            gvSales.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        else
        {
            gvSales.DataSource = null;
            gvSales.DataBind();
        }
    }

    private void TrendDesignation(int UID)
    {
        DataSet ds = landingPageDataAccess.FillTrendDesignationinGrid(UID);
        if (Common.IsValidDataSet(ds))
        {
            gvMFPLTrends.DataSource = ds;
            gvMFPLTrends.DataBind();
            gvMFPLTrends.UseAccessibleHeader = true;
            gvMFPLTrends.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        else
        {
            gvMFPLTrends.DataSource = null;
            gvMFPLTrends.DataBind();
        }
    }

    private void FillDataInCoupons(int DealerID)
    {
        DataSet ds = landingPageDataAccess.FillDataInCoupons(DealerID);
        if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0 && ds.Tables[0].Rows[0]["Purchase This Month"].ToString() != "")
        {
            lblPurchaseThisMonth.Text = decimal.Round(Convert.ToDecimal(ds.Tables[0].Rows[0]["Purchase This Month"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
        }
        else
        {
            lblPurchaseThisMonth.Text = "";
        }

        if (ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0 && ds.Tables[1].Rows[0]["Open PO"].ToString() != "")
        {
            //lblOpenPORupees.Text = ds.Tables[1].Rows[0]["Open PO"].ToString();
            lblOpenPORupees.Text = decimal.Round(Convert.ToDecimal(ds.Tables[1].Rows[0]["Open PO"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
        }
        else
        {
            lblOpenPORupees.Text = "";
        }

        if (ds.Tables[2] != null && ds.Tables[2].Rows.Count > 0 && ds.Tables[2].Rows[0]["Sales This Month"].ToString() != "")
        {
            //lblSalesThisMonth.Text = ds.Tables[2].Rows[0]["Sales This Month"].ToString();
            lblSalesThisMonth.Text = decimal.Round(Convert.ToDecimal(ds.Tables[2].Rows[0]["Sales This Month"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
        }
        else
        {
            lblSalesThisMonth.Text = "";
        }

        if (ds.Tables[3] != null && ds.Tables[3].Rows.Count > 0 && ds.Tables[3].Rows[0]["Open SO"].ToString() != "")
        {
            //lblOpenSO.Text = ds.Tables[3].Rows[0]["Open SO"].ToString();
            lblOpenSO.Text = decimal.Round(Convert.ToDecimal(ds.Tables[3].Rows[0]["Open SO"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
        }
        else
        {
            lblOpenSO.Text = "";
        }

        if (ds.Tables[4] != null && ds.Tables[4].Rows.Count > 0 && ds.Tables[4].Rows[0]["Stock Value"].ToString() != "")
        {
            //lblStockValue.Text = ds.Tables[4].Rows[0]["Stock Value"].ToString();
            lblStockValue.Text = decimal.Round(Convert.ToDecimal(ds.Tables[4].Rows[0]["Stock Value"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
        }
        else
        {
            lblStockValue.Text = "";
        }

        if (ds.Tables[5] != null && ds.Tables[5].Rows.Count > 0 && ds.Tables[5].Rows[0]["AR Balance"].ToString() != "")
        {
            //lblARBalance.Text = ds.Tables[5].Rows[0]["AR Balance"].ToString();
            lblARBalance.Text = decimal.Round(Convert.ToDecimal(ds.Tables[5].Rows[0]["AR Balance"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
        }
        else
        {
            lblARBalance.Text = "";
        }

        if (ds.Tables[6] != null && ds.Tables[6].Rows.Count > 0 && ds.Tables[6].Rows[0]["AP Balance"].ToString() != "")
        {
            //lblAPBalance.Text = ds.Tables[6].Rows[0]["AP Balance"].ToString();
            lblAPBalance.Text = decimal.Round(Convert.ToDecimal(ds.Tables[6].Rows[0]["AP Balance"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
        }
        else
        {
            lblAPBalance.Text = "";
        }
        if (ds.Tables[7] != null && ds.Tables[7].Rows.Count > 0 && ds.Tables[7].Rows[0]["Open PO"].ToString() != "")
        {
            //lblOpenPO.Text = ds.Tables[7].Rows[0]["Open PO"].ToString();
            lblOpenPO.Text = decimal.Round(Convert.ToDecimal(ds.Tables[7].Rows[0]["Open PO"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
        }
        else
        {
            lblOpenPO.Text = "";
        }
        if (ds.Tables[8] != null && ds.Tables[8].Rows.Count > 0 && ds.Tables[8].Rows[0]["Open SO"].ToString() != "")
        {
            //lblOpenSONo.Text = ds.Tables[8].Rows[0]["Open SO"].ToString();
            lblOpenSONo.Text = decimal.Round(Convert.ToDecimal(ds.Tables[8].Rows[0]["Open SO"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
        }
        else
        {
            lblOpenSONo.Text = "";
        }
        if (ds.Tables[9] != null && ds.Tables[9].Rows.Count > 0 && ds.Tables[9].Rows[0]["Month Collection"].ToString() != "")
        {
            //lblMonthCollection.Text = ds.Tables[9].Rows[0]["Month Collection"].ToString();
            lblMonthCollection.Text = decimal.Round(Convert.ToDecimal(ds.Tables[9].Rows[0]["Month Collection"].ToString()), 0).ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
        }
        else
        {
            lblMonthCollection.Text = "";
        }
    }

    private void Purchase(int DealerID)
    {
        DataSet ds = landingPageDataAccess.FillPurchaseinGrid(DealerID);
        if (Common.IsValidDataSet(ds))
        {
            gvPurchase.DataSource = ds;
            gvPurchase.DataBind();
            gvPurchase.UseAccessibleHeader = true;
            gvPurchase.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        else
        {
            gvPurchase.DataSource = null;
            gvPurchase.DataBind();
        }
    }

    private void Sale(int DealerID)
    {
        DataSet ds = landingPageDataAccess.FillSaleinGrid(DealerID);
        if (Common.IsValidDataSet(ds))
        {
            gvSales.DataSource = ds;
            gvSales.DataBind();
            gvSales.UseAccessibleHeader = true;
            gvSales.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        else
        {
            gvSales.DataSource = null;
            gvSales.DataBind();
        }
    }

    private void Trend(int DealerID)
    {
        DataSet ds = landingPageDataAccess.FillTrendinGrid(DealerID);
        if (Common.IsValidDataSet(ds))
        {
            try
            {
                gvMFPLTrends.DataSource = ds;
                gvMFPLTrends.DataBind();
                gvMFPLTrends.UseAccessibleHeader = true;
                gvMFPLTrends.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            catch (Exception)
            {
            }
        }
        else
        {
            gvMFPLTrends.DataSource = null;
            gvMFPLTrends.DataBind();
        }
    }


/////////////////////////// begin fav //////////

    private void FillFav()
    {
        String UId= Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
        DataSet ds = landingPageDataAccess.FillFav_Grid(UId);
        if (Common.IsValidDataSet(ds))
        {
            try
            {
                childRepeater.DataSource = ds;
                childRepeater.DataBind();
               
            }
            catch (Exception)
            {
                throw;
            }
        }
        else
        {
            childRepeater.DataSource = null;
            childRepeater.DataBind();
        }
    }

/// ////////////////// end


    protected string parseValueIntoCurrency(Decimal number)
    {
        // set currency format
        string curCulture = CultureInfo.CreateSpecificCulture("en-IN").ToString();
        System.Globalization.NumberFormatInfo currencyFormat = new
            System.Globalization.CultureInfo(curCulture).NumberFormat;

        currencyFormat.CurrencyNegativePattern = 1;

        return number.ToString("0,0", CultureInfo.CreateSpecificCulture("hi-IN"));
    }

    protected void childRepeater_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            String UId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            Label lblid = (Label)e.Item.FindControl("lblid");
            int id = Convert.ToInt32(lblid.Text);
            DataSet ds = landingPageDataAccess.FillFav_Grid1(id);

            HyperLink hyperlink1 = (HyperLink)e.Item.FindControl("hyperlink1");
         
            hyperlink1.ForeColor = System.Drawing.ColorTranslator.FromHtml( ds.Tables[0].Rows[0]["colorcode"].ToString());
        }
     
    }
}