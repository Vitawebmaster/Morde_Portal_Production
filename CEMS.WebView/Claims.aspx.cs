using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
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

namespace CEMS.WebView
{
    public partial class Claims : System.Web.UI.Page
    {
        DataTable dtItemPrice = new DataTable();
        ClaimsDTO claimsDTO = new ClaimsDTO();
        IClaimsPresenter claimsPresenter = (new Resolver()).ResolverClaimsPresenter();
        string DealerName;
       // public static string DealerID, ItemID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();

                txtClaimDate.Visible = false;
                txtDealerName.Visible = false;
                ddlClaimType.Visible = false;
                txtSONo.Visible = false;
                txtStatus.Visible = false;
                // txtCustName.Visible = false;
                txtDiscount.Visible = false;
                txtInvoiceAmount.Visible = false;

               string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                SqlParameter[] sp = new SqlParameter[1];
                sp[0] = new SqlParameter("@DealerID", DealerID);

                DataSet dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_ClaimDetails", sp);
                Session["DealerName"] = dsDetails.Tables[0].Rows[0]["DealerName"].ToString();
                if (Session["DealerName"] != null)
                {
                    DealerName = Session["DealerName"].ToString();
                    txtDealerName.Text = DealerName.ToString();
                }
                else
                {
                    DealerName = txtDealerName.Text;
                }
                //  FillGrid();
                FillDropDownName();

                ddlClaimType.SelectedValue = "1";
                ddlClaimType.Enabled = false;
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Manual Claims";


                AutoCompleteExtenderDescription.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];



            }
        }


        private void FillDropDownName()
        {
            DataSet ds = claimsPresenter.FillClaimType();
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                ddlClaimType.DataSource = ds;
                ddlClaimType.DataValueField = "ID";
                ddlClaimType.DataTextField = "ClaimTypeName";
                ddlClaimType.DataBind();
            }

            else
            {
                ddlClaimType.DataSource = null;
                ddlClaimType.DataBind();
            }
        }




        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetClaimDetails(string prefixText, int count)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_ClaimDetails", parameter);
            List<string> ItemCodes = new List<string>();
            string items;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                items = row["BillId"].ToString();

                ItemCodes.Add(items);
            }

            return ItemCodes;
        }




        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> Getdescription(string prefixText, int count, string contextKey)
        //{

        //    DataSet dsDetails = new DataSet();


        //    SqlParameter[] parameter = new SqlParameter[2];

        //    parameter[0] = new SqlParameter("@prefixText", contextKey);
        //    parameter[1] = new SqlParameter("@selectDetails", null);
        //    // dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "Proc_CEMSRevamp_StockDispose");
        //    dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelNoSearch_Web", parameter);//proc_CEMSRevamp_ModelNoSearch_Web
        //    List<string> ItemCodes = new List<string>();
        //    string items;
        //    foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {
        //        items = row["Description"].ToString();

        //        ItemCodes.Add(items);
        //    }


        //}

        //protected void txtBillno_TextChanged(object sender, EventArgs e)
        //{
        //    DataSet dsDetails = AutoComplete.FetchAutoComplete(null, txtBillno.Text.Replace("'", "''"), "Proc_MFPL_ClaimDetails");
        //    // DataSet dsDetails = AutoComplete.FetchAutoComplete(null, DealerID.Replace("'", "''"), "Proc_MFPL_ClaimDetails");
        //    DataTable dt = dsDetails.Tables[0];
        //    if (dt.Rows.Count > 0)
        //    {

        //        //if (dt.Rows[0]["CustomerName"] != null)
        //        //{
        //        //    txtCustName.Text = dt.Rows[0]["CustomerName"].ToString();
        //        //}
        //        //else
        //        //{
        //        //    claimsDTO.CustomerName = txtCustName.Text;
        //        //}
        //        //if (dt.Rows[0]["Description"] != null)
        //        //{
        //        //    txtProdDesc.Text = dt.Rows[0]["Description"].ToString();
        //        //}
        //        //else
        //        //{
        //        //    claimsDTO.ProductNo = txtProdDesc.Text;
        //        //}

        //        //if (dt.Rows[0]["TotalInvoiceAmount"] != null)
        //        //{
        //        //    txtInvoiceAmount.Text = dt.Rows[0]["TotalInvoiceAmount"].ToString();
        //        //}
        //        //else
        //        //{
        //        //    claimsDTO.InvoiceAmt = txtInvoiceAmount.Text;

        //        //   // claimsDTO.ProductNo = txtProdDesc.Text;
        //        //}
        //        //if (dt.Rows[0]["SONumber"] != null)
        //        //{
        //        //    txtSONo.Text = dt.Rows[0]["SONumber"].ToString();
        //        //}
        //        //else
        //        //{
        //        //    claimsDTO.SONo = txtSONo.Text;
        //        //}

        //        Session["itemId"] = dt.Rows[0]["itemId"].ToString();

        //        if (Session["itemId"] != null)
        //        {
        //            ItemID = Session["itemId"].ToString();
        //        }
        //        else
        //        {
        //            ItemID = "0";
        //        }
        //    }

        //}


        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> GetDetails(string prefixText)
        //{
        //    DataSet dsDetails = new DataSet();
        //    //SqlParameter[] parameter = new SqlParameter[2];

        //    //parameter[0] = new SqlParameter("@prefixText", prefixText);
        //    //parameter[1] = new SqlParameter("@CompanyName", null);

        //    //dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_SearchCustomer_Web", parameter);
        //    dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "proc_CEMSRevamp_SearchCustomer_Web");
        //    List<string> parts = new List<string>();
        //    string cName;

        //    foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {
        //        cName = row["CustomerName"].ToString();
        //        parts.Add(cName);
        //    }

        //    return parts;
        //}

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_SearchCustomerForDealer_Web", parameter);
            //DataSet dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "proc_CEMSRevamp_SearchCustomerForDealer_Web");
            List<string> parts = new List<string>();
            string cName, Cid;

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                cName = row["CustomerName"].ToString();
                Cid = row["CustomerId"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());
                //CName = row["CustomerName"].ToString();
                parts.Add(item);
            }
            return parts;
        }

        protected void txtClaimDate_Load(object sender, EventArgs e)
        {
            txtClaimDate.Text = System.DateTime.Now.ToString();
            txtClaimDate.Text = DateTime.Now.ToString("dd MMM yyyy");
        }
        //protected void txtSoDate_Load(object sender, EventArgs e)
        //{
        //    txtSoDate.Text = System.DateTime.Now.ToString();
        //}

        protected void txtInvoiceDate_Load(object sender, EventArgs e)
        {
            txtInvoiceDate.Text = System.DateTime.Now.ToString();
            txtInvoiceDate.Text = DateTime.Now.ToString("dd MMM yyyy");
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            claimsDTO.SONo = txtSONo.Text;
            claimsDTO.CustomerID = Session["CustomerID"].ToString();
            claimsDTO.DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            claimsDTO.DealerName = txtDealerName.Text;
            claimsDTO.ClaimType = ddlClaimType.SelectedValue.ToString();
            claimsDTO.BillNo = txtBillno.Text;
            claimsDTO.DiscountAmount = txtDiscount.Text;
            if (Session["ItemID"] != null)
            {
                claimsDTO.ItemID = Session["ItemID"].ToString();
            }
            else
            {
                claimsDTO.ItemID = "0";
            }
            //claimsDTO.SODate = txtSoDate.Text;
            claimsDTO.InvoiceAmt = txtInvoiceAmount.Text;
            claimsDTO.InvoiceDate = txtInvoiceDate.Text;
            claimsDTO.ClaimAmount = txtClaimAmt.Text;
            claimsDTO.Comments = txtComment.Text;
            claimsDTO.Status = txtStatus.Text;
            claimsDTO.ProductNo = Session["ItemID"].ToString();
            claimsDTO.ClaimDate = txtClaimDate.Text;
            claimsDTO.ProductQuantity = txtProductQuantity.Text;
            DataSet result = claimsPresenter.InsertClaim(claimsDTO);
            claimsDTO.ClaimNo = result.Tables[0].Rows[0]["ClaimNo"].ToString();
            if (result != null)
            {
                // FillGrid();
                // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Claim Created Successfully with ClaimNo " + claimsDTO.ClaimNo + " ')", true);
                //DisplayMeassges("Claim Created Successfully with ClaimNo " + claimsDTO.ClaimNo, "SuccessMessage");
                uscMsgBox1.AddMessage("Claim Created Successfully with ClaimNo " + claimsDTO.ClaimNo , uscMsgBox.enmMessageType.Success);

                //  FillGrid();
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Sales Order Created With No. " + SONO + " Successfully')", true);
            }

            txtBillno.Text = "";
            txtSONo.Text = "";
            txtCustName.Text = "";
            txtProdDesc.Text = "";
            txtInvoiceAmount.Text = "";
            txtClaimAmt.Text = "";
            txtDiscount.Text = "";
            txtComment.Text = "";
            txtProductQuantity.Text = "";
        }

        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod(EnableSession = true)]
        //public static List<string> Getdescription(string prefixText, int count, string contextKey)
        //{
        //    // int DealerStateId=Convert.ToInt32();
        //    DataSet dsDetails = new DataSet();
        //    SqlParameter[] parameter = new SqlParameter[3];

        //    parameter[0] = new SqlParameter("@prefixText", prefixText);
        //    parameter[1] = new SqlParameter("@Product", null);
        //    if (contextKey == "6")
        //    {
        //        parameter[2] = new SqlParameter("@DealerState", contextKey);
        //    }
        //    else
        //    {
        //        parameter[2] = new SqlParameter("@DealerState", "99");
        //    }
        //    dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
        //    List<string> Desc = new List<string>();
        //    string des;
        //    foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {
        //        des = row["Description"].ToString();
        //        Desc.Add(des);
        //    }

        //    return Desc;
        //}


        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> Getdescription(string prefixText, string contextKey)
        //{
        //    DataSet dsDetails = new DataSet();

        //    SqlParameter[] parameter = new SqlParameter[2];
        //    parameter[0] = new SqlParameter("@prefixText", contextKey);
        //    parameter[1] = new SqlParameter("@selectDetails", null);
        //    // dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "Proc_CEMSRevamp_StockDispose");
        //    dsDetails = DBConnection.ExecuteDataSetSPDB("[proc_CEMSRevamp_ModelNoSearch_Web]", parameter);
        //    List<string> parts = new List<string>();
        //    string cName;

        //   foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {

        //        cName = row["Description"].ToString();

        //        parts.Add(cName);

        //    }

        //    return parts;
        //}


        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {
            //// int DealerStateId=Convert.ToInt32();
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


        protected void txtStatus_Load(object sender, EventArgs e)
        {
            txtStatus.Text = "Created";
        }

        protected void txtCustName_TextChanged(object sender, EventArgs e)
        {
            string Cid = hfcustomerID.Value;

            //DataSet dsDetails = new DataSet();

            //dsDetails = AutoComplete.FetchAutoComplete(null, txtCustName.Text.Replace("'", "''"), "proc_CEMSRevamp_SearchCustomer_Web");
            //if (dsDetails.Tables[0].Rows.Count > 0)
            {
                Session["CustomerID"] = Cid;
            }
        }

        protected void txtProdDesc_TextChanged(object sender, EventArgs e)
        {

            ItemPriceDTO itemPriceDTO = new ItemPriceDTO();
            DataSet ds = new DataSet();
            string contextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString();
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@Product", txtProdDesc.Text.Replace("'", "''"));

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
                txtProdDesc.Text = dt.Rows[0]["Description"].ToString();
                Session["ItemID"] = dt.Rows[0]["ItemID"].ToString();
            }
            //DataSet dsDetails = new DataSet();

            //dsDetails = AutoComplete.FetchAutoComplete(null, txtCustName.Text.Replace("'", "''"), "[proc_CEMSRevamp_ModelNoSearch_Web]");
            //if (dsDetails.Tables[0].Rows.Count > 0)
            //{
            //    Session["Description"] = dsDetails.Tables[0].Rows[0]["Description"].ToString();
            //}
        }

        protected void btnBACK_Click(object sender, EventArgs e)
        {
            Response.Redirect("AllClaims.aspx");
        }

        




        //protected void gvClaims_RowCommand(object sender, GridViewCommandEventArgs e)
        //  {
        //      hfchkEdit.Value = "1";
        //      txtClaimDate.Enabled = false;
        //      txtDealerName.Enabled = false;
        //      txtBillno.Enabled = false;
        //      txtSONo.Enabled = false;
        //      txtCustName.Enabled = false;
        //      txtProdDesc.Enabled = false;
        //      txtInvoiceAmount.Enabled = false;
        //      txtInvoiceDate.Enabled = false;
        //      txtClaimAmt.Enabled = false;
        //      txtComment.Enabled = false;
        //      txtStatus.Enabled = false;
        //      txtDealerName.Enabled = false;
        //      ddlClaimType.Enabled = false;
        //      txtDiscount.Enabled = false;
        //      txtProductQuantity.Enabled = false;

        //      if (e.CommandName == "cmdEdit")
        //      {

        //          int RowIndex = Convert.ToInt32(e.CommandArgument);


        //          Label lblClaimsID = (Label)gvClaims.Rows[RowIndex].FindControl("lblClaimsID");
        //          //   Label lblDealerID = (Label)gvClaims.Rows[RowIndex].FindControl("lblDealerID");
        //          Label lblDealerName = (Label)gvClaims.Rows[RowIndex].FindControl("lblDealerName");
        //          //  Label lblClaimNo = (Label)gvClaims.Rows[RowIndex].FindControl("lblClaimNo");
        //          Label lblClaimType = (Label)gvClaims.Rows[RowIndex].FindControl("lblClaimType");
        //          Label lblClaimDt = (Label)gvClaims.Rows[RowIndex].FindControl("lblClaimDt");
        //          Label lblDiscount = (Label)gvClaims.Rows[RowIndex].FindControl("lblDiscount");
        //          Label lblBillNo = (Label)gvClaims.Rows[RowIndex].FindControl("lblBillNo");
        //          Label lblSONo = (Label)gvClaims.Rows[RowIndex].FindControl("lblSONo");
        //          Label lblInvoiceDt = (Label)gvClaims.Rows[RowIndex].FindControl("lblInvoiceDt");
        //          Label lblSODate = (Label)gvClaims.Rows[RowIndex].FindControl("lblSODate");
        //          Label lblInvoiceAmt = (Label)gvClaims.Rows[RowIndex].FindControl("lblInvoiceAmt");
        //          Label lblCustomerName = (Label)gvClaims.Rows[RowIndex].FindControl("lblCustomerName");
        //          Label lblProductNo = (Label)gvClaims.Rows[RowIndex].FindControl("lblProductNo");
        //          Label lblClaimAmount = (Label)gvClaims.Rows[RowIndex].FindControl("lblClaimAmount");
        //          Label lblComments = (Label)gvClaims.Rows[RowIndex].FindControl("lblComments");
        //          Label lblStatus = (Label)gvClaims.Rows[RowIndex].FindControl("lblStatus");
        //          Label lblProductQuantity = (Label)gvClaims.Rows[RowIndex].FindControl("lblProductQuantity");

        //          txtClaimDate.Text = lblClaimDt.Text;
        //          txtDealerName.Text = lblDealerName.Text;
        //          txtBillno.Text = lblBillNo.Text;
        //          txtSONo.Text = lblSONo.Text;
        //          txtCustName.Text = lblCustomerName.Text;
        //          txtProdDesc.Text = lblProductNo.Text;
        //          txtInvoiceAmount.Text = lblInvoiceAmt.Text;
        //          txtInvoiceDate.Text = lblInvoiceDt.Text;
        //          txtClaimAmt.Text = lblClaimAmount.Text;
        //          txtComment.Text = lblComments.Text;
        //          txtDiscount.Text = lblDiscount.Text;
        //          txtStatus.Text = lblStatus.Text;
        //          txtProductQuantity.Text = lblProductQuantity.Text;
        //          btnSubmit.Visible = false;

        //          try
        //          {
        //              ddlClaimType.SelectedValue = lblClaimType.Text;
        //          }

        //          catch
        //          {
        //          }
        //      }
        //  }

        protected void btnAllClaims_Click(object sender, EventArgs e)
        {
            Response.Redirect("AllClaims.aspx?id=0");
        }
    }
}