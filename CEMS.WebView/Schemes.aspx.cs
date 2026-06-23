using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using CEMS.DataAccess;
using System.Web.UI.HtmlControls;

namespace CEMS.WebView


{
    public partial class Schemes : System.Web.UI.Page
    {
        string DiscountID;
        SchemesDataAccess schemesDataAccess = new SchemesDataAccess();
        SchemesDTO schemesDTO = new SchemesDTO();
        DataTable dt = new DataTable();
        DataRow dr;
        DataTable dtPart = new DataTable();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                Session.Remove("SchemeStateTempGrid");
                Session.Remove("SchemeTempGrid");
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Schemes";
                Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                btnAddDetails.Visible = false;
                FillDropDown();
                dropdownstateName();
                FillGrid();
                ddlDiscountBy.SelectedValue = "1";
                ddlDiscountBy.Enabled = false;
                AutoCompleteExtenderDescription.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                var DiscountID = Convert.ToInt32(Request.QueryString["id"]);

                if (DiscountID > 0)
                {
                    SetMFPLDiscountMatrixData(DiscountID);

                }
                if (Request.QueryString["id"] != null && Request.QueryString["CommandType"] == "View")
                {
                    btnSubmit.Visible = false;
                    txtStartdate.Enabled = false;
                    txtEndDate.Enabled = false;
                }

            }
        }

        private void dropdownstateName()
        {
            DataSet ds = schemesDataAccess.dropdownstateName();
            if (Common.IsValidDataSet(ds))
            {
                ddlStateName.DataSource = ds;
                ddlStateName.DataTextField = "State";
                ddlStateName.DataValueField = "Region_Code";
                ddlStateName.DataBind();
            }
            else
            {
                ddlStateName.DataSource = null;
                ddlStateName.DataBind();
            }

        }

        private void SetMFPLDiscountMatrixData(int id)
        {
            DataSet ds = new DataSet();
            schemesDTO.DiscountID = id.ToString();
            ds = schemesDataAccess.GetMFPLDiscountMatrixDetailsByID(schemesDTO);





            txtDiscountName.Enabled = false;
            ddlDiscountCategory.Enabled = false;
            ddlDiscountType.Enabled = false;
            txtDiscountValue.Enabled = false;
            ddlSchemestype.Enabled = false;
            txtProductCode.Enabled = false;
            txtProductDescription.Enabled = false;
            ddlAssignTo.Enabled = false;
            ddlSegment1.Enabled = false;
            ddlSegment2.Enabled = false;
            ddlCPCGroup.Enabled = false;
            ddlCustomerName.Enabled = false;
            ddlDealersCustomer.Enabled = false;
            ddlStateName.Enabled = false;
            txtSchemeDiscription.Enabled = false;
            txtDiscountName.Text = ds.Tables[0].Rows[0]["DiscountName"].ToString();
            ddlDiscountCategory.SelectedValue = ds.Tables[0].Rows[0]["DiscountCategory"].ToString();
            ddlDiscountType.SelectedValue = ds.Tables[0].Rows[0]["DiscountType"].ToString();
            txtDiscountValue.Text = ds.Tables[0].Rows[0]["DiscountValue"].ToString();

            string Date = System.DateTime.Now.ToString();
            DateTime Dt = DateTime.Parse(Date);
            string ProperDate = Dt.ToString("dd MMM yyyy");

            txtStartdate.Text = ds.Tables[0].Rows[0]["Startdate"].ToString();
            txtEndDate.Text = ds.Tables[0].Rows[0]["EndDate"].ToString();

            //if(Convert.ToDateTime(ProperDate) <= Convert.ToDateTime( txtEndDate.Text) && Convert.ToDateTime(ProperDate) >= Convert.ToDateTime(txtStartdate.Text))
            if (Convert.ToDateTime(ProperDate) < Convert.ToDateTime(txtStartdate.Text))
            {
                txtStartdate.Enabled = true;
                txtEndDate.Enabled = true;
                btnSubmit.Visible = true;
            }
            else
            {
                txtStartdate.Enabled = false;
                txtEndDate.Enabled = false;
                btnSubmit.Visible = false;
            }


            //if (Convert.ToDateTime(ProperDate) < Convert.ToDateTime(txtEndDate.Text))
            //{
            //    txtStartdate.Enabled = false;
            //    txtEndDate.Enabled = false;
            //}
            




            ddlSchemestype.SelectedValue = ds.Tables[0].Rows[0]["ClaimGeneration"].ToString();
            txtSchemeDiscription.Text = ds.Tables[0].Rows[0]["Schemedescription"].ToString();

            if (ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0)
            {
                grvproduct.DataSource = ds.Tables[1];
                grvproduct.DataBind();
            }
            else
            {
                grvproduct.DataSource = null;
                grvproduct.DataBind();
            }
            if (ds.Tables[2] != null && ds.Tables[2].Rows.Count > 0)
            {
                grvschemeproduct.DataSource = ds.Tables[2];
                grvschemeproduct.DataBind();
            }
            else
            {
                grvschemeproduct.DataSource = null;
                grvschemeproduct.DataBind();
            }

            if (ds.Tables[3] != null && ds.Tables[3].Rows.Count > 0)
            {
                CtrlSchemeGrid.Bind(ds.Tables[3]);
            }
            else
            {


            }

            if (ds.Tables[4] != null && ds.Tables[4].Rows.Count > 0)
            {
                CtrlStateSchemeGrid.Bind1(ds.Tables[4]);
            }
            else
            {


            }

            btnSubmit.Text = "Update";
        }



        private void FillData(int id1)
        {
            DataSet ds = schemesDataAccess.MFPLDiscountMatrixDetails(id1);
            if (Common.IsValidDataSet(ds))
            {
                gvDiscount.DataSource = ds;
                gvDiscount.DataBind();
                //gvBasicSalesPrice.UseAccessibleHeader = true;
                //gvBasicSalesPrice.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvDiscount.DataSource = null;
                gvDiscount.DataBind();
            }
        }


        private void FillGrid()
        {
            DataSet ds1 = new DataSet();
            try
            {
                ds1 = schemesDataAccess.GetDiscountMatrixDetails();
                if (Common.IsValidDataSet(ds1))
                {
                    gvDiscount.DataSource = ds1;
                    gvDiscount.DataBind();
                    gvDiscount.UseAccessibleHeader = true;
                    gvDiscount.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void ClearData()
        {
            //ddlDiscountBy.SelectedIndex = -1;
            ddlDiscountCategory.SelectedIndex = -1;
            txtProductCode.Text = "";
            txtProductDescription.Text = "";
            txtDiscountName.Text = "";
            ddlDiscountType.SelectedIndex = -1;
            txtDiscountValue.Text = "";
            ddlAssignTo.SelectedIndex = -1;
            ddlCustomerName.SelectedIndex = -1;
            ddlSegment1.SelectedIndex = -1;
            ddlSegment2.SelectedIndex = -1;
            ddlCPCGroup.SelectedIndex = -1;
            txtClaimGeneration.Text = "";
            txtStartdate.Text = "";
            txtEndDate.Text = "";
            ddlSchemeType2.SelectedIndex = -1;
            txtSchemevalue2.Text = "";
            //ddlDealersCustomer.SelectedIndex = -1;
        }

        private void FillDropDown()
        {
            DataSet ds1 = new DataSet();
            ds1 = schemesDataAccess.FillDropdown();


            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlDiscountBy.DataSource = ds1.Tables[0];
                ddlDiscountBy.DataTextField = "DiscountBy";
                ddlDiscountBy.DataValueField = "ID";
                ddlDiscountBy.DataBind();

            }
            if (ds1.Tables[1].Rows.Count > 0)
            {
                ddlDiscountCategory.DataSource = ds1.Tables[1];
                ddlDiscountCategory.DataTextField = "DiscountCategory";
                ddlDiscountCategory.DataValueField = "DiscountCategoryID";
                ddlDiscountCategory.DataBind();
            }

            if (ds1.Tables[2].Rows.Count > 0)
            {
                ddlDiscountType.DataSource = ds1.Tables[2];
                ddlDiscountType.DataTextField = "DiscountType";
                ddlDiscountType.DataValueField = "DiscountTypeID";
                ddlDiscountType.DataBind();
            }
            if (ds1.Tables[11].Rows.Count > 0)
            {
                ddlSchemeDiscountType.DataSource = ds1.Tables[11];
                ddlSchemeDiscountType.DataTextField = "DiscountType";
                ddlSchemeDiscountType.DataValueField = "DiscountTypeID";
                ddlSchemeDiscountType.DataBind();
                //------------
                ddlSchemeType2.DataSource = ds1.Tables[11];
                ddlSchemeType2.DataTextField = "DiscountType";
                ddlSchemeType2.DataValueField = "DiscountTypeID";
                ddlSchemeType2.DataBind();

            }

            if (ds1.Tables[3].Rows.Count > 0)
            {
                ddlAssignTo.DataSource = ds1.Tables[3];
                ddlAssignTo.DataTextField = "AssignTo";
                ddlAssignTo.DataValueField = "AssignToID";
                ddlAssignTo.DataBind();
            }

            if (ds1.Tables[4].Rows.Count > 0)
            {
                ddlSegment1.DataSource = ds1.Tables[4];
                ddlSegment1.DataTextField = "Segment";
                ddlSegment1.DataValueField = "ID";
                ddlSegment1.DataBind();
            }

            if (ds1.Tables[5].Rows.Count > 0)
            {
                ddlSegment2.DataSource = ds1.Tables[5];
                ddlSegment2.DataTextField = "Segment";
                ddlSegment2.DataValueField = "ID";
                ddlSegment2.DataBind();
            }

            if (ds1.Tables[6].Rows.Count > 0)
            {
                ddlCPCGroup.DataSource = ds1.Tables[6];
                ddlCPCGroup.DataTextField = "GroupName";
                ddlCPCGroup.DataValueField = "ID";
                ddlCPCGroup.DataBind();
            }

            if (ds1.Tables[8].Rows.Count > 0)
            {
                ddlCustomerName.DataSource = ds1.Tables[8];
                ddlCustomerName.DataTextField = "DealerName";
                ddlCustomerName.DataValueField = "DealerID";
                ddlCustomerName.DataBind();
            }

            if (ds1.Tables[10].Rows.Count > 0)
            {
                ddlDealersCustomer.DataSource = ds1.Tables[10];
                ddlDealersCustomer.DataTextField = "CustomerName";
                ddlDealersCustomer.DataValueField = "CustomerID";
                ddlDealersCustomer.DataBind();
            }

        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetItems(string prefixText, int count)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            dsDetails = DBConnection.ExecuteDataSetSPDB("MFPL_GetProductDescriptionForMFPL", parameter);

            if (dsDetails.Tables[0].Rows.Count > 0)
            {
                //Session["hfItemID"] = dsDetails.Tables[0].Rows[0]["hfItemID"].ToString();

            }
            List<string> ItemCodes = new List<string>();
            string items;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                items = row["ModelNo"].ToString();

                ItemCodes.Add(items);
            }

            return ItemCodes;
        }

        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        //{

        //    //DataSet dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "Proc_CEMSRevamp_GetCustomersForSO");
        //    DataSet dsDetails = new DataSet();
        //    SqlParameter[] parameter = new SqlParameter[3];

        //    parameter[0] = new SqlParameter("@prefixText", prefixText);
        //    parameter[1] = new SqlParameter("@selectDetails", null);
        //    parameter[2] = new SqlParameter("@DealerID", contextKey);
        //    dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);

        //    List<string> customers = new List<string>();

        //    string CName;
        //    String Cid;
        //    string Html = "";

        //    foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {
        //        CName = row["CustomerName"].ToString();
        //        Cid = row["CustomerId"].ToString();

        //        string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());
        //        //CName = row["CustomerName"].ToString();
        //        customers.Add(item);
        //    }

        //    return customers;
        //}

        //protected void txtCustName_TextChanged(object sender, EventArgs e)
        //{
        //    resetCustomerDetails();
        //    DataSet dsDetails = new DataSet();
        //    string CustId = hfCustomerId.Value;
        //    string contextKey = Session["DealerID"].ToString();
        //    SqlParameter[] parameter = new SqlParameter[3];
        //    parameter[0] = new SqlParameter("@prefixText", null);
        //    parameter[1] = new SqlParameter("@selectDetails", CustId);
        //    parameter[2] = new SqlParameter("@DealerID", contextKey);
        //    dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);


        //    DataTable dt = dsDetails.Tables[0];
        //    if (dt.Rows.Count > 0)
        //    {

        //        txtCustName.Text = dt.Rows[0]["CustomerName"].ToString();

        //        Session["CustomerID"] = dt.Rows[0]["CustomerID"].ToString();



        //    }

        //    else
        //    {

        //        Session.Remove("CustomerID");

        //    }


        //}

        //private void resetCustomerDetails()
        //{
        //    Session.Remove("CustomerID");
        //}

        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {

            DataSet dsDetails = AutoComplete.FetchAutoComplete(null, txtProductCode.Text.Replace("'", "''"), "MFPL_GetProductDescriptionForMFPL");
            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0)
            {
                String ItemID = dt.Rows[0]["ModelID"].ToString();
                Session["ItemID"] = ItemID;
                txtProductDescription.Text = dt.Rows[0]["ProductDescription"].ToString();
            }

        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {
            //  int DealerStateId = Convert.ToInt32();
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);
            if (contextKey == "6")
            {
                parameter[2] = new SqlParameter("@DealerState", contextKey);
            }
            else
            {
                parameter[2] = new SqlParameter("@DealerState", "99");
            }
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
            List<string> Desc = new List<string>();
            string des;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();
                Desc.Add(des);
            }

            return Desc;

        }

        protected void txtProductDescription_TextChanged(object sender, EventArgs e)
        {
            ItemPriceDTO itemPriceDTO = new ItemPriceDTO();
            DataSet ds = new DataSet();
            string contextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString();
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@Product", txtProductDescription.Text.Replace("'", "''"));

            if (contextKey == "6")
            {
                parameter[2] = new SqlParameter("@DealerState", contextKey);
            }
            else
            {
                parameter[2] = new SqlParameter("@DealerState", "99");
            }
            //  parameter[2] = new SqlParameter("@DealerState", Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString());
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0 && dt.Rows.Count <= 1)
            {
                Session["ItemId"] = dt.Rows[0]["ItemId"].ToString();

            }

        }

        protected void ddlDiscountCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlDiscountCategory.SelectedValue.ToString() == "1")
            {
                txtClaimGeneration.Text = "No";
                txtClaimGeneration.Enabled = false;
                ddlAssignTo.Enabled = false;

                ddlSegment2.Enabled = false;
                ddlSegment1.Enabled = false;
                ddlCPCGroup.Enabled = false;
                ddlDealersCustomer.SelectedIndex = -1;

                //     lblValAssignto.Visible = false;
                //     ddlAssignTo.Visible = true;


            }

            if (ddlDiscountCategory.SelectedValue.ToString() == "2")
            {
                //   lblValAssignto.Visible = true;
                txtClaimGeneration.Text = "Yes";
                txtClaimGeneration.Enabled = false;
                ddlAssignTo.Enabled = true;
            }
        }

        protected void ddlDiscountBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (ddlDiscountBy.SelectedValue.ToString() == "2")
            {
                ddlDiscountCategory.Text = "2";
                ddlDiscountCategory.Enabled = false;
                if (ddlDiscountCategory.SelectedValue.ToString() == "2")
                {
                    txtClaimGeneration.Text = "Yes";
                    txtClaimGeneration.Enabled = false;

                }

            }

            //  String sqlQuery = "select SM.StateId,StateName From StateMast SM,CityMast CM where CM.StateId=SM.StateId AND CM.CItyId='" + Convert.ToInt16(DdlCity.SelectedValue.ToString()) + "'";

            // ddlDiscountCategory.DataSource = cls.Select(sqlQuery);
            // ddlDiscountCategory.DataTextField = "DiscountCategory";
            // ddlDiscountCategory.DataValueField = "DiscountCategoryID";
        }

        protected void ddlAssignTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlAssignTo.SelectedItem.Text == "Select")
            {
                ddlCustomerName.SelectedIndex = -1;
                ddlDealersCustomer.SelectedIndex = -1;
                ddlCustomerName.Enabled = false;
                ddlDealersCustomer.Enabled = false;
                ddlSegment1.SelectedIndex = -1;
                ddlSegment2.SelectedIndex = -1;
                ddlSegment1.Enabled = false;
                ddlSegment2.Enabled = false;
                btnAddDetails.Visible = false;
            }
            if (ddlAssignTo.SelectedItem.Text == "Segment1")
            {
                ddlCustomerName.Enabled = false;
                ddlSegment2.Enabled = false;
                ddlCPCGroup.Enabled = false;
                ddlSegment1.Enabled = true;
                ddlDealersCustomer.Enabled = false;
                ddlStateName.Enabled = false;
                ddlCustomerName.SelectedIndex = -1;
                ddlStateName.Enabled = false;
                ddlDealersCustomer.SelectedIndex = -1;
                btnAddDetails.Visible = false;
            }

            if (ddlAssignTo.SelectedItem.Text == "Segment2")
            {
                ddlCustomerName.Enabled = false;
                //ddlSegment1.Enabled = false;
                ddlCPCGroup.Enabled = false;
                ddlSegment2.Enabled = true;
                ddlStateName.Enabled = false;
                ddlDealersCustomer.Enabled = false;
                ddlCustomerName.SelectedIndex = -1;
                ddlDealersCustomer.SelectedIndex = -1;
                btnAddDetails.Visible = false;
            }

            if (ddlAssignTo.SelectedItem.Text == "Customer")
            {
                ddlSegment2.Enabled = false;
                ddlSegment1.Enabled = false;
                ddlCPCGroup.Enabled = false;
                ddlCustomerName.Enabled = true;
                ddlDealersCustomer.Enabled = true;
                btnAddDetails.Visible = false;
            }

            if (ddlAssignTo.SelectedItem.Text == "CPCGroup")
            {
                ddlSegment2.Enabled = false;
                ddlSegment1.Enabled = false;
                ddlCustomerName.Enabled = false;
                ddlDealersCustomer.Enabled = false;
                ddlCPCGroup.Enabled = true;
                ddlStateName.Enabled = false;
                ddlDealersCustomer.Enabled = false;
                ddlCustomerName.SelectedIndex = -1;
                ddlDealersCustomer.SelectedIndex = -1;
                btnAddDetails.Visible = false;
            }
            if (ddlAssignTo.SelectedItem.Text == "ALL")
            {
                ddlSegment2.Enabled = false;
                ddlSegment1.Enabled = false;
                ddlCustomerName.Enabled = false;
                ddlCPCGroup.Enabled = false;
                ddlStateName.Enabled = false;
                ddlDealersCustomer.Enabled = false;
                ddlCustomerName.SelectedIndex = -1;
                ddlDealersCustomer.SelectedIndex = -1;
                btnAddDetails.Visible = false;
            }

            if (ddlAssignTo.SelectedItem.Text == "Distributor")
            {
                ddlSegment2.Enabled = false;
                ddlSegment1.Enabled = false;
                ddlCustomerName.Enabled = false;
                ddlCPCGroup.Enabled = false;
                ddlStateName.Enabled = false;
                ddlDealersCustomer.Enabled = false;
                ddlCustomerName.Enabled = true;
                ddlStateName.Enabled = false;
                ddlDealersCustomer.SelectedIndex = -1;

                btnAddDetails.Visible = true;
            }

            if (ddlAssignTo.SelectedItem.Text == "State")
            {
                ddlSegment2.Enabled = false;
                ddlSegment1.Enabled = false;
                ddlCustomerName.Enabled = false;
                ddlCPCGroup.Enabled = false;
                ddlStateName.Enabled = false;
                ddlDealersCustomer.Enabled = false;
                ddlCustomerName.Enabled = false;
                ddlStateName.Enabled = true;
                ddlDealersCustomer.SelectedIndex = -1;
                btnAddDetails.Visible = true;
            }

        }

        protected void ddlSegment2_SelectedIndexChanged(object sender, EventArgs e)
        {
            int Segment2ID = Convert.ToInt32(ddlSegment2.SelectedValue);
            schemesDTO.Segment2ID = Segment2ID;
            DataSet ds = new DataSet();
            ds = schemesDataAccess.FillSegment1Dropdown(schemesDTO);
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlSegment1.DataSource = ds.Tables[0];
                ddlSegment1.DataTextField = "Segment";
                ddlSegment1.DataValueField = "ID";
                ddlSegment1.DataBind();
            }
        }

        protected void ddlCustomerName_SelectedIndexChanged(object sender, EventArgs e)
        {
            int DealersID = Convert.ToInt32(ddlCustomerName.SelectedValue);
            schemesDTO.DealersID = DealersID;
            DataSet ds1 = new DataSet();
            ds1 = schemesDataAccess.FillDealersCustomerDropdown(schemesDTO);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlDealersCustomer.DataSource = ds1.Tables[0];
                ddlDealersCustomer.DataTextField = "CustomerName";
                ddlDealersCustomer.DataValueField = "CustomerID";
                ddlDealersCustomer.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SaveDealer();
            Response.Redirect("SchemesList.aspx");
            //gvUpdatePanel.Update();
        }

        private void SaveDealer()


        {

            int result12 = 0, count = 0;
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            if (txtStartdate.Text == "")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select Start Date!!!')", true);
            }
            else if (txtEndDate.Text == "")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select End Date!!!')", true);
            }
            else
            {
                DateTime StartDate = DateTime.Parse(txtStartdate.Text);
                DateTime EndDate = DateTime.Parse(txtEndDate.Text);
                string ProperStatDate = StartDate.ToString("yyyyMMdd");//@ProperStartDate
                string ProperEnDate = EndDate.ToString("yyyyMMdd");//@ProperEndDate
                schemesDTO.ProperStartDate = ProperStatDate;
                schemesDTO.ProperEndDate = ProperEnDate;

                //----------------
                DataSet result = new DataSet();
                hfchkEdit.Value = "0";
                if (btnSubmit.Text == "Submit")
                {
                    schemesDTO.Startdate = txtStartdate.Text + " " + "12:00:00 AM";

                    DateTime NewStartDate = DateTime.Parse(schemesDTO.Startdate);

                    schemesDTO.EndDate = txtEndDate.Text + " " + "12:00:00 AM";
                    DateTime NewEndDate = DateTime.Parse(schemesDTO.EndDate);

                    schemesDTO.DiscountBy = "1";

                    schemesDTO.DiscountCategory = ddlDiscountCategory.SelectedValue.ToString();
                    schemesDTO.ProductCode = Session["ItemID"].ToString();

                    schemesDTO.ProductDescription = txtProductDescription.Text;
                    schemesDTO.DiscountType = ddlDiscountType.SelectedValue.ToString();
                    schemesDTO.DiscountValue = txtDiscountValue.Text;
                    schemesDTO.DealersCustomerID = Convert.ToInt32(ddlDealersCustomer.SelectedValue.ToString());
                    schemesDTO.DealersID = Convert.ToInt32(Session["DealerID"].ToString());
                    if (ddlSchemestype.SelectedItem.Text == "Yes")
                    {
                        schemesDTO.SchemeDescription = txtSchemeDiscription.Text;

                    }

                    if (ddlDiscountCategory.SelectedItem.Text == "Primary")
                    {
                        if (ddlCustomerName.SelectedIndex > 0)
                        {
                            schemesDTO.AssignTo = "1";
                            schemesDTO.CustomerName = ddlCustomerName.Text;
                        }
                    }
                    else
                    {
                        schemesDTO.AssignTo = ddlAssignTo.SelectedValue.ToString();
                        if (ddlAssignTo.SelectedItem.Text == "Customer")
                        {
                            schemesDTO.CustomerName = ddlCustomerName.Text;
                            schemesDTO.CPCGroup = null;
                            schemesDTO.Segment1 = null;
                            schemesDTO.Segment2 = null;
                        }

                        if (ddlAssignTo.SelectedItem.Text == "Segment1")
                        {
                            schemesDTO.Segment1 = ddlSegment1.Text;
                            schemesDTO.CPCGroup = null;
                            schemesDTO.Segment2 = null;
                            schemesDTO.CustomerName = null;
                        }
                        if (ddlAssignTo.SelectedItem.Text == "Segment2")
                        {
                            schemesDTO.Segment2 = ddlSegment2.Text;
                            schemesDTO.CustomerName = null;
                            schemesDTO.CPCGroup = null;
                            schemesDTO.Segment1 = null;

                        }
                        if (ddlAssignTo.SelectedItem.Text == "CPCGroup")
                        {
                            schemesDTO.CPCGroup = ddlCPCGroup.Text;
                            schemesDTO.Segment1 = null;
                            schemesDTO.Segment2 = null;
                            schemesDTO.CustomerName = null;

                        }
                        if (ddlAssignTo.SelectedItem.Text == "ALL")
                        {
                            schemesDTO.CPCGroup = null;
                            schemesDTO.Segment1 = null;
                            schemesDTO.Segment2 = null;
                            schemesDTO.CustomerName = null;
                        }
                    }

                    schemesDTO.ClaimGeneration = txtClaimGeneration.Text;
                    schemesDTO.Startdate = txtStartdate.Text;

                    schemesDTO.EndDate = txtEndDate.Text;
                    schemesDTO.DiscountName = txtDiscountName.Text;
                    schemesDTO.DealersID = Convert.ToInt32(Session["DealerID"].ToString());
                    schemesDTO.ItemID = Session["ItemID"].ToString();


                    //schemesDTO.Distributor = ddlCustomerName.SelectedValue.ToString();
                    //schemesDTO.StateID = ddlStateName.SelectedValue.ToString();



                    //Session["ItemID"] = txtProductCode.Text;
                    DataSet ds = schemesDataAccess.CheckData(schemesDTO);
                    if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                    {
                        string ExistingStarDate = ds.Tables[0].Rows[0]["StartDate"].ToString();
                        DateTime EXStartDate = DateTime.Parse(ExistingStarDate);

                        string ExistingEndDate = ds.Tables[0].Rows[0]["EndDate"].ToString();
                        DateTime EXEndDate = DateTime.Parse(ExistingEndDate);

                        if (EXStartDate > NewStartDate)//(EXStartDate < NewStartDate)
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected START DATE which has been already Exist against this Item!!!')", true);
                            return;
                        }
                        else if (NewEndDate < EXStartDate)//(NewEndDate > EXStartDate)------------------------------DONE
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected END DATE is greater than the EXISTING START DATE!!!')", true);
                        }
                        else if (NewStartDate >= NewEndDate)//(NewEndDate > EXStartDate)
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected END DATE is greater than the EXISTING START DATE!!!')", true);
                        }
                        else if (NewStartDate < EXStartDate)//(NewStartDate > EXStartDate)
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected START DATE is greater than the EXISTING START DATE!!!')", true);
                        }
                        else if (NewEndDate < EXEndDate)//(NewStartDate > EXStartDate)
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected Product Code Allready Exist!!!')", true);
                        }
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record already exist!!!!')", true);
                    }

                    else
                    {
                        DataSet dsCheckExistingDate = schemesDataAccess.CheckExistingEndDate(schemesDTO);
                        if (dsCheckExistingDate.Tables[0] != null && dsCheckExistingDate.Tables[0].Rows.Count > 0)
                        {
                            string ExistingEndDate1 = dsCheckExistingDate.Tables[0].Rows[0]["EndDate"].ToString();
                            DateTime ExtEndDate1 = DateTime.Parse(ExistingEndDate1);
                            if (NewEndDate < ExtEndDate1)
                            {
                                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record already exist!!!!')", true);
                            }
                            else
                            {
                                if (NewEndDate < NewStartDate)//(EXStartDate < NewStartDate)
                                {
                                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Proper Date!!!')", true);
                                    return;
                                }
                                else
                                {
                                    result = schemesDataAccess.InsertDiscount(schemesDTO);

                                    DiscountID = result.Tables[0].Rows[0]["ID"].ToString();



                                    if (Common.IsValidDataSet(result))
                                    {

                                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Inserted Successfully')", true);
                                        Session["ItemID"] = null;
                                        ClearData();
                                        FillGrid();
                                    }
                                    else
                                    {
                                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error Occured')", true);
                                        Session["ItemID"] = null;
                                        ClearData();
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (NewEndDate < NewStartDate)//(EXStartDate < NewStartDate)
                            {
                                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Proper Date!!!')", true);
                                return;
                            }
                            else
                            {

                                ///////////////////////////////HArshal///////////////////
                                if (ddlSchemestype.SelectedItem.Text == "Yes")
                                {

                                    schemesDTO.schemes = 1;












                                    result = schemesDataAccess.InsertDiscount(schemesDTO);
                                    int a = Convert.ToInt32(result.Tables[0].Rows[0]["ID"]);

                                    //Product Insert
                                    if (grvproduct.Rows.Count > 0)
                                    {
                                        for (int i = 0; i < grvproduct.Rows.Count; i++)
                                        {

                                            //schemesDTO.ProductCode = grvproduct.Rows[i].Cells[1].Text;
                                            //schemesDTO.ProductDescription = grvproduct.Rows[i].Cells[2].Text;
                                            schemesDTO.ItemID = ((Label)grvproduct.Rows[i].FindControl("lblItemID")).Text;
                                            schemesDTO.ProductCode = ((Label)grvproduct.Rows[i].FindControl("lblProductCode")).Text;
                                            schemesDTO.ProductDescription = ((Label)grvproduct.Rows[i].FindControl("lblProductDescription")).Text;
                                            //string abc = (grvproduct.Rows[i].Cells[3].Text);
                                            string abc = ((Label)grvproduct.Rows[i].FindControl("lblDiscountType")).Text;
                                            string xyz = ((Label)grvproduct.Rows[i].FindControl("lblIsScheme")).Text;
                                            if (abc == "INR")
                                            {
                                                schemesDTO.DiscountType = "1";
                                            }
                                            else if (abc == "Percentage")
                                            {
                                                schemesDTO.DiscountType = "2";
                                            }
                                            else
                                            {
                                                schemesDTO.DiscountType = "3";
                                            }
                                            schemesDTO.producttype = "Buy";
                                            schemesDTO.DiscountValue = ((Label)grvproduct.Rows[i].FindControl("lblDiscountValue")).Text;
                                            schemesDTO.DiscountID = a.ToString();
                                            if (xyz == "No")
                                            {
                                                result = schemesDataAccess.InsertDiscountSchemes(schemesDTO);
                                            }
                                        }
                                    }

                                    //Scheme insert
                                    if (grvschemeproduct.Rows.Count > 0)
                                    {
                                        for (int i = 0; i < grvschemeproduct.Rows.Count; i++)
                                        {

                                            //schemesDTO.ProductCode = grvschemeproduct.Rows[i].Cells[1].Text;
                                            //schemesDTO.ProductDescription = grvschemeproduct.Rows[i].Cells[2].Text;
                                            //string abc = (grvschemeproduct.Rows[i].Cells[3].Text);
                                            schemesDTO.ItemID = ((Label)grvschemeproduct.Rows[i].FindControl("lblItemID")).Text;
                                            schemesDTO.ProductCode = ((Label)grvschemeproduct.Rows[i].FindControl("lblProductCode")).Text;
                                            schemesDTO.ProductDescription = ((Label)grvschemeproduct.Rows[i].FindControl("lblProductDescription")).Text;
                                            //string abc = (grvproduct.Rows[i].Cells[3].Text);
                                            string abc = ((Label)grvschemeproduct.Rows[i].FindControl("lblDiscountType")).Text;//lblBaseDiscountType
                                            string pqr = ((Label)grvschemeproduct.Rows[i].FindControl("lblBaseDiscountType")).Text;

                                            if (abc == "INR")
                                            {
                                                schemesDTO.DiscountType = "1";
                                            }
                                            else if (abc == "Percentage")
                                            {
                                                schemesDTO.DiscountType = "2";
                                            }
                                            else
                                            {
                                                schemesDTO.DiscountType = "3";
                                            }

                                            if (pqr == "INR")
                                            {
                                                schemesDTO.BaseDiscountType = "1";
                                            }
                                            else if (pqr == "Percentage")
                                            {
                                                schemesDTO.BaseDiscountType = "2";
                                            }
                                            else
                                            {
                                                schemesDTO.BaseDiscountType = "3";
                                            }
                                            schemesDTO.producttype = "Get";
                                            schemesDTO.DiscountValue = ((Label)grvschemeproduct.Rows[i].FindControl("lblDiscountValue")).Text;
                                            schemesDTO.BaseDiscountValue = ((Label)grvschemeproduct.Rows[i].FindControl("lblBaseDiscountValue")).Text;
                                            schemesDTO.DiscountID = a.ToString();
                                            result = schemesDataAccess.InsertSchemesProducts(schemesDTO);
                                        }
                                    }

                                    if (Session["SchemeTempGrid"] != null)
                                    {
                                        DataTable dtSelectedRecords1 = (DataTable)Session["SchemeTempGrid"];
                                        for (int f = 0; f < dtSelectedRecords1.Rows.Count; f++)
                                        {
                                            SqlParameter[] parameterParts = new SqlParameter[4];
                                            parameterParts[0] = new SqlParameter("@AssignTo", dtSelectedRecords1.Rows[f]["AssignToID"].ToString());
                                            parameterParts[1] = new SqlParameter("@DistributorID", dtSelectedRecords1.Rows[f]["DealerID"].ToString());

                                            parameterParts[2] = new SqlParameter("@Operation", "InsertDistributor");
                                            parameterParts[3] = new SqlParameter("@ID", a);
                                            result12 = DBConnection.ExecuteNonQuery("schemetempGrid", parameterParts);
                                            if (result12 > 0)
                                            {
                                                count++;
                                            }
                                        }
                                    }


                                    if (Session["SchemeStateTempGrid"] != null)
                                    {
                                        DataTable dtSelectedRecords2 = (DataTable)Session["SchemeStateTempGrid"];
                                        for (int f = 0; f < dtSelectedRecords2.Rows.Count; f++)
                                        {
                                            SqlParameter[] parameterParts = new SqlParameter[4];
                                            parameterParts[0] = new SqlParameter("@AssignTo", dtSelectedRecords2.Rows[f]["AssignToID"].ToString());
                                            parameterParts[1] = new SqlParameter("@StateID", dtSelectedRecords2.Rows[f]["StateID"].ToString());

                                            parameterParts[2] = new SqlParameter("@Operation", "InsertState");
                                            parameterParts[3] = new SqlParameter("@ID", a);
                                            result12 = DBConnection.ExecuteNonQuery("schemetempGrid", parameterParts);
                                            if (result12 > 0)
                                            {
                                                count++;
                                            }
                                        }
                                    }
                                    if (Common.IsValidDataSet(result))
                                    {
                                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Inserted Successfully')", true);

                                        Session["ItemID"] = null;
                                        ClearData();
                                        FillGrid();
                                    }
                                    else
                                    {
                                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error Occured')", true);
                                        Session["ItemID"] = null;
                                        ClearData();
                                    }

                                }




                                else
                                {
                                    schemesDTO.schemes = 0;
                                    result = schemesDataAccess.InsertDiscount(schemesDTO);
                                    if (Common.IsValidDataSet(result))
                                    {
                                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Inserted Successfully')", true);
                                        Session["ItemID"] = null;
                                        ClearData();
                                        FillGrid();
                                    }
                                    else
                                    {
                                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error Occured')", true);
                                        Session["ItemID"] = null;
                                        ClearData();
                                    }
                                }
                            }
                        }
                    }
                }
                //edit Or Update
                else
                {
                    schemesDTO.DiscountID = Request.QueryString["id"];
                    schemesDTO.DiscountBy = ddlDiscountBy.SelectedValue.ToString(); ;
                    schemesDTO.DiscountCategory = ddlDiscountCategory.SelectedValue.ToString();
                    //schemesDTO.ItemID = Session["ItemID"].ToString();

                    if (Session["hfItemID"] != null)
                    {
                        schemesDTO.ProductCode = Session["hfItemID"].ToString();
                    }
                    else
                    {
                        schemesDTO.ProductCode = "";
                    }

                    schemesDTO.ProductDescription = txtProductDescription.Text;
                    schemesDTO.DiscountType = ddlDiscountType.SelectedValue.ToString();
                    schemesDTO.DiscountValue = txtDiscountValue.Text;
                    schemesDTO.AssignTo = ddlAssignTo.SelectedValue.ToString();

                    if (ddlAssignTo.SelectedItem.Text == "Customer")
                    {
                        schemesDTO.CustomerName = ddlCustomerName.Text;


                        ddlSegment2.Enabled = false;
                        ddlCPCGroup.Enabled = false;
                        ddlSegment1.Enabled = false;
                    }

                    if (ddlAssignTo.SelectedItem.Text == "Segment1")
                    {
                        schemesDTO.Segment1 = ddlSegment1.Text;

                        ddlCustomerName.Enabled = false;
                        ddlSegment2.Enabled = false;
                        ddlCPCGroup.Enabled = false;
                        // ddlSegment1.Enabled = true;
                    }
                    if (ddlAssignTo.SelectedItem.Text == "Segment2")
                    {
                        schemesDTO.Segment2 = ddlSegment2.Text;

                        ddlCustomerName.Enabled = false;
                        ddlSegment1.Enabled = false;
                        ddlCPCGroup.Enabled = false;
                        // ddlSegment2.Enabled = true;

                    }
                    if (ddlAssignTo.SelectedItem.Text == "CPCGroup")
                    {
                        schemesDTO.CPCGroup = ddlCPCGroup.Text;

                        ddlCustomerName.Enabled = false;
                        ddlSegment1.Enabled = false;
                        ddlSegment2.Enabled = false;

                    }
                    if (ddlAssignTo.SelectedItem.Text == "ALL")
                    {
                        ddlCPCGroup.Enabled = false;

                        ddlCustomerName.Enabled = false;
                        ddlSegment1.Enabled = false;
                        ddlSegment2.Enabled = false;

                    }
                    schemesDTO.ClaimGeneration = txtClaimGeneration.Text;
                    schemesDTO.Startdate = txtStartdate.Text;
                    schemesDTO.EndDate = txtEndDate.Text;
                    schemesDTO.DiscountName = txtDiscountName.Text;

                    result12 = schemesDataAccess.UpdateDetails(schemesDTO);
                }
                if (result12 > 0)
                {
                    ClearData();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    FillGrid();
                    Session.Remove("DiscountID");
                    Session.Remove("hfItemID");
                    Session.Remove("SchemeTempGrid");
                    Session.Remove("SchemeStateTempGrid");
                    count = 0;
                    //upRM.Update();
                }
                else
                {
                    ClearData();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    FillGrid();
                }
            }
        }

        protected void btnAddScheme_Click(object sender, EventArgs e)
        {

            // Example.Visible = true;
        }

        protected void ddlSchemestype_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (ddlSchemestype.SelectedItem.Text == "Yes")
            {
                divSchemeDiscription.Visible = true;
                Example.Visible = true;
                btnAddproduct.Visible = true;
            }
            else
            {
                divSchemeDiscription.Visible = false;
                Example.Visible = false;
                btnAddproduct.Visible = false;
                grvschemeproduct.Visible = false;
                grvproduct.Visible = false;
            }
        }

        private void BindGrid(int rowcount)
        {
            DataTable dt = new DataTable();
            DataRow dr;
            dt.Columns.Add(new System.Data.DataColumn("ItemID", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("ProductCode", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("ProductDescription", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("DiscountType", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("DiscountValue", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("SchemeDiscountType", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("SchemeDiscountValue", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("IsSchemeproducrS", typeof(String)));
            if (ViewState["CurrentData"] != null)
            {
                for (int i = 0; i < rowcount + 1; i++)
                {
                    dt = (DataTable)ViewState["CurrentData"];
                    if (dt.Rows.Count > 0)
                    {
                        dr = dt.NewRow();
                        dr[0] = dt.Rows[0][0].ToString();

                    }
                }
                dr = dt.NewRow();
                dr[0] = Session["ItemID"].ToString();
                dr[1] = txtProductCode.Text;
                dr[2] = txtProductDescription.Text;
                dr[3] = ddlDiscountType.SelectedItem.Text;
                dr[4] = txtDiscountValue.Text;
                dr[5] = ddlSchemeType2.SelectedItem.Text;
                dr[6] = txtSchemevalue2.Text;
                if (chkSchemeProduct.Checked == true)
                {
                    dr[7] = "Yes";
                }
                else
                {
                    dr[7] = "No";
                }


                dt.Rows.Add(dr);

            }
            else
            {
                dr = dt.NewRow();
                dr[0] = Session["ItemID"].ToString();
                dr[1] = txtProductCode.Text;
                dr[2] = txtProductDescription.Text;
                dr[3] = ddlDiscountType.SelectedItem.Text;
                dr[4] = txtDiscountValue.Text;
                dr[5] = ddlSchemeType2.SelectedItem.Text;
                dr[6] = txtSchemevalue2.Text;
                if (chkSchemeProduct.Checked == true)
                {
                    dr[7] = "Yes";
                }
                else
                {
                    dr[7] = "No";
                }

                dt.Rows.Add(dr);

            }

            // If ViewState has a data then use the value as the DataSource
            if (ViewState["CurrentData"] != null)
            {
                grvproduct.DataSource = (DataTable)ViewState["CurrentData"];
                grvproduct.DataBind();
            }
            else
            {
                // Bind GridView with the initial data assocaited in the DataTable
                grvproduct.DataSource = dt;
                grvproduct.DataBind();

            }
            // Store the DataTable in ViewState to retain the values
            ViewState["CurrentData"] = dt;

        }

        protected void imgAddproduct_Click(object sender, ImageClickEventArgs e)
        {

        }

        protected void btnAddproduct_Click(object sender, EventArgs e)
        {

            if (ViewState["CurrentData"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentData"];
                int count = dt.Rows.Count;
                BindGrid(count);
            }
            else
            {
                BindGrid(1);
            }
            if (chkSchemeProduct.Checked == true)
            {
                BindScheme(Session["ItemID"].ToString(), txtProductCode.Text, txtProductDescription.Text, ddlSchemeType2.SelectedItem.Text, txtSchemevalue2.Text, "", "");
            }
            //Session.Remove("ItemID");
            txtProductCode.Text = string.Empty;
            txtProductDescription.Text = string.Empty;
            ddlDiscountType.SelectedIndex = -1;
            txtDiscountValue.Text = string.Empty;
            chkSchemeProduct.Checked = false;
            ddlSchemeType2.SelectedIndex = -1;
            txtSchemevalue2.Text = "";
            txtProductCode.Focus();

        }

        protected void txtSchemeproductcode_TextChanged(object sender, EventArgs e)
        {
            DataSet dsDetails = AutoComplete.FetchAutoComplete(null, txtSchemeproductcode.Text.Replace("'", "''"), "MFPL_GetProductDescriptionForMFPL");
            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0)
            {
                String ItemID = dt.Rows[0]["ModelID"].ToString();
                Session["SchemeItemID"] = ItemID;
                txtSchemeProductDescription.Text = dt.Rows[0]["ProductDescription"].ToString();
            }
        }


        protected void txtSchemeProductDescription_TextChanged(object sender, EventArgs e)
        {
            ItemPriceDTO itemPriceDTO = new ItemPriceDTO();
            DataSet ds = new DataSet();
            string contextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString();
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@Product", txtSchemeProductDescription.Text.Replace("'", "''"));

            if (contextKey == "6")
            {
                parameter[2] = new SqlParameter("@DealerState", contextKey);
            }
            else
            {
                parameter[2] = new SqlParameter("@DealerState", "99");
            }
            //  parameter[2] = new SqlParameter("@DealerState", Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString());
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0 && dt.Rows.Count <= 1)
            {
                Session["ItemId"] = dt.Rows[0]["ItemId"].ToString();

            }

        }

        protected void btnAddschemeproduct_Click(object sender, EventArgs e)
        {
            BindScheme(Session["SchemeItemID"].ToString(), txtSchemeproductcode.Text, txtSchemeProductDescription.Text, ddlSchemeDiscountType.SelectedItem.Text, txtSchemeDiscountValue.Text, ddlSchemeDiscountType.SelectedItem.Text, txtSchemeDiscountValue.Text);
        }

        private void BindScheme(String ItemId, String ProductCode, String ProductDescription, String SchemeDiscountType, String SchemeDiscountValue, string DiscountType, string DiscountValue)
        {
            if (ViewState["CurrentData1"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentData1"];
                int count = dt.Rows.Count;
                BindGridschemes(count, ItemId, ProductCode, ProductDescription, SchemeDiscountType, SchemeDiscountValue, DiscountType, DiscountValue);
            }
            else
            {
                BindGridschemes(1, ItemId, ProductCode, ProductDescription, SchemeDiscountType, SchemeDiscountValue, DiscountType, DiscountValue);
            }
            Session.Remove("SchemeItemID");
            txtSchemeproductcode.Text = string.Empty;
            txtSchemeProductDescription.Text = string.Empty;
            ddlSchemeDiscountType.SelectedIndex = -1;
            txtSchemeDiscountValue.Text = string.Empty;

            txtSchemeproductcode.Focus();

        }

        private void BindGridschemes(int rowcount, String ItemId, String ProductCode, String ProductDescription, String SchemeDiscountType, String SchemeDiscountValue, string DiscountType, string DiscountValue)
        {
            dt.Columns.Add(new System.Data.DataColumn("ItemID", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("SchemeProductCode", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("SchemeProductDescription", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("SchemeDiscountType", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("SchemeDiscountValue", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("DiscountType", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("DiscountValue", typeof(String)));

            if (ViewState["CurrentData1"] != null)
            {
                for (int i = 0; i < rowcount + 1; i++)

                {
                    dt = (DataTable)ViewState["CurrentData1"];
                    if (dt.Rows.Count > 0)
                    {
                        dr = dt.NewRow();
                        dr[0] = dt.Rows[0][0].ToString();

                    }
                }
                dr = dt.NewRow();
                dr[0] = ItemId;
                dr[1] = ProductCode;
                dr[2] = ProductDescription;
                dr[3] = SchemeDiscountType;
                dr[4] = SchemeDiscountValue;
                if (chkSchemeProduct.Checked == true)
                {
                    dr[5] = ddlDiscountType.SelectedItem.Text;
                    dr[6] = txtDiscountValue.Text;
                }
                else
                {
                    dr[5] = DiscountType;
                    dr[6] = DiscountValue;
                }
                dt.Rows.Add(dr);

            }
            else
            {
                dr = dt.NewRow();
                dr[0] = ItemId;
                dr[1] = ProductCode;
                dr[2] = ProductDescription;
                dr[3] = SchemeDiscountType;
                dr[4] = SchemeDiscountValue;
                if (chkSchemeProduct.Checked == true)
                {
                    dr[5] = ddlDiscountType.SelectedItem.Text;
                    dr[6] = txtDiscountValue.Text;
                }
                else
                {
                    dr[5] = null;
                    dr[6] = null;
                }
                dt.Rows.Add(dr);

            }

            // If ViewState has a data then use the value as the DataSource
            if (ViewState["CurrentData1"] != null)
            {
                grvschemeproduct.DataSource = (DataTable)ViewState["CurrentData1"];
                grvschemeproduct.DataBind();
            }
            else
            {
                // Bind GridView with the initial data assocaited in the DataTable
                grvschemeproduct.DataSource = dt;
                grvschemeproduct.DataBind();

            }
            // Store the DataTable in ViewState to retain the values
            ViewState["CurrentData1"] = dt;

        }

        protected void grvproduct_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void grvproduct_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string item = e.Row.Cells[0].Text;
                foreach (Button button in e.Row.Cells[2].Controls.OfType<Button>())
                {
                    if (button.CommandName == "Delete")
                    {
                        button.Attributes["onclick"] = "if(!confirm('Do you want to delete " + item + "?')){ return false; };";
                    }
                }
            }
        }

        protected void BindGrid()
        {
            grvproduct.DataSource = ViewState["CurrentData"] as DataTable;
            grvproduct.DataBind();
        }

        protected void BindGrid1()
        {
            grvschemeproduct.DataSource = ViewState["CurrentData1"] as DataTable;
            grvschemeproduct.DataBind();
        }

        protected void grvproduct_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int index = Convert.ToInt32(e.RowIndex);
            DataTable dt = ViewState["CurrentData"] as DataTable;
            dt.Rows[index].Delete();
            ViewState["CurrentData"] = dt;
            BindGrid();
        }

        protected void grvschemeproduct_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int index = Convert.ToInt32(e.RowIndex);
            DataTable dt = ViewState["CurrentData1"] as DataTable;
            dt.Rows[index].Delete();
            ViewState["CurrentData1"] = dt;
            BindGrid1();
        }

        protected void grvschemeproduct_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string item = e.Row.Cells[0].Text;
                foreach (Button button in e.Row.Cells[2].Controls.OfType<Button>())
                {
                    if (button.CommandName == "Delete")
                    {
                        button.Attributes["onclick"] = "if(!confirm('Do you want to delete " + item + "?')){ return false; };";
                    }
                }
            }
        }

        protected void chkSchemeProduct_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSchemeProduct.Checked == true)
            {
                divScheme.Visible = true;

            }
            else
            {
                divScheme.Visible = false;
            }
            ddlSchemeType2.SelectedIndex = -1;
            txtSchemevalue2.Text = "";
            UpdatePanel1.Update();
        }

        protected void btnAddDetails_Click(object sender, EventArgs e)
        {
            if (ddlAssignTo.SelectedItem.Text == "Distributor")
            {
                insertEDItemsToTemp();
            }
            else
            {
                if (ddlAssignTo.SelectedItem.Text == "State")
                {
                    insertEDItemsToTemp1();
                }
            }


        }

        private void insertEDItemsToTemp()
        {
            ViewState["AssignToID"] = ddlAssignTo.SelectedValue.ToString() + "|";
            ViewState["AssignTo"] = ddlAssignTo.SelectedItem.Text + "|";
            ViewState["DealerID"] = ddlCustomerName.SelectedValue.ToString() + "|";
            ViewState["DealerName"] = ddlCustomerName.SelectedItem.Text + "|";

            CreateTablePart();
            clearPartsData();
        }
        private void CreateTablePart()
        {
            string[] sa = ViewState["AssignToID"].ToString().Split('|');
            string[] sb = ViewState["AssignTo"].ToString().Split('|');
            string[] sc = ViewState["DealerID"].ToString().Split('|');
            string[] sd = ViewState["DealerName"].ToString().Split('|');
            int recordnum = sa.Length;
            int count = 0;
            dtPart = (DataTable)Session["SchemeTempGrid"];
            if (dtPart != null)
            {
                count = dtPart.Rows.Count;
            }
            else
            {
                createTableForPart();
            }
            for (int j = 0; j < recordnum - 1; j++)
            {
                DataRow dr = dtPart.NewRow();
                dr["ID"] = (count + 1).ToString();
                dr["AssignToID"] = sa[j].ToString();
                dr["AssignTo"] = sb[j].ToString();
                dr["DealerID"] = sc[j].ToString();
                dr["DealerName"] = sd[j].ToString();

                dtPart.Rows.Add(dr);
            }

            Session["SchemeTempGrid"] = dtPart;
            CtrlSchemeGrid.Bind(dtPart);


        }

        private DataTable createTableForPart()
        {
            dtPart = new DataTable();
            dtPart.Columns.Add("ID");
            dtPart.Columns.Add("AssignToID");
            dtPart.Columns.Add("AssignTo");
            dtPart.Columns.Add("DealerID");
            dtPart.Columns.Add("DealerName");
            dtPart.AcceptChanges();
            return dtPart;

        }

        private void clearPartsData()
        {
            ddlAssignTo.SelectedIndex = -1;
            ddlCustomerName.SelectedIndex = -1;

        }

        private void insertEDItemsToTemp1()
        {
            ViewState["AssignToID"] = ddlAssignTo.SelectedValue.ToString() + "|";
            ViewState["AssignTo"] = ddlAssignTo.SelectedItem.Text + "|";
            ViewState["StateID"] = ddlStateName.SelectedValue.ToString() + "|";
            ViewState["StateName"] = ddlStateName.SelectedItem.Text + "|";
            CreateTablePart1();
            clearPartsData1();
        }

        private void clearPartsData1()
        {
            ddlAssignTo.SelectedIndex = -1;
            ddlStateName.SelectedIndex = -1;
        }

        private void CreateTablePart1()
        {
            string[] sa = ViewState["AssignToID"].ToString().Split('|');
            string[] sb = ViewState["AssignTo"].ToString().Split('|');
            string[] sc = ViewState["StateID"].ToString().Split('|');
            string[] sd = ViewState["StateName"].ToString().Split('|');
            int recordnum = sa.Length;
            int count = 0;
            dtPart = (DataTable)Session["SchemeStateTempGrid"];
            if (dtPart != null)
            {
                count = dtPart.Rows.Count;
            }
            else
            {
                createTableForPart1();
            }
            for (int j = 0; j < recordnum - 1; j++)
            {
                DataRow dr = dtPart.NewRow();
                dr["ID"] = (count + 1).ToString();
                dr["AssignToID"] = sa[j].ToString();
                dr["AssignTo"] = sb[j].ToString();
                dr["StateID"] = sc[j].ToString();
                dr["StateName"] = sd[j].ToString();
                dtPart.Rows.Add(dr);
            }

            Session["SchemeStateTempGrid"] = dtPart;
            CtrlStateSchemeGrid.Bind1(dtPart);
        }

        private DataTable createTableForPart1()
        {
            dtPart = new DataTable();
            dtPart.Columns.Add("ID");
            dtPart.Columns.Add("AssignToID");
            dtPart.Columns.Add("AssignTo");
            dtPart.Columns.Add("StateID");
            dtPart.Columns.Add("StateName");
            dtPart.AcceptChanges();
            return dtPart;
        }
    }
}