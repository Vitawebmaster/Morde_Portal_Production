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
    public partial class DiscountMatrixMaster : System.Web.UI.Page
    {
        DiscountMatrixMasterDTO discountmatrixmasterdto = new DiscountMatrixMasterDTO();
        IDiscountMatrixMasterPresenter discountmatrixmasterpresenter = (new Resolver()).ResolverDiscountMatrixMasterPresenter();
        DiscountMatrixMasterDataAccess discountMatrixMasterDataAccess = new DiscountMatrixMasterDataAccess();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "MFPL Discount Matrix";
                Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();

               

                // DealerID = Convert.ToInt32(Session["DealerID"].ToString());
                //if (Request.QueryString["id"] != null && Convert.ToInt32(Request.QueryString["id"]) > 0)
                //{
                //    var Id = Convert.ToInt32(Request.QueryString["id"]);


                //    txtDiscountId.Text = Request.QueryString["id"].ToString();
                //    if (Id > 0)
                //    {
                //        SetMFPLDiscountMatrixData(Id);



                //        //divContact.Visible = true;
                //    }

                //}
                FillGrid();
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
            
            ds = discountMatrixMasterDataAccess.CompleteDiscountRequest_secondary(dRID);
            if (ds.Tables[0].Rows.Count>0 && ds!=null)
            {
                
                txtDiscountName.Text = ds.Tables[0].Rows[0]["DiscountName"].ToString();
                txtProductDescription.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                txtProductCode.Text= ds.Tables[0].Rows[0]["ItemNo"].ToString();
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
                ddlCustomerName.SelectedValue= ds.Tables[0].Rows[0]["DealerId"].ToString();

                int DealersID = Convert.ToInt32(ddlCustomerName.SelectedValue);
                discountmatrixmasterdto.DealersID = DealersID;
                DataSet ds1 = new DataSet();
                ds1 = discountMatrixMasterDataAccess.FillDealersCustomerDropdown(discountmatrixmasterdto);
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    ddlDealersCustomer.DataSource = ds1.Tables[0];
                    ddlDealersCustomer.DataTextField = "CustomerName";
                    ddlDealersCustomer.DataValueField = "CustomerID";
                    ddlDealersCustomer.DataBind();
                }


                ddlDealersCustomer.SelectedValue = ds.Tables[0].Rows[0]["CustomerID"].ToString();
            }
        }

        private void SetMFPLDiscountMatrixData(int id)
        {
            var Id1 = Convert.ToInt32(Request.QueryString["id"]);
            txtDiscountId.Text = Request.QueryString["id"].ToString();
            if (Id1 > 0)
            {
                FillData(Id1);
            }
            DataSet ds = discountMatrixMasterDataAccess.GetMFPLDiscountMatrixDetailsByID(id);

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
            ddlCustomerName.SelectedValue = ds.Tables[0].Rows[0]["CustomerName"].ToString();
        }

        private void FillData(int id1)
        {
            DataSet ds = discountMatrixMasterDataAccess.MFPLDiscountMatrixDetails(id1);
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
                ds1 = discountmatrixmasterpresenter.GetDiscountMatrixDetails();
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
        private void FillDropDown()
        {
            DataSet ds1 = new DataSet();
            ds1 = discountmatrixmasterpresenter.FillDropdown();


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

        //------------------------------



        protected void btnActivate_Click(object sender, EventArgs e)
        {

            CheckBox chkbox = new CheckBox();
            int Rows = gvDiscount.Rows.Count;
            string DiscountIDs = "";
            Label lblDiscountID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDiscount.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDiscountID = (Label)gvDiscount.Rows[i].FindControl("lblDiscountID");
                    DiscountIDs += lblDiscountID.Text + ",";
                }
            }
            if (DiscountIDs != "")
            {
                DiscountIDs = DiscountIDs.Remove(DiscountIDs.Length - 1, 1);
                discountmatrixmasterdto.DiscountID = DiscountIDs;
                discountmatrixmasterdto.status = true;
                int flag = discountmatrixmasterpresenter.ActivateDeactivate(discountmatrixmasterdto);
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
                uscMsgBox1.AddMessage("No Record Selected'", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
            }

        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {

            CheckBox chkbox = new CheckBox();
            int Rows = gvDiscount.Rows.Count;
            string DiscountIDs = "";
            Label lblDiscountID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDiscount.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDiscountID = (Label)gvDiscount.Rows[i].FindControl("lblDiscountID");
                    DiscountIDs += lblDiscountID.Text + ",";
                }
            }
            if (DiscountIDs != "")
            {
                DiscountIDs = DiscountIDs.Remove(DiscountIDs.Length - 1, 1);
                discountmatrixmasterdto.DiscountID = DiscountIDs;
                discountmatrixmasterdto.status = false;
                int flag = discountmatrixmasterpresenter.ActivateDeactivate(discountmatrixmasterdto);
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

                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
            }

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
                discountmatrixmasterdto.ProperStartDate = ProperStatDate;
                discountmatrixmasterdto.ProperEndDate = ProperEnDate;

                //----------------
                DataSet result = new DataSet();
                hfchkEdit.Value = "0";
                if (btnSubmit.Text == "Submit")
                {
                    discountmatrixmasterdto.Startdate = txtStartdate.Text + " " + "12:00:00 AM";
                    DateTime NewStartDate = DateTime.Parse(discountmatrixmasterdto.Startdate);

                    discountmatrixmasterdto.EndDate = txtEndDate.Text + " " + "12:00:00 AM";
                    DateTime NewEndDate = DateTime.Parse(discountmatrixmasterdto.EndDate);

                    discountmatrixmasterdto.DiscountBy = "1";

                    discountmatrixmasterdto.DiscountCategory = ddlDiscountCategory.SelectedValue.ToString();
                    discountmatrixmasterdto.ProductCode = Session["ItemID"].ToString();
                    discountmatrixmasterdto.ProductDescription = txtProductDescription.Text;
                    discountmatrixmasterdto.DiscountType = ddlDiscountType.SelectedValue.ToString();
                    discountmatrixmasterdto.DiscountValue = txtDiscountValue.Text;
                    discountmatrixmasterdto.DealersCustomerID = Convert.ToInt32(ddlDealersCustomer.SelectedValue.ToString());
                    discountmatrixmasterdto.DealersID = Convert.ToInt32(Session["DealerID"].ToString());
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
                            discountmatrixmasterdto.AssignTo = "1";
                            discountmatrixmasterdto.CustomerName = ddlDealersCustomer.SelectedValue;
                        }
                    }
                    else
                    {
                        discountmatrixmasterdto.AssignTo = ddlAssignTo.SelectedValue.ToString();
                        if (ddlAssignTo.SelectedItem.Text == "Customer")
                        {
                            discountmatrixmasterdto.CustomerName = ddlDealersCustomer.SelectedValue;
                            discountmatrixmasterdto.CPCGroup = null;
                            discountmatrixmasterdto.Segment1 = null;
                            discountmatrixmasterdto.Segment2 = null;
                        }

                        if (ddlAssignTo.SelectedItem.Text == "Segment1")
                        {
                            discountmatrixmasterdto.Segment1 = ddlSegment1.Text;
                            discountmatrixmasterdto.CPCGroup = null;
                            discountmatrixmasterdto.Segment2 = null;
                            discountmatrixmasterdto.CustomerName = null;
                        }
                        if (ddlAssignTo.SelectedItem.Text == "Segment2")
                        {
                            discountmatrixmasterdto.Segment2 = ddlSegment2.Text;
                            discountmatrixmasterdto.CustomerName = null;
                            discountmatrixmasterdto.CPCGroup = null;
                            discountmatrixmasterdto.Segment1 = null;

                        }
                        if (ddlAssignTo.SelectedItem.Text == "CPCGroup")
                        {
                            discountmatrixmasterdto.CPCGroup = ddlCPCGroup.Text;
                            discountmatrixmasterdto.Segment1 = null;
                            discountmatrixmasterdto.Segment2 = null;
                            discountmatrixmasterdto.CustomerName = null;

                        }
                        if (ddlAssignTo.SelectedItem.Text == "ALL")
                        {
                            discountmatrixmasterdto.CPCGroup = null;
                            discountmatrixmasterdto.Segment1 = null;
                            discountmatrixmasterdto.Segment2 = null;
                            discountmatrixmasterdto.CustomerName = null;
                        }
                    }

                    discountmatrixmasterdto.ClaimGeneration = txtClaimGeneration.Text;
                    discountmatrixmasterdto.Startdate = txtStartdate.Text;

                    discountmatrixmasterdto.EndDate = txtEndDate.Text;
                    discountmatrixmasterdto.DiscountName = txtDiscountName.Text;
                    discountmatrixmasterdto.DealersID = Convert.ToInt32(Session["DealerID"].ToString());
                    discountmatrixmasterdto.ItemID = Session["ItemID"].ToString();
                    DataSet ds = discountmatrixmasterpresenter.CheckData(discountmatrixmasterdto);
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
                        DataSet dsCheckExistingDate = discountmatrixmasterpresenter.CheckExistingEndDate(discountmatrixmasterdto);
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
                                    result = discountmatrixmasterpresenter.InsertDiscount(discountmatrixmasterdto);

                                    if (Common.IsValidDataSet(result))
                                    {
                                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Inserted Successfully')", true);
                                        uscMsgBox1.AddMessage("Inserted Successfully", uscMsgBox.enmMessageType.Success);
                                        Session["ItemID"] = null;
                                        ClearData();
                                        FillGrid();
                                    }
                                    else
                                    {
                                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error Occured')", true);
                                        uscMsgBox1.AddMessage("Some Error Occured", uscMsgBox.enmMessageType.Error);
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
                                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select Proper Date!!!')", true);
                                uscMsgBox1.AddMessage("Please Select Proper Date!!!", uscMsgBox.enmMessageType.Attention);
                                return;
                            }
                            else
                            {
                                result = discountmatrixmasterpresenter.InsertDiscount(discountmatrixmasterdto);
                                if (Common.IsValidDataSet(result))
                                {
                                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Inserted Successfully')", true);
                                    uscMsgBox1.AddMessage("Inserted Successfully", uscMsgBox.enmMessageType.Success);
                                    Session["ItemID"] = null;
                                    ClearData();
                                    FillGrid();
                                }
                                else
                                {
                                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error Occured')", true);
                                    uscMsgBox1.AddMessage("Some Error Occured", uscMsgBox.enmMessageType.Error);
                                    Session["ItemID"] = null;
                                    ClearData();
                                }
                            }
                        }
                    }
                }
                else
                {
                    discountmatrixmasterdto.DiscountID = Session["DiscountID"].ToString();
                    discountmatrixmasterdto.DiscountBy = "1";
                    discountmatrixmasterdto.DiscountCategory = ddlDiscountCategory.SelectedValue.ToString();
                    //  discountmatrixmasterdto.ProductCode = ItemID;

                    if (Session["hfItemID"] != null)
                    {
                        discountmatrixmasterdto.ProductCode = Session["hfItemID"].ToString();
                    }
                    else
                    {
                        discountmatrixmasterdto.ProductCode = "";
                    }

                    discountmatrixmasterdto.ProductDescription = txtProductDescription.Text;
                    discountmatrixmasterdto.DiscountType = ddlDiscountType.SelectedValue.ToString();
                    discountmatrixmasterdto.DiscountValue = txtDiscountValue.Text;
                    discountmatrixmasterdto.AssignTo = ddlAssignTo.SelectedValue.ToString();

                    if (ddlAssignTo.SelectedItem.Text == "Customer")
                    {
                        discountmatrixmasterdto.CustomerName = ddlDealersCustomer.SelectedValue;


                        ddlSegment2.Enabled = false;
                        ddlCPCGroup.Enabled = false;
                        ddlSegment1.Enabled = false;
                    }

                    if (ddlAssignTo.SelectedItem.Text == "Segment1")
                    {
                        discountmatrixmasterdto.Segment1 = ddlSegment1.Text;

                        ddlCustomerName.Enabled = false;
                        ddlSegment2.Enabled = false;
                        ddlCPCGroup.Enabled = false;
                        // ddlSegment1.Enabled = true;
                    }
                    if (ddlAssignTo.SelectedItem.Text == "Segment2")
                    {
                        discountmatrixmasterdto.Segment2 = ddlSegment2.Text;

                        ddlCustomerName.Enabled = false;
                        ddlSegment1.Enabled = false;
                        ddlCPCGroup.Enabled = false;
                        // ddlSegment2.Enabled = true;

                    }
                    if (ddlAssignTo.SelectedItem.Text == "CPCGroup")
                    {
                        discountmatrixmasterdto.CPCGroup = ddlCPCGroup.Text;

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
                    discountmatrixmasterdto.ClaimGeneration = txtClaimGeneration.Text;
                    discountmatrixmasterdto.Startdate = txtStartdate.Text;
                    discountmatrixmasterdto.EndDate = txtEndDate.Text;
                    discountmatrixmasterdto.DiscountName = txtDiscountName.Text;

                    result12 = discountmatrixmasterpresenter.UpdateDetails(discountmatrixmasterdto);
                    if (result12 > 0)
                    {
                        ClearData();
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                        uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                        FillGrid();
                        Session.Remove("DiscountID");
                        Session.Remove("hfItemID");
                        //upRM.Update();
                    }
                    else
                    {
                        ClearData();
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                        uscMsgBox1.AddMessage("Oops some error occured!!", uscMsgBox.enmMessageType.Error);
                        FillGrid();
                    }
                }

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
            ddlDealersCustomer.SelectedIndex = -1;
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

        protected void gvDiscount_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {

                int RowIndex = Convert.ToInt32(e.CommandArgument);


                Label lblDiscountID = (Label)gvDiscount.Rows[RowIndex].FindControl("lblDiscountID");
                HiddenField hfDiscountBy = (HiddenField)gvDiscount.Rows[RowIndex].FindControl("hfDiscountBy");
                HiddenField hfDiscountCategory = (HiddenField)gvDiscount.Rows[RowIndex].FindControl("hfDiscountCategory");
                HiddenField hfItemID = (HiddenField)gvDiscount.Rows[RowIndex].FindControl("hfItemID");
                Label lblProductCode = (Label)gvDiscount.Rows[RowIndex].FindControl("lblProductCode");
                Label lblProductDiscription = (Label)gvDiscount.Rows[RowIndex].FindControl("lblProductDiscription");
                HiddenField hfDiscountType = (HiddenField)gvDiscount.Rows[RowIndex].FindControl("hfDiscountType");
                Label lblDiscountValue = (Label)gvDiscount.Rows[RowIndex].FindControl("lblDiscountValue");
                HiddenField hfAssignTo = (HiddenField)gvDiscount.Rows[RowIndex].FindControl("hfAssignTo");
                Label lblAssignmentValue = (Label)gvDiscount.Rows[RowIndex].FindControl("lblAssignmentValue");
                Label lblClaimGeneration = (Label)gvDiscount.Rows[RowIndex].FindControl("lblClaimGeneration");
                Label lblStartdate = (Label)gvDiscount.Rows[RowIndex].FindControl("lblStartdate");
                Label lblEndDate = (Label)gvDiscount.Rows[RowIndex].FindControl("lblEndDate");
                Label lblDiscountName = (Label)gvDiscount.Rows[RowIndex].FindControl("lblDiscountName");


                Session["hfItemID"] = hfItemID.Value;
                Session["DiscountID"] = lblDiscountID.Text;

                try
                {
                    ddlDiscountBy.SelectedValue = "1";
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
                txtClaimGeneration.Text = lblClaimGeneration.Text;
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
                txtClaimGeneration.Enabled = false;
                txtStartdate.Enabled = false;
                ddlCustomerName.Enabled = false;
                ddlSegment2.Enabled = false;
                ddlSegment1.Enabled = false;
                ddlCPCGroup.Enabled = false;
                txtDiscountName.Enabled = false;

                btnSubmit.Text = "Update";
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

        protected void ddlCustomerName_SelectedIndexChanged(object sender, EventArgs e)
        {
            int DealersID = Convert.ToInt32(ddlCustomerName.SelectedValue);
            discountmatrixmasterdto.DealersID = DealersID;
            DataSet ds1 = new DataSet();
            ds1 = discountMatrixMasterDataAccess.FillDealersCustomerDropdown(discountmatrixmasterdto);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlDealersCustomer.DataSource = ds1.Tables[0];
                ddlDealersCustomer.DataTextField = "CustomerName";
                ddlDealersCustomer.DataValueField = "CustomerID";
                ddlDealersCustomer.DataBind();
            }
        }

        //protected void ddlSegment1_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    int Segment1ID = Convert.ToInt32(ddlSegment1.SelectedValue);
        //    discountmatrixmasterdto.Segment1ID = Segment1ID;
        //    DataSet ds = new DataSet();
        //    ds = discountMatrixMasterDataAccess.FillSegment2Dropdown(discountmatrixmasterdto);
        //    if (ds.Tables[0].Rows.Count > 0)
        //    {
        //        ddlSegment2.DataSource = ds.Tables[0];
        //        ddlSegment2.DataTextField = "Segment";
        //        ddlSegment2.DataValueField = "ID";
        //        ddlSegment2.DataBind();
        //    }
        //}

        protected void ddlSegment2_SelectedIndexChanged(object sender, EventArgs e)
        {
            int Segment2ID = Convert.ToInt32(ddlSegment2.SelectedValue);
            discountmatrixmasterdto.Segment2ID = Segment2ID;
            DataSet ds = new DataSet();
            ds = discountMatrixMasterDataAccess.FillSegment1Dropdown(discountmatrixmasterdto);
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlSegment1.DataSource = ds.Tables[0];
                ddlSegment1.DataTextField = "Segment";
                ddlSegment1.DataValueField = "ID";
                ddlSegment1.DataBind();
            }
        }

        protected void btnHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("DiscountMatrixMasterList.aspx");
        }
    }
}