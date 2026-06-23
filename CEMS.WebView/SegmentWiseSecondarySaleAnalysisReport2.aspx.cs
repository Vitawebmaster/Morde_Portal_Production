using CEMS.DataAccess;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utility.DataAccessUtility;

namespace CEMS.WebView
{
    public partial class SegmentWiseSecondarySaleAnalysisReport2 : System.Web.UI.Page
    {
        LossofBusinessReportDataAccess LBDA = new LossofBusinessReportDataAccess();
        int currentMonth = 0;
        string getstatus = "";
        ArrayList idList = new ArrayList();
        protected void Page_Load(object sender, EventArgs e)
        {
           
            if (!IsPostBack)
            {
                //Global = null;
                Session["SegWisSecSaleAnaRep"] = null;
                Session["SegWisSecSaleAnaRepname"] = "";
                Session["ArrayStatus"] = null;
               
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Segment Wise Secondary Sale Analysis Report2";
                GetDealerName();
                GetStateName();
                GetRegionName();
                GetASMName();
                GetExecutiveName();

                string Dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];

                string Designation = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];

                if (Dealerid != "1")
                {
                    dealer.Visible = false;
                    dealer.Visible = false;

                    Executive.Visible = false;
                    Executive.Visible = false;

                    ASM.Visible = false;
                    ASM.Visible = false;

                    State.Visible = false;
                    State.Visible = false;

                    Region.Visible = false;
                    Region.Visible = false;
                }
                else
                {
                    dealer.Visible = true;
                    dealer.Visible = true;

                    Executive.Visible = true;
                    Executive.Visible = true;

                    ASM.Visible = true;
                    ASM.Visible = true;

                    State.Visible = true;
                    State.Visible = true;

                    Region.Visible = true;
                    Region.Visible = true;
                }

                if (Designation == "7" || Designation == "9")
                {
                    ddlASM.Enabled = false;
                }
                GetSegment1();
                GetSegment2();
                string RoleID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["RoleID"];
                btnDownloadToExcel.Visible = RoleID == "1" ? true : false;
            }
        }

        private void GetDealerName()
        {
            PrimaryDeliveryPerformanceReportDataAccess PDRDA = new PrimaryDeliveryPerformanceReportDataAccess();
            string userid = "";
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            string FunctionalTeamID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["FunctionalTeam"];
            if (DID == "1")
            {
                userid = "";
            }
            else
            {
                userid = UID;
            }
            DataSet ds = PDRDA.FillDealerName(userid);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlDistributor.DataSource = ds;
                    ddlDistributor.DataTextField = "DealerName";
                    ddlDistributor.DataValueField = "DealerID";
                    ddlDistributor.DataBind();
                }
                else
                {
                    ddlDistributor.DataSource = null;
                    ddlDistributor.DataBind();
                }
            }
            catch
            {

            }
        }

        private void GetRegionName()
        {
            DataSet ds = LBDA.FillRegion();
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlRegion.DataSource = ds;
                    ddlRegion.DataTextField = "regionname";
                    ddlRegion.DataValueField = "RegionID";
                    ddlRegion.DataBind();
                }
                else
                {
                    ddlRegion.DataSource = null;
                    ddlRegion.DataBind();
                }
            }
            catch
            {

            }
        }
        

        private void GetSegment2()
        {
            DataSet ds = LBDA.FillSegment2("");
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlSegment2.DataSource = ds;
                    ddlSegment2.DataTextField = "Segment";
                    ddlSegment2.DataValueField = "id";
                    ddlSegment2.DataBind();
                }
                else
                {
                    ddlSegment2.DataSource = null;
                    ddlSegment2.DataBind();
                }
            }
            catch
            {

            }
        }

        private void GetSegment1()
        {
            DataSet ds = LBDA.FillSegment1();
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlSegment1.DataSource = ds;
                    ddlSegment1.DataTextField = "Segment";
                    ddlSegment1.DataValueField = "id";
                    ddlSegment1.DataBind();
                }
                else
                {
                    ddlSegment1.DataSource = null;
                    ddlSegment1.DataBind();
                }
            }
            catch
            {

            }
        }

        private void GetStateName()
        {
            DataSet ds = LBDA.FillState();
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlState.DataSource = ds;
                    ddlState.DataTextField = "state";
                    ddlState.DataValueField = "Region_Code";
                    ddlState.DataBind();
                }
                else
                {
                    ddlState.DataSource = null;
                    ddlState.DataBind();
                }
            }
            catch
            {

            }
        }
        private void GetASMName()
        {
            string designamtion = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];

            string Userid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            DataSet ds = LBDA.FillASM(designamtion, Userid);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlASM.DataSource = ds;
                    ddlASM.DataTextField = "Name";
                    ddlASM.DataValueField = "UserId";
                    ddlASM.DataBind();
                }
                else
                {
                    ddlASM.DataSource = null;
                    ddlASM.DataBind();
                }
            }
            catch
            {

            }
        }

        private void GetExecutiveName()
        {
            string designamtion = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];

            string Userid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

            DataSet ds = LBDA.Fillexecutive(designamtion, Userid);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlExecutive.DataSource = ds;
                    ddlExecutive.DataTextField = "Name";
                    ddlExecutive.DataValueField = "UserId";
                    ddlExecutive.DataBind();
                }
                else
                {
                    ddlExecutive.DataSource = null;
                    ddlExecutive.DataBind();
                }
            }
            catch
            {

            }
        }

        protected void ddlRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlState.DataSource = null;
            ddlState.DataBind();
            if (ddlRegion.SelectedIndex < 0)
            {
                GetStateName();
            }
            else
            {
                DataSet ds = LBDA.FillStateRegionWise(ddlRegion.SelectedValue);
                try
                {
                    if (Common.IsValidDataSet(ds))
                    {
                        ddlState.DataSource = ds;
                        ddlState.DataTextField = "state";
                        ddlState.DataValueField = "Region_Code";
                        ddlState.DataBind();
                    }
                    else
                    {
                        ddlState.DataSource = null;
                        ddlState.DataBind();
                    }
                }
                catch
                {

                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {                   
            fillgrid();
        }

        protected void ddlSegment1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSegment1.SelectedValue == "0")
            {
                GetSegment2();
            }
            else
            {
                DataSet ds = LBDA.FillSegment2(ddlSegment1.SelectedValue.ToString());
                try
                {
                    if (Common.IsValidDataSet(ds))
                    {
                        ddlSegment2.DataSource = ds;
                        ddlSegment2.DataTextField = "Segment";
                        ddlSegment2.DataValueField = "id";
                        ddlSegment2.DataBind();
                    }
                    else
                    {
                        ddlSegment2.DataSource = null;
                        ddlSegment2.DataBind();
                    }
                }
                catch
                {

                }
            }

        }

        protected void gvSegmentWiseSecondarySaleAnalysisReport2_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                currentMonth = DateTime.Now.Month;

                Label lblJanuary = (Label)e.Row.FindControl("lblJanuary1");
                Label lblFebruary = (Label)e.Row.FindControl("lblFebruary1");
                Label lblMarch = (Label)e.Row.FindControl("lblMarch1");
                Label lblApril = (Label)e.Row.FindControl("lblApril1");
                Label lblMay = (Label)e.Row.FindControl("lblMay1");
                Label lblJune = (Label)e.Row.FindControl("lblJune1");
                Label lblJuly = (Label)e.Row.FindControl("lblJuly1");
                Label lblAugust = (Label)e.Row.FindControl("lblAugust1");
                Label lblSeptember = (Label)e.Row.FindControl("lblSeptember1");
                Label lblOctober = (Label)e.Row.FindControl("lblOctober1");
                Label lblNovember = (Label)e.Row.FindControl("lblNovember1");
                Label lblDecember = (Label)e.Row.FindControl("lblDecember1");
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");

                if (lblJanuary.Text != "")
                {
                  
                   if(currentMonth== 1)
                    {
                        getstatus = "Active";
                    }
                    else
                    {
                        getstatus = (currentMonth - 1).ToString();
                        getstatus = "In - Active for " + getstatus  +" months ";
                    }
                }

                if (lblFebruary.Text != "")
                {
                   
                    if (currentMonth == 2)
                    {
                        getstatus = "Active";
                    }
                    else
                    {
                        getstatus = (currentMonth - 2).ToString();
                        getstatus = "In - Active for " + getstatus + " months  ";
                    }
                }

                if (lblMarch.Text != "")
                {
                    
                    if (currentMonth == 3)
                    {
                        getstatus = "Active";
                    }
                    else
                    {
                        getstatus = (currentMonth - 3).ToString();
                        getstatus = "In - Active for " + getstatus + " months  ";
                    }
                }

                if (lblApril.Text != "")
                {
                   
                    if (currentMonth == 4)
                    {
                        getstatus = "Active";
                    }
                    else
                    {
                        getstatus = (currentMonth - 4).ToString();
                        getstatus = "In - Active for " + getstatus + " months  ";
                    }
                }

                if (lblMay.Text != "")
                {
                   
                    if (currentMonth == 5)
                    {
                        getstatus = "Active";
                    }
                    else
                    {
                        getstatus = (currentMonth - 5).ToString();
                        getstatus = "In - Active for " + getstatus + " months  ";
                    }
                }

                if (lblJune.Text != "")
                {
                   
                    if (currentMonth == 6)
                    {
                        getstatus = "Active";
                    }
                    else
                    {
                        getstatus = (currentMonth - 6).ToString();
                        getstatus = "In - Active for " + getstatus + " months  ";
                    }
                }

                if (lblJuly.Text != "")
                {
                  
                    if (currentMonth == 7)
                    {
                        getstatus = "Active";
                    }
                    else
                    {
                        getstatus = (currentMonth - 7).ToString();
                        getstatus = "In - Active for " + getstatus + " months  ";
                    }
                }
                if (lblAugust.Text != "")
                {
                   
                    if (currentMonth == 8)
                    {
                        getstatus = "Active";
                    }
                    else
                    {
                        getstatus = (currentMonth - 8).ToString();
                        getstatus = "In - Active for " + getstatus + " months  ";
                    }
                }

                if (lblSeptember.Text != "")
                {
                    
                    if (currentMonth == 9)
                    {
                        getstatus = "Active";
                    }
                    else
                    {
                        getstatus = (currentMonth - 9).ToString();
                        getstatus = "In - Active for " + getstatus + " months  ";
                    }
                }

                if (lblOctober.Text != "")
                {
                   
                    if (currentMonth == 10)
                    {
                        getstatus = "Active";
                    }
                    else
                    {
                        getstatus = (currentMonth - 10).ToString();
                        getstatus = "In - Active for " + getstatus + " months  ";
                    }
                }

                if (lblNovember.Text != "")
                {
                   
                    if (currentMonth == 11)
                    {
                        getstatus = "Active";
                    }
                    else
                    {
                        getstatus = (currentMonth - 11).ToString();
                        getstatus = "In - Active for " + getstatus + " months  ";
                    }
                }

                if (lblDecember.Text != "")
                {
                    
                    if (currentMonth == 12)
                    {
                        getstatus = "Active";
                    }
                    else
                    {
                        getstatus = (currentMonth - 12).ToString();
                        getstatus = "In - Active for " + getstatus + " months  ";
                    }

                }

                if(getstatus=="")
                {
                    lblStatus.Text = "";
                }
                else
                {
                    lblStatus.Text = getstatus;
                }
                idList = (ArrayList)Session["ArrayStatus"];
                idList.Add(getstatus);
            }
            Session["ArrayStatus"] = idList;
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("SegmentWiseSecondarySaleAnalysisReport2.aspx");
        }

        protected void gvSegmentWiseSecondarySaleAnalysisReport2_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvSegmentWiseSecondarySaleAnalysisReport2.PageIndex = e.NewPageIndex;
            fillgrid();
        }

        private void fillgrid()
        {
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            string Dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string WhereText = "";
            string str = "";
            DataSet dsDetails = new DataSet();
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and salesorder.WhenEntered between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
                else
                {
                    WhereText = "where salesorder.WhenEntered between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
            }

            if (Dealerid == "1")
            {
                if (DID == "2" || DID == "4" || DID == "7" || DID == "9" || DID == "14" || DID == "5")
                {
                    if (ddlDistributor.SelectedIndex != 0)
                    {
                        if (WhereText != "")
                        {
                            WhereText += "and DealerMaster.DealerId ='" + ddlDistributor.SelectedValue + "'";
                        }
                        else
                        {
                            WhereText = "where DealerMaster.DealerId ='" + ddlDistributor.SelectedValue + "'";
                        }
                    }
                    else
                    {
                        if (WhereText != "")
                        {
                            WhereText += "and DealerMaster.DealerId in(" + "select DealerId from dealermaster where SE_OR_SSE=" + UID.TrimEnd(',') + " or ASM =" + UID.TrimEnd(',') + " or ZSM=" + UID.TrimEnd(',') + " or RSM=" + UID.TrimEnd(',') + " " + ")";
                        }
                        else
                        {
                            WhereText = "where DealerMaster.DealerId in(" + "select DealerId from dealermaster where SE_OR_SSE=" + UID.TrimEnd(',') + " or ASM =" + UID.TrimEnd(',') + " or ZSM=" + UID.TrimEnd(',') + " or RSM=" + UID.TrimEnd(',') + " " + ")";
                        }
                    }

                }
                else
                {
                    if (ddlDistributor.SelectedIndex != 0)
                    {
                        if (WhereText != "")
                        {
                            WhereText += "and DealerMaster.DealerId ='" + ddlDistributor.SelectedValue + "'";
                        }
                        else
                        {
                            WhereText = "where DealerMaster.DealerId ='" + ddlDistributor.SelectedValue + "'";
                        }
                    }
                   
                }

            }
            else
            {
                if (WhereText != "")
                {
                    WhereText += "and DealerMaster.DealerId ='" + Dealerid + "'";
                }
                else
                {
                    WhereText = "where DealerMaster.DealerId ='" + Dealerid + "'";
                }
            }
            if (ddlSegment1.SelectedIndex != 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and customermaster.segment1 ='" + ddlSegment1.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where customermaster.segment1 ='" + ddlSegment1.SelectedValue.ToString() + "'";
                }
            }

            if (ddlSegment2.SelectedIndex != 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and customermaster.segment2 ='" + ddlSegment2.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where customermaster.segment2 ='" + ddlSegment2.SelectedValue.ToString() + "'";
                }
            }
            if (ddlASM.SelectedIndex != 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and ASMum.userid ='" + ddlASM.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where ASMum.userid ='" + ddlASM.SelectedValue.ToString() + "'";
                }

            }

            if (ddlExecutive.SelectedIndex != 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and SE_OR_SSEum.userid ='" + ddlExecutive.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where SE_OR_SSEum.userid ='" + ddlExecutive.SelectedValue.ToString() + "'";
                }

            }
            if (ddlRegion.SelectedIndex != 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and RegionMaster.RegionID ='" + ddlRegion.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where  RegionMaster.RegionID ='" + ddlRegion.SelectedValue.ToString() + "'";
                }

            }

            if (ddlState.SelectedIndex != 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and statemaster.region_code ='" + ddlState.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where statemaster.region_code ='" + ddlState.SelectedValue.ToString() + "'";
                }

            }

            if (Dealerid == "1")
            {
                str = @"SELECT *
                        FROM (
                        select DealerMaster.Dealername,customermaster.CustomerName,customermaster.Location,SEGMENT1.Description,isnull(SalesOrderItems.Quantity,0) as Quantity,
                        (DATENAME(MONTH,Dateadd(MONTH,-0, Convert (date,convert(varchar,SalesOrder.WhenEntered,106)))))as Month  , '' as Status
                        from salesorder
                        left join SalesOrderItems on SalesOrder.SalesOrderID=SalesOrderItems.SalesOrderID
                         join customermaster on customermaster.customerid=SalesOrder.customerid
                        left join DealerMaster on dealermaster.dealerid=SalesOrder.DealerID
                        left join usermaster SE_OR_SSEum on dealermaster.SE_OR_SSE=SE_OR_SSEum.UserID
                        left join usermaster ASMum on dealermaster.ASM=ASMum.UserID
                        left join statemaster on statemaster.region_code = customermaster.region
                        left join RegionStateMaster on statemaster.region_code = RegionStateMaster.StateID
                        left join RegionMaster on RegionMaster.RegionID = RegionStateMaster.ZoneID
                        left join SEGMENT1 on CustomerMaster.Segment1=SEGMENT1.ID
                          " + WhereText + @"
                        ) as s
                        PIVOT
                        ( sum(Quantity)
                            FOR [Month] IN (January, February, March, April, 
                            May, June, July, August, September, October, November, December)
                        )AS pvt  ";
            }

            else
            {
                str = @"SELECT *
                        FROM (
                        select DealerMaster.Dealername,customermaster.CustomerName,customermaster.Location,SEGMENT1.Description,isnull(SalesOrderItems.Quantity,0) as Quantity,
                        (DATENAME(MONTH,Dateadd(MONTH,-0, Convert (date,convert(varchar,SalesOrder.WhenEntered,106)))))as Month  , '' as Status
                        from salesorder
                        left join SalesOrderItems on SalesOrder.SalesOrderID=SalesOrderItems.SalesOrderID
                         join customermaster on customermaster.customerid=SalesOrder.customerid
                        left join DealerMaster on dealermaster.dealerid=SalesOrder.DealerID
                        left join usermaster SE_OR_SSEum on dealermaster.SE_OR_SSE=SE_OR_SSEum.UserID
                        left join usermaster ASMum on dealermaster.ASM=ASMum.UserID
                        left join statemaster on statemaster.region_code = customermaster.region
                        left join RegionStateMaster on statemaster.region_code = RegionStateMaster.StateID
                        left join RegionMaster on RegionMaster.RegionID = RegionStateMaster.ZoneID
                        left join SEGMENT1 on CustomerMaster.Segment1=SEGMENT1.ID
                          " + WhereText + @"
                        ) as s
                        PIVOT
                        ( sum(Quantity)
                            FOR [Month] IN (January, February, March, April, 
                            May, June, July, August, September, October, November, December)
                        )AS pvt  ";
            }

           


            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
           

            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvSegmentWiseSecondarySaleAnalysisReport2.DataSource = dsDetails;
                gvSegmentWiseSecondarySaleAnalysisReport2.DataBind();
            }

            else
            {
                gvSegmentWiseSecondarySaleAnalysisReport2.DataSource = null;
                gvSegmentWiseSecondarySaleAnalysisReport2.DataBind();
                uscMsgBox1.AddMessage("No record found!!!", uscMsgBox.enmMessageType.Attention);
            }
            DataTable dt = dsDetails.Tables[0]; 
            ArrayList at = (ArrayList)Session["ArrayStatus"];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                dt.Rows[i][4] = at[i].ToString();                
            }   

            Session["SegWisSecSaleAnaRep"] = dsDetails;
            Session["SegWisSecSaleAnaRepName"] = ddlDistributor.SelectedItem;
        }

        protected void btnDownloadToExcel_Click(object sender, ImageClickEventArgs e)
        {
            Session["ArrayStatus"] = null;
            string Filename = "SegWisSecSaleAnaReport2_("+ Session["SegWisSecSaleAnaRepName"].ToString() + ")";                      
            DataSet ds =(Common.IsValidDataSet((DataSet)Session["SegWisSecSaleAnaRep"]))?(DataSet)Session["SegWisSecSaleAnaRep"]:null;            
            DownLoadExcelFile obj = new DownLoadExcelFile();
            string Result = obj.DownloadToExcelDataset(ds, Filename);
            string Msg = Result == "No Data Found" ? Result : "Error Occured";
            ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('" + Msg + "');", true);
        }
        protected void Page_Unload(object sender, EventArgs e)
        {
            //Code will come here.  
        }
    }
}
