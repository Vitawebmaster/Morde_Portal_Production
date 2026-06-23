using CEMS.DataAccess;
using CEMS.Utility.DataAccessUtility;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utility.DataAccessUtility;

namespace CEMS.WebView
{
    public partial class DistributorMonitringReport2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {                
                HttpContext.Current.Session["SearchedData2"] = "";
                HttpContext.Current.Session["DistributorName"] = "";
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "DistributorMonitringReport2";
                string RoleID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["RoleID"];
                btnDownloadToExcel.Visible = RoleID == "1" ? true : false;
            }
        }

        #region  bind Month
        [WebMethod]
        public static string BindMonth()
        {
            DistributorMonitringReport1DataAccess dmda = new DistributorMonitringReport1DataAccess();
            DataSet ds = dmda.BindMonths();
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {
                //status dropdown

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string ID = ds.Tables[0].Rows[i]["MonthID"].ToString();
                    string Value = ds.Tables[0].Rows[i]["Month"].ToString();
                    htmlPrint += @"<li  data-id='" + ID + "' data-name = '" + Value + "' > " +
                                    Value + "</li>";
                }
              
            }
            return htmlPrint;

        }

        #endregion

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
                    htmlPrint += @"<li  data-id='" + ID + "' data-name = '" + Value + "' > " +
                                    Value + "</li>";
                }
                //ulDivision.InnerHtml = htmlPrint;
            }
            return htmlPrint;

        }

        #endregion

        #region search  
        [WebMethod (EnableSession=true)]
        public static string GetReport(string Month, string Dealers)
        {
            
            string str = "";
            string wheretextDealer = "";
            string WhereMonth = "";

           string html = "";

            if (!String.IsNullOrEmpty(Month))
            {
                String GetCurrentMonth = DateTime.Now.Month.ToString();

                int CalculateMonth = Convert.ToInt32(Month) - Convert.ToInt32(GetCurrentMonth);
                WhereMonth +=  CalculateMonth ;

            }

            if (!String.IsNullOrEmpty(Dealers))
            {
                wheretextDealer += " DealerID= " + Dealers  + "";

            }
            if(WhereMonth != "" && wheretextDealer!="")
            {
                str = @"with PPP  ([DocumentType], [Month],[Count],Date)as
                    (
                    SELECT 'Purchase Order' as [DocumentType], DATENAME(m, DATEADD(m, " + WhereMonth + @", getdate())) AS [Month],DATEPART(DAY, WhenEntered) as [Date],Count(*) as [Count] FROM PurchaseOrder WHERE  " + wheretextDealer + @"
                    and DATEPART(m, WhenEntered) IN( DATEPART(m, DATEADD(m, " + WhereMonth + @", getdate())))
                    group by DATEPART(d, WhenEntered)

                    union all 

                    SELECT'Sales Order' as [DocumentType], DATENAME(m, DATEADD(m, " + WhereMonth + @", getdate())) AS [Month],DATEPART(DAY, WhenEntered) as [Date],Count(*) as [Count] FROM SalesOrder WHERE  " + wheretextDealer + @"
                    AND ObjectTypeID=8 
                    and DATEPART(m, WhenEntered) IN( DATEPART(m, DATEADD(m, " + WhereMonth + @", getdate()))) 
                    group by DATEPART(d, WhenEntered)

                    union all 

                    SELECT'Quick Sale' as [DocumentType], DATENAME(m, DATEADD(m, " + WhereMonth + @", getdate())) AS [Month],DATEPART(DAY, WhenEntered) as [Date],Count(*) as [Count] FROM SalesOrder WHERE  " + wheretextDealer + @"
                    AND ObjectTypeID=12
                    and DATEPART(m, WhenEntered) IN( DATEPART(m, DATEADD(m, " + WhereMonth + @", getdate()))) 
                    group by DATEPART(d, WhenEntered)

                    UNION ALL

                    SELECT'Good Receipt' as [DocumentType], DATENAME(m, DATEADD(m, " + WhereMonth + @", getdate())) AS [Month],DATEPART(DAY, gr.WhenEntered) as [Date],Count(*) as [Count] FROM GoodReceipt gr  WHERE  " + wheretextDealer + @"
                    and DATEPART(m, gr.WhenEntered) IN( DATEPART(m, DATEADD(m, " + WhereMonth + @", getdate()))) 
                    group by DATEPART(d,gr.WhenEntered)

                    UNION ALL

                    SELECT'Physical Inventory' as [DocumentType], DATENAME(m, DATEADD(m, " + WhereMonth + @", getdate())) AS [Month],DATEPART(DAY, p.PIDate) as [Date],Count(*) as [Count] FROM PIHDR p   WHERE " + wheretextDealer + @"
                    and DATEPART(m, p.PIDate) IN( DATEPART(m, DATEADD(m, " + WhereMonth + @", getdate()))) 
                    group by DATEPART(d,p.PIDate)

                    UNION ALL

                    SELECT'Stock Disposition' as [DocumentType], DATENAME(m, DATEADD(m, " + WhereMonth + @", getdate())) AS [Month],DATEPART(DAY,sdr.WhenEntered) as [Date],Count(*) as [Count] FROM StockDisposeRequest sdr   WHERE  " + wheretextDealer + @"
                    and DATEPART(m, sdr.WhenEntered) IN( DATEPART(m, DATEADD(m, " + WhereMonth + @", getdate()))) 
                    group by DATEPART(d,sdr.WhenEntered)

                    UNION ALL

                    SELECT'Stock Movement' as [DocumentType], DATENAME(m, DATEADD(m, " + WhereMonth + @", getdate())) AS [Month],DATEPART(DAY,smm.WhenEntered) as [Date],Count(*) as [Count] FROM StockMovementMaster smm   WHERE " + wheretextDealer + @"
                    and DATEPART(m, smm.WhenEntered) IN( DATEPART(m, DATEADD(m, " + WhereMonth + @", getdate()))) 
                    group by DATEPART(d,smm.WhenEntered)

                    UNION ALL

                    SELECT'Customer Return' as [DocumentType], DATENAME(m, DATEADD(m, " + WhereMonth + @", getdate())) AS [Month],DATEPART(DAY,WhenEntered) as [Date],Count(*) as [Count] FROM CutomerReturnHDR    WHERE  " + wheretextDealer + @"
                    and DATEPART(m, WhenEntered) IN( DATEPART(m, DATEADD(m, " + WhereMonth + @", getdate()))) 
                    group by DATEPART(d,WhenEntered)
                    )
                    select * from PPP
                    pivot(sum (Date) for Count in ([1],[2],[3],[4],[5],[6],[7],[8],[9],[10],[11],[12],[13],[14],[15],[16],[17],[18],[19],[20],[21],[22],[23],[24],[25],[26],[27],[28],[29],[30],[31])) pvt ";

                
                HttpContext.Current.Session["SearchedData2"] = str;                
                DataSet ds= DownLoadExcelFile.GetDataUsingSQL(str);
                DataSet DName = DownLoadExcelFile.GetDataUsingSQL("Select DealerName from DealerMaster where DealerID="+ Dealers);
                HttpContext.Current.Session["DistributorName"] = DName.Tables[0].Rows[0]["DealerName"].ToString().Replace(" ","_");

                html = "<table Class=" + "\"table table-bordered table - striped \"" + ">";
                //string html = "<table Class=" + "\"table table-layout:fixed; width:100%; \"" + ">";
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
            }
            
            return html;
        }

        #endregion


        #region GetDistributor  

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetDistributor(string prefixText, int count)
        {

          
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            //parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_Mfpl_AutoFillDealerMaster", parameter);

            List<string> customers = new List<string>();

            string CName;
            String Cid;
        

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                CName = row["DealerName"].ToString();
                Cid = row["DealerID"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["DealerName"].ToString(), row["DealerID"].ToString());
               
                customers.Add(item);
            }

            return customers;
        }
        #endregion
        protected void btnDownloadToExcel_Click(object sender, ImageClickEventArgs e)
        {
            string Query = Session["SearchedData2"].ToString();
            string DealerName = Session["DistributorName"].ToString();
            string Filename = "DistributorMonitoringReport2_(" + DealerName + ")";
            DownLoadExcelFile obj = new DownLoadExcelFile();
            string Result = obj.DownloadToExcel(Query, Filename);
            string Msg = Result == "No Data Found" ? Result : "Error Occured";
            ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('" + Msg + "');", true);
        }            
    }
}