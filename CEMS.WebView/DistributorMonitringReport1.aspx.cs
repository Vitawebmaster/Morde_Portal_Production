using CEMS.DataAccess;
using CEMS.Utility.DataAccessUtility;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utility.DataAccessUtility;

namespace CEMS.WebView
{
    public partial class DistributorMonitringReport1 : System.Web.UI.Page
    {
        DistributorMonitringReport1DataAccess dmda = new DistributorMonitringReport1DataAccess();
        //string str1, str2, str3, str4, str5, str6, str7, str8, str9, str10, str11, str12;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                HttpContext.Current.Session["SearchedData"] = "";
                txtFromDate.Text = DateTime.Now.AddDays(-7).ToString("dd MMM yyyy");
                txtToDate.Text = DateTime.Now.ToString("dd MMM yyyy");
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "DistributorMonitringReport1";
                string RoleID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["RoleID"];
                btnDownloadToExcel.Visible = RoleID == "1" ? true : false;
            }
        }
        public static string Jan, Feb, Mar, Apr, May, Jun, Jul, Aug, Sep, Oct, Nov, Dec, TotalMonths;



        public static string values;
        #region  bind Dealers
        [WebMethod]
        public static string BindDealersMR()
        {
            DistributorMonitringReport1DataAccess dmda = new DistributorMonitringReport1DataAccess();
            DataSet ds = dmda.BindDealers();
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

        #region search  
        //[WebMethod]
        [WebMethod(EnableSession = true)]
        public static string GetReport(string FromDateValue, string TodateValue, string Dealers)
        {

            int count = 0;
            string str = "";
            string wheretext = ""; string output = "";
            if (!String.IsNullOrEmpty(Dealers))
            {
                // wheretext += "" + Dealers.TrimEnd(',') + " ";

                wheretext += @"where DealerMaster.DealerID in(" + Dealers.TrimEnd(',') + ")";

            }
            string wheretext1 = "";
            #region PareshCode
            DateTime FromDate = Convert.ToDateTime(FromDateValue);
            //string FDate = "'" + FromDate.ToString("yyyyMMdd") + "'";
            string FDate = FromDate.ToString("yyyyMMdd");
            DateTime ToDate = Convert.ToDateTime(TodateValue);
            //string TDate = "'" + ToDate.ToString("yyyyMMdd") + "'";
            string TDate = ToDate.ToString("yyyyMMdd");

            DistributorMonitringReport1DataAccess dmda = new DistributorMonitringReport1DataAccess();
            DataSet ds1 = dmda.GetMonthsName(FDate, TDate);
            if (ds1.Tables[0].Rows.Count > 0 && ds1.Tables[0] != null)
            {

                string[] array = new string[ds1.Tables[0].Rows.Count];
                string MonthName = null;
                //List<string> strDetailIDList = new List<string>();
                for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
                {
                    array[i] = ds1.Tables[0].Rows[i]["MonthName"].ToString();
                    MonthName = array[i];// + "\n";


                    if (MonthName == "January")
                    {
                        GetQuery(MonthName, wheretext);
                    }

                    else if (MonthName == "February")
                    {
                        GetQuery(MonthName, wheretext);
                    }

                    else if (MonthName == "March")
                    {
                        GetQuery(MonthName, wheretext);
                    }

                    else if (MonthName == "April")
                    {
                        GetQuery(MonthName, wheretext);
                    }

                    else if (MonthName == "May")
                    {
                        GetQuery(MonthName, wheretext);
                    }
                    else if (MonthName == "June")
                    {
                        GetQuery(MonthName, wheretext);
                    }
                    else if (MonthName == "July")
                    {
                        GetQuery(MonthName, wheretext);
                    }

                    else if (MonthName == "August")
                    {
                        GetQuery(MonthName, wheretext);
                    }

                    else if (MonthName == "September")
                    {
                        GetQuery(MonthName, wheretext);
                    }

                    else if (MonthName == "October")
                    {
                        GetQuery(MonthName, wheretext);
                    }

                    else if (MonthName == "November")
                    {
                        GetQuery(MonthName, wheretext);
                    }
                    else if (MonthName == "December")
                    {
                        GetQuery(MonthName, wheretext);
                    }
                }
            }
            #endregion
            if (FromDateValue != "" && TodateValue != "")
            {
                wheretext1 = " '" + FromDateValue + "'  and '" + TodateValue + "' ";

            }

            //str = @"select DealerMaster.DealerName,UserMaster.Name,StateMaster.State,
            //        (Select count(*) from PurchaseOrder where DealerMaster.DealerID=DealerID and WhenEntered between  " + wheretext1 + @" ) as [PO Count] ,
            //        (select count(*) from SalesOrder where  DealerMaster.DealerID=DealerID and WhenEntered between  " + wheretext1 + @"  )  as [SO Count],
            //        (select count(*) from SalesOrderBills where DealerMaster.DealerID=DealerID and WhenCreated between  " + wheretext1 + @"  )   as [SO Bill Count]
            //        ,(select count(*) from GoodReceipt where DealerMaster.DealerID=DealerID and WhenEntered between  " + wheretext1 + @"  )   as [Good Reciept Count]
            //        ,(select count(*) from GoodsReceiptReversal where DealerMaster.DealerID=DealerID and WhenEntered between  " + wheretext1 + @"  )   as [Good Reciept Reversal count]
            //        ,(select count(*) from PIHDR where DealerMaster.DealerID=DealerID and PIDate between  " + wheretext1 + @" )  as [Phisical Inventory Count]
            //        ,(select count(*) from StockDisposeRequest where DealerMaster.DealerID=DealerID and WhenEntered between  " + wheretext1 + @"  )    as [Stock Disposition Count]
            //        ,(select count(*) from StockMovementMaster where  DealerMaster.DealerID=DealerID and WhenEntered between  " + wheretext1 + @" )  as [Stock Movement Count]
            //        ,(select count(*) from CutomerReturnHDR where DealerMaster.DealerID=DealerID  and WhenEntered between  " + wheretext1 + @"  )  as [Customer Return Count]
            //        from DealerMaster left join UserMaster on UserMaster.UserID=DealerMaster.SE_OR_SSE 
            //        left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID
            //        where DealerMaster.DealerID in(" + wheretext + ")";

            SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand(values, Con);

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
            HttpContext.Current.Session["SearchedData"] = values;
            //if (Action == "Excel")
            //{
            //    DistributorMonitringReport1 obj = new DistributorMonitringReport1();
            //    obj.CallDownloadToExcel(ds);
            //}

            return html;

        }

        private static void GetQuery(string MonthName, string wheretext)
        {
            string str1 = "select DealerMaster.DealerName,DealerMaster.Dealer_SAP_ID, ('" + MonthName + "') as [Month]," +
                        " (Select count(*) from PurchaseOrder where DealerMaster.DealerID=DealerID and  datename(month, WhenEntered) = '" + MonthName + "') as [PO Count] ," +
                        " (select count(*) from SalesOrder where  DealerMaster.DealerID=DealerID AND ObjectTypeID = 8 " +
                        " and datename(month, WhenEntered) = '" + MonthName + "') as [SO Count]," +
                        " (select count(*) from SalesOrder where DealerMaster.DealerID = DealerID AND ObjectTypeID = 12" +
                        " and datename(month, WhenEntered) = '" + MonthName + "') as [QuickSale Count], " +
                        " (select count(*) from SalesOrderBills where DealerMaster.DealerID=DealerID and  datename(month, WhenCreated) = '" + MonthName + "') as [SO Bill Count]" +
                        " ,(select count(*) from GoodReceipt where DealerMaster.DealerID=DealerID and  datename(month, WhenEntered) = '" + MonthName + "') as [Good Reciept Count]" +
                        " ,(select count(*) from GoodsReceiptReversal where DealerMaster.DealerID=DealerID and  datename(month, WhenEntered) = '" + MonthName + "') as [Good Reciept Reversal count]" +
                        " ,(select count(*) from PIHDR where DealerMaster.DealerID=DealerID  and  datename(month, PIDate) = '" + MonthName + "') as [Physical Inventory Count]" +
                        " ,(select count(*) from StockDisposeRequest where DealerMaster.DealerID=DealerID and  datename(month, WhenEntered) = '" + MonthName + "') as [Stock Disposition Count]" +
                        " ,(select count(*) from StockMovementMaster where  DealerMaster.DealerID=DealerID and datename(month, WhenEntered) = '" + MonthName + "') as [Stock Movement Count]" +
                        " ,(select count(*) from CutomerReturnHDR where DealerMaster.DealerID=DealerID and  datename(month, WhenEntered) = '" + MonthName + "') as [Customer Return Count]" +
                        " from DealerMaster left join UserMaster on UserMaster.UserID=DealerMaster.SE_OR_SSE " + wheretext;
            //    " where DealerMaster.DealerID in(" + wheretext + ")";

            if (MonthName == "January")
            {
                Jan = str1 + " Union All ";
            }

            if (MonthName == "February")
            {
                Feb = str1 + " Union All ";
            }

            if (MonthName == "March")
            {
                Mar = str1 + " Union All ";
            }

            if (MonthName == "April")
            {
                Apr = str1 + " Union All ";
            }

            if (MonthName == "May")
            {
                May = str1 + " Union All ";
            }
            if (MonthName == "June")
            {
                Jun = str1 + " Union All ";
            }
            if (MonthName == "July")
            {
                Jul = str1 + " Union All ";
            }

            if (MonthName == "August")
            {
                Aug = str1 + " Union All ";
            }

            if (MonthName == "September")
            {
                Sep = str1 + " Union All ";
            }

            if (MonthName == "October")
            {
                Oct = str1 + " Union All ";
            }

            if (MonthName == "November")
            {
                Nov = str1 + " Union All ";
            }

            if (MonthName == "December")
            {
                Dec = str1 + " Union All ";
            }


            string TotalMonths = Jan + Feb + Mar + Apr + May + Jun + Jul + Aug + Sep + Oct + Nov + Dec;

            if (TotalMonths != "")
            {
                values = TotalMonths.Substring(0, TotalMonths.Length - 10);

            }
            //SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
            //DataSet ds = new DataSet();
            //SqlCommand cmd = new SqlCommand(TotalMonths, Con);
            //cmd.CommandType = CommandType.Text;
            //SqlDataAdapter da = new SqlDataAdapter(cmd);
            //da.Fill(ds);



            //List<string> dataList = new List<string>() { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };


            //string concatData = string.Empty;
            //int dataCount = dataList.Count;
            //int counter = 0;

            //foreach (string dataElement in dataList)
            //{
            //    string loopStr = dataElement;
            //    counter++;
            //    concatData += " " + loopStr;

            //}

            //MonthName = "";

            //HttpContext.Current.Session["MonthsData"] = ds;
            //if(HttpContext.Current.Session["MonthsData"]!=null)
            //{
            //}

        }

        #endregion

        protected void btnDownloadToExcel_Click(object sender, ImageClickEventArgs e)
        {
            string Query = Session["SearchedData"].ToString();
            string Filename = "DistributorMonitoringReport1";
            DownLoadExcelFile obj = new DownLoadExcelFile();
            string Result=obj.DownloadToExcel(Query, Filename);
            string Msg = Result == "No Data Found" ? Result : "Error Occured";
            ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('"+ Msg+"');", true);
        }           
    }
}