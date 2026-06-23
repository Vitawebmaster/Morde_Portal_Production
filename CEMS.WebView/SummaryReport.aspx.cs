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
    public partial class SummaryReport : System.Web.UI.Page

    {
        SummaryReportDataAccess smds = new SummaryReportDataAccess();
        SummaryReportDTO smdto = new SummaryReportDTO();
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Summary Report";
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
            SummaryReportDataAccess objSummary = new SummaryReportDataAccess();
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

        #region Bind Product Category
        [WebMethod]
        public static string BindProductCategory()
        {
            SummaryReportDataAccess objSummary = new SummaryReportDataAccess();
            DataSet ds = objSummary.ProductCategory();
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {
                //status dropdown

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["ID"].ToString();
                    string Value = ds.Tables[0].Rows[i]["ProductCategory"].ToString();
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
        public static string BindProductDescription(string ProductCategoryID)
        {
            SummaryReportDataAccess objSummary = new SummaryReportDataAccess();
            DataSet ds = objSummary.FillProductDescription(ProductCategoryID.TrimEnd(','));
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
            SummaryReportDataAccess objSummary = new SummaryReportDataAccess();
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

        #region  Bind State
        [WebMethod]
        public static string BindState(string regionID)
        {
            SummaryReportDataAccess objSummary = new SummaryReportDataAccess();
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
            SummaryReportDataAccess objSummary = new SummaryReportDataAccess();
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
            SummaryReportDataAccess objSummary = new SummaryReportDataAccess();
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

            SummaryReportDataAccess objSummary = new SummaryReportDataAccess();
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
            SummaryReportDataAccess objSummary = new SummaryReportDataAccess();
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
            SummaryReportDataAccess objSummary = new SummaryReportDataAccess();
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
        public static string FilterValuesforPO(string FromDateValue, string TodateValue, string Period2FromDateValue, string Period2TodateValue, string ProductDivison, string ProductDescription,
            string region, string State, string Location, string Dealers, string Designation, string Designation1, string Employee, string Employee1, string UserName, string ProductCategory)
        {
            int count = 0;
            int counter = 0;
            string str = "";
            string wheretext = ""; string output = "";
            string wheretextperiod2 = "";
            string GroupText = "";
            string Subquerytext = "";
            string selecttext = "";

            string select2Query = "";
            string group2Query = "";

            //   string jointext = "";


            if (FromDateValue != "" && TodateValue != "")
            {

                if (wheretext != "")
                {
                    wheretext += " and PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                }
                else
                {
                    wheretext = " where PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                }
            }

            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (wheretextperiod2 != "")
                {
                    wheretextperiod2 += " and PurchaseOrder.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                }
                else
                {
                    wheretextperiod2 += " where PurchaseOrder.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                }

            }


            if (!String.IsNullOrEmpty(ProductDivison))
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                }

                if (selecttext != "")
                {
                    selecttext += " ,Division.Description AS [Division] ";
                }
                else
                {
                    selecttext = " Division.Description AS [Division] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,Division.Description ";
                }
                else
                {
                    GroupText = "group by Division.Description ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(ProductDivison))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Division] ";
                    }
                    else
                    {
                        select2Query = " T.[Division] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Division] ";
                    }
                    else
                    {
                        group2Query = "group by T.[Division] ";
                    }
                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,Division.Description AS [Division] ";
                    }
                    else
                    {
                        Subquerytext = " Division.Description AS [Division] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join Division   On T.[Division] = Division.Description  ";
                    //}
                    //else
                    //{
                    //    jointext = " Join Division   On T.[Division] = Division.Description  ";
                    //}


                    count++;
                }
            }

            /////////////// Product Category Start//////////////////////////

            if (!String.IsNullOrEmpty(ProductCategory))
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                }

                if (selecttext != "")
                {
                    selecttext += " ,ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }
                else
                {
                    selecttext = " ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,ProductCategoryMaster.ProductCategory";
                }
                else
                {
                    GroupText = "group by ProductCategoryMaster.ProductCategory";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(ProductCategory))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and ItemMaster.ProductCategory  in (" + ProductCategory.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where ItemMaster.ProductCategory  in (" + ProductCategory.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Product Category] ";
                    }
                    else
                    {
                        select2Query = " T.[Product Category] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Product Category] ";
                    }
                    else
                    {
                        group2Query = "group by T.[Product Category] ";
                    }
                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,ProductCategoryMaster.ProductCategory AS [Product Category ] ";
                    }
                    else
                    {
                        Subquerytext = " ProductCategoryMaster.ProductCategory AS [Product Category] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join ProductCategoryMaster   On T.[Product Category] = ProductCategoryMaster.ProductCategory ";
                    //}
                    //else
                    //{
                    //    jointext = " Join ProductCategoryMaster   On T.[Product Category] = ProductCategoryMaster.ProductCategory  ";
                    //}


                    count++;
                }
            }
            /////////////// Product Category End//////////////////////////

            if (!String.IsNullOrEmpty(ProductDescription))
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                }

                if (selecttext != "")
                {
                    selecttext += " ,ItemMaster.Description AS [Item Description] ";
                }
                else
                {
                    selecttext = " ItemMaster.Description AS [Item Description] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,ItemMaster.Description ";
                }
                else
                {
                    GroupText = "group by ItemMaster.Description ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(ProductDescription))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                    }


                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Item Description] ";
                    }
                    else
                    {
                        select2Query = " T.[Item Description] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Item Description] ";
                    }
                    else
                    {
                        group2Query = "group by T.[Item Description] ";
                    }

                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,ItemMaster.Description AS [Item Description] ";
                    }
                    else
                    {
                        Subquerytext = " ItemMaster.Description AS [Item Description] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join ItemMaster   On T.[Item Description] = ItemMaster.Description  ";
                    //}
                    //else
                    //{
                    //    jointext = " Join ItemMaster   On T.[Item Description] = ItemMaster.Description  ";
                    //}

                    count++;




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
                    wheretext = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                }
                if (selecttext != "")
                {
                    selecttext += " ,RegionMaster.RegionName AS [Region Name] ";
                }
                else
                {
                    selecttext = " RegionMaster.RegionName AS [Region Name] ";
                }


                if (GroupText != "")
                {
                    GroupText += " ,RegionMaster.RegionName";
                }
                else
                {
                    GroupText = "group by RegionMaster.RegionName ";
                }

            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(region))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Region Name] ";
                    }
                    else
                    {
                        select2Query = " T.[Region Name] ";
                    }


                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Region Name]";
                    }
                    else
                    {
                        group2Query = "group by T.[Region Name] ";
                    }
                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,RegionMaster.RegionName AS [Region Name] ";
                    }
                    else
                    {
                        Subquerytext = " RegionMaster.RegionName AS [Region Name] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join RegionMaster  On T.[Region Name] = RegionMaster.RegionName ";
                    //}
                    //else
                    //{
                    //    jointext = " Join RegionMaster  On T.[Region Name] = RegionMaster.RegionName ";
                    //}
                    count++;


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
                if (selecttext != "")
                {
                    selecttext += " ,StateMaster.State AS [State Name] ";
                }
                else
                {
                    selecttext = " StateMaster.State AS [State Name] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,StateMaster.State ";
                }
                else
                {
                    GroupText = "group by StateMaster.State ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(State))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[State Name] ";
                    }
                    else
                    {
                        select2Query = " T.[State Name] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[State Name]  ";
                    }
                    else
                    {
                        group2Query = "group by T.[State Name]  ";
                    }

                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,StateMaster.State AS [State Name]";
                    }
                    else
                    {
                        Subquerytext = " StateMaster.State AS [State Name] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join StateMaster   On T.[State Name] = StateMaster.State ";
                    //}
                    //else
                    //{
                    //    jointext = " Join StateMaster   On T.[State Name] = StateMaster.State ";
                    //}



                    count++;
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

                if (selecttext != "")
                {
                    selecttext += " ,CityMaster.Name AS [City Name] ";
                }
                else
                {
                    selecttext = " CityMaster.Name AS [City Name] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,CityMaster.Name ";
                }
                else
                {
                    GroupText = "group by CityMaster.Name ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(Location))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where CityMaster.CityCode='" + Location.TrimEnd(',') + ") ";
                    }


                    if (select2Query != "")
                    {
                        select2Query += " ,T.[City Name] ";
                    }
                    else
                    {
                        select2Query = " T.[City Name] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " , T.[City Name]  ";
                    }
                    else
                    {
                        group2Query = "group by  T.[City Name]  ";
                    }

                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,CityMaster.Name AS [City Name]";
                    }
                    else
                    {
                        Subquerytext = " CityMaster.Name AS [City Name] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join CityMaster   On T.[City Name] = CityMaster.Name ";
                    //}
                    //else
                    //{
                    //    jointext = " Join CityMaster   On T.[City Name] = CityMaster.Name ";
                    //}


                    count++;
                }
            }
            if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "9" || Designation1 == "14")
            {
                if (!String.IsNullOrEmpty(Dealers))
                {

                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                    }

                    if (selecttext != "")
                    {
                        selecttext += " ,DealerMaster.DealerName AS [Dealer Name] ";
                    }
                    else
                    {
                        selecttext = " DealerMaster.DealerName AS [Dealer Name] ";
                    }

                    if (GroupText != "")
                    {
                        GroupText += " ,DealerMaster.DealerName ";
                    }
                    else
                    {
                        GroupText = "group by DealerMaster.DealerName ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                    }
                }
            }
            if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "9" || Designation1 == "14")
            {
                if (Period2FromDateValue != "" && Period2TodateValue != "")
                {
                    if (!String.IsNullOrEmpty(Dealers))
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretextperiod2 = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                        }

                        if (select2Query != "")
                        {
                            select2Query += " ,T.[Dealer Name] ";
                        }
                        else
                        {
                            select2Query = " T.[Dealer Name] ";
                        }

                        if (group2Query != "")
                        {
                            group2Query += " ,T.[Dealer Name]";
                        }
                        else
                        {
                            group2Query = "group by T.[Dealer Name] ";
                        }

                        if (Subquerytext != "")
                        {
                            Subquerytext += " ,DealerMaster.DealerName AS [Dealer Name] ";
                        }
                        else
                        {
                            Subquerytext = " DealerMaster.DealerName AS [Dealer Name] ";
                        }
                        //if (jointext != "")
                        //{
                        //    jointext += " Join DealerMaster   On T.[Dealer Name] = DealerMaster.DealerName ";
                        //}
                        //else
                        //{
                        //    jointext = " Join DealerMaster   On T.[Dealer Name] = DealerMaster.DealerName ";
                        //}



                        count++;
                    }
                    else
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretextperiod2 = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                        }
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
                        wheretext = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                    }
                    if (selecttext != "")
                    {
                        selecttext += " ,umasm.Name AS [ASM Name] ";
                    }
                    else
                    {
                        selecttext = " umasm.Name AS [ASM Name] ";
                    }

                    if (GroupText != "")
                    {
                        GroupText += " ,umasm.Name ";
                    }
                    else
                    {
                        GroupText = "group by umasm.Name ";
                    }
                }
                if (Period2FromDateValue != "" && Period2TodateValue != "")
                {
                    if (!String.IsNullOrEmpty(Employee))
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += "  and (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                        }
                        else
                        {
                            wheretextperiod2 = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                        }

                        if (select2Query != "")
                        {
                            select2Query += " ,T.[ASM Name] ";
                        }
                        else
                        {
                            select2Query = " T.[ASM Name] ";
                        }

                        if (group2Query != "")
                        {
                            group2Query += " ,T.[ASM Name] ";
                        }
                        else
                        {
                            group2Query = "group by T.[ASM Name] ";
                        }
                        if (Subquerytext != "")
                        {
                            Subquerytext += " ,umasm.Name AS [ASM Name]";
                        }
                        else
                        {
                            Subquerytext = " umasm.Name AS [ASM Name] ";
                        }
                        //if (jointext != "")
                        //{
                        //    jointext += " Join UserMaster umasm  On T.[ASM Name] = umasm.Name ";
                        //}
                        //else
                        //{
                        //    jointext = " Join UserMaster umasm  On T.[ASM Name] = umasm.Name ";
                        //}

                        count++;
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
                        wheretext = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                    }

                    if (selecttext != "")
                    {
                        selecttext += " ,umse_sse.Name AS [SE_SSE Name] ";
                    }
                    else
                    {
                        selecttext = " umse_sse.Name AS [SE_SSE Name] ";
                    }

                    if (GroupText != "")
                    {
                        GroupText += " ,umse_sse.Name ";
                    }
                    else
                    {
                        GroupText = "group by umse_sse.Name ";
                    }
                }

                if (Period2FromDateValue != "" && Period2TodateValue != "")
                {
                    if (!String.IsNullOrEmpty(UserName))
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += "  and (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                        }
                        else
                        {
                            wheretextperiod2 = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                        }

                        if (select2Query != "")
                        {
                            select2Query += " ,T.[SE_SSE Name] ";
                        }
                        else
                        {
                            select2Query = " T.[SE_SSE Name] ";
                        }

                        if (group2Query != "")
                        {
                            group2Query += " ,T.[SE_SSE Name] ";
                        }
                        else
                        {
                            group2Query = "group by T.[SE_SSE Name] ";
                        }

                        if (Subquerytext != "")
                        {
                            Subquerytext += " ,umse_sse.Name AS [SE_SSE Name]";
                        }
                        else
                        {
                            Subquerytext = " umse_sse.Name AS [SE_SSE Name] ";
                        }
                        //if (jointext != "")
                        //{
                        //    jointext += " Join UserMaster umse_sse  On T.[SE_SSE Name] = umse_sse.Name ";
                        //}
                        //else
                        //{
                        //    jointext = " Join UserMaster umse_sse  On T.[SE_SSE Name] = umse_sse.Name ";
                        //}



                        count++;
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


            if (select2Query != "")
            {
                select2Query += " , ";
            }
            else
            {
                select2Query = "";
            }


            if (Subquerytext != "")
            {
                Subquerytext += " , ";
            }
            else
            {
                Subquerytext = "";
            }

            //  if (count != 0)
            {
                if (wheretextperiod2 == "")
                {
                    str = " select " + selecttext +
                 "  sum(Qty) as Quantity," +
                 " sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
                 " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID  " +
                 " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID  " +
                 " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                 " left join CityMaster on DealerMaster.DealerCity=CityMaster.CityCode and DealerMaster.RegionStateID=CityMaster.RegionCode  " +
                 " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
                 " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
                 " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID  " +
                 " left join POItemPriceDLT on PurchaseOrderItem.POItemID=POItemPriceDLT.POItemID  " +
                 " left join Division on Division.ID=ItemMaster.DivisionID  " +
                 " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                @" left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                   left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID  " +
                 " left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory " +
                wheretext
                  + GroupText;
                }

                else
                {
                    str = @"SELECT " + select2Query + @" Sum(Quantity) as [Period 1 Quantity] , SUM(Value) AS [Period 1 Value],
                                Sum(Quantity1) as [Period 2 Quantity],  SUM(Value1) AS [Period 2 Value]
                                FROM(
                                select  " + Subquerytext + @"
                                 Qty as Quantity, 0 AS Quantity1, POItemPriceDLT.SubtotalQty as Value, 0 AS Value1
                                 from PurchaseOrderItem
                                 left join PurchaseOrder on PurchaseOrderItem.POID = PurchaseOrder.POID
                                 left
                                 join POItemPriceDLT on PurchaseOrderItem.POItemID = POItemPriceDLT.POItemID

                                left
                                 join DealerMaster on DealerMaster.DealerID = PurchaseOrder.DealerID

                                left
                                 join StateMaster on StateMaster.Region_Code = DealerMaster.RegionStateID

                                left
                                 join CityMaster on DealerMaster.DealerCity = CityMaster.CityCode and DealerMaster.RegionStateID = CityMaster.RegionCode
                                 left join RegionStateMaster on RegionStateMaster.StateID = StateMaster.Region_Code
                                 left join RegionMaster on RegionMaster.RegionID = RegionStateMaster.zoneid
                                 left join ItemMaster on ItemMaster.ItemID = PurchaseOrderItem.ModelID
                                 left join Division on Division.ID = ItemMaster.DivisionID
                                 left join UserMaster umasm on DealerMaster.ASM = umasm.UserID
                                  left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID
                                 left Join   ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory
                                 " + wheretext + @"
                                   UNION ALL
                                select  " + Subquerytext + @" 0 as Quantity,
                                 Qty as Quantity1, 0 as Value, POItemPriceDLT.SubtotalQty as Value1
                                 from PurchaseOrderItem
                                left join PurchaseOrder on PurchaseOrderItem.POID = PurchaseOrder.POID
                                left
                                 join POItemPriceDLT on PurchaseOrderItem.POItemID = POItemPriceDLT.POItemID
                                left
                                 join DealerMaster on DealerMaster.DealerID = PurchaseOrder.DealerID

                                left
                                 join StateMaster on StateMaster.Region_Code = DealerMaster.RegionStateID

                                left
                                 join CityMaster on DealerMaster.DealerCity = CityMaster.CityCode and DealerMaster.RegionStateID = CityMaster.RegionCode
                                 left join RegionStateMaster on RegionStateMaster.StateID = StateMaster.Region_Code
                                 left join RegionMaster on RegionMaster.RegionID = RegionStateMaster.zoneid
                                 left join ItemMaster on ItemMaster.ItemID = PurchaseOrderItem.ModelID
                                 left join Division on Division.ID = ItemMaster.DivisionID
                                 left join UserMaster umasm on DealerMaster.ASM = umasm.UserID
                                  left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID
                                 left Join   ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory
                                 " + wheretextperiod2 + @"
                                      ) T " + group2Query;
                }


            }




            if (counter == 0)
            {
                if (wheretextperiod2 == "")
                {
                    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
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
                        sumObject = table.Compute("Sum(Value)", "");
                        a = Convert.ToDecimal(sumObject);

                        object sumObject1;
                        decimal a1;
                        sumObject1 = table.Compute("Sum(Quantity)", "");
                        a1 = Convert.ToDecimal(sumObject1);



                        output = a.ToString("#,##0.##") + "#$#" + a1.ToString("#,##0.##");

                    }
                }
                else
                {
                    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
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
                        sumObject = table.Compute("Sum([Period 1 Value])", "");
                        a = Convert.ToDecimal(sumObject);

                        object sumObject1;
                        decimal a1;
                        sumObject1 = table.Compute("Sum([Period 1 Quantity])", "");
                        a1 = Convert.ToDecimal(sumObject1);

                        object sumObject2;
                        decimal c;
                        sumObject2 = table.Compute("Sum([Period 2 Value])", "");
                        c = Convert.ToDecimal(sumObject2);


                        object sumObject3;
                        decimal d;
                        sumObject3 = table.Compute("Sum([Period 2 Quantity])", "");
                        d = Convert.ToDecimal(sumObject3);

                        object sumObject4;
                        decimal e;
                        string growth = "";
                        decimal x;
                        if (a1 != 0)
                        {
                            // x = ((a1 - d) / a1) * 100;
                            x = ((d / a1) - 1) * 100;
                            growth = x.ToString();
                        }
                        else
                        {
                            x = 0;
                            growth = x.ToString();
                        }
                        sumObject4 = growth;
                        e = Convert.ToDecimal(sumObject4);



                        object sumObject5;
                        decimal f;
                        string growth1 = "";
                        decimal x1;
                        if (a != 0)
                        {
                            //  x1 = ((a - c) / a) * 100;
                            x1 = ((c / a) - 1) * 100;
                            growth1 = x1.ToString();
                        }
                        else
                        {
                            x1 = 0;
                            growth1 = x1.ToString();
                        }
                        sumObject5 = growth1;
                        f = Convert.ToDecimal(sumObject5);

                        output = a.ToString("#,##0.##") + "#$#" + a1.ToString("#,##0.##") + "#$#" + c.ToString("#,##0.##") + "#$#" + d.ToString("#,##0.##") + "#$#" + e.ToString("#,##0.##") + "#$#" + f.ToString("#,##0.##");

                    }
                }

            }
            return output;
        }

        [WebMethod]
        public static string FilterValuesforSO(string FromDateValue, string TodateValue, string Period2FromDateValue, string Period2TodateValue, string ProductDivison, string ProductDescription,
            string region, string State, string Location, string Dealers, string Designation, string Designation1, string Employee, string Employee1, string UserName, string ProductCategory)
        {
            //string fare = "1234567";
            //decimal parsed = decimal.Parse(fare, CultureInfo.InvariantCulture);
            //CultureInfo hindi = new CultureInfo("hi-IN");
            //string text = string.Format(hindi, "{0:c}", parsed);

            int count = 0;
            int counter = 0;
            string str = "";
            string wheretext = ""; string output = "";
            string wheretextperiod2 = "";
            string GroupText = "";
            string Subquerytext = "";
            string selecttext = "";

            string jointext = "";


            string select2Query = "";
            string group2Query = "";





            if (FromDateValue != "" && TodateValue != "")
            {

                if (wheretext != "")
                {
                    wheretext = " and SalesOrderItems.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                }
                else
                {
                    wheretext = " where SalesOrderItems.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                }
            }

            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {

                if (wheretextperiod2 != "")
                {
                    wheretextperiod2 = " and SalesOrderItems.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                }
                else
                {
                    wheretextperiod2 = " where SalesOrderItems.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                }
            }


            if (!String.IsNullOrEmpty(ProductDivison))
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                }

                if (selecttext != "")
                {
                    selecttext += " ,Division.Description AS [Division] ";
                }
                else
                {
                    selecttext = " Division.Description AS [Division] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,Division.Description ";
                }
                else
                {
                    GroupText = "group by Division.Description ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(ProductDivison))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Division] ";
                    }
                    else
                    {
                        select2Query = " T.[Division] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Division] ";
                    }
                    else
                    {
                        group2Query = "group by T.[Division] ";
                    }
                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,Division.Description AS [Division] ";
                    }
                    else
                    {
                        Subquerytext = " Division.Description AS [Division] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join Division   On T.[Division] = Division.Description  ";
                    //}
                    //else
                    //{
                    //    jointext = " Join Division   On T.[Division] = Division.Description  ";
                    //}


                    count++;
                }
            }

            /////////////// Product Category Start//////////////////////////

            if (!String.IsNullOrEmpty(ProductCategory))
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                }

                if (selecttext != "")
                {
                    selecttext += " ,ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }
                else
                {
                    selecttext = " ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,ProductCategoryMaster.ProductCategory";
                }
                else
                {
                    GroupText = "group by ProductCategoryMaster.ProductCategory";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(ProductCategory))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and ItemMaster.ProductCategory  in (" + ProductCategory.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where ItemMaster.ProductCategory  in (" + ProductCategory.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Product Category] ";
                    }
                    else
                    {
                        select2Query = " T.[Product Category] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Product Category] ";
                    }
                    else
                    {
                        group2Query = "group by T.[Product Category] ";
                    }
                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,ProductCategoryMaster.ProductCategory AS [Product Category ] ";
                    }
                    else
                    {
                        Subquerytext = " ProductCategoryMaster.ProductCategory AS [Product Category] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join ProductCategoryMaster   On T.[Product Category] = ProductCategoryMaster.ProductCategory ";
                    //}
                    //else
                    //{
                    //    jointext = " Join ProductCategoryMaster   On T.[Product Category] = ProductCategoryMaster.ProductCategory  ";
                    //}


                    count++;
                }
            }
            /////////////// Product Category End//////////////////////////

            if (!String.IsNullOrEmpty(ProductDescription))
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                }

                if (selecttext != "")
                {
                    selecttext += " ,ItemMaster.Description AS [Item Description] ";
                }
                else
                {
                    selecttext = " ItemMaster.Description AS [Item Description] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,ItemMaster.Description ";
                }
                else
                {
                    GroupText = "group by ItemMaster.Description ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(ProductDescription))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                    }


                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Item Description] ";
                    }
                    else
                    {
                        select2Query = " T.[Item Description] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Item Description] ";
                    }
                    else
                    {
                        group2Query = "group by T.[Item Description] ";
                    }

                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,ItemMaster.Description AS [Item Description] ";
                    }
                    else
                    {
                        Subquerytext = " ItemMaster.Description AS [Item Description] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join ItemMaster   On T.[Item Description] = ItemMaster.Description  ";
                    //}
                    //else
                    //{
                    //    jointext = " Join ItemMaster   On T.[Item Description] = ItemMaster.Description  ";
                    //}

                    count++;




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
                    wheretext = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                }
                if (selecttext != "")
                {
                    selecttext += " ,RegionMaster.RegionName AS [Region Name] ";
                }
                else
                {
                    selecttext = " RegionMaster.RegionName AS [Region Name] ";
                }


                if (GroupText != "")
                {
                    GroupText += " ,RegionMaster.RegionName";
                }
                else
                {
                    GroupText = "group by RegionMaster.RegionName ";
                }

            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(region))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Region Name] ";
                    }
                    else
                    {
                        select2Query = " T.[Region Name] ";
                    }


                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Region Name]";
                    }
                    else
                    {
                        group2Query = "group by T.[Region Name] ";
                    }
                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,RegionMaster.RegionName AS [Region Name] ";
                    }
                    else
                    {
                        Subquerytext = " RegionMaster.RegionName AS [Region Name] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join RegionMaster  On T.[Region Name] = RegionMaster.RegionName ";
                    //}
                    //else
                    //{
                    //    jointext = " Join RegionMaster  On T.[Region Name] = RegionMaster.RegionName ";
                    //}
                    count++;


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
                if (selecttext != "")
                {
                    selecttext += " ,StateMaster.State AS [State Name] ";
                }
                else
                {
                    selecttext = " StateMaster.State AS [State Name] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,StateMaster.State ";
                }
                else
                {
                    GroupText = "group by StateMaster.State ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(State))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[State Name] ";
                    }
                    else
                    {
                        select2Query = " T.[State Name] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[State Name]  ";
                    }
                    else
                    {
                        group2Query = "group by T.[State Name]  ";
                    }

                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,StateMaster.State AS [State Name]";
                    }
                    else
                    {
                        Subquerytext = " StateMaster.State AS [State Name] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join StateMaster   On T.[State Name] = StateMaster.State ";
                    //}
                    //else
                    //{
                    //    jointext = " Join StateMaster   On T.[State Name] = StateMaster.State ";
                    //}



                    count++;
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

                if (selecttext != "")
                {
                    selecttext += " ,CityMaster.Name AS [City Name] ";
                }
                else
                {
                    selecttext = " CityMaster.Name AS [City Name] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,CityMaster.Name ";
                }
                else
                {
                    GroupText = "group by CityMaster.Name ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(Location))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where CityMaster.CityCode='" + Location.TrimEnd(',') + ") ";
                    }


                    if (select2Query != "")
                    {
                        select2Query += " ,T.[City Name] ";
                    }
                    else
                    {
                        select2Query = " T.[City Name] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " , T.[City Name]  ";
                    }
                    else
                    {
                        group2Query = "group by  T.[City Name]  ";
                    }

                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,CityMaster.Name AS [City Name]";
                    }
                    else
                    {
                        Subquerytext = " CityMaster.Name AS [City Name] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join CityMaster   On T.[City Name] = CityMaster.Name ";
                    //}
                    //else
                    //{
                    //    jointext = " Join CityMaster   On T.[City Name] = CityMaster.Name ";
                    //}


                    count++;
                }
            }

            if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "9" || Designation1 == "14")
            {
                if (!String.IsNullOrEmpty(Dealers))
                {

                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                    }

                    if (selecttext != "")
                    {
                        selecttext += " ,DealerMaster.DealerName AS [Dealer Name] ";
                    }
                    else
                    {
                        selecttext = " DealerMaster.DealerName AS [Dealer Name] ";
                    }

                    if (GroupText != "")
                    {
                        GroupText += " ,DealerMaster.DealerName ";
                    }
                    else
                    {
                        GroupText = "group by DealerMaster.DealerName ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                    }
                }
            }
            if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "9" || Designation1 == "14")
            {
                if (Period2FromDateValue != "" && Period2TodateValue != "")
                {
                    if (!String.IsNullOrEmpty(Dealers))
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretextperiod2 = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                        }

                        if (select2Query != "")
                        {
                            select2Query += " ,T.[Dealer Name] ";
                        }
                        else
                        {
                            select2Query = " T.[Dealer Name] ";
                        }

                        if (group2Query != "")
                        {
                            group2Query += " ,T.[Dealer Name]";
                        }
                        else
                        {
                            group2Query = "group by T.[Dealer Name] ";
                        }

                        if (Subquerytext != "")
                        {
                            Subquerytext += " ,DealerMaster.DealerName AS [Dealer Name] ";
                        }
                        else
                        {
                            Subquerytext = " DealerMaster.DealerName AS [Dealer Name] ";
                        }
                        //if (jointext != "")
                        //{
                        //    jointext += " Join DealerMaster   On T.[Dealer Name] = DealerMaster.DealerName ";
                        //}
                        //else
                        //{
                        //    jointext = " Join DealerMaster   On T.[Dealer Name] = DealerMaster.DealerName ";
                        //}



                        count++;
                    }
                    else
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretextperiod2 = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                        }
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
                        wheretext = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                    }
                    if (selecttext != "")
                    {
                        selecttext += " ,umasm.Name AS [ASM Name] ";
                    }
                    else
                    {
                        selecttext = " umasm.Name AS [ASM Name] ";
                    }

                    if (GroupText != "")
                    {
                        GroupText += " ,umasm.Name ";
                    }
                    else
                    {
                        GroupText = "group by umasm.Name ";
                    }
                }
                if (Period2FromDateValue != "" && Period2TodateValue != "")
                {
                    if (!String.IsNullOrEmpty(Employee))
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += "  and (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                        }
                        else
                        {
                            wheretextperiod2 = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                        }

                        if (select2Query != "")
                        {
                            select2Query += " ,T.[ASM Name] ";
                        }
                        else
                        {
                            select2Query = " T.[ASM Name] ";
                        }

                        if (group2Query != "")
                        {
                            group2Query += " ,T.[ASM Name] ";
                        }
                        else
                        {
                            group2Query = "group by T.[ASM Name] ";
                        }
                        if (Subquerytext != "")
                        {
                            Subquerytext += " ,umasm.Name AS [ASM Name]";
                        }
                        else
                        {
                            Subquerytext = " umasm.Name AS [ASM Name] ";
                        }
                        //if (jointext != "")
                        //{
                        //    jointext += " Join UserMaster umasm  On T.[ASM Name] = umasm.Name ";
                        //}
                        //else
                        //{
                        //    jointext = " Join UserMaster umasm  On T.[ASM Name] = umasm.Name ";
                        //}

                        count++;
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
                        wheretext = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                    }

                    if (selecttext != "")
                    {
                        selecttext += " ,umse_sse.Name AS [SE_SSE Name] ";
                    }
                    else
                    {
                        selecttext = " umse_sse.Name AS [SE_SSE Name] ";
                    }

                    if (GroupText != "")
                    {
                        GroupText += " ,umse_sse.Name ";
                    }
                    else
                    {
                        GroupText = "group by umse_sse.Name ";
                    }
                }

                if (Period2FromDateValue != "" && Period2TodateValue != "")
                {
                    if (!String.IsNullOrEmpty(UserName))
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += "  and (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                        }
                        else
                        {
                            wheretextperiod2 = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                        }

                        if (select2Query != "")
                        {
                            select2Query += " ,T.[SE_SSE Name] ";
                        }
                        else
                        {
                            select2Query = " T.[SE_SSE Name] ";
                        }

                        if (group2Query != "")
                        {
                            group2Query += " ,T.[SE_SSE Name] ";
                        }
                        else
                        {
                            group2Query = "group by T.[SE_SSE Name] ";
                        }

                        if (Subquerytext != "")
                        {
                            Subquerytext += " ,umse_sse.Name AS [SE_SSE Name]";
                        }
                        else
                        {
                            Subquerytext = " umse_sse.Name AS [SE_SSE Name] ";
                        }
                        //if (jointext != "")
                        //{
                        //    jointext += " Join UserMaster umse_sse  On T.[SE_SSE Name] = umse_sse.Name ";
                        //}
                        //else
                        //{
                        //    jointext = " Join UserMaster umse_sse  On T.[SE_SSE Name] = umse_sse.Name ";
                        //}



                        count++;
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


            if (select2Query != "")
            {
                select2Query += " , ";
            }
            else
            {
                select2Query = "";
            }


            if (Subquerytext != "")
            {
                Subquerytext += " , ";
            }
            else
            {
                Subquerytext = "";
            }


            //  if (count != 0)
            {
                if (wheretextperiod2 == "")
                {
                    str = " select " + selecttext +
                    " sum(SalesOrderItems.Quantity) as Quantity,sum(SubTotal) as Value  from SalesOrderItems  " +
                    " left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID  " +
                    " left join Division on Division.ID=ItemMaster.DivisionID  " +
                    " left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID  " +
                    " left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID  " +
                    " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                   @" left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                      left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID     " +
                    " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                    " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                    " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                    " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                    " left Join   ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory " +
                     wheretext + GroupText;
                }

                else
                {
                    str = @"SELECT " + select2Query + @" Sum(Quantity) as [Period 1 Quantity] , 
                                Sum(Quantity1) as [Period 2 Quantity], SUM(Value) AS [Period 1 Value], SUM(Value1) AS [Period 2 Value]
                                FROM(
                                select  " + Subquerytext + @"
                                 SalesOrderItems.Quantity as Quantity, 0 AS Quantity1, SubTotal as Value, 0 AS Value1
                                 from SalesOrderItems
                                   left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID   
                                 left join Division on Division.ID=ItemMaster.DivisionID   
                                 left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID   
                                 left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID   
                                 left join UserMaster umasm on DealerMaster.ASM=umasm.UserID   
                                  left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID   
                                 left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID   
                                 left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID   
                                 left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID   
                                 left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode 
                                 left Join   ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory
                                 " + wheretext + @"
                                   UNION ALL
                                 select  " + Subquerytext + @" 0 as Quantity,
                                 SalesOrderItems.Quantity as Quantity1, 0 as Value, SubTotal as Value1
                                 from SalesOrderItems
                                 left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID   
                                 left join Division on Division.ID=ItemMaster.DivisionID   
                                 left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID   
                                 left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID   
                                 left join UserMaster umasm on DealerMaster.ASM=umasm.UserID   
                                 left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID   
                                 left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID   
                                 left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID   
                                 left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID   
                                 left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode 
                                 left Join   ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory
                                 " + wheretextperiod2 + @"
                                      ) T " + jointext + group2Query;
                }
            }




            if (counter == 0)
            {
                if (wheretextperiod2 == "")
                {
                    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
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
                        sumObject = table.Compute("Sum(Value)", "");
                        a = Convert.ToDecimal(sumObject);

                        object sumObject1;
                        decimal a1;
                        sumObject1 = table.Compute("Sum(Quantity)", "");
                        a1 = Convert.ToDecimal(sumObject1);



                        output = a.ToString("#,##0.##") + "#$#" + a1.ToString("#,##0.##");

                    }
                }
                else
                {
                    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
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
                        sumObject = table.Compute("Sum([Period 1 Value])", "");
                        a = Convert.ToDecimal(sumObject);

                        object sumObject1;
                        decimal a1;
                        sumObject1 = table.Compute("Sum([Period 1 Quantity])", "");
                        a1 = Convert.ToDecimal(sumObject1);

                        object sumObject2;
                        decimal c;
                        sumObject2 = table.Compute("Sum([Period 2 Value])", "");
                        c = Convert.ToDecimal(sumObject2);


                        object sumObject3;
                        decimal d;
                        sumObject3 = table.Compute("Sum([Period 2 Quantity])", "");
                        d = Convert.ToDecimal(sumObject3);

                        object sumObject4;
                        decimal e;
                        string growth = "";
                        decimal x;
                        if (a1 != 0)
                        {
                            // x = ((a1 - d) / a1) * 100;
                            x = ((d / a1) - 1) * 100;
                            growth = x.ToString();
                        }
                        else
                        {
                            x = 0;
                            growth = x.ToString();
                        }
                        sumObject4 = growth;
                        e = Convert.ToDecimal(sumObject4);



                        object sumObject5;
                        decimal f;
                        string growth1 = "";
                        decimal x1;
                        if (a != 0)
                        {
                            //  x1 = ((a - c) / a) * 100;
                            x1 = ((c / a) - 1) * 100;
                            growth1 = x1.ToString();
                        }
                        else
                        {
                            x1 = 0;
                            growth1 = x1.ToString();
                        }
                        sumObject5 = growth1;
                        f = Convert.ToDecimal(sumObject5);

                        output = a.ToString("#,##0.##") + "#$#" + a1.ToString("#,##0.##") + "#$#" + c.ToString("#,##0.##") + "#$#" + d.ToString("#,##0.##") + "#$#" + e.ToString("#,##0.##") + "#$#" + f.ToString("#,##0.##");

                    }
                }

            }
            return output;
        }

        [WebMethod]
        public static string FilterValuesforBilling(string FromDateValue, string TodateValue, string Period2FromDateValue, string Period2TodateValue, string ProductDivison, string ProductDescription,
            string region, string State, string Location, string Dealers, string Designation, string Designation1, string Employee, string Employee1, string UserName, string ProductCategory)
        {
            int count = 0;
            int counter = 0;
            string str = "";
            string wheretext = ""; string output = "";
            string wheretextperiod2 = "";
            string GroupText = "";
            string Subquerytext = "";
            string selecttext = "";

            string jointext = "";


            string select2Query = "";
            string group2Query = "";





            if (FromDateValue != "" && TodateValue != "")
            {

                if (wheretext != "")
                {
                    wheretext = " and SalesOrderBills.WhenCreated between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                }
                else
                {
                    wheretext = " where SalesOrderBills.WhenCreated between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                }
            }

            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {

                if (wheretextperiod2 != "")
                {
                    wheretextperiod2 = " and SalesOrderBills.WhenCreated between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                }
                else
                {
                    wheretextperiod2 = " where SalesOrderBills.WhenCreated between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                }
            }


            if (!String.IsNullOrEmpty(ProductDivison))
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                }

                if (selecttext != "")
                {
                    selecttext += " ,Division.Description AS [Division] ";
                }
                else
                {
                    selecttext = " Division.Description AS [Division] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,Division.Description ";
                }
                else
                {
                    GroupText = "group by Division.Description ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(ProductDivison))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Division] ";
                    }
                    else
                    {
                        select2Query = " T.[Division] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Division] ";
                    }
                    else
                    {
                        group2Query = "group by T.[Division] ";
                    }
                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,Division.Description AS [Division] ";
                    }
                    else
                    {
                        Subquerytext = " Division.Description AS [Division] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join Division   On T.[Division] = Division.Description  ";
                    //}
                    //else
                    //{
                    //    jointext = " Join Division   On T.[Division] = Division.Description  ";
                    //}


                    count++;
                }
            }

            /////////////// Product Category Start//////////////////////////

            if (!String.IsNullOrEmpty(ProductCategory))
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                }

                if (selecttext != "")
                {
                    selecttext += " ,ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }
                else
                {
                    selecttext = " ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,ProductCategoryMaster.ProductCategory";
                }
                else
                {
                    GroupText = "group by ProductCategoryMaster.ProductCategory";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(ProductCategory))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and ItemMaster.ProductCategory  in (" + ProductCategory.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where ItemMaster.ProductCategory  in (" + ProductCategory.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Product Category] ";
                    }
                    else
                    {
                        select2Query = " T.[Product Category] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Product Category] ";
                    }
                    else
                    {
                        group2Query = "group by T.[Product Category] ";
                    }
                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,ProductCategoryMaster.ProductCategory AS [Product Category ] ";
                    }
                    else
                    {
                        Subquerytext = " ProductCategoryMaster.ProductCategory AS [Product Category] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join ProductCategoryMaster   On T.[Product Category] = ProductCategoryMaster.ProductCategory ";
                    //}
                    //else
                    //{
                    //    jointext = " Join ProductCategoryMaster   On T.[Product Category] = ProductCategoryMaster.ProductCategory  ";
                    //}


                    count++;
                }
            }
            /////////////// Product Category End//////////////////////////
            if (!String.IsNullOrEmpty(ProductDescription))
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                }

                if (selecttext != "")
                {
                    selecttext += " ,ItemMaster.Description AS [Item Description] ";
                }
                else
                {
                    selecttext = " ItemMaster.Description AS [Item Description] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,ItemMaster.Description ";
                }
                else
                {
                    GroupText = "group by ItemMaster.Description ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(ProductDescription))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                    }


                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Item Description] ";
                    }
                    else
                    {
                        select2Query = " T.[Item Description] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Item Description] ";
                    }
                    else
                    {
                        group2Query = "group by T.[Item Description] ";
                    }

                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,ItemMaster.Description AS [Item Description] ";
                    }
                    else
                    {
                        Subquerytext = " ItemMaster.Description AS [Item Description] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join ItemMaster   On T.[Item Description] = ItemMaster.Description  ";
                    //}
                    //else
                    //{
                    //    jointext = " Join ItemMaster   On T.[Item Description] = ItemMaster.Description  ";
                    //}

                    count++;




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
                    wheretext = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                }
                if (selecttext != "")
                {
                    selecttext += " ,RegionMaster.RegionName AS [Region Name] ";
                }
                else
                {
                    selecttext = " RegionMaster.RegionName AS [Region Name] ";
                }


                if (GroupText != "")
                {
                    GroupText += " ,RegionMaster.RegionName";
                }
                else
                {
                    GroupText = "group by RegionMaster.RegionName ";
                }

            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(region))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Region Name] ";
                    }
                    else
                    {
                        select2Query = " T.[Region Name] ";
                    }


                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Region Name]";
                    }
                    else
                    {
                        group2Query = "group by T.[Region Name] ";
                    }
                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,RegionMaster.RegionName AS [Region Name] ";
                    }
                    else
                    {
                        Subquerytext = " RegionMaster.RegionName AS [Region Name] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join RegionMaster  On T.[Region Name] = RegionMaster.RegionName ";
                    //}
                    //else
                    //{
                    //    jointext = " Join RegionMaster  On T.[Region Name] = RegionMaster.RegionName ";
                    //}
                    count++;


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
                if (selecttext != "")
                {
                    selecttext += " ,StateMaster.State AS [State Name] ";
                }
                else
                {
                    selecttext = " StateMaster.State AS [State Name] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,StateMaster.State ";
                }
                else
                {
                    GroupText = "group by StateMaster.State ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(State))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[State Name] ";
                    }
                    else
                    {
                        select2Query = " T.[State Name] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[State Name]  ";
                    }
                    else
                    {
                        group2Query = "group by T.[State Name]  ";
                    }

                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,StateMaster.State AS [State Name]";
                    }
                    else
                    {
                        Subquerytext = " StateMaster.State AS [State Name] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join StateMaster   On T.[State Name] = StateMaster.State ";
                    //}
                    //else
                    //{
                    //    jointext = " Join StateMaster   On T.[State Name] = StateMaster.State ";
                    //}



                    count++;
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

                if (selecttext != "")
                {
                    selecttext += " ,CityMaster.Name AS [City Name] ";
                }
                else
                {
                    selecttext = " CityMaster.Name AS [City Name] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,CityMaster.Name ";
                }
                else
                {
                    GroupText = "group by CityMaster.Name ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(Location))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where CityMaster.CityCode='" + Location.TrimEnd(',') + ") ";
                    }


                    if (select2Query != "")
                    {
                        select2Query += " ,T.[City Name] ";
                    }
                    else
                    {
                        select2Query = " T.[City Name] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " , T.[City Name]  ";
                    }
                    else
                    {
                        group2Query = "group by  T.[City Name]  ";
                    }

                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,CityMaster.Name AS [City Name]";
                    }
                    else
                    {
                        Subquerytext = " CityMaster.Name AS [City Name] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join CityMaster   On T.[City Name] = CityMaster.Name ";
                    //}
                    //else
                    //{
                    //    jointext = " Join CityMaster   On T.[City Name] = CityMaster.Name ";
                    //}


                    count++;
                }
            }

            if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "9" || Designation1 == "14")
            {
                if (!String.IsNullOrEmpty(Dealers))
                {

                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                    }

                    if (selecttext != "")
                    {
                        selecttext += " ,DealerMaster.DealerName AS [Dealer Name] ";
                    }
                    else
                    {
                        selecttext = " DealerMaster.DealerName AS [Dealer Name] ";
                    }

                    if (GroupText != "")
                    {
                        GroupText += " ,DealerMaster.DealerName ";
                    }
                    else
                    {
                        GroupText = "group by DealerMaster.DealerName ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                    }
                }
            }
            if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "9" || Designation1 == "14")
            {
                if (Period2FromDateValue != "" && Period2TodateValue != "")
                {
                    if (!String.IsNullOrEmpty(Dealers))
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretextperiod2 = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                        }

                        if (select2Query != "")
                        {
                            select2Query += " ,T.[Dealer Name] ";
                        }
                        else
                        {
                            select2Query = " T.[Dealer Name] ";
                        }

                        if (group2Query != "")
                        {
                            group2Query += " ,T.[Dealer Name]";
                        }
                        else
                        {
                            group2Query = "group by T.[Dealer Name] ";
                        }

                        if (Subquerytext != "")
                        {
                            Subquerytext += " ,DealerMaster.DealerName AS [Dealer Name] ";
                        }
                        else
                        {
                            Subquerytext = " DealerMaster.DealerName AS [Dealer Name] ";
                        }
                        //if (jointext != "")
                        //{
                        //    jointext += " Join DealerMaster   On T.[Dealer Name] = DealerMaster.DealerName ";
                        //}
                        //else
                        //{
                        //    jointext = " Join DealerMaster   On T.[Dealer Name] = DealerMaster.DealerName ";
                        //}



                        count++;
                    }
                    else
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretextperiod2 = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                        }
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
                        wheretext = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                    }
                    if (selecttext != "")
                    {
                        selecttext += " ,umasm.Name AS [ASM Name] ";
                    }
                    else
                    {
                        selecttext = " umasm.Name AS [ASM Name] ";
                    }

                    if (GroupText != "")
                    {
                        GroupText += " ,umasm.Name ";
                    }
                    else
                    {
                        GroupText = "group by umasm.Name ";
                    }
                }
                if (Period2FromDateValue != "" && Period2TodateValue != "")
                {
                    if (!String.IsNullOrEmpty(Employee))
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += "  and (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                        }
                        else
                        {
                            wheretextperiod2 = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                        }

                        if (select2Query != "")
                        {
                            select2Query += " ,T.[ASM Name] ";
                        }
                        else
                        {
                            select2Query = " T.[ASM Name] ";
                        }

                        if (group2Query != "")
                        {
                            group2Query += " ,T.[ASM Name] ";
                        }
                        else
                        {
                            group2Query = "group by T.[ASM Name] ";
                        }
                        if (Subquerytext != "")
                        {
                            Subquerytext += " ,umasm.Name AS [ASM Name]";
                        }
                        else
                        {
                            Subquerytext = " umasm.Name AS [ASM Name] ";
                        }
                        //if (jointext != "")
                        //{
                        //    jointext += " Join UserMaster umasm  On T.[ASM Name] = umasm.Name ";
                        //}
                        //else
                        //{
                        //    jointext = " Join UserMaster umasm  On T.[ASM Name] = umasm.Name ";
                        //}

                        count++;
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
                        wheretext = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                    }

                    if (selecttext != "")
                    {
                        selecttext += " ,umse_sse.Name AS [SE_SSE Name] ";
                    }
                    else
                    {
                        selecttext = " umse_sse.Name AS [SE_SSE Name] ";
                    }

                    if (GroupText != "")
                    {
                        GroupText += " ,umse_sse.Name ";
                    }
                    else
                    {
                        GroupText = "group by umse_sse.Name ";
                    }
                }

                if (Period2FromDateValue != "" && Period2TodateValue != "")
                {
                    if (!String.IsNullOrEmpty(UserName))
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += "  and (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                        }
                        else
                        {
                            wheretextperiod2 = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                        }

                        if (select2Query != "")
                        {
                            select2Query += " ,T.[SE_SSE Name] ";
                        }
                        else
                        {
                            select2Query = " T.[SE_SSE Name] ";
                        }

                        if (group2Query != "")
                        {
                            group2Query += " ,T.[SE_SSE Name] ";
                        }
                        else
                        {
                            group2Query = "group by T.[SE_SSE Name] ";
                        }

                        if (Subquerytext != "")
                        {
                            Subquerytext += " ,umse_sse.Name AS [SE_SSE Name]";
                        }
                        else
                        {
                            Subquerytext = " umse_sse.Name AS [SE_SSE Name] ";
                        }
                        //if (jointext != "")
                        //{
                        //    jointext += " Join UserMaster umse_sse  On T.[SE_SSE Name] = umse_sse.Name ";
                        //}
                        //else
                        //{
                        //    jointext = " Join UserMaster umse_sse  On T.[SE_SSE Name] = umse_sse.Name ";
                        //}



                        count++;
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


            if (select2Query != "")
            {
                select2Query += " , ";
            }
            else
            {
                select2Query = "";
            }


            if (Subquerytext != "")
            {
                Subquerytext += " , ";
            }
            else
            {
                Subquerytext = "";
            }
            //  if (count != 0)
            {
                if (wheretextperiod2 == "")
                {
                    str = " select " + selecttext +
                          " sum(convert(decimal,SalesOrderBillItems.BilledQty)) as Quantity,  " +
                          " sum(SalesOrderBillItems.UnitPrice) as Value  from SalesOrderBillItems  " +
                          " left join ItemMaster on ItemMaster.ItemID=SalesOrderBillItems.itemId  " +
                          " left join Division on Division.ID=ItemMaster.DivisionID  " +
                          " left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId  " +
                          " left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID  " +
                          " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                          @"  left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID    " +
                          " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                          " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                          " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                          " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                          " left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory " +
                         wheretext + GroupText;
                }

                else
                {
                    str = @"SELECT " + select2Query + @" Sum(Quantity) as [Period 1 Quantity] , 
                                Sum(Quantity1) as [Period 2 Quantity], SUM(Value) AS [Period 1 Value], SUM(Value1)AS [Period 2 Value]
                                FROM(
                                select  " + Subquerytext + @"
                                 convert(decimal,SalesOrderBillItems.BilledQty) as Quantity, 0 AS Quantity1, SalesOrderBillItems.UnitPrice as Value, 0 AS Value1
                                 from SalesOrderBillItems
                                    left join ItemMaster on ItemMaster.ItemID = SalesOrderBillItems.itemId  
                                   left join Division on Division.ID=ItemMaster.DivisionID  
                                   left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId  
                                  left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID  
                                   left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                                     left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID    
                                   left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  
                                   left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  
                                   left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  
                                  left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode
                                  left Join   ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory 
                                 " + wheretext + @"
                                   UNION ALL
                                select  " + Subquerytext + @" 0 as Quantity,
                                 convert(decimal,SalesOrderBillItems.BilledQty) as Quantity1, 0 as Value, SalesOrderBillItems.UnitPrice as Value1
                                 from SalesOrderBillItems
                                   left join ItemMaster on ItemMaster.ItemID = SalesOrderBillItems.itemId  
                                   left join Division on Division.ID=ItemMaster.DivisionID  
                                   left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId  
                                   left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID  
                                   left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                                    left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID   
                                   left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  
                                   left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  
                                   left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  
                                   left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode 
                                   left Join   ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory
                                 " + wheretextperiod2 + @"
                                      ) T " + jointext + group2Query;
                }

            }




            if (counter == 0)
            {
                if (wheretextperiod2 == "")
                {
                    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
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
                        sumObject = table.Compute("Sum(Value)", "");
                        a = Convert.ToDecimal(sumObject);

                        object sumObject1;
                        decimal a1;
                        sumObject1 = table.Compute("Sum(Quantity)", "");
                        a1 = Convert.ToDecimal(sumObject1);



                        output = a.ToString("#,##0.##") + "#$#" + a1.ToString("#,##0.##");

                    }
                }
                else
                {
                    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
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
                        sumObject = table.Compute("Sum([Period 1 Value])", "");
                        a = Convert.ToDecimal(sumObject);

                        object sumObject1;
                        decimal a1;
                        sumObject1 = table.Compute("Sum([Period 1 Quantity])", "");
                        a1 = Convert.ToDecimal(sumObject1);

                        object sumObject2;
                        decimal c;
                        sumObject2 = table.Compute("Sum([Period 2 Value])", "");
                        c = Convert.ToDecimal(sumObject2);


                        object sumObject3;
                        decimal d;
                        sumObject3 = table.Compute("Sum([Period 2 Quantity])", "");
                        d = Convert.ToDecimal(sumObject3);

                        object sumObject4;
                        decimal e;
                        string growth = "";
                        decimal x;
                        if (a1 != 0)
                        {
                            // x = ((a1 - d) / a1) * 100;
                            x = ((d / a1) - 1) * 100;
                            growth = x.ToString();
                        }
                        else
                        {
                            x = 0;
                            growth = x.ToString();
                        }
                        sumObject4 = growth;
                        e = Convert.ToDecimal(sumObject4);



                        object sumObject5;
                        decimal f;
                        string growth1 = "";
                        decimal x1;
                        if (a != 0)
                        {  //  x1 = ((a - c) / a) * 100;
                            x1 = ((c / a) - 1) * 100;
                            growth1 = x1.ToString();
                        }
                        else
                        {
                            x1 = 0;
                            growth1 = x1.ToString();
                        }
                        sumObject5 = growth1;
                        f = Convert.ToDecimal(sumObject5);

                        output = a.ToString("#,##0.##") + "#$#" + a1.ToString("#,##0.##") + "#$#" + c.ToString("#,##0.##") + "#$#" + d.ToString("#,##0.##") + "#$#" + e.ToString("#,##0.##") + "#$#" + f.ToString("#,##0.##");

                    }
                }

            }
            return output;
        }

        [WebMethod]
        public static string FilterValuesforGR(string FromDateValue, string TodateValue, string Period2FromDateValue, string Period2TodateValue, string ProductDivison, string ProductDescription,
            string region, string State, string Location, string Dealers, string Designation, string Designation1, string Employee, string Employee1, string UserName, string ProductCategory)
        {
            int count = 0;
            int counter = 0;
            string str = "";
            string wheretext = ""; string output = "";
            string wheretextperiod2 = "";
            string GroupText = "";
            string Subquerytext = "";
            string selecttext = "";

            string jointext = "";

            string select2Query = "";
            string group2Query = "";






            if (FromDateValue != "" && TodateValue != "")
            {

                if (wheretext != "")
                {
                    wheretext = " and GoodReceipt.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                }
                else
                {
                    wheretext = " where GoodReceipt.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                }
            }

            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {

                if (wheretextperiod2 != "")
                {
                    wheretextperiod2 = " and GoodReceipt.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                }
                else
                {
                    wheretextperiod2 = " where GoodReceipt.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                }
            }


            if (!String.IsNullOrEmpty(ProductDivison))
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                }

                if (selecttext != "")
                {
                    selecttext += " ,Division.Description AS [Division] ";
                }
                else
                {
                    selecttext = " Division.Description AS [Division] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,Division.Description ";
                }
                else
                {
                    GroupText = "group by Division.Description ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(ProductDivison))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Division] ";
                    }
                    else
                    {
                        select2Query = " T.[Division] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Division] ";
                    }
                    else
                    {
                        group2Query = "group by T.[Division] ";
                    }
                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,Division.Description AS [Division] ";
                    }
                    else
                    {
                        Subquerytext = " Division.Description AS [Division] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join Division   On T.[Division] = Division.Description  ";
                    //}
                    //else
                    //{
                    //    jointext = " Join Division   On T.[Division] = Division.Description  ";
                    //}


                    count++;
                }
            }

            /////////////// Product Category Start//////////////////////////

            if (!String.IsNullOrEmpty(ProductCategory))
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                }

                if (selecttext != "")
                {
                    selecttext += " ,ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }
                else
                {
                    selecttext = " ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,ProductCategoryMaster.ProductCategory";
                }
                else
                {
                    GroupText = "group by ProductCategoryMaster.ProductCategory";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(ProductCategory))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and ItemMaster.ProductCategory  in (" + ProductCategory.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where ItemMaster.ProductCategory  in (" + ProductCategory.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Product Category] ";
                    }
                    else
                    {
                        select2Query = " T.[Product Category] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Product Category] ";
                    }
                    else
                    {
                        group2Query = "group by T.[Product Category] ";
                    }
                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,ProductCategoryMaster.ProductCategory AS [Product Category ] ";
                    }
                    else
                    {
                        Subquerytext = " ProductCategoryMaster.ProductCategory AS [Product Category] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join ProductCategoryMaster   On T.[Product Category] = ProductCategoryMaster.ProductCategory ";
                    //}
                    //else
                    //{
                    //    jointext = " Join ProductCategoryMaster   On T.[Product Category] = ProductCategoryMaster.ProductCategory  ";
                    //}


                    count++;
                }
            }
            /////////////// Product Category End//////////////////////////
            if (!String.IsNullOrEmpty(ProductDescription))
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                }

                if (selecttext != "")
                {
                    selecttext += " ,ItemMaster.Description AS [Item Description] ";
                }
                else
                {
                    selecttext = " ItemMaster.Description AS [Item Description] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,ItemMaster.Description ";
                }
                else
                {
                    GroupText = "group by ItemMaster.Description ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(ProductDescription))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                    }


                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Item Description] ";
                    }
                    else
                    {
                        select2Query = " T.[Item Description] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Item Description] ";
                    }
                    else
                    {
                        group2Query = "group by T.[Item Description] ";
                    }

                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,ItemMaster.Description AS [Item Description] ";
                    }
                    else
                    {
                        Subquerytext = " ItemMaster.Description AS [Item Description] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join ItemMaster   On T.[Item Description] = ItemMaster.Description  ";
                    //}
                    //else
                    //{
                    //    jointext = " Join ItemMaster   On T.[Item Description] = ItemMaster.Description  ";
                    //}

                    count++;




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
                    wheretext = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                }
                if (selecttext != "")
                {
                    selecttext += " ,RegionMaster.RegionName AS [Region Name] ";
                }
                else
                {
                    selecttext = " RegionMaster.RegionName AS [Region Name] ";
                }


                if (GroupText != "")
                {
                    GroupText += " ,RegionMaster.RegionName";
                }
                else
                {
                    GroupText = "group by RegionMaster.RegionName ";
                }

            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(region))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Region Name] ";
                    }
                    else
                    {
                        select2Query = " T.[Region Name] ";
                    }


                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Region Name]";
                    }
                    else
                    {
                        group2Query = "group by T.[Region Name] ";
                    }
                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,RegionMaster.RegionName AS [Region Name] ";
                    }
                    else
                    {
                        Subquerytext = " RegionMaster.RegionName AS [Region Name] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join RegionMaster  On T.[Region Name] = RegionMaster.RegionName ";
                    //}
                    //else
                    //{
                    //    jointext = " Join RegionMaster  On T.[Region Name] = RegionMaster.RegionName ";
                    //}
                    count++;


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
                if (selecttext != "")
                {
                    selecttext += " ,StateMaster.State AS [State Name] ";
                }
                else
                {
                    selecttext = " StateMaster.State AS [State Name] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,StateMaster.State ";
                }
                else
                {
                    GroupText = "group by StateMaster.State ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(State))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[State Name] ";
                    }
                    else
                    {
                        select2Query = " T.[State Name] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[State Name]  ";
                    }
                    else
                    {
                        group2Query = "group by T.[State Name]  ";
                    }

                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,StateMaster.State AS [State Name]";
                    }
                    else
                    {
                        Subquerytext = " StateMaster.State AS [State Name] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join StateMaster   On T.[State Name] = StateMaster.State ";
                    //}
                    //else
                    //{
                    //    jointext = " Join StateMaster   On T.[State Name] = StateMaster.State ";
                    //}



                    count++;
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

                if (selecttext != "")
                {
                    selecttext += " ,CityMaster.Name AS [City Name] ";
                }
                else
                {
                    selecttext = " CityMaster.Name AS [City Name] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,CityMaster.Name ";
                }
                else
                {
                    GroupText = "group by CityMaster.Name ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(Location))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where CityMaster.CityCode='" + Location.TrimEnd(',') + ") ";
                    }


                    if (select2Query != "")
                    {
                        select2Query += " ,T.[City Name] ";
                    }
                    else
                    {
                        select2Query = " T.[City Name] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " , T.[City Name]  ";
                    }
                    else
                    {
                        group2Query = "group by  T.[City Name]  ";
                    }

                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,CityMaster.Name AS [City Name]";
                    }
                    else
                    {
                        Subquerytext = " CityMaster.Name AS [City Name] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join CityMaster   On T.[City Name] = CityMaster.Name ";
                    //}
                    //else
                    //{
                    //    jointext = " Join CityMaster   On T.[City Name] = CityMaster.Name ";
                    //}


                    count++;
                }
            }

            if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "9" || Designation1 == "14")
            {
                if (!String.IsNullOrEmpty(Dealers))
                {

                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                    }

                    if (selecttext != "")
                    {
                        selecttext += " ,DealerMaster.DealerName AS [Dealer Name] ";
                    }
                    else
                    {
                        selecttext = " DealerMaster.DealerName AS [Dealer Name] ";
                    }

                    if (GroupText != "")
                    {
                        GroupText += " ,DealerMaster.DealerName ";
                    }
                    else
                    {
                        GroupText = "group by DealerMaster.DealerName ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                    }
                }
            }
            if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "9" || Designation1 == "14")
            {
                if (Period2FromDateValue != "" && Period2TodateValue != "")
                {
                    if (!String.IsNullOrEmpty(Dealers))
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretextperiod2 = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                        }

                        if (select2Query != "")
                        {
                            select2Query += " ,T.[Dealer Name] ";
                        }
                        else
                        {
                            select2Query = " T.[Dealer Name] ";
                        }

                        if (group2Query != "")
                        {
                            group2Query += " ,T.[Dealer Name]";
                        }
                        else
                        {
                            group2Query = "group by T.[Dealer Name] ";
                        }

                        if (Subquerytext != "")
                        {
                            Subquerytext += " ,DealerMaster.DealerName AS [Dealer Name] ";
                        }
                        else
                        {
                            Subquerytext = " DealerMaster.DealerName AS [Dealer Name] ";
                        }
                        //if (jointext != "")
                        //{
                        //    jointext += " Join DealerMaster   On T.[Dealer Name] = DealerMaster.DealerName ";
                        //}
                        //else
                        //{
                        //    jointext = " Join DealerMaster   On T.[Dealer Name] = DealerMaster.DealerName ";
                        //}



                        count++;
                    }
                    else
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretextperiod2 = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                        }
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
                        wheretext = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                    }
                    if (selecttext != "")
                    {
                        selecttext += " ,umasm.Name AS [ASM Name] ";
                    }
                    else
                    {
                        selecttext = " umasm.Name AS [ASM Name] ";
                    }

                    if (GroupText != "")
                    {
                        GroupText += " ,umasm.Name ";
                    }
                    else
                    {
                        GroupText = "group by umasm.Name ";
                    }
                }
                if (Period2FromDateValue != "" && Period2TodateValue != "")
                {
                    if (!String.IsNullOrEmpty(Employee))
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += "  and (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                        }
                        else
                        {
                            wheretextperiod2 = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                        }

                        if (select2Query != "")
                        {
                            select2Query += " ,T.[ASM Name] ";
                        }
                        else
                        {
                            select2Query = " T.[ASM Name] ";
                        }

                        if (group2Query != "")
                        {
                            group2Query += " ,T.[ASM Name] ";
                        }
                        else
                        {
                            group2Query = "group by T.[ASM Name] ";
                        }
                        if (Subquerytext != "")
                        {
                            Subquerytext += " ,umasm.Name AS [ASM Name]";
                        }
                        else
                        {
                            Subquerytext = " umasm.Name AS [ASM Name] ";
                        }
                        //if (jointext != "")
                        //{
                        //    jointext += " Join UserMaster umasm  On T.[ASM Name] = umasm.Name ";
                        //}
                        //else
                        //{
                        //    jointext = " Join UserMaster umasm  On T.[ASM Name] = umasm.Name ";
                        //}

                        count++;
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
                        wheretext = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                    }

                    if (selecttext != "")
                    {
                        selecttext += " ,umse_sse.Name AS [SE_SSE Name] ";
                    }
                    else
                    {
                        selecttext = " umse_sse.Name AS [SE_SSE Name] ";
                    }

                    if (GroupText != "")
                    {
                        GroupText += " ,umse_sse.Name ";
                    }
                    else
                    {
                        GroupText = "group by umse_sse.Name ";
                    }
                }

                if (Period2FromDateValue != "" && Period2TodateValue != "")
                {
                    if (!String.IsNullOrEmpty(UserName))
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += "  and (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                        }
                        else
                        {
                            wheretextperiod2 = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                        }

                        if (select2Query != "")
                        {
                            select2Query += " ,T.[SE_SSE Name] ";
                        }
                        else
                        {
                            select2Query = " T.[SE_SSE Name] ";
                        }

                        if (group2Query != "")
                        {
                            group2Query += " ,T.[SE_SSE Name] ";
                        }
                        else
                        {
                            group2Query = "group by T.[SE_SSE Name] ";
                        }

                        if (Subquerytext != "")
                        {
                            Subquerytext += " ,umse_sse.Name AS [SE_SSE Name]";
                        }
                        else
                        {
                            Subquerytext = " umse_sse.Name AS [SE_SSE Name] ";
                        }
                        //if (jointext != "")
                        //{
                        //    jointext += " Join UserMaster umse_sse  On T.[SE_SSE Name] = umse_sse.Name ";
                        //}
                        //else
                        //{
                        //    jointext = " Join UserMaster umse_sse  On T.[SE_SSE Name] = umse_sse.Name ";
                        //}



                        count++;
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


            if (select2Query != "")
            {
                select2Query += " , ";
            }
            else
            {
                select2Query = "";
            }


            if (Subquerytext != "")
            {
                Subquerytext += " , ";
            }
            else
            {
                Subquerytext = "";
            }

            //  if (count != 0)
            {
                if (wheretextperiod2 == "")
                {
                    str = " select " + selecttext + " sum(GoodsReceiptItem.ReceiptQty) as Quantity, " +
                    " sum(case when InvoiceHDR.InvoiceAmount is null then '0' else InvoiceHDR.InvoiceAmount end) as [Value]  " +
                    " from GoodsReceiptItem  " +
                    " left join ItemMaster on ItemMaster.ItemID=GoodsReceiptItem.Itemid  " +
                    " left join Division on Division.ID=ItemMaster.DivisionID  " +
                    " left join GoodReceipt on GoodReceipt.POReceiptID=GoodsReceiptItem.POReceiptID  " +
                    " left join DealerMaster on DealerMaster.DealerID=GoodReceipt.DealerID  " +
                    " left join InvoiceHDR on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo  " +
                    " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateid  " +
                    " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                    " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                    " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                    " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                   @" left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                      left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID     " +
                    " left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory " +
                   wheretext + GroupText;
                }

                else
                {
                    str = @"SELECT " + select2Query + @" Sum(Quantity) as [Period 1 Quantity] , 
                                Sum(Quantity1) as [Period 2 Quantity], SUM(Value) AS [Period 1 Value], SUM(Value1)AS [Period 2 Value]
                                FROM(
                                select  " + Subquerytext + @"
                                 GoodsReceiptItem.ReceiptQty as Quantity, 0 AS Quantity1, (case when InvoiceHDR.InvoiceAmount is null then '0' else InvoiceHDR.InvoiceAmount end) as Value, 0 AS Value1
                                 from GoodsReceiptItem
                                   left join ItemMaster on ItemMaster.ItemID=GoodsReceiptItem.Itemid  
                             left join Division on Division.ID=ItemMaster.DivisionID  
                             left join GoodReceipt on GoodReceipt.POReceiptID=GoodsReceiptItem.POReceiptID  
                             left join DealerMaster on DealerMaster.DealerID=GoodReceipt.DealerID  
                             left join InvoiceHDR on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo  
                             left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateid  
                             left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  
                             left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  
                             left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  
                             left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                              left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID  
                             left Join   ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory 
                                 " + wheretext + @"
                                   UNION ALL
                                select  " + Subquerytext + @" 0 as Quantity,
                                 GoodsReceiptItem.ReceiptQty as Quantity1, 0 as Value, (case when InvoiceHDR.InvoiceAmount is null then '0' else InvoiceHDR.InvoiceAmount end) as Value1
                                 from GoodsReceiptItem
                                                  left join ItemMaster on ItemMaster.ItemID=GoodsReceiptItem.Itemid  
                             left join Division on Division.ID=ItemMaster.DivisionID  
                             left join GoodReceipt on GoodReceipt.POReceiptID=GoodsReceiptItem.POReceiptID  
                             left join DealerMaster on DealerMaster.DealerID=GoodReceipt.DealerID  
                             left join InvoiceHDR on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo  
                             left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateid  
                             left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  
                             left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  
                             left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  
                             left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                              left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID 
                             left Join   ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  
                                 " + wheretextperiod2 + @"
                                      ) T " + jointext + group2Query;
                }
            }




            if (counter == 0)
            {
                if (wheretextperiod2 == "")
                {
                    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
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
                        sumObject = table.Compute("Sum(Value)", "");
                        a = Convert.ToDecimal(sumObject);

                        object sumObject1;
                        decimal a1;
                        sumObject1 = table.Compute("Sum(Quantity)", "");
                        a1 = Convert.ToDecimal(sumObject1);

                        output = a.ToString("#,##0.##") + "#$#" + a1.ToString("#,##0.##");

                    }
                }
                else
                {
                    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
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
                        sumObject = table.Compute("Sum([Period 1 Value])", "");
                        a = Convert.ToDecimal(sumObject);

                        object sumObject1;
                        decimal
                            a1;
                        sumObject1 = table.Compute("Sum([Period 1 Quantity])", "");
                        a1 = Convert.ToDecimal(sumObject1);

                        object sumObject2;
                        decimal c;
                        sumObject2 = table.Compute("Sum([Period 2 Value])", "");
                        c = Convert.ToDecimal(sumObject2);


                        object sumObject3;
                        decimal d;
                        sumObject3 = table.Compute("Sum([Period 2 Quantity])", "");
                        d = Convert.ToDecimal(sumObject3);

                        object sumObject4;
                        decimal e;
                        string growth = "";
                        decimal x;
                        if (a1 != 0)
                        {
                            // x = ((a1 - d) / a1) * 100;
                            x = ((d / a1) - 1) * 100;
                            growth = x.ToString();
                        }
                        else
                        {
                            x = 0;
                            growth = x.ToString();
                        }
                        sumObject4 = growth;
                        e = Convert.ToDecimal(sumObject4);



                        object sumObject5;
                        decimal f;
                        string growth1 = "";
                        decimal x1;
                        if (a != 0)
                        {
                            //  x1 = ((a - c) / a) * 100;
                            x1 = ((c / a) - 1) * 100;
                            growth1 = x1.ToString();
                        }
                        else
                        {
                            x1 = 0;
                            growth1 = x1.ToString();
                        }
                        sumObject5 = growth1;
                        f = Convert.ToDecimal(sumObject5);

                        output = a.ToString("#,##0.##") + "#$#" + a1.ToString("#,##0.##") + "#$#" + c.ToString("#,##0.##") + "#$#" + d.ToString("#,##0.##") + "#$#" + e.ToString("#,##0.##") + "#$#" + f.ToString("#,##0.##");

                    }
                }

            }
            return output;
        }

        [WebMethod]
        public static string FilterValuesforInvoice(string FromDateValue, string TodateValue, string Period2FromDateValue, string Period2TodateValue, string ProductDivison, string ProductDescription,
            string region, string State, string Location, string Dealers, string Designation, string Designation1, string Employee, string Employee1, string UserName, string ProductCategory)
        {
            int count = 0;
            int counter = 0;
            string str = "";
            string wheretext = ""; string output = "";
            string wheretextperiod2 = "";
            string GroupText = "";
            string Subquerytext = "";
            string selecttext = "";
            string select2Query = "";
            string group2Query = "";
            string jointext = "";

            if (FromDateValue != "" && TodateValue != "")
            {

                if (wheretext != "")
                {
                    wheretext = " and idhr.InvoiceDate between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                }
                else
                {
                    wheretext = " where idhr.InvoiceDate between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                }
            }

            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {

                if (wheretextperiod2 != "")
                {
                    wheretextperiod2 = " and idhr.InvoiceDate between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                }
                else
                {
                    wheretextperiod2 = " where idhr.InvoiceDate between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                }
            }
            if (!String.IsNullOrEmpty(ProductDivison))
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                }

                if (selecttext != "")
                {
                    selecttext += " ,Division.Description AS [Division] ";
                }
                else
                {
                    selecttext = " Division.Description AS [Division] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,Division.Description ";
                }
                else
                {
                    GroupText = "group by Division.Description ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(ProductDivison))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Division] ";
                    }
                    else
                    {
                        select2Query = " T.[Division] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Division] ";
                    }
                    else
                    {
                        group2Query = "group by T.[Division] ";
                    }
                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,Division.Description AS [Division] ";
                    }
                    else
                    {
                        Subquerytext = " Division.Description AS [Division] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join Division   On T.[Division] = Division.Description  ";
                    //}
                    //else
                    //{
                    //    jointext = " Join Division   On T.[Division] = Division.Description  ";
                    //}


                    count++;
                }
            }

            /////////////// Product Category Start//////////////////////////

            if (!String.IsNullOrEmpty(ProductCategory))
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                }

                if (selecttext != "")
                {
                    selecttext += " ,ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }
                else
                {
                    selecttext = " ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,ProductCategoryMaster.ProductCategory";
                }
                else
                {
                    GroupText = "group by ProductCategoryMaster.ProductCategory";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(ProductCategory))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and ItemMaster.ProductCategory  in (" + ProductCategory.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where ItemMaster.ProductCategory  in (" + ProductCategory.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Product Category] ";
                    }
                    else
                    {
                        select2Query = " T.[Product Category] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Product Category] ";
                    }
                    else
                    {
                        group2Query = "group by T.[Product Category] ";
                    }
                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,ProductCategoryMaster.ProductCategory AS [Product Category ] ";
                    }
                    else
                    {
                        Subquerytext = " ProductCategoryMaster.ProductCategory AS [Product Category] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join ProductCategoryMaster   On T.[Product Category] = ProductCategoryMaster.ProductCategory ";
                    //}
                    //else
                    //{
                    //    jointext = " Join ProductCategoryMaster   On T.[Product Category] = ProductCategoryMaster.ProductCategory  ";
                    //}


                    count++;
                }
            }
            /////////////// Product Category End//////////////////////////
            if (!String.IsNullOrEmpty(ProductDescription))
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                }

                if (selecttext != "")
                {
                    selecttext += " ,ItemMaster.Description AS [Item Description] ";
                }
                else
                {
                    selecttext = " ItemMaster.Description AS [Item Description] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,ItemMaster.Description ";
                }
                else
                {
                    GroupText = "group by ItemMaster.Description ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(ProductDescription))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                    }


                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Item Description] ";
                    }
                    else
                    {
                        select2Query = " T.[Item Description] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Item Description] ";
                    }
                    else
                    {
                        group2Query = "group by T.[Item Description] ";
                    }

                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,ItemMaster.Description AS [Item Description] ";
                    }
                    else
                    {
                        Subquerytext = " ItemMaster.Description AS [Item Description] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join ItemMaster   On T.[Item Description] = ItemMaster.Description  ";
                    //}
                    //else
                    //{
                    //    jointext = " Join ItemMaster   On T.[Item Description] = ItemMaster.Description  ";
                    //}

                    count++;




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
                    wheretext = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                }
                if (selecttext != "")
                {
                    selecttext += " ,RegionMaster.RegionName AS [Region Name] ";
                }
                else
                {
                    selecttext = " RegionMaster.RegionName AS [Region Name] ";
                }


                if (GroupText != "")
                {
                    GroupText += " ,RegionMaster.RegionName";
                }
                else
                {
                    GroupText = "group by RegionMaster.RegionName ";
                }

            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(region))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[Region Name] ";
                    }
                    else
                    {
                        select2Query = " T.[Region Name] ";
                    }


                    if (group2Query != "")
                    {
                        group2Query += " ,T.[Region Name]";
                    }
                    else
                    {
                        group2Query = "group by T.[Region Name] ";
                    }
                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,RegionMaster.RegionName AS [Region Name] ";
                    }
                    else
                    {
                        Subquerytext = " RegionMaster.RegionName AS [Region Name] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join RegionMaster  On T.[Region Name] = RegionMaster.RegionName ";
                    //}
                    //else
                    //{
                    //    jointext = " Join RegionMaster  On T.[Region Name] = RegionMaster.RegionName ";
                    //}
                    count++;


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
                if (selecttext != "")
                {
                    selecttext += " ,StateMaster.State AS [State Name] ";
                }
                else
                {
                    selecttext = " StateMaster.State AS [State Name] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,StateMaster.State ";
                }
                else
                {
                    GroupText = "group by StateMaster.State ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(State))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                    }

                    if (select2Query != "")
                    {
                        select2Query += " ,T.[State Name] ";
                    }
                    else
                    {
                        select2Query = " T.[State Name] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " ,T.[State Name]  ";
                    }
                    else
                    {
                        group2Query = "group by T.[State Name]  ";
                    }

                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,StateMaster.State AS [State Name]";
                    }
                    else
                    {
                        Subquerytext = " StateMaster.State AS [State Name] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join StateMaster   On T.[State Name] = StateMaster.State ";
                    //}
                    //else
                    //{
                    //    jointext = " Join StateMaster   On T.[State Name] = StateMaster.State ";
                    //}



                    count++;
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

                if (selecttext != "")
                {
                    selecttext += " ,CityMaster.Name AS [City Name] ";
                }
                else
                {
                    selecttext = " CityMaster.Name AS [City Name] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,CityMaster.Name ";
                }
                else
                {
                    GroupText = "group by CityMaster.Name ";
                }
            }
            if (Period2FromDateValue != "" && Period2TodateValue != "")
            {
                if (!String.IsNullOrEmpty(Location))
                {
                    if (wheretextperiod2 != "")
                    {
                        wheretextperiod2 += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretextperiod2 = " where CityMaster.CityCode='" + Location.TrimEnd(',') + ") ";
                    }


                    if (select2Query != "")
                    {
                        select2Query += " ,T.[City Name] ";
                    }
                    else
                    {
                        select2Query = " T.[City Name] ";
                    }

                    if (group2Query != "")
                    {
                        group2Query += " , T.[City Name]  ";
                    }
                    else
                    {
                        group2Query = "group by  T.[City Name]  ";
                    }

                    if (Subquerytext != "")
                    {
                        Subquerytext += " ,CityMaster.Name AS [City Name]";
                    }
                    else
                    {
                        Subquerytext = " CityMaster.Name AS [City Name] ";
                    }
                    //if (jointext != "")
                    //{
                    //    jointext += " Join CityMaster   On T.[City Name] = CityMaster.Name ";
                    //}
                    //else
                    //{
                    //    jointext = " Join CityMaster   On T.[City Name] = CityMaster.Name ";
                    //}


                    count++;
                }
            }

            if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "9" || Designation1 == "14")
            {
                if (!String.IsNullOrEmpty(Dealers))
                {

                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                    }

                    if (selecttext != "")
                    {
                        selecttext += " ,DealerMaster.DealerName AS [Dealer Name] ";
                    }
                    else
                    {
                        selecttext = " DealerMaster.DealerName AS [Dealer Name] ";
                    }

                    if (GroupText != "")
                    {
                        GroupText += " ,DealerMaster.DealerName ";
                    }
                    else
                    {
                        GroupText = "group by DealerMaster.DealerName ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                    }
                }
            }
            if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "9" || Designation1 == "14")
            {
                if (Period2FromDateValue != "" && Period2TodateValue != "")
                {
                    if (!String.IsNullOrEmpty(Dealers))
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretextperiod2 = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                        }

                        if (select2Query != "")
                        {
                            select2Query += " ,T.[Dealer Name] ";
                        }
                        else
                        {
                            select2Query = " T.[Dealer Name] ";
                        }

                        if (group2Query != "")
                        {
                            group2Query += " ,T.[Dealer Name]";
                        }
                        else
                        {
                            group2Query = "group by T.[Dealer Name] ";
                        }

                        if (Subquerytext != "")
                        {
                            Subquerytext += " ,DealerMaster.DealerName AS [Dealer Name] ";
                        }
                        else
                        {
                            Subquerytext = " DealerMaster.DealerName AS [Dealer Name] ";
                        }
                        //if (jointext != "")
                        //{
                        //    jointext += " Join DealerMaster   On T.[Dealer Name] = DealerMaster.DealerName ";
                        //}
                        //else
                        //{
                        //    jointext = " Join DealerMaster   On T.[Dealer Name] = DealerMaster.DealerName ";
                        //}



                        count++;
                    }
                    else
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretextperiod2 = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                        }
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
                        wheretext = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                    }
                    if (selecttext != "")
                    {
                        selecttext += " ,umasm.Name AS [ASM Name] ";
                    }
                    else
                    {
                        selecttext = " umasm.Name AS [ASM Name] ";
                    }

                    if (GroupText != "")
                    {
                        GroupText += " ,umasm.Name ";
                    }
                    else
                    {
                        GroupText = "group by umasm.Name ";
                    }
                }
                if (Period2FromDateValue != "" && Period2TodateValue != "")
                {
                    if (!String.IsNullOrEmpty(Employee))
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += "  and (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                        }
                        else
                        {
                            wheretextperiod2 = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                        }

                        if (select2Query != "")
                        {
                            select2Query += " ,T.[ASM Name] ";
                        }
                        else
                        {
                            select2Query = " T.[ASM Name] ";
                        }

                        if (group2Query != "")
                        {
                            group2Query += " ,T.[ASM Name] ";
                        }
                        else
                        {
                            group2Query = "group by T.[ASM Name] ";
                        }
                        if (Subquerytext != "")
                        {
                            Subquerytext += " ,umasm.Name AS [ASM Name]";
                        }
                        else
                        {
                            Subquerytext = " umasm.Name AS [ASM Name] ";
                        }
                        //if (jointext != "")
                        //{
                        //    jointext += " Join UserMaster umasm  On T.[ASM Name] = umasm.Name ";
                        //}
                        //else
                        //{
                        //    jointext = " Join UserMaster umasm  On T.[ASM Name] = umasm.Name ";
                        //}

                        count++;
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
                        wheretext = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                    }

                    if (selecttext != "")
                    {
                        selecttext += " ,umse_sse.Name AS [SE_SSE Name] ";
                    }
                    else
                    {
                        selecttext = " umse_sse.Name AS [SE_SSE Name] ";
                    }

                    if (GroupText != "")
                    {
                        GroupText += " ,umse_sse.Name ";
                    }
                    else
                    {
                        GroupText = "group by umse_sse.Name ";
                    }
                }

                if (Period2FromDateValue != "" && Period2TodateValue != "")
                {
                    if (!String.IsNullOrEmpty(UserName))
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += "  and (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                        }
                        else
                        {
                            wheretextperiod2 = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                        }

                        if (select2Query != "")
                        {
                            select2Query += " ,T.[SE_SSE Name] ";
                        }
                        else
                        {
                            select2Query = " T.[SE_SSE Name] ";
                        }

                        if (group2Query != "")
                        {
                            group2Query += " ,T.[SE_SSE Name] ";
                        }
                        else
                        {
                            group2Query = "group by T.[SE_SSE Name] ";
                        }

                        if (Subquerytext != "")
                        {
                            Subquerytext += " ,umse_sse.Name AS [SE_SSE Name]";
                        }
                        else
                        {
                            Subquerytext = " umse_sse.Name AS [SE_SSE Name] ";
                        }
                        //if (jointext != "")
                        //{
                        //    jointext += " Join UserMaster umse_sse  On T.[SE_SSE Name] = umse_sse.Name ";
                        //}
                        //else
                        //{
                        //    jointext = " Join UserMaster umse_sse  On T.[SE_SSE Name] = umse_sse.Name ";
                        //}



                        count++;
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


            if (select2Query != "")
            {
                select2Query += " , ";
            }
            else
            {
                select2Query = "";
            }


            if (Subquerytext != "")
            {
                Subquerytext += " , ";
            }
            else
            {
                Subquerytext = "";
            }

            //  if (count != 0)
            {
                if (wheretextperiod2 == "")
                {
                    str = " select " + selecttext + " sum(idm.InvoiceQty) as [Quantity] ,sum(idhr.InvoiceAmount) as [Value]  " +
              " from InvoiceDetailMaster idm  " +
              " left join InvoiceHDR idhr on idhr.InvoiceID=idm.InvoiceID  " +
              " left join ItemMaster on ItemMaster.ItemNo=idm.ItemID  " +
              " left join Division on Division.ID=ItemMaster.DivisionID  " +
              " left join DealerMaster on DealerMaster.Dealer_SAP_ID=idhr.Payer  " +
              " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
              " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
              " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
              " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
              " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
              @" left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID    " +
              " left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory " +
               wheretext + GroupText;
                }

                else
                {
                    str = @"SELECT " + select2Query + @" Sum(Quantity) as [Period 1 Quantity] , 
                                Sum(Quantity1) as [Period 2 Quantity], SUM(Value) AS [Period 1 Value], SUM(Value1)AS [Period 2 Value]
                                FROM(
                                select  " + Subquerytext + @"
                                 idm.InvoiceQty as Quantity, 0 AS Quantity1, idhr.InvoiceAmount as Value, 0 AS Value1
                                 from InvoiceDetailMaster idm 
                                   left join InvoiceHDR idhr on idhr.InvoiceID=idm.InvoiceID  
                                  left join ItemMaster on ItemMaster.ItemNo=idm.ItemID  
                                  left join Division on Division.ID=ItemMaster.DivisionID  
                                   left join DealerMaster on DealerMaster.Dealer_SAP_ID=idhr.Payer  
                                   left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  
                                   left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  
                                   left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  
                                   left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  
                                   left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                                    left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID   
                                   left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory
                                 " + wheretext + @"
                                   UNION ALL
                                select  " + Subquerytext + @" 0 as Quantity,
                                 idm.InvoiceQty as Quantity1, 0 as Value, idhr.InvoiceAmount as Value1
                                 from InvoiceDetailMaster idm 
                                 left join InvoiceHDR idhr on idhr.InvoiceID=idm.InvoiceID  
                                  left join ItemMaster on ItemMaster.ItemNo=idm.ItemID  
                                  left join Division on Division.ID=ItemMaster.DivisionID  
                                   left join DealerMaster on DealerMaster.Dealer_SAP_ID=idhr.Payer  
                                   left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  
                                   left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  
                                   left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  
                                   left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  
                                   left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                                    left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID 
                                   left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  
                                 " + wheretextperiod2 + @"
                                      ) T " + jointext + group2Query;
                }


            }



            if (counter == 0)
            {
                if (wheretextperiod2 == "")
                {
                    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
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
                        sumObject = table.Compute("Sum(Value)", "");
                        a = Convert.ToDecimal(sumObject);

                        object sumObject1;
                        decimal a1;
                        sumObject1 = table.Compute("Sum(Quantity)", "");
                        a1 = Convert.ToDecimal(sumObject1);



                        output = a.ToString("#,##0.##") + "#$#" + a1.ToString("#,##0.##");

                    }
                }
                else
                {
                    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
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
                        sumObject = table.Compute("Sum([Period 1 Value])", "");
                        a = Convert.ToDecimal(sumObject);

                        object sumObject1;
                        decimal a1;
                        sumObject1 = table.Compute("Sum([Period 1 Quantity])", "");
                        a1 = Convert.ToDecimal(sumObject1);

                        object sumObject2;
                        decimal c;
                        sumObject2 = table.Compute("Sum([Period 2 Value])", "");
                        c = Convert.ToDecimal(sumObject2);


                        object sumObject3;
                        decimal d;
                        sumObject3 = table.Compute("Sum([Period 2 Quantity])", "");
                        d = Convert.ToDecimal(sumObject3);

                        object sumObject4;
                        decimal e;
                        string growth = "";
                        decimal x;
                        if (a1 != 0)
                        {
                            // x = ((a1 - d) / a1) * 100;
                            x = ((d / a1) - 1) * 100;
                            growth = x.ToString();
                        }
                        else
                        {
                            x = 0;
                            growth = x.ToString();
                        }
                        sumObject4 = growth;
                        e = Convert.ToDecimal(sumObject4);



                        object sumObject5;
                        decimal f;
                        string growth1 = "";
                        decimal x1;
                        if (a != 0)
                        {
                            //  x1 = ((a - c) / a) * 100;
                            x1 = ((c / a) - 1) * 100;
                            growth1 = x1.ToString();
                        }
                        else
                        {
                            x1 = 0;
                            growth1 = x1.ToString();
                        }
                        sumObject5 = growth1;
                        f = Convert.ToDecimal(sumObject5);

                        output = a.ToString("#,##0.##") + "#$#" + a1.ToString("#,##0.##") + "#$#" + c.ToString("#,##0.##") + "#$#" + d.ToString("#,##0.##") + "#$#" + e.ToString("#,##0.##") + "#$#" + f.ToString("#,##0.##");
                    }
                }

            }
            return output;

        }
        #endregion

        #region View  
        [WebMethod]
        public static string BindGridview(string DocumentType, string FromDateValue, string TodateValue, string Period2FromDateValue, string Period2TodateValue, string ProductDivison, string ProductDescription,
            string region, string State, string Location, string Dealers, string Designation, string Designation1, string Employee, string Employee1, string UserName, string GridType
            , string chkRegion, string chkASM, string chkSE_SSE, string chkstate, string chklocation, string chkDistributorName, string chkproductDivion, string chkmaterialdescription, string chkproductCategory, string ProductCategory, int FromRowCount)
        {
            string wheretext = "";
            string Query = "";
            string selecttext = "";
            string GroupText = "";

            string group2text = "";
            string OrderBytext = "";
            string OrderBy2text = "";
            int count = 0;
            string html = "";
            string Subquerytext = "";

            string selectQuery2 = "";
            //    string jointext = "";
            string wheretextperiod2 = ""; // for period 2
            if (chkRegion == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,RegionMaster.RegionName AS [Region Name] ";
                }
                else
                {
                    selecttext = " RegionMaster.RegionName AS [Region Name] ";
                }

                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[Region Name] ";
                }
                else
                {
                    selectQuery2 = " T.[Region Name] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[Region Name]";
                }
                else
                {
                    group2text = "group by T.[Region Name] ";
                }

                if (OrderBy2text != "")
                {
                    OrderBy2text += " ,T.[Region Name]";
                }
                else
                {
                    OrderBy2text = "order  by T.[Region Name] ";
                }
                if (GroupText != "")
                {
                    GroupText += " ,RegionMaster.RegionName";
                }
                else
                {
                    GroupText = "group by RegionMaster.RegionName ";
                }
                if (OrderBytext != "")
                {
                    OrderBytext += " ,RegionMaster.RegionName";
                }
                else
                {
                    OrderBytext = "order  by RegionMaster.RegionName ";
                }
                if (Subquerytext != "")
                {
                    Subquerytext += " ,RegionMaster.RegionName AS [Region Name] ";
                }
                else
                {
                    Subquerytext = " RegionMaster.RegionName AS [Region Name] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join RegionMaster  On T.[Region Name] = RegionMaster.RegionName ";
                //}
                //else
                //{
                //    jointext = " Join RegionMaster  On T.[Region Name] = RegionMaster.RegionName ";
                //}
                count++;
            }

            if (chkASM == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,umasm.Name AS [ASM Name] ";
                }
                else
                {
                    selecttext = " umasm.Name AS [ASM Name] ";
                }

                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[ASM Name] ";
                }
                else
                {
                    selectQuery2 = " T.[ASM Name] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[ASM Name] ";
                }
                else
                {
                    group2text = "group by T.[ASM Name] ";
                }
                if (OrderBy2text != "")
                {
                    OrderBy2text += "  ,T.[ASM Name]";
                }
                else
                {
                    OrderBy2text = "order  by  T.[ASM Name] ";
                }
                if (GroupText != "")
                {
                    GroupText += " ,umasm.Name ";
                }
                else
                {
                    GroupText = "group by umasm.Name ";
                }

                if (OrderBytext != "")
                {
                    OrderBytext += ",umasm.Name ";
                }
                else
                {
                    OrderBytext = "order  by umasm.Name  ";
                }
                if (Subquerytext != "")
                {
                    Subquerytext += " ,umasm.Name AS [ASM Name]";
                }
                else
                {
                    Subquerytext = " umasm.Name AS [ASM Name] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join UserMaster umasm  On T.[ASM Name] = umasm.Name ";
                //}
                //else
                //{
                //    jointext = " Join UserMaster umasm  On T.[ASM Name] = umasm.Name ";
                //}
                count++;
            }

            if (chkSE_SSE == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,umse_sse.Name AS [SE_SSE Name] ";
                }
                else
                {
                    selecttext = " umse_sse.Name AS [SE_SSE Name] ";
                }

                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[SE_SSE Name] ";
                }
                else
                {
                    selectQuery2 = " T.[SE_SSE Name] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[SE_SSE Name] ";
                }
                else
                {
                    group2text = "group by T.[SE_SSE Name] ";
                }

                if (OrderBy2text != "")
                {
                    OrderBy2text += " ,T.[SE_SSE Name] ";
                }
                else
                {
                    OrderBy2text = "order  by T.[SE_SSE Name] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,umse_sse.Name ";
                }
                else
                {
                    GroupText = "group by umse_sse.Name ";
                }
                if (OrderBytext != "")
                {
                    OrderBytext += " ,umse_sse.Name";
                }
                else
                {
                    OrderBytext = "order  by umse_sse.Name";
                }

                if (Subquerytext != "")
                {
                    Subquerytext += " ,umse_sse.Name AS [SE_SSE Name]";
                }
                else
                {
                    Subquerytext = " umse_sse.Name AS [SE_SSE Name] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join UserMaster umse_sse  On T.[SE_SSE Name] = umse_sse.Name ";
                //}
                //else
                //{
                //    jointext = " Join UserMaster umse_sse  On T.[SE_SSE Name] = umse_sse.Name ";
                //}
                count++;
            }

            if (chkstate == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,StateMaster.State AS [State Name] ";
                }
                else
                {
                    selecttext = " StateMaster.State AS [State Name] ";
                }

                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[State Name] ";
                }
                else
                {
                    selectQuery2 = " T.[State Name] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[State Name] ";
                }
                else
                {
                    group2text = "group by T.[State Name] ";
                }
                if (OrderBy2text != "")
                {
                    OrderBy2text += " ,T.[State Name]";
                }
                else
                {
                    OrderBy2text = "order  by T.[State Name] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,StateMaster.State ";
                }
                else
                {
                    GroupText = "group by StateMaster.State ";
                }

                if (OrderBytext != "")
                {
                    OrderBytext += " ,StateMaster.State ";
                }
                else
                {
                    OrderBytext = "order  by StateMaster.State";
                }
                if (Subquerytext != "")
                {
                    Subquerytext += " ,StateMaster.State AS [State Name]";
                }
                else
                {
                    Subquerytext = " StateMaster.State AS [State Name] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join StateMaster   On T.[State Name] = StateMaster.State ";
                //}
                //else
                //{
                //    jointext = " Join StateMaster   On T.[State Name] = StateMaster.State ";
                //}
                count++;
            }

            if (chklocation == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,CityMaster.Name AS [City Name] ";
                }
                else
                {
                    selecttext = " CityMaster.Name AS [City Name] ";
                }

                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[City Name] ";
                }
                else
                {
                    selectQuery2 = " T.[City Name] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[City Name] ";
                }
                else
                {
                    group2text = "group by T.[City Name] ";
                }

                if (OrderBy2text != "")
                {
                    OrderBy2text += " ,T.[City Name]";
                }
                else
                {
                    OrderBy2text = "order  by T.[City Name] ";
                }
                if (GroupText != "")
                {
                    GroupText += " ,CityMaster.Name ";
                }
                else
                {
                    GroupText = "group by CityMaster.Name ";
                }

                if (OrderBytext != "")
                {
                    OrderBytext += " ,CityMaster.Name ";
                }
                else
                {
                    OrderBytext = "order  by CityMaster.Name ";
                }
                if (Subquerytext != "")
                {
                    Subquerytext += " ,CityMaster.Name AS [City Name]";
                }
                else
                {
                    Subquerytext = " CityMaster.Name AS [City Name] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join CityMaster   On T.[City Name] = CityMaster.Name ";
                //}
                //else
                //{
                //    jointext = " Join CityMaster   On T.[City Name] = CityMaster.Name ";
                //}
                count++;
            }


            if (chkDistributorName == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,DealerMaster.DealerName AS [Dealer Name] ";
                }
                else
                {
                    selecttext = " DealerMaster.DealerName AS [Dealer Name] ";
                }

                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[Dealer Name] ";
                }
                else
                {
                    selectQuery2 = " T.[Dealer Name] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[Dealer Name] ";
                }
                else
                {
                    group2text = "group by T.[Dealer Name] ";
                }

                if (OrderBy2text != "")
                {
                    OrderBy2text += " ,T.[Dealer Name] ";
                }
                else
                {
                    OrderBy2text = "order  by T.[Dealer Name] ";
                }
                if (GroupText != "")
                {
                    GroupText += " ,DealerMaster.DealerName ";
                }
                else
                {
                    GroupText = "group by DealerMaster.DealerName ";
                }

                if (OrderBytext != "")
                {
                    OrderBytext += " ,DealerMaster.DealerName ";
                }
                else
                {
                    OrderBytext = "order  by DealerMaster.DealerName ";
                }
                if (Subquerytext != "")
                {
                    Subquerytext += " ,DealerMaster.DealerName AS [Dealer Name] ";
                }
                else
                {
                    Subquerytext = " DealerMaster.DealerName AS [Dealer Name] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join DealerMaster   On T.[Dealer Name] = DealerMaster.DealerName ";
                //}
                //else
                //{
                //    jointext = " Join DealerMaster   On T.[Dealer Name] = DealerMaster.DealerName ";
                //}
                count++;
            }

            if (chkproductDivion == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,Division.Description AS [Division] ";
                }
                else
                {
                    selecttext = " Division.Description AS [Division] ";
                }
                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[Division] ";
                }
                else
                {
                    selectQuery2 = " T.[Division] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[Division] ";
                }
                else
                {
                    group2text = "group by T.[Division] ";
                }

                if (OrderBy2text != "")
                {
                    OrderBy2text += " ,T.[Division]";
                }
                else
                {
                    OrderBy2text = "order  by T.[Division] ";
                }
                if (GroupText != "")
                {
                    GroupText += " ,Division.Description ";
                }
                else
                {
                    GroupText = "group by Division.Description ";
                }

                if (OrderBytext != "")
                {
                    OrderBytext += " ,Division.Description ";
                }
                else
                {
                    OrderBytext = "order  by Division.Description ";
                }
                if (Subquerytext != "")
                {
                    Subquerytext += " ,Division.Description AS [Division] ";
                }
                else
                {
                    Subquerytext = " Division.Description AS [Division] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join Division   On T.[Division] = Division.Description  ";
                //}
                //else
                //{
                //    jointext = " Join Division   On T.[Division] = Division.Description  ";
                //}
                count++;
            }
            /////////////////// Product Category Start////////////////////////

            if (chkproductCategory == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }
                else
                {
                    selecttext = " ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }
                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[Product Category] ";
                }
                else
                {
                    selectQuery2 = " T.[Product Category] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[Product Category] ";
                }
                else
                {
                    group2text = "group by T.[Product Category] ";
                }

                if (OrderBy2text != "")
                {
                    OrderBy2text += " ,T.[Product Category]";
                }
                else
                {
                    OrderBy2text = "order  by T.[Product Category] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,ProductCategoryMaster.ProductCategory ";
                }
                else
                {
                    GroupText = "group by ProductCategoryMaster.ProductCategory ";
                }

                if (OrderBytext != "")
                {
                    OrderBytext += " ,ProductCategoryMaster.ProductCategory ";
                }
                else
                {
                    OrderBytext = "order  by ProductCategoryMaster.ProductCategory ";
                }
                if (Subquerytext != "")
                {
                    Subquerytext += " ,ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }
                else
                {
                    Subquerytext = " ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join Division   On T.[Division] = Division.Description  ";
                //}
                //else
                //{
                //    jointext = " Join Division   On T.[Division] = Division.Description  ";
                //}
                count++;
            }
            /////////////////// Product Category End//////////////////////////
            if (chkmaterialdescription == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,ItemMaster.Description AS [Item Description] ";
                }
                else
                {
                    selecttext = " ItemMaster.Description AS [Item Description] ";
                }

                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[Item Description] ";
                }
                else
                {
                    selectQuery2 = " T.[Item Description] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[Item Description] ";
                }
                else
                {
                    group2text = "group by T.[Item Description] ";
                }

                if (OrderBy2text != "")
                {
                    OrderBy2text += " ,T.[Item Description]";
                }
                else
                {
                    OrderBy2text = "order  by T.[Item Description] ";
                }


                if (GroupText != "")
                {
                    GroupText += " ,ItemMaster.Description ";
                }
                else
                {
                    GroupText = "group by ItemMaster.Description ";
                }

                if (OrderBytext != "")
                {
                    OrderBytext += " ,ItemMaster.Description ";
                }
                else
                {
                    OrderBytext = "order  by ItemMaster.Description  ";
                }

                if (Subquerytext != "")
                {
                    Subquerytext += " ,ItemMaster.Description AS [Item Description] ";
                }
                else
                {
                    Subquerytext = " ItemMaster.Description AS [Item Description] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join ItemMaster   On T.[Item Description] = ItemMaster.Description  ";
                //}
                //else
                //{
                //    jointext = " Join ItemMaster   On T.[Item Description] = ItemMaster.Description  ";
                //}

                count++;
            }

            if (selecttext != "")
            {
                selecttext += " , ";
            }
            else
            {
                selecttext = "";
            }

            if (Subquerytext != "")
            {
                Subquerytext += " , ";
            }
            else
            {
                Subquerytext = "";
            }

            if (selectQuery2 != "")
            {
                selectQuery2 += " , ";
            }
            else
            {
                selectQuery2 = "";
            }


            switch (DocumentType)
            {

                case "1":

                    string table = "";

                    if (FromDateValue != "" && TodateValue != "")
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                        else
                        {
                            wheretext = " where PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                    }

                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += " and PurchaseOrder.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                        else
                        {
                            wheretextperiod2 += " where PurchaseOrder.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }

                    }
                    if (!String.IsNullOrEmpty(ProductDivison))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDivison))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                        }
                    }

                    if (!String.IsNullOrEmpty(ProductCategory))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductCategory))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDescription))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(region))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(State))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(Location))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where CityMaster.CityCode='" + Location.TrimEnd(',') + ") ";
                            }
                        }
                    }
                    if (Designation1 == "2" || Designation1 == "4" || Designation1 == "5" || Designation1 == "7" || Designation1 == "9" || Designation1 == "14")
                    {
                        if (!String.IsNullOrEmpty(Dealers))
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                        }
                        else
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                        }

                    }


                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                        {
                            if (!String.IsNullOrEmpty(Dealers))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                            }
                            else
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
                            }
                        }
                        //elseif
                        //{
                        //    if (wheretextperiod2 != "")
                        //    {
                        //        wheretextperiod2 += " and DealerMaster.DealerID in (cook) ";
                        //    }
                        //    else
                        //    {
                        //        wheretextperiod2 = " where DealerMaster.DealerID in (cook) ";
                        //    }
                        //}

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
                                wheretext = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(Employee))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(UserName))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                            }
                        }

                    }
                    if (count != 0)
                    {
                        if (wheretextperiod2 == "")
                        {
                            Query = " select " + selecttext +
                         "   dbo.udf_NumberToCurrency (sum(Qty),'IND')   as Quantity," +
                         "  dbo.udf_NumberToCurrency (sum(POItemPriceDLT.SubtotalQty),'IND')  as Value  from PurchaseOrderItem  " +
                         " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID  " +
                         " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID  " +
                         " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                         " left join CityMaster on DealerMaster.DealerCity=CityMaster.CityCode and DealerMaster.RegionStateID=CityMaster.RegionCode  " +
                         " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
                         " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
                         " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID  " +
                         " left join POItemPriceDLT on PurchaseOrderItem.POItemID=POItemPriceDLT.POItemID  " +
                         " left join Division on Division.ID=ItemMaster.DivisionID  " +
                        " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                         @"  left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                            left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID " +
                         //" left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID  " +
                         " left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  " +
                        wheretext
                          + GroupText + OrderBytext + @" OFFSET " + FromRowCount + " ROWS FETCH NEXT 10 ROWS ONLY";
                        }

                        else
                        {
                            Query = @"SELECT " + selectQuery2 + @" dbo.udf_NumberToCurrency (Sum(Quantity),'IND') as [Period 1 Quantity] , 
                                dbo.udf_NumberToCurrency (Sum(Quantity1),'IND') as [Period 2 Quantity], convert(varchar,convert(decimal(18,2),(select case when  SUM(Quantity)= Sum(Quantity1) then '0'
 when SUM(Quantity)<>'0' then ((Sum(Quantity1)/SUM(Quantity)-1) * 100)
 when SUM(Quantity)='0' then null
 when  SUM(Quantity)= Sum(Quantity1) then '0' end))) +'%' as [Quantity Growth],dbo.udf_NumberToCurrency (SUM(Value),'IND') AS [Period 1 Value],
                               dbo.udf_NumberToCurrency (SUM(Value1),'IND') AS [Period 2 Value],convert(varchar,convert(decimal(18,2),(select case when  SUM(Value)= Sum(Value1) then '0'
 when SUM(Value)<>'0' then ((SUM(Value1)/SUM(Value)-1) * 100)
 when SUM(Value)='0' then null end))) +'%' as [Value Growth]
                                FROM(
                                select  " + Subquerytext + @"
                                 Qty as Quantity, 0 AS Quantity1, POItemPriceDLT.SubtotalQty as Value, 0 AS Value1
                                 from PurchaseOrderItem
                                 left join PurchaseOrder on PurchaseOrderItem.POID = PurchaseOrder.POID
                                 left
                                 join POItemPriceDLT on PurchaseOrderItem.POItemID = POItemPriceDLT.POItemID

                                left
                                 join DealerMaster on DealerMaster.DealerID = PurchaseOrder.DealerID

                                left
                                 join StateMaster on StateMaster.Region_Code = DealerMaster.RegionStateID

                                left
                                 join CityMaster on DealerMaster.DealerCity = CityMaster.CityCode and DealerMaster.RegionStateID = CityMaster.RegionCode
                                 left join RegionStateMaster on RegionStateMaster.StateID = StateMaster.Region_Code
                                 left join RegionMaster on RegionMaster.RegionID = RegionStateMaster.zoneid
                                 left join ItemMaster on ItemMaster.ItemID = PurchaseOrderItem.ModelID
                                 left join Division on Division.ID = ItemMaster.DivisionID
                                 left join UserMaster umasm on DealerMaster.ASM = umasm.UserID
                                 left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID
                                 left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory 
                                 " + wheretext + @"
                                   UNION ALL
                                select  " + Subquerytext + @" 0 as Quantity,
                                 Qty as Quantity1, 0 as Value, POItemPriceDLT.SubtotalQty as Value1
                                 from PurchaseOrderItem
                                left join PurchaseOrder on PurchaseOrderItem.POID = PurchaseOrder.POID
                                left
                                 join POItemPriceDLT on PurchaseOrderItem.POItemID = POItemPriceDLT.POItemID
                                left
                                 join DealerMaster on DealerMaster.DealerID = PurchaseOrder.DealerID

                                left
                                 join StateMaster on StateMaster.Region_Code = DealerMaster.RegionStateID

                                left
                                 join CityMaster on DealerMaster.DealerCity = CityMaster.CityCode and DealerMaster.RegionStateID = CityMaster.RegionCode
                                 left join RegionStateMaster on RegionStateMaster.StateID = StateMaster.Region_Code
                                 left join RegionMaster on RegionMaster.RegionID = RegionStateMaster.zoneid
                                 left join ItemMaster on ItemMaster.ItemID = PurchaseOrderItem.ModelID
                                 left join Division on Division.ID = ItemMaster.DivisionID
                                 left join UserMaster umasm on DealerMaster.ASM = umasm.UserID
                                  left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID
                                 left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory 
                                 " + wheretextperiod2 + @"
                                      ) T " + group2text + OrderBy2text + @" OFFSET " + FromRowCount + " ROWS FETCH NEXT 10 ROWS ONLY";
                        }


                    }

                    break;
                #region search  
                //switch (GridType.ToLower())
                //{
                //    case "productdivision":
                //        Query = " select Division.Description as Division," +
                //    "  sum(Qty) as Quantity," +
                //    " sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
                //    " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID  " +
                //    " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID  " +
                //    " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                //    " left join CityMaster on DealerMaster.DealerCity=CityMaster.CityCode and DealerMaster.RegionStateID=CityMaster.RegionCode  " +
                //    " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
                //    " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
                //    " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID  " +
                //    " left join POItemPriceDLT on PurchaseOrderItem.POItemID=POItemPriceDLT.POItemID  " +
                //    " left join Division on Division.ID=ItemMaster.DivisionID  " +
                //    " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                //    " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID  " +
                //   wheretext +
                //    " group by Division.Description";
                //        break;

                //    case "productdescription":
                //        Query = " select ItemMaster.Description,sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
                //       " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID  " +
                //       " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID  " +
                //       " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                //       " left join CityMaster on DealerMaster.DealerCity=CityMaster.CityCode and DealerMaster.RegionStateID=CityMaster.RegionCode  " +
                //       " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
                //       " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
                //       " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID  " +
                //       " left join POItemPriceDLT on PurchaseOrderItem.POItemID=POItemPriceDLT.POItemID  " +
                //       " left join Division on Division.ID=ItemMaster.DivisionID  " +
                //       " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                //       " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID  " +
                //     wheretext +
                //       " group by ItemMaster.Description ";
                //        break;
                //    case "region":
                //        Query = " select RegionMaster.RegionName as Region," +
                //      " sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
                //      " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID  " +
                //      " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID  " +
                //      " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                //      " left join CityMaster on DealerMaster.DealerCity=CityMaster.CityCode and DealerMaster.RegionStateID=CityMaster.RegionCode  " +
                //      " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
                //      " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
                //      " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID  " +
                //      " left join POItemPriceDLT on PurchaseOrderItem.POItemID=POItemPriceDLT.POItemID  " +
                //      " left join Division on Division.ID=ItemMaster.DivisionID  " +
                //      " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                //      " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID  " +
                //      wheretext +
                //      " group by RegionMaster.RegionName  ";
                //        break;

                //    case "state":
                //        Query = " select StateMaster.State, sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
                //        " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID  " +
                //        " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID  " +
                //        " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                //        " left join CityMaster on DealerMaster.DealerCity=CityMaster.CityCode and DealerMaster.RegionStateID=CityMaster.RegionCode  " +
                //        " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
                //        " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
                //        " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID  " +
                //        " left join POItemPriceDLT on PurchaseOrderItem.POItemID=POItemPriceDLT.POItemID  " +
                //        " left join Division on Division.ID=ItemMaster.DivisionID  " +
                //        " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                //        " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID  " +
                //        wheretext +
                //        " group by StateMaster.State ";
                //        break;

                //    case "location":
                //        Query = "  select CityMaster.Name as Location, sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
                //        " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID  " +
                //        " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID  " +
                //        " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                //        " left join CityMaster on DealerMaster.DealerCity=CityMaster.CityCode and DealerMaster.RegionStateID=CityMaster.RegionCode  " +
                //        " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
                //        " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
                //        " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID  " +
                //        " left join POItemPriceDLT on PurchaseOrderItem.POItemID=POItemPriceDLT.POItemID  " +
                //        " left join Division on Division.ID=ItemMaster.DivisionID  " +
                //        " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                //        " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID  " +
                //       wheretext +
                //        " group by CityMaster.Name ";
                //        break;
                //    case "dealer":
                //        Query = " select DealerName as [Dealer Name],  " +
                //        " sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
                //        " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID  " +
                //        " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID  " +
                //        " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                //        " left join CityMaster on DealerMaster.DealerCity=CityMaster.CityCode and DealerMaster.RegionStateID=CityMaster.RegionCode  " +
                //        " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
                //        " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
                //        " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID  " +
                //        " left join POItemPriceDLT on PurchaseOrderItem.POItemID=POItemPriceDLT.POItemID  " +
                //        " left join Division on Division.ID=ItemMaster.DivisionID  " +
                //        " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                //        " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID " +
                //      wheretext +
                //        " group by DealerName ";
                //        break;
                //}

                //break;
                #endregion
                case "2":



                    if (FromDateValue != "" && TodateValue != "")
                    {

                        if (wheretext != "")
                        {
                            wheretext = " and SalesOrderItems.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                        else
                        {
                            wheretext = " where SalesOrderItems.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                    }

                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {

                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 = " and SalesOrderItems.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                        else
                        {
                            wheretextperiod2 = " where SalesOrderItems.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                    }
                    if (!String.IsNullOrEmpty(ProductDivison))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDivison))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                        }
                    }

                    if (!String.IsNullOrEmpty(ProductCategory))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductCategory))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDescription))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(region))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(State))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(Location))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where CityMaster.CityCode='" + Location.TrimEnd(',') + ") ";
                            }
                        }
                    }
                    if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                    {
                        if (!String.IsNullOrEmpty(Dealers))
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                        }
                        else
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                        }

                    }


                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                        {
                            if (!String.IsNullOrEmpty(Dealers))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                            }
                            else
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(Employee))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(UserName))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                            }
                        }

                    }
                    if (count != 0)
                    {
                        if (wheretextperiod2 == "")
                        {
                            Query = " select " + selecttext +
                            "  dbo.udf_NumberToCurrency (sum(SalesOrderItems.Quantity),'IND')   as Quantity, dbo.udf_NumberToCurrency (sum(SubTotal) ,'IND') as Value  from SalesOrderItems  " +
                            " left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID  " +
                            " left join Division on Division.ID=ItemMaster.DivisionID  " +
                            " left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID  " +
                            " left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID  " +
                            " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                           @" left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                              left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID   " +
                            " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                            " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                            " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                            " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                            " left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory " +
                             wheretext + GroupText + @" OFFSET " + FromRowCount + " ROWS FETCH NEXT 10 ROWS ONLY";
                        }

                        else
                        {
                            Query = @"SELECT " + selectQuery2 + @" dbo.udf_NumberToCurrency (Sum(Quantity),'IND')  as [Period 1 Quantity] , 
                                dbo.udf_NumberToCurrency (Sum(Quantity1),'IND') as [Period 2 Quantity],
convert(varchar,convert(decimal(18,2),(select case when  SUM(Quantity)= Sum(Quantity1) then '0'
 when SUM(Quantity)<>'0' then ((Sum(Quantity1)/SUM(Quantity)-1) * 100)
 when SUM(Quantity)='0' then null
 when  SUM(Quantity)= Sum(Quantity1) then '0' end))) +'%' as [Quantity Growth], dbo.udf_NumberToCurrency (SUM(Value),'IND') AS [Period 1 Value], dbo.udf_NumberToCurrency (SUM(Value1),'IND') AS [Period 2 Value],
convert(varchar,convert(decimal(18,2),(select case when  SUM(Value)= Sum(Value1) then '0'
 when SUM(Value)<>'0' then ((SUM(Value1)/SUM(Value)-1) * 100)
 when SUM(Value)='0' then null end))) +'%' as [Value Growth]

                                FROM(
                                select  " + Subquerytext + @"
                                 SalesOrderItems.Quantity as Quantity, 0 AS Quantity1, SubTotal as Value, 0 AS Value1
                                 from SalesOrderItems
                                   left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID   
                                 left join Division on Division.ID=ItemMaster.DivisionID   
                                 left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID   
                                 left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID   
                                 left join UserMaster umasm on DealerMaster.ASM=umasm.UserID   
                                 left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID   
                                 left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID   
                                 left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID   
                                 left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID   
                                 left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode
                                 left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory 
                                 " + wheretext + @"
                                   UNION ALL
                                select  " + Subquerytext + @" 0 as Quantity,
                                 SalesOrderItems.Quantity as Quantity1, 0 as Value, SubTotal as Value1
                                 from SalesOrderItems
                                 left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID   
                                 left join Division on Division.ID=ItemMaster.DivisionID   
                                 left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID   
                                 left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID   
                                 left join UserMaster umasm on DealerMaster.ASM=umasm.UserID   
                                 left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID   
                                 left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID   
                                 left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID   
                                 left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID   
                                 left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode
                                 left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory 
                                 " + wheretextperiod2 + @"
                                      ) T " + group2text + @" OFFSET " + FromRowCount + " ROWS FETCH NEXT 10 ROWS ONLY";
                        }


                    }


                    break;



                case "3":



                    if (FromDateValue != "" && TodateValue != "")
                    {

                        if (wheretext != "")
                        {
                            wheretext = " and SalesOrderBills.WhenCreated between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                        else
                        {
                            wheretext = " where SalesOrderBills.WhenCreated between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                    }

                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {

                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 = " and SalesOrderBills.WhenCreated between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                        else
                        {
                            wheretextperiod2 = " where SalesOrderBills.WhenCreated between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                    }
                    if (!String.IsNullOrEmpty(ProductDivison))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDivison))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                        }
                    }

                    if (!String.IsNullOrEmpty(ProductCategory))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductCategory))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDescription))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(region))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(State))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(Location))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where CityMaster.CityCode='" + Location.TrimEnd(',') + ") ";
                            }
                        }
                    }
                    if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                    {
                        if (!String.IsNullOrEmpty(Dealers))
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                        }
                        else
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                        }

                    }

                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                        {
                            if (!String.IsNullOrEmpty(Dealers))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                            }
                            else
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(Employee))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(UserName))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                            }
                        }

                    }


                    if (count != 0)
                    {
                        if (wheretextperiod2 == "")
                        {
                            Query = " select " + selecttext +
                                  " dbo.udf_NumberToCurrency (sum(convert(decimal,SalesOrderBillItems.BilledQty)) ,'IND')  as Quantity,  " +
                                  " dbo.udf_NumberToCurrency (sum(SalesOrderBillItems.UnitPrice) ,'IND')  as Value  from SalesOrderBillItems  " +
                                  " left join ItemMaster on ItemMaster.ItemID=SalesOrderBillItems.itemId  " +
                                  " left join Division on Division.ID=ItemMaster.DivisionID  " +
                                  " left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId  " +
                                  " left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID  " +
                                  " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                                 @" left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                    left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID   " +
                                  " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                                  " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                                  " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                                  " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                                  "  left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  " +
                                 wheretext + GroupText + @" OFFSET " + FromRowCount + " ROWS FETCH NEXT 10 ROWS ONLY";
                        }

                        else
                        {
                            Query = @"SELECT " + selectQuery2 + @" dbo.udf_NumberToCurrency (Sum(Quantity),'IND') as [Period 1 Quantity] , 
                                dbo.udf_NumberToCurrency (Sum(Quantity1),'IND') as [Period 2 Quantity],
convert(varchar,convert(decimal(18,2),(select case when  SUM(Quantity)= Sum(Quantity1) then '0'
 when SUM(Quantity)<>'0' then ((Sum(Quantity1)/SUM(Quantity)-1) * 100)
 when SUM(Quantity)='0' then null
 when  SUM(Quantity)= Sum(Quantity1) then '0' end))) +'%' as [Quantity Growth], dbo.udf_NumberToCurrency (SUM(Value),'IND') AS [Period 1 Value],  dbo.udf_NumberToCurrency (SUM(Value1),'IND') AS [Period 2 Value]
,convert(varchar,convert(decimal(18,2),(select case when  SUM(Value)= Sum(Value1) then '0'
 when SUM(Value)<>'0' then ((SUM(Value1)/SUM(Value)-1) * 100)
 when SUM(Value)='0' then null end))) +'%' as [Value Growth]

                                FROM(
                                select  " + Subquerytext + @"
                                 convert(decimal,SalesOrderBillItems.BilledQty) as Quantity, 0 AS Quantity1, SalesOrderBillItems.UnitPrice as Value, 0 AS Value1
                                 from SalesOrderBillItems
                                    left join ItemMaster on ItemMaster.ItemID = SalesOrderBillItems.itemId  
                                   left join Division on Division.ID=ItemMaster.DivisionID  
                                   left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId  
                                   left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID  
                                   left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                                   left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                   left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID    
                                   left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  
                                   left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  
                                   left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  
                                  left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode 
                                  left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  
                                 " + wheretext + @"
                                   UNION ALL
                                select  " + Subquerytext + @" 0 as Quantity,
                                 convert(decimal,SalesOrderBillItems.BilledQty) as Quantity1, 0 as Value, SalesOrderBillItems.UnitPrice as Value1
                                 from SalesOrderBillItems
                                    left join ItemMaster on ItemMaster.ItemID = SalesOrderBillItems.itemId  
                                   left join Division on Division.ID=ItemMaster.DivisionID  
                                   left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId  
                                   left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID  
                                   left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                                   left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                   left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID
                                   left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  
                                   left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  
                                   left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  
                                  left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode
                                  left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory   
                                 " + wheretextperiod2 + @"
                                      ) T " + group2text + @" OFFSET " + FromRowCount + " ROWS FETCH NEXT 10 ROWS ONLY";
                        }


                    }
                    break;


                case "4":

                    if (FromDateValue != "" && TodateValue != "")
                    {

                        if (wheretext != "")
                        {
                            wheretext = " and GoodReceipt.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                        else
                        {
                            wheretext = " where GoodReceipt.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                    }

                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {

                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 = " and GoodReceipt.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                        else
                        {
                            wheretextperiod2 = " where GoodReceipt.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                    }
                    if (!String.IsNullOrEmpty(ProductDivison))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDivison))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                        }
                    }

                    if (!String.IsNullOrEmpty(ProductCategory))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductCategory))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDescription))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(region))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(State))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(Location))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where CityMaster.CityCode='" + Location.TrimEnd(',') + ") ";
                            }
                        }
                    }
                    if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                    {
                        if (!String.IsNullOrEmpty(Dealers))
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                        }
                        else
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                        }

                    }


                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                        {
                            if (!String.IsNullOrEmpty(Dealers))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                            }
                            else
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(Employee))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(UserName))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                            }
                        }

                    }


                    if (count != 0)
                    {
                        if (wheretextperiod2 == "")
                        {
                            Query = " select " + selecttext + "  dbo.udf_NumberToCurrency (sum(GoodsReceiptItem.ReceiptQty),'IND')  as Quantity, " +
                            " dbo.udf_NumberToCurrency (sum(case when InvoiceHDR.InvoiceAmount is null then '0' else InvoiceHDR.InvoiceAmount  end),'IND') as [Value]  " +
                            " from GoodsReceiptItem  " +
                            " left join ItemMaster on ItemMaster.ItemID=GoodsReceiptItem.Itemid  " +
                            " left join Division on Division.ID=ItemMaster.DivisionID  " +
                            " left join GoodReceipt on GoodReceipt.POReceiptID=GoodsReceiptItem.POReceiptID  " +
                            " left join DealerMaster on DealerMaster.DealerID=GoodReceipt.DealerID  " +
                            " left join InvoiceHDR on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo  " +
                            " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateid  " +
                            " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                            " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                            " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                            " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                           @" left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                              left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID     " +
                            " left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  " +
                           wheretext + GroupText + @" OFFSET " + FromRowCount + " ROWS FETCH NEXT 10 ROWS ONLY";
                        }

                        else
                        {
                            Query = @"SELECT " + selectQuery2 + @" dbo.udf_NumberToCurrency (Sum(Quantity),'IND') as [Period 1 Quantity] , 
                                dbo.udf_NumberToCurrency (Sum(Quantity1),'IND') as [Period 2 Quantity], 
convert(varchar,convert(decimal(18,2),(select case when  SUM(Quantity)= Sum(Quantity1) then '0'
 when SUM(Quantity)<>'0' then ((Sum(Quantity1)/SUM(Quantity)-1) * 100)
 when SUM(Quantity)='0' then null
 when  SUM(Quantity)= Sum(Quantity1) then '0' end))) +'%' as [Quantity Growth],dbo.udf_NumberToCurrency (SUM(Value),'IND') AS [Period 1 Value],  dbo.udf_NumberToCurrency (SUM(Value1),'IND') AS [Period 2 Value]
,convert(varchar,convert(decimal(18,2),(select case when  SUM(Value)= Sum(Value1) then '0'
 when SUM(Value)<>'0' then ((SUM(Value1)/SUM(Value)-1) * 100)
 when SUM(Value)='0' then null end))) +'%' as [Value Growth]
                                FROM(
                                select  " + Subquerytext + @"
                                 GoodsReceiptItem.ReceiptQty as Quantity, 0 AS Quantity1, (case when InvoiceHDR.InvoiceAmount is null then '0' else InvoiceHDR.InvoiceAmount end) as Value, 0 AS Value1
                                 from GoodsReceiptItem
                                   left join ItemMaster on ItemMaster.ItemID=GoodsReceiptItem.Itemid  
                             left join Division on Division.ID=ItemMaster.DivisionID  
                             left join GoodReceipt on GoodReceipt.POReceiptID=GoodsReceiptItem.POReceiptID  
                             left join DealerMaster on DealerMaster.DealerID=GoodReceipt.DealerID  
                             left join InvoiceHDR on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo  
                             left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateid  
                             left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  
                             left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  
                             left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  
                             left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                             left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                             left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID 
                             left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  
                                 " + wheretext + @"
                                   UNION ALL
                                select  " + Subquerytext + @" 0 as Quantity,
                                 GoodsReceiptItem.ReceiptQty as Quantity1, 0 as Value, (case when InvoiceHDR.InvoiceAmount is null then '0' else InvoiceHDR.InvoiceAmount end) as Value1
                                 from GoodsReceiptItem
                                                  left join ItemMaster on ItemMaster.ItemID=GoodsReceiptItem.Itemid  
                             left join Division on Division.ID=ItemMaster.DivisionID  
                             left join GoodReceipt on GoodReceipt.POReceiptID=GoodsReceiptItem.POReceiptID  
                             left join DealerMaster on DealerMaster.DealerID=GoodReceipt.DealerID  
                             left join InvoiceHDR on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo  
                             left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateid  
                             left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  
                             left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  
                             left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  
                             left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                             left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                             left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID   
                             left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  
                                 " + wheretextperiod2 + @"
                                      ) T " + group2text + @" OFFSET " + FromRowCount + " ROWS FETCH NEXT 10 ROWS ONLY";
                        }


                    }
                    break;


                case "5":


                    if (FromDateValue != "" && TodateValue != "")
                    {

                        if (wheretext != "")
                        {
                            wheretext = " and idhr.InvoiceDate between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                        else
                        {
                            wheretext = " where idhr.InvoiceDate between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                    }

                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {

                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 = " and idhr.InvoiceDate between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                        else
                        {
                            wheretextperiod2 = " where idhr.InvoiceDate between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                    }
                    if (!String.IsNullOrEmpty(ProductDivison))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDivison))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                        }
                    }


                    if (!String.IsNullOrEmpty(ProductCategory))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductCategory))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDescription))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(region))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(State))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(Location))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where CityMaster.CityCode='" + Location.TrimEnd(',') + ") ";
                            }
                        }
                    }
                    if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                    {
                        if (!String.IsNullOrEmpty(Dealers))
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                        }
                        else
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                        }

                    }


                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                        {
                            if (!String.IsNullOrEmpty(Dealers))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                            }
                            else
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(Employee))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(UserName))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                            }
                        }

                    }
                    if (count != 0)
                    {

                    }
                    if (count != 0)
                    {
                        if (wheretextperiod2 == "")
                        {
                            Query = " select " + selecttext + "  dbo.udf_NumberToCurrency (sum(idm.InvoiceQty),'IND') as [Quantity] , dbo.udf_NumberToCurrency (sum(idhr.InvoiceAmount),'IND') as [Value]  " +
                      " from InvoiceDetailMaster idm  " +
                      " left join InvoiceHDR idhr on idhr.InvoiceID=idm.InvoiceID  " +
                      " left join ItemMaster on ItemMaster.ItemNo=idm.ItemID  " +
                      " left join Division on Division.ID=ItemMaster.DivisionID  " +
                      " left join DealerMaster on DealerMaster.Dealer_SAP_ID=idhr.Payer  " +
                      " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                      " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
                      " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
                      " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                      " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                     @" left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                         left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID    " +
                      " left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  " +
                       wheretext + GroupText + @" OFFSET " + FromRowCount + " ROWS FETCH NEXT 10 ROWS ONLY";
                        }

                        else
                        {
                            Query = @"SELECT " + selectQuery2 + @" dbo.udf_NumberToCurrency (Sum(Quantity),'IND')  as [Period 1 Quantity] , 
                                dbo.udf_NumberToCurrency (Sum(Quantity1),'IND')  as [Period 2 Quantity],
convert(varchar,convert(decimal(18,2),(select case when  SUM(Quantity)= Sum(Quantity1) then '0'
 when SUM(Quantity)<>'0' then ((Sum(Quantity1)/SUM(Quantity)-1) * 100)
 when SUM(Quantity)='0' then null
 when  SUM(Quantity)= Sum(Quantity1) then '0' end))) +'%' as [Quantity Growth],dbo.udf_NumberToCurrency (SUM(Value),'IND') AS [Period 1 Value], dbo.udf_NumberToCurrency (SUM(Value1),'IND')  AS [Period 2 Value]
,convert(varchar,convert(decimal(18,2),(select case when  SUM(Value)= Sum(Value1) then '0'
 when SUM(Value)<>'0' then ((SUM(Value1)/SUM(Value)-1) * 100)
 when SUM(Value)='0' then null end))) +'%' as [Value Growth]
                                FROM(
                                select  " + Subquerytext + @"
                                 idm.InvoiceQty as Quantity, 0 AS Quantity1, idhr.InvoiceAmount as Value, 0 AS Value1
                                 from InvoiceDetailMaster idm 
                                   left join InvoiceHDR idhr on idhr.InvoiceID=idm.InvoiceID  
                                  left join ItemMaster on ItemMaster.ItemNo=idm.ItemID  
                                  left join Division on Division.ID=ItemMaster.DivisionID  
                                   left join DealerMaster on DealerMaster.Dealer_SAP_ID=idhr.Payer  
                                   left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  
                                   left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  
                                   left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  
                                   left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  
                                   left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                                   left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID
                                   left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory    
                                 " + wheretext + @"
                                   UNION ALL
                                select  " + Subquerytext + @" 0 as Quantity,
                                 idm.InvoiceQty as Quantity1, 0 as Value, idhr.InvoiceAmount as Value1
                                 from InvoiceDetailMaster idm 
                                 left join InvoiceHDR idhr on idhr.InvoiceID=idm.InvoiceID  
                                  left join ItemMaster on ItemMaster.ItemNo=idm.ItemID  
                                  left join Division on Division.ID=ItemMaster.DivisionID  
                                   left join DealerMaster on DealerMaster.Dealer_SAP_ID=idhr.Payer  
                                   left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  
                                   left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  
                                   left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  
                                   left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  
                                   left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                                   left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID  
                                   left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  
                                 " + wheretextperiod2 + @"
                                      ) T " + group2text + @" OFFSET " + FromRowCount + " ROWS FETCH NEXT 10 ROWS ONLY";
                        }


                    }
                    break;


            }
            if (count != 0)
            {
                SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
                DataSet ds = new DataSet();
                SqlCommand cmd = new SqlCommand(Query, Con);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);


                html = "<table Class=" + "\"table table-bordered table - striped\"" + ">";//<col align="+"\"right\""+">
                //add header row
                html += "<tr>";
                for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
                    html += "<td align=" + "\"center\"" + ">" + ds.Tables[0].Columns[i].ColumnName + "</td>";
                html += "</tr>";
                //add rows
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    html += "<tr>";
                    for (int j = 0; j < ds.Tables[0].Columns.Count; j++)
                        //if(ds.Tables[0].Columns.Count==j || ds.Tables[0].Columns.Count == j-1)
                        //{
                        html += "<td align=" + "\"right\"" + ">" + ds.Tables[0].Rows[i][j].ToString() + "</td>";
                    //}
                    //else
                    //{
                    //    html += "<td>" + ds.Tables[0].Rows[i][j].ToString() + "</td>";
                    //}

                    html += "</tr>";
                }
                html += "</table> ";

            }
            return html;
        }
        #endregion

        #region GetRowCount
        [WebMethod]
        public static string GetRowCount(string DocumentType, string FromDateValue, string TodateValue, string Period2FromDateValue, string Period2TodateValue, string ProductDivison, string ProductDescription,
           string region, string State, string Location, string Dealers, string Designation, string Designation1, string Employee, string Employee1, string UserName, string GridType
           , string chkRegion, string chkASM, string chkSE_SSE, string chkstate, string chklocation, string chkDistributorName, string chkproductDivion, string chkmaterialdescription, string chkproductCategory, string ProductCategory, int FromRowCount)
        {
            string wheretext = "";
            string Query = "";
            string selecttext = "";
            string GroupText = "";

            string group2text = "";
            string OrderBytext = "";
            string OrderBy2text = "";
            int count = 0;
            string html = "";
            string Subquerytext = "";

            string selectQuery2 = "";
            //    string jointext = "";
            string wheretextperiod2 = ""; // for period 2
            if (chkRegion == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,RegionMaster.RegionName AS [Region Name] ";
                }
                else
                {
                    selecttext = " RegionMaster.RegionName AS [Region Name] ";
                }

                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[Region Name] ";
                }
                else
                {
                    selectQuery2 = " T.[Region Name] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[Region Name]";
                }
                else
                {
                    group2text = "group by T.[Region Name] ";
                }

                if (OrderBy2text != "")
                {
                    OrderBy2text += " ,T.[Region Name]";
                }
                else
                {
                    OrderBy2text = "order  by T.[Region Name] ";
                }
                if (GroupText != "")
                {
                    GroupText += " ,RegionMaster.RegionName";
                }
                else
                {
                    GroupText = "group by RegionMaster.RegionName ";
                }
                if (OrderBytext != "")
                {
                    OrderBytext += " ,RegionMaster.RegionName";
                }
                else
                {
                    OrderBytext = "order  by RegionMaster.RegionName ";
                }
                if (Subquerytext != "")
                {
                    Subquerytext += " ,RegionMaster.RegionName AS [Region Name] ";
                }
                else
                {
                    Subquerytext = " RegionMaster.RegionName AS [Region Name] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join RegionMaster  On T.[Region Name] = RegionMaster.RegionName ";
                //}
                //else
                //{
                //    jointext = " Join RegionMaster  On T.[Region Name] = RegionMaster.RegionName ";
                //}
                count++;
            }

            if (chkASM == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,umasm.Name AS [ASM Name] ";
                }
                else
                {
                    selecttext = " umasm.Name AS [ASM Name] ";
                }

                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[ASM Name] ";
                }
                else
                {
                    selectQuery2 = " T.[ASM Name] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[ASM Name] ";
                }
                else
                {
                    group2text = "group by T.[ASM Name] ";
                }
                if (OrderBy2text != "")
                {
                    OrderBy2text += "  ,T.[ASM Name]";
                }
                else
                {
                    OrderBy2text = "order  by  T.[ASM Name] ";
                }
                if (GroupText != "")
                {
                    GroupText += " ,umasm.Name ";
                }
                else
                {
                    GroupText = "group by umasm.Name ";
                }

                if (OrderBytext != "")
                {
                    OrderBytext += ",umasm.Name ";
                }
                else
                {
                    OrderBytext = "order  by umasm.Name  ";
                }
                if (Subquerytext != "")
                {
                    Subquerytext += " ,umasm.Name AS [ASM Name]";
                }
                else
                {
                    Subquerytext = " umasm.Name AS [ASM Name] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join UserMaster umasm  On T.[ASM Name] = umasm.Name ";
                //}
                //else
                //{
                //    jointext = " Join UserMaster umasm  On T.[ASM Name] = umasm.Name ";
                //}
                count++;
            }

            if (chkSE_SSE == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,umse_sse.Name AS [SE_SSE Name] ";
                }
                else
                {
                    selecttext = " umse_sse.Name AS [SE_SSE Name] ";
                }

                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[SE_SSE Name] ";
                }
                else
                {
                    selectQuery2 = " T.[SE_SSE Name] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[SE_SSE Name] ";
                }
                else
                {
                    group2text = "group by T.[SE_SSE Name] ";
                }

                if (OrderBy2text != "")
                {
                    OrderBy2text += " ,T.[SE_SSE Name] ";
                }
                else
                {
                    OrderBy2text = "order  by T.[SE_SSE Name] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,umse_sse.Name ";
                }
                else
                {
                    GroupText = "group by umse_sse.Name ";
                }
                if (OrderBytext != "")
                {
                    OrderBytext += " ,umse_sse.Name";
                }
                else
                {
                    OrderBytext = "order  by umse_sse.Name";
                }

                if (Subquerytext != "")
                {
                    Subquerytext += " ,umse_sse.Name AS [SE_SSE Name]";
                }
                else
                {
                    Subquerytext = " umse_sse.Name AS [SE_SSE Name] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join UserMaster umse_sse  On T.[SE_SSE Name] = umse_sse.Name ";
                //}
                //else
                //{
                //    jointext = " Join UserMaster umse_sse  On T.[SE_SSE Name] = umse_sse.Name ";
                //}
                count++;
            }

            if (chkstate == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,StateMaster.State AS [State Name] ";
                }
                else
                {
                    selecttext = " StateMaster.State AS [State Name] ";
                }

                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[State Name] ";
                }
                else
                {
                    selectQuery2 = " T.[State Name] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[State Name] ";
                }
                else
                {
                    group2text = "group by T.[State Name] ";
                }
                if (OrderBy2text != "")
                {
                    OrderBy2text += " ,T.[State Name]";
                }
                else
                {
                    OrderBy2text = "order  by T.[State Name] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,StateMaster.State ";
                }
                else
                {
                    GroupText = "group by StateMaster.State ";
                }

                if (OrderBytext != "")
                {
                    OrderBytext += " ,StateMaster.State ";
                }
                else
                {
                    OrderBytext = "order  by StateMaster.State";
                }
                if (Subquerytext != "")
                {
                    Subquerytext += " ,StateMaster.State AS [State Name]";
                }
                else
                {
                    Subquerytext = " StateMaster.State AS [State Name] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join StateMaster   On T.[State Name] = StateMaster.State ";
                //}
                //else
                //{
                //    jointext = " Join StateMaster   On T.[State Name] = StateMaster.State ";
                //}
                count++;
            }

            if (chklocation == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,CityMaster.Name AS [City Name] ";
                }
                else
                {
                    selecttext = " CityMaster.Name AS [City Name] ";
                }

                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[City Name] ";
                }
                else
                {
                    selectQuery2 = " T.[City Name] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[City Name] ";
                }
                else
                {
                    group2text = "group by T.[City Name] ";
                }

                if (OrderBy2text != "")
                {
                    OrderBy2text += " ,T.[City Name]";
                }
                else
                {
                    OrderBy2text = "order  by T.[City Name] ";
                }
                if (GroupText != "")
                {
                    GroupText += " ,CityMaster.Name ";
                }
                else
                {
                    GroupText = "group by CityMaster.Name ";
                }

                if (OrderBytext != "")
                {
                    OrderBytext += " ,CityMaster.Name ";
                }
                else
                {
                    OrderBytext = "order  by CityMaster.Name ";
                }
                if (Subquerytext != "")
                {
                    Subquerytext += " ,CityMaster.Name AS [City Name]";
                }
                else
                {
                    Subquerytext = " CityMaster.Name AS [City Name] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join CityMaster   On T.[City Name] = CityMaster.Name ";
                //}
                //else
                //{
                //    jointext = " Join CityMaster   On T.[City Name] = CityMaster.Name ";
                //}
                count++;
            }


            if (chkDistributorName == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,DealerMaster.DealerName AS [Dealer Name] ";
                }
                else
                {
                    selecttext = " DealerMaster.DealerName AS [Dealer Name] ";
                }

                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[Dealer Name] ";
                }
                else
                {
                    selectQuery2 = " T.[Dealer Name] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[Dealer Name] ";
                }
                else
                {
                    group2text = "group by T.[Dealer Name] ";
                }

                if (OrderBy2text != "")
                {
                    OrderBy2text += " ,T.[Dealer Name] ";
                }
                else
                {
                    OrderBy2text = "order  by T.[Dealer Name] ";
                }
                if (GroupText != "")
                {
                    GroupText += " ,DealerMaster.DealerName ";
                }
                else
                {
                    GroupText = "group by DealerMaster.DealerName ";
                }

                if (OrderBytext != "")
                {
                    OrderBytext += " ,DealerMaster.DealerName ";
                }
                else
                {
                    OrderBytext = "order  by DealerMaster.DealerName ";
                }
                if (Subquerytext != "")
                {
                    Subquerytext += " ,DealerMaster.DealerName AS [Dealer Name] ";
                }
                else
                {
                    Subquerytext = " DealerMaster.DealerName AS [Dealer Name] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join DealerMaster   On T.[Dealer Name] = DealerMaster.DealerName ";
                //}
                //else
                //{
                //    jointext = " Join DealerMaster   On T.[Dealer Name] = DealerMaster.DealerName ";
                //}
                count++;
            }

            if (chkproductDivion == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,Division.Description AS [Division] ";
                }
                else
                {
                    selecttext = " Division.Description AS [Division] ";
                }
                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[Division] ";
                }
                else
                {
                    selectQuery2 = " T.[Division] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[Division] ";
                }
                else
                {
                    group2text = "group by T.[Division] ";
                }

                if (OrderBy2text != "")
                {
                    OrderBy2text += " ,T.[Division]";
                }
                else
                {
                    OrderBy2text = "order  by T.[Division] ";
                }
                if (GroupText != "")
                {
                    GroupText += " ,Division.Description ";
                }
                else
                {
                    GroupText = "group by Division.Description ";
                }

                if (OrderBytext != "")
                {
                    OrderBytext += " ,Division.Description ";
                }
                else
                {
                    OrderBytext = "order  by Division.Description ";
                }
                if (Subquerytext != "")
                {
                    Subquerytext += " ,Division.Description AS [Division] ";
                }
                else
                {
                    Subquerytext = " Division.Description AS [Division] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join Division   On T.[Division] = Division.Description  ";
                //}
                //else
                //{
                //    jointext = " Join Division   On T.[Division] = Division.Description  ";
                //}
                count++;
            }
            /////////////////// Product Category Start////////////////////////

            if (chkproductCategory == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }
                else
                {
                    selecttext = " ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }
                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[Product Category] ";
                }
                else
                {
                    selectQuery2 = " T.[Product Category] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[Product Category] ";
                }
                else
                {
                    group2text = "group by T.[Product Category] ";
                }

                if (OrderBy2text != "")
                {
                    OrderBy2text += " ,T.[Product Category]";
                }
                else
                {
                    OrderBy2text = "order  by T.[Product Category] ";
                }

                if (GroupText != "")
                {
                    GroupText += " ,ProductCategoryMaster.ProductCategory ";
                }
                else
                {
                    GroupText = "group by ProductCategoryMaster.ProductCategory ";
                }

                if (OrderBytext != "")
                {
                    OrderBytext += " ,ProductCategoryMaster.ProductCategory ";
                }
                else
                {
                    OrderBytext = "order  by ProductCategoryMaster.ProductCategory ";
                }
                if (Subquerytext != "")
                {
                    Subquerytext += " ,ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }
                else
                {
                    Subquerytext = " ProductCategoryMaster.ProductCategory AS [Product Category] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join Division   On T.[Division] = Division.Description  ";
                //}
                //else
                //{
                //    jointext = " Join Division   On T.[Division] = Division.Description  ";
                //}
                count++;
            }
            /////////////////// Product Category End//////////////////////////
            if (chkmaterialdescription == "1")
            {
                if (selecttext != "")
                {
                    selecttext += " ,ItemMaster.Description AS [Item Description] ";
                }
                else
                {
                    selecttext = " ItemMaster.Description AS [Item Description] ";
                }

                if (selectQuery2 != "")
                {
                    selectQuery2 += " ,T.[Item Description] ";
                }
                else
                {
                    selectQuery2 = " T.[Item Description] ";
                }

                if (group2text != "")
                {
                    group2text += " ,T.[Item Description] ";
                }
                else
                {
                    group2text = "group by T.[Item Description] ";
                }

                if (OrderBy2text != "")
                {
                    OrderBy2text += " ,T.[Item Description]";
                }
                else
                {
                    OrderBy2text = "order  by T.[Item Description] ";
                }


                if (GroupText != "")
                {
                    GroupText += " ,ItemMaster.Description ";
                }
                else
                {
                    GroupText = "group by ItemMaster.Description ";
                }

                if (OrderBytext != "")
                {
                    OrderBytext += " ,ItemMaster.Description ";
                }
                else
                {
                    OrderBytext = "order  by ItemMaster.Description  ";
                }

                if (Subquerytext != "")
                {
                    Subquerytext += " ,ItemMaster.Description AS [Item Description] ";
                }
                else
                {
                    Subquerytext = " ItemMaster.Description AS [Item Description] ";
                }
                //if (jointext != "")
                //{
                //    jointext += " Join ItemMaster   On T.[Item Description] = ItemMaster.Description  ";
                //}
                //else
                //{
                //    jointext = " Join ItemMaster   On T.[Item Description] = ItemMaster.Description  ";
                //}

                count++;
            }

            if (selecttext != "")
            {
                selecttext += " , ";
            }
            else
            {
                selecttext = "";
            }

            if (Subquerytext != "")
            {
                Subquerytext += " , ";
            }
            else
            {
                Subquerytext = "";
            }

            if (selectQuery2 != "")
            {
                selectQuery2 += " , ";
            }
            else
            {
                selectQuery2 = "";
            }


            switch (DocumentType)
            {

                case "1":

                    string table = "";

                    if (FromDateValue != "" && TodateValue != "")
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                        else
                        {
                            wheretext = " where PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                    }

                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 += " and PurchaseOrder.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                        else
                        {
                            wheretextperiod2 += " where PurchaseOrder.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }

                    }
                    if (!String.IsNullOrEmpty(ProductDivison))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDivison))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                        }
                    }

                    if (!String.IsNullOrEmpty(ProductCategory))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductCategory))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDescription))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(region))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(State))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(Location))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where CityMaster.CityCode='" + Location.TrimEnd(',') + ") ";
                            }
                        }
                    }
                    if (Designation1 == "2" || Designation1 == "4" || Designation1 == "5" || Designation1 == "7" || Designation1 == "9" || Designation1 == "14")
                    {
                        if (!String.IsNullOrEmpty(Dealers))
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                        }
                        else
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                        }

                    }


                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                        {
                            if (!String.IsNullOrEmpty(Dealers))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                            }
                            else
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
                            }
                        }
                        //elseif
                        //{
                        //    if (wheretextperiod2 != "")
                        //    {
                        //        wheretextperiod2 += " and DealerMaster.DealerID in (cook) ";
                        //    }
                        //    else
                        //    {
                        //        wheretextperiod2 = " where DealerMaster.DealerID in (cook) ";
                        //    }
                        //}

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
                                wheretext = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(Employee))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(UserName))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                            }
                        }

                    }
                    if (count != 0)
                    {
                        if (wheretextperiod2 == "")
                        {
                            Query = " select " + selecttext +
                         "   dbo.udf_NumberToCurrency (sum(Qty),'IND')   as Quantity," +
                         "  dbo.udf_NumberToCurrency (sum(POItemPriceDLT.SubtotalQty),'IND')  as Value  from PurchaseOrderItem  " +
                         " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID  " +
                         " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID  " +
                         " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                         " left join CityMaster on DealerMaster.DealerCity=CityMaster.CityCode and DealerMaster.RegionStateID=CityMaster.RegionCode  " +
                         " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
                         " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
                         " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID  " +
                         " left join POItemPriceDLT on PurchaseOrderItem.POItemID=POItemPriceDLT.POItemID  " +
                         " left join Division on Division.ID=ItemMaster.DivisionID  " +
                        " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                         @"  left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                            left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID " +
                         //" left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID  " +
                         " left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  " +
                        wheretext
                          + GroupText + OrderBytext ;
                        }

                        else
                        {
                            Query = @"SELECT " + selectQuery2 + @" dbo.udf_NumberToCurrency (Sum(Quantity),'IND') as [Period 1 Quantity] , 
                                dbo.udf_NumberToCurrency (Sum(Quantity1),'IND') as [Period 2 Quantity], convert(varchar,convert(decimal(18,2),(select case when  SUM(Quantity)= Sum(Quantity1) then '0'
 when SUM(Quantity)<>'0' then ((Sum(Quantity1)/SUM(Quantity)-1) * 100)
 when SUM(Quantity)='0' then null
 when  SUM(Quantity)= Sum(Quantity1) then '0' end))) +'%' as [Quantity Growth],dbo.udf_NumberToCurrency (SUM(Value),'IND') AS [Period 1 Value],
                               dbo.udf_NumberToCurrency (SUM(Value1),'IND') AS [Period 2 Value],convert(varchar,convert(decimal(18,2),(select case when  SUM(Value)= Sum(Value1) then '0'
 when SUM(Value)<>'0' then ((SUM(Value1)/SUM(Value)-1) * 100)
 when SUM(Value)='0' then null end))) +'%' as [Value Growth]
                                FROM(
                                select  " + Subquerytext + @"
                                 Qty as Quantity, 0 AS Quantity1, POItemPriceDLT.SubtotalQty as Value, 0 AS Value1
                                 from PurchaseOrderItem
                                 left join PurchaseOrder on PurchaseOrderItem.POID = PurchaseOrder.POID
                                 left
                                 join POItemPriceDLT on PurchaseOrderItem.POItemID = POItemPriceDLT.POItemID

                                left
                                 join DealerMaster on DealerMaster.DealerID = PurchaseOrder.DealerID

                                left
                                 join StateMaster on StateMaster.Region_Code = DealerMaster.RegionStateID

                                left
                                 join CityMaster on DealerMaster.DealerCity = CityMaster.CityCode and DealerMaster.RegionStateID = CityMaster.RegionCode
                                 left join RegionStateMaster on RegionStateMaster.StateID = StateMaster.Region_Code
                                 left join RegionMaster on RegionMaster.RegionID = RegionStateMaster.zoneid
                                 left join ItemMaster on ItemMaster.ItemID = PurchaseOrderItem.ModelID
                                 left join Division on Division.ID = ItemMaster.DivisionID
                                 left join UserMaster umasm on DealerMaster.ASM = umasm.UserID
                                 left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID
                                 left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory 
                                 " + wheretext + @"
                                   UNION ALL
                                select  " + Subquerytext + @" 0 as Quantity,
                                 Qty as Quantity1, 0 as Value, POItemPriceDLT.SubtotalQty as Value1
                                 from PurchaseOrderItem
                                left join PurchaseOrder on PurchaseOrderItem.POID = PurchaseOrder.POID
                                left
                                 join POItemPriceDLT on PurchaseOrderItem.POItemID = POItemPriceDLT.POItemID
                                left
                                 join DealerMaster on DealerMaster.DealerID = PurchaseOrder.DealerID

                                left
                                 join StateMaster on StateMaster.Region_Code = DealerMaster.RegionStateID

                                left
                                 join CityMaster on DealerMaster.DealerCity = CityMaster.CityCode and DealerMaster.RegionStateID = CityMaster.RegionCode
                                 left join RegionStateMaster on RegionStateMaster.StateID = StateMaster.Region_Code
                                 left join RegionMaster on RegionMaster.RegionID = RegionStateMaster.zoneid
                                 left join ItemMaster on ItemMaster.ItemID = PurchaseOrderItem.ModelID
                                 left join Division on Division.ID = ItemMaster.DivisionID
                                 left join UserMaster umasm on DealerMaster.ASM = umasm.UserID
                                  left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID
                                 left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory 
                                 " + wheretextperiod2 + @"
                                      ) T " + group2text + OrderBy2text ;
                        }


                    }

                    break;
                #region search  
                //switch (GridType.ToLower())
                //{
                //    case "productdivision":
                //        Query = " select Division.Description as Division," +
                //    "  sum(Qty) as Quantity," +
                //    " sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
                //    " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID  " +
                //    " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID  " +
                //    " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                //    " left join CityMaster on DealerMaster.DealerCity=CityMaster.CityCode and DealerMaster.RegionStateID=CityMaster.RegionCode  " +
                //    " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
                //    " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
                //    " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID  " +
                //    " left join POItemPriceDLT on PurchaseOrderItem.POItemID=POItemPriceDLT.POItemID  " +
                //    " left join Division on Division.ID=ItemMaster.DivisionID  " +
                //    " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                //    " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID  " +
                //   wheretext +
                //    " group by Division.Description";
                //        break;

                //    case "productdescription":
                //        Query = " select ItemMaster.Description,sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
                //       " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID  " +
                //       " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID  " +
                //       " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                //       " left join CityMaster on DealerMaster.DealerCity=CityMaster.CityCode and DealerMaster.RegionStateID=CityMaster.RegionCode  " +
                //       " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
                //       " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
                //       " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID  " +
                //       " left join POItemPriceDLT on PurchaseOrderItem.POItemID=POItemPriceDLT.POItemID  " +
                //       " left join Division on Division.ID=ItemMaster.DivisionID  " +
                //       " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                //       " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID  " +
                //     wheretext +
                //       " group by ItemMaster.Description ";
                //        break;
                //    case "region":
                //        Query = " select RegionMaster.RegionName as Region," +
                //      " sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
                //      " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID  " +
                //      " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID  " +
                //      " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                //      " left join CityMaster on DealerMaster.DealerCity=CityMaster.CityCode and DealerMaster.RegionStateID=CityMaster.RegionCode  " +
                //      " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
                //      " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
                //      " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID  " +
                //      " left join POItemPriceDLT on PurchaseOrderItem.POItemID=POItemPriceDLT.POItemID  " +
                //      " left join Division on Division.ID=ItemMaster.DivisionID  " +
                //      " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                //      " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID  " +
                //      wheretext +
                //      " group by RegionMaster.RegionName  ";
                //        break;

                //    case "state":
                //        Query = " select StateMaster.State, sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
                //        " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID  " +
                //        " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID  " +
                //        " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                //        " left join CityMaster on DealerMaster.DealerCity=CityMaster.CityCode and DealerMaster.RegionStateID=CityMaster.RegionCode  " +
                //        " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
                //        " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
                //        " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID  " +
                //        " left join POItemPriceDLT on PurchaseOrderItem.POItemID=POItemPriceDLT.POItemID  " +
                //        " left join Division on Division.ID=ItemMaster.DivisionID  " +
                //        " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                //        " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID  " +
                //        wheretext +
                //        " group by StateMaster.State ";
                //        break;

                //    case "location":
                //        Query = "  select CityMaster.Name as Location, sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
                //        " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID  " +
                //        " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID  " +
                //        " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                //        " left join CityMaster on DealerMaster.DealerCity=CityMaster.CityCode and DealerMaster.RegionStateID=CityMaster.RegionCode  " +
                //        " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
                //        " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
                //        " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID  " +
                //        " left join POItemPriceDLT on PurchaseOrderItem.POItemID=POItemPriceDLT.POItemID  " +
                //        " left join Division on Division.ID=ItemMaster.DivisionID  " +
                //        " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                //        " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID  " +
                //       wheretext +
                //        " group by CityMaster.Name ";
                //        break;
                //    case "dealer":
                //        Query = " select DealerName as [Dealer Name],  " +
                //        " sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
                //        " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID  " +
                //        " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID  " +
                //        " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                //        " left join CityMaster on DealerMaster.DealerCity=CityMaster.CityCode and DealerMaster.RegionStateID=CityMaster.RegionCode  " +
                //        " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
                //        " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
                //        " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID  " +
                //        " left join POItemPriceDLT on PurchaseOrderItem.POItemID=POItemPriceDLT.POItemID  " +
                //        " left join Division on Division.ID=ItemMaster.DivisionID  " +
                //        " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                //        " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID " +
                //      wheretext +
                //        " group by DealerName ";
                //        break;
                //}

                //break;
                #endregion
                case "2":



                    if (FromDateValue != "" && TodateValue != "")
                    {

                        if (wheretext != "")
                        {
                            wheretext = " and SalesOrderItems.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                        else
                        {
                            wheretext = " where SalesOrderItems.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                    }

                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {

                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 = " and SalesOrderItems.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                        else
                        {
                            wheretextperiod2 = " where SalesOrderItems.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                    }
                    if (!String.IsNullOrEmpty(ProductDivison))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDivison))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                        }
                    }

                    if (!String.IsNullOrEmpty(ProductCategory))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductCategory))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDescription))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(region))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(State))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(Location))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where CityMaster.CityCode='" + Location.TrimEnd(',') + ") ";
                            }
                        }
                    }
                    if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                    {
                        if (!String.IsNullOrEmpty(Dealers))
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                        }
                        else
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                        }

                    }


                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                        {
                            if (!String.IsNullOrEmpty(Dealers))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                            }
                            else
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(Employee))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(UserName))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                            }
                        }

                    }
                    if (count != 0)
                    {
                        if (wheretextperiod2 == "")
                        {
                            Query = " select " + selecttext +
                            "  dbo.udf_NumberToCurrency (sum(SalesOrderItems.Quantity),'IND')   as Quantity, dbo.udf_NumberToCurrency (sum(SubTotal) ,'IND') as Value  from SalesOrderItems  " +
                            " left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID  " +
                            " left join Division on Division.ID=ItemMaster.DivisionID  " +
                            " left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID  " +
                            " left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID  " +
                            " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                           @" left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                              left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID   " +
                            " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                            " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                            " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                            " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                            " left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory " +
                             wheretext + GroupText ;
                        }

                        else
                        {
                            Query = @"SELECT " + selectQuery2 + @" dbo.udf_NumberToCurrency (Sum(Quantity),'IND')  as [Period 1 Quantity] , 
                                dbo.udf_NumberToCurrency (Sum(Quantity1),'IND') as [Period 2 Quantity],
convert(varchar,convert(decimal(18,2),(select case when  SUM(Quantity)= Sum(Quantity1) then '0'
 when SUM(Quantity)<>'0' then ((Sum(Quantity1)/SUM(Quantity)-1) * 100)
 when SUM(Quantity)='0' then null
 when  SUM(Quantity)= Sum(Quantity1) then '0' end))) +'%' as [Quantity Growth], dbo.udf_NumberToCurrency (SUM(Value),'IND') AS [Period 1 Value], dbo.udf_NumberToCurrency (SUM(Value1),'IND') AS [Period 2 Value],
convert(varchar,convert(decimal(18,2),(select case when  SUM(Value)= Sum(Value1) then '0'
 when SUM(Value)<>'0' then ((SUM(Value1)/SUM(Value)-1) * 100)
 when SUM(Value)='0' then null end))) +'%' as [Value Growth]

                                FROM(
                                select  " + Subquerytext + @"
                                 SalesOrderItems.Quantity as Quantity, 0 AS Quantity1, SubTotal as Value, 0 AS Value1
                                 from SalesOrderItems
                                   left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID   
                                 left join Division on Division.ID=ItemMaster.DivisionID   
                                 left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID   
                                 left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID   
                                 left join UserMaster umasm on DealerMaster.ASM=umasm.UserID   
                                 left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID   
                                 left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID   
                                 left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID   
                                 left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID   
                                 left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode
                                 left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory 
                                 " + wheretext + @"
                                   UNION ALL
                                select  " + Subquerytext + @" 0 as Quantity,
                                 SalesOrderItems.Quantity as Quantity1, 0 as Value, SubTotal as Value1
                                 from SalesOrderItems
                                 left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID   
                                 left join Division on Division.ID=ItemMaster.DivisionID   
                                 left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID   
                                 left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID   
                                 left join UserMaster umasm on DealerMaster.ASM=umasm.UserID   
                                 left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID   
                                 left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID   
                                 left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID   
                                 left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID   
                                 left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode
                                 left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory 
                                 " + wheretextperiod2 + @"
                                      ) T " + group2text ;
                        }


                    }


                    break;



                case "3":



                    if (FromDateValue != "" && TodateValue != "")
                    {

                        if (wheretext != "")
                        {
                            wheretext = " and SalesOrderBills.WhenCreated between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                        else
                        {
                            wheretext = " where SalesOrderBills.WhenCreated between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                    }

                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {

                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 = " and SalesOrderBills.WhenCreated between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                        else
                        {
                            wheretextperiod2 = " where SalesOrderBills.WhenCreated between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                    }
                    if (!String.IsNullOrEmpty(ProductDivison))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDivison))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                        }
                    }

                    if (!String.IsNullOrEmpty(ProductCategory))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductCategory))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDescription))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(region))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(State))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(Location))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where CityMaster.CityCode='" + Location.TrimEnd(',') + ") ";
                            }
                        }
                    }
                    if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                    {
                        if (!String.IsNullOrEmpty(Dealers))
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                        }
                        else
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                        }

                    }

                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                        {
                            if (!String.IsNullOrEmpty(Dealers))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                            }
                            else
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(Employee))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(UserName))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                            }
                        }

                    }


                    if (count != 0)
                    {
                        if (wheretextperiod2 == "")
                        {
                            Query = " select " + selecttext +
                                  " dbo.udf_NumberToCurrency (sum(convert(decimal,SalesOrderBillItems.BilledQty)) ,'IND')  as Quantity,  " +
                                  " dbo.udf_NumberToCurrency (sum(SalesOrderBillItems.UnitPrice) ,'IND')  as Value  from SalesOrderBillItems  " +
                                  " left join ItemMaster on ItemMaster.ItemID=SalesOrderBillItems.itemId  " +
                                  " left join Division on Division.ID=ItemMaster.DivisionID  " +
                                  " left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId  " +
                                  " left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID  " +
                                  " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                                 @" left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                    left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID   " +
                                  " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                                  " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                                  " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                                  " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                                  "  left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  " +
                                 wheretext + GroupText ;
                        }

                        else
                        {
                            Query = @"SELECT " + selectQuery2 + @" dbo.udf_NumberToCurrency (Sum(Quantity),'IND') as [Period 1 Quantity] , 
                                dbo.udf_NumberToCurrency (Sum(Quantity1),'IND') as [Period 2 Quantity],
convert(varchar,convert(decimal(18,2),(select case when  SUM(Quantity)= Sum(Quantity1) then '0'
 when SUM(Quantity)<>'0' then ((Sum(Quantity1)/SUM(Quantity)-1) * 100)
 when SUM(Quantity)='0' then null
 when  SUM(Quantity)= Sum(Quantity1) then '0' end))) +'%' as [Quantity Growth], dbo.udf_NumberToCurrency (SUM(Value),'IND') AS [Period 1 Value],  dbo.udf_NumberToCurrency (SUM(Value1),'IND') AS [Period 2 Value]
,convert(varchar,convert(decimal(18,2),(select case when  SUM(Value)= Sum(Value1) then '0'
 when SUM(Value)<>'0' then ((SUM(Value1)/SUM(Value)-1) * 100)
 when SUM(Value)='0' then null end))) +'%' as [Value Growth]

                                FROM(
                                select  " + Subquerytext + @"
                                 convert(decimal,SalesOrderBillItems.BilledQty) as Quantity, 0 AS Quantity1, SalesOrderBillItems.UnitPrice as Value, 0 AS Value1
                                 from SalesOrderBillItems
                                    left join ItemMaster on ItemMaster.ItemID = SalesOrderBillItems.itemId  
                                   left join Division on Division.ID=ItemMaster.DivisionID  
                                   left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId  
                                   left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID  
                                   left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                                   left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                   left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID    
                                   left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  
                                   left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  
                                   left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  
                                  left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode 
                                  left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  
                                 " + wheretext + @"
                                   UNION ALL
                                select  " + Subquerytext + @" 0 as Quantity,
                                 convert(decimal,SalesOrderBillItems.BilledQty) as Quantity1, 0 as Value, SalesOrderBillItems.UnitPrice as Value1
                                 from SalesOrderBillItems
                                    left join ItemMaster on ItemMaster.ItemID = SalesOrderBillItems.itemId  
                                   left join Division on Division.ID=ItemMaster.DivisionID  
                                   left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId  
                                   left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID  
                                   left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                                   left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                   left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID
                                   left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  
                                   left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  
                                   left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  
                                  left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode
                                  left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory   
                                 " + wheretextperiod2 + @"
                                      ) T " + group2text ;
                        }


                    }
                    break;


                case "4":

                    if (FromDateValue != "" && TodateValue != "")
                    {

                        if (wheretext != "")
                        {
                            wheretext = " and GoodReceipt.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                        else
                        {
                            wheretext = " where GoodReceipt.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                    }

                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {

                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 = " and GoodReceipt.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                        else
                        {
                            wheretextperiod2 = " where GoodReceipt.WhenEntered between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                    }
                    if (!String.IsNullOrEmpty(ProductDivison))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDivison))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                        }
                    }

                    if (!String.IsNullOrEmpty(ProductCategory))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductCategory))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDescription))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(region))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(State))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(Location))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where CityMaster.CityCode='" + Location.TrimEnd(',') + ") ";
                            }
                        }
                    }
                    if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                    {
                        if (!String.IsNullOrEmpty(Dealers))
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                        }
                        else
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                        }

                    }


                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                        {
                            if (!String.IsNullOrEmpty(Dealers))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                            }
                            else
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(Employee))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(UserName))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                            }
                        }

                    }


                    if (count != 0)
                    {
                        if (wheretextperiod2 == "")
                        {
                            Query = " select " + selecttext + "  dbo.udf_NumberToCurrency (sum(GoodsReceiptItem.ReceiptQty),'IND')  as Quantity, " +
                            " dbo.udf_NumberToCurrency (sum(case when InvoiceHDR.InvoiceAmount is null then '0' else InvoiceHDR.InvoiceAmount  end),'IND') as [Value]  " +
                            " from GoodsReceiptItem  " +
                            " left join ItemMaster on ItemMaster.ItemID=GoodsReceiptItem.Itemid  " +
                            " left join Division on Division.ID=ItemMaster.DivisionID  " +
                            " left join GoodReceipt on GoodReceipt.POReceiptID=GoodsReceiptItem.POReceiptID  " +
                            " left join DealerMaster on DealerMaster.DealerID=GoodReceipt.DealerID  " +
                            " left join InvoiceHDR on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo  " +
                            " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateid  " +
                            " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                            " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                            " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                            " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                           @" left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                              left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID     " +
                            " left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  " +
                           wheretext + GroupText ;
                        }

                        else
                        {
                            Query = @"SELECT " + selectQuery2 + @" dbo.udf_NumberToCurrency (Sum(Quantity),'IND') as [Period 1 Quantity] , 
                                dbo.udf_NumberToCurrency (Sum(Quantity1),'IND') as [Period 2 Quantity], 
convert(varchar,convert(decimal(18,2),(select case when  SUM(Quantity)= Sum(Quantity1) then '0'
 when SUM(Quantity)<>'0' then ((Sum(Quantity1)/SUM(Quantity)-1) * 100)
 when SUM(Quantity)='0' then null
 when  SUM(Quantity)= Sum(Quantity1) then '0' end))) +'%' as [Quantity Growth],dbo.udf_NumberToCurrency (SUM(Value),'IND') AS [Period 1 Value],  dbo.udf_NumberToCurrency (SUM(Value1),'IND') AS [Period 2 Value]
,convert(varchar,convert(decimal(18,2),(select case when  SUM(Value)= Sum(Value1) then '0'
 when SUM(Value)<>'0' then ((SUM(Value1)/SUM(Value)-1) * 100)
 when SUM(Value)='0' then null end))) +'%' as [Value Growth]
                                FROM(
                                select  " + Subquerytext + @"
                                 GoodsReceiptItem.ReceiptQty as Quantity, 0 AS Quantity1, (case when InvoiceHDR.InvoiceAmount is null then '0' else InvoiceHDR.InvoiceAmount end) as Value, 0 AS Value1
                                 from GoodsReceiptItem
                                   left join ItemMaster on ItemMaster.ItemID=GoodsReceiptItem.Itemid  
                             left join Division on Division.ID=ItemMaster.DivisionID  
                             left join GoodReceipt on GoodReceipt.POReceiptID=GoodsReceiptItem.POReceiptID  
                             left join DealerMaster on DealerMaster.DealerID=GoodReceipt.DealerID  
                             left join InvoiceHDR on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo  
                             left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateid  
                             left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  
                             left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  
                             left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  
                             left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                             left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                             left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID 
                             left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  
                                 " + wheretext + @"
                                   UNION ALL
                                select  " + Subquerytext + @" 0 as Quantity,
                                 GoodsReceiptItem.ReceiptQty as Quantity1, 0 as Value, (case when InvoiceHDR.InvoiceAmount is null then '0' else InvoiceHDR.InvoiceAmount end) as Value1
                                 from GoodsReceiptItem
                                                  left join ItemMaster on ItemMaster.ItemID=GoodsReceiptItem.Itemid  
                             left join Division on Division.ID=ItemMaster.DivisionID  
                             left join GoodReceipt on GoodReceipt.POReceiptID=GoodsReceiptItem.POReceiptID  
                             left join DealerMaster on DealerMaster.DealerID=GoodReceipt.DealerID  
                             left join InvoiceHDR on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo  
                             left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateid  
                             left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  
                             left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  
                             left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  
                             left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                             left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                             left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID   
                             left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  
                                 " + wheretextperiod2 + @"
                                      ) T " + group2text ;
                        }


                    }
                    break;


                case "5":


                    if (FromDateValue != "" && TodateValue != "")
                    {

                        if (wheretext != "")
                        {
                            wheretext = " and idhr.InvoiceDate between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                        else
                        {
                            wheretext = " where idhr.InvoiceDate between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                    }

                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {

                        if (wheretextperiod2 != "")
                        {
                            wheretextperiod2 = " and idhr.InvoiceDate between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                        else
                        {
                            wheretextperiod2 = " where idhr.InvoiceDate between '" + Period2FromDateValue + "'  and '" + Period2TodateValue + "' ";
                        }
                    }
                    if (!String.IsNullOrEmpty(ProductDivison))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDivison))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.Divisionid in (" + ProductDivison.TrimEnd(',') + ") ";
                            }
                        }
                    }


                    if (!String.IsNullOrEmpty(ProductCategory))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductCategory))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.ProductCategory in (" + ProductCategory.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(ProductDescription))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where ItemMaster.itemid in (" + ProductDescription.TrimEnd(',') + ") ";
                            }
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
                            wheretext = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                        }
                    }
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(region))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where RegionMaster.RegionID in (" + region.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(State))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where StateMaster.Region_Code in (" + State.TrimEnd(',') + ") ";
                            }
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
                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (!String.IsNullOrEmpty(Location))
                        {
                            if (wheretextperiod2 != "")
                            {
                                wheretextperiod2 += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretextperiod2 = " where CityMaster.CityCode='" + Location.TrimEnd(',') + ") ";
                            }
                        }
                    }
                    if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                    {
                        if (!String.IsNullOrEmpty(Dealers))
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                            }
                        }
                        else
                        {
                            if (wheretext != "")
                            {
                                wheretext += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                            else
                            {
                                wheretext = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                            }
                        }

                    }


                    if (Period2FromDateValue != "" && Period2TodateValue != "")
                    {
                        if (Designation1 == "2" || Designation1 == "4" || Designation1 == "7" || Designation1 == "5" || Designation1 == "9" || Designation1 == "14")
                        {
                            if (!String.IsNullOrEmpty(Dealers))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + Dealers.TrimEnd(',') + ") ";
                                }
                            }
                            else
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += " and DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
                                else
                                {
                                    wheretextperiod2 = " where DealerMaster.DealerID in (" + "select DealerId from dealermaster where SE_OR_SSE=" + Employee1.TrimEnd(',') + " or ASM =" + Employee1.TrimEnd(',') + " or ZSM=" + Employee1.TrimEnd(',') + " or RSM=" + Employee1.TrimEnd(',') + ") ";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(Employee))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + Employee.TrimEnd(',') + " ) or ASM in (" + Employee.TrimEnd(',') + ") or RSM in( " + Employee.TrimEnd(',') + ") or ZSM  in (" + Employee.TrimEnd(',') + ") )";
                                }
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
                                wheretext = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                            }
                        }
                        if (Period2FromDateValue != "" && Period2TodateValue != "")
                        {
                            if (!String.IsNullOrEmpty(UserName))
                            {
                                if (wheretextperiod2 != "")
                                {
                                    wheretextperiod2 += "  and (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                                else
                                {
                                    wheretextperiod2 = " where (SE_OR_SSE in (" + UserName.TrimEnd(',') + " ) or ASM in (" + UserName.TrimEnd(',') + ") or RSM in( " + UserName.TrimEnd(',') + ") or ZSM  in (" + UserName.TrimEnd(',') + ") )";
                                }
                            }
                        }

                    }
                    if (count != 0)
                    {

                    }
                    if (count != 0)
                    {
                        if (wheretextperiod2 == "")
                        {
                            Query = " select " + selecttext + "  dbo.udf_NumberToCurrency (sum(idm.InvoiceQty),'IND') as [Quantity] , dbo.udf_NumberToCurrency (sum(idhr.InvoiceAmount),'IND') as [Value]  " +
                      " from InvoiceDetailMaster idm  " +
                      " left join InvoiceHDR idhr on idhr.InvoiceID=idm.InvoiceID  " +
                      " left join ItemMaster on ItemMaster.ItemNo=idm.ItemID  " +
                      " left join Division on Division.ID=ItemMaster.DivisionID  " +
                      " left join DealerMaster on DealerMaster.Dealer_SAP_ID=idhr.Payer  " +
                      " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                      " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  " +
                      " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  " +
                      " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                      " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                     @" left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                         left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID    " +
                      " left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  " +
                       wheretext + GroupText ;
                        }

                        else
                        {
                            Query = @"SELECT " + selectQuery2 + @" dbo.udf_NumberToCurrency (Sum(Quantity),'IND')  as [Period 1 Quantity] , 
                                dbo.udf_NumberToCurrency (Sum(Quantity1),'IND')  as [Period 2 Quantity],
convert(varchar,convert(decimal(18,2),(select case when  SUM(Quantity)= Sum(Quantity1) then '0'
 when SUM(Quantity)<>'0' then ((Sum(Quantity1)/SUM(Quantity)-1) * 100)
 when SUM(Quantity)='0' then null
 when  SUM(Quantity)= Sum(Quantity1) then '0' end))) +'%' as [Quantity Growth],dbo.udf_NumberToCurrency (SUM(Value),'IND') AS [Period 1 Value], dbo.udf_NumberToCurrency (SUM(Value1),'IND')  AS [Period 2 Value]
,convert(varchar,convert(decimal(18,2),(select case when  SUM(Value)= Sum(Value1) then '0'
 when SUM(Value)<>'0' then ((SUM(Value1)/SUM(Value)-1) * 100)
 when SUM(Value)='0' then null end))) +'%' as [Value Growth]
                                FROM(
                                select  " + Subquerytext + @"
                                 idm.InvoiceQty as Quantity, 0 AS Quantity1, idhr.InvoiceAmount as Value, 0 AS Value1
                                 from InvoiceDetailMaster idm 
                                   left join InvoiceHDR idhr on idhr.InvoiceID=idm.InvoiceID  
                                  left join ItemMaster on ItemMaster.ItemNo=idm.ItemID  
                                  left join Division on Division.ID=ItemMaster.DivisionID  
                                   left join DealerMaster on DealerMaster.Dealer_SAP_ID=idhr.Payer  
                                   left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  
                                   left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  
                                   left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  
                                   left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  
                                   left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                                   left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID
                                   left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory    
                                 " + wheretext + @"
                                   UNION ALL
                                select  " + Subquerytext + @" 0 as Quantity,
                                 idm.InvoiceQty as Quantity1, 0 as Value, idhr.InvoiceAmount as Value1
                                 from InvoiceDetailMaster idm 
                                 left join InvoiceHDR idhr on idhr.InvoiceID=idm.InvoiceID  
                                  left join ItemMaster on ItemMaster.ItemNo=idm.ItemID  
                                  left join Division on Division.ID=ItemMaster.DivisionID  
                                   left join DealerMaster on DealerMaster.Dealer_SAP_ID=idhr.Payer  
                                   left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  
                                   left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code  
                                   left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid  
                                   left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  
                                   left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  
                                   left join DealerSalesEmployeeAllocation DSEA on DSEA.DealerID=DealerMaster.DealerID 
                                 left join UserMaster umse_sse on DSEA.UserID = umse_sse.UserID  
                                   left Join ProductCategoryMaster on  ProductCategoryMaster.ID=ItemMaster.ProductCategory  
                                 " + wheretextperiod2 + @"
                                      ) T " + group2text ;
                        }


                    }
                    break;


            }
            if (count != 0)
            {
                SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
                DataSet ds = new DataSet();
                SqlCommand cmd = new SqlCommand(Query, Con);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);


                html = ds.Tables[0].Rows.Count.ToString();

            }
            return html;
        }
        #endregion
    }
}
