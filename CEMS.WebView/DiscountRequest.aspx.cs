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
    public partial class DiscountRequest : System.Web.UI.Page
    {
        public string FromDate, ToDate;
        public string ItemID;
        DiscountRequestDataAccess DRDS = new DiscountRequestDataAccess();
        DiscountRequestDTO DRDTO = new DiscountRequestDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Discount Request";
                setdata();
            }

        }

        private void setdata()
        {
            autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

            //autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            autocompleteProduct.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            GETDiscountType();
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("DiscountRequestList.aspx");
        }
        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            //parameter[2] = new SqlParameter("@DealerID ", contextKey);
            parameter[2] = new SqlParameter("@userid", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO_SalesEmployee", parameter); //Proc_MFPL_GetCustomers_Customer360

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

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string Cid = hfcustomerID.Value;
                if (Cid != "")
                {
                    DataSet dsDetails = new DataSet();
                    string contextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];


                    SqlParameter[] parameter = new SqlParameter[3];

                    parameter[0] = new SqlParameter("@prefixText", null);
                    parameter[1] = new SqlParameter("@selectDetails", Cid);
                    parameter[2] = new SqlParameter("@userid", contextKey);
                    dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO_SalesEmployee", parameter);
                    if (dsDetails.Tables[0] != null)
                    {
                        DataTable dt = dsDetails.Tables[0];
                        if (dt.Rows.Count > 0)
                        {
                            Session["CustomerID"] = dt.Rows[0]["CustomerID"].ToString();
                            Session["DealerID"] = dt.Rows[0]["DealerID"].ToString();
                            DataSet ds2 = new DataSet();
                            ds2 = DRDS.GetWareHouseForBilling(Session["DealerID"].ToString());


                            if (ds2 != null && ds2.Tables[1].Rows.Count > 0)
                            {
                                Session["DealerStateId"] = ds2.Tables[1].Rows[0]["RegionStateID"].ToString();
                            }

                            try
                            {
                                autocompleteProduct.ContextKey = Session["DealerID"].ToString();


                            }
                            catch
                            {
                                Session["CustomerID"] = Cid;
                            }

                        }
                    }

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

            parameter[2] = new SqlParameter("@DealerId", contextKey);

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetProductsForDealer", parameter);
            List<string> Desc = new List<string>();
            string des, ItemID;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {


                ItemID = row["ItemID"].ToString();
                des = row["Description"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["Description"].ToString(), row["ItemID"].ToString());

                Desc.Add(item);
            }

            return Desc;
        }

        protected void txtProduct_TextChanged(object sender, EventArgs e)
        {

            ItemPriceDTO itemPriceDTO = new ItemPriceDTO();
            DataSet ds = new DataSet();
            string contextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString();
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@Product", txtProduct.Text.Replace("'", "''"));

            if (contextKey == "6")
            {
                parameter[2] = new SqlParameter("@DealerState", contextKey);
            }
            else
            {
                parameter[2] = new SqlParameter("@DealerState", "99");
            }

            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0 && dt.Rows.Count <= 1)
            {
                Session["ItemId"] = dt.Rows[0]["ItemId"].ToString();

            }
        }

        private void GETDiscountType()
        {
            DataSet ds = DRDS.FillDiscountType();
            if (Common.IsValidDataSet(ds))
            {
                ddlDiscountType.DataSource = ds;
                ddlDiscountType.DataTextField = "DiscountType";
                ddlDiscountType.DataValueField = "DiscountTypeID";
                ddlDiscountType.DataBind();
            }
            else
            {
                ddlDiscountType.DataSource = null;
                ddlDiscountType.DataBind();
            }

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            DRDTO.CustomerId = Session["CustomerID"].ToString();
            DRDTO.DiscountName = txtDiscountName.Text;
            DRDTO.DiscountType = ddlDiscountType.SelectedValue.ToString();
            DRDTO.DiscountValue = txtDiscountvalue.Text;
            DRDTO.FromDate = txtStartdate.Text;
            DRDTO.ToDate = txtEndDate.Text;
            DRDTO.CreatedBy = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"];
            DRDTO.Dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Dealerid"];
            DRDTO.ItemId = Session["ItemId"].ToString();
            DRDTO.Comment = txtComment.Text;
            ds = DRDS.PutDiscountRequest(DRDTO);




            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            DRDTO.DealerName = txtDealerName.Text;
            DRDTO.Price = txtPrice.Text;
            DRDTO.Vat = txtVat.Text;
            DRDTO.Volume = txtVolume.Text;
            DRDTO.EstimateQuantity = txtEstimateQuantity.Text;
            DRDTO.customerid = Session["CustomerID"].ToString();
            DRDTO.ProductName = Session["ItemId"].ToString();
            DataSet Dd1 = DRDS.GetDealerid(DRDTO);
            try
            {
                if (Dd1.Tables[0].Rows.Count > 0)
                {
                    DRDTO.DealerID = Dd1.Tables[0].Rows[0]["DealerID"].ToString();
                }
                else
                {
                    DRDTO.DealerID = "0";
                }

            }
            catch
            {

            }


            DRDTO.UserID = UID;
            try
            {
                DataSet Dd2 = DRDS.FillMonthlyConsumption(DRDTO);
                if (Common.IsValidDataSet(ds))
                {
                    gvComsumtion.DataSource = Dd2;
                    gvComsumtion.DataBind();
                }
            }
            catch
            {
                throw;
            }
            if (ds.Tables[0].Rows.Count > 0 && ds != null)
            {
                uscMsgBox1.AddMessage("Request Submitted", uscMsgBox.enmMessageType.Success);
                clearData();
                Response.Redirect("DiscountRequestList.aspx");
            }
            else
            {
                uscMsgBox1.AddMessage("Some error occoured", uscMsgBox.enmMessageType.Error);
            }
        }

        private void clearData()
        {
            txtDiscountName.Text = "";
            txtCustomerName.Text = "";
            txtProduct.Text = "";
            TextBox1.Text = "";
            TextBox2.Text = "";
            txtStartdate.Text = "";
            txtEndDate.Text = "";
            txtDiscountvalue.Text = "";
            ddlDiscountType.SelectedIndex = -1;
            txtComment.Text = "";
            txtDealerName.Text = "";
            txtPrice.Text = "";
            txtVolume.Text = "";
            txtVat.Text="";
            txtEstimateQuantity.Text = "";
            gvViewGrid.DataSource = null;
            gvViewGrid.DataBind();
        }

        protected void Addcompetetors_Click(object sender, EventArgs e)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            DRDTO.DealerName = txtDealerName.Text;
            DRDTO.Price = txtPrice.Text;
            DRDTO.Vat = txtVat.Text;
            DRDTO.Volume = txtVolume.Text;
            DRDTO.EstimateQuantity = txtEstimateQuantity.Text;
            DRDTO.customerid = Session["CustomerID"].ToString();
            DRDTO.ProductName = Session["ItemId"].ToString();
            DataSet Dd1 = DRDS.GetDealerid(DRDTO);
            try
            {
                if (Dd1.Tables[0].Rows.Count > 0)
                {
                    DRDTO.DealerID = Dd1.Tables[0].Rows[0]["DealerID"].ToString();
                }
                else
                {
                    DRDTO.DealerID = "0";
                }

            }
            catch
            {

            }


            DRDTO.UserID = UID;
            try
            {
                DataSet ds = DRDS.FillMonthlyConsumption(DRDTO);
                if (Common.IsValidDataSet(ds))
                {
                    gvComsumtion.DataSource = ds;
                    gvComsumtion.DataBind();
                }
            }
            catch
            {
                throw;
            }

        }

      
                
          
        protected void btnView_Click(object sender, EventArgs e)
        {
            DataSet ds = DRDS.GetViewGrid(hfcustomerID.Value, hdnItemId.Value, TextBox1.Text, TextBox2.Text, TextBox1.Text, TextBox2.Text);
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
    }
}