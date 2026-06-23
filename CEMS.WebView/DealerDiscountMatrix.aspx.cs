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
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class DealerDiscountMatrix : System.Web.UI.Page
    {
        DealerDiscountMatrixDTO dealerDiscountMatrixDTO = new DealerDiscountMatrixDTO();
        IDealerDiscountMatrixPresenter dealerDiscountMatrixPresenter = (new Resolver()).ResolverDealerDiscountMatrixPresenter();
        DealerDiscountMatrixDataAccess dealerDiscountMatrixDataAccess = new DealerDiscountMatrixDataAccess();
        //  public static string ItemID;

        public DateTime EXStartDate1;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Dealer Discount";
                //if (Request.QueryString["id"] != null && Convert.ToInt32(Request.QueryString["id"]) > 0)
                //{
                //    var Id = Convert.ToInt32(Request.QueryString["id"]);


                //    txtDiscountId.Text = Request.QueryString["id"].ToString();
                //    if (Id > 0)
                //    {
                //        SetDiscountMatrixData(Id);



                //        //divContact.Visible = true;
                //    }

                //}
                FillGrid();
                FillDropDown();
                ddlDiscountBy.SelectedValue = "2";
                ddlDiscountBy.Enabled = false;
                ddlDiscountCategory.SelectedValue = "2";
                ddlDiscountCategory.Enabled = false;
                AutoCompleteExtenderDescription.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            }
        }

        private void SetDiscountMatrixData(int id)
        {
            var Id1 = Convert.ToInt32(Request.QueryString["id"]);
            txtDiscountId.Text = Request.QueryString["id"].ToString();
            if (Id1 > 0)
            {
                //  FillData(Id1);
            }
            DataSet ds = dealerDiscountMatrixDataAccess.GetDiscountMatrixDetailsByID(id);

            txtDiscountId.Text = ds.Tables[0].Rows[0]["DiscountID"].ToString();
            txtDiscountName.Text = ds.Tables[0].Rows[0]["DiscountName"].ToString();
            txtProductDescription.Text = ds.Tables[0].Rows[0]["ProductDescription"].ToString();

            ddlDiscountType.SelectedValue = ds.Tables[0].Rows[0]["DiscountType"].ToString();
            txtDiscountValue.Text = ds.Tables[0].Rows[0]["DiscountValue"].ToString();
            txtStartdate.Text = ds.Tables[0].Rows[0]["Startdate"].ToString();
            txtEndDate.Text = ds.Tables[0].Rows[0]["EndDate"].ToString();
            ddlAssignTo.SelectedValue = ds.Tables[0].Rows[0]["AssignTo"].ToString();
            ddlSegment1.SelectedValue = ds.Tables[0].Rows[0]["Segment1"].ToString();
            ddlSegment2.SelectedValue = ds.Tables[0].Rows[0]["Segment2"].ToString();
            ddlCPCGroup.SelectedValue = ds.Tables[0].Rows[0]["CPCCustomerGroup"].ToString();
            txtCustName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();




        }

        private void FillData(int id1)
        {
            DataSet ds = dealerDiscountMatrixDataAccess.DiscountMatrixDetails(id1);
            if (Common.IsValidDataSet(ds))
            {
                gvDealerDiscount.DataSource = ds;
                gvDealerDiscount.DataBind();
                //gvBasicSalesPrice.UseAccessibleHeader = true;
                //gvBasicSalesPrice.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvDealerDiscount.DataSource = null;
                gvDealerDiscount.DataBind();
            }
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {
            // int DealerStateId=Convert.ToInt32();
            //DataSet dsDetails = new DataSet();
            //SqlParameter[] parameter = new SqlParameter[3];

            //parameter[0] = new SqlParameter("@prefixText", prefixText);
            //parameter[1] = new SqlParameter("@Product", null);
            //if (contextKey == "6")
            //{
            //    parameter[2] = new SqlParameter("@DealerState", contextKey);
            //}
            //else
            //{
            //    parameter[2] = new SqlParameter("@DealerState", "99");
            //}
            //dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
            //List<string> Desc = new List<string>();
            //string des;
            //foreach (DataRow row in dsDetails.Tables[0].Rows)
            //{
            //    des = row["Description"].ToString();
            //    Desc.Add(des);
            //}

            //return Desc;
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);

            parameter[2] = new SqlParameter("@DealerId", contextKey);

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetProductsForDealer", parameter);
            List<string> Desc = new List<string>();
            string des;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();
                Desc.Add(des);
            }

            return Desc;
        }

        protected void txtDiscription_TextChanged(object sender, EventArgs e)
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

        private void FillGrid()
        {

            DataSet ds1 = new DataSet();

            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            dealerDiscountMatrixDTO.dealerID = DealerID;
            ds1 = dealerDiscountMatrixPresenter.GetDiscountMatrixDetails(dealerDiscountMatrixDTO);
            if (Common.IsValidDataSet(ds1))
            {
                gvDealerDiscount.DataSource = ds1;
                gvDealerDiscount.DataBind();
                gvDealerDiscount.UseAccessibleHeader = true;
                gvDealerDiscount.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvDealerDiscount.DataSource = null;
                gvDealerDiscount.DataBind();
            }

        }

        private void FillDropDown()
        {
            DataSet ds1 = new DataSet();
            ds1 = dealerDiscountMatrixPresenter.FillDropdown();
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


        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetItems(string prefixText, int count)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetItemsForPO", parameter);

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

        protected void btnActivate_Click(object sender, EventArgs e)
        {

            CheckBox chkbox = new CheckBox();
            int Rows = gvDealerDiscount.Rows.Count;
            string DiscountIDs = "";
            Label lblDiscountID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealerDiscount.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDiscountID = (Label)gvDealerDiscount.Rows[i].FindControl("lblDiscountID");
                    DiscountIDs += lblDiscountID.Text + ",";
                }
            }
            if (DiscountIDs != "")
            {
                DiscountIDs = DiscountIDs.Remove(DiscountIDs.Length - 1, 1);
                dealerDiscountMatrixDTO.DiscountID = DiscountIDs;
                dealerDiscountMatrixDTO.status = true;
                int flag = dealerDiscountMatrixPresenter.ActivateDeactivate(dealerDiscountMatrixDTO);
                if (flag == 1)
                {

                    FillGrid();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Activated Successfully')", true);
                    uscMsgBox1.AddMessage("Activated Successfully", uscMsgBox.enmMessageType.Success);
                    FillGrid();

                }
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
            }

        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {

            CheckBox chkbox = new CheckBox();
            int Rows = gvDealerDiscount.Rows.Count;
            string DiscountIDs = "";
            Label lblDiscountID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealerDiscount.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDiscountID = (Label)gvDealerDiscount.Rows[i].FindControl("lblDiscountID");
                    DiscountIDs += lblDiscountID.Text + ",";
                }
            }
            if (DiscountIDs != "")
            {
                DiscountIDs = DiscountIDs.Remove(DiscountIDs.Length - 1, 1);
                dealerDiscountMatrixDTO.DiscountID = DiscountIDs;
                dealerDiscountMatrixDTO.status = false;
                int flag = dealerDiscountMatrixPresenter.ActivateDeactivate(dealerDiscountMatrixDTO);
                if (flag == 1)
                {

                    FillGrid();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Dectivated Successfully')", true);
                    uscMsgBox1.AddMessage("Dectivated Successfully", uscMsgBox.enmMessageType.Success);
                    FillGrid();

                }
            }
            else
            {
                uscMsgBox1.AddMessage("No Record Selected'", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
            }

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SaveDealer();
            //Response.Redirect("DealerDiscountMatrixList.aspx");
            //if (txtStartdate.Text == "")
            //{
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select Start Date!!!')", true);
            //}
            //else if (txtEndDate.Text == "")
            //{
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select End Date!!!')", true);
            //}
            //else
            //{

            //    DateTime StartDate = DateTime.Parse(txtStartdate.Text);
            //    DateTime EndDate = DateTime.Parse(txtEndDate.Text);
            //    string ProperStatDate = StartDate.ToString("yyyyMMdd");//@ProperStartDate
            //    string ProperEnDate = EndDate.ToString("yyyyMMdd");//@ProperEndDate
            //    dealerDiscountMatrixDTO.ProperStartDate = ProperStatDate;
            //    dealerDiscountMatrixDTO.ProperEndDate = ProperEnDate;
            //    //-----------------------------------------------------------------
            //    DataSet result = new DataSet();

            //    hfchkEdit.Value = "0";
            //    if (btnSubmit.Text == "Submit")
            //    {
            //        dealerDiscountMatrixDTO.Startdate = txtStartdate.Text;
            //        DateTime NewStartDate = DateTime.Parse(dealerDiscountMatrixDTO.Startdate);

            //        dealerDiscountMatrixDTO.EndDate = txtEndDate.Text + " " + "12:00:00 AM";
            //        DateTime NewEndDate = DateTime.Parse(dealerDiscountMatrixDTO.EndDate);

            //        string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            //        dealerDiscountMatrixDTO.dealerID = DealerID;

            //        dealerDiscountMatrixDTO.DiscountBy = ddlDiscountBy.SelectedValue.ToString();

            //        if (ddlDiscountBy.SelectedItem.Text == "Dealer")
            //        {
            //            dealerDiscountMatrixDTO.DiscountCategory = "Secondary";
            //        }
            //        dealerDiscountMatrixDTO.DiscountCategory = ddlDiscountCategory.SelectedValue.ToString();
            //        dealerDiscountMatrixDTO.ProductCode = ItemID;
            //        dealerDiscountMatrixDTO.ProductDescription = txtProductDescription.Text;
            //        dealerDiscountMatrixDTO.DiscountType = ddlDiscountType.SelectedValue.ToString();
            //        dealerDiscountMatrixDTO.DiscountValue = txtDiscountValue.Text;
            //        //if (ddlDiscountCategory.SelectedItem.Text == "Primary")
            //        //{
            //        dealerDiscountMatrixDTO.AssignTo = ddlAssignTo.SelectedValue.ToString();


            //        //  }
            //        //  else
            //        //  {

            //        //  }

            //        if (ddlAssignTo.SelectedItem.Text == "Customer")
            //        {
            //            dealerDiscountMatrixDTO.CustomerName = ddlCustomerName.Text;
            //            dealerDiscountMatrixDTO.CPCGroup = null;
            //            dealerDiscountMatrixDTO.Segment1 = null;
            //            dealerDiscountMatrixDTO.Segment2 = null;
            //        }

            //        if (ddlAssignTo.SelectedItem.Text == "Segment1")
            //        {
            //            dealerDiscountMatrixDTO.Segment1 = ddlSegment1.Text;
            //            dealerDiscountMatrixDTO.CPCGroup = null;
            //            dealerDiscountMatrixDTO.Segment2 = null;
            //            dealerDiscountMatrixDTO.CustomerName = null;
            //        }
            //        if (ddlAssignTo.SelectedItem.Text == "Segment2")
            //        {
            //            dealerDiscountMatrixDTO.Segment2 = ddlSegment2.Text;
            //            dealerDiscountMatrixDTO.CustomerName = null;
            //            dealerDiscountMatrixDTO.CPCGroup = null;
            //            dealerDiscountMatrixDTO.Segment1 = null;

            //        }
            //        if (ddlAssignTo.SelectedItem.Text == "CPCGroup")
            //        {
            //            dealerDiscountMatrixDTO.CPCGroup = ddlCPCGroup.Text;
            //            dealerDiscountMatrixDTO.Segment1 = null;
            //            dealerDiscountMatrixDTO.Segment2 = null;
            //            dealerDiscountMatrixDTO.CustomerName = null;

            //        }

            //        if (ddlAssignTo.SelectedItem.Text == "ALL")
            //        {
            //            dealerDiscountMatrixDTO.CPCGroup = null;
            //            dealerDiscountMatrixDTO.Segment1 = null;
            //            dealerDiscountMatrixDTO.Segment2 = null;
            //            dealerDiscountMatrixDTO.CustomerName = null;

            //        }
            //        //if(ddlAssignTo.SelectedItem.Text == "ALL")
            //        //{
            //        //    ddlCustomerName.Enabled = false;
            //        //    ddlSegment1.Enabled = false;
            //        //    ddlSegment2.Enabled = false;
            //        //    ddlCPCGroup.Enabled = false;
            //        //}
            //        // discountmatrixmasterdto.CustomerName = ddlCustomerName.SelectedValue.ToString();
            //        //   discountmatrixmasterdto.Segment1 = ddlSegment1.SelectedValue.ToString();
            //        //  discountmatrixmasterdto.Segment2 = ddlSegment2.SelectedValue.ToString();
            //        // discountmatrixmasterdto.CPCGroup = ddlCPCGroup.SelectedValue.ToString();
            //        // dealerDiscountMatrixDTO.ClaimGeneration = txtClaimGeneration.Text;
            //        dealerDiscountMatrixDTO.Startdate = txtStartdate.Text;
            //        dealerDiscountMatrixDTO.EndDate = txtEndDate.Text;
            //        dealerDiscountMatrixDTO.DiscountName = txtDiscountName.Text;

            //        dealerDiscountMatrixDTO.ItemID = Session["ItemID"].ToString();
            //        DataSet ds = dealerDiscountMatrixPresenter.CheckData(dealerDiscountMatrixDTO);
            //        if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            //        {
            //            string ExistingStarDate = ds.Tables[0].Rows[0]["StartDate"].ToString();
            //            DateTime EXStartDate = DateTime.Parse(ExistingStarDate);
            //            EXStartDate1 = EXStartDate;

            //            string ExistingEndDate = ds.Tables[0].Rows[0]["EndDate"].ToString();
            //            DateTime EXEndDate = DateTime.Parse(ExistingEndDate);

            //            if (EXStartDate > NewStartDate)//(EXStartDate < NewStartDate)
            //            {
            //                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected START DATE which has been already Exist against this Item!!!')", true);
            //                return;
            //            }
            //            else if (NewEndDate < EXStartDate)//(NewEndDate > EXStartDate)------------------------------DONE
            //            {
            //                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected END DATE is greater than the EXISTING START DATE!!!')", true);
            //            }
            //            else if (NewStartDate >= NewEndDate)//(NewEndDate > EXStartDate)
            //            {
            //                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select proper DATE!!!')", true);
            //            }
            //            else if (NewStartDate < EXStartDate)//(NewStartDate > EXStartDate)
            //            {
            //                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected START DATE is greater than the EXISTING START DATE!!!')", true);
            //            }
            //            else if (NewEndDate < EXEndDate)//(NewStartDate > EXStartDate)
            //            {
            //                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('You selected START DATE is greater than the EXISTING START DATE!!!')", true);
            //            }
            //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record already exist!!!!')", true);
            //        }

            //        else
            //        {
            //            DataSet dsCheckExistingDate = dealerDiscountMatrixPresenter.CheckExistingEndDate(dealerDiscountMatrixDTO);
            //            if (dsCheckExistingDate.Tables[0] != null && dsCheckExistingDate.Tables[0].Rows.Count > 0)
            //            {
            //                string ExistingEndDate1 = dsCheckExistingDate.Tables[0].Rows[0]["EndDate"].ToString();
            //                DateTime ExtEndDate1 = DateTime.Parse(ExistingEndDate1);
            //                if (NewEndDate < ExtEndDate1)
            //                {
            //                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record already exist!!!!')", true);
            //                }
            //                else
            //                {
            //                    if (NewEndDate < NewStartDate)//(EXStartDate < NewStartDate)
            //                    {
            //                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Proper Date!!!')", true);
            //                        return;
            //                    }
            //                    else
            //                    {
            //                        result = dealerDiscountMatrixPresenter.InsertDiscount(dealerDiscountMatrixDTO);
            //                        if (Common.IsValidDataSet(result))
            //                        {
            //                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Inserted Successfully')", true);
            //                            FillGrid();
            //                            hfchkEdit.Value = "0";

            //                            ClearData();
            //                        }
            //                        else
            //                        {
            //                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error Occured')", true);
            //                            ClearData();
            //                        }
            //                    }
            //                }
            //            }
            //            else
            //            {
            //                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record already exist!!!!')", true);
            //                if (NewEndDate < NewStartDate)//(EXStartDate < NewStartDate)
            //                {
            //                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Proper Date!!!')", true);
            //                    return;
            //                }

            //                else
            //                {
            //                    result = dealerDiscountMatrixPresenter.InsertDiscount(dealerDiscountMatrixDTO);
            //                    if (Common.IsValidDataSet(result))
            //                    {
            //                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Inserted Successfully')", true);
            //                        ClearData();
            //                        FillGrid();
            //                    }
            //                    else
            //                    {
            //                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error Occured')", true);
            //                        ClearData();
            //                    }
            //                }
            //            }
            //        }
            //    }
            //    else
            //    {
            //        dealerDiscountMatrixDTO.Startdate = txtStartdate.Text;
            //        DateTime NewStartDate1 = DateTime.Parse(dealerDiscountMatrixDTO.Startdate);

            //        dealerDiscountMatrixDTO.EndDate = txtEndDate.Text;
            //        DateTime NewEndDate1 = DateTime.Parse(dealerDiscountMatrixDTO.EndDate);
            //        if (NewStartDate1 >= NewEndDate1)//(NewEndDate > EXStartDate)
            //        {
            //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select proper DATE!!!')", true);
            //        }
            //        else
            //        {
            //            dealerDiscountMatrixDTO.DiscountID = Session["DiscountID"].ToString();
            //            dealerDiscountMatrixDTO.DiscountBy = ddlDiscountBy.SelectedValue.ToString(); ;
            //            dealerDiscountMatrixDTO.DiscountCategory = ddlDiscountCategory.SelectedValue.ToString();
            //            //  discountmatrixmasterdto.ProductCode = ItemID;

            //            if (Session["hfItemID"] != null)
            //            {
            //                dealerDiscountMatrixDTO.ProductCode = Session["hfItemID"].ToString();
            //            }
            //            else
            //            {
            //                dealerDiscountMatrixDTO.ProductCode = "";
            //            }

            //            dealerDiscountMatrixDTO.ProductDescription = txtProductDescription.Text;
            //            dealerDiscountMatrixDTO.DiscountType = ddlDiscountType.SelectedValue.ToString();
            //            dealerDiscountMatrixDTO.DiscountValue = txtDiscountValue.Text;
            //            dealerDiscountMatrixDTO.AssignTo = ddlAssignTo.SelectedValue.ToString();
            //            // discountmatrixmasterdto.AssignmentValue = txtAssignmentValue.Text;
            //            //discountmatrixmasterdto.CustomerName = ddlCustomerName.SelectedValue.ToString();
            //            //discountmatrixmasterdto.Segment1 = ddlSegment1.SelectedValue.ToString();
            //            //discountmatrixmasterdto.Segment2 = ddlSegment2.SelectedValue.ToString();
            //            //discountmatrixmasterdto.CPCGroup = ddlCPCGroup.SelectedValue.ToString();

            //            if (ddlAssignTo.SelectedItem.Text == "Customer")
            //            {
            //                dealerDiscountMatrixDTO.CustomerName = ddlCustomerName.Text;
            //                // discountmatrixmasterdto.CPCGroup = null;
            //                // discountmatrixmasterdto.Segment1 = null;
            //                // discountmatrixmasterdto.Segment2 = null;

            //                ddlSegment2.Enabled = false;
            //                ddlCPCGroup.Enabled = false;
            //                ddlSegment1.Enabled = false;
            //            }

            //            if (ddlAssignTo.SelectedItem.Text == "Segment1")
            //            {
            //                dealerDiscountMatrixDTO.Segment1 = ddlSegment1.Text;
            //                // discountmatrixmasterdto.CPCGroup = null;
            //                // discountmatrixmasterdto.Segment2 = null;
            //                //   discountmatrixmasterdto.CustomerName = null;

            //                ddlCustomerName.Enabled = false;
            //                ddlSegment2.Enabled = false;
            //                ddlCPCGroup.Enabled = false;
            //                // ddlSegment1.Enabled = true;
            //            }
            //            if (ddlAssignTo.SelectedItem.Text == "Segment2")
            //            {
            //                dealerDiscountMatrixDTO.Segment2 = ddlSegment2.Text;
            //                // discountmatrixmasterdto.CustomerName = null;
            //                //  discountmatrixmasterdto.CPCGroup = null;
            //                // discountmatrixmasterdto.Segment1 = null;

            //                ddlCustomerName.Enabled = false;
            //                ddlSegment1.Enabled = false;
            //                ddlCPCGroup.Enabled = false;
            //                // ddlSegment2.Enabled = true;

            //            }
            //            if (ddlAssignTo.SelectedItem.Text == "CPCGroup")
            //            {
            //                dealerDiscountMatrixDTO.CPCGroup = ddlCPCGroup.Text;
            //                //  discountmatrixmasterdto.Segment1 = null;
            //                //  discountmatrixmasterdto.Segment2 = null;
            //                // discountmatrixmasterdto.CustomerName = null;

            //                ddlCustomerName.Enabled = false;
            //                ddlSegment1.Enabled = false;
            //                ddlSegment2.Enabled = false;

            //            }
            //            if (ddlAssignTo.SelectedItem.Text == "ALL")
            //            {
            //                ddlSegment2.Enabled = false;
            //                ddlSegment1.Enabled = false;
            //                ddlCustomerName.Enabled = false;
            //                ddlCPCGroup.Enabled = false;
            //            }


            //            //   dealerDiscountMatrixDTO.ClaimGeneration = txtClaimGeneration.Text;
            //            dealerDiscountMatrixDTO.Startdate = txtStartdate.Text;
            //            dealerDiscountMatrixDTO.EndDate = txtEndDate.Text;
            //            dealerDiscountMatrixDTO.DiscountName = txtDiscountName.Text;

            //        int    result1 = dealerDiscountMatrixPresenter.UpdateDetails(dealerDiscountMatrixDTO);
            //        }
            //    }
            //    if (Common.IsValidDataSet(result))
            //    {
            //        ClearData();
            //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
            //        FillGrid();
            //        btnSubmit.Text = "Submit";
            //        hfchkEdit.Value = "0";
            //        Session.Remove("DiscountID");
            //        Session.Remove("hfItemID");

            //    }
            //    else
            //    {
            //        ClearData();
            //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
            //        FillGrid();
            //    }
            //}
        }

        private void SaveDealer()
        {

            if (txtStartdate.Text == "")
            {
                uscMsgBox1.AddMessage("Please select Start Date!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select Start Date!!!')", true);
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
                dealerDiscountMatrixDTO.ProperStartDate = ProperStatDate;
                dealerDiscountMatrixDTO.ProperEndDate = ProperEnDate;
                //-----------------------------------------------------------------
                DataSet result = new DataSet();

                hfchkEdit.Value = "0";
                if (btnSubmit.Text == "Submit")
                {
                    dealerDiscountMatrixDTO.Startdate = txtStartdate.Text;
                    DateTime NewStartDate = DateTime.Parse(dealerDiscountMatrixDTO.Startdate);

                    dealerDiscountMatrixDTO.EndDate = txtEndDate.Text + " " + "12:00:00 AM";
                    DateTime NewEndDate = DateTime.Parse(dealerDiscountMatrixDTO.EndDate);

                    string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                    dealerDiscountMatrixDTO.dealerID = DealerID;

                    dealerDiscountMatrixDTO.DiscountBy = "2";

                    if (ddlDiscountBy.SelectedItem.Text == "Dealer")
                    {
                        dealerDiscountMatrixDTO.DiscountCategory = "2";
                    }
                    dealerDiscountMatrixDTO.DiscountCategory = "2";
                    if (Session["ItemID"] != null)
                    {
                        dealerDiscountMatrixDTO.ProductCode = Session["ItemID"].ToString();
                    }
                    dealerDiscountMatrixDTO.ProductDescription = txtProductDescription.Text;
                    dealerDiscountMatrixDTO.DiscountType = ddlDiscountType.SelectedValue.ToString();
                    dealerDiscountMatrixDTO.DiscountValue = txtDiscountValue.Text;

                    dealerDiscountMatrixDTO.AssignTo = ddlAssignTo.SelectedValue.ToString();

                    if (ddlAssignTo.SelectedItem.Text == "Customer")
                    {
                        dealerDiscountMatrixDTO.CustomerName = hfCustomerId.Value;//txtCustName.Text;
                        dealerDiscountMatrixDTO.CPCGroup = null;
                        dealerDiscountMatrixDTO.Segment1 = null;
                        dealerDiscountMatrixDTO.Segment2 = null;
                    }

                    if (ddlAssignTo.SelectedItem.Text == "Segment1")
                    {
                        dealerDiscountMatrixDTO.Segment1 = ddlSegment1.Text;
                        dealerDiscountMatrixDTO.CPCGroup = null;
                        dealerDiscountMatrixDTO.Segment2 = null;
                        dealerDiscountMatrixDTO.CustomerName = null;
                    }
                    if (ddlAssignTo.SelectedItem.Text == "Segment2")
                    {
                        dealerDiscountMatrixDTO.Segment2 = ddlSegment2.Text;
                        dealerDiscountMatrixDTO.CustomerName = null;
                        dealerDiscountMatrixDTO.CPCGroup = null;
                        dealerDiscountMatrixDTO.Segment1 = null;

                    }
                    if (ddlAssignTo.SelectedItem.Text == "CPCGroup")
                    {
                        dealerDiscountMatrixDTO.CPCGroup = ddlCPCGroup.Text;
                        dealerDiscountMatrixDTO.Segment1 = null;
                        dealerDiscountMatrixDTO.Segment2 = null;
                        dealerDiscountMatrixDTO.CustomerName = null;

                    }

                    if (ddlAssignTo.SelectedItem.Text == "ALL")
                    {
                        dealerDiscountMatrixDTO.CPCGroup = null;
                        dealerDiscountMatrixDTO.Segment1 = null;
                        dealerDiscountMatrixDTO.Segment2 = null;
                        dealerDiscountMatrixDTO.CustomerName = null;

                    }
                    //if(ddlAssignTo.SelectedItem.Text == "ALL")
                    //{
                    //    ddlCustomerName.Enabled = false;
                    //    ddlSegment1.Enabled = false;
                    //    ddlSegment2.Enabled = false;
                    //    ddlCPCGroup.Enabled = false;
                    //}
                    // discountmatrixmasterdto.CustomerName = ddlCustomerName.SelectedValue.ToString();
                    //   discountmatrixmasterdto.Segment1 = ddlSegment1.SelectedValue.ToString();
                    //  discountmatrixmasterdto.Segment2 = ddlSegment2.SelectedValue.ToString();
                    // discountmatrixmasterdto.CPCGroup = ddlCPCGroup.SelectedValue.ToString();
                    // dealerDiscountMatrixDTO.ClaimGeneration = txtClaimGeneration.Text;
                    dealerDiscountMatrixDTO.Startdate = txtStartdate.Text;
                    dealerDiscountMatrixDTO.EndDate = txtEndDate.Text;
                    dealerDiscountMatrixDTO.DiscountName = txtDiscountName.Text;
                    if (Session["ItemID"] != null)
                    {
                        dealerDiscountMatrixDTO.ItemID = Session["ItemID"].ToString();
                    }
                    DataSet ds = dealerDiscountMatrixPresenter.CheckData(dealerDiscountMatrixDTO);
                    if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                    {
                        string ExistingStarDate = ds.Tables[0].Rows[0]["StartDate"].ToString();
                        DateTime EXStartDate = DateTime.Parse(ExistingStarDate);
                        EXStartDate1 = EXStartDate;

                        string ExistingEndDate = ds.Tables[0].Rows[0]["EndDate"].ToString();
                        DateTime EXEndDate = DateTime.Parse(ExistingEndDate);

                        if (EXStartDate > NewStartDate)//(EXStartDate < NewStartDate)
                        {

                            uscMsgBox1.AddMessage("You selected START DATE which has been already Exist against this Item!!!", uscMsgBox.enmMessageType.Attention);
                            return;
                        }
                        else if (NewEndDate < EXStartDate)//(NewEndDate > EXStartDate)------------------------------DONE
                        {

                            uscMsgBox1.AddMessage("You selected END DATE is greater than the EXISTING START DATE!!!", uscMsgBox.enmMessageType.Attention);
                        }
                        else if (NewStartDate >= NewEndDate)//(NewEndDate > EXStartDate)
                        {

                            uscMsgBox1.AddMessage("Please select proper DATE!!!", uscMsgBox.enmMessageType.Attention);
                        }
                        else if (NewStartDate < EXStartDate)//(NewStartDate > EXStartDate)
                        {

                            uscMsgBox1.AddMessage("You selected START DATE is greater than the EXISTING START DATE!!!", uscMsgBox.enmMessageType.Attention);
                        }
                        else if (NewEndDate < EXEndDate)//(NewStartDate > EXStartDate)
                        {
                            uscMsgBox1.AddMessage("You selected START DATE is greater than the EXISTING START DATE!!!", uscMsgBox.enmMessageType.Attention);
                        }

                        uscMsgBox1.AddMessage("Record already exist!!!!", uscMsgBox.enmMessageType.Attention);
                    }

                    else
                    {
                        DataSet dsCheckExistingDate = dealerDiscountMatrixPresenter.CheckExistingEndDate(dealerDiscountMatrixDTO);
                        if (dsCheckExistingDate.Tables[0] != null && dsCheckExistingDate.Tables[0].Rows.Count > 0)
                        {
                            string ExistingEndDate1 = dsCheckExistingDate.Tables[0].Rows[0]["EndDate"].ToString();
                            DateTime ExtEndDate1 = DateTime.Parse(ExistingEndDate1);
                            if (NewEndDate < ExtEndDate1)
                            {
                                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record already exist!!!!')", true);
                                uscMsgBox1.AddMessage("Record already exist!!!!", uscMsgBox.enmMessageType.Info);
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
                                    result = dealerDiscountMatrixPresenter.InsertDiscount(dealerDiscountMatrixDTO);
                                    if (Common.IsValidDataSet(result))
                                    {
                                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Inserted Successfully')", true);
                                        uscMsgBox1.AddMessage("Inserted Successfully", uscMsgBox.enmMessageType.Success);
                                        FillGrid();
                                        hfchkEdit.Value = "0";

                                        ClearData();
                                    }
                                    else
                                    {
                                        uscMsgBox1.AddMessage("Some Error Occured", uscMsgBox.enmMessageType.Error);
                                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error Occured')", true);
                                        ClearData();
                                    }
                                }
                            }
                        }
                        else
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record already exist!!!!')", true);
                            if (NewEndDate < NewStartDate)//(EXStartDate < NewStartDate)
                            {
                                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Proper Date!!!')", true);
                                uscMsgBox1.AddMessage("Please Select Proper Date!!!", uscMsgBox.enmMessageType.Attention);
                                return;
                            }

                            else
                            {
                                result = dealerDiscountMatrixPresenter.InsertDiscount(dealerDiscountMatrixDTO);
                                if (Common.IsValidDataSet(result))
                                {
                                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Inserted Successfully')", true);
                                    uscMsgBox1.AddMessage("Inserted Successfully", uscMsgBox.enmMessageType.Success);
                                    ClearData();
                                    FillGrid();
                                }
                                else
                                {
                                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error Occured')", true);
                                    uscMsgBox1.AddMessage("Some Error Occured", uscMsgBox.enmMessageType.Error);
                                    ClearData();
                                }
                            }
                        }
                    }
                }
                else
                {
                    dealerDiscountMatrixDTO.Startdate = txtStartdate.Text;
                    DateTime NewStartDate1 = DateTime.Parse(dealerDiscountMatrixDTO.Startdate);

                    dealerDiscountMatrixDTO.EndDate = txtEndDate.Text;
                    DateTime NewEndDate1 = DateTime.Parse(dealerDiscountMatrixDTO.EndDate);
                    if (NewStartDate1 >= NewEndDate1)//(NewEndDate > EXStartDate)
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select proper DATE!!!')", true);
                        uscMsgBox1.AddMessage("Please select proper DATE!!!", uscMsgBox.enmMessageType.Attention);
                    }
                    else
                    {
                        dealerDiscountMatrixDTO.DiscountID = Session["DiscountID"].ToString();
                        dealerDiscountMatrixDTO.DiscountBy = "2";
                        dealerDiscountMatrixDTO.DiscountCategory = "2";
                        //  discountmatrixmasterdto.ProductCode = ItemID;

                        if (Session["hfItemID"] != null)
                        {
                            dealerDiscountMatrixDTO.ProductCode = Session["hfItemID"].ToString();
                        }
                        else
                        {
                            dealerDiscountMatrixDTO.ProductCode = "";
                        }

                        dealerDiscountMatrixDTO.ProductDescription = txtProductDescription.Text;
                        dealerDiscountMatrixDTO.DiscountType = ddlDiscountType.SelectedValue.ToString();
                        dealerDiscountMatrixDTO.DiscountValue = txtDiscountValue.Text;
                        dealerDiscountMatrixDTO.AssignTo = ddlAssignTo.SelectedValue.ToString();
                        // discountmatrixmasterdto.AssignmentValue = txtAssignmentValue.Text;
                        //discountmatrixmasterdto.CustomerName = ddlCustomerName.SelectedValue.ToString();
                        //discountmatrixmasterdto.Segment1 = ddlSegment1.SelectedValue.ToString();
                        //discountmatrixmasterdto.Segment2 = ddlSegment2.SelectedValue.ToString();
                        //discountmatrixmasterdto.CPCGroup = ddlCPCGroup.SelectedValue.ToString();

                        if (ddlAssignTo.SelectedItem.Text == "Customer")
                        {
                            dealerDiscountMatrixDTO.CustomerName = hfCustomerId.Value;
                            // discountmatrixmasterdto.CPCGroup = null;
                            // discountmatrixmasterdto.Segment1 = null;
                            // discountmatrixmasterdto.Segment2 = null;

                            ddlSegment2.Enabled = false;
                            ddlCPCGroup.Enabled = false;
                            ddlSegment1.Enabled = false;
                        }

                        if (ddlAssignTo.SelectedItem.Text == "Segment1")
                        {
                            dealerDiscountMatrixDTO.Segment1 = ddlSegment1.Text;
                            // discountmatrixmasterdto.CPCGroup = null;
                            // discountmatrixmasterdto.Segment2 = null;
                            //   discountmatrixmasterdto.CustomerName = null;

                            txtCustName.Enabled = false;
                            ddlSegment2.Enabled = false;
                            ddlCPCGroup.Enabled = false;
                            // ddlSegment1.Enabled = true;
                        }
                        if (ddlAssignTo.SelectedItem.Text == "Segment2")
                        {
                            dealerDiscountMatrixDTO.Segment2 = ddlSegment2.Text;
                            // discountmatrixmasterdto.CustomerName = null;
                            //  discountmatrixmasterdto.CPCGroup = null;
                            // discountmatrixmasterdto.Segment1 = null;

                            txtCustName.Enabled = false;
                            ddlSegment1.Enabled = false;
                            ddlCPCGroup.Enabled = false;
                            // ddlSegment2.Enabled = true;

                        }
                        if (ddlAssignTo.SelectedItem.Text == "CPCGroup")
                        {
                            dealerDiscountMatrixDTO.CPCGroup = ddlCPCGroup.Text;
                            //  discountmatrixmasterdto.Segment1 = null;
                            //  discountmatrixmasterdto.Segment2 = null;
                            // discountmatrixmasterdto.CustomerName = null;

                            txtCustName.Enabled = false;
                            ddlSegment1.Enabled = false;
                            ddlSegment2.Enabled = false;

                        }
                        if (ddlAssignTo.SelectedItem.Text == "ALL")
                        {
                            ddlSegment2.Enabled = false;
                            ddlSegment1.Enabled = false;
                            txtCustName.Enabled = false;
                            ddlCPCGroup.Enabled = false;
                        }


                        //   dealerDiscountMatrixDTO.ClaimGeneration = txtClaimGeneration.Text;
                        dealerDiscountMatrixDTO.Startdate = txtStartdate.Text;
                        dealerDiscountMatrixDTO.EndDate = txtEndDate.Text;
                        dealerDiscountMatrixDTO.DiscountName = txtDiscountName.Text;

                        int result1 = dealerDiscountMatrixPresenter.UpdateDetails(dealerDiscountMatrixDTO);

                        if (result1 > 0)
                        {
                            ClearData();
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                            uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                            FillGrid();
                            btnSubmit.Text = "Submit";
                            hfchkEdit.Value = "0";
                            Session.Remove("DiscountID");
                            Session.Remove("hfItemID");
                        }
                        else
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error Occured')", true);
                            uscMsgBox1.AddMessage("Some Error Occured", uscMsgBox.enmMessageType.Error);
                            ClearData();
                        }

                    }
                }
                //if (Common.IsValidDataSet(result))
                //{
                //    ClearData();
                //    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                //    uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Attention);
                //    FillGrid();
                //    btnSubmit.Text = "Submit";
                //    hfchkEdit.Value = "0";
                //    Session.Remove("DiscountID");
                //    Session.Remove("hfItemID");

                //}
                //else
                //{
                //    ClearData();
                //    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Attention);
                //    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                //    FillGrid();
                //}
            }
        }

        private void ClearData()
        {

            // ddlDiscountCategory.SelectedIndex = -1;
            txtProductCode.Text = "";
            txtProductDescription.Text = "";
            txtDiscountName.Text = "";
            ddlDiscountType.SelectedIndex = -1;
            txtDiscountValue.Text = "";
            ddlAssignTo.SelectedIndex = -1;
            txtCustName.Text = "";
            ddlSegment1.SelectedIndex = -1;
            ddlSegment2.SelectedIndex = -1;
            ddlCPCGroup.SelectedIndex = -1;
            txtStartdate.Text = "";
            txtEndDate.Text = "";
        }

        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            DataSet dsDetails = AutoComplete.FetchAutoComplete(null, txtProductCode.Text.Replace("'", "''"), "Proc_CEMSRevamp_GetItemsForPO");
            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0)
            {
                string ItemID = dt.Rows[0]["ModelID"].ToString();
                Session["ItemID"] = ItemID;
                txtProductDescription.Text = dt.Rows[0]["ProductDescription"].ToString();
            }
        }

        protected void ddlDiscountBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlDiscountBy.SelectedValue.ToString() == "2")
            {
                try
                {
                    ddlDiscountCategory.SelectedValue = "2";
                }
                catch
                {

                }
                ddlDiscountCategory.Enabled = false;
                //if (ddlDiscountCategory.SelectedValue.ToString() == "2")
                //{
                //    txtClaimGeneration.Text = "Yes";
                //}
            }
            //  String sqlQuery = "select SM.StateId,StateName From StateMast SM,CityMast CM where CM.StateId=SM.StateId AND CM.CItyId='" + Convert.ToInt16(DdlCity.SelectedValue.ToString()) + "'";

            // ddlDiscountCategory.DataSource = cls.Select(sqlQuery);
            // ddlDiscountCategory.DataTextField = "DiscountCategory";
            // ddlDiscountCategory.DataValueField = "DiscountCategoryID";
        }

        protected void ddlDiscountCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlDiscountCategory.SelectedValue.ToString() == "1")
            {
                ddlAssignTo.Enabled = false;
                txtCustName.Enabled = false;
                ddlSegment2.Enabled = false;
                ddlSegment1.Enabled = false;
                ddlCPCGroup.Enabled = false;

            }

            if (ddlDiscountCategory.SelectedValue.ToString() == "2")
            {
                ddlAssignTo.Enabled = true;
            }
        }

        protected void gvDiscount_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);
                Label lblProductDiscription = (Label)gvDealerDiscount.Rows[RowIndex].FindControl("lblProductDiscription");
                Label lblDiscountID = (Label)gvDealerDiscount.Rows[RowIndex].FindControl("lblDiscountID");
                if (lblProductDiscription.Text == "")
                {
                    Response.Redirect("DealerDiscountToCustomer.aspx?id=" + lblDiscountID.Text);
                }
                else
                {


                    HiddenField hfDiscountBy = (HiddenField)gvDealerDiscount.Rows[RowIndex].FindControl("hfDiscountBy");
                    HiddenField hfDiscountCategory = (HiddenField)gvDealerDiscount.Rows[RowIndex].FindControl("hfDiscountCategory");
                    HiddenField hfItemID = (HiddenField)gvDealerDiscount.Rows[RowIndex].FindControl("hfItemID");
                    Label lblProductCode = (Label)gvDealerDiscount.Rows[RowIndex].FindControl("lblProductCode");

                    HiddenField hfDiscountType = (HiddenField)gvDealerDiscount.Rows[RowIndex].FindControl("hfDiscountType");
                    Label lblDiscountValue = (Label)gvDealerDiscount.Rows[RowIndex].FindControl("lblDiscountValue");
                    HiddenField hfAssignTo = (HiddenField)gvDealerDiscount.Rows[RowIndex].FindControl("hfAssignTo");
                    Label lblAssignmentValue = (Label)gvDealerDiscount.Rows[RowIndex].FindControl("lblAssignmentValue");
                    Label lblClaimGeneration = (Label)gvDealerDiscount.Rows[RowIndex].FindControl("lblClaimGeneration");
                    Label lblStartdate = (Label)gvDealerDiscount.Rows[RowIndex].FindControl("lblStartdate");
                    Label lblEndDate = (Label)gvDealerDiscount.Rows[RowIndex].FindControl("lblEndDate");
                    Label lblDiscountName = (Label)gvDealerDiscount.Rows[RowIndex].FindControl("lblDiscountName");


                    Session["hfItemID"] = hfItemID.Value;
                    Session["DiscountID"] = lblDiscountID.Text;

                    try
                    {
                        ddlDiscountBy.SelectedValue = hfDiscountBy.Value;
                    }

                    catch
                    {
                    }

                    try
                    {
                        ddlDiscountCategory.SelectedValue = hfDiscountCategory.Value;
                    }

                    catch
                    {
                    }

                    try
                    {
                        ddlDiscountType.SelectedValue = hfDiscountType.Value;
                    }


                    catch
                    {
                    }
                    try
                    {
                        ddlAssignTo.SelectedValue = hfAssignTo.Value;
                    }

                    catch
                    {
                    }
                    //  txtName.Text = lblDiscountID.Text;
                    txtProductCode.Text = lblProductCode.Text;
                    txtProductDescription.Text = lblProductDiscription.Text;
                    txtDiscountValue.Text = lblDiscountValue.Text;


                    //txtAssignmentValue.Text = lblAssignmentValue.Text;
                    //   txtClaimGeneration.Text = lblClaimGeneration.Text;
                    txtStartdate.Text = lblStartdate.Text;
                    txtEndDate.Text = lblEndDate.Text;
                    txtDiscountName.Text = lblDiscountName.Text;

                    ddlDiscountBy.Enabled = false;
                    ddlDiscountCategory.Enabled = false;
                    ddlDiscountType.Enabled = false;
                    ddlAssignTo.Enabled = false;
                    txtProductCode.Enabled = false;
                    txtProductDescription.Enabled = false;
                    txtDiscountValue.Enabled = false;

                    txtStartdate.Enabled = false;
                    txtCustName.Enabled = false;
                    ddlSegment2.Enabled = false;
                    ddlSegment1.Enabled = false;
                    ddlCPCGroup.Enabled = false;
                    txtDiscountName.Enabled = false;

                    btnSubmit.Text = "Update";
                }

            }
        }

        protected void ddlAssignTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlAssignTo.SelectedItem.Text == "Segment1")
            {
                txtCustName.Enabled = false;
                ddlSegment2.Enabled = false;
                ddlCPCGroup.Enabled = false;
                ddlSegment1.Enabled = true;
            }

            if (ddlAssignTo.SelectedItem.Text == "Segment2")
            {
                txtCustName.Enabled = false;
                ddlSegment1.Enabled = false;
                ddlCPCGroup.Enabled = false;
                ddlSegment2.Enabled = true;
            }

            if (ddlAssignTo.SelectedItem.Text == "Customer")
            {
                ddlSegment2.Enabled = false;
                ddlSegment1.Enabled = false;
                ddlCPCGroup.Enabled = false;
                txtCustName.Enabled = true;
            }

            if (ddlAssignTo.SelectedItem.Text == "CPCGroup")
            {
                ddlSegment2.Enabled = false;
                ddlSegment1.Enabled = false;
                txtCustName.Enabled = false;
                ddlCPCGroup.Enabled = true;
            }
            if (ddlAssignTo.SelectedItem.Text == "ALL")
            {
                txtCustName.Enabled = false;
                ddlSegment1.Enabled = false;
                ddlSegment2.Enabled = false;
                ddlCPCGroup.Enabled = false;
            }
        }

        protected void btnHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("DealerDiscountMatrixList.aspx");
        }
        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {

            //DataSet dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "Proc_CEMSRevamp_GetCustomersForSO");
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);

            List<string> customers = new List<string>();

            string CName;
            String Cid;
            string Html = "";

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                CName = row["CustomerName"].ToString();
                Cid = row["CustomerId"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());
                //CName = row["CustomerName"].ToString();
                customers.Add(item);
            }

            return customers;
        }

        protected void txtCustName_TextChanged(object sender, EventArgs e)
        {
            resetCustomerDetails();
            DataSet dsDetails = new DataSet();
            string CustId = hfCustomerId.Value;
            string contextKey = Session["DealerID"].ToString();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@selectDetails", CustId);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);


            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0)
            {

                txtCustName.Text = dt.Rows[0]["CustomerName"].ToString();

                Session["CustomerID"] = dt.Rows[0]["CustomerID"].ToString();



            }

            else
            {

                Session.Remove("CustomerID");

            }


        }

        private void resetCustomerDetails()
        {

            Session.Remove("CustomerID");


        }

        protected void imgHelp_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "DealerDiscountMatrixHelp.aspx"));
        }
    }
}

