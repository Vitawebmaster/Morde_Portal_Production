//using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Security.Cryptography;
using System.Web.UI.HtmlControls;
using System.Data.OleDb;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System.IO;
using CEMS.Utility.BusinessComponentUtility;

public partial class POPayment : System.Web.UI.Page
{
    IPOPaymentPresenter pOPaymentPresenter = (new Resolver()).ResolverPOPaymentPresenter();
    POPaymentDTO pOPaymentDTO = new POPaymentDTO();
    string strSearch = "";
    string SearchType = "";
    string chkbox1;
    //string VendorID, VendorName, POID, POStatus, InvoiceID, InvoiceAmount, paymentmode, Instrumentno, paidAmount, paydate;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            //(this.Master as CEMS_Revamp).SetPageName("Purchase Order Payment");
            //FillPaymentModeDropDown();
            ShowDataInGridOnPageLoad();
        }
    }

    private void ShowDataInGridOnPageLoad()
    {
        // SOPaymentManager obj = new SOPaymentManager();
        DataSet ds = pOPaymentPresenter.FillDataInGrid();
        if (Common.IsValidDataSet(ds))
        {
            gvPOHistory.DataSource = ds;
            gvPOHistory.DataBind();
        }
        else
        {
            gvPOHistory.DataSource = null;
            gvPOHistory.DataBind();
        }
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> GetVendors(string prefixText, int count)
    {
        DataSet dsDetails = new DataSet();
        SqlParameter[] parameter = new SqlParameter[2];

        parameter[0] = new SqlParameter("@prefixText", prefixText);
        parameter[1] = new SqlParameter("@VendorName", null);
        dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetVendors", parameter);
        List<string> Vendor = new List<string>();
        string vName;
        foreach (DataRow row in dsDetails.Tables[0].Rows)
        {
            vName = row["VendorName"].ToString();
            Vendor.Add(vName);
        }

        return Vendor;
    }
    protected void txtPONo_TextChanged(object sender, EventArgs e)
    {
        //GridView GrdRights = (GridView)gvVendorDetails.FindControl("vendorID");
        //hfVendorID.Value = GrdRights;

        //POPaymentManager POP = new POPaymentManager();
        //DataSet dsDetails = new DataSet();
        
        pOPaymentDTO.POID = txtPONo.Text;
        DataSet dsDetails = pOPaymentPresenter.GetVendors_POPayment(pOPaymentDTO);

        //dsDetails = POP.GetPOPaymentDetails();
        
        if (dsDetails.Tables[0].Rows.Count > 0)
        {

            gvVendorDetails.DataSource = dsDetails;
            gvVendorDetails.DataBind();
        }
        else
        {
            gvVendorDetails.DataSource = null;
            gvVendorDetails.DataBind();
        }

        FillPaymentModeDropDown();
    }


    protected void btnPayment_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowFormWarehouse() ;", true);

        string sp_name = "Proc_CEMSRevamp_PaymentHistory";
        try
        {

            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);

            if (ds.Tables[0].Rows.Count > 0)
            {
                gvPOHistory.DataSource = ds.Tables[0];
                gvPOHistory.DataBind();
            }
            else
            {
                gvPOHistory.DataSource = null;
                gvPOHistory.DataBind();
            }
        }
        catch
        {
            throw;
        }

        //// string InvoiceID = lblInvoiceID.Text;

        //CheckBox chkbox = new CheckBox();
        ////CheckBox chkbox = (CheckBox)row.FindControl("chboxGrid");
        //int Rows = gvVendorDetails.Rows.Count;

        //for (int i = 0; i < Rows; i++)
        //{
        //    chkbox = (CheckBox)gvVendorDetails.Rows[i].FindControl("chboxGrid");
        //    Label lblInvoiceID = (Label)gvVendorDetails.Rows[i].FindControl("lblInvoiceID");
        //    if (chkbox.Checked)
        //    {

        //        SqlParameter[] param = new SqlParameter[1];
        //        param[0] = new SqlParameter("@InvoiceID", lblInvoiceID.Text);
        //        DataSet dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMS_PaymentDetails", param);
        //        if (Common.IsValidDataSet(dsDetails))
        //        {
        //            gvPayment.DataSource = dsDetails;
        //            gvPayment.DataBind();
        //        }
        //        else
        //        {
        //            gvPayment.DataSource = null;
        //            gvPayment.DataBind();
        //        }

        //        FillPaymentModeDropDown();


        //    }
        //}
    }

    private void FillPaymentModeDropDown()
    {
        //SOPaymentManager obj = new SOPaymentManager();
        foreach (GridViewRow row in gvVendorDetails.Rows)
        {

            DropDownList dp1 = (DropDownList)row.FindControl("ddlPaymentMode1");
            //DataSet ds1 = obj.GetPaymentMode();
            DataSet ds1 = pOPaymentPresenter.GetPaymentMode();
            for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
            {
                dp1.DataSource = ds1;
                dp1.DataTextField = "PaymentMode";
                dp1.DataValueField = "PaymentModeID";
                dp1.DataBind();
                dp1.Items.Insert(0, "Select");
            }

        }
    }
    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow row in gvVendorDetails.Rows)
        {
            LinkButton lblPONo = (LinkButton)row.FindControl("lblPONo");
            //Label lblPONo = (Label)row.FindControl("lblPONo");
            Label lblPOStatus = (Label)row.FindControl("lblPOStatus");
            Label lblDate = (Label)row.FindControl("lblDate");
            Label lblInvoiceNo = (Label)row.FindControl("lblInvoiceNo");
            Label lblInvoiceDate = (Label)row.FindControl("lblInvoiceDate");
            TextBox txtPaidAmount = (TextBox)row.FindControl("txtPaidAmount");
            DropDownList ddlPaymentmode1 = (DropDownList)row.FindControl("ddlPaymentmode1");
            TextBox txtInstrumentNO = (TextBox)row.FindControl("txtInstrumentNO");
            TextBox txtDate = (TextBox)row.FindControl("txtDate");
            TextBox txtInvoiceAmount = (TextBox)row.FindControl("txtInvoiceAmount");


            if (txtInstrumentNO.Text != "" && txtPaidAmount.Text != "" && txtDate.Text != "")
            {
                //pOPaymentDTO.VendorID = lblVendorID.Text;
                //pOPaymentDTO.POID = lblPOID.Text;
                //pOPaymentDTO.POStatus = lblPOStatus.Text;
                //pOPaymentDTO.InvoiceID = lblInvoiceID.Text;
                //pOPaymentDTO.InvoiceAmount = lblInvoiceAmount.Text;
                //pOPaymentDTO.paymentmode = ddlpaymentmod.Text;
                //pOPaymentDTO.Instrumentno = txtInstrumentno.Text;
                //pOPaymentDTO.paidAmount = txtPaidAmount.Text;
                //pOPaymentDTO.paydate = txtdate.Text;

                pOPaymentDTO.lblPONo = lblPONo.Text;
                pOPaymentDTO.lblPOStatus = lblPOStatus.Text;
                pOPaymentDTO.lblDate = lblDate.Text;
                pOPaymentDTO.lblInvoiceNo = lblInvoiceNo.Text;
                pOPaymentDTO.lblInvoiceDate = lblInvoiceDate.Text;
                pOPaymentDTO.txtPaidAmount = txtPaidAmount.Text;
                pOPaymentDTO.ddlPaymentmode1 = ddlPaymentmode1.Text;
                pOPaymentDTO.txtInstrumentNO = txtInstrumentNO.Text;
                pOPaymentDTO.txtDate = txtDate.Text;
                pOPaymentDTO.txtInvoiceAmount = txtInvoiceAmount.Text;

                //-----------------------------------------------------------------------------------------------------
                //SqlParameter[] parameter = new SqlParameter[9];
                //parameter[0] = new SqlParameter("@VendorID", VendorID);
                //parameter[1] = new SqlParameter("@POID", POID);

                //parameter[2] = new SqlParameter("@PaymentStatus", "Paid");
                //parameter[3] = new SqlParameter("@invoiceID", InvoiceID);
                //parameter[4] = new SqlParameter("@POItemPrice", InvoiceAmount);
                //parameter[5] = new SqlParameter("@PaymentMode", ddlpaymentmod.SelectedValue);
                //parameter[6] = new SqlParameter("@InstrumentNo", Instrumentno);
                //parameter[7] = new SqlParameter("@PaymentDate ", paydate);
                //parameter[8] = new SqlParameter("@PaidAmount", paidAmount);
                //int resultso = DBConnection.ExecuteNonQuery("Proc_CEMS_Revamp_POPaymentInsert", parameter);

                int resultso = pOPaymentPresenter.InsertPOPayment(pOPaymentDTO);
                if (resultso > 0)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Payment has received Successfully!!!')", true);
                    ShowDataInGridOnPageLoad();
                    gvVendorDetails.DataSource = null;
                    gvVendorDetails.DataBind();
                    txtPONo.Text = "";
                    txtPONo.Visible = false;
                    
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Fill all Details!!!')", true);
                }
            }
        }
    }
    

    protected void gvVendorDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
        Control ctrl = e.CommandSource as Control;
        if (ctrl != null)
        {
            GridViewRow gvRow = ctrl.Parent.NamingContainer as GridViewRow;
            Label lblPOID = (Label)gvRow.FindControl("lblPOID");

            switch (e.CommandName)
            {
                case "SelectRow":
                    string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ';' });
                    string tempPOID1 = commandArgs[0];
                    string POID1;
                    POID1 = lblPOID.Text;
                    if (POID1 == tempPOID1)
                    {
                        SelectInvoiceDetails(POID1);
                        FillPaymentModeDropDown();
                    }

                    break;
            }
        }
    }
    private void SelectInvoiceDetails(string POID1)
    {

        string sp_name = "Proc_CEMS_PaymentDetails";
        DataSet ds;
        SqlParameter[] param = new SqlParameter[1];
        param[0] = new SqlParameter("@POID", POID1);

        try
        {

            ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);

            if (ds.Tables[0].Rows.Count > 0)
            {
                gvPayment.DataSource = ds.Tables[0];
                gvPayment.DataBind();
            }
            else
            {
                gvPayment.DataSource = null;
                gvPayment.DataBind();
            }
        }
        catch
        {
            throw;
        }
    }

    protected void gvPayment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                Label lblPOID = (Label)e.Row.FindControl("lblPOID");
                Label lblInvoiceID = (Label)e.Row.FindControl("lblInvoiceID");
                Label lblInvoAmount = (Label)e.Row.FindControl("lblInvoAmount");
                Label lblBalance = (Label)e.Row.FindControl("lblInvoiceBal");
                string POID = lblPOID.Text;
                string InvoiceID = lblInvoiceID.Text;

                DataSet dsBalamt = new DataSet();
                string SP_Text = "Proc_CEMSRevamp_BalnceInvoicePayment";
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@PONumber", POID);
                param[1] = new SqlParameter("@InvoiceID", InvoiceID);

                dsBalamt = DBConnection.ExecuteDataSetSPDB(SP_Text, param);

                decimal InvoiceBal = Convert.ToDecimal(lblInvoAmount.Text);
                decimal Bal = 0;

                if (dsBalamt.Tables[0].Rows.Count > 0)
                {
                    DataRow DrEditUser = dsBalamt.Tables[0].Rows[0];
                    Bal = Convert.ToDecimal(DrEditUser["InvoiceBalance"].ToString());
                    lblBalance.Text = Convert.ToDecimal(Bal).ToString();
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
    protected void gvVendorDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    try
        //    {

        //        Label lblPOID = (Label)e.Row.FindControl("lblPOID");

        //        //Label lblItemPrice = (Label)e.Row.FindControl("lblItemPrice");
        //        Label lblBalance = (Label)e.Row.FindControl("lblBalance");
        //        string POID = lblPOID.Text;
        //        //string ItemID = lblItemID.Text;

        //        DataSet dsBalamt = new DataSet();
        //        string SP_Text = "Proc_CEMS_Revamp_PoInvoicePaymentBalance";
        //        SqlParameter[] param = new SqlParameter[1];
        //        param[0] = new SqlParameter("@PONumber", POID);
        //        dsBalamt = DBConnection.ExecuteDataSetSPDB(SP_Text, param);

        //        //decimal ItemPrice = Convert.ToDecimal(lblItemPrice.Text);
        //        decimal Bal = 0;

        //        if (dsBalamt.Tables[0].Rows.Count > 0)
        //        {
        //            DataRow DrEditUser = dsBalamt.Tables[0].Rows[0];
        //            Bal = Convert.ToDecimal(DrEditUser["POBalance"].ToString());
        //            lblBalance.Text = Convert.ToDecimal(Bal).ToString();
        //        }
        //        else
        //        {

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {

        strSearch = txtSearch.Text;
        SearchType = ddlSearchTearm.SelectedValue;
        FillPaymentSearchGrid(strSearch, SearchType);
    }

    private void FillPaymentSearchGrid(string strSearch, string SearchType)
    {
        //POPaymentManager obj = new POPaymentManager();
        //DataSet dsDetails = obj.GetSearchPayment(strSearch, SearchType);
        pOPaymentDTO.searchTearm = strSearch;
        pOPaymentDTO.searchType = SearchType;
        DataSet dsDetails = pOPaymentPresenter.GetSearchPayment(pOPaymentDTO);
        if (Common.IsValidDataSet(dsDetails))
        {
            gvPOHistory.DataSource = dsDetails;
            gvPOHistory.DataBind();
        }
        else
        {
            gvPOHistory.DataSource = null;
            gvPOHistory.DataBind();
        }
    }

    protected void btnclr_Click(object sender, EventArgs e)
    {
        txtSearch.Text = "";
        ddlSearchTearm.SelectedIndex = 0;
        txtPONo.Text = "";
        txtPONo.Visible = false;
        gvVendorDetails.DataSource = null;
        gvVendorDetails.DataBind();
        ShowDataInGridOnPageLoad();
    }

    protected void btnCreateLead_Click(object sender, EventArgs e)
    {
        txtPONo.Visible = true;
    }

   
}