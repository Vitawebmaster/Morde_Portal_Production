using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System.Configuration;

public partial class DebitNote : System.Web.UI.Page
{
    DebitNoteDTO debitnotedto = new DebitNoteDTO();
    IDebitNotePresenter debitnotePresenter = (new Resolver()).ResolverDebitNotePresenter();
    string ddlPO_In, UserID, DebitDate, Vendorname, InvoiceID, POID, DebitAmount;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Debit Note";

            hfUserID.Value = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            txtUser.Text = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
            //FillCreatedUser();

        }
    }
   

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> GetVendors(string prefixText, int count)
    {

        DataSet dsDetails = new DataSet();
        //SqlParameter[] parameter = new SqlParameter[2];

        //parameter[0] = new SqlParameter("@prefixText", prefixText);
        //parameter[1] = new SqlParameter("@VendorName", null);
        //dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetVendorsInvoice", parameter);
       dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "Proc_CEMSRevamp_GetVendorsDebitNote");//Proc_CEMSRevamp_GetVendorsdetails
        List<string> Vendor = new List<string>();
        string vName;
        foreach (DataRow row in dsDetails.Tables[0].Rows)
        {
            vName = row["VendorName"].ToString();
            Vendor.Add(vName);
        }

        return Vendor;
    }

    //[System.Web.Script.Services.ScriptMethod()]
    //[System.Web.Services.WebMethod]
    //public static List<string> Getinvoice(string prefixText, int count)
    //{

    //    DataSet dsDetails = new DataSet();
    //    SqlParameter[] parameter = new SqlParameter[2];

    //    parameter[0] = new SqlParameter("@prefixText", prefixText);
    //    parameter[1] = new SqlParameter("@InvoiceID", null);

    //    dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetVendorsInvoice", parameter);
    //    List<string> Vendor = new List<string>();
    //    string vName;
    //    foreach (DataRow row in dsDetails.Tables[0].Rows)
    //    {
    //        vName = row["InvoiceID"].ToString();
    //        Vendor.Add(vName);
    //    }

    //    return Vendor;
    //}
    protected void btnMakeDebit_Click(object sender, EventArgs e)
    {

        DebitDate = txtDate.Text;
        Vendorname = txtVendorName.Text;
       InvoiceID = ddlInvoiceNo.SelectedValue;
        POID = txtPurchaseOrder.Text;
        DebitAmount = txtDebitAmt.Text;

        //SqlParameter[] sparam = new SqlParameter[4];
        //sparam[0] = new SqlParameter("@POID", POID);
        //sparam[1] = new SqlParameter("@DebitDate", DebitDate);
        //sparam[2] = new SqlParameter("@DebitAmount", DebitAmount);
        //sparam[3] = new SqlParameter("@InvoiceID", InvoiceID);
        //int resultDebit = DBConnection.ExecuteNonQuery("Proc_CEMSRevamp_UpdateDebit", sparam);
        debitnotedto.InvoiceID = InvoiceID;
        debitnotedto.DebitAmount = DebitAmount;
        debitnotedto.DebitDate = DebitDate;
        debitnotedto.POID = POID;
        debitnotedto.VendorName = Vendorname;
        int ds = debitnotePresenter.UpdateDebit(debitnotedto);

        if (ds > 0)
        {
            ShowSuccessToast("Payment has receive Successfully");

            txtVendorName.Text = "";
            //txtInvoiceNo.Text=0;
            txtDate.Text = "";
            //txtPO.Text = "";
            txtDebitAmt.Text = "";
        }
        else
        {
            ShowUnSuccessTost("Oops some error occured");
        }

    }

    protected void btnMakeDebit_Click1(object sender, EventArgs e)
    {

    }

    private void ShowSuccessToast(string Message)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm(); ShowSuccessToast('" + Message + "');", true);
    }

    private void ShowUnSuccessTost(string Message)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm();ShowUnSuccessToast('" + Message + "');", true);
    }

    protected void txtinvoice_TextChanged(object sender, EventArgs e)
    {
        DataSet ds = new DataSet();
        //string sp_name = "Proc_CEMSRevamp_GetInvoicePO";
        //SqlParameter[] param = new SqlParameter[1];
        //param[0] = new SqlParameter("@InvoiceID", ddlInvoice.SelectedValue);
      //  debitnotedto.InvoiceID = ddlInvoiceNo.SelectedValue;
        ds = debitnotePresenter.GetVendorsInvoice(debitnotedto);
        try
        {
           // ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);
            if (ds.Tables[0].Rows.Count > 0)
            {

                //txtPO.Text = ds.Tables[0].Rows[0]["POID"].ToString();
            }
        }
        catch (Exception ex)
        {

        }

    }
    protected void ddlInvoice_TextChanged(object sender, EventArgs e)
    {
        
    }
    protected void txtVendorName_TextChanged(object sender, EventArgs e)
    {
        DataSet ds = new DataSet();
        //string sp_name = "Proc_CEMSRevamp_GetVendorsInvoice";
        //SqlParameter[] param = new SqlParameter[1];
        //param[0] = new SqlParameter("@VendorName", txtVendorName.Text);
        debitnotedto.VendorName = txtVendorName.Text;
        ds = debitnotePresenter.GetVendorsInvoice(debitnotedto);
        try
        {
          // ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlInvoiceNo.DataSource = ds.Tables[0];
                ddlInvoiceNo.DataValueField = "POReceiptID";
                ddlInvoiceNo.DataTextField = "InvoiceNo";
                ddlInvoiceNo.DataBind();
            }
            else
            {
                ddlInvoiceNo.DataSource = null;
                ddlInvoiceNo.DataBind();
            }
            ddlInvoiceNo.Items.Insert(0, "Select");
        }
        catch (Exception ex)
        {

        }
    }
    protected void ddlInvoice_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataSet ds = new DataSet();
        //string sp_name = "Proc_CEMSRevamp_GetInvoicePO";
        //SqlParameter[] param = new SqlParameter[1];
        //param[0] = new SqlParameter("@InvoiceID", ddlInvoice.SelectedValue);
       // debitnotedto.Invoice = ddlInvoiceNo.SelectedValue;
        ds = debitnotePresenter.GetInvoicePO(debitnotedto);

        try
        {
           // ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);
            if (ds.Tables[0].Rows.Count > 0)
            {

                //txtPO.Text = ds.Tables[0].Rows[0]["POID"].ToString();
            }
        }
        catch (Exception ex)
        {

        }
    }
    
}