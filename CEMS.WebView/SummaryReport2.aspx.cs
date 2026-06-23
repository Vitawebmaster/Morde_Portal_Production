using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace CEMS.WebView
{
    public partial class SummaryReport2 : System.Web.UI.Page
    {
        SummaryReportDataAccess smds = new SummaryReportDataAccess();
        SummaryReportDTO smdto = new SummaryReportDTO();
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        DataSet ds = new DataSet();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtFromDate.Text = DateTime.Now.AddDays(-7).ToString("dd MMM yyyy");
                txtToDate.Text = DateTime.Now.ToString("dd MMM yyyy");
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Summary Report";
                setdata();
            }
        }
        public void setdata()
        {
          
            FillProductdivision();
            FillAllDropdown();
            FillDesignation();
            ddlDesignation.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            FillDDEmployee();
            ddlAsm.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            FillDDEmployeeuser();
            if (ddlDesignation.SelectedValue == "1")
            {
                GetDropdownForCHS();
            }
            if (DID == "1" || DID == "8" || DID == "13" || DID == "22" || DID == "23" || DID == "12")
            {
                GetDropdownForCHS();
            }
        }
        private void GetDropdownForCHS()
        {
            DataSet ds = smds.DropdownForCHS();
            try
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlRegion.DataSource = ds.Tables[0];
                    ddlRegion.DataTextField = "RegionName";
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
            try
            {
                if (ds.Tables[1].Rows.Count > 0)
                {
                    ddlstate.DataSource = ds.Tables[1];
                    ddlstate.DataTextField = "State";
                    ddlstate.DataValueField = "Region_Code";
                    ddlstate.DataBind();
                }
                else
                {
                    ddlstate.DataSource = null;
                    ddlstate.DataBind();
                }
            }
            catch
            {
            }
            try
            {
                if (ds.Tables[2].Rows.Count > 0)
                {
                    ddlDealer.DataSource = ds.Tables[2];
                    ddlDealer.DataTextField = "DealerName";
                    ddlDealer.DataValueField = "DealerID";
                    ddlDealer.DataBind();
                }
                else
                {
                    ddlDealer.DataSource = null;
                    ddlDealer.DataBind();
                }
            }
            catch
            {
            }
        }
        private void FillAllDropdown()
        {
            DataSet ds = new DataSet();
            string uid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string did = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            smdto.userid = uid;
            ds = smds.AllDropdown(smdto);
            try
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlRegion.DataSource = ds.Tables[0];
                    ddlRegion.DataTextField = "RegionName";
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
            try
            {
                if (ds.Tables[1].Rows.Count > 0)
                {
                    ddlstate.DataSource = ds.Tables[1];
                    ddlstate.DataTextField = "State";
                    ddlstate.DataValueField = "Region_Code";
                    ddlstate.DataBind();
                }
                else
                {
                    ddlstate.DataSource = null;
                    ddlstate.DataBind();
                }
            }
            catch
            {
            }
            try
            {
                if (ds.Tables[2].Rows.Count > 0)
                {
                    ddlDealer.DataSource = ds.Tables[2];
                    ddlDealer.DataTextField = "DealerName";
                    ddlDealer.DataValueField = "DealerID";
                    ddlDealer.DataBind();
                }
                else
                {
                    ddlDealer.DataSource = null;
                    ddlDealer.DataBind();
                }
            }
            catch
            {
            }
            try
            {
                if (did == "1")
                {
                    if (ds.Tables[3].Rows.Count > 0)
                    {
                        ddlProductDescription.DataSource = ds.Tables[3];
                        ddlProductDescription.DataTextField = "ItemNo";
                        ddlProductDescription.DataValueField = "ItemID";
                        ddlProductDescription.DataBind();
                    }
                    else
                    {
                        ddlProductDescription.DataSource = null;
                        ddlProductDescription.DataBind();
                    }
                }
                else
                {
                    if (ds.Tables[4].Rows.Count > 0)
                    {
                        ddlProductDescription.DataSource = ds.Tables[4];
                        ddlProductDescription.DataTextField = "ItemNo";
                        ddlProductDescription.DataValueField = "ItemID";
                        ddlProductDescription.DataBind();
                    }
                    else
                    {
                        ddlProductDescription.DataSource = null;
                        ddlProductDescription.DataBind();
                    }
                }
            }
            catch
            {
            }
        }
        private void FillCity(string StateRegionCode, string userid)
        {
            DataSet ds1 = new DataSet();
            ds1 = smds.FillCity(StateRegionCode, userid);
            try
            {
                if (Common.IsValidDataSet(ds1))
                {
                    ddlLocation.DataSource = ds1.Tables[0];
                    ddlLocation.DataTextField = "Name";
                    ddlLocation.DataValueField = "CityCode";
                    ddlLocation.DataBind();
                }
                else
                {
                    ddlLocation.DataSource = null;
                    ddlLocation.DataBind();
                }
            }
            catch
            {
            }
        }
        private void FillProductdivision()
        {
            DataSet ds = smds.Productdivision();
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlProductDivision.DataSource = ds;
                    ddlProductDivision.DataTextField = "Description";
                    ddlProductDivision.DataValueField = "id";
                    ddlProductDivision.DataBind();
                }
                else
                {
                    ddlProductDivision.DataSource = null;
                    ddlProductDivision.DataBind();
                }
            }
            catch
            {
            }
        }
        private void FillDesignation()
        {
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            smdto.desinationId = DID;
            DataSet ds = smds.FillDesignation(smdto);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlDesignation.DataSource = ds;
                    ddlDesignation.DataTextField = "Designations";
                    ddlDesignation.DataValueField = "DesignationID";
                    ddlDesignation.DataBind();
                }
                else
                {
                    ddlDesignation.DataSource = null;
                    ddlDesignation.DataBind();
                }
            }
            catch
            {
            }
        }
        private void FillDDEmployee()
        {
            DataSet ds = smds.FillDDEmployee(ddlDesignation.SelectedValue);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlAsm.DataSource = ds;
                    ddlAsm.DataTextField = "Name";
                    ddlAsm.DataValueField = "UserID";
                    ddlAsm.DataBind();
                }
                else
                {
                    ddlAsm.DataSource = null;
                    ddlAsm.DataBind();
                }
            }
            catch
            {
            }
        }
        private void FillDDEmployeeuser()
        {
            DataSet ds = smds.FillDDUser(ddlAsm.SelectedValue);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlSSE.DataSource = ds;
                    ddlSSE.DataTextField = "UserName";
                    ddlSSE.DataValueField = "UserID";
                    ddlSSE.DataBind();
                }
                else
                {
                    ddlSSE.DataSource = null;
                    ddlSSE.DataBind();
                }
            }
            catch
            {
            }
        }
        private void FillIteMDiscriptionByDivision()
        {
            smdto.division = ddlProductDivision.SelectedValue.ToString();
            DataSet ds = smds.IteMDiscription(smdto);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlProductDescription.DataSource = ds;
                    ddlProductDescription.DataTextField = "ItemNo";
                    ddlProductDescription.DataValueField = "ItemID";
                    ddlProductDescription.DataBind();
                }
                else
                {
                    ddlProductDescription.DataSource = null;
                    ddlProductDescription.DataBind();
                }
            }
            catch
            {
            }
        }
        private void FillBindstateRegion()
        {
            DataSet ds = new DataSet();
            string uid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            if (DID == "1" || DID == "8" || DID == "13" || DID == "22" || DID == "23" || DID == "12")
            {
                smdto.userid = "";
            }
            else
            {
                smdto.userid = uid;
            }
            smdto.zoneid = ddlRegion.SelectedValue.ToString();
            ds = smds.AllstateRegion(smdto);
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlstate.DataSource = ds.Tables[0];
                ddlstate.DataTextField = "State";
                ddlstate.DataValueField = "Region_Code";
                ddlstate.DataBind();
            }
            else
            {
                ddlstate.DataSource = null;
                ddlstate.DataBind();
            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                ddlDealer.DataSource = ds.Tables[1];
                ddlDealer.DataTextField = "DealerName";
                ddlDealer.DataValueField = "DealerID";
                ddlDealer.DataBind();
            }
            else
            {
                ddlDealer.DataSource = null;
                ddlDealer.DataBind();
            }
        }
        private void FillItemByDealer()
        {
            smdto.dealerid = ddlDealer.SelectedValue.ToString();
            DataSet ds = smds.GetItemByDealer(smdto);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlProductDescription.DataSource = ds;
                    ddlProductDescription.DataTextField = "ItemNo";
                    ddlProductDescription.DataValueField = "ItemID";
                    ddlProductDescription.DataBind();
                }
                else
                {
                    ddlProductDescription.DataSource = null;
                    ddlProductDescription.DataBind();
                }
            }
            catch
            {
            }
        }
        private void Filldistrubutor()
        {
            smdto.DealerCity = ddlLocation.SelectedValue.ToString();
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            string uid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            if (DID == "1" || DID == "8" || DID == "13" || DID == "22" || DID == "23" || DID == "12")
            {
                smdto.userid = "";
            }
            else
            {
                smdto.userid = uid;
            }
            DataSet ds = smds.distrubutor(smdto);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlDealer.DataSource = ds;
                    ddlDealer.DataTextField = "DealerName";
                    ddlDealer.DataValueField = "DealerID";
                    ddlDealer.DataBind();
                }
                else
                {
                    ddlDealer.DataSource = null;
                    ddlDealer.DataBind();
                }
            }
            catch
            {
            }
        }
        protected void btnsearch_Click(object sender, EventArgs e)
        {
         //   MulitView1.ActiveViewIndex = 1;
            lblQuantity.Text = "";
            lbltotalValue.Text = "";

            lbltotalValue.Visible = true;
            lblQuantity.Visible = true;
            lblqty.Visible = true;
            lblval.Visible = true;

            //lblsubquantity.Visible = true;
            //lblsubvalue.Visible = true;
            //lobltotal.Visible = true;
            lbldoctype.Text = ddlDocumnetType.SelectedItem.Text;
            lblFromDate.Text = txtFromDate.Text + " to " + txtToDate.Text;
            if (ddlRegion.SelectedItem.Text == "Select")
            {
                lblregion.Visible = false;
            }
            else
            {
                lblregion.Visible = true;
                lblregion.Text = " Region"; //+ ddlRegion.SelectedItem.Text;
                btnShowRegionDetails.Visible = true;
                if (ddlstate.SelectedItem.Text == "Select")
                {
                    lblState.Visible = false;
                }
                else
                {
                    lblState.Visible = true;
                    lblState.Text = "State";// + ddlstate.SelectedItem.Text;
                    btn_showDetails_State.Visible = true;
                    if (ddlLocation.SelectedItem.Text == "Select")
                    {
                        lbllocation.Visible = false;
                    }
                    else
                    {
                        btn_showDetails_Location.Visible = true;
                        lbllocation.Visible = true;
                        lbllocation.Text = "Location";// + ddlLocation.SelectedItem.Text;
                    }
                }
            }
            if (ddlProductDivision.SelectedItem.Text == "Select")
            {
                lblProductDivision.Visible = false;
            }
            else
            {
                lblProductDivision.Visible = true;
                lblProductDivision.Text = "Division";// + ddlProductDivision.SelectedItem.Text;
                btndetails_division.Visible = true;
            }
            if (ddlDealer.SelectedItem.Text == "Select")
            {
                lblDealer.Visible = true;
                lblDealer.Text = " All Distributors";
                btnShowDetails_Dealers.Visible = true;
            }
            else
            {
                btnShowDetails_Dealers.Visible = true;
                lblDealer.Visible = true;
                lblDealer.Text = "Distributor";// + ddlDealer.SelectedItem.Text;
            }
            if (ddlProductDescription.SelectedItem.Text == "Select")
            {
                lblProductDescription.Visible = false;
            }
            else
            {
                btnShowProductDescription.Visible = true;
                lblProductDescription.Visible = true;
                lblProductDescription.Text = "Product";// + ddlProductDescription.SelectedItem.Text;
            }
            if (ddlDocumnetType.SelectedValue == "1")
            {
                FilterValuesforPO();
            }
            if (ddlDocumnetType.SelectedValue == "2")
            {
                FilterValuesforSO();
            }
            if (ddlDocumnetType.SelectedValue == "3")
            {
                FilterValuesforBilling();
            }
            if (ddlDocumnetType.SelectedValue == "4")
            {
                FilterValuesforGR();
            }
            if (ddlDocumnetType.SelectedValue == "5")
            {
                FilterValuesforInvoice();
            }
        }
        protected void ddlProductDivision_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlProductDescription.Items.Clear();
            if (ddlProductDivision.SelectedValue != "0")
            {
                FillIteMDiscriptionByDivision();
            }
            else
            {
                FillAllDropdown();
            }
        }
        protected void ddlRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlDealer.Items.Clear();
            ddlstate.Items.Clear();
            if (ddlRegion.SelectedValue != "0")
            {
                FillBindstateRegion();
            }
            else
            {
                FillAllDropdown();
            }
        }
        protected void ddlstate_SelectedIndexChanged(object sender, EventArgs e)
        {
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            ddlLocation.Items.Clear();
            if (ddlstate.SelectedIndex != 0)
            {
                if (DID == "1" || DID == "8" || DID == "13" || DID == "22" || DID == "23" || DID == "12")
                {
                    FillCity(ddlstate.SelectedValue.ToString(), "");
                }
                else
                {
                    FillCity(ddlstate.SelectedValue.ToString(), Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
                }
            }
        }
        protected void ddlLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlDesignation.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            FillDDEmployee();
            ddlAsm.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            ddlAsm.Enabled = false;
            FillDDEmployeeuser();
            if (ddlLocation.SelectedIndex != 0)
            {
                Filldistrubutor();
            }
        }
        protected void ddlDealer_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlDesignation.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            FillDDEmployee();
            ddlAsm.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            FillDDEmployeeuser();
            FillItemByDealer();
            ddlAsm.Enabled = false;
        }
        protected void ddlAsm_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlSSE.SelectedIndex = -1;
            ddlSSE.Items.Clear();
            FillDDEmployeeuser();
        }
        protected void ddlDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlAsm.Items.Clear();
            ddlSSE.Items.Clear();
            if (ddlDesignation.SelectedValue == Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"])
            {
                ddlAsm.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                ddlAsm.Enabled = false;
            }
            else
            {
                ddlAsm.Enabled = true;
            }
            FillDDEmployee();
            FillDDEmployeeuser();
        }
        protected void btnclear_Click(object sender, EventArgs e)
        {
            Response.Redirect("summaryreport2.aspx");
        }
        public void cleardata()
        {
            txtFromDate.Text = DateTime.Now.AddDays(-7).ToString("dd MMM yyyy");
            txtToDate.Text = DateTime.Now.ToString("dd MMM yyyy");
            ddlDealer.SelectedIndex = -1;
            ddlLocation.SelectedIndex = -1;
            ddlProductDivision.SelectedIndex = -1;
            ddlRegion.SelectedIndex = -1;
            ddlSSE.SelectedIndex = -1;
            ddlstate.SelectedIndex = -1;
            lblQuantity.Text = "";
            lbltotalValue.Text = "";
            ddlDocumnetType.SelectedIndex = -1;
            ddlAsm.Enabled = false;
            setdata();
        }
        private void FilterValuesforPO()
        {
            int count = 0;
            string str = "";
            string wheretext = "";
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (wheretext != "")
                {
                    wheretext = " and CONVERT(varchar,PurchaseOrder.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }
                else
                {
                    wheretext = " where CONVERT(varchar,PurchaseOrder.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }
            }
            if (ddlProductDivision.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
            }
            if (ddlProductDescription.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
            }
            if (ddlRegion.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                }
            }
            if (ddlstate.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                }
            }
            if (ddlLocation.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                }
            }
            if (ddlDealer.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                }
            }
            if (ddlDesignation.SelectedValue == "5")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " ";
                    }
                    else
                    {
                        wheretext = " ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "14")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "2")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
            {
                if (wheretext != "")
                {
                    wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                }
            }
            else
            {
                count++;
            }
            if (ddlDocumnetType.SelectedValue == "1")
            {
                str =   "select Division.Description as Division,ItemMaster.Description,RegionMaster.RegionName as Region,StateMaster.State," +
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
            }
            if (count == 0)
            {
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
                    lbltotalValue.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    object sumObject1;
                    decimal a1;
                    sumObject1 = table.Compute("Sum(Quantity)", "");
                    lblQuantity.Text = sumObject1.ToString();
                    a1 = Convert.ToDecimal(sumObject1);
                    lblQuantity.Text = a1.ToString("#,##0.##");
                    lbltotalValue.Text = a.ToString("#,##0.##");
                }
            }
        }
        private void FilterValuesforSO()
        {
            int count = 0;
            string str = "";
            string wheretext = "";
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (wheretext != "")
                {
                    wheretext = " and CONVERT(varchar,SalesOrderItems.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }
                else
                {
                    wheretext = " where CONVERT(varchar,SalesOrderItems.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }
            }
            if (ddlProductDivision.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
            }
            if (ddlProductDescription.SelectedIndex > 0)
            {

                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
            }
            if (ddlRegion.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                }
            }
            if (ddlstate.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                }
            }
            if (ddlLocation.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                }
            }
            if (ddlDealer.SelectedIndex > 0)
            {
               if (wheretext != "")
                {
                    wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                }
            }
            if (ddlDesignation.SelectedValue == "5")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                   if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                   if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " ";
                    }
                    else
                    {
                        wheretext = " ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "14")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "2")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
            {
                if (wheretext != "")
                {
                    wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                }
            }
            else
            {
                count++;
            }
            if (ddlDocumnetType.SelectedValue == "2")
            {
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
            }
            if (count == 0)
            {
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
                    lbltotalValue.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    lbltotalValue.Text = a.ToString("#,##0.##");
                    object sumObject1;
                    decimal a1;
                    sumObject1 = table.Compute("Sum(Quantity)", "");
                    lblQuantity.Text = sumObject.ToString();
                    a1 = Convert.ToDecimal(sumObject1);
                    lblQuantity.Text = a1.ToString("#,##0.##");
                    lblQuantity.Text = a1.ToString("#,##0.##");
                    lbltotalValue.Text = a.ToString("#,##0.##");
                }
            }
        }
        private void FilterValuesforBilling()
        {
            int count = 0;
            string str = "";
            string wheretext = "";
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (wheretext != "")
                {
                    wheretext = " and CONVERT(varchar,SalesOrderBills.WhenCreated,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }
                else
                {
                    wheretext = " where CONVERT(varchar,SalesOrderBills.WhenCreated,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }
            }
            if (ddlProductDivision.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
            }
            if (ddlProductDescription.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
            }
            if (ddlRegion.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                }
            }
            if (ddlstate.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                }
            }
            if (ddlLocation.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                }
            }
            if (ddlDealer.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                }
            }
            if (ddlDesignation.SelectedValue == "5")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " ";
                    }
                    else
                    {
                        wheretext = " ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "14")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "2")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
            {
                if (wheretext != "")
                {
                    wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                }
            }
            else
            {
                count++;
            }
            if (ddlDocumnetType.SelectedValue == "3")
            {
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
            }
            if (count == 0)
            {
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
                    lbltotalValue.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    lbltotalValue.Text = a.ToString("#,##0.##");
                    object sumObject1;
                    decimal a1;
                    sumObject1 = table.Compute("Sum(Quantity)", "");
                    lblQuantity.Text = sumObject.ToString();
                    a1 = Convert.ToDecimal(sumObject1);
                    lblQuantity.Text = a1.ToString("#,##0.##");
                    lblQuantity.Text = a1.ToString("#,##0.##");
                    lbltotalValue.Text = a.ToString("#,##0.##");
                }
            }
        }
        private void FilterValuesforGR()
        {
            int count = 0;
            string str = "";
            string wheretext = "";
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (wheretext != "")
                {
                    wheretext = " and CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }
                else
                {
                    wheretext = " where CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }
            }
            if (ddlProductDivision.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
            }
            if (ddlProductDescription.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
            }
            if (ddlRegion.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                }
            }
            if (ddlstate.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                }
            }
            if (ddlLocation.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                }
            }
            if (ddlDealer.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                }
            }
            if (ddlDesignation.SelectedValue == "5")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " ";
                    }
                    else
                    {
                        wheretext = " ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "14")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "2")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
            {
                if (wheretext != "")
                {
                    wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                }
            }
            else
            {
                count++;
            }
            if (ddlDocumnetType.SelectedValue == "4")
            {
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
            }
            if (count == 0)
            {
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
                    lbltotalValue.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    lbltotalValue.Text = a.ToString("#,##0.##");
                    object sumObject1;
                    decimal a1;
                    sumObject1 = table.Compute("Sum(Quantity)", "");
                    lblQuantity.Text = sumObject.ToString();
                    a1 = Convert.ToDecimal(sumObject1);
                    lblQuantity.Text = a1.ToString("#,##0.##");
                    lblQuantity.Text = a1.ToString("#,##0.##");
                    lbltotalValue.Text = a.ToString("#,##0.##");
                }
            }
        }
        private void FilterValuesforInvoice()
        {
            int count = 0;
            string str = "";
            string wheretext = "";
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (wheretext != "")
                {
                    wheretext = " and CONVERT(varchar,idhr.InvoiceDate,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }
                else
                {
                    wheretext = " where CONVERT(varchar,idhr.InvoiceDate,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                }
            }
            if (ddlProductDivision.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                }
            }
            if (ddlProductDescription.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                }
            }
            if (ddlRegion.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                }
            }
            if (ddlstate.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                }
            }
            if (ddlLocation.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                }
            }
            if (ddlDealer.SelectedIndex > 0)
            {
                if (wheretext != "")
                {
                    wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                }
            }
            if (ddlDesignation.SelectedValue == "5")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " ";
                    }
                    else
                    {
                        wheretext = " ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "14")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "2")
            {
                if (ddlSSE.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                    }
                }
                else
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                    }
                }
            }
            else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
            {
                if (wheretext != "")
                {
                    wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                }
                else
                {
                    wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                }
            }
            else
            {
                count++;
            }
            if (ddlDocumnetType.SelectedValue == "5")
            {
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
            }
            if (count == 0)
            {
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
                    lbltotalValue.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    lbltotalValue.Text = a.ToString("#,##0.##");
                    object sumObject1;
                    decimal a1;
                    sumObject1 = table.Compute("Sum(Quantity)", "");
                    lblQuantity.Text = sumObject.ToString();
                    a1 = Convert.ToDecimal(sumObject1);
                    lblQuantity.Text = a1.ToString("#,##0.##");
                    lblQuantity.Text = a1.ToString("#,##0.##");
                    lbltotalValue.Text = a.ToString("#,##0.##");
                }
            }
        }
        protected void gvsummaryreport_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
            }
        }
        protected void ddlDocumnetType_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFromDate.Text = DateTime.Now.AddDays(-7).ToString("dd MMM yyyy");
            txtToDate.Text = DateTime.Now.ToString("dd MMM yyyy");
            setdata();
            ddlLocation.Items.Clear();
        }
        protected void btnBack_Click(object sender, EventArgs e)
        {
           // MulitView1.ActiveViewIndex = 0;
        }
        protected void btnback_Click1(object sender, EventArgs e)
        {
          //  MulitView1.ActiveViewIndex = 1;
        }
        protected void btndetails_division_Click(object sender, EventArgs e)
        {
            if (ddlDocumnetType.SelectedValue == "1")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,PurchaseOrder.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,PurchaseOrder.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "1")
                {
                    str = " select Division.Description as Division,  sum(Qty) as Quantity," +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "2")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,SalesOrderItems.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,SalesOrderItems.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "2")
                {
                    str = " select Division.Description as Division,  " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "3")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,SalesOrderBills.WhenCreated,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,SalesOrderBills.WhenCreated,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "3")
                {
                    str = " select Division.Description as Division, " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "4")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "4")
                {
                    str = " select Division.Description as Division,sum(GoodsReceiptItem.ReceiptQty) as Quantity, " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "5")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,idhr.InvoiceDate,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,idhr.InvoiceDate,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "5")
                {
                    str = " select  Division.Description as Division,sum(idm.InvoiceQty) as [Quantity] ,sum(idhr.InvoiceAmount) as [Value]  " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
        }
        protected void btnShowProductDescription_Click(object sender, EventArgs e)
        {
            if (ddlDocumnetType.SelectedValue == "1")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,PurchaseOrder.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,PurchaseOrder.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "1")
                {
                    str = " select ItemMaster.Description,sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "2")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")

                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,SalesOrderItems.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,SalesOrderItems.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }

                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {

                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {

                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "2")
                {
                    str = " select ItemMaster.Description,sum(SalesOrderItems.Quantity) as Quantity,sum(SubTotal) as Value  from SalesOrderItems  " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "3")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,SalesOrderBills.WhenCreated,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,SalesOrderBills.WhenCreated,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "3")
                {
                    str = " select ItemMaster.Description,sum(convert(decimal,SalesOrderBillItems.BilledQty)) as Quantity,  " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "4")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "4")
                {
                    str = " select itemmaster.Description,sum(GoodsReceiptItem.ReceiptQty) as Quantity, " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "5")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,idhr.InvoiceDate,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,idhr.InvoiceDate,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "5")
                {
                    str = " select  ItemMaster.Description,sum(idm.InvoiceQty) as [Quantity] ,sum(idhr.InvoiceAmount) as [Value]  " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
        }
        protected void btnShowRegionDetails_Click(object sender, EventArgs e)
        {
            if (ddlDocumnetType.SelectedValue == "1")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,PurchaseOrder.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,PurchaseOrder.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "1")
                {
                    str = " select RegionMaster.RegionName as Region," +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "2")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,SalesOrderItems.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,SalesOrderItems.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = "  ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "2")
                {
                    str = " select RegionMaster.RegionName as Region, sum(SalesOrderItems.Quantity) as Quantity,sum(SubTotal) as Value  from SalesOrderItems  " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "3")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,SalesOrderBills.WhenCreated,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,SalesOrderBills.WhenCreated,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "3")
                {
                    str = " select RegionName as Region,sum(convert(decimal,SalesOrderBillItems.BilledQty)) as Quantity,  " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "4")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "4")
                {
                    str = " select RegionMaster.RegionName as [Region],sum(GoodsReceiptItem.ReceiptQty) as Quantity, " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "5")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,idhr.InvoiceDate,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,idhr.InvoiceDate,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "5")
                {
                    str = " select  RegionMaster.RegionName as Region,sum(idm.InvoiceQty) as [Quantity] ,sum(idhr.InvoiceAmount) as [Value]  " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
        }
        protected void btn_showDetails_State_Click(object sender, EventArgs e)
        {
            if (ddlDocumnetType.SelectedValue == "1")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,PurchaseOrder.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,PurchaseOrder.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "1")
                {
                    str = " select StateMaster.State, sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "2")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,SalesOrderItems.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,SalesOrderItems.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "2")
                {
                    str = "  select StateMaster.State,  sum(SalesOrderItems.Quantity) as Quantity," +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "3")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,SalesOrderBills.WhenCreated,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,SalesOrderBills.WhenCreated,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "3")
                {
                    str = "  select StateMaster.State, sum(convert(decimal,SalesOrderBillItems.BilledQty)) as Quantity,  " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "4")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "4")
                {
                    str = "  select StateMaster.State,sum(GoodsReceiptItem.ReceiptQty) as Quantity, " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "5")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,idhr.InvoiceDate,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,idhr.InvoiceDate,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "5")
                {
                    str = " select  StateMaster.State,sum(idm.InvoiceQty) as [Quantity] ,sum(idhr.InvoiceAmount) as [Value]  " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
        }
        protected void btn_showDetails_Location_Click(object sender, EventArgs e)
        {
            if (ddlDocumnetType.SelectedValue == "1")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,PurchaseOrder.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,PurchaseOrder.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "1")
                {
                    str = "  select CityMaster.Name as Location, sum(Qty) as Quantity,sum(POItemPriceDLT.SubtotalQty) as Value  from PurchaseOrderItem  " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "2")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,SalesOrderItems.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,SalesOrderItems.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "2")
                {
                    str = "   select (CityMaster.Name) as [Location] ,  sum(SalesOrderItems.Quantity) as Quantity," +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "3")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,SalesOrderBills.WhenCreated,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,SalesOrderBills.WhenCreated,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "3")
                {
                    str = "  select (CityMaster.Name) as [Location],sum(convert(decimal,SalesOrderBillItems.BilledQty)) as Quantity,  " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "4")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "4")
                {
                    str = "    select CityMaster.Name as Location,sum(GoodsReceiptItem.ReceiptQty) as Quantity, " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
            else if (ddlDocumnetType.SelectedValue == "5")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")
                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,idhr.InvoiceDate,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,idhr.InvoiceDate,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "5")
                {
                    str = "  select  CityMaster.Name as Location,sum(idm.InvoiceQty) as [Quantity] ,sum(idhr.InvoiceAmount) as [Value]  " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
        }
        protected void btnShowDetails_Dealers_Click(object sender, EventArgs e)
        {
            if (ddlDocumnetType.SelectedValue == "1")
            {
                int count = 0;
                string str = "";
                string wheretext = "";

                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")

                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,PurchaseOrder.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,PurchaseOrder.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }

                }

                if (ddlProductDivision.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {

                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {

                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }

                if (ddlProductDescription.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }

                if (ddlRegion.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }

                if (ddlstate.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }

                if (ddlLocation.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }

                if (ddlDealer.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }

                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }


                    }
                    else
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }



                    }
                }


                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }


                    }
                    else
                    {

                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }

                    }
                }

                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }




                    }
                    else
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }

                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }


                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }


                    }
                    else
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }

                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }


                    }
                }

                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {


                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }

                    else
                    {
                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }



                }
                else
                {
                    count++;
                }



                if (ddlDocumnetType.SelectedValue == "1")
                {
                    str = " select DealerName as [Dealer Name],  " +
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
                }
                if (count == 0)
                {

                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        //
                        String HTML = "<table><tr></tr></table>"; 
                        //gvsummarydetails.DataSource = ds;
                        //gvsummarydetails.DataBind();

                    }
                }
            }

            else if (ddlDocumnetType.SelectedValue == "2")
            {
                int count = 0;
                string str = "";
                string wheretext = "";




                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")

                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,SalesOrderItems.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,SalesOrderItems.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }

                }

                if (ddlProductDivision.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {

                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {

                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }

                if (ddlProductDescription.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }

                if (ddlRegion.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }

                if (ddlstate.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }

                if (ddlLocation.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }

                if (ddlDealer.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }

                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }


                    }
                    else
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }



                    }
                }

                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }


                    }
                    else
                    {

                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }

                    }
                }

                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }




                    }
                    else
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }

                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }


                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }


                    }
                    else
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }

                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }


                    }
                }

                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {


                    if (wheretext != "")
                    {

                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }

                    else
                    {

                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }



                }
                else
                {
                    count++;
                }



                if (ddlDocumnetType.SelectedValue == "2")
                {
                    str = "  select DealerMaster.DealerName as [Dealer Name],  " +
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
                }
                if (count == 0)
                {

                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();


                    }




                }
            }

            else if (ddlDocumnetType.SelectedValue == "3")
            {
                int count = 0;
                string str = "";
                string wheretext = "";




                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")

                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,SalesOrderBills.WhenCreated,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,SalesOrderBills.WhenCreated,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }

                }

                if (ddlProductDivision.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {

                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {

                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }

                if (ddlProductDescription.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }

                if (ddlRegion.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }

                if (ddlstate.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }

                if (ddlLocation.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }

                if (ddlDealer.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }

                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }


                    }
                    else
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }



                    }
                }

                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }


                    }
                    else
                    {

                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }

                    }
                }

                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }




                    }
                    else
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }

                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }


                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }


                    }
                    else
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }

                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }


                    }
                }

                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {


                    if (wheretext != "")
                    {

                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }

                    else
                    {

                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }



                }
                else
                {
                    count++;
                }



                if (ddlDocumnetType.SelectedValue == "3")
                {
                    str = "  select  DealerMaster.DealerName,  " +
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
                }
                if (count == 0)
                {

                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();

                    }

                }
            }

            else if (ddlDocumnetType.SelectedValue == "4")
            {

                int count = 0;
                string str = "";
                string wheretext = "";




                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")

                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }

                }

                if (ddlProductDivision.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {

                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {

                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }

                if (ddlProductDescription.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }

                if (ddlRegion.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }

                if (ddlstate.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }

                if (ddlLocation.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }

                if (ddlDealer.SelectedIndex > 0)
                {

                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }

                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }


                    }
                    else
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }



                    }
                }


                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }


                    }
                    else
                    {

                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }

                    }
                }

                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }




                    }
                    else
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }

                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }


                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }


                    }
                    else
                    {

                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }

                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }


                    }
                }

                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {


                    if (wheretext != "")
                    {

                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }

                    else
                    {

                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }



                }
                else
                {
                    count++;
                }



                if (ddlDocumnetType.SelectedValue == "4")
                {
                    str = "   select DealerMaster.DealerName, " +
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
                }
                if (count == 0)
                {

                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();

                    }


                }
            }

            else if (ddlDocumnetType.SelectedValue == "5")
            {
                int count = 0;
                string str = "";
                string wheretext = "";
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                    string ProperFromDate = FromDate.ToString();//"yyyyMMdd")

                    DateTime ToDate = DateTime.Parse(txtToDate.Text);
                    string ProperToDate = ToDate.ToString();
                    if (wheretext != "")
                    {
                        wheretext = " and CONVERT(varchar,idhr.InvoiceDate,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                    else
                    {
                        wheretext = " where CONVERT(varchar,idhr.InvoiceDate,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "' ";
                    }
                }
                if (ddlProductDivision.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.Divisionid='" + ddlProductDivision.SelectedValue + "' ";
                    }
                }
                if (ddlProductDescription.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where ItemMaster.itemid='" + ddlProductDescription.SelectedValue + "' ";
                    }
                }
                if (ddlRegion.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where RegionMaster.RegionID='" + ddlRegion.SelectedValue + "' ";
                    }
                }
                if (ddlstate.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where StateMaster.Region_Code='" + ddlstate.SelectedValue + "' ";
                    }
                }
                if (ddlLocation.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where CityMaster.CityCode='" + ddlLocation.SelectedValue + "' ";
                    }
                }
                if (ddlDealer.SelectedIndex > 0)
                {
                    if (wheretext != "")
                    {
                        wheretext += " and DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                    else
                    {
                        wheretext = " where DealerMaster.DealerID='" + ddlDealer.SelectedValue + "' ";
                    }
                }
                if (ddlDesignation.SelectedValue == "5")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " Where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "1" || ddlDesignation.SelectedValue == "8" || ddlDesignation.SelectedValue == "13" || ddlDesignation.SelectedValue == "22" || ddlDesignation.SelectedValue == "23" || ddlDesignation.SelectedValue == "12")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.RSM='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " ";
                        }
                        else
                        {
                            wheretext = " ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "14")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "2")
                {
                    if (ddlSSE.SelectedIndex > 0)
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.SE_OR_SSE='" + ddlSSE.SelectedValue + "' ";
                        }
                    }
                    else
                    {
                        if (wheretext != "")
                        {
                            wheretext += " and DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                        else
                        {
                            wheretext = " where DealerMaster.asm='" + ddlAsm.SelectedValue + "' ";
                        }
                    }
                }
                else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                {
                    if (wheretext != "")
                    {

                        wheretext += " and DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                    else
                    {

                        wheretext = " Where DealerMaster.SE_OR_SSE ='" + ddlAsm.SelectedValue + "' ";
                    }
                }
                else
                {
                    count++;
                }
                if (ddlDocumnetType.SelectedValue == "5")
                {
                    str = "  select   DealerMaster.DealerName as [Dealer Name], " +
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
                }
                if (count == 0)
                {
                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvsummarydetails.DataSource = ds;
                        gvsummarydetails.DataBind();
                    }
                }
            }
        }

      
    }
}