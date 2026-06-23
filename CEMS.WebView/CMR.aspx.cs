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
using CEMS.WebView.UserControls;
using System.Web.Services;
using System.Text;

namespace CEMS.WebView
{
    public partial class CMR : System.Web.UI.Page
    {
        CMRDataAccess CMRDS = new CMRDataAccess();
        CMRDTO cMRDTO = new CMRDTO();
        Customer_360DataAccess c360dataaccess = new Customer_360DataAccess();
        Customer_360DTO c360DTO = new Customer_360DTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox2.MsgBoxAnswered += MessageAnswered;

            uscMsgBox1.MsgBoxAnswered += MessageAnswered1;

            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "CMR";
                SetData();



                var CRMID = Convert.ToInt32(Request.QueryString["id"]);

                Session["CRMID"] = CRMID;

                if (CRMID > 0)
                {
                    SetCustomerData(CRMID);
                    if (Request.QueryString["CommandType"] == "View")
                    {
                        txtCutomerName.Enabled = false;
                        txtVisitDate.Enabled = false;
                        txtMeeting.Enabled = false;
                        ddlStatus.Enabled = false;
                        txtVisitDetails.Enabled = false;
                        txtOtherPoints.Enabled = false;
                        ddlContactName.Enabled = false;
                        ddlCustomerType.Enabled = false;
                        txtContactDetails.Enabled = false;
                        txtActiveSince.Enabled = false;
                        ddlLast6Months.Enabled = false;
                        btnMonthlyConsumption.Visible = false;
                        btnSubmit.Visible = false;
                        Button1.Visible = false;
                        btnSumBitAll.Visible = false;
                        btnNextMeeting.Visible = false;

                    }

                }
            }
        }

        private void SetCustomerData(int id)
        {
            cMRDTO.Id = id.ToString();

            DataSet ds = CMRDS.GetCMRDetailsById(cMRDTO);

            hfcustomerID.Value = ds.Tables[0].Rows[0]["CustomerID"].ToString();
            Session["CustomerID"] = hfcustomerID.Value;
            txtCutomerName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
            try
            {
                txtVisitDate.Text = ds.Tables[0].Rows[0]["VisitDate"].ToString();
            }
            catch
            {
                throw;
            }

            txtMeeting.Text = ds.Tables[0].Rows[0]["MeetingLocation"].ToString();
            try
            {
                ddlStatus.SelectedValue = ds.Tables[0].Rows[0]["Status"].ToString();
            }
            catch
            {

            }

            try
            {

                ddlContactName.SelectedValue = ds.Tables[0].Rows[0]["ContactID"].ToString();
            }
            catch
            {

            }
            txtVisitDetails.Text = ds.Tables[0].Rows[0]["VisitDetails"].ToString();
            txtOtherPoints.Text = ds.Tables[0].Rows[0]["OtherPoints"].ToString();


            gvtpGrid.DataSource = ds.Tables[1];
            gvtpGrid.DataBind();




            SetData();

            BindData();

            if (ds.Tables[2] != null && ds.Tables[2].Rows.Count > 0)
            {
                txtLastMeeting.Text = ds.Tables[2].Rows[0]["VisitDate"].ToString();
                txtVisitedBy.Text = ds.Tables[2].Rows[0]["Name"].ToString();

            }

            else
            {
                txtLastMeeting.Text = "";
                txtVisitedBy.Text = "";
            }



            btnNextMeeting.Visible = false;
            btnSumBitAll.Text = "Update";
        }

        private void SetData()
        {
            autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];


            GETRegion();
            GETIngridients();
            GetDealerName();
            GetSupplierName();



        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@userid ", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetCustomers_Customer360", parameter);

            List<string> parts = new List<string>();
            string cName, Cid;

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                cName = row["CustomerName"].ToString();
                Cid = row["CustomerId"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());

                parts.Add(item);
            }
            return parts;
        }
        private void GETRegion()
        {

            DataSet ds = CMRDS.FillRegion();
            if (Common.IsValidDataSet(ds))
            {
                ddlRegion.DataSource = ds;
                ddlRegion.DataTextField = "State";
                ddlRegion.DataValueField = "Region_Code";
                ddlRegion.DataBind();
            }
            else
            {
                ddlRegion.DataSource = null;
                ddlRegion.DataBind();
            }

        }

        private void GETContactName()
        {
            cMRDTO.customerid = Session["CustomerID"].ToString();
            DataSet ds = CMRDS.FillContactName(cMRDTO);
            if (Common.IsValidDataSet(ds))
            {
                ddlContactName.DataSource = ds;
                ddlContactName.DataTextField = "ContactPerson";
                ddlContactName.DataValueField = "ContactPersonID";
                ddlContactName.DataBind();
            }
            else
            {
                ddlContactName.DataSource = null;
                ddlContactName.DataBind();
            }

        }

        private void GetSupplierName()
        {
            DataSet ds = CMRDS.FillSupplierName();
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlSupplier.DataSource = ds;
                    ddlSupplier.DataTextField = "SupplierName";
                    ddlSupplier.DataValueField = "id";
                    ddlSupplier.DataBind();
                }
                else
                {
                    ddlSupplier.DataSource = null;
                    ddlSupplier.DataBind();
                }
            }
            catch
            {

            }

        }
        private void GetDealerName()
        {
            Dealer_360DataAccess d360ds = new Dealer_360DataAccess();
            Dealer_360DTO d360DTO = new Dealer_360DTO();

            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            if (DID == "1")
            {
                d360DTO.UserId = "";
            }
            else
            {
                d360DTO.UserId = UID;
            }
            DataSet ds = d360ds.FillDealerName(d360DTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlDealer_Popup.DataSource = ds;
                    ddlDealer_Popup.DataTextField = "DealerName";
                    ddlDealer_Popup.DataValueField = "DealerID";
                    ddlDealer_Popup.DataBind();
                }
                else
                {
                    ddlDealer_Popup.DataSource = null;
                    ddlDealer_Popup.DataBind();
                }
            }
            catch
            {

            }


        }
        private void GETIngridients()
        {

            DataSet ds = CMRDS.FillIngridients();
            if (Common.IsValidDataSet(ds))
            {
                ddlIngredients_mc.DataSource = ds;
                ddlIngredients_mc.DataTextField = "Description";
                ddlIngredients_mc.DataValueField = "id";
                ddlIngredients_mc.DataBind();
            }
            else
            {
                ddlIngredients_mc.DataSource = null;
                ddlIngredients_mc.DataBind();
            }

        }

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string Cid = hfcustomerID.Value;
                if (Cid != "")
                {
                    Session["CustomerID"] = Cid;
                }


                if (hfcustomerID.Value == "")
                {
                    // ddlCustomerType.SelectedValue = "2";
                }
                else
                {
                    BindData();


                }
            }
            catch
            {
                throw;
            }
        }

        private void BindData()
        {
            btnMonthlyConsumption.Visible = true;
            Button2.Visible = true;
            Button1.Visible = true;

            btnNextMeeting.Visible = true;

            //   txtVisitedBy.Text = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];

            cMRDTO.customerid = Session["CustomerID"].ToString();
            DataSet ds1 = CMRDS.FillCustomeretails(cMRDTO);
            try
            {
                if (ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
                {
                    txtAddress.Text = ds1.Tables[0].Rows[0]["Address"].ToString();
                    txtEmail.Text = ds1.Tables[0].Rows[0]["Email"].ToString();
                    txtMobile.Text = ds1.Tables[0].Rows[0]["MobileNo"].ToString();
                    txtSegment2.Text = ds1.Tables[0].Rows[0]["Segment2"].ToString();
                    txtSegment1.Text = ds1.Tables[0].Rows[0]["Segment1"].ToString();
                    txtActiveSince.Text = ds1.Tables[0].Rows[0]["WhenEntered"].ToString();
                }

                if (ds1.Tables[1] != null && ds1.Tables[1].Rows.Count > 0)
                {
                    txtLastMeeting.Text = ds1.Tables[1].Rows[0]["VisitDate"].ToString();
                    txtVisitedBy.Text = ds1.Tables[1].Rows[0]["Name"].ToString();

                }
            }
            catch
            {
                throw;
            }
            //  ddlCustomerType.SelectedValue = "1";



            DataSet ds = CMRDS.BindLast6Month(cMRDTO);
            try
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlLast6Months.SelectedValue = ds.Tables[0].Rows[0]["LastSixMonth"].ToString();
                    ddlCustomerType.SelectedValue = ds.Tables[1].Rows[0]["LastOneMonth"].ToString();
                }

            }
            catch
            {
                throw;
            }



            lblAvgPaymentDays.Text = "";
            lblCurrentBalance.Text = "";
            GetCustomerPurchase();
            GetOutstanding();
            GetCurrentBalance();
            GetAvgPaymentDate();
            GetHistoricalPOTrends();
            GetConsumption();
            GetConsumptionRatio();
            GetProductspo();
            GetOpenConcerns();
            GetLastmeetings();
            GETContactName();


            Enable();



        }
        private void Enable()
        {
            txtAddress.Enabled = false;
            txtEmail.Enabled = false;
            txtMobile.Enabled = false;
            txtSegment1.Enabled = false;
            txtSegment2.Enabled = false;
            txtCPC.Enabled = false;
            txtLastMeeting.Enabled = false;
            txtChefVisit.Enabled = false;
            txtVisitedBy.Enabled = false;
            txtChefName.Enabled = false;
            txtContactDetails.Enabled = false;
            txtActiveSince.Enabled = false;
            ddlCustomerType.Enabled = false;
            ddlLast6Months.Enabled = false;
        }

        private void GetAvgPaymentDate()
        {
            object Object;
            decimal a;
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                c360DTO.userid = "";
            }
            else
            {
                c360DTO.userid = UID;
            }
            DataSet ds = c360dataaccess.FillAvgPaymentDate(c360DTO);
            try
            {
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    Object = ds.Tables[0].Rows[0]["avgdays"].ToString();
                    if (Object.ToString() == "")
                    {
                        lblAvgPaymentDays.Text = "NA";
                    }
                    else
                    {
                        a = Convert.ToDecimal(Object);
                        lblAvgPaymentDays.Text = a.ToString("#,##0.##");

                    }

                }
                else
                {
                    lblAvgPaymentDays.Text = "NA";
                }
            }
            catch
            {
            }
        }
        private void GetCurrentBalance()
        {
            object Object;
            decimal a;
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                c360DTO.userid = "";
            }
            else
            {
                c360DTO.userid = UID;
            }
            DataSet ds = c360dataaccess.FillCurrentBalance(c360DTO);
            try
            {
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    Object = ds.Tables[0].Rows[0]["Balance"].ToString();
                    if (Object.ToString() == "")
                    {
                        lblCurrentBalance.Text = "0";
                    }
                    else
                    {
                        a = Convert.ToDecimal(Object);
                        lblCurrentBalance.Text = a.ToString("#,##0.##");
                    }

                }
                else
                {
                    lblCurrentBalance.Text = "0";
                }
            }
            catch
            {
            }
        }
        private void GetCustomerPurchase()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                c360DTO.userid = "";
            }
            else
            {
                c360DTO.userid = UID;
            }
            DataSet ds = c360dataaccess.FillCustomerPurchaseGrid(c360DTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvPurchase.DataSource = ds;
                    gvPurchase.DataBind();
                    gvPurchase.UseAccessibleHeader = true;
                    gvPurchase.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvPurchase.DataSource = null;
                    gvPurchase.DataBind();
                }
            }
            catch
            {

            }

        }

        private void GetLastmeetings()
        {

            cMRDTO.customerid = Session["CustomerID"].ToString();

            DataSet ds = CMRDS.FillLastmeetings(cMRDTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvLastmeetings.DataSource = ds;
                    gvLastmeetings.DataBind();
                    gvLastmeetings.UseAccessibleHeader = true;
                    gvLastmeetings.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvLastmeetings.DataSource = null;
                    gvLastmeetings.DataBind();
                }
            }
            catch
            {

            }

        }

        private void GetOpenConcerns()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                c360DTO.userid = "";
            }
            else
            {
                c360DTO.userid = UID;
            }
            DataSet ds = c360dataaccess.FillOpenConcernsGrid(c360DTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvOpenConcerns.DataSource = ds;
                    gvOpenConcerns.DataBind();
                    gvOpenConcerns.UseAccessibleHeader = true;
                    gvOpenConcerns.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvOpenConcerns.DataSource = null;
                    gvOpenConcerns.DataBind();
                }
            }
            catch
            {

            }

        }

        private void GetConsumptionRatio()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                c360DTO.userid = "";
            }
            else
            {
                c360DTO.userid = UID;
            }

            DataSet ds = c360dataaccess.FillConsumptionRatioGrid(c360DTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvRatio.DataSource = ds;
                    gvRatio.DataBind();
                    gvRatio.UseAccessibleHeader = true;
                    gvRatio.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvRatio.DataSource = null;
                    gvRatio.DataBind();
                }
            }
            catch
            {

            }

        }

        private void GetConsumption()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                c360DTO.userid = "";
            }
            else
            {
                c360DTO.userid = UID;
            }

            DataSet ds = c360dataaccess.FillConsumptionGrid(c360DTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvConsumption.DataSource = ds;
                    gvConsumption.DataBind();
                    gvConsumption.UseAccessibleHeader = true;
                    gvConsumption.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvConsumption.DataSource = null;
                    gvConsumption.DataBind();
                }
            }
            catch
            {

            }

        }

        private void GetHistoricalPOTrends()
        {
            DataSet ds = new DataSet();
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                ds = c360dataaccess.FillHistoricalPOTrends(c360DTO);
            }
            else
            {
                c360DTO.userid = UID;
                ds = c360dataaccess.FillHistoricalPOTrends1(c360DTO);
            }



            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvHistoricalPOTrends.DataSource = ds;
                    gvHistoricalPOTrends.DataBind();
                    gvHistoricalPOTrends.UseAccessibleHeader = true;
                    gvHistoricalPOTrends.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvHistoricalPOTrends.DataSource = null;
                    gvHistoricalPOTrends.DataBind();
                }
            }
            catch
            {

            }
        }

        private void GetProductspo()
        {
            DataSet ds = new DataSet();
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                ds = c360dataaccess.FillProductspo(c360DTO);
            }
            else
            {
                c360DTO.userid = UID;
                ds = c360dataaccess.FillProductspo1(c360DTO);
            }



            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvProductspo.DataSource = ds;
                    gvProductspo.DataBind();
                    gvProductspo.UseAccessibleHeader = true;
                    gvProductspo.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvProductspo.DataSource = null;
                    gvProductspo.DataBind();
                }
            }
            catch
            {

            }
        }

        private void GetOutstanding()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                c360DTO.userid = "";
            }
            else
            {
                c360DTO.userid = UID;
            }
            DataSet ds = c360dataaccess.FillOutstanding(c360DTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvOutstandings.DataSource = ds;
                    gvOutstandings.DataBind();
                    gvOutstandings.UseAccessibleHeader = true;
                    gvOutstandings.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvOutstandings.DataSource = null;
                    gvOutstandings.DataBind();
                }
            }
            catch
            {

            }

        }



        protected void gvPurchase_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Right;
                decimal d = Decimal.Parse(e.Row.Cells[1].Text);
                decimal rounded = Decimal.Round(d, 2);
                e.Row.Cells[1].Text = rounded.ToString("#,##0.##");

                e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Right;
                decimal d1 = Decimal.Parse(e.Row.Cells[2].Text);
                decimal rounded1 = Decimal.Round(d1, 2);
                e.Row.Cells[2].Text = rounded1.ToString("#,##0.##");
            }
        }

        protected void gvOutstandings_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Right;
                decimal d1 = Decimal.Parse(e.Row.Cells[2].Text);
                decimal rounded1 = Decimal.Round(d1, 2);
                e.Row.Cells[2].Text = rounded1.ToString("#,##0.##");
            }
        }

        protected void gvHistoricalPOTrends_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            int indexOfColumn = 0;
            if (e.Row.Cells.Count > indexOfColumn)
            {
                e.Row.Cells[indexOfColumn].Visible = false;

            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Justify;
                decimal d1 = Decimal.Parse(e.Row.Cells[2].Text);
                decimal rounded1 = Decimal.Round(d1, 2);
                e.Row.Cells[2].Text = rounded1.ToString("#,##0.##");

                e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Justify;
                decimal d = Decimal.Parse(e.Row.Cells[3].Text);
                decimal rounded = Decimal.Round(d, 2);
                e.Row.Cells[3].Text = rounded.ToString("#,##0.##");
            }

        }

        protected void gvRatio_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Justify;
                decimal d1 = Decimal.Parse(e.Row.Cells[1].Text);
                decimal rounded1 = Decimal.Round(d1, 2);
                e.Row.Cells[1].Text = rounded1.ToString();

            }
        }

        protected void gvProductspo_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Right;
                decimal d1 = Decimal.Parse(e.Row.Cells[1].Text);
                decimal rounded1 = Decimal.Round(d1, 2);
                e.Row.Cells[1].Text = rounded1.ToString("#,##0.##");

                e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Right;
                decimal d2 = Decimal.Parse(e.Row.Cells[2].Text);
                decimal rounded2 = Decimal.Round(d2, 2);
                e.Row.Cells[2].Text = rounded2.ToString("#,##0.##");

                e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Right;
                decimal d3 = Decimal.Parse(e.Row.Cells[3].Text);
                decimal rounded3 = Decimal.Round(d3, 2);
                e.Row.Cells[3].Text = rounded3.ToString("#,##0.##");

                e.Row.Cells[4].HorizontalAlign = HorizontalAlign.Right;
                decimal d4 = Decimal.Parse(e.Row.Cells[4].Text);
                decimal rounded4 = Decimal.Round(d4, 2);
                e.Row.Cells[4].Text = rounded4.ToString("#,##0.##");

                e.Row.Cells[5].HorizontalAlign = HorizontalAlign.Right;
                decimal d5 = Decimal.Parse(e.Row.Cells[5].Text);
                decimal rounded5 = Decimal.Round(d5, 2);
                e.Row.Cells[5].Text = rounded5.ToString("#,##0.##");

                e.Row.Cells[6].HorizontalAlign = HorizontalAlign.Right;
                decimal d6 = Decimal.Parse(e.Row.Cells[6].Text);
                decimal rounded6 = Decimal.Round(d6, 2);
                e.Row.Cells[6].Text = rounded6.ToString("#,##0.##");

            }
        }

        protected void btnCustomersubmit_Click(object sender, EventArgs e)
        {

            SaveCustomer();
        }

        private void SaveCustomer()
        {
            CustomerMaster1DataAccess customerMaster1DataAccess = new CustomerMaster1DataAccess();
            CustomerMasterDTO customermasterDTO = new CustomerMasterDTO();

            customermasterDTO.DealerID = Convert.ToInt32(ddlDealer_Popup.SelectedValue);
            customermasterDTO.CustomerName = txtCustomerName_popup.Text;
            customermasterDTO.Alias = txtAlias.Text;
            customermasterDTO.Alias2 = txtAlias2.Text;
            customermasterDTO.Address1 = txtAddress1.Text;
            customermasterDTO.Address2 = txtAddress2.Text;
            customermasterDTO.Location = txtLocation.Text;
            customermasterDTO.Email = txtEmail_Popup.Text;
            customermasterDTO.MobileNo = txtMobile_Popup.Text;
            customermasterDTO.PhoneNo = txtPhone.Text;
            customermasterDTO.Pincode = txtpincode.Text;
            customermasterDTO.RegionID = Convert.ToInt32(ddlRegion.SelectedValue.ToString());
            customermasterDTO.CustomerStatus = "1";
            try
            {
                DataSet result1 = customerMaster1DataAccess.InsertCustomer(customermasterDTO);
            }
            catch
            {

            }

            CleareData();

        }

        public void CleareData()
        {
            txtCustomerName_popup.Text = "";
            txtAlias.Text = "";
            txtAlias2.Text = "";
            txtAddress1.Text = "";
            txtAddress2.Text = "";
            txtLocation.Text = "";
            txtEmail_Popup.Text = "";
            txtMobile_Popup.Text = "";
            txtPhone.Text = "";
            txtpincode.Text = "";

        }

        protected void btnSumBitAll_Click(object sender, EventArgs e)
        {
            if (btnSumBitAll.Text == "Submit")
            {
                SaveCMR();
            }
            else
            {
                UpdateCMR();
            }

        }
        private void UpdateCMR()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

            try
            {
                if (txtVisitDate.Text == "")
                {
                    cMRDTO.VisitDate = " ";
                }
                else
                {
                    cMRDTO.VisitDate = txtVisitDate.Text;
                }


            }
            catch
            {

            }
            if (ddlContactName.SelectedValue != "0")
            {
                cMRDTO.ContactPerson = ddlContactName.SelectedValue.ToString();
            }
            else
            {
                cMRDTO.ContactPerson = "0";
            }

            cMRDTO.MeetingLocation = txtMeeting.Text;
            cMRDTO.VisitDetails = txtVisitDetails.Text;
            cMRDTO.OtherPoints = txtOtherPoints.Text;
            cMRDTO.UserID = UID;
            cMRDTO.Status = ddlStatus.SelectedValue.ToString();



            cMRDTO.Id = Session["CRMID"].ToString();

            cMRDTO.customerid = Session["CustomerID"].ToString();
            int ds = CMRDS.UpdateCMRDetails(cMRDTO);
            if (ds > 0)
            {

                uscMsgBox1.AddMessage1("Record number" + cMRDTO.Id + " Updated Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");

            }
            else
            {
                uscMsgBox1.AddMessage("Some Error Occured!!!", uscMsgBox.enmMessageType.Error);
            }

        }
        private void SaveCMR()
        {
            int count = 0;
            int counter = 0;
            DataSet ds1 = new DataSet();
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            cMRDTO.customerid = Session["CustomerID"].ToString();
            if (txtStartDate.Text != "" || txtEndDate.Text != "")
            {
                if (Convert.ToDateTime(txtStartDate.Text) < DateTime.Now || Convert.ToDateTime(txtEndDate.Text) < DateTime.Now)
                {
                    uscMsgBox1.AddMessage("You cannot plan a tour for a previous date", uscMsgBox.enmMessageType.Info);
                }

                else
                {               
                    Insert();                   
                }
            }
            
            else
            {
                Insert();
            }


        }
        private void Insert()
        {
            DataSet ds1 = new DataSet();
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            try
            {
                if (txtVisitDate.Text == "")
                {
                    cMRDTO.VisitDate = " ";
                }
                else
                {
                    cMRDTO.VisitDate = txtVisitDate.Text;
                }


            }
            catch
            {

            }
            if (ddlContactName.SelectedValue != "0")
            {
                cMRDTO.ContactPerson = ddlContactName.SelectedValue.ToString();
            }
            else
            {
                cMRDTO.ContactPerson = "0";
            }

            cMRDTO.MeetingLocation = txtMeeting.Text;
            cMRDTO.VisitDetails = txtVisitDetails.Text;
            cMRDTO.OtherPoints = txtOtherPoints.Text;
            cMRDTO.UserID = UID;
            cMRDTO.Status = ddlStatus.SelectedValue.ToString();


            try
            {
                DataSet ds = CMRDS.FillCMRDetails(cMRDTO);

                cMRDTO.Id = ds.Tables[0].Rows[0]["CMRID"].ToString();
                if (txtStartDate.Text != "" && txtEndDate.Text != "")
                {
                    cMRDTO.startdate = txtStartDate.Text;
                    cMRDTO.enddate = txtEndDate.Text;

                    {
                        ds1 = CMRDS.FillNextMeeting(cMRDTO);
                    }


                }
                if (ds.Tables[0].Rows.Count > 0)
                {
                    uscMsgBox1.AddMessage1("Record number " + cMRDTO.Id + " Inserted Successfully !!!", uscMsgBox.enmMessageType.Success, true, "");

                }
                else
                {
                    uscMsgBox1.AddMessage("Some Error Occured!!!", uscMsgBox.enmMessageType.Error);
                }
            }
            catch
            {
                throw;
            }

        }
        public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                GETContactName();
            }

        }

        public void MessageAnswered1(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("CMRList.aspx");
            }

        }
        private void Clear()
        {
            txtVisitDate.Text = "";
            txtMeeting.Text = "";
            txtVisitDetails.Text = "";
            txtOtherPoints.Text = "";
            txtCutomerName.Text = "";
        }

        protected void btnSubmit_mc_Click(object sender, EventArgs e)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

            cMRDTO.Ingridiant = ddlIngredients_mc.SelectedValue.ToString();
            cMRDTO.Volume = txtVolume.Text;
            cMRDTO.Supplier = ddlSupplier.SelectedValue.ToString();
            cMRDTO.customerid = Session["CustomerID"].ToString();

            DataSet Dd1 = CMRDS.GetDealerid(cMRDTO);
            try
            {
                if (Dd1.Tables[0].Rows.Count > 0)
                {
                    cMRDTO.DealerID = Dd1.Tables[0].Rows[0]["DealerID"].ToString();
                }
                else
                {
                    cMRDTO.DealerID = "0";
                }

            }
            catch
            {

            }


            cMRDTO.UserID = UID;
            try
            {
                DataSet ds = CMRDS.FillMonthlyConsumption(cMRDTO);
            }
            catch
            {
                throw;
            }

        }
        protected void btnNewVisit_Click(object sender, EventArgs e)
        {
            Response.Redirect("CMRlist.aspx");
        }


        [WebMethod(EnableSession = true)]
        public static string DisplayInformation(int id)
        {
            DataSet ds = new DataSet();
            ds = CMRDataAccess.BindDetails_PreviousMeetings(id);

            return BindMeetingDetailsHTML(ds);

        }

        public static string BindMeetingDetailsHTML(DataSet ds)
        {


            StringBuilder sb = new StringBuilder();

            sb.Append(" <div class='modal-dialog'>");
            sb.Append("<div class='modal-content'>");
            sb.Append("  <div class='modal-header'>");
            sb.Append("<button type='button' class='close' data-dismiss='modal' aria-hidden='true'>&times;</button>");
            sb.Append("<h4 class='modal-title'> View List </h4>");
            sb.Append(" </div>");
            sb.Append("<form action='#' method='post'>");
            sb.Append("<div class='modal-body'>");

            sb.Append("<table  class='table table-bordered table-striped' width='100%'><tr>");



            sb.Append("<td align=" + "left" + ">" + "Customer Name" + "</td><td align=" + "left" + ">" + ds.Tables[0].Rows[0]["CustomerName"].ToString() + "</td></tr>");
            sb.Append("<td align=" + "left" + ">" + "Date" + "</td><td align=" + "left" + ">" + ds.Tables[0].Rows[0]["VisitDate"].ToString() + "</td></tr>");
            sb.Append("<td align=" + "left" + ">" + "Status" + "</td><td align=" + "left" + ">" + ds.Tables[0].Rows[0]["Status"].ToString() + "</td></tr>");
            sb.Append("<td align=" + "left" + ">" + "Other Details" + "</td><td align=" + "left" + ">" + ds.Tables[0].Rows[0]["OtherPoints"].ToString() + "</td></tr>");

            sb.Append("<td align=" + "left" + ">" + "Previous visit" + "</td><td align=" + "left" + ">" + ds.Tables[0].Rows[0]["previous Date"].ToString() + "</td></tr>");



            sb.Append("</tr></table>");


            sb.Append(" </div>");
            sb.Append(" <div class='modal-footer clearfix'>");

            sb.Append("  <button type='button' class='btn btn-danger' data-dismiss='modal'><i class='fa fa-times'></i> Discard</button>");
            sb.Append("</div>");
            sb.Append(" </form>");

            sb.Append(" </div>");
            sb.Append("</div>");



            return sb.ToString();


        }
        protected void gvLastmeetings_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            int indexOfColumn = 0;
            if (e.Row.Cells.Count > indexOfColumn)
            {
                e.Row.Cells[indexOfColumn].Visible = false;

            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {

            Response.Redirect("ConcernManagement.aspx");

        }

        protected void btnPopSubmitContact_Click(object sender, EventArgs e)
        {
            cMRDTO.customerid = Session["CustomerID"].ToString();
            cMRDTO.ContactPerson = txtPopContactName.Text;
            cMRDTO.MobileNo = txtpopMobile.Text;
            cMRDTO.Email = txtpopEmail.Text;
            try
            {
                DataSet Dd1 = CMRDS.PutContactPerson(cMRDTO);

                if (Dd1.Tables[0].Rows.Count > 0)
                {
                    uscMsgBox2.AddMessage2("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");
                }
                else
                {
                    uscMsgBox2.AddMessage2("Some Error Occured", uscMsgBox.enmMessageType.Success, true, "");
                }
            }
            catch
            {

            }

        }

        protected void ddlContactName_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtContactDetails.Text = ddlContactName.SelectedItem.Text;
        }

        protected void btnNextMeeting_Click(object sender, EventArgs e)
        {
            txtStartDate.Visible = true;
            txtEndDate.Visible = true;
            lblstartlable.Visible = true;
            lblEndlable.Visible = true;
        }

        protected void txtStartDate_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToDateTime(txtStartDate.Text) < DateTime.Now)
            {
                uscMsgBox1.AddMessage("You cannot plan a tour for a previous date", uscMsgBox.enmMessageType.Info);
                txtStartDate.Text = "";
            }
        }

        protected void txtEndDate_TextChanged(object sender, EventArgs e)
        {

            if (Convert.ToDateTime(txtEndDate.Text) < DateTime.Now)
            {
                uscMsgBox1.AddMessage("You cannot plan a tour for a previous date", uscMsgBox.enmMessageType.Info);
                txtEndDate.Text = "";
            }

        }
    }
}