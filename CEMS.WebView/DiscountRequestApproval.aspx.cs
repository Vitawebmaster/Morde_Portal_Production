using CEMS.DataAccess;
using CEMS.DTO;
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

namespace CEMS.WebView
{
    public partial class DiscountRequestApproval : System.Web.UI.Page
    {

        DiscountRequestDataAccess DRDS = new DiscountRequestDataAccess();
        DiscountRequestDTO DRDTO = new DiscountRequestDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Discount Request";
                setdata();
                Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                FillDropDown();
                ddlDiscountBy.SelectedValue = "1";
                ddlDiscountBy.Enabled = false;


                AutoCompleteExtenderDescription.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                var DRID = Convert.ToInt32(Request.QueryString["id"]);

                Session["DRID"] = DRID;

                if (DRID > 0)
                {
                    CompleteDiscountRequest(DRID);
                }
            }
        }
        private void CompleteDiscountRequest(int dRID)
        {
            DataSet ds = new DataSet();

            ds = DRDS.CompleteDiscountRequest_secondary(dRID);
            if (ds.Tables[0].Rows.Count > 0 && ds != null)
            {

                txtDiscountName.Text = ds.Tables[0].Rows[0]["DiscountName"].ToString();
                txtProductDescription.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                txtProductCode.Text = ds.Tables[0].Rows[0]["ItemNo"].ToString();
                ddlDiscountType.SelectedValue = ds.Tables[0].Rows[0]["DiscountTypeid"].ToString();
                txtDiscountValue.Text = ds.Tables[0].Rows[0]["DiscountValue"].ToString();
                txtStartdate.Text = ds.Tables[0].Rows[0]["FromDate"].ToString();
                txtEndDate.Text = ds.Tables[0].Rows[0]["ToDate"].ToString();
                ddlAssignTo.SelectedValue = "1";
                ddlDiscountCategory.SelectedValue = "2";
                ddlSegment1.Enabled = false;
                ddlSegment2.Enabled = false;
                ddlCPCGroup.Enabled = false;
                Session["ItemId"] = ds.Tables[0].Rows[0]["ItemID"].ToString();
                ddlCustomerName.SelectedValue = ds.Tables[0].Rows[0]["DealerId"].ToString();

                int DealersID = Convert.ToInt32(ddlCustomerName.SelectedValue);
                DRDTO.DealersID = DealersID;
                DataSet ds1 = new DataSet();
                ds1 = DRDS.FillDealersCustomerDropdown(DRDTO);
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    ddlDealersCustomer.DataSource = ds1.Tables[0];
                    ddlDealersCustomer.DataTextField = "CustomerName";
                    ddlDealersCustomer.DataValueField = "CustomerID";
                    ddlDealersCustomer.DataBind();
                }


                ddlDealersCustomer.SelectedValue = ds.Tables[0].Rows[0]["CustomerID"].ToString();

                ds1 = DRDS.GetGridCompa(ds.Tables[0].Rows[0]["CustomerID"].ToString(), Session["ItemId"].ToString());
                if (Common.IsValidDataSet(ds1))
                {
                    gvComsumtion.DataSource = ds1;
                    gvComsumtion.DataBind();
                    //gvComsumtion.UseAccessibleHeader = true;
                    //gvComsumtion.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
        }
        private void setdata()
        {
            GetGrid();
            FillDropDown();
            GetGridCompa();



        }

        private void GetGridCompa()
        {
            DataSet ds1 = new DataSet();
            try
            {

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void FillDropDown()
        {
            DataSet ds1 = new DataSet();
            ds1 = DRDS.FillDropdown();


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

        private void GetGrid()
        {
            DataSet ds = DRDS.FillApprovalGrid();
            try
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvDiscountRequestApprovalList.DataSource = ds.Tables[0];
                    gvDiscountRequestApprovalList.DataBind();
                    gvDiscountRequestApprovalList.UseAccessibleHeader = true;
                    gvDiscountRequestApprovalList.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvDiscountRequestApprovalList.DataSource = null;
                    gvDiscountRequestApprovalList.DataBind();
                }
            }
            catch
            {

            }

        }

        protected void gvDiscountRequestApprovalList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "Reject":

                    RejectRequest(commandArgs);
                    break;

                case "Approve":

                    Response.Redirect("DiscountMatrixMaster.aspx?id=" + commandArgs);
                    break;

            }
        }
        private void RejectRequest(string id)
        {
            int ds = 0;
            DRDTO.Status = "2"; // 2 means rejected
            DRDTO.ApprovedBy = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

            ds = DRDS.RejectRequest(DRDTO, id);
            if (ds > 0)
            {
                uscMsgBox1.AddMessage("Request Submitted", uscMsgBox.enmMessageType.Success);
            }

        }

        protected void gvDiscountRequestApprovalList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lnkReject = (LinkButton)e.Row.FindControl("lnkReject");
                LinkButton lnkApprove = (LinkButton)e.Row.FindControl("lnkApprove");
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");

                if (lblStatus.Text == "Created")
                {
                    lnkReject.Visible = true;
                    lnkApprove.Visible = true;

                }
            }
        }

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
            }
            if (ddlAssignTo.SelectedItem.Text == "Segment1")
            {
                ddlCustomerName.Enabled = false;
                ddlSegment2.Enabled = false;
                ddlCPCGroup.Enabled = false;
                ddlSegment1.Enabled = true;
                ddlDealersCustomer.Enabled = false;
                ddlCustomerName.SelectedIndex = -1;
                ddlDealersCustomer.SelectedIndex = -1;
            }

            if (ddlAssignTo.SelectedItem.Text == "Segment2")
            {
                ddlCustomerName.Enabled = false;
                //ddlSegment1.Enabled = false;
                ddlCPCGroup.Enabled = false;
                ddlSegment2.Enabled = true;
                ddlDealersCustomer.Enabled = false;
                ddlCustomerName.SelectedIndex = -1;
                ddlDealersCustomer.SelectedIndex = -1;
            }

            if (ddlAssignTo.SelectedItem.Text == "Customer")
            {
                ddlSegment2.Enabled = false;
                ddlSegment1.Enabled = false;
                ddlCPCGroup.Enabled = false;
                ddlCustomerName.Enabled = true;
                ddlDealersCustomer.Enabled = true;
            }

            if (ddlAssignTo.SelectedItem.Text == "CPCGroup")
            {
                ddlSegment2.Enabled = false;
                ddlSegment1.Enabled = false;
                ddlCustomerName.Enabled = false;
                ddlDealersCustomer.Enabled = false;
                ddlCPCGroup.Enabled = true;
                ddlDealersCustomer.Enabled = false;
                ddlCustomerName.SelectedIndex = -1;
                ddlDealersCustomer.SelectedIndex = -1;
            }
            if (ddlAssignTo.SelectedItem.Text == "ALL")
            {
                ddlSegment2.Enabled = false;
                ddlSegment1.Enabled = false;
                ddlCustomerName.Enabled = false;
                ddlCPCGroup.Enabled = false;
                ddlDealersCustomer.Enabled = false;
                ddlCustomerName.SelectedIndex = -1;
                ddlDealersCustomer.SelectedIndex = -1;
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

        protected void btnView_Click(object sender, EventArgs e)
        {
            DataSet ds = DRDS.GetViewGrid(ddlDealersCustomer.SelectedValue, Session["ItemId"].ToString(), TextBox1.Text, TextBox2.Text, TextBox1.Text, TextBox2.Text);
            if (Common.IsValidDataSet(ds))
            {
                gvViewGrid.DataSource = ds;
                gvViewGrid.DataBind();
            }
            else
            {
                gvViewGrid.DataSource = null;
                gvViewGrid.DataBind();
            }

            ds = null;
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SaveDealer();
        }

        private void SaveDealer()
        {
            int result12 = 0;
            try
            {
                string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            }
            catch
            {
                Response.Redirect("Logout.aspx");
            }
            if (txtStartdate.Text == "")
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select Start Date!!!')", true);
                uscMsgBox1.AddMessage("Please select Start Date!!!", uscMsgBox.enmMessageType.Attention);
            }
            else if (txtEndDate.Text == "")
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select End Date!!!')", true);
                uscMsgBox1.AddMessage("Please select End Date!!!", uscMsgBox.enmMessageType.Attention);
            }
            else
            {
                DateTime StartDate = DateTime.Parse(txtStartdate.Text);
                DateTime EndDate = DateTime.Parse(txtEndDate.Text);
                string ProperStatDate = StartDate.ToString("yyyyMMdd");//@ProperStartDate
                string ProperEnDate = EndDate.ToString("yyyyMMdd");//@ProperEndDate
                DRDTO.ProperStartDate = ProperStatDate;
                DRDTO.ProperEndDate = ProperEnDate;

                //----------------
                DataSet result = new DataSet();
               // hfchkEdit.Value = "0";
                if (btnSubmit.Text == "Submit")
                {
                    DRDTO.Startdate = txtStartdate.Text + " " + "12:00:00 AM";
                    DateTime NewStartDate = DateTime.Parse(DRDTO.Startdate);

                    DRDTO.EndDate = txtEndDate.Text + " " + "12:00:00 AM";
                    DateTime NewEndDate = DateTime.Parse(DRDTO.EndDate);

                    DRDTO.DiscountBy = "1";

                    DRDTO.DiscountCategory = ddlDiscountCategory.SelectedValue.ToString();
                    DRDTO.ProductCode = Session["ItemID"].ToString();
                    DRDTO.ProductDescription = txtProductDescription.Text;
                    DRDTO.DiscountType = ddlDiscountType.SelectedValue.ToString();
                    DRDTO.DiscountValue = txtDiscountValue.Text;
                    DRDTO.DealersCustomerID = Convert.ToInt32(ddlDealersCustomer.SelectedValue.ToString());
                    DRDTO.DealersID = Convert.ToInt32(Session["DealerID"].ToString());
                    //if (ddlDiscountCategory.SelectedItem.Text == "Primary")
                    //{

                    //  }
                    //  else
                    //  {

                    //  }

                    if (ddlDiscountCategory.SelectedItem.Text == "Primary")
                    {
                        if (ddlCustomerName.SelectedIndex > 0)
                        {
                            DRDTO.AssignTo = "1";
                            DRDTO.CustomerName = ddlDealersCustomer.SelectedValue;
                        }
                    }
                    else
                    {
                        DRDTO.AssignTo = ddlAssignTo.SelectedValue.ToString();
                        if (ddlAssignTo.SelectedItem.Text == "Customer")
                        {
                            DRDTO.CustomerName = ddlDealersCustomer.SelectedValue;
                            DRDTO.CPCGroup = null;
                            DRDTO.Segment1 = null;
                            DRDTO.Segment2 = null;
                        }

                        if (ddlAssignTo.SelectedItem.Text == "Segment1")
                        {
                            DRDTO.Segment1 = ddlSegment1.Text;
                            DRDTO.CPCGroup = null;
                            DRDTO.Segment2 = null;
                            DRDTO.CustomerName = null;
                        }
                        if (ddlAssignTo.SelectedItem.Text == "Segment2")
                        {
                            DRDTO.Segment2 = ddlSegment2.Text;
                            DRDTO.CustomerName = null;
                            DRDTO.CPCGroup = null;
                            DRDTO.Segment1 = null;

                        }
                        if (ddlAssignTo.SelectedItem.Text == "CPCGroup")
                        {
                            DRDTO.CPCGroup = ddlCPCGroup.Text;
                            DRDTO.Segment1 = null;
                            DRDTO.Segment2 = null;
                            DRDTO.CustomerName = null;

                        }
                        if (ddlAssignTo.SelectedItem.Text == "ALL")
                        {
                            DRDTO.CPCGroup = null;
                            DRDTO.Segment1 = null;
                            DRDTO.Segment2 = null;
                            DRDTO.CustomerName = null;
                        }
                    }

                    DRDTO.ClaimGeneration = txtClaimGeneration.Text;
                    DRDTO.Startdate = txtStartdate.Text;

                    DRDTO.EndDate = txtEndDate.Text;
                    DRDTO.DiscountName = txtDiscountName.Text;
                    DRDTO.DealersID = Convert.ToInt32(Session["DealerID"].ToString());
                    DRDTO.ItemID = Session["ItemID"].ToString();
                    DataSet ds = DRDS.CheckData(DRDTO);
                    if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                    {
                        string ExistingStarDate = ds.Tables[0].Rows[0]["StartDate"].ToString();
                        DateTime EXStartDate = DateTime.Parse(ExistingStarDate);

                        string ExistingEndDate = ds.Tables[0].Rows[0]["EndDate"].ToString();
                        DateTime EXEndDate = DateTime.Parse(ExistingEndDate);

                        if (EXStartDate > NewStartDate)//(EXStartDate < NewStartDate)
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected START DATE which has been already Exist against this Item!!!')", true);
                            uscMsgBox1.AddMessage("You selected START DATE which has been already Exist against this Item!!!'", uscMsgBox.enmMessageType.Info);
                            return;
                        }
                        else if (NewEndDate < EXStartDate)//(NewEndDate > EXStartDate)------------------------------DONE
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected END DATE is greater than the EXISTING START DATE!!!')", true);
                            uscMsgBox1.AddMessage("You selected END DATE is greater than the EXISTING START DATE!!!", uscMsgBox.enmMessageType.Info);
                        }
                        else if (NewStartDate >= NewEndDate)//(NewEndDate > EXStartDate)
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected END DATE is greater than the EXISTING START DATE!!!')", true);
                            uscMsgBox1.AddMessage("You selected END DATE is greater than the EXISTING START DATE!!!", uscMsgBox.enmMessageType.Info);
                        }
                        else if (NewStartDate < EXStartDate)//(NewStartDate > EXStartDate)
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected START DATE is greater than the EXISTING START DATE!!!')", true);
                            uscMsgBox1.AddMessage("You selected START DATE is greater than the EXISTING START DATE!!!'", uscMsgBox.enmMessageType.Info);
                        }
                        else if (NewEndDate < EXEndDate)//(NewStartDate > EXStartDate)
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected Product Code Allready Exist!!!')", true);
                            uscMsgBox1.AddMessage("You selected Product Code Allready Exist!!!", uscMsgBox.enmMessageType.Info);
                        }
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record already exist!!!!')", true);
                        uscMsgBox1.AddMessage("Record already exist!!!!", uscMsgBox.enmMessageType.Info);
                    }

                    else
                    {
                        DataSet dsCheckExistingDate = DRDS.CheckExistingEndDate(DRDTO);
                        if (dsCheckExistingDate.Tables[0] != null && dsCheckExistingDate.Tables[0].Rows.Count > 0)
                        {
                            string ExistingEndDate1 = dsCheckExistingDate.Tables[0].Rows[0]["EndDate"].ToString();
                            DateTime ExtEndDate1 = DateTime.Parse(ExistingEndDate1);
                            if (NewEndDate < ExtEndDate1)
                            {
                                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record already exist!!!!')", true);
                                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Error);
                            }
                            else
                            {
                                if (NewEndDate < NewStartDate)//(EXStartDate < NewStartDate)
                                {
                                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Proper Date!!!')", true);
                                    uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Error);
                                    return;
                                }
                                else
                                {
                                    result = DRDS.InsertDiscount(DRDTO);

                                    if (Common.IsValidDataSet(result))
                                    {
                                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Inserted Successfully')", true);
                                        uscMsgBox1.AddMessage("Inserted Successfully", uscMsgBox.enmMessageType.Success);
                                        Session["ItemID"] = null;
                                       // ClearData();
                                        GetGridCompa();
                                    }
                                    else
                                    {
                                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error Occured')", true);
                                        uscMsgBox1.AddMessage("Some Error Occured", uscMsgBox.enmMessageType.Error);
                                        Session["ItemID"] = null;
                                       // ClearData();
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (NewEndDate < NewStartDate)//(EXStartDate < NewStartDate)
                            {
                                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Proper Date!!!')", true);
                                uscMsgBox1.AddMessage("Please Select Proper Date!!!", uscMsgBox.enmMessageType.Attention);
                                return;
                            }
                            else
                            {
                                result = DRDS.InsertDiscount(DRDTO);
                                if (Common.IsValidDataSet(result))
                                {
                                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Inserted Successfully')", true);
                                    uscMsgBox1.AddMessage("Inserted Successfully", uscMsgBox.enmMessageType.Success);
                                    Session["ItemID"] = null;
                                   // ClearData();
                                    GetGridCompa();
                                }
                                else
                                {
                                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error Occured')", true);
                                    uscMsgBox1.AddMessage("Some Error Occured", uscMsgBox.enmMessageType.Error);
                                    Session["ItemID"] = null;
                                    //ClearData();
                                }
                            }
                        }
                    }
                }
                else
                {
                    DRDTO.DiscountID = Session["DiscountID"].ToString();
                    DRDTO.DiscountBy = "1";
                    DRDTO.DiscountCategory = ddlDiscountCategory.SelectedValue.ToString();
                    //  discountmatrixmasterdto.ProductCode = ItemID;

                    if (Session["hfItemID"] != null)
                    {
                        DRDTO.ProductCode = Session["hfItemID"].ToString();
                    }
                    else
                    {
                        DRDTO.ProductCode = "";
                    }

                    DRDTO.ProductDescription = txtProductDescription.Text;
                    DRDTO.DiscountType = ddlDiscountType.SelectedValue.ToString();
                    DRDTO.DiscountValue = txtDiscountValue.Text;
                    DRDTO.AssignTo = ddlAssignTo.SelectedValue.ToString();

                    if (ddlAssignTo.SelectedItem.Text == "Customer")
                    {
                        DRDTO.CustomerName = ddlDealersCustomer.SelectedValue;


                        ddlSegment2.Enabled = false;
                        ddlCPCGroup.Enabled = false;
                        ddlSegment1.Enabled = false;
                    }

                    if (ddlAssignTo.SelectedItem.Text == "Segment1")
                    {
                        DRDTO.Segment1 = ddlSegment1.Text;

                        ddlCustomerName.Enabled = false;
                        ddlSegment2.Enabled = false;
                        ddlCPCGroup.Enabled = false;
                        // ddlSegment1.Enabled = true;
                    }
                    if (ddlAssignTo.SelectedItem.Text == "Segment2")
                    {
                        DRDTO.Segment2 = ddlSegment2.Text;

                        ddlCustomerName.Enabled = false;
                        ddlSegment1.Enabled = false;
                        ddlCPCGroup.Enabled = false;
                        // ddlSegment2.Enabled = true;

                    }
                    if (ddlAssignTo.SelectedItem.Text == "CPCGroup")
                    {
                        DRDTO.CPCGroup = ddlCPCGroup.Text;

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
                    DRDTO.ClaimGeneration = txtClaimGeneration.Text;
                    DRDTO.Startdate = txtStartdate.Text;
                    DRDTO.EndDate = txtEndDate.Text;
                    DRDTO.DiscountName = txtDiscountName.Text;

                    result12 = DRDS.UpdateDetails(DRDTO);
                    if (result12 > 0)
                    {
                       // ClearData();
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                        uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                        GetGridCompa();
                        Session.Remove("DiscountID");
                        Session.Remove("hfItemID");
                        //upRM.Update();
                    }
                    else
                    {
                        //ClearData();
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                        uscMsgBox1.AddMessage("Oops some error occured!!", uscMsgBox.enmMessageType.Error);
                        GetGridCompa();
                    }
                }

            }
        }

        private void ClearData()
        {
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
            ddlDealersCustomer.SelectedIndex = -1;
        }
    }
}