using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;

namespace CEMS.WebView
{
    public partial class RSForecastReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                //lblPagetitle.Text = "RS Forecast Report";
                ((Label)Master.FindControl("lblPagetitle")).Text = "RS Forecast Report";
                spanEmployee.InnerHtml = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                hfCookieUserName.Value = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                hfCookieDesignationID.Value = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
                hfCookieUserID.Value = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            }
        }


        #region  BindProductDivision
        [WebMethod]
        public static string BindProductDivision()
        {
            RSForecastReportDataAccess objSummary = new RSForecastReportDataAccess();
            DataSet ds = objSummary.Productdivision();
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {
                //status dropdown

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    string Value = ds.Tables[0].Rows[i]["Description"].ToString();
                    htmlPrint += @"<li class='liFlterUnCheck' data-id='" + ID + "' data-name = '" + Value + "' > " +
                                    Value + "</li>";
                }
                //ulDivision.InnerHtml = htmlPrint;
            }
            return htmlPrint;

        }

        #endregion

        #region  BindProduct Description
        [WebMethod]
        public static string BindProductDescription(string ProductDivisionID)
        {
            RSForecastReportDataAccess objSummary = new RSForecastReportDataAccess();
            DataSet ds = objSummary.FillProductDescription(ProductDivisionID.TrimEnd(','));
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {
                //status dropdown

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["ItemID"].ToString();
                    string Value = ds.Tables[0].Rows[i]["ItemNo"].ToString();
                    htmlPrint += @"<li class='liFlterUnCheck' data-id='" + ID + "' data-name = '" + Value + "' > " +
                                    Value + "</li>";
                }
                //ulDivision.InnerHtml = htmlPrint;
            }
            return htmlPrint;

        }

        #endregion

        #region  Bind Region
        [WebMethod]
        public static string BindRegionList()
        {
            RSForecastReportDataAccess objSummary = new RSForecastReportDataAccess();
            DataSet ds = objSummary.FillRegion();
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {
                //status dropdown

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["RegionID"].ToString();
                    string Value = ds.Tables[0].Rows[i]["RegionName"].ToString();
                    htmlPrint += @"<li class='liFlterUnCheck' data-id='" + ID + "' data-name = '" + Value + "' > " +
                                    Value + "</li>";
                }
                //ulDivision.InnerHtml = htmlPrint;
            }
            return htmlPrint;

        }
        #endregion

        #region  Bind FromYear
        [WebMethod]
        public static string BindFromYearList()
        {
            RSForecastReportDataAccess objSummary = new RSForecastReportDataAccess();
            DataSet ds = objSummary.FillFromYear();
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {


                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["YearId"].ToString();
                    string Value = ds.Tables[0].Rows[i]["Year"].ToString();
                    htmlPrint += @"<li  data-id='" + ID + "' data-name = '" + Value + "' > " +
                                    Value + "</li>";
                    
                }

            }
            return htmlPrint;
        }

        #endregion

        #region  Bind FromYear
        [WebMethod]
        public static string BindToYearList(int ToYearID)
        {
            RSForecastReportDataAccess objSummary = new RSForecastReportDataAccess();
            DataSet ds = objSummary.FillToYear(ToYearID);
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {


                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["YearId"].ToString();
                    string Value = ds.Tables[0].Rows[i]["Year"].ToString();
                    //htmlPrint += @"<li  data-id='" + ID + "' data-name = '" + Value + "' > " +
                    //                Value + "</li>";
                    htmlPrint = Value;
                }

            }
            return htmlPrint;
        }

        #endregion

        #region  Bind FromMonth
        [WebMethod]
        public static string BindFromMonthList()
        {
            RSForecastReportDataAccess objSummary = new RSForecastReportDataAccess();
            DataSet ds = objSummary.FillMonth();
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    string Value = ds.Tables[0].Rows[i]["MonthName"].ToString();
                    htmlPrint += @"<li  data-id='" + ID + "' data-name = '" + Value + "' > " +
                                    Value + "</li>";
                }

            }
            return htmlPrint;
        }

        #endregion


        #region  Bind ToMonth
        [WebMethod]
        public static string BindToMonthList(int FromMonthId)
        {
           // int abc = Convert.ToInt32(FromMonthId);
            RSForecastReportDataAccess objSummary = new RSForecastReportDataAccess();
            DataSet ds = objSummary.FillToMonth(FromMonthId);
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    string Value = ds.Tables[0].Rows[i]["MonthName"].ToString();
                    //htmlPrint += @"<li  data-id='" + ID + "' data-name = '" + Value + "' > " +
                    //                Value + "</li>";
                    htmlPrint = Value;
                }
            }
            return htmlPrint;
        }

        #endregion


        #region  Bind ForecastName
        [WebMethod]
        public static string BindForecastNameList()
        {
            RSForecastReportDataAccess objSummary = new RSForecastReportDataAccess();
            DataSet ds = objSummary.FillForecastName();
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    string Value = ds.Tables[0].Rows[i]["TemplateName"].ToString();
                    htmlPrint += @"<li  data-id='" + ID + "' data-name = '" + Value + "' > " +
                                    Value + "</li>";
                }

            }

            return htmlPrint;
        }

        #endregion


        #region  Bind State
        [WebMethod]
        public static string BindState(string regionID)
        {
            RSForecastReportDataAccess objSummary = new RSForecastReportDataAccess();
            DataSet ds = objSummary.FillState(regionID.TrimEnd(','));
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {
                //status dropdown

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["Region_Code"].ToString();
                    string Value = ds.Tables[0].Rows[i]["state"].ToString();
                    htmlPrint += @"<li class='liFlterUnCheck' data-id='" + ID + "' data-name = '" + Value + "' > " +
                                    Value + "</li>";
                }
                //ulDivision.InnerHtml = htmlPrint;
            }
            return htmlPrint;

        }

        #endregion

        #region  Bind Location
        [WebMethod]
        public static string BindLocation(string StateID)
        {
            RSForecastReportDataAccess objSummary = new RSForecastReportDataAccess();
            DataSet ds = objSummary.FillCity(StateID.TrimEnd(','));
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {
                //status dropdown

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["citycode"].ToString();
                    string Value = ds.Tables[0].Rows[i]["name"].ToString();
                    htmlPrint += @"<li class='liFlterUnCheck' data-id='" + ID + "' data-name = '" + Value + "' > " +
                                    Value + "</li>";
                }
                //ulDivision.InnerHtml = htmlPrint;
            }
            return htmlPrint;

        }

        #endregion

        #region  bind Dealers
        [WebMethod]
        public static string BindDealers(string LocationID)
        {
            RSForecastReportDataAccess objSummary = new RSForecastReportDataAccess();
            DataSet ds = objSummary.FillDealer(LocationID.TrimEnd(','));
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {
                //status dropdown

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["DealerID"].ToString();
                    string Value = ds.Tables[0].Rows[i]["DealerName"].ToString();
                    htmlPrint += @"<li class='liFlterUnCheck' data-id='" + ID + "' data-name = '" + Value + "' > " +
                                    Value + "</li>";
                }
                //ulDivision.InnerHtml = htmlPrint;
            }
            return htmlPrint;

        }

        #endregion

        #region  bind Designation
        [WebMethod]
        public static string BindDesignation()
        {

            RSForecastReportDataAccess objSummary = new RSForecastReportDataAccess();
            DataSet ds = objSummary.FillDesignation();
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {
                //status dropdown

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["DesignationID"].ToString();
                    string Value = ds.Tables[0].Rows[i]["Designations"].ToString();
                    htmlPrint += @"<li class='liFlterUnCheck' data-id='" + ID + "' data-name = '" + Value + "' > " +
                                    Value + "</li>";
                }
                //ulDivision.InnerHtml = htmlPrint;
            }
            return htmlPrint;

        }

        #endregion

        #region  bind Employee
        [WebMethod]
        public static string BindEmployee(string DesignationID)
        {
            RSForecastReportDataAccess objSummary = new RSForecastReportDataAccess();
            DataSet ds = objSummary.FillEmployee(DesignationID.TrimEnd(','));
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {
                //status dropdown

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["UserID"].ToString();
                    string Value = ds.Tables[0].Rows[i]["Name"].ToString();
                    htmlPrint += @"<li class='liFlterUnCheck' data-id='" + ID + "' data-name = '" + Value + "' > " +
                                    Value + "</li>";
                }
                //ulDivision.InnerHtml = htmlPrint;
            }
            return htmlPrint;

        }

        #endregion

        #region  bind Users
        [WebMethod]
        public static string BindUsers(string EmployeeID)
        {
            RSForecastReportDataAccess objSummary = new RSForecastReportDataAccess();
            DataSet ds = objSummary.FillUser(EmployeeID.TrimEnd(','));
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {
                //status dropdown

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["UserID"].ToString();
                    string Value = ds.Tables[0].Rows[i]["UserName"].ToString();
                    htmlPrint += @"<li class='liFlterUnCheck' data-id='" + ID + "' data-name = '" + Value + "' > " +
                                    Value + "</li>";
                }
                //ulDivision.InnerHtml = htmlPrint;
            }
            return htmlPrint;

        }

        #endregion

        #region search  
        [WebMethod]
        public static string FilterValuesforNational(string ProductDivison, string ProductDescription,
           string region, string State, string Location, string Dealers, string Designation,
           string Designation1, string Employee, string Employee1, string UserName, string Target, string FromMonth, string ToMonth)
        {
            SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());


            string GetFromYear = "";
            string GetFromYear1 = "";
            string GetToYear = "";
            string GetToYear1 = "";
            string GetFromMonth = "";
            string GetToMonth = "";
            string GetFromMonth1 = "";
            string GetToMonth1 = "";
            int counter = 0;
            string str = "";
            string wheretext = ""; string output = "";
            string GroupText = "";
            string selecttext = "";
            string SumMonth = "";
            if (!String.IsNullOrEmpty(Target))
            {
                GetFromYear = @"select FromYearID from NationalTargetHeader where id= " + Target;
                if (GetFromYear != "")
                {
                    DataSet ds1 = new DataSet();
                    SqlCommand cmd = new SqlCommand(GetFromYear, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds1);
                    if (ds1.Tables != null && ds1.Tables[0].Rows.Count > 0)
                    {
                        DataTable table;
                        table = ds1.Tables[0];
                        GetFromYear1 = ds1.Tables[0].Rows[0]["FromYearID"].ToString();

                    }
                }

                GetToYear = @"select ToYearID from NationalTargetHeader where id= " + Target;
                if (GetToYear != "")
                {
                    DataSet ds2 = new DataSet();
                    SqlCommand cmd = new SqlCommand(GetToYear, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds2);
                    if (ds2.Tables != null && ds2.Tables[0].Rows.Count > 0)
                    {
                        DataTable table1;
                        table1 = ds2.Tables[0];
                        GetToYear1 = ds2.Tables[0].Rows[0]["ToYearID"].ToString();

                    }
                }

                GetFromMonth = @"Declare @P1Year int
                                Declare @FromYearID int= " + GetFromYear1 + @"
                                Declare @FromYearFirstDayOfMonthID int = " + FromMonth + @"
                                Set @P1Year =  (select ((select Year from YearMaster where YearID=@FromYearID)-1)) 
                                print @P1Year




                                Declare @FDateOfMonth varchar(50)= Null
                                set @FDateOfMonth=(select Convert(varchar,DATEADD(month,@FromYearFirstDayOfMonthID-1,DATEADD(year,@P1Year-1900,0)),106) )
                                print @FDateOfMonth

                                Declare @LDateOfMonth varchar(50)= Null
                                set @LDateOfMonth=(select Convert(varchar,DATEADD(day,-1,DATEADD(month,@FromYearFirstDayOfMonthID,DATEADD(year,@P1Year-1900,0))),106) )
                                print @LDateOfMonth
                                select @FDateOfMonth as frommonth";
                if (GetFromMonth != "")
                {
                    DataSet ds2 = new DataSet();
                    SqlCommand cmd = new SqlCommand(GetFromMonth, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds2);
                    if (ds2.Tables != null && ds2.Tables[0].Rows.Count > 0)
                    {
                        DataTable table3;
                        table3 = ds2.Tables[0];
                        GetFromMonth1 = ds2.Tables[0].Rows[0]["frommonth"].ToString();

                    }
                }

                GetToMonth = @"Declare @P1Year int
                                Declare @FromYearID int= " + GetToYear1 + @"
                                Declare @FromYearFirstDayOfMonthID int = " + ToMonth + @"
                                Set @P1Year =  (select ((select Year from YearMaster where YearID=@FromYearID)-1)) 
                                print @P1Year




                                Declare @FDateOfMonth varchar(50)= Null
                                set @FDateOfMonth=(select Convert(varchar,DATEADD(month,@FromYearFirstDayOfMonthID-1,DATEADD(year,@P1Year-1900,0)),106) )
                                print @FDateOfMonth

                                Declare @LDateOfMonth varchar(50)= Null
                                set @LDateOfMonth=(select Convert(varchar,DATEADD(day,-1,DATEADD(month,@FromYearFirstDayOfMonthID,DATEADD(year,@P1Year-1900,0))),106) )
                                print @LDateOfMonth
                                select @LDateOfMonth as toyear";
                if (GetToMonth != "")
                {
                    DataSet ds2 = new DataSet();
                    SqlCommand cmd = new SqlCommand(GetToMonth, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds2);
                    if (ds2.Tables != null && ds2.Tables[0].Rows.Count > 0)
                    {
                        DataTable table4;
                        table4 = ds2.Tables[0];
                        GetToMonth1 = ds2.Tables[0].Rows[0]["toyear"].ToString();

                    }
                }

            }

            if (!String.IsNullOrEmpty(FromMonth) && !String.IsNullOrEmpty(ToMonth))
            {
                if (!String.IsNullOrEmpty(GetFromMonth1) && !String.IsNullOrEmpty(GetToMonth1))
                {
                    if (wheretext != "")
                    {
                        wheretext = @" where InvoiceDetailMaster.WhenEntered between '" + GetFromMonth1 + "' and' " + GetToMonth1 + "'";
                    }
                    else
                    {
                        wheretext += @" and InvoiceDetailMaster.WhenEntered between '" + GetFromMonth1 + "' and' " + GetToMonth1 + "'";
                    }
                }

                if (FromMonth == "1")
                {
                    selecttext += @" ,t.[Jan Qty] ";
                    GroupText += @" ,t.[Jan Qty] ";
                    SumMonth += @",sum([01T]) as [Jan Qty]";
                }
                if (FromMonth == "2")
                {
                    selecttext += @" ,t.[Feb Qty] ";
                    GroupText += @" ,t.[Feb Qty] ";
                    SumMonth += @",sum([02T]) as [Feb Qty]";
                }
                if (FromMonth == "3")
                {
                    selecttext += @" ,t.[Mar Qty] ";
                    GroupText += @" ,t.[Mar Qty] ";
                    SumMonth += @",sum([03T]) as [Mar Qty]";
                }
                if (FromMonth == "4")
                {
                    selecttext += @" ,t.[Apr Qty] ";
                    GroupText += @" ,t.[Apr Qty] ";
                    SumMonth += @",sum([04T]) as [Apr Qty]";

                }
                if (FromMonth == "5")
                {
                    selecttext += @" ,t.[May Qty] ";
                    GroupText += @" ,t.[May Qty] ";
                    SumMonth += @",sum([05T]) as [May Qty]";

                }
                if (FromMonth == "6")
                {
                    selecttext += @" ,t.[Jun Qty] ";
                    GroupText += @" ,t.[Jun Qty] ";
                    SumMonth += @",sum([06T]) as [Jun Qty]";

                }
                if (FromMonth == "7")
                {
                    selecttext += @" ,t.[Jul Qty] ";
                    GroupText += @" ,t.[Jul Qty] ";
                    SumMonth += @",sum([07T]) as [Jul Qty]";

                }
                if (FromMonth == "8")
                {
                    selecttext += @" ,t.[Aug Qty] ";
                    GroupText += @" ,t.[Aug Qty] ";
                    SumMonth += @",sum([08T]) as [Aug Qty]";

                }
                if (FromMonth == "9")
                {
                    selecttext += @" ,t.[Sep Qty] ";
                    GroupText += @" ,t.[Sep Qty] ";
                    SumMonth += @",sum([09T]) as [Sep Qty]";

                }
                if (FromMonth == "10")
                {
                    selecttext += @" ,t.[Oct Qty] ";
                    GroupText += @" ,t.[Oct Qty] ";
                    SumMonth += @",sum([010T]) as [Oct Qty]";

                }
                if (FromMonth == "11")
                {
                    selecttext += @" ,t.[Nov Qty] ";
                    GroupText += @" ,t.[Nov Qty] ";
                    SumMonth += @",sum([011T]) as [Nov Qty]";

                }
                if (FromMonth == "12")
                {
                    selecttext += @" ,t.[Dec Qty] ";
                    GroupText += @" ,t.[Dec Qty] ";
                    SumMonth += @",sum([012T]) as [Dec Qty]";

                }
            }





            {

                str = @"Select 
                        T.ItemID,
                        t.Description,t.InvoiceQty
                        " + selecttext + @"
                        FROM(
                        select ItemMaster.ItemID, ItemMaster.Description, sum(InvoiceDetailMaster.InvoiceQty) as InvoiceQty
                       " + SumMonth + @"
                        from ItemMaster
                        left join InvoiceDetailMaster on InvoiceDetailMaster.ItemID = ItemMaster.ItemNo
                        left
                        join DistributorMonthlyBreakup on DistributorMonthlyBreakup.ProductID = ItemMaster.ItemID
                        left
                        join DistributorTargetHeader on DistributorMonthlyBreakup.DTHeaderID = DistributorTargetHeader.ID
                        left
                        join Division dv on dv.ID = ItemMaster.DivisionID
                        left
                        join DealerMaster dm on dm.DealerID = DistributorMonthlyBreakup.DistributorID
                        left
                        join UserMaster umasm on dm.ASM = umasm.UserID
                        left
                        join UserMaster umse_sse on dm.SE_OR_SSE = umse_sse.UserID
                        left
                        join StateMaster on dm.RegionStateID = StateMaster.Region_Code
                        left
                        join RegionStateMaster on RegionStateMaster.StateID = StateMaster.Region_Code
                        left
                        join CityMaster on dm.DealerCity = CityMaster.CityCode and dm.RegionStateID = CityMaster.RegionCode
                        " + wheretext + @"
                        group by ItemMaster.ItemID,ItemMaster.Description
                        Union all
                        select  ItemMaster.ItemID,ItemMaster.Description,sum(InvoiceDetailMaster.InvoiceQty) as InvoiceQty
                        " + SumMonth + @"
                        from ItemMaster
                        left join InvoiceDetailMaster on InvoiceDetailMaster.ItemID = ItemMaster.ItemNo
                        left
                        join DistributorMonthlyBreakup on DistributorMonthlyBreakup.ProductID = ItemMaster.ItemID
                        left
                        join DistributorTargetHeader on DistributorMonthlyBreakup.DTHeaderID = DistributorTargetHeader.ID
                        left
                        join Division dv on dv.ID = ItemMaster.DivisionID
                        left
                        join DealerMaster dm on dm.DealerID = DistributorMonthlyBreakup.DistributorID
                        left
                        join UserMaster umasm on dm.ASM = umasm.UserID
                        left
                        join UserMaster umse_sse on dm.SE_OR_SSE = umse_sse.UserID
                        left
                        join StateMaster on dm.RegionStateID = StateMaster.Region_Code
                        left
                        join RegionStateMaster on RegionStateMaster.StateID = StateMaster.Region_Code
                        left
                        join CityMaster on dm.DealerCity = CityMaster.CityCode and dm.RegionStateID = CityMaster.RegionCode
                         " + wheretext + @"
                        group by ItemMaster.ItemID,ItemMaster.Description
                        )T
                        group by
                        T.ItemID,
                        t.Description,t.InvoiceQty
                         " + GroupText;



            }




            if (counter == 0)
            {
                //if (wheretextperiod2 == "")
                {

                    DataSet ds = new DataSet();
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        DataTable table;
                        table = ds.Tables[0];

                        object sumObject;
                        decimal a;
                        sumObject = table.Compute("Sum(InvoiceQty)", "");
                        a = Convert.ToDecimal(sumObject);

                        //object sumObject1;
                        //decimal a1;
                        //sumObject1 = table.Compute("Sum(Quantity)", "");
                        //a1 = Convert.ToDecimal(sumObject1);



                        output = a.ToString("#,##0.##");

                    }
                }



            }
            return str;
        }

        #endregion

        #region View  
        [WebMethod]
        public static string BindGridview(string ProductDivison, string ProductDescription,
            string region, string State, string Location, string Dealers, string Designation, string Designation1, string Employee, string Employee1, string UserName, string GridType
            , string chkRegion, string chkASM, string chkSE_SSE, string chkstate, string chklocation, string chkDistributorName, string chkproductDivion, string chkmaterialdescription,
            string Forecast, string FromMonth, string ToMonth, string FromYear, string ToYear)
        {
            string wheretext = "";
            string whereDate = "";
            string Query = "";
            string selecttext = "";
            string GroupText = "";
            string groupinnertext = "";
            int count = 0;
            string html = "";
            string Subquerytext = "";
            string DiffMonths = "";
            string selectQuery2 = "";
            SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());


            string GetFromYear = "";
            string GetFromYear1 = "";
            string GetToYear = "";
            string GetToYear1 = "";
            string GetFromMonth = "";
            string GetToMonth = "";
            string GetFromMonth1 = "";
            string GetToMonth1 = "";
            int counter = 0;
            string str = "";
            string output = "";
            int imonth = 0;



            string SumMonth = "";
            if (!String.IsNullOrEmpty(Forecast))
            {
                GetFromYear = @"select FromYear from ForeCastTemplate where id= " + Forecast;
                if (GetFromYear != "")
                {
                    DataSet ds1 = new DataSet();
                    SqlCommand cmd = new SqlCommand(GetFromYear, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds1);
                    if (ds1.Tables != null && ds1.Tables[0].Rows.Count > 0)
                    {
                        DataTable table5;
                        table5 = ds1.Tables[0];
                        GetFromYear1 = ds1.Tables[0].Rows[0]["FromYear"].ToString();

                    }
                }

                GetToYear = @"select ToYear from ForeCastTemplate where id= " + Forecast;
                if (GetToYear != "")
                {
                    DataSet ds2 = new DataSet();
                    SqlCommand cmd = new SqlCommand(GetToYear, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds2);
                    if (ds2.Tables != null && ds2.Tables[0].Rows.Count > 0)
                    {
                        DataTable table1;
                        table1 = ds2.Tables[0];
                        GetToYear1 = ds2.Tables[0].Rows[0]["ToYear"].ToString();

                    }
                }

                GetFromMonth = @"Declare @P1Year int
                                Declare @FromYearID int= " + GetFromYear1 + @"
                                Declare @FromYearFirstDayOfMonthID int = " + FromMonth + @"
                                Set @P1Year =  (select ((select Year from YearMaster where YearID=@FromYearID))) 
                                print @P1Year
                                Declare @FDateOfMonth varchar(50)= Null
                                set @FDateOfMonth=(select Convert(varchar,DATEADD(month,@FromYearFirstDayOfMonthID-1,DATEADD(year,@P1Year-1900,0)),106) )
                                print @FDateOfMonth
                                Declare @LDateOfMonth varchar(50)= Null
                                set @LDateOfMonth=(select Convert(varchar,DATEADD(day,-1,DATEADD(month,@FromYearFirstDayOfMonthID,DATEADD(year,@P1Year-1900,0))),106) )
                                print @LDateOfMonth
                                select @FDateOfMonth as frommonth";
                if (GetFromMonth != "")
                {
                    DataSet ds2 = new DataSet();
                    SqlCommand cmd = new SqlCommand(GetFromMonth, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds2);
                    if (ds2.Tables != null && ds2.Tables[0].Rows.Count > 0)
                    {
                        DataTable table3;
                        table3 = ds2.Tables[0];
                        GetFromMonth1 = ds2.Tables[0].Rows[0]["frommonth"].ToString();

                    }
                }

                GetToMonth = @"Declare @P1Year int
                                Declare @FromYearID int= " + GetToYear1 + @"
                                Declare @FromYearFirstDayOfMonthID int = " + ToMonth + @"
                                Set @P1Year =  (select ((select Year from YearMaster where YearID=@FromYearID))) 
                                print @P1Year
                                Declare @FDateOfMonth varchar(50)= Null
                                set @FDateOfMonth=(select Convert(varchar,DATEADD(month,@FromYearFirstDayOfMonthID-1,DATEADD(year,@P1Year-1900,0)),106) )
                                print @FDateOfMonth
                                Declare @LDateOfMonth varchar(50)= Null
                                set @LDateOfMonth=(select Convert(varchar,DATEADD(day,-1,DATEADD(month,@FromYearFirstDayOfMonthID,DATEADD(year,@P1Year-1900,0))),106) )
                                print @LDateOfMonth
                                select @LDateOfMonth as toyear";
                if (GetToMonth != "")
                {
                    DataSet ds2 = new DataSet();
                    SqlCommand cmd = new SqlCommand(GetToMonth, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds2);
                    if (ds2.Tables != null && ds2.Tables[0].Rows.Count > 0)
                    {
                        DataTable table4;
                        table4 = ds2.Tables[0];
                        GetToMonth1 = ds2.Tables[0].Rows[0]["toyear"].ToString();

                    }
                }

            }



            if (chkRegion == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,t.[Region Name] ";
                }
                else
                {
                    selecttext += " t.[Region Name] ";
                }

                SumMonth += " ,RegionMaster.RegionName as [Region Name] ";
                if (groupinnertext != "")
                {
                    groupinnertext += " ,RegionMaster.RegionName ";
                }
                else
                {
                    groupinnertext += " RegionMaster.RegionName ";
                }
                //---------------------------------------------------------------
                if (GroupText != "")
                {
                    GroupText += " , t.[Region Name] ";
                }
                else
                {
                    GroupText += " t.[Region Name] ";
                }



            }
            if (!String.IsNullOrEmpty(region))
            {
                if (wheretext != "")
                {
                    wheretext += " and RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext += " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                }
            }

            if (chkASM == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,t.[User Name] ";
                }
                else
                {
                    selecttext += " t.[User Name] ";
                }

                SumMonth += " ,umasm.name as [User Name]  ";
                if (groupinnertext != "")
                {
                    groupinnertext += " ,umasm.name  ";
                }
                else
                {
                    groupinnertext += " umasm.name  ";
                }

                //-------
                if (GroupText != "")
                {
                    GroupText += " , t.[User Name] ";
                }
                else
                {
                    GroupText += " t.[User Name] ";
                }


            }
            if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
            {
                if (!String.IsNullOrEmpty(Dealers))
                {
                    if (wheretext != "")
                    {
                        wheretext += " and dm.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretext += " where dm.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and dm.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretext += " where dm.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                    }
                }

            }

            else
            {
                if (!String.IsNullOrEmpty(Dealers))
                {
                    if (wheretext != "")
                    {
                        wheretext += " and dm.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretext += " where dm.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                    }
                }
            }



            if (!String.IsNullOrEmpty(Designation))
            {
                if (!String.IsNullOrEmpty(Employee))
                {
                    if (wheretext != "")
                    {
                        wheretext += "  and (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                    }
                    else
                    {
                        wheretext += " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                    }
                }


                if (!String.IsNullOrEmpty(UserName))
                {
                    if (wheretext != "")
                    {
                        wheretext += "  and (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                    }
                    else
                    {
                        wheretext += " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                    }
                }


            }
            if (chkSE_SSE == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,t.[User Name1] ";
                }
                else
                {
                    selecttext += " t.[User Name1] ";
                }

                SumMonth += " ,umse_sse.name as [User Name1]  ";
                if (groupinnertext != "")
                {
                    groupinnertext += " ,umse_sse.name  ";
                }
                else
                {
                    groupinnertext += " umse_sse.name  ";
                }
                //---------
                if (GroupText != "")
                {
                    GroupText += " , t.[User Name1] ";
                }
                else
                {
                    GroupText += "  t.[User Name1] ";
                }


            }
            if (chkstate == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,t.[State Name]  ";
                }
                else
                {
                    selecttext += " t.[State Name]  ";
                }

                SumMonth += " ,StateMaster.State as [State Name]  ";
                if (groupinnertext != "")
                {
                    groupinnertext += " ,StateMaster.State  ";
                }
                else
                {
                    groupinnertext += " StateMaster.State ";
                }
                //----
                if (GroupText != "")
                {
                    GroupText += " , t.[State Name] ";
                }
                else
                {
                    GroupText += "  t.[State Name] ";
                }

            }
            if (!String.IsNullOrEmpty(State))
            {
                if (wheretext != "")
                {
                    wheretext += " and StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                }
            }
            if (chklocation == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,t.[Location] ";
                }
                else
                {
                    selecttext += " t.[Location] ";
                }

                SumMonth += " ,CityMaster.Name as [Location]  ";
                if (groupinnertext != "")
                {
                    groupinnertext += " ,CityMaster.Name ";
                }
                else
                {
                    groupinnertext += " CityMaster.Name ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,t.[Location] ";
                }
                else
                {
                    GroupText += " t.[Location] ";
                }

            }
            if (!String.IsNullOrEmpty(Location))
            {
                if (wheretext != "")
                {
                    wheretext += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where CityMaster.CityCode='" + Location.TrimEnd(',') + ") ";
                }
            }

            if (chkDistributorName == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,t.[Dealer Name] ";
                }
                else
                {
                    selecttext += " t.[Dealer Name] ";
                }

                SumMonth += " ,dm.DealerName as [Dealer Name]  ";
                if (groupinnertext != "")
                {
                    groupinnertext += " ,dm.DealerName";
                }
                else
                {
                    groupinnertext += " dm.DealerName ";
                }



                if (GroupText != "")
                {
                    GroupText += " ,t.[Dealer Name] ";
                }
                else
                {
                    GroupText += " t.[Dealer Name] ";
                }

            }


            if (chkproductDivion == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,T.[Division]  ";
                }
                else
                {
                    selecttext += " T.[Division]  ";
                }

                SumMonth += " ,Division.Description as [Division]   ";
                if (groupinnertext != "")
                {
                    groupinnertext += " ,Division.Description  ";
                }
                else
                {
                    groupinnertext += " Division.Description  ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,T.[Division]  ";
                }
                else
                {
                    GroupText += " T.[Division]  ";
                }

            }
            if (!String.IsNullOrEmpty(ProductDivison))
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.Division in (" + ProductDivison.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext += " where ItemMaster.Division in (" + ProductDivison.TrimEnd(',') + ") ";
                }
            }

            if (chkmaterialdescription == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,t.[Description]   ";
                }
                else
                {
                    selecttext += " t.[Description]   ";
                }

                SumMonth += " ,ItemMaster.Description as [Description]    ";
                if (groupinnertext != "")
                {
                    groupinnertext += " ,ItemMaster.Description  ";
                }
                else
                {
                    groupinnertext += " ItemMaster.Description ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,t.[Description]   ";
                }
                else
                {
                    GroupText += " t.[Description]   ";
                }

            }
            if (!String.IsNullOrEmpty(ProductDescription))
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext += " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                }
            }


            if (!String.IsNullOrEmpty(FromMonth) && !String.IsNullOrEmpty(ToMonth))
            {
                if (!String.IsNullOrEmpty(GetFromMonth1) && !String.IsNullOrEmpty(GetToMonth1))
                {
                    if (whereDate != "")
                    {
                        whereDate += @" and InvoiceDetailMaster.WhenEntered between '" + GetFromMonth1 + "' and' " + GetToMonth1 + "'";
                    }
                    else
                    {
                        whereDate += @" where InvoiceDetailMaster.WhenEntered between '" + GetFromMonth1 + "' and' " + GetToMonth1 + "'";
                    }
                }
                DiffMonths = (Convert.ToInt32(ToMonth) - Convert.ToInt32(FromMonth)).ToString();

                if (!String.IsNullOrEmpty(FromYear) && !String.IsNullOrEmpty(ToYear))
                {
                    if (FromYear == GetFromYear1 && ToYear == GetToYear1)
                    {
                        if ((Convert.ToInt32(FromYear)) < (Convert.ToInt32(ToYear)))
                        {

                            for (imonth = Convert.ToInt32(FromMonth); imonth <= 12; imonth++)
                            {
                                if (imonth == 1)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jan Qty]),'IND'))  as [Jan Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jan Value]),'IND')) as [Jan Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jan Qty]),'IND'))  as [Jan Qty] ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jan Value]),'IND')) as [Jan Value] ";
                                    }

                                    //GroupText += @" ,t.[Jan Qty] ";
                                    SumMonth += @",sum([01T]) as [Jan Qty]";
                                    //GroupText += @" ,t.[Jan Value] ";
                                    SumMonth += @",sum([01R]) as [Jan Value]";
                                }
                                if (imonth == 2)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Feb Qty]),'IND')) as [Feb Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Feb Value]),'IND')) as [Feb Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Feb Qty]),'IND')) as [Feb Qty] ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Feb Value]),'IND')) as [Feb Value] ";
                                    }

                                    //GroupText += @" ,t.[Feb Qty] ";
                                    SumMonth += @",sum([02T]) as [Feb Qty]";
                                    //GroupText += @" ,t.[Feb Value] ";
                                    SumMonth += @",sum([02R]) as [Feb Value]";
                                }
                                if (imonth == 3)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Mar Qty]),'IND')) as [Mar Qty]";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Mar Value]),'IND')) as [Mar Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Mar Qty]),'IND')) as [Mar Qty]";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Mar Value]),'IND')) as [Mar Value]  ";
                                    }

                                    //GroupText += @" ,t.[Mar Qty] ";
                                    SumMonth += @",sum([03T]) as [Mar Qty]";
                                    //GroupText += @" ,t.[Mar Value] ";
                                    SumMonth += @",sum([03R]) as [Mar Value]";
                                }
                                if (imonth == 4)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Apr Qty]),'IND')) as [Apr Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Apr Value]),'IND')) as [Apr Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Apr Qty]),'IND')) as [Apr Qty] ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Apr Value]),'IND')) as [Apr Value]";
                                    }

                                    //GroupText += @" ,t.[Apr Qty] ";
                                    SumMonth += @",sum([04T]) as [Apr Qty]";
                                    //GroupText += @" ,t.[Apr Value] ";
                                    SumMonth += @",sum([04R]) as [Apr Value]";

                                }
                                if (imonth == 5)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[May Qty]),'IND'))  as [May Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[May Value]),'IND')) as [May Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[May Qty]),'IND'))  as [May Qty]";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[May Value]),'IND')) as [May Value] ";
                                    }

                                    //GroupText += @" ,t.[May Qty] ";
                                    SumMonth += @",sum([05T]) as [May Qty]";
                                    //GroupText += @" ,t.[May Value] ";
                                    SumMonth += @",sum([05R]) as [May Value]";

                                }
                                if (imonth == 6)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jun Qty]),'IND')) as [Jun Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jun Value]),'IND')) as [Jun Value]  ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jun Qty]),'IND')) as [Jun Qty] ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jun Value]),'IND')) as [Jun Value] ";
                                    }

                                    //GroupText += @" ,t.[Jun Qty] ";
                                    SumMonth += @",sum([06T]) as [Jun Qty]";
                                    //GroupText += @" ,t.[Jun Value] ";
                                    SumMonth += @",sum([06R]) as [Jun Value]";

                                }
                                if (imonth == 7)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jul Qty]),'IND')) as [Jul Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jul Value]),'IND')) as [Jul Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jul Qty]),'IND')) as [Jul Qty]  ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jul Value]),'IND')) as [Jul Value] ";
                                    }

                                    //GroupText += @" ,t.[Jul Qty] ";
                                    SumMonth += @",sum([07T]) as [Jul Qty]";

                                    //GroupText += @" ,t.[Jul Value] ";
                                    SumMonth += @",sum([07R]) as [Jul Value]";

                                }
                                if (imonth == 8)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Aug Qty]),'IND')) as [Aug Qty]  ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Aug Value]),'IND')) as[Aug Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Aug Qty]),'IND')) as [Aug Qty] ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Aug Value]),'IND')) as[Aug Value]";
                                    }

                                    //GroupText += @" ,t.[Aug Qty] ";
                                    SumMonth += @",sum([08T]) as [Aug Qty]";
                                    //GroupText += @" ,t.[Aug Value] ";
                                    SumMonth += @",sum([08R]) as [Aug Value]";

                                }
                                if (imonth == 9)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Sep Qty]),'IND')) as [Sep Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Sep Value]),'IND')) as [Sep Value]  ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Sep Qty]),'IND')) as [Sep Qty]  ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Sep Value]),'IND')) as [Sep Value]";
                                    }

                                    //GroupText += @" ,t.[Sep Qty] ";
                                    SumMonth += @",sum([09T]) as [Sep Qty]";
                                    //GroupText += @" ,t.[Sep Value] ";
                                    SumMonth += @",sum([09R]) as [Sep Value]";

                                }
                                if (imonth == 10)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Oct Qty]),'IND')) as [Oct Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Oct Value]),'IND')) as [Oct Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Oct Qty]),'IND')) as [Oct Qty]  ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Oct Value]),'IND')) as [Oct Value] ";
                                    }

                                    //GroupText += @" ,t.[Oct Qty] ";
                                    SumMonth += @",sum([010T])  as [Oct Qty]";

                                    //GroupText += @" ,t.[Oct Value] ";
                                    SumMonth += @",sum([010R]) as [Oct Value]";

                                }
                                if (imonth == 11)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Nov Qty]),'IND')) as [Nov Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Nov Value]),'IND')) as [Nov Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Nov Qty]),'IND')) as [Nov Qty] ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Nov Value]),'IND')) as [Nov Value] ";
                                    }

                                    //GroupText += @" ,t.[Nov Qty] ";
                                    SumMonth += @",sum([011T])  as [Nov Qty]";
                                    //GroupText += @" ,t.[Nov Value] ";
                                    SumMonth += @",sum([011R])  as [Nov Value]";

                                }
                                if (imonth == 12)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Dec Qty]),'IND')) as [Dec Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Dec Value]),'IND')) as [Dec Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Dec Qty]),'IND')) as [Dec Qty] ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Dec Value]),'IND')) as [Dec Value] ";
                                    }

                                    //GroupText += @" ,t.[Dec Qty] ";
                                    SumMonth += @",sum([012T]) as [Dec Qty]";
                                    //GroupText += @" ,t.[Dec Value] ";
                                    SumMonth += @",sum([012R]) as [Dec Value]";

                                }
                            }


                            for (imonth = 1; imonth <= Convert.ToInt32(ToMonth); imonth++)
                            {

                                if (imonth == 1)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jan Qty]),'IND'))  as [Jan Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jan Value]),'IND')) as [Jan Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jan Qty]),'IND'))  as [Jan Qty] ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jan Value]),'IND')) as [Jan Value] ";
                                    }

                                    //GroupText += @" ,t.[Jan Qty] ";
                                    SumMonth += @",sum([01T]) as [Jan Qty]";
                                    //GroupText += @" ,t.[Jan Value] ";
                                    SumMonth += @",sum([01R]) as [Jan Value]";
                                }
                                if (imonth == 2)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Feb Qty]),'IND')) as [Feb Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Feb Value]),'IND')) as [Feb Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Feb Qty]),'IND')) as [Feb Qty] ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Feb Value]),'IND')) as [Feb Value] ";
                                    }

                                    //GroupText += @" ,t.[Feb Qty] ";
                                    SumMonth += @",sum([02T]) as [Feb Qty]";
                                    //GroupText += @" ,t.[Feb Value] ";
                                    SumMonth += @",sum([02R]) as [Feb Value]";
                                }
                                if (imonth == 3)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Mar Qty]),'IND')) as [Mar Qty]";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Mar Value]),'IND')) as [Mar Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Mar Qty]),'IND')) as [Mar Qty]";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Mar Value]),'IND')) as [Mar Value]  ";
                                    }

                                    //GroupText += @" ,t.[Mar Qty] ";
                                    SumMonth += @",sum([03T]) as [Mar Qty]";
                                    //GroupText += @" ,t.[Mar Value] ";
                                    SumMonth += @",sum([03R]) as [Mar Value]";
                                }
                                if (imonth == 4)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Apr Qty]),'IND')) as [Apr Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Apr Value]),'IND')) as [Apr Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Apr Qty]),'IND')) as [Apr Qty] ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Apr Value]),'IND')) as [Apr Value]";
                                    }

                                    //GroupText += @" ,t.[Apr Qty] ";
                                    SumMonth += @",sum([04T]) as [Apr Qty]";
                                    //GroupText += @" ,t.[Apr Value] ";
                                    SumMonth += @",sum([04R]) as [Apr Value]";

                                }
                                if (imonth == 5)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[May Qty]),'IND'))  as [May Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[May Value]),'IND')) as [May Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[May Qty]),'IND'))  as [May Qty]";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[May Value]),'IND')) as [May Value] ";
                                    }

                                    //GroupText += @" ,t.[May Qty] ";
                                    SumMonth += @",sum([05T]) as [May Qty]";
                                    //GroupText += @" ,t.[May Value] ";
                                    SumMonth += @",sum([05R]) as [May Value]";

                                }
                                if (imonth == 6)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jun Qty]),'IND')) as [Jun Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jun Value]),'IND')) as [Jun Value]  ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jun Qty]),'IND')) as [Jun Qty] ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jun Value]),'IND')) as [Jun Value] ";
                                    }

                                    //GroupText += @" ,t.[Jun Qty] ";
                                    SumMonth += @",sum([06T]) as [Jun Qty]";
                                    //GroupText += @" ,t.[Jun Value] ";
                                    SumMonth += @",sum([06R]) as [Jun Value]";

                                }
                                if (imonth == 7)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jul Qty]),'IND')) as [Jul Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jul Value]),'IND')) as [Jul Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jul Qty]),'IND')) as [Jul Qty]  ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jul Value]),'IND')) as [Jul Value] ";
                                    }

                                    //GroupText += @" ,t.[Jul Qty] ";
                                    SumMonth += @",sum([07T]) as [Jul Qty]";

                                    //GroupText += @" ,t.[Jul Value] ";
                                    SumMonth += @",sum([07R]) as [Jul Value]";

                                }
                                if (imonth == 8)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Aug Qty]),'IND')) as [Aug Qty]  ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Aug Value]),'IND')) as[Aug Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Aug Qty]),'IND')) as [Aug Qty] ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Aug Value]),'IND')) as[Aug Value]";
                                    }

                                    //GroupText += @" ,t.[Aug Qty] ";
                                    SumMonth += @",sum([08T]) as [Aug Qty]";
                                    //GroupText += @" ,t.[Aug Value] ";
                                    SumMonth += @",sum([08R]) as [Aug Value]";

                                }
                                if (imonth == 9)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Sep Qty]),'IND')) as [Sep Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Sep Value]),'IND')) as [Sep Value]  ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Sep Qty]),'IND')) as [Sep Qty]  ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Sep Value]),'IND')) as [Sep Value]";
                                    }

                                    //GroupText += @" ,t.[Sep Qty] ";
                                    SumMonth += @",sum([09T]) as [Sep Qty]";
                                    //GroupText += @" ,t.[Sep Value] ";
                                    SumMonth += @",sum([09R]) as [Sep Value]";

                                }
                                if (imonth == 10)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Oct Qty]),'IND')) as [Oct Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Oct Value]),'IND')) as [Oct Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Oct Qty]),'IND')) as [Oct Qty]  ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Oct Value]),'IND')) as [Oct Value] ";
                                    }

                                    //GroupText += @" ,t.[Oct Qty] ";
                                    SumMonth += @",sum([010T])  as [Oct Qty]";

                                    //GroupText += @" ,t.[Oct Value] ";
                                    SumMonth += @",sum([010R]) as [Oct Value]";

                                }
                                if (imonth == 11)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Nov Qty]),'IND')) as [Nov Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Nov Value]),'IND')) as [Nov Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Nov Qty]),'IND')) as [Nov Qty] ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Nov Value]),'IND')) as [Nov Value] ";
                                    }

                                    //GroupText += @" ,t.[Nov Qty] ";
                                    SumMonth += @",sum([011T])  as [Nov Qty]";
                                    //GroupText += @" ,t.[Nov Value] ";
                                    SumMonth += @",sum([011R])  as [Nov Value]";

                                }
                                if (imonth == 12)
                                {
                                    if (selecttext != "")
                                    {
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Dec Qty]),'IND')) as [Dec Qty] ";
                                        selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Dec Value]),'IND')) as [Dec Value] ";
                                    }
                                    else
                                    {
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Dec Qty]),'IND')) as [Dec Qty] ";
                                        selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Dec Value]),'IND')) as [Dec Value] ";
                                    }

                                    //GroupText += @" ,t.[Dec Qty] ";
                                    SumMonth += @",sum([012T]) as [Dec Qty]";
                                    //GroupText += @" ,t.[Dec Value] ";
                                    SumMonth += @",sum([012R]) as [Dec Value]";

                                }
                            }
                        }


                    }

                    else
                    {
                        if (!String.IsNullOrEmpty(FromYear) && !String.IsNullOrEmpty(ToYear))
                        {
                            if (FromYear == ToYear)
                            {
                                if (Convert.ToInt32(FromMonth) >= 4 || (Convert.ToInt32(FromMonth) <= 3 && Convert.ToInt32(ToMonth) <= 3))
                                {
                                    for (imonth = Convert.ToInt32(FromMonth); imonth <= Convert.ToInt32(ToMonth); imonth++)
                                    {


                                        if (imonth == 1)
                                        {
                                            if (selecttext != "")
                                            {
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jan Qty]),'IND'))  as [Jan Qty] ";
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jan Value]),'IND')) as [Jan Value] ";
                                            }
                                            else
                                            {
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jan Qty]),'IND'))  as [Jan Qty] ";
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jan Value]),'IND')) as [Jan Value] ";
                                            }

                                            //GroupText += @" ,t.[Jan Qty] ";
                                            SumMonth += @",sum([01T]) as [Jan Qty]";
                                            //GroupText += @" ,t.[Jan Value] ";
                                            SumMonth += @",sum([01R]) as [Jan Value]";
                                        }
                                        if (imonth == 2)
                                        {
                                            if (selecttext != "")
                                            {
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Feb Qty]),'IND')) as [Feb Qty] ";
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Feb Value]),'IND')) as [Feb Value] ";
                                            }
                                            else
                                            {
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Feb Qty]),'IND')) as [Feb Qty] ";
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Feb Value]),'IND')) as [Feb Value] ";
                                            }

                                            //GroupText += @" ,t.[Feb Qty] ";
                                            SumMonth += @",sum([02T]) as [Feb Qty]";
                                            //GroupText += @" ,t.[Feb Value] ";
                                            SumMonth += @",sum([02R]) as [Feb Value]";
                                        }
                                        if (imonth == 3)
                                        {
                                            if (selecttext != "")
                                            {
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Mar Qty]),'IND')) as [Mar Qty]";
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Mar Value]),'IND')) as [Mar Value] ";
                                            }
                                            else
                                            {
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Mar Qty]),'IND')) as [Mar Qty]";
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Mar Value]),'IND')) as [Mar Value]  ";
                                            }

                                            //GroupText += @" ,t.[Mar Qty] ";
                                            SumMonth += @",sum([03T]) as [Mar Qty]";
                                            //GroupText += @" ,t.[Mar Value] ";
                                            SumMonth += @",sum([03R]) as [Mar Value]";
                                        }
                                        if (imonth == 4)
                                        {
                                            if (selecttext != "")
                                            {
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Apr Qty]),'IND')) as [Apr Qty] ";
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Apr Value]),'IND')) as [Apr Value] ";
                                            }
                                            else
                                            {
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Apr Qty]),'IND')) as [Apr Qty] ";
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Apr Value]),'IND')) as [Apr Value]";
                                            }

                                            //GroupText += @" ,t.[Apr Qty] ";
                                            SumMonth += @",sum([04T]) as [Apr Qty]";
                                            //GroupText += @" ,t.[Apr Value] ";
                                            SumMonth += @",sum([04R]) as [Apr Value]";

                                        }
                                        if (imonth == 5)
                                        {
                                            if (selecttext != "")
                                            {
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[May Qty]),'IND'))  as [May Qty] ";
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[May Value]),'IND')) as [May Value] ";
                                            }
                                            else
                                            {
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[May Qty]),'IND'))  as [May Qty]";
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[May Value]),'IND')) as [May Value] ";
                                            }

                                            //GroupText += @" ,t.[May Qty] ";
                                            SumMonth += @",sum([05T]) as [May Qty]";
                                            //GroupText += @" ,t.[May Value] ";
                                            SumMonth += @",sum([05R]) as [May Value]";

                                        }
                                        if (imonth == 6)
                                        {
                                            if (selecttext != "")
                                            {
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jun Qty]),'IND')) as [Jun Qty] ";
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jun Value]),'IND')) as [Jun Value]  ";
                                            }
                                            else
                                            {
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jun Qty]),'IND')) as [Jun Qty] ";
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jun Value]),'IND')) as [Jun Value] ";
                                            }

                                            //GroupText += @" ,t.[Jun Qty] ";
                                            SumMonth += @",sum([06T]) as [Jun Qty]";
                                            //GroupText += @" ,t.[Jun Value] ";
                                            SumMonth += @",sum([06R]) as [Jun Value]";

                                        }
                                        if (imonth == 7)
                                        {
                                            if (selecttext != "")
                                            {
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jul Qty]),'IND')) as [Jul Qty] ";
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Jul Value]),'IND')) as [Jul Value] ";
                                            }
                                            else
                                            {
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jul Qty]),'IND')) as [Jul Qty]  ";
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Jul Value]),'IND')) as [Jul Value] ";
                                            }

                                            //GroupText += @" ,t.[Jul Qty] ";
                                            SumMonth += @",sum([07T]) as [Jul Qty]";

                                            //GroupText += @" ,t.[Jul Value] ";
                                            SumMonth += @",sum([07R]) as [Jul Value]";

                                        }
                                        if (imonth == 8)
                                        {
                                            if (selecttext != "")
                                            {
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Aug Qty]),'IND')) as [Aug Qty]  ";
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Aug Value]),'IND')) as[Aug Value] ";
                                            }
                                            else
                                            {
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Aug Qty]),'IND')) as [Aug Qty] ";
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Aug Value]),'IND')) as[Aug Value]";
                                            }

                                            //GroupText += @" ,t.[Aug Qty] ";
                                            SumMonth += @",sum([08T]) as [Aug Qty]";
                                            //GroupText += @" ,t.[Aug Value] ";
                                            SumMonth += @",sum([08R]) as [Aug Value]";

                                        }
                                        if (imonth == 9)
                                        {
                                            if (selecttext != "")
                                            {
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Sep Qty]),'IND')) as [Sep Qty] ";
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Sep Value]),'IND')) as [Sep Value]  ";
                                            }
                                            else
                                            {
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Sep Qty]),'IND')) as [Sep Qty]  ";
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Sep Value]),'IND')) as [Sep Value]";
                                            }

                                            //GroupText += @" ,t.[Sep Qty] ";
                                            SumMonth += @",sum([09T]) as [Sep Qty]";
                                            // GroupText += @" ,t.[Sep Value] ";
                                            SumMonth += @",sum([09R]) as [Sep Value]";

                                        }
                                        if (imonth == 10)
                                        {
                                            if (selecttext != "")
                                            {
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Oct Qty]),'IND')) as [Oct Qty] ";
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Oct Value]),'IND')) as [Oct Value] ";
                                            }
                                            else
                                            {
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Oct Qty]),'IND')) as [Oct Qty]  ";
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Oct Value]),'IND')) as [Oct Value] ";
                                            }

                                            //GroupText += @" ,t.[Oct Qty] ";
                                            SumMonth += @",sum([010T])  as [Oct Qty]";

                                            // GroupText += @" ,t.[Oct Value] ";
                                            SumMonth += @",sum([010R]) as [Oct Value]";

                                        }
                                        if (imonth == 11)
                                        {
                                            if (selecttext != "")
                                            {
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Nov Qty]),'IND')) as [Nov Qty] ";
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Nov Value]),'IND')) as [Nov Value] ";
                                            }
                                            else
                                            {
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Nov Qty]),'IND')) as [Nov Qty] ";
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Nov Value]),'IND')) as [Nov Value] ";
                                            }

                                            // GroupText += @" ,t.[Nov Qty] ";
                                            SumMonth += @",sum([011T])  as [Nov Qty]";
                                            //GroupText += @" ,t.[Nov Value] ";
                                            SumMonth += @",sum([011R])  as [Nov Value]";

                                        }
                                        if (imonth == 12)
                                        {
                                            if (selecttext != "")
                                            {
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Dec Qty]),'IND')) as [Dec Qty] ";
                                                selecttext += @" ,(dbo.udf_NumberToCurrency (sum(t.[Dec Value]),'IND')) as [Dec Value] ";
                                            }
                                            else
                                            {
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Dec Qty]),'IND')) as [Dec Qty] ";
                                                selecttext += @" (dbo.udf_NumberToCurrency (sum(t.[Dec Value]),'IND')) as [Dec Value] ";
                                            }

                                            //GroupText += @" ,t.[Dec Qty] ";
                                            SumMonth += @",sum([012T]) as [Dec Qty]";
                                            //GroupText += @" ,t.[Dec Value] ";
                                            SumMonth += @",sum([012R]) as [Dec Value]";

                                        }
                                    }
                                }
                            }
                        }
                    }

                }

            }
            if (selecttext != "")
            {
                selecttext += " , ";
            }
            else
            {
                selecttext = "";
            }

            Query = @"Select 
                        
                        " + selecttext + @" (dbo.udf_NumberToCurrency (Sum( t.InvoiceQty),'IND')) as InvoiceQty,(dbo.udf_NumberToCurrency (sum(t.InvoiceValue),'IND')) as InvoiceValue
                        FROM(
                        select (select Sum(InvoiceQty) from InvoiceDetailMaster join InvoiceHDR on InvoiceHDR.InvoiceID= InvoiceDetailMaster.InvoiceID 
                        " + whereDate + @"  and InvoiceHDR.Payer=dm.Dealer_SAP_ID) as InvoiceQty,

                        (select Sum(NetValRs) from InvoiceDetailMaster join InvoiceHDR on InvoiceHDR.InvoiceID= InvoiceDetailMaster.InvoiceID 
                       " + whereDate + @"   and InvoiceHDR.Payer=dm.Dealer_SAP_ID) as InvoiceValue

                        " + SumMonth + @"
                        from  DistributorMonthlyBreakup dmb
                        join DealerMaster dm on dm.dealerId= dmb.distributorid
                        left join StateMaster on StateMaster.Region_Code=dm.RegionStateID  
                        left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code 
                        left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid
                        join ItemMaster on ItemMaster.ItemId=dmb.ProductId
                        left join Division on Division.ID=ItemMaster.DivisionID  
                        left join CityMaster on CityMaster.citycode=dm.DealerCity and StateMaster.region_Code=citymaster.regioncode  
                        left join UserMaster umasm on dm.ASM=umasm.UserID  
                        left join UserMaster umse_sse on dm.SE_OR_SSE=umse_sse.UserID   
                        left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory
                        " + wheretext + " group by  " + groupinnertext + @",dm.Dealer_SAP_ID
                        )T
                        group by 
                         " + GroupText;

            if (Query != "")
            {

                DataSet ds = new DataSet();
                SqlCommand cmd = new SqlCommand(Query, Con);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);


                html = "<table Class=" + "\"table table-bordered table - striped\"" + ">";

                html += "<tr>";
                for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
                    html += "<td align=" + "\"center\"" + ">" + ds.Tables[0].Columns[i].ColumnName + "</td>";
                html += "</tr>";

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    html += "<tr>";
                    for (int j = 0; j < ds.Tables[0].Columns.Count; j++)

                        html += "<td align=" + "\"right\"" + ">" + ds.Tables[0].Rows[i][j].ToString() + "</td>";


                    html += "</tr>";
                }
                html += "</table> ";

            }
            return html;
        }
        #endregion
    }
}

