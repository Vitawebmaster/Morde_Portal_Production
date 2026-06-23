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

    public partial class testSummary : System.Web.UI.Page
    {
        SummaryReportDataAccess smds = new SummaryReportDataAccess();
        SummaryReportDTO smdto = new SummaryReportDTO();
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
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

        #region  BindProduct Description
        [WebMethod]
        public static string BindProductDescription(string ProductDivisionID)
        {
            SummaryReportDataAccess objSummary = new SummaryReportDataAccess();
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
        public static string FilterValuesforPO(string FromDateValue, string TodateValue, string ProductDivison, string ProductDescription,
            string region, string State, string Location, string Dealers, string Designation, string Designation1, string Employee,string Employee1, string UserName)
        {
            int count = 0;
            string str = "";
            string wheretext = ""; string output = "";


            if (FromDateValue != "" && TodateValue != "")
            {
                //  DateTime FromDate = DateTime.Parse(FromDateValue);
                //     string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                // DateTime ToDate = DateTime.Parse(TodateValue);
                //    string ProperToDate = ToDate.ToString();
                if (wheretext != "")
                {
                    wheretext = " and PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                }
                else
                {
                    wheretext = " where PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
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
            if (!String.IsNullOrEmpty(Location))
            {
                if (wheretext != "")
                {
                    wheretext += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                }
            }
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

            }

            if (!String.IsNullOrEmpty(Designation1))
            {
                if (!String.IsNullOrEmpty(Employee1))
                {
                    if (wheretext != "")
                    {
                        wheretext += "  and (SE_OR_SSE in (" + Employee1.TrimEnd(',') + " ) or ASM in (" + Employee1.TrimEnd(',') + ") or RSM in( " + Employee1.TrimEnd(',') + ") or ZSM  in (" + Employee1.TrimEnd(',') + ") )";
                    }
                    else
                    {
                        wheretext = " where (SE_OR_SSE in (" + Employee1.TrimEnd(',') + " ) or ASM in (" + Employee1.TrimEnd(',') + ") or RSM in( " + Employee1.TrimEnd(',') + ") or ZSM  in (" + Employee1.TrimEnd(',') + ") )";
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

            }


            str = " select Division.Description as Division,ItemMaster.Description,RegionMaster.RegionName as Region,StateMaster.State," +
                    " CityMaster.Name as Location,umasm.Name as ASM,umse_sse.Name as [SE or SSE],DealerMaster.Dealer_SAP_ID as [SAP Code],DealerName as [Dealer Name], " +
                    " sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value " +
                    " from PurchaseOrderItem " +
                    " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID " +
                    " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID " +
                    " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID " +
                    " left join CityMaster on DealerMaster.DealerCity=CityMaster.CityCode and DealerMaster.RegionStateID=CityMaster.RegionCode " +
                    " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code " +
                    " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid " +
                    " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID " +
                    " left join POItemPriceDLT on PurchaseOrderItem.POItemID=POItemPriceDLT.POItemID " +
                    " left join Division on Division.ID=ItemMaster.DivisionID " +
                    " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID " +
                    " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID " +
                      wheretext +
                    " group by Division.Description,ItemMaster.Description,RegionMaster.RegionName, " +
                    " StateMaster.State,CityMaster.Name,umasm.Name,umse_sse.Name,DealerMaster.Dealer_SAP_ID,DealerName ";

            if (count == 0)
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
                    //lbltotalValue.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    object sumObject1;
                    decimal a1;
                    sumObject1 = table.Compute("Sum(Quantity)", "");
                    //lblQuantity.Text = sumObject1.ToString();
                    a1 = Convert.ToDecimal(sumObject1);
                    output = a.ToString("#,##0.##") + "#$#" + a1.ToString("#,##0.##");
                    //lblQuantity.Text = a1.ToString("#,##0.##");
                    //lbltotalValue.Text = a.ToString("#,##0.##");
                }
            }
            return output;
        }

        [WebMethod]
        public static string FilterValuesforSO(string FromDateValue, string TodateValue, string ProductDivison, string ProductDescription,
            string region, string State, string Location, string Dealers, string Designation, string Designation1, string Employee, string Employee1, string UserName)
        {
            int count = 0;
            string str = "";
            string wheretext = ""; string output = "";
            if (FromDateValue != "" && TodateValue != "")
            {
                DateTime FromDate = DateTime.Parse(FromDateValue);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                DateTime ToDate = DateTime.Parse(TodateValue);
                string ProperToDate = ToDate.ToString();
                if (wheretext != "")
                {
                    wheretext = " and PurchaseOrder.WhenEntered between '" + FromDate + "'  and '" + ToDate + "' ";
                }
                else
                {
                    wheretext = " where PurchaseOrder.WhenEntered between '" + FromDate + "'  and '" + ToDate + "' ";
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
            if (!String.IsNullOrEmpty(Location))
            {
                if (wheretext != "")
                {
                    wheretext += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                }
            }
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

            }

            if (!String.IsNullOrEmpty(Designation1))
            {
                if (!String.IsNullOrEmpty(Employee1))
                {
                    if (wheretext != "")
                    {
                        wheretext += "  and (SE_OR_SSE in (" + Employee1.TrimEnd(',') + " ) or ASM in (" + Employee1.TrimEnd(',') + ") or RSM in( " + Employee1.TrimEnd(',') + ") or ZSM  in (" + Employee1.TrimEnd(',') + ") )";
                    }
                    else
                    {
                        wheretext = " where (SE_OR_SSE in (" + Employee1.TrimEnd(',') + " ) or ASM in (" + Employee1.TrimEnd(',') + ") or RSM in( " + Employee1.TrimEnd(',') + ") or ZSM  in (" + Employee1.TrimEnd(',') + ") )";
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

            }

            str = " select Division.Description as Division,ItemMaster.Description,RegionMaster.RegionName as Region,StateMaster.State,(CityMaster.Name) as [Location] , " +
                     " umasm.Name as ASM,umse.Name as [SE or SSE],DealerMaster.Dealer_SAP_ID as [SAP Code] ,DealerMaster.DealerName as [Dealer Name], " +
                     " sum(SalesOrderItems.Quantity) as Quantity,sum(SubTotal) as Value " +
                     " from SalesOrderItems " +
                     " left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID " +
                     " left join Division on Division.ID=ItemMaster.DivisionID " +
                     " left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID " +
                     " left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID " +
                     " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID " +
                     " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID " +
                     " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID " +
                     " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID " +
                     " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID " +
                     " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode " +
                     wheretext +
                     " group by Division.Description ,ItemMaster.Description,RegionMaster.RegionName ,StateMaster.State,CityMaster.Name , " +
                     " umasm.Name ,umse.Name ,DealerMaster.Dealer_SAP_ID ,DealerMaster.DealerName ";
            if (count == 0)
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
                    //lbltotalValue.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    object sumObject1;
                    decimal a1;
                    sumObject1 = table.Compute("Sum(Quantity)", "");
                    //lblQuantity.Text = sumObject1.ToString();
                    a1 = Convert.ToDecimal(sumObject1);
                    output = a.ToString("#,##0.##") + "#$#" + a1.ToString("#,##0.##");
                    //lblQuantity.Text = a1.ToString("#,##0.##");
                    //lbltotalValue.Text = a.ToString("#,##0.##");
                }
            }
            return output;

        }

        [WebMethod]
        public static string FilterValuesforBilling(string FromDateValue, string TodateValue, string ProductDivison, string ProductDescription,
            string region, string State, string Location, string Dealers, string Designation, string Designation1, string Employee, string Employee1, string UserName)
        {
            int count = 0;
            string str = "";
            string wheretext = ""; string output = "";
            if (FromDateValue != "" && TodateValue != "")
            {
                DateTime FromDate = DateTime.Parse(FromDateValue);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                DateTime ToDate = DateTime.Parse(TodateValue);
                string ProperToDate = ToDate.ToString();
                if (wheretext != "")
                {
                    wheretext = " and PurchaseOrder.WhenEntered between '" + FromDate + "'  and '" + ToDate + "' ";
                }
                else
                {
                    wheretext = " where PurchaseOrder.WhenEntered between '" + FromDate + "'  and '" + ToDate + "' ";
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
            if (!String.IsNullOrEmpty(Location))
            {
                if (wheretext != "")
                {
                    wheretext += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                }
            }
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

            }

            if (!String.IsNullOrEmpty(Designation1))
            {
                if (!String.IsNullOrEmpty(Employee1))
                {
                    if (wheretext != "")
                    {
                        wheretext += "  and (SE_OR_SSE in (" + Employee1.TrimEnd(',') + " ) or ASM in (" + Employee1.TrimEnd(',') + ") or RSM in( " + Employee1.TrimEnd(',') + ") or ZSM  in (" + Employee1.TrimEnd(',') + ") )";
                    }
                    else
                    {
                        wheretext = " where (SE_OR_SSE in (" + Employee1.TrimEnd(',') + " ) or ASM in (" + Employee1.TrimEnd(',') + ") or RSM in( " + Employee1.TrimEnd(',') + ") or ZSM  in (" + Employee1.TrimEnd(',') + ") )";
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

            }


            str = " select Division.Description as Division,ItemMaster.Description,RegionName as Region,StateMaster.State, " +
                      " (CityMaster.Name) as [Location],umasm.Name as ASM,umse.Name as [SE or SSE],DealerMaster.Dealer_SAP_ID as [SAP code], " +
                      " DealerMaster.DealerName, " +
                      " sum(convert(decimal,SalesOrderBillItems.BilledQty)) as Quantity, " +
                      " sum(SalesOrderBillItems.UnitPrice) as Value " +
                      " from SalesOrderBillItems " +
                      " left join ItemMaster on ItemMaster.ItemID=SalesOrderBillItems.itemId " +
                      " left join Division on Division.ID=ItemMaster.DivisionID " +
                      " left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId " +
                      " left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID " +
                      " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID " +
                      " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID " +
                      " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID " +
                      " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID " +
                      " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID " +
                      " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode " +
                      wheretext +
                      " group by  Division.Description ,ItemMaster.Description,RegionName,StateMaster.State," +
                      " CityMaster.Name,umasm.Name ,umse.Name ,DealerMaster.Dealer_SAP_ID , " +
                      " DealerMaster.DealerName ";
            if (count == 0)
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
                    //lbltotalValue.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    object sumObject1;
                    decimal a1;
                    sumObject1 = table.Compute("Sum(Quantity)", "");
                    //lblQuantity.Text = sumObject1.ToString();
                    a1 = Convert.ToDecimal(sumObject1);
                    output = a.ToString("#,##0.##") + "#$#" + a1.ToString("#,##0.##");
                    //lblQuantity.Text = a1.ToString("#,##0.##");
                    //lbltotalValue.Text = a.ToString("#,##0.##");
                }
            }
            return output;

        }

        [WebMethod]
        public static string FilterValuesforGR(string FromDateValue, string TodateValue, string ProductDivison, string ProductDescription,
            string region, string State, string Location, string Dealers, string Designation, string Designation1, string Employee, string Employee1, string UserName)
        {
            int count = 0;
            string str = "";
            string wheretext = ""; string output = "";
            if (FromDateValue != "" && TodateValue != "")
            {
                DateTime FromDate = DateTime.Parse(FromDateValue);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                DateTime ToDate = DateTime.Parse(TodateValue);
                string ProperToDate = ToDate.ToString();
                if (wheretext != "")
                {
                    wheretext = " and PurchaseOrder.WhenEntered between '" + FromDate + "'  and '" + ToDate + "' ";
                }
                else
                {
                    wheretext = " where PurchaseOrder.WhenEntered between '" + FromDate + "'  and '" + ToDate + "' ";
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
            if (!String.IsNullOrEmpty(Location))
            {
                if (wheretext != "")
                {
                    wheretext += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                }
            }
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

            }

            if (!String.IsNullOrEmpty(Designation1))
            {
                if (!String.IsNullOrEmpty(Employee1))
                {
                    if (wheretext != "")
                    {
                        wheretext += "  and (SE_OR_SSE in (" + Employee1.TrimEnd(',') + " ) or ASM in (" + Employee1.TrimEnd(',') + ") or RSM in( " + Employee1.TrimEnd(',') + ") or ZSM  in (" + Employee1.TrimEnd(',') + ") )";
                    }
                    else
                    {
                        wheretext = " where (SE_OR_SSE in (" + Employee1.TrimEnd(',') + " ) or ASM in (" + Employee1.TrimEnd(',') + ") or RSM in( " + Employee1.TrimEnd(',') + ") or ZSM  in (" + Employee1.TrimEnd(',') + ") )";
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

            }

            str = " select Division.Description as Division,itemmaster.Description,RegionMaster.RegionName as [Region],StateMaster.State,CityMaster.Name as Location, " +
                      " umasm.Name as ASM,umse.Name as [SE or SSE],DealerMaster.Dealer_SAP_ID as [SAP Code],DealerMaster.DealerName," +
                      " sum(GoodsReceiptItem.ReceiptQty) as Quantity," +
                      " sum(case when InvoiceHDR.InvoiceAmount is null then '0' else InvoiceHDR.InvoiceAmount end) as [Value] " +
                      " from GoodsReceiptItem " +
                      " left join ItemMaster on ItemMaster.ItemID=GoodsReceiptItem.Itemid " +
                      " left join Division on Division.ID=ItemMaster.DivisionID " +
                      " left join GoodReceipt on GoodReceipt.POReceiptID=GoodsReceiptItem.POReceiptID " +
                      " left join DealerMaster on DealerMaster.DealerID=GoodReceipt.DealerID " +
                      " left join InvoiceHDR on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo " +
                      " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateid " +
                      " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID " +
                      " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID " +
                      " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode " +
                      " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID " +
                      " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID " +
                      wheretext +
                      " group by Division.Description,itemmaster.Description,RegionMaster.RegionName,StateMaster.State,CityMaster.Name , " +
                      " umasm.Name ,umse.Name,DealerMaster.Dealer_SAP_ID,DealerMaster.DealerName ";
            if (count == 0)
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
                    //lbltotalValue.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    object sumObject1;
                    decimal a1;
                    sumObject1 = table.Compute("Sum(Quantity)", "");
                    //lblQuantity.Text = sumObject1.ToString();
                    a1 = Convert.ToDecimal(sumObject1);
                    output = a.ToString("#,##0.##") + "#$#" + a1.ToString("#,##0.##");
                    //lblQuantity.Text = a1.ToString("#,##0.##");
                    //lbltotalValue.Text = a.ToString("#,##0.##");
                }
            }
            return output;

        }

        [WebMethod]
        public static string FilterValuesforInvoice(string FromDateValue, string TodateValue, string ProductDivison, string ProductDescription,
            string region, string State, string Location, string Dealers, string Designation, string Designation1, string Employee, string Employee1, string UserName)
        {
            int count = 0;
            string str = "";
            string wheretext = ""; string output = "";
            if (FromDateValue != "" && TodateValue != "")
            {
                DateTime FromDate = DateTime.Parse(FromDateValue);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                DateTime ToDate = DateTime.Parse(TodateValue);
                string ProperToDate = ToDate.ToString();
                if (wheretext != "")
                {
                    wheretext = " and PurchaseOrder.WhenEntered between '" + FromDate + "'  and '" + ToDate + "' ";
                }
                else
                {
                    wheretext = " where PurchaseOrder.WhenEntered between '" + FromDate + "'  and '" + ToDate + "' ";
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
            if (!String.IsNullOrEmpty(Location))
            {
                if (wheretext != "")
                {
                    wheretext += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                }
                else
                {
                    wheretext = " where CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                }
            }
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

            }

            if (!String.IsNullOrEmpty(Designation1))
            {
                if (!String.IsNullOrEmpty(Employee1))
                {
                    if (wheretext != "")
                    {
                        wheretext += "  and (SE_OR_SSE in (" + Employee1.TrimEnd(',') + " ) or ASM in (" + Employee1.TrimEnd(',') + ") or RSM in( " + Employee1.TrimEnd(',') + ") or ZSM  in (" + Employee1.TrimEnd(',') + ") )";
                    }
                    else
                    {
                        wheretext = " where (SE_OR_SSE in (" + Employee1.TrimEnd(',') + " ) or ASM in (" + Employee1.TrimEnd(',') + ") or RSM in( " + Employee1.TrimEnd(',') + ") or ZSM  in (" + Employee1.TrimEnd(',') + ") )";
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

            }

            str = " select  Division.Description as Division,ItemMaster.Description,RegionMaster.RegionName as Region,StateMaster.State,CityMaster.Name as Location, " +
                      " umasm.Name as ASM,umse.Name as [SE or SSE], " +
                      " idhr.Payer as [SAP Code], " +
                      " DealerMaster.DealerName as [Dealer Name], sum(idm.InvoiceQty) as [Quantity] ,sum(idhr.InvoiceAmount) as [Value] " +
                      " from InvoiceDetailMaster idm " +
                      " left join InvoiceHDR idhr on idhr.InvoiceID=idm.InvoiceID " +
                      " left join ItemMaster on ItemMaster.ItemNo=idm.ItemID " +
                      " left join Division on Division.ID=ItemMaster.DivisionID " +
                      " left join DealerMaster on DealerMaster.Dealer_SAP_ID=idhr.Payer " +
                      " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID " +
                      " left join RegionStateMaster on RegionStateMaster.StateID=StateMaster.Region_Code " +
                      " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.zoneid " +
                      " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode " +
                      " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID " +
                      " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID " +
                        wheretext +
                      " group by Division.Description ,ItemMaster.Description,RegionMaster.RegionName,StateMaster.State,CityMaster.Name, " +
                      " umasm.Name ,umse.Name , " +
                      " idhr.Payer, " +
                      " DealerMaster.DealerName ";
            if (count == 0)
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
                    //lbltotalValue.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    object sumObject1;
                    decimal a1;
                    sumObject1 = table.Compute("Sum(Quantity)", "");
                    //lblQuantity.Text = sumObject1.ToString();
                    a1 = Convert.ToDecimal(sumObject1);
                    output = a.ToString("#,##0.##") + "#$#" + a1.ToString("#,##0.##");
                    //lblQuantity.Text = a1.ToString("#,##0.##");
                    //lbltotalValue.Text = a.ToString("#,##0.##");
                }
            }
            return output;

        }
        #endregion

        #region BindGrid  
        [WebMethod]
        public static string BindGridview(string DocumentType, string FromDateValue, string TodateValue, string ProductDivison, string ProductDescription,
            string region, string State, string Location, string Dealers, string Designation, string Designation1, string Employee, string Employee1, string UserName, string GridType)
        {
            int count = 0;
            string str = "";
            string wheretext = ""; string output = "";
            string Query = "";
            switch (DocumentType)
            {
                case "1":

                    string table = "";
                    if (FromDateValue != "" && TodateValue != "")
                    {
                        //DateTime FromDate = DateTime.Parse(FromDateValue);
                        //string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                        //DateTime ToDate = DateTime.Parse(TodateValue);
                        //string ProperToDate = ToDate.ToString();
                        if (wheretext != "")
                        {
                            wheretext = " and PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                        else
                        {
                            wheretext = " where PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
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

                    }

                    if (!String.IsNullOrEmpty(Designation1))
                    {
                        if (!String.IsNullOrEmpty(Employee1))
                        {
                            if (wheretext != "")
                            {
                                wheretext += "  and (SE_OR_SSE in (" + Employee1.TrimEnd(',') + " ) or ASM in (" + Employee1.TrimEnd(',') + ") or RSM in( " + Employee1.TrimEnd(',') + ") or ZSM  in (" + Employee1.TrimEnd(',') + ") )";
                            }
                            else
                            {
                                wheretext = " where (SE_OR_SSE in (" + Employee1.TrimEnd(',') + " ) or ASM in (" + Employee1.TrimEnd(',') + ") or RSM in( " + Employee1.TrimEnd(',') + ") or ZSM  in (" + Employee1.TrimEnd(',') + ") )";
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

                    }

                    switch (GridType.ToLower())
                    {
                        case "productdivision":
                            Query = " select Division.Description as Division,  sum(Qty) as Quantity," +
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
                        " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID  " +
                       wheretext +
                        " group by Division.Description";
                            break;

                        case "productdescription":
                            Query = " select ItemMaster.Description,sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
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
                           " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID  " +
                         wheretext +
                           " group by ItemMaster.Description ";
                            break;
                        case "region":
                            Query = " select RegionMaster.RegionName as Region," +
                          " sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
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
                          " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID  " +
                          wheretext +
                          " group by RegionMaster.RegionName  ";
                            break;

                        case "state":
                            Query = " select StateMaster.State, sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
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
                            " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID  " +
                            wheretext +
                            " group by StateMaster.State ";
                            break;

                        case "location":
                            Query = "  select CityMaster.Name as Location, sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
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
                            " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID  " +
                           wheretext +
                            " group by CityMaster.Name ";
                            break;
                        case "dealer":
                            Query = " select DealerName as [Dealer Name],  " +
                            " sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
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
                            " left join UserMaster umse_sse on DealerMaster.SE_OR_SSE=umse_sse.UserID " +
                          wheretext +
                            " group by DealerName ";
                            break;
                    }

                    break;

                case "2":

                    if (FromDateValue != "" && TodateValue != "")
                    {
                        //DateTime FromDate = DateTime.Parse(FromDateValue);
                        //string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                        //DateTime ToDate = DateTime.Parse(TodateValue);
                        //string ProperToDate = ToDate.ToString();
                        if (wheretext != "")
                        {
                            wheretext = " and PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                        else
                        {
                            wheretext = " where PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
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
                    if (!String.IsNullOrEmpty(Location))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                        }
                    }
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
                    switch (GridType.ToLower())
                    {
                        case "productdivision":
                            Query = " select Division.Description as Division,  " +
                            " sum(SalesOrderItems.Quantity) as Quantity,sum(SubTotal) as Value  from SalesOrderItems  " +
                            " left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID  " +
                            " left join Division on Division.ID=ItemMaster.DivisionID  " +
                            " left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID  " +
                            " left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID  " +
                            " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                            " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                            " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                            " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                            " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                             wheretext +
                            " group by Division.Description ";
                            break;

                        case "productdescription":
                            Query = " select ItemMaster.Description,sum(SalesOrderItems.Quantity) as Quantity,sum(SubTotal) as Value  from SalesOrderItems  " +
                            " left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID  " +
                            " left join Division on Division.ID=ItemMaster.DivisionID  " +
                            " left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID  " +
                            " left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID  " +
                            " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                            " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                            " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                            " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                            " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                           wheretext +
                            " group by ItemMaster.Description ";
                            break;
                        case "region":
                            Query = " select RegionMaster.RegionName as Region, sum(SalesOrderItems.Quantity) as Quantity,sum(SubTotal) as Value  from SalesOrderItems  " +
                            " left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID  " +
                            " left join Division on Division.ID=ItemMaster.DivisionID  " +
                            " left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID  " +
                            " left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID  " +
                            " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                            " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                            " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                            " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                            " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                           wheretext +
                            " group by RegionMaster.RegionName  ";
                            break;

                        case "state":
                            Query = "  select StateMaster.State,  sum(SalesOrderItems.Quantity) as Quantity," +
                            " sum(SubTotal) as Value  from SalesOrderItems  " +
                            " left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID  " +
                            " left join Division on Division.ID=ItemMaster.DivisionID  " +
                            " left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID  " +
                            " left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID  " +
                            " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                            " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                            " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                            " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                            " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                          wheretext +
                            " group by StateMaster.State ";
                            break;

                        case "location":
                            Query = "   select (CityMaster.Name) as [Location] ,  sum(SalesOrderItems.Quantity) as Quantity," +
                            " sum(SubTotal) as Value  from SalesOrderItems " +
                            "  left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID  " +
                            "  left join Division on Division.ID=ItemMaster.DivisionID  " +
                            "  left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID  " +
                            "  left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID  " +
                            "  left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                            "  left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                            "  left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                            "  left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                            "  left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                            "  left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode " +
                           wheretext +
                            "   group by CityMaster.Name  ";
                            break;
                        case "dealer":
                            Query = "  select DealerMaster.DealerName as [Dealer Name],  " +
                            " sum(SalesOrderItems.Quantity) as Quantity,sum(SubTotal) as Value  from SalesOrderItems  " +
                            " left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID  " +
                            " left join Division on Division.ID=ItemMaster.DivisionID  " +
                            " left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID  " +
                            " left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID  " +
                            " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                            " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                            " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                            " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                            " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                           wheretext +
                            " group by DealerMaster.DealerName  ";
                            break;
                    }

                    break;

                case "3":


                    if (FromDateValue != "" && TodateValue != "")
                    {
                        //DateTime FromDate = DateTime.Parse(FromDateValue);
                        //string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                        //DateTime ToDate = DateTime.Parse(TodateValue);
                        //string ProperToDate = ToDate.ToString();
                        if (wheretext != "")
                        {
                            wheretext = " and PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                        else
                        {
                            wheretext = " where PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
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
                    if (!String.IsNullOrEmpty(Location))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                        }
                    }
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
                    switch (GridType.ToLower())
                    {
                        case "productdivision":
                            Query = " select Division.Description as Division, " +
                            " sum(convert(decimal,SalesOrderBillItems.BilledQty)) as Quantity,  " +
                            " sum(SalesOrderBillItems.UnitPrice) as Value  from SalesOrderBillItems  " +
                            " left join ItemMaster on ItemMaster.ItemID=SalesOrderBillItems.itemId  " +
                            " left join Division on Division.ID=ItemMaster.DivisionID  " +
                            " left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId  " +
                            " left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID  " +
                            " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                            " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                            " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                            " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                            " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                           wheretext +
                            " group by  Division.Description ";
                            break;

                        case "productdescription":
                            Query = " select ItemMaster.Description,sum(convert(decimal,SalesOrderBillItems.BilledQty)) as Quantity,  " +
                            " sum(SalesOrderBillItems.UnitPrice) as Value  from SalesOrderBillItems  " +
                            " left join ItemMaster on ItemMaster.ItemID=SalesOrderBillItems.itemId  " +
                            " left join Division on Division.ID=ItemMaster.DivisionID  " +
                            " left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId  " +
                            " left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID  " +
                            " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                            " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                            " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                            " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                            " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                          wheretext +
                            " group by  ItemMaster.Description ";
                            break;
                        case "region":
                            Query = " select RegionName as Region,sum(convert(decimal,SalesOrderBillItems.BilledQty)) as Quantity,  " +
                            " sum(SalesOrderBillItems.UnitPrice) as Value  from SalesOrderBillItems  " +
                            " left join ItemMaster on ItemMaster.ItemID=SalesOrderBillItems.itemId  " +
                            " left join Division on Division.ID=ItemMaster.DivisionID  " +
                            " left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId  " +
                            " left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID  " +
                            " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                            " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                            " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                            " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                            " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                          wheretext +
                            " group by  RegionName ";
                            break;

                        case "state":
                            Query = "  select StateMaster.State, sum(convert(decimal,SalesOrderBillItems.BilledQty)) as Quantity,  " +
                            " sum(SalesOrderBillItems.UnitPrice) as Value  from SalesOrderBillItems  " +
                            " left join ItemMaster on ItemMaster.ItemID=SalesOrderBillItems.itemId  " +
                            " left join Division on Division.ID=ItemMaster.DivisionID  " +
                            " left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId  " +
                            " left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID  " +
                            " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                            " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                            " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                            " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                            " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                           wheretext +
                            " group by  StateMaster.State ";
                            break;

                        case "location":
                            Query = "  select (CityMaster.Name) as [Location],sum(convert(decimal,SalesOrderBillItems.BilledQty)) as Quantity,  " +
                            " sum(SalesOrderBillItems.UnitPrice) as Value  from SalesOrderBillItems  " +
                            " left join ItemMaster on ItemMaster.ItemID=SalesOrderBillItems.itemId  " +
                            " left join Division on Division.ID=ItemMaster.DivisionID  " +
                            " left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId  " +
                            " left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID  " +
                            " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                            " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                            " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                            " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                            " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                           wheretext +
                            " group by  CityMaster.Name ";
                            break;
                        case "dealer":
                            Query = "  select  DealerMaster.DealerName,  " +
                            " sum(convert(decimal,SalesOrderBillItems.BilledQty)) as Quantity,  " +
                            " sum(SalesOrderBillItems.UnitPrice) as Value  from SalesOrderBillItems  " +
                            " left join ItemMaster on ItemMaster.ItemID=SalesOrderBillItems.itemId  " +
                            " left join Division on Division.ID=ItemMaster.DivisionID  " +
                            " left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId  " +
                            " left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID  " +
                            " left join UserMaster umasm on DealerMaster.ASM=umasm.UserID  " +
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                            " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID  " +
                            " left join RegionStateMaster on StateMaster.Region_Code=RegionStateMaster.StateID  " +
                            " left join RegionMaster on RegionMaster.RegionID=RegionStateMaster.ZoneID  " +
                            " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode  " +
                           wheretext +
                            " group by   DealerMaster.DealerName  ";
                            break;
                    }

                    break;

                case "4":


                    if (FromDateValue != "" && TodateValue != "")
                    {
                        //DateTime FromDate = DateTime.Parse(FromDateValue);
                        //string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                        //DateTime ToDate = DateTime.Parse(TodateValue);
                        //string ProperToDate = ToDate.ToString();
                        if (wheretext != "")
                        {
                            wheretext = " and PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                        else
                        {
                            wheretext = " where PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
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
                    if (!String.IsNullOrEmpty(Location))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                        }
                    }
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

                    switch (GridType.ToLower())
                    {
                        case "productdivision":
                            Query = " select Division.Description as Division,sum(GoodsReceiptItem.ReceiptQty) as Quantity, " +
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
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                           wheretext +
                            " group by Division.Description ";
                            break;

                        case "productdescription":
                            Query = " select itemmaster.Description,sum(GoodsReceiptItem.ReceiptQty) as Quantity, " +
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
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                          wheretext +
                            " group by itemmaster.Description ";
                            break;
                        case "region":
                            Query = " select RegionMaster.RegionName as [Region],sum(GoodsReceiptItem.ReceiptQty) as Quantity, " +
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
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                            wheretext +
                            " group by RegionMaster.RegionName ";
                            break;

                        case "state":
                            Query = "  select StateMaster.State,sum(GoodsReceiptItem.ReceiptQty) as Quantity, " +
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
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                          wheretext +
                            " group by StateMaster.State ";
                            break;

                        case "location":
                            Query = "    select CityMaster.Name as Location,sum(GoodsReceiptItem.ReceiptQty) as Quantity, " +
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
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                           wheretext +
                            " group by CityMaster.Name  ";
                            break;
                        case "dealer":
                            Query = "   select DealerMaster.DealerName, " +
                            " sum(GoodsReceiptItem.ReceiptQty) as Quantity, " +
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
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                            wheretext +
                            " group by DealerMaster.DealerName  ";
                            break;
                    }

                    break;

                case "5":


                    if (FromDateValue != "" && TodateValue != "")
                    {
                        //DateTime FromDate = DateTime.Parse(FromDateValue);
                        //string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                        //DateTime ToDate = DateTime.Parse(TodateValue);
                        //string ProperToDate = ToDate.ToString();
                        if (wheretext != "")
                        {
                            wheretext = " and PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
                        }
                        else
                        {
                            wheretext = " where PurchaseOrder.WhenEntered between '" + FromDateValue + "'  and '" + TodateValue + "' ";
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
                    if (!String.IsNullOrEmpty(Location))
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                        }
                        else
                        {
                            wheretext = " where CityMaster.CityCode in (" + Location.TrimEnd(',') + ") ";
                        }
                    }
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

                    switch (GridType.ToLower())
                    {
                        case "productdivision":
                            Query = " select  Division.Description as Division,sum(idm.InvoiceQty) as [Quantity] ,sum(idhr.InvoiceAmount) as [Value]  " +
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
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                             wheretext +
                            " group by Division.Description ";
                            break;

                        case "productdescription":
                            Query = " select  ItemMaster.Description,sum(idm.InvoiceQty) as [Quantity] ,sum(idhr.InvoiceAmount) as [Value]  " +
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
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                          wheretext +
                            " group by ItemMaster.Description ";
                            break;
                        case "region":
                            Query = " select  RegionMaster.RegionName as Region,sum(idm.InvoiceQty) as [Quantity] ,sum(idhr.InvoiceAmount) as [Value]  " +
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
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                            wheretext +
                            " group by RegionMaster.RegionName ";
                            break;

                        case "state":
                            Query = " select  StateMaster.State,sum(idm.InvoiceQty) as [Quantity] ,sum(idhr.InvoiceAmount) as [Value]  " +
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
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                          wheretext +
                            " group by StateMaster.State ";
                            break;

                        case "location":
                            Query = "  select  CityMaster.Name as Location,sum(idm.InvoiceQty) as [Quantity] ,sum(idhr.InvoiceAmount) as [Value]  " +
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
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                          wheretext +
                            " group by CityMaster.Name ";
                            break;
                        case "dealer":
                            Query = "  select   DealerMaster.DealerName as [Dealer Name], " +
                            " sum(idm.InvoiceQty) as [Quantity] ,sum(idhr.InvoiceAmount) as [Value]  " +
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
                            " left join UserMaster umse on DealerMaster.SE_OR_SSE=umse.UserID  " +
                          wheretext +
                            " group by DealerMaster.DealerName  ";
                            break;
                    }

                    break;

            }
            SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand(Query, Con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);


            string html = "<table Class=" + "\"table table-bordered table - striped\"" + ">";
            //add header row
            html += "<tr>";
            for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
                html += "<td>" + ds.Tables[0].Columns[i].ColumnName + "</td>";
            html += "</tr>";
            //add rows
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                html += "<tr>";
                for (int j = 0; j < ds.Tables[0].Columns.Count; j++)
                    html += "<td>" + ds.Tables[0].Rows[i][j].ToString() + "</td>";
                html += "</tr>";
            }
            html += "</table>";



            return html;

        }
        #endregion 
    }
}