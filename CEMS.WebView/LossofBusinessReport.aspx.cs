using CEMS.DataAccess;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utility.DataAccessUtility;

namespace CEMS.WebView
{
    public partial class LossofBusinessReport : System.Web.UI.Page
    {
        LossofBusinessReportDataAccess LBDA = new LossofBusinessReportDataAccess();
        decimal sum = 0;
        decimal sum1 = 0;
        decimal sum2 = 0;
        decimal a = 0;
        decimal b = 0;
        int count = 0;
        decimal add = 0;
        decimal c = 0;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                Session["LossBus"] = "";
                Session["LossBusName"] ="";
                GetDealerName();
                GetStateName();
                GetRegionName();
                GetASMName();
                GetExecutiveName();
              
                AutoCompleteExtenderDescription.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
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

                if(Designation == "7" || Designation == "9")
                {
                    ddlASM.Enabled = false;
                }
                //if(Designation=="2")
                //{
                //    GetASMNameForZSMLogin();

                //}
                string RoleID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["RoleID"];
                btnDownloadToExcel.Visible = RoleID == "1" ? true : false;
            }
        }

        private void GetASMNameForZSMLogin()
        {
            DataSet ds = LBDA.FillASMForZSMLogin(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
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

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);
            parameter[2] = new SqlParameter("@userid", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("[Proc_MFPL_GetProducts_DisplayCustomerReturns]", parameter);
            List<string> Desc = new List<string>();
            string des, Id;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();
                Id = row["ItemId"].ToString();
                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["Description"].ToString(), row["ItemId"].ToString());
                Desc.Add(item);
            }
            return Desc;
        }

        protected void txtProductDescription_TextChanged(object sender, EventArgs e)
        {
            string Cid = hfProductId.Value;
            {
                Session["ProductId"] = Cid;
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
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            string Dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string WhereText = "";
            string str = "";
            DataSet dsDetails = new DataSet();
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
               
                    WhereText += "and PurchaseOrder.WhenEntered between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                
                
            }

            if (Dealerid == "1")
            {
                if (DID == "2" || DID == "4" || DID == "7" || DID == "5" || DID == "9" || DID == "14")
                {
                    if (ddlDistributor.SelectedIndex != 0)
                    {
                         WhereText += "and DealerMaster.DealerId ='" + ddlDistributor.SelectedValue + "'";
                        
                       
                    }
                    else
                    {
                       
                            WhereText += "and DealerMaster.DealerId in(" + "select DealerId from dealermaster where SE_OR_SSE=" + UID.TrimEnd(',') + " or ASM =" + UID.TrimEnd(',') + " or ZSM=" + UID.TrimEnd(',') + " or RSM=" + UID.TrimEnd(',') + " " + ")";
                        
                       
                    }

                }
                else
                {
                    if (ddlDistributor.SelectedIndex != 0)
                    {
                        
                            WhereText += "and DealerMaster.DealerId ='" + ddlDistributor.SelectedValue + "'";
                        
                       
                    }
                  
                }

            }
            else
            {
                
                
                    WhereText += "and DealerMaster.DealerId ='" + Dealerid + "'";
                
               
            }

            if (txtProductDescription.Text != "")
            {
                
                    WhereText += "and itemmaster.ItemId ='" + Session["ProductId"].ToString() + "'";
                
               
            }

            if (ddlRegion.SelectedIndex != 0)
            {
               
                    WhereText += "and RegionMaster.RegionID ='" + ddlRegion.SelectedValue.ToString() + "'";
                

            }

            if (ddlState.SelectedIndex != 0)
            {
                
                    WhereText += "and statemaster.region_code ='" + ddlState.SelectedValue.ToString() + "'";
                

            }

            if (ddlASM.SelectedIndex != 0)
            {
                
                    WhereText += "and ASMum.userid ='" + ddlASM.SelectedValue.ToString() + "'";
              

            }

            if (ddlExecutive.SelectedIndex != 0)
            {
               
                    WhereText += "and SE_OR_SSEum.userid ='" + ddlExecutive.SelectedValue.ToString() + "'";
                

            }


            if (Dealerid == "1")
            {
                str = @" select RegionMaster.RegionName,statemaster.State,ASMum.name as [ASM],SE_OR_SSEum.name as [Executive],DealerMaster.DealerName,
                        citymaster.name as [Location],ItemMaster.Description as [Product Description],sum(qty) as [PO Quantity KG],
                        Isnull(sum(InvoiceDetailMaster.InvoiceQty),0) as [Invoiced Qty KG], 

                        (Case when IsNull((sum(qty)-Isnull(sum(InvoiceDetailMaster.InvoiceQty),0)),0)>0 then IsNull((sum(qty)-Isnull(sum(InvoiceDetailMaster.InvoiceQty),0)),0) else 0 end)as [Balance Qty KG],

                        ReasonForPORejection.Description,convert(varchar,PurchaseOrder.WhenEntered,106) as [PO Date] from PurchaseOrder
                        left join PurchaseOrderItem on PurchaseOrderItem.poid=PurchaseOrder.poid
                        left join invoicehdr on invoicehdr.POPortalID=purchaseorder.POID
                        left join InvoiceDetailMaster on InvoiceHDR.InvoiceID=InvoiceDetailMaster.InvoiceID
                        left join ItemMaster on itemmaster.itemid=PurchaseOrderItem.ModelID
                        left join ReasonForPORejection on PurchaseOrderItem.Reason_for_Rejection=ReasonForPORejection.id
                        left join DealerMaster on dealermaster.dealerid=PurchaseOrder.DealerID
                        left join statemaster on statemaster.region_code = dealermaster.regionstateid
                        left join citymaster on citymaster.regioncode = statemaster.region_code and citymaster.citycode=dealermaster.dealercity 
                        left join usermaster SE_OR_SSEum on dealermaster.SE_OR_SSE=SE_OR_SSEum.UserID
                        left join usermaster ASMum on dealermaster.ASM=ASMum.UserID
                        left join RegionStateMaster on statemaster.region_code = RegionStateMaster.StateID
                        left join RegionMaster on RegionMaster.RegionID = RegionStateMaster.ZoneID
                         where (PurchaseOrderItem.Reason_for_Rejection<>0 or PurchaseOrderItem.Reason_for_Rejection<> null) " + WhereText + @"
                         group by ItemMaster.Description,ReasonForPORejection.Description,citymaster.name,
                         DealerMaster.DealerName,ASMum.name,SE_OR_SSEum.name,statemaster.State,RegionMaster.RegionName,PurchaseOrder.WhenEntered ";
            }

            else
            {
                str = @" select RegionMaster.RegionName,statemaster.State,ASMum.name as [ASM],SE_OR_SSEum.name as [Executive],DealerMaster.DealerName,
                        citymaster.name as [Location],ItemMaster.Description as [Product Description],sum(qty) as [PO Quantity KG],
                        Isnull(sum(InvoiceDetailMaster.InvoiceQty),0) as [Invoiced Qty KG], 

                        (Case when IsNull((sum(qty)-Isnull(sum(InvoiceDetailMaster.InvoiceQty),0)),0)>0 then IsNull((sum(qty)-Isnull(sum(InvoiceDetailMaster.InvoiceQty),0)),0) else 0 end)as [Balance Qty KG],

                        ReasonForPORejection.Description,convert(varchar,PurchaseOrder.WhenEntered,106) as [PO Date] from PurchaseOrder
                        left join PurchaseOrderItem on PurchaseOrderItem.poid=PurchaseOrder.poid
                        left join invoicehdr on invoicehdr.POPortalID=purchaseorder.POID
                        left join InvoiceDetailMaster on InvoiceHDR.InvoiceID=InvoiceDetailMaster.InvoiceID
                        left join ItemMaster on itemmaster.itemid=PurchaseOrderItem.ModelID
                        left join ReasonForPORejection on PurchaseOrderItem.Reason_for_Rejection=ReasonForPORejection.id
                        left join DealerMaster on dealermaster.dealerid=PurchaseOrder.DealerID
                        left join statemaster on statemaster.region_code = dealermaster.regionstateid
                        left join citymaster on citymaster.regioncode = statemaster.region_code and citymaster.citycode=dealermaster.dealercity 
                        left join usermaster SE_OR_SSEum on dealermaster.SE_OR_SSE=SE_OR_SSEum.UserID
                        left join usermaster ASMum on dealermaster.ASM=ASMum.UserID
                        left join RegionStateMaster on statemaster.region_code = RegionStateMaster.StateID
                        left join RegionMaster on RegionMaster.RegionID = RegionStateMaster.ZoneID
                         where (PurchaseOrderItem.Reason_for_Rejection<>0 or PurchaseOrderItem.Reason_for_Rejection<> null) " + WhereText + @"
                         group by ItemMaster.Description,ReasonForPORejection.Description,citymaster.name,
                         DealerMaster.DealerName,ASMum.name,SE_OR_SSEum.name,statemaster.State,RegionMaster.RegionName,PurchaseOrder.WhenEntered ";
            }


            Session["LossBus"] = str;
            Session["LossBusName"] = ddlDistributor.SelectedItem;
            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);


            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvLossofBusinessReport.DataSource = dsDetails;
                gvLossofBusinessReport.DataBind();
                foreach (GridViewRow row in gvLossofBusinessReport.Rows)
                {
                    count++;
                    Label lblPOQuantityKG = (Label)row.FindControl("lblPOQuantityKG");
                    Label lblInvoicedQtyKG = (Label)row.FindControl("lblInvoicedQtyKG");
                    Label lblBalanceQtyKG = (Label)row.FindControl("lblBalanceQtyKG");


                    if (lblPOQuantityKG.Text == "")
                    {
                        lblPOQuantityKG.Text = "0";

                    }


                    sum1 = Convert.ToDecimal(lblPOQuantityKG.Text) + sum1;
                    lblPO.Text = Convert.ToString(sum1);

                    a = Convert.ToDecimal(sum1);

                    lblPO.Text = a.ToString("#,##0.##");

                    if (lblInvoicedQtyKG.Text == "")
                    {
                        lblInvoicedQtyKG.Text = "0";

                    }


                    sum = Convert.ToDecimal(lblInvoicedQtyKG.Text) + sum;
                    lblInvoiced.Text = Convert.ToString(sum);

                    b = Convert.ToDecimal(sum);

                    lblInvoiced.Text = b.ToString("#,##0.##");

                    if (lblBalanceQtyKG.Text == "")
                    {
                        lblBalanceQtyKG.Text = "0";

                    }


                    sum2 = Convert.ToDecimal(lblBalanceQtyKG.Text) + sum2;
                    lblBalance.Text = Convert.ToString(sum2);

                    c = Convert.ToDecimal(sum2);

                    lblBalance.Text = c.ToString("#,##0.##");



                }
            }

            else
            {
                gvLossofBusinessReport.DataSource = null;
                gvLossofBusinessReport.DataBind();
                uscMsgBox1.AddMessage("No record found!!!", uscMsgBox.enmMessageType.Attention);
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Response.Redirect("LossofBusinessReport.aspx");
        }

        protected void btnDownloadToExcel_Click(object sender, ImageClickEventArgs e)
        {
            string Query = Session["LossBus"].ToString();
            string Filename = "LossofBusRep_"+ Session["LossBusName"].ToString() +")";
            DownLoadExcelFile obj = new DownLoadExcelFile();
            string Result = obj.DownloadToExcel(Query, Filename);
            string Msg = Result == "No Data Found" ? Result : "Error Occured";
            ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('" + Msg + "');", true);
        }

    }
}