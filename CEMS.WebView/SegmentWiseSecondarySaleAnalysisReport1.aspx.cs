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
    public partial class SegmentWiseSecondarySaleAnalysisReport1 : System.Web.UI.Page
    {
        LossofBusinessReportDataAccess LBDA = new LossofBusinessReportDataAccess();
        decimal total = 0;
        decimal total1 = 0;
        decimal total2 = 0;
        decimal total3 = 0;
        decimal total4 = 0;
        decimal total5 = 0;
        decimal total6 = 0;
        decimal total7 = 0;
        decimal total8 = 0;
        decimal total9 = 0;
        decimal total10 = 0;
        decimal total11 = 0;
        decimal total12 = 0;
        decimal footertotal = 0;

        decimal t = 0;
        decimal t1 = 0;
        decimal t2 = 0;
        decimal t3 = 0;
        decimal t4 = 0;
        decimal t5 = 0;
        decimal t6 = 0;
        decimal t7 = 0;
        decimal t8 = 0;
        decimal t9 = 0;
        decimal t10 = 0;
        decimal t11 = 0;
        decimal t12 = 0;

        decimal gvtotal = 0;
        decimal gvtotal1 = 0;
        decimal gvtotal2 = 0;
        decimal gvtotal3 = 0;
        decimal gvtotal4 = 0;
        decimal gvtotal5 = 0;
        decimal gvtotal6 = 0;
        decimal gvtotal7 = 0;
        decimal gvtotal8 = 0;
        decimal gvtotal9 = 0;
        decimal gvtotal10 = 0;
        decimal gvtotal11 = 0;
        decimal gvtotal12 = 0;

        decimal gvt = 0;
        decimal gvt1 = 0;
        decimal gvt2 = 0;
        decimal gvt3 = 0;
        decimal gvt4 = 0;
        decimal gvt5 = 0;
        decimal gvt6 = 0;
        decimal gvt7 = 0;
        decimal gvt8 = 0;
        decimal gvt9 = 0;
        decimal gvt10 = 0;
        decimal gvt11 = 0;
        decimal gvt12 = 0;

        decimal percentage = 0;
        decimal percentage1 = 0;
        decimal percentage2 = 0;
        decimal percentage3 = 0;
        decimal percentage4 = 0;
        decimal percentage5 = 0;
        decimal percentage6 = 0;
        decimal percentage7 = 0;
        decimal percentage8 = 0;
        decimal percentage9 = 0;
        decimal percentage10 = 0;
        decimal percentage11 = 0;
        decimal percentage12 = 0;

        decimal gvpercentage = 0;
        decimal gvpercentage1 = 0;
        decimal gvpercentage2 = 0;
        decimal gvpercentage3 = 0;
        decimal gvpercentage4 = 0;
        decimal gvpercentage5 = 0;
        decimal gvpercentage6 = 0;
        decimal gvpercentage7 = 0;
        decimal gvpercentage8 = 0;
        decimal gvpercentage9 = 0;
        decimal gvpercentage10 = 0;
        decimal gvpercentage11 = 0;
        decimal gvpercentage12 = 0;
       
        ArrayList SecondTblData = new ArrayList();
        protected void Page_Load(object sender, EventArgs e)
        {            
            if (!IsPostBack)
            {
                Session["FirstTableData"] = null;               
                Session["AllDataWithFooter1"] = null;
                Session["SecondTableData"] = null;
                Session["AllDataWithFooter2"] = null;
                Session["SegRep1"] =null;
                Session["SegRep1Name"] = "";
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Segment Wise Secondary Sale Analysis Report1";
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
            Session["AllDataWithFooter1"] = null;
            Session["FirstTableData"] = null;
            Session["SecondTableData"] = null;
            Session["AllDataWithFooter2"] = null;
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
                if (DID == "2" || DID == "4" || DID == "7" || DID == "5" || DID == "9" || DID == "14")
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
            //if (ddlSegment1.SelectedIndex != 0)
            //{
            //    if (WhereText != "")
            //    {
            //        WhereText += "and customermaster.segment1 ='" + ddlSegment1.SelectedValue.ToString() + "'";
            //    }
            //    else
            //    {
            //        WhereText = "where customermaster.segment1 ='" + ddlSegment1.SelectedValue.ToString() + "'";
            //    }
            //}

            //if (ddlSegment2.SelectedIndex != 0)
            //{
            //    if (WhereText != "")
            //    {
            //        WhereText += "and customermaster.segment2 ='" + ddlSegment2.SelectedValue.ToString() + "'";
            //    }
            //    else
            //    {
            //        WhereText = "where customermaster.segment2 ='" + ddlSegment2.SelectedValue.ToString() + "'";
            //    }
            //}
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
                str = @"
                        SELECT * FROM (
                        select segment1.Segment,convert(decimal(18,0),isnull(SalesOrderItems.Quantity,0)) as Quantity,
                        (DATENAME(MONTH,Dateadd(MONTH,-0, Convert (date,convert(varchar,SalesOrder.WhenEntered,106)))))as Month  , '' as Total
                        from salesorder
                        left join SalesOrderItems on SalesOrder.SalesOrderID=SalesOrderItems.SalesOrderID
                         join customermaster on customermaster.customerid=SalesOrder.customerid
                        left join DealerMaster on dealermaster.dealerid=SalesOrder.DealerID
                        left join usermaster SE_OR_SSEum on dealermaster.SE_OR_SSE=SE_OR_SSEum.UserID
                        left join usermaster ASMum on dealermaster.ASM=ASMum.UserID
                        left join statemaster on statemaster.region_code = customermaster.region
                        left join RegionStateMaster on statemaster.region_code = RegionStateMaster.StateID
                        left join RegionMaster on RegionMaster.RegionID = RegionStateMaster.ZoneID
                        left join segment1 on Segment1.id=CustomerMaster.Segment1
                        " + WhereText + @"
                        ) as s
                        PIVOT
                        ( sum(Quantity)
                            FOR [Month] IN (January, February, March, April, 
                            May, June, July, August, September, October, November, December)
                        )AS pvt ";
            }

            else
            {
                str = @"
                        SELECT * FROM (
                        select segment1.Segment,isnull(SalesOrderItems.Quantity,0) as Quantity,
                        (DATENAME(MONTH,Dateadd(MONTH,-0, Convert (date,convert(varchar,SalesOrder.WhenEntered,106)))))as Month  , '' as Total
                        from salesorder
                        left join SalesOrderItems on SalesOrder.SalesOrderID=SalesOrderItems.SalesOrderID
                         join customermaster on customermaster.customerid=SalesOrder.customerid
                        left join DealerMaster on dealermaster.dealerid=SalesOrder.DealerID
                        left join usermaster SE_OR_SSEum on dealermaster.SE_OR_SSE=SE_OR_SSEum.UserID
                        left join usermaster ASMum on dealermaster.ASM=ASMum.UserID
                        left join statemaster on statemaster.region_code = customermaster.region
                        left join RegionStateMaster on statemaster.region_code = RegionStateMaster.StateID
                        left join RegionMaster on RegionMaster.RegionID = RegionStateMaster.ZoneID
                        left join segment1 on Segment1.id=CustomerMaster.Segment1
                        " + WhereText + @"
                        ) as s
                        PIVOT
                        ( sum(Quantity)
                            FOR [Month] IN (January, February, March, April, 
                            May, June, July, August, September, October, November, December)
                        )AS pvt ";
            }



            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);


            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvSegmentWiseSecondarySaleAnalysisReport1.DataSource = dsDetails;
                gvSegmentWiseSecondarySaleAnalysisReport1.DataBind();
            }

            else
            {
                gvSegmentWiseSecondarySaleAnalysisReport1.DataSource = null;
                gvSegmentWiseSecondarySaleAnalysisReport1.DataBind();
                uscMsgBox1.AddMessage("No record found for Segment 1!!!", uscMsgBox.enmMessageType.Attention);
            }

            DataSet NewDataSet1 = dsDetails;
            DataTable dt1 = NewDataSet1.Tables[0];
            ArrayList at1 = (ArrayList)Session["AllDataWithFooter2"];
            DataRow dr1 = dt1.NewRow();
            dt1.Columns["Total"].SetOrdinal(13);
            dr1["Segment"] = "Total";
            dt1.Rows.Add(dr1);
            dt1.TableName = "Table1";
            int a = 0;
            foreach (object obj in at1)
            {
                int b = 1;
                List<decimal> ls = (List<decimal>)obj;
                foreach (decimal item in ls)
                {
                    dt1.Rows[a][b] = item;
                    b++;
                }
                a++;
            }

            if (Dealerid == "1")
            {
                str = @"SELECT * FROM (
                        select segment2.Segment,isnull(SalesOrderItems.Quantity,0) as Quantity,
                        (DATENAME(MONTH,Dateadd(MONTH,-0, Convert (date,convert(varchar,SalesOrder.WhenEntered,106)))))as Month  , '' as Total
                        from salesorder
                        left join SalesOrderItems on SalesOrder.SalesOrderID=SalesOrderItems.SalesOrderID
                         join customermaster on customermaster.customerid=SalesOrder.customerid
                        left join DealerMaster on dealermaster.dealerid=SalesOrder.DealerID
                        left join usermaster SE_OR_SSEum on dealermaster.SE_OR_SSE=SE_OR_SSEum.UserID
                        left join usermaster ASMum on dealermaster.ASM=ASMum.UserID
                        left join statemaster on statemaster.region_code = customermaster.region
                        left join RegionStateMaster on statemaster.region_code = RegionStateMaster.StateID
                        left join RegionMaster on RegionMaster.RegionID = RegionStateMaster.ZoneID
                          join segment2 on Segment2.id=CustomerMaster.Segment1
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
                str = @"SELECT * FROM (
                        select segment2.Segment,isnull(SalesOrderItems.Quantity,0) as Quantity,
                        (DATENAME(MONTH,Dateadd(MONTH,-0, Convert (date,convert(varchar,SalesOrder.WhenEntered,106)))))as Month  , '' as Total
                        from salesorder
                        left join SalesOrderItems on SalesOrder.SalesOrderID=SalesOrderItems.SalesOrderID
                         join customermaster on customermaster.customerid=SalesOrder.customerid
                        left join DealerMaster on dealermaster.dealerid=SalesOrder.DealerID
                        left join usermaster SE_OR_SSEum on dealermaster.SE_OR_SSE=SE_OR_SSEum.UserID
                        left join usermaster ASMum on dealermaster.ASM=ASMum.UserID
                        left join statemaster on statemaster.region_code = customermaster.region
                        left join RegionStateMaster on statemaster.region_code = RegionStateMaster.StateID
                        left join RegionMaster on RegionMaster.RegionID = RegionStateMaster.ZoneID
                          join segment2 on Segment2.id=CustomerMaster.Segment1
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
                gv_SegmentWiseSecondarySaleAnalysisReport1.DataSource = dsDetails;
                gv_SegmentWiseSecondarySaleAnalysisReport1.DataBind();
            }

            else
            {
                gv_SegmentWiseSecondarySaleAnalysisReport1.DataSource = null;
                gv_SegmentWiseSecondarySaleAnalysisReport1.DataBind();
                uscMsgBox1.AddMessage("No record found for Segment 2!!!", uscMsgBox.enmMessageType.Attention);
            }
            DataSet NewDataSet = dsDetails;
            DataTable dt = NewDataSet.Tables[0];
            ArrayList at = (ArrayList)Session["AllDataWithFooter1"];
            DataRow dr = dt.NewRow();
            dt.Columns["Total"].SetOrdinal(13);
            dr["Segment"] = "Total";
            dt.Rows.Add(dr);
            
            int i = 0;
            foreach (object obj in at)
            {
                int j = 1;
                List<decimal> ls = (List<decimal>)obj;
                foreach (decimal item in ls)
                {
                    dt.Rows[i][j] = item;
                    j++;
                }
                i++;
            }
            DataSet MyData = new DataSet();
            DataTable T1 = new DataTable();
            T1 = dt.Copy();
            DataTable T2 = new DataTable();
            T2 = dt1.Copy();
            MyData.Tables.Add(T1);
            MyData.Tables.Add(T2);
            Session["SegRep1"] = MyData;
            Session["SegRep1Name"] = ddlDistributor.SelectedItem;
        }

        protected void gv_SegmentWiseSecondarySaleAnalysisReport1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            ArrayList FirstTblData = new ArrayList();
            if (e.Row.RowType == DataControlRowType.DataRow)
            {   
                Label lblJanuary = (Label)e.Row.FindControl("lblJanuary");
                Label lblFebruary = (Label)e.Row.FindControl("lblFebruary");
                Label lblMarch = (Label)e.Row.FindControl("lblMarch");
                Label lblApril = (Label)e.Row.FindControl("lblApril");
                Label lblMay = (Label)e.Row.FindControl("lblMay");
                Label lblJune = (Label)e.Row.FindControl("lblJune");
                Label lblJuly = (Label)e.Row.FindControl("lblJuly");
                Label lblAugust = (Label)e.Row.FindControl("lblAugust");
                Label lblSeptember = (Label)e.Row.FindControl("lblSeptember");
                Label lblOctober = (Label)e.Row.FindControl("lblOctober");
                Label lblNovember = (Label)e.Row.FindControl("lblNovember");
                Label lblDecember = (Label)e.Row.FindControl("lblDecember");
                Label lblTotal = (Label)e.Row.FindControl("lblTotal");

                if (lblJanuary.Text == "")
                {
                    lblJanuary.Text = "0";
                }
                
                if (lblFebruary.Text == "")
                {
                    lblFebruary.Text = "0";
                }

                if (lblMarch.Text == "")
                {
                    lblMarch.Text = "0";
                }

                if (lblApril.Text == "")
                {
                    lblApril.Text = "0";
                }

                if (lblMay.Text == "")
                {
                    lblMay.Text = "0";
                }

                if (lblJune.Text == "")
                {
                    lblJune.Text = "0";
                }

                if (lblJuly.Text == "")
                {
                    lblJuly.Text = "0";
                }
                if (lblAugust.Text == "")
                {
                    lblAugust.Text = "0";
                }

                if (lblSeptember.Text == "")
                {
                    lblSeptember.Text = "0";
                }

                if (lblOctober.Text == "")
                {
                    lblOctober.Text = "0";
                }

                if (lblNovember.Text == "")
                {
                    lblNovember.Text = "0";
                }

                if (lblDecember.Text == "")
                {
                    lblDecember.Text = "0";
                }
                if (lblTotal.Text == "")
                {
                    lblTotal.Text = "0";
                }

                total = total + Convert.ToDecimal(lblJanuary.Text);
                total1 = total1 + Convert.ToDecimal(lblFebruary.Text);
                total2 = total2 + Convert.ToDecimal(lblMarch.Text);
                total3 = total3 + Convert.ToDecimal(lblApril.Text);
                total4 = total4 + Convert.ToDecimal(lblMay.Text);
                total5 = total5 + Convert.ToDecimal(lblJune.Text);
                total6 = total6 + Convert.ToDecimal(lblJuly.Text);
                total7 = total7 + Convert.ToDecimal(lblAugust.Text);
                total8 = total8 + Convert.ToDecimal(lblSeptember.Text);
                total9 = total9 + Convert.ToDecimal(lblOctober.Text);
                total10 = total10 + Convert.ToDecimal(lblNovember.Text);
                total11 = total11 + Convert.ToDecimal(lblDecember.Text);
                //  total12 = total + total1 + total2 + total3 + total4 + total5 + total6 + total7 + total8 + total9 + total10 + total11 ;
                lblTotal.Text = (Convert.ToDecimal(lblJanuary.Text) + Convert.ToDecimal(lblFebruary.Text) + Convert.ToDecimal(lblMarch.Text) + Convert.ToDecimal(lblApril.Text) + Convert.ToDecimal(lblMay.Text) + Convert.ToDecimal(lblJune.Text) + Convert.ToDecimal(lblJuly.Text) + Convert.ToDecimal(lblAugust.Text) + Convert.ToDecimal(lblSeptember.Text) + Convert.ToDecimal(lblOctober.Text) + Convert.ToDecimal(lblNovember.Text) + Convert.ToDecimal(lblDecember.Text)).ToString();


                //footertotal = total12 + Convert.ToDecimal(lblTotal.Text);

                //lblTotal.Text = total12.ToString();
                
               // FirstTblData.Add(total, total1, total2, total3, total4, total5, total6, total7, total8, total9, total10, total11, lblTotal.Text);

            }            
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                List<decimal> list = new List<decimal>();
                Label lbl_January = (Label)e.Row.FindControl("lbl_January");
                Label lbl_February = (Label)e.Row.FindControl("lbl_February");
                Label lbl_March = (Label)e.Row.FindControl("lbl_March");
                Label lbl_April = (Label)e.Row.FindControl("lbl_April");
                Label lbl_May = (Label)e.Row.FindControl("lbl_May");
                Label lbl_June = (Label)e.Row.FindControl("lbl_June");
                Label lbl_July = (Label)e.Row.FindControl("lbl_July");
                Label lbl_August = (Label)e.Row.FindControl("lbl_August");
                Label lbl_September = (Label)e.Row.FindControl("lbl_September");
                Label lbl_October = (Label)e.Row.FindControl("lbl_October");
                Label lbl_November = (Label)e.Row.FindControl("lbl_November");
                Label lbl_December = (Label)e.Row.FindControl("lbl_December");
                Label lbl_Total = (Label)e.Row.FindControl("lbl_Total");

                lbl_January.Text = total.ToString();
                lbl_February.Text = total1.ToString();
                lbl_March.Text = total2.ToString();
                lbl_April.Text = total3.ToString();
                lbl_May.Text = total4.ToString();
                lbl_June.Text = total5.ToString();
                lbl_July.Text = total6.ToString();
                lbl_August.Text = total7.ToString();
                lbl_September.Text = total8.ToString();
                lbl_October.Text = total9.ToString();
                lbl_November.Text = total10.ToString();
                lbl_December.Text = total11.ToString();
                total12 = total + total1 + total2 + total3 + total4 + total5 + total6 + total7 + total8 + total9 + total10 + total11;
                lbl_Total.Text= (total12).ToString();
                //  lbl_Total.Text = total12.ToString();

                foreach (GridViewRow row in gv_SegmentWiseSecondarySaleAnalysisReport1.Rows)
                {                    
                    Label lblJanuary = (Label)row.FindControl("lblJanuary");
                    Label lblFebruary = (Label)row.FindControl("lblFebruary");
                    Label lblMarch = (Label)row.FindControl("lblMarch");
                    Label lblApril = (Label)row.FindControl("lblApril");
                    Label lblMay = (Label)row.FindControl("lblMay");
                    Label lblJune = (Label)row.FindControl("lblJune");
                    Label lblJuly = (Label)row.FindControl("lblJuly");
                    Label lblAugust = (Label)row.FindControl("lblAugust");
                    Label lblSeptember = (Label)row.FindControl("lblSeptember");
                    Label lblOctober = (Label)row.FindControl("lblOctober");
                    Label lblNovember = (Label)row.FindControl("lblNovember");
                    Label lblDecember = (Label)row.FindControl("lblDecember");
                    Label lblTotal = (Label)row.FindControl("lblTotal");  


                    if (total != 0)
                    {
                        percentage = decimal.Round(Convert.ToDecimal(lblJanuary.Text) / total * 100, 2);
                        lblJanuary.Text = percentage.ToString();
                    }

                    if (total1 != 0)
                    {
                        percentage1 = decimal.Round(Convert.ToDecimal(lblFebruary.Text) / total1 * 100, 2);
                        lblFebruary.Text = percentage1.ToString();
                    }
                    if (total2 != 0)
                    {
                        percentage2 = decimal.Round(Convert.ToDecimal(lblMarch.Text) / total2 * 100, 2);
                        lblMarch.Text = percentage2.ToString();
                    }
                    if (total3 != 0)
                    {
                        percentage3 = decimal.Round(Convert.ToDecimal(lblApril.Text) / total3 * 100, 2);
                        lblApril.Text = percentage3.ToString();
                    }
                    if (total4 != 0)
                    {
                        percentage4 = decimal.Round(Convert.ToDecimal(lblMay.Text) / total4 * 100, 2);
                        lblMay.Text = percentage4.ToString();
                    }
                    if (total5 != 0)
                    {
                        percentage5 = decimal.Round(Convert.ToDecimal(lblJune.Text) / total5 * 100, 2);
                        lblJune.Text = percentage5.ToString();
                    }
                    if (total6 != 0)
                    {
                        percentage6 = decimal.Round(Convert.ToDecimal(lblJuly.Text) / total6 * 100, 2);
                        lblJuly.Text = percentage6.ToString();
                    }
                    if (total7 != 0)
                    {
                        percentage7 = decimal.Round(Convert.ToDecimal(lblAugust.Text) / total7 * 100, 2);
                        lblAugust.Text = percentage7.ToString();
                    }
                    if (total8 != 0)
                    {
                        percentage8 = decimal.Round(Convert.ToDecimal(lblSeptember.Text) / total8 * 100, 2);
                        lblSeptember.Text = percentage8.ToString();
                    }
                    if (total9 != 0)
                    {
                        percentage9 = decimal.Round(Convert.ToDecimal(lblOctober.Text) / total9 * 100, 2);
                        lblOctober.Text = percentage9.ToString();
                    }
                    if (total10 != 0)
                    {
                        percentage10 = decimal.Round(Convert.ToDecimal(lblNovember.Text) / total10 * 100, 2);
                        lblNovember.Text = percentage10.ToString();
                    }
                    if (total11 != 0)
                    {
                        percentage11 = decimal.Round(Convert.ToDecimal(lblDecember.Text) / total11 * 100, 2);
                        lblDecember.Text = percentage11.ToString();
                    }
                   if (total12 != 0)
                    {
                        percentage12 = decimal.Round(Convert.ToDecimal(lblTotal.Text) / total12 * 100, 2);
                        lblTotal.Text = percentage12.ToString();
                    }
                    t = t + Convert.ToDecimal(lblJanuary.Text);
                    t1 = t1 + Convert.ToDecimal(lblFebruary.Text);
                    t2 = t2 + Convert.ToDecimal(lblMarch.Text);
                    t3 = t3 + Convert.ToDecimal(lblApril.Text);
                    t4 = t4 + Convert.ToDecimal(lblMay.Text);
                    t5 = t5 + Convert.ToDecimal(lblJune.Text);
                    t6 = t6 + Convert.ToDecimal(lblJuly.Text);
                    t7 = t7 + Convert.ToDecimal(lblAugust.Text);
                    t8 = t8 + Convert.ToDecimal(lblSeptember.Text);
                    t9 = t9 + Convert.ToDecimal(lblOctober.Text);
                    t10 = t10 + Convert.ToDecimal(lblNovember.Text);
                    t11 = t11 + Convert.ToDecimal(lblDecember.Text);
                  //  t12 = t + t1 + t2 + t3 + t4 + t5 + t6 + t7 + t8 + t9 + t10 + t11 ;
                   t12 = t12 + Convert.ToDecimal(lblTotal.Text);
                    //     lblTotal.Text = t12.ToString();
                    List<decimal> ls = new List<decimal>();
                    ls.Add(Convert.ToDecimal(lblJanuary.Text));
                    ls.Add(Convert.ToDecimal(lblFebruary.Text));
                    ls.Add(Convert.ToDecimal(lblMarch.Text));
                    ls.Add(Convert.ToDecimal(lblApril.Text));
                    ls.Add(Convert.ToDecimal(lblMay.Text));
                    ls.Add(Convert.ToDecimal(lblJune.Text));
                    ls.Add(Convert.ToDecimal(lblJuly.Text));
                    ls.Add(Convert.ToDecimal(lblAugust.Text));
                    ls.Add(Convert.ToDecimal(lblSeptember.Text));
                    ls.Add(Convert.ToDecimal(lblOctober.Text));
                    ls.Add(Convert.ToDecimal(lblNovember.Text));
                    ls.Add(Convert.ToDecimal(lblDecember.Text));
                    ls.Add(Convert.ToDecimal(lblTotal.Text));
                    if((ArrayList)Session["FirstTableData"]!=null)
                    {
                        FirstTblData = (ArrayList)Session["FirstTableData"];
                    } 
                    FirstTblData.Add(ls);
                    Session["FirstTableData"] = FirstTblData;
                    //lbl_January.Text = t.ToString();


                    //lbl_February.Text = t1.ToString();
                    //lbl_March.Text = t2.ToString();
                    //lbl_April.Text = t3.ToString();
                    //lbl_May.Text = t4.ToString();
                    //lbl_June.Text = t5.ToString();
                    //lbl_July.Text = t6.ToString();
                    //lbl_August.Text = t7.ToString();
                    //lbl_September.Text = t8.ToString();
                    //lbl_October.Text = t9.ToString();
                    //lbl_November.Text = t10.ToString();
                    //lbl_December.Text = t11.ToString();
                    //lbl_Total.Text = t12.ToString();
                    List<decimal> lsf = new List<decimal>();
                    if (t != 0)
                    {
                        lbl_January.Text = decimal.Round(t / t * 100, 2).ToString();                       
                    }
                    if (t1 != 0)
                    {
                        lbl_February.Text = decimal.Round(t1 / t1 * 100, 2).ToString();                        
                    }
                    if (t2 != 0)
                    {
                        lbl_March.Text = decimal.Round(t2 / t2 * 100, 2).ToString();                        
                    }
                    if (t3 != 0)
                    {
                        lbl_April.Text = decimal.Round(t3 / t3 * 100, 2).ToString();                        
                    }
                    if (t4 != 0)
                    {
                        lbl_May.Text = decimal.Round(t4 / t4 * 100, 2).ToString();                        
                    }
                    if (t5 != 0)
                    {
                        lbl_June.Text = decimal.Round(t5 / t5 * 100, 2).ToString();                        
                    }
                    if (t6 != 0)
                    {
                        lbl_July.Text = decimal.Round(t6 / t6 * 100, 2).ToString();                        
                    }
                    if (t7 != 0)
                    {
                        lbl_August.Text = decimal.Round(t7 / t7 * 100, 2).ToString();                        
                    }
                    if (t8 != 0)
                    {
                        lbl_September.Text = decimal.Round(t8 / t8 * 100, 2).ToString();                        
                    }
                    if (t9 != 0)
                    {
                        lbl_October.Text = decimal.Round(t9 / t9 * 100, 2).ToString();                        
                    }
                    if (t10 != 0)
                    {
                        lbl_November.Text = decimal.Round(t10 / t10 * 100, 2).ToString();                        
                    }
                    if (t11 != 0)
                    {
                        lbl_December.Text = decimal.Round(t11 / t11 * 100, 2).ToString();                        
                    }
                    if (t12 != 0)
                    {
                        lbl_Total.Text = decimal.Round(t12 / t12 * 100, 2).ToString();                        
                    }
                    lsf.Add(Convert.ToDecimal(lbl_January.Text));
                    lsf.Add(Convert.ToDecimal(lbl_February.Text));
                    lsf.Add(Convert.ToDecimal(lbl_March.Text));
                    lsf.Add(Convert.ToDecimal(lbl_April.Text));
                    lsf.Add(Convert.ToDecimal(lbl_May.Text));
                    lsf.Add(Convert.ToDecimal(lbl_June.Text));
                    lsf.Add(Convert.ToDecimal(lbl_July.Text));
                    lsf.Add(Convert.ToDecimal(lbl_August.Text));
                    lsf.Add(Convert.ToDecimal(lbl_September.Text));
                    lsf.Add(Convert.ToDecimal(lbl_October.Text));
                    lsf.Add(Convert.ToDecimal(lbl_November.Text));
                    lsf.Add(Convert.ToDecimal(lbl_December.Text));
                    lsf.Add(Convert.ToDecimal(lbl_Total.Text));
                    list = lsf;
                }
                FirstTblData = (ArrayList)Session["FirstTableData"];
                FirstTblData.Add(list);  
            }

            Session["AllDataWithFooter1"] = FirstTblData;
        }

        protected void gvSegmentWiseSecondarySaleAnalysisReport1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblJanuary1 = (Label)e.Row.FindControl("lblJanuary1");
                Label lblFebruary1 = (Label)e.Row.FindControl("lblFebruary1");
                Label lblMarch1 = (Label)e.Row.FindControl("lblMarch1");
                Label lblApril1 = (Label)e.Row.FindControl("lblApril1");
                Label lblMay1 = (Label)e.Row.FindControl("lblMay1");
                Label lblJune1 = (Label)e.Row.FindControl("lblJune1");
                Label lblJuly1 = (Label)e.Row.FindControl("lblJuly1");
                Label lblAugust1 = (Label)e.Row.FindControl("lblAugust1");
                Label lblSeptember1 = (Label)e.Row.FindControl("lblSeptember1");
                Label lblOctober1 = (Label)e.Row.FindControl("lblOctober1");
                Label lblNovember1 = (Label)e.Row.FindControl("lblNovember1");
                Label lblDecember1 = (Label)e.Row.FindControl("lblDecember1");
                Label lblTotal1 = (Label)e.Row.FindControl("lblTotal1");

                if (lblJanuary1.Text == "")
                {
                    lblJanuary1.Text = "0";
                }

                if (lblFebruary1.Text == "")
                {
                    lblFebruary1.Text = "0";
                }

                if (lblMarch1.Text == "")
                {
                    lblMarch1.Text = "0";
                }

                if (lblApril1.Text == "")
                {
                    lblApril1.Text = "0";
                }

                if (lblMay1.Text == "")
                {
                    lblMay1.Text = "0";
                }

                if (lblJune1.Text == "")
                {
                    lblJune1.Text = "0";
                }

                if (lblJuly1.Text == "")
                {
                    lblJuly1.Text = "0";
                }
                if (lblAugust1.Text == "")
                {
                    lblAugust1.Text = "0";
                }

                if (lblSeptember1.Text == "")
                {
                    lblSeptember1.Text = "0";
                }

                if (lblOctober1.Text == "")
                {
                    lblOctober1.Text = "0";
                }

                if (lblNovember1.Text == "")
                {
                    lblNovember1.Text = "0";
                }

                if (lblDecember1.Text == "")
                {
                    lblDecember1.Text = "0";
                }
                if (lblTotal1.Text == "")
                {
                    lblTotal1.Text = "0";
                }
                gvtotal = gvtotal + Convert.ToDecimal(lblJanuary1.Text);
                gvtotal1 = gvtotal1 + Convert.ToDecimal(lblFebruary1.Text);
                gvtotal2 = gvtotal2 + Convert.ToDecimal(lblMarch1.Text);
                gvtotal3 = gvtotal3 + Convert.ToDecimal(lblApril1.Text);
                gvtotal4 = gvtotal4 + Convert.ToDecimal(lblMay1.Text);
                gvtotal5 = gvtotal5 + Convert.ToDecimal(lblJune1.Text);
                gvtotal6 = gvtotal6 + Convert.ToDecimal(lblJuly1.Text);
                gvtotal7 = gvtotal7 + Convert.ToDecimal(lblAugust1.Text);
                gvtotal8 = gvtotal8 + Convert.ToDecimal(lblSeptember1.Text);
                gvtotal9 = gvtotal9 + Convert.ToDecimal(lblOctober1.Text);
                gvtotal10 = gvtotal10 + Convert.ToDecimal(lblNovember1.Text);
                gvtotal11 = gvtotal11 + Convert.ToDecimal(lblDecember1.Text);
                //gvtotal12 = gvtotal + gvtotal1 + gvtotal2 + gvtotal3 + gvtotal4 + gvtotal5 + gvtotal6 + gvtotal7 + gvtotal8 + gvtotal9 + gvtotal10 + gvtotal11;
                //lblTotal1.Text = gvtotal12.ToString();

                lblTotal1.Text = (Convert.ToDecimal(lblJanuary1.Text) + Convert.ToDecimal(lblFebruary1.Text) + Convert.ToDecimal(lblMarch1.Text) + Convert.ToDecimal(lblApril1.Text) + Convert.ToDecimal(lblMay1.Text) + Convert.ToDecimal(lblJune1.Text) + Convert.ToDecimal(lblJuly1.Text) + Convert.ToDecimal(lblAugust1.Text) + Convert.ToDecimal(lblSeptember1.Text) + Convert.ToDecimal(lblOctober1.Text) + Convert.ToDecimal(lblNovember1.Text) + Convert.ToDecimal(lblDecember1.Text)).ToString();

            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                List<decimal> list = new List<decimal>();
                Label lbl_January1 = (Label)e.Row.FindControl("lbl_January1");
                Label lbl_February1 = (Label)e.Row.FindControl("lbl_February1");
                Label lbl_March1 = (Label)e.Row.FindControl("lbl_March1");
                Label lbl_April1 = (Label)e.Row.FindControl("lbl_April1");
                Label lbl_May1 = (Label)e.Row.FindControl("lbl_May1");
                Label lbl_June1 = (Label)e.Row.FindControl("lbl_June1");
                Label lbl_July1 = (Label)e.Row.FindControl("lbl_July1");
                Label lbl_August1 = (Label)e.Row.FindControl("lbl_August1");
                Label lbl_September1 = (Label)e.Row.FindControl("lbl_September1");
                Label lbl_October1 = (Label)e.Row.FindControl("lbl_October1");
                Label lbl_November1 = (Label)e.Row.FindControl("lbl_November1");
                Label lbl_December1 = (Label)e.Row.FindControl("lbl_December1");
                Label lbl_Total1 = (Label)e.Row.FindControl("lbl_Total1");

                lbl_January1.Text = gvtotal.ToString();
                lbl_February1.Text = gvtotal1.ToString();
                lbl_March1.Text = gvtotal2.ToString();
                lbl_April1.Text = gvtotal3.ToString();
                lbl_May1.Text = gvtotal4.ToString();
                lbl_June1.Text = gvtotal5.ToString();
                lbl_July1.Text = gvtotal6.ToString();
                lbl_August1.Text = gvtotal7.ToString();
                lbl_September1.Text = gvtotal8.ToString();
                lbl_October1.Text = gvtotal9.ToString();
                lbl_November1.Text = gvtotal10.ToString();
                lbl_December1.Text = gvtotal11.ToString();
                gvtotal12 = gvtotal + gvtotal1 + gvtotal2 + gvtotal3 + gvtotal4 + gvtotal5 + gvtotal6 + gvtotal7 + gvtotal8 + gvtotal9 + gvtotal10 + gvtotal11;
                lbl_Total1.Text = (gvtotal12).ToString();
                //  lbl_Total1.Text = gvtotal12.ToString();

                foreach (GridViewRow row in gvSegmentWiseSecondarySaleAnalysisReport1.Rows)
                {
                    Label lblJanuary1 = (Label)row.FindControl("lblJanuary1");
                    Label lblFebruary1 = (Label)row.FindControl("lblFebruary1");
                    Label lblMarch1 = (Label)row.FindControl("lblMarch1");
                    Label lblApril1 = (Label)row.FindControl("lblApril1");
                    Label lblMay1 = (Label)row.FindControl("lblMay1");
                    Label lblJune1 = (Label)row.FindControl("lblJune1");
                    Label lblJuly1 = (Label)row.FindControl("lblJuly1");
                    Label lblAugust1 = (Label)row.FindControl("lblAugust1");
                    Label lblSeptember1 = (Label)row.FindControl("lblSeptember1");
                    Label lblOctober1 = (Label)row.FindControl("lblOctober1");
                    Label lblNovember1 = (Label)row.FindControl("lblNovember1");
                    Label lblDecember1 = (Label)row.FindControl("lblDecember1");
                    Label lblTotal1 = (Label)row.FindControl("lblTotal1");



                    if (gvtotal != 0)
                    {
                        gvpercentage = decimal.Round(Convert.ToDecimal(lblJanuary1.Text) / gvtotal * 100, 2);
                        lblJanuary1.Text = gvpercentage.ToString();
                    }

                    if (gvtotal1 != 0)
                    {
                        gvpercentage1 = decimal.Round(Convert.ToDecimal(lblFebruary1.Text) / gvtotal1 * 100, 2);
                        lblFebruary1.Text = gvpercentage1.ToString();
                    }
                    if (gvtotal2 != 0)
                    {
                        gvpercentage2 = decimal.Round(Convert.ToDecimal(lblMarch1.Text) / gvtotal2 * 100, 2);
                        lblMarch1.Text = gvpercentage2.ToString();
                    }
                    if (gvtotal3 != 0)
                    {
                        gvpercentage3 = decimal.Round(Convert.ToDecimal(lblApril1.Text) / gvtotal3 * 100, 2);
                        lblApril1.Text = gvpercentage3.ToString();
                    }
                    if (gvtotal4 != 0)
                    {
                        gvpercentage4 = decimal.Round(Convert.ToDecimal(lblMay1.Text) / gvtotal4 * 100, 2);
                        lblMay1.Text = gvpercentage4.ToString();
                    }
                    if (gvtotal5 != 0)
                    {
                        gvpercentage5 = decimal.Round(Convert.ToDecimal(lblJune1.Text) / gvtotal5 * 100, 2);
                        lblJune1.Text = gvpercentage5.ToString();
                    }
                    if (gvtotal6 != 0)
                    {
                        gvpercentage6 = decimal.Round(Convert.ToDecimal(lblJuly1.Text) / gvtotal6 * 100, 2);
                        lblJuly1.Text = gvpercentage6.ToString();
                    }
                    if (gvtotal7 != 0)
                    {
                        gvpercentage7 = decimal.Round(Convert.ToDecimal(lblAugust1.Text) / gvtotal7 * 100, 2);
                        lblAugust1.Text = gvpercentage7.ToString();
                    }
                    if (gvtotal8 != 0)
                    {
                        gvpercentage8 = decimal.Round(Convert.ToDecimal(lblSeptember1.Text) / gvtotal8 * 100, 2);
                        lblSeptember1.Text = gvpercentage8.ToString();
                    }
                    if (gvtotal9 != 0)
                    {
                        gvpercentage9 = decimal.Round(Convert.ToDecimal(lblOctober1.Text) / gvtotal9 * 100, 2);
                        lblOctober1.Text = gvpercentage9.ToString();
                    }
                    if (gvtotal10 != 0)
                    {
                        gvpercentage10 = decimal.Round(Convert.ToDecimal(lblNovember1.Text) / gvtotal10 * 100, 2);
                        lblNovember1.Text = gvpercentage10.ToString();
                    }
                    if (gvtotal11 != 0)
                    {
                        gvpercentage11 = decimal.Round(Convert.ToDecimal(lblDecember1.Text) / gvtotal11 * 100, 2);
                        lblDecember1.Text = gvpercentage11.ToString();
                    }
                    if (gvtotal12 != 0)
                    {
                        gvpercentage12 = decimal.Round(Convert.ToDecimal(lblTotal1.Text) / gvtotal12 * 100, 2);
                        lblTotal1.Text = gvpercentage12.ToString();
                    }

                    gvt = gvt + Convert.ToDecimal(lblJanuary1.Text);
                    gvt1 = gvt1 + Convert.ToDecimal(lblFebruary1.Text);
                    gvt2 = gvt2 + Convert.ToDecimal(lblMarch1.Text);
                    gvt3 = gvt3 + Convert.ToDecimal(lblApril1.Text);
                    gvt4 = gvt4 + Convert.ToDecimal(lblMay1.Text);
                    gvt5 = gvt5 + Convert.ToDecimal(lblJune1.Text);
                    gvt6 = gvt6 + Convert.ToDecimal(lblJuly1.Text);
                    gvt7 = gvt7 + Convert.ToDecimal(lblAugust1.Text);
                    gvt8 = gvt8 + Convert.ToDecimal(lblSeptember1.Text);
                    gvt9 = gvt9 + Convert.ToDecimal(lblOctober1.Text);
                    gvt10 = gvt10 + Convert.ToDecimal(lblNovember1.Text);
                    gvt11 = gvt11 + Convert.ToDecimal(lblDecember1.Text);
                    //  gvt11 = gvt + gvt1 + gvt2 + gvt3 + gvt4 + gvt5 + gvt6 + gvt7 + gvt8 + gvt9 + gvt10 + gvt11;
                    gvt12 = gvt12 + Convert.ToDecimal(lblTotal1.Text);
                    lblTotal1.Text = gvt12.ToString();

                    List<decimal> ls = new List<decimal>();
                    ls.Add(Convert.ToDecimal(lblJanuary1.Text));
                    ls.Add(Convert.ToDecimal(lblFebruary1.Text));
                    ls.Add(Convert.ToDecimal(lblMarch1.Text));
                    ls.Add(Convert.ToDecimal(lblApril1.Text));
                    ls.Add(Convert.ToDecimal(lblMay1.Text));
                    ls.Add(Convert.ToDecimal(lblJune1.Text));
                    ls.Add(Convert.ToDecimal(lblJuly1.Text));
                    ls.Add(Convert.ToDecimal(lblAugust1.Text));
                    ls.Add(Convert.ToDecimal(lblSeptember1.Text));
                    ls.Add(Convert.ToDecimal(lblOctober1.Text));
                    ls.Add(Convert.ToDecimal(lblNovember1.Text));
                    ls.Add(Convert.ToDecimal(lblDecember1.Text));
                    ls.Add(Convert.ToDecimal(lblTotal1.Text));
                    if ((ArrayList)Session["SecondTableData"] != null)
                    {
                        SecondTblData = (ArrayList)Session["SecondTableData"];
                    }
                    SecondTblData.Add(ls);
                    Session["SecondTableData"] = SecondTblData;

                    //lbl_January1.Text = gvt.ToString();
                    //lbl_February1.Text = gvt1.ToString();
                    //lbl_March1.Text = gvt2.ToString();
                    //lbl_April1.Text = gvt3.ToString();
                    //lbl_May1.Text = gvt4.ToString();
                    //lbl_June1.Text = gvt5.ToString();
                    //lbl_July1.Text = gvt6.ToString();
                    //lbl_August1.Text = gvt7.ToString();
                    //lbl_September1.Text = gvt8.ToString();
                    //lbl_October1.Text = gvt9.ToString();
                    //lbl_November1.Text = gvt10.ToString();
                    //lbl_December1.Text = gvt11.ToString();
                    //lbl_Total1.Text = gvt12.ToString();
                    List<decimal> lsf = new List<decimal>();
                    if (gvt != 0)
                    {
                        lbl_January1.Text = decimal.Round(gvt / gvt * 100, 2).ToString();                        
                    }
                    if (gvt1 != 0)
                    {
                        lbl_February1.Text = decimal.Round(gvt1 / gvt1 * 100, 2).ToString();                        
                    }
                    if (gvt2 != 0)
                    {
                        lbl_March1.Text = decimal.Round(gvt2 / gvt2 * 100, 2).ToString();                        
                    }
                    if (gvt3 != 0)
                    {
                        lbl_April1.Text = decimal.Round(gvt3 / gvt3 * 100, 2).ToString();                        
                    }
                    if (gvt4 != 0)
                    {
                        lbl_May1.Text = decimal.Round(gvt4 / gvt4 * 100, 2).ToString();                        
                    }
                    if (gvt5 != 0)
                    {
                        lbl_June1.Text = decimal.Round(gvt5 / gvt5 * 100, 2).ToString();                        
                    }
                    if (gvt6 != 0)
                    {
                        lbl_July1.Text = decimal.Round(gvt6 / gvt6 * 100, 2).ToString();                        
                    }
                    if (gvt7 != 0)
                    {
                        lbl_August1.Text = decimal.Round(gvt7 / gvt7 * 100, 2).ToString();                        
                    }
                    if (gvt8 != 0)
                    {
                        lbl_September1.Text = decimal.Round(gvt8 / gvt8 * 100, 2).ToString();                        
                    }
                    if (gvt9 != 0)
                    {
                        lbl_October1.Text = decimal.Round(gvt9 / gvt9 * 100, 2).ToString();                        
                    }
                    if (gvt10 != 0)
                    {
                        lbl_November1.Text = decimal.Round(gvt10 / gvt10 * 100, 2).ToString();                        
                    }
                    if (gvt11 != 0)
                    {
                        lbl_December1.Text = decimal.Round(gvt11 / gvt11 * 100, 2).ToString();                        
                    }
                    if (gvt12 != 0)
                    {
                        lbl_Total1.Text = decimal.Round(gvt12 / gvt12 * 100, 2).ToString();                        
                    }
                    lsf.Add(Convert.ToDecimal(lbl_January1.Text));
                    lsf.Add(Convert.ToDecimal(lbl_February1.Text));
                    lsf.Add(Convert.ToDecimal(lbl_March1.Text));
                    lsf.Add(Convert.ToDecimal(lbl_April1.Text));
                    lsf.Add(Convert.ToDecimal(lbl_May1.Text));
                    lsf.Add(Convert.ToDecimal(lbl_June1.Text));
                    lsf.Add(Convert.ToDecimal(lbl_July1.Text));
                    lsf.Add(Convert.ToDecimal(lbl_August1.Text));
                    lsf.Add(Convert.ToDecimal(lbl_September1.Text));
                    lsf.Add(Convert.ToDecimal(lbl_October1.Text));
                    lsf.Add(Convert.ToDecimal(lbl_November1.Text));
                    lsf.Add(Convert.ToDecimal(lbl_December1.Text));
                    lsf.Add(Convert.ToDecimal(lbl_Total1.Text));
                    list = lsf;
                }
                SecondTblData = (ArrayList)Session["SecondTableData"];
                SecondTblData.Add(list);
            }
            Session["AllDataWithFooter2"] = SecondTblData;
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("SegmentWiseSecondarySaleAnalysisReport1.aspx");
        }

        protected void btnDownloadToExcel_Click(object sender, ImageClickEventArgs e)
        {            
            string Filename = "SegWisSecSaleAnaReport1_(" + Session["SegRep1Name"].ToString() + ")";
            DataSet ds = new DataSet();
            if (Session["SegRep1"] != null)
            { ds = (Common.IsValidDataSet((DataSet)Session["SegRep1"])) ? (DataSet)Session["SegRep1"] : null; }
            else { ds = null; }
            DownLoadExcelFile obj = new DownLoadExcelFile();
            string Result = obj.DownloadToExcelDataset(ds, Filename);
            string Msg = Result == "No Data Found" ? Result : "Error Occured";
            ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('" + Msg + "');", true);
        }

    }
}