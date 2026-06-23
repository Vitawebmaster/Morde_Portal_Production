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
using System.Drawing;
using System.Configuration;
using System.Data.SqlClient;

public partial class SOPayment : System.Web.UI.Page
{
    SOPaymentDTO sopaymentdto = new SOPaymentDTO();
    ISOPaymentPresenter sopaymentPresenter = (new Resolver()).ResolverSOPaymentPresenter();
    public string strSearch, SearchType, CustomerID;
    DataTable dtPart = new DataTable();
    decimal balance;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            // SetData();
            //  FillGrid();
            FillPaymentModeDropDown();
            FillStatusDropDown();
      //      txtBalanceAmount.Enabled = false;
            txtBillNO.Enabled = false;
            txtTotalAmount.Enabled = false;
            txtBalanceAmount.Enabled = false;
            txtTotalAssignedAmount.Text = "0000";
            
        }
    }

    private void SetData()
    {
        // (this.Master as CEMS_Revamp).SetPageName("SO Payment");
        //   Fillpop();
        //  FillPaymentModeDropDown();
    }

    protected void btnInstrumentBalance_Click(object sender, EventArgs e)
    {
        Response.Redirect("SOInstrumentAmount.aspx?id=0");
    }


    private void FillGrid()
    {
        string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
        sopaymentdto.dealerID = DealerID;
        DataSet ds = sopaymentPresenter.SOPaymentDetails(sopaymentdto);
        if (Common.IsValidDataSet(ds))
        {
            gvSOPayment.DataSource = ds;
            gvSOPayment.DataBind();
            gvSOPayment.UseAccessibleHeader = true;
            gvSOPayment.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
        else
        {
            gvSOPayment.DataSource = null;
            gvSOPayment.DataBind();
        }
    }


    //private void Fillpop()
    //{
    //    //SOPaymentManager obj = new SOPaymentManager();
    //    //DataSet ds = obj.SOPaydetail();
    //    //if (Common.IsValidDataSet(ds))
    //    //{
    //    //    gvPayment.DataSource = ds;
    //    //    gvPayment.DataBind();
    //    //}
    //    //else
    //    //{
    //    //    gvPayment.DataSource = null;
    //    //    gvPayment.DataBind();
    //    //}
    //}
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> GetDetails(string prefixText)
    {
        DataSet dsDetails = new DataSet();
        //SqlParameter[] parameter = new SqlParameter[2];

        //parameter[0] = new SqlParameter("@prefixText", prefixText);
        //parameter[1] = new SqlParameter("@CompanyName", null);

        //dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_SearchCustomer_Web", parameter);
        dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "proc_CEMSRevamp_SearchCustomer_Web");
        List<string> parts = new List<string>();
        string cName;

        foreach (DataRow row in dsDetails.Tables[0].Rows)
        {

            cName = row["CustomerName"].ToString();

            parts.Add(cName);

        }

        return parts;
    }

    private void FillPaymentModeDropDown()
    {

        DataSet ds1 = new DataSet();
        ds1 = sopaymentPresenter.GetPaymentMode();


        if (ds1.Tables[0].Rows.Count > 0)
        {
            ddlPaymentMode.DataSource = ds1.Tables[0];
            ddlPaymentMode.DataTextField = "PaymentMode";
            ddlPaymentMode.DataValueField = "PaymentModeID";
            ddlPaymentMode.DataBind();
        }

    }

    protected void txtSearchTerm_TextChanged(object sender, EventArgs e)
    {
        DataSet dsDetails = new DataSet();
        //SqlParameter[] parameter = new SqlParameter[2];
        //parameter[0] = new SqlParameter("@prefixText", null);
        //parameter[1] = new SqlParameter("@CutomerName", txtSearchTerm.Text.Replace("'", "''"));

        //dsDetails = DBConnection.ExecuteDataSetSPDB("pro_CEMS_Revamp_FillSoPaymentGrid", parameter);

        //dsDetails = AutoComplete.FetchAutoComplete(null, txtSearchTerm.Text.Replace("'", "''"), "pro_CEMS_Revamp_FillSoPaymentGrid");
        dsDetails = AutoComplete.FetchAutoComplete(null, txtSearchTerm.Text.Replace("'", "''"), "proc_CEMSRevamp_SearchCustomer_Web");
        if (dsDetails.Tables[0].Rows.Count > 0)
        {
            Session["CustomerID"] = dsDetails.Tables[0].Rows[0]["CustomerID"].ToString();
        }

        //if (dsDetails.Tables[0].Rows.Count > 0)
        //{
        //    gvSOPayment.DataSource = dsDetails;
        //    gvSOPayment.DataBind();
        //}
        //else
        //{
        //    gvSOPayment.DataSource = null;
        //    gvSOPayment.DataBind();
        //}
        FillPaymentModeDropDown();
        FillStatusDropDown();

    }

    private void InsertToTemp()//InvoiceNo
    {
      
        ViewState["BillNO"] = txtBillNO.Text + "|";
        ViewState["InstrumentNo"] = txtInstrumentNo.Text + "|";
        ViewState["BankName"] = txtBankName.Text + "|";
        ViewState["BranchName"] = txtBranchName.Text + "|";
        ViewState["PaymentMode"] = ddlPaymentMode.Text + "|";
        ViewState["InstrumentAmount"] = txtInstrumentAmount.Text + "|";
        ViewState["ReceiveAmount"] = txtReceiveAmount.Text + "|";
        ViewState["TotalAmount"] = txtTotalAmount.Text + "|";
        ViewState["InstrumentBalance"] = txtInstrumentBalanceAmount.Text + "|";
        ViewState["Date"] = txtDate.Text + "|";
        CreateTablePart();
        clearPartsData();
    }

    public void clearPartsData()
    {

        ddlPaymentMode.SelectedIndex = -1;
        //  ViewState["InvoiceDate"] = null;
        ViewState["BillNO"] = null;

        ViewState["InstrumentNo"] = null;
        ViewState["BankName"] = null;
        ViewState["BranchName"] = null;
        ViewState["PaymentMode"] = null;
        ViewState["InstrumentAmount"] = null;
        ViewState["ReceiveAmount"] = null;
        ViewState["TotalAmount"] = null;
        ViewState["InstrumentBalance"] = null;
        ViewState["Date"] = null;
        //dtPart = null;
        //// Session["SelectedRecords2"] = null;
        //Session["TaxDetails"] = null;
        //gvTempPOPayment.DataSource = null;
        //gvTempPOPayment.DataBind();

    }

    public void CreateTablePart()
    {

        //   string[] sa = ViewState["InvoiceDate"].ToString().Split('|');
        string[] sa = ViewState["BillNO"].ToString().Split('|');

        string[] sb = ViewState["InstrumentNo"].ToString().Split('|');
        string[] sc = ViewState["BankName"].ToString().Split('|');
        string[] sd = ViewState["BranchName"].ToString().Split('|');
        string[] se = ViewState["PaymentMode"].ToString().Split('|');
        string[] sf = ViewState["InstrumentAmount"].ToString().Split('|');
        string[] sg = ViewState["ReceiveAmount"].ToString().Split('|');
        string[] sh = ViewState["TotalAmount"].ToString().Split('|');
        string[] si = ViewState["InstrumentBalance"].ToString().Split('|');
        string[] sj = ViewState["Date"].ToString().Split('|');


        int recordnum = sa.Length;
        int count = 0;
        dtPart = (DataTable)Session["SelectedRecords2"];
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
            //     dr["InvoiceDate"] = sa[j].ToString();
            dr["BillNO"] = sa[j].ToString();

            dr["InstrumentNo"] = sb[j].ToString();
            dr["BankName"] = sc[j].ToString();
            dr["BranchName"] = sd[j].ToString();
            dr["PaymentMode"] = se[j].ToString();
            dr["InstrumentAmount"] = sf[j].ToString();
            dr["ReceiveAmount"] = sg[j].ToString();
            dr["TotalAmount"] = sh[j].ToString();
            dr["InstrumentBalance"] = si[j].ToString();
            dr["Date"] = sj[j].ToString();
            dtPart.Rows.Add(dr);
        }
        Session["SelectedRecords2"] = dtPart;
        gvTempSOPayment.DataSource = dtPart;
        gvTempSOPayment.DataBind();
        if (gvTempSOPayment.Rows.Count <= 0)
        {
            dtPart = null;
            Session["SelectedRecords2"] = null;
            gvTempSOPayment.DataSource = null;
            gvTempSOPayment.DataBind();

        }
    }

    public DataTable createTableForPart()
    {
        dtPart = new DataTable();
        dtPart.Columns.Add("ID");

        //   dtPart.Columns.Add("InvoiceDate");
        dtPart.Columns.Add("BillNO");

        dtPart.Columns.Add("InstrumentNo");
        dtPart.Columns.Add("BankName");
        dtPart.Columns.Add("BranchName");
        dtPart.Columns.Add("PaymentMode");
        dtPart.Columns.Add("InstrumentAmount");
        dtPart.Columns.Add("ReceiveAmount");
        dtPart.Columns.Add("TotalAmount");
        dtPart.Columns.Add("InstrumentBalance");
        dtPart.Columns.Add("Date");


        dtPart.AcceptChanges();
        // Clearfields();
        return dtPart;




    }
      



    private void ShowSuccessToast(string Message)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm(); ShowSuccessToast('" + Message + "');", true);
    }

    private void ShowUnSuccessTost(string Message)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm();ShowUnSuccessToast('" + Message + "');", true);
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
        sopaymentdto.dealerID = DealerID;
       // sopaymentdto.Instrumentno = txtInstrumentNo.Text;
        //dealerpopaymentDTO.InvoiceNo = txtInvoiceAmount.Text;
        int result = 0, count = 0;
        if (gvTempSOPayment.Rows.Count > 0 && Session["SelectedRecords2"] != null)
        {
            DataTable dtparts1 = (DataTable)Session["SelectedRecords2"];
            for (int i = 0; i < dtparts1.Rows.Count; i++)
            {
                string EXPRPTID = dtparts1.Rows[i]["ID"].ToString();
                SqlParameter[] parameterParts = new SqlParameter[11];

                parameterParts[0] = new SqlParameter("@BillId", dtparts1.Rows[i]["BillNO"].ToString());
                parameterParts[1] = new SqlParameter("@InstrumentNo", dtparts1.Rows[i]["InstrumentNo"].ToString());
                parameterParts[2] = new SqlParameter("@BankName", dtparts1.Rows[i]["BankName"].ToString());
                parameterParts[3] = new SqlParameter("@BranchName", dtparts1.Rows[i]["BranchName"].ToString());
                parameterParts[4] = new SqlParameter("@PaymentMode", dtparts1.Rows[i]["PaymentMode"].ToString());
                parameterParts[5] = new SqlParameter("@InstrumentAmount", dtparts1.Rows[i]["InstrumentAmount"].ToString());
                parameterParts[6] = new SqlParameter("@ReceiveAmount", dtparts1.Rows[i]["ReceiveAmount"].ToString());
                parameterParts[7] = new SqlParameter("@TotalAmount", dtparts1.Rows[i]["TotalAmount"].ToString());
                parameterParts[8] = new SqlParameter("@InstrumentBalance", dtparts1.Rows[i]["InstrumentBalance"].ToString());
                parameterParts[9] = new SqlParameter("@Date", dtparts1.Rows[i]["Date"].ToString());
                parameterParts[10] = new SqlParameter("@DealerID", sopaymentdto.dealerID);




                result = DBConnection.ExecuteNonQuery("proc_CEMSRevamp_DMLSOPayment", parameterParts);

                if (result > 0)
                {
                    count++;
                }
            }
            if (count > 0)
            {
                Session["SelectedRecords2"] = null;
                Session["CustomerID"] = null;


                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Payment Done!!!')", true);
              
                count = 0;
                gvTempSOPayment.DataSource = null;
                gvTempSOPayment.DataBind();

                FillGrid();
            }
            // Clearfields();
            //ShowSuccessToast("Expense has been created successfully and your Expense Id is = " + ExpReportID.ToString() + "");



      
        ////  txtPassword.Text = Guid.NewGuid().ToString().Substring(0, 6);
        //bool result = false;
        ////    Roles = ddlRoleName.SelectedValue.ToString();
        //if (txtReceiveAmount.Text == "")
        //{
        //    lblValReceiveAmount.Visible = true;
        //}
        //else if (ddlPaymentMode.SelectedValue.ToString() == "")
        //{
        //    lblValPaymentMode.Visible = true;
        //}
        //else if (txtInstrumentNo.Text == "")
        //{
        //    lblValInstrumentNo.Visible = true;
        //}
        //else if (txtDate.Text.ToString() == "")
        //{
        //    lblValDate.Visible = true;
        //}



        //else
        //{
        // //   sopaymentdto.cutomerid = txtCustomerName.Text;
        //    sopaymentdto.billno = txtBillNO.Text;
        // //   sopaymentdto.status = ddlStatus.SelectedValue.ToString();
        // //   sopaymentdto.billno = txtBillNo.Text;
        //    sopaymentdto.amount = txtTotalAmount.Text;
        //    sopaymentdto.receiveamount = txtReceiveAmount.Text;
        //    sopaymentdto.paymentmod = ddlPaymentMode.SelectedValue.ToString();
        //    sopaymentdto.Instrumentno = txtInstrumentNo.Text;
        //    sopaymentdto.date = txtDate.Text;
        // //   sopaymentdto.BalanceAmount = Convert.ToString(Convert.ToDecimal(txtBalanceAmount.Text) - Convert.ToDecimal(txtReceiveAmount.Text));

        //    bool resultso = sopaymentPresenter.GetDMLSOPayment(sopaymentdto);


        //    if (resultso == true)
        //    {
        //        hfchkEdit.Value = "0";
        //        FillGrid();
        //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Payment Recieved  !!!')", true);

        //        FillGrid();
        //    }
        //    else
        //    {
        //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);

        //        FillGrid();
        //    }

        }
        //    int count = 0;
        //    int RowIndex = 0;
        //    //ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Only alert Message');", true);

        //    string cutomerid, sonumber, status, billno, amount, receiveamount, paymentmode, Instrumentno, date;
        //    CheckBox chk = new CheckBox();
        //    int Rows = gvSOPayment.Rows.Count;

        //    for (int i = 0; i < Rows; i++)
        //    {
        //        chk = (CheckBox)gvSOPayment.Rows[i].FindControl("chboxGrid");

        //        if (chk.Checked)
        //        {
        //            RowIndex = i;

        //            count = count + 1;

        //        }


        //    }
        //    for (int i = 0; i < Rows; i++)
        //    {
        //        chk = (CheckBox)gvSOPayment.Rows[i].FindControl("chboxGrid");

        //        if (count > 0)
        //        {
        //            if (chk.Checked)
        //            {
        //                HiddenField hfCustomerID1 = (HiddenField)gvSOPayment.Rows[RowIndex].FindControl("hfCustomerID");
        //                Label lblSONumber = (Label)gvSOPayment.Rows[i].FindControl("lblSONumber");
        //                Label lblStatus = (Label)gvSOPayment.Rows[i].FindControl("lblStatus");
        //                Label lblBillId = (Label)gvSOPayment.Rows[i].FindControl("lblBillId");
        //                Label lblTotalAmt = (Label)gvSOPayment.Rows[i].FindControl("lblTotalAmt");
        //                Label lblReceiveAmount = (Label)gvSOPayment.Rows[i].FindControl("lblReceiveAmount");
        //                HiddenField hfPaymentMode = (HiddenField)gvSOPayment.Rows[RowIndex].FindControl("hfPaymentMode");
        //                //Label lblPaymentMode = (Label)gvSOPayment.Rows[i].FindControl("lblPaymentMode");
        //                Label lblInstrumentNo = (Label)gvSOPayment.Rows[i].FindControl("lblInstrumentNo");
        //                // Label lblBalanceAmt = (Label)gvSOPayment.Rows[i].FindControl("lblBalanceAmt");
        //                Label lblDate = (Label)gvSOPayment.Rows[i].FindControl("lblDate");


        //                cutomerid = hfCustomerID1.Value;
        //                sonumber = lblSONumber.Text;
        //                status = lblStatus.Text;
        //                billno = lblBillId.Text;
        //                amount = lblTotalAmt.Text;
        //                receiveamount = lblReceiveAmount.Text;
        //                paymentmode = hfPaymentMode.Value;
        //                Instrumentno = lblInstrumentNo.Text;
        //                // BalanceAmt = lblBalanceAmt.Text;
        //                date = lblDate.Text;

        //                //SqlParameter[] parameter = new SqlParameter[9];
        //                //parameter[0] = new SqlParameter("@customerID", cutomerid);
        //                //parameter[1] = new SqlParameter("@sonumber", sonumber);
        //                //parameter[2] = new SqlParameter("@status", "7");
        //                //parameter[3] = new SqlParameter("@billno", billno);
        //                //parameter[4] = new SqlParameter("@amount", amount);
        //                //parameter[5] = new SqlParameter("@receiveamount", receiveamount);
        //                //parameter[6] = new SqlParameter("@paymentmode", ddlpaymentmod.SelectedValue);
        //                //parameter[7] = new SqlParameter("@Instrumentno", Instrumentno);
        //                //parameter[8] = new SqlParameter("@date", Convert.ToDateTime(date));


        //                //int resultso = DBConnection.ExecuteNonQuery("proc_CEMSRevamp_DMLSOPayment", parameter);
        //                sopaymentdto.cutomerid = hfCustomerID1.Value;
        //                sopaymentdto.sonumber = lblSONumber.Text;
        //                sopaymentdto.status = lblStatus.Text;
        //                sopaymentdto.billno = lblBillId.Text;
        //                sopaymentdto.amount = lblTotalAmt.Text;
        //                sopaymentdto.receiveamount = lblReceiveAmount.Text;
        //                sopaymentdto.paymentmod = hfPaymentMode.Value;
        //                sopaymentdto.Instrumentno = lblInstrumentNo.Text;
        //                sopaymentdto.date = lblDate.Text;
        //                int resultso = sopaymentPresenter.GetDMLSOPayment(sopaymentdto);
        //                if (resultso > 0)
        //                {

        //                    ShowSuccessToast("Payment has receive Successfully");
        //                    // txtSearchTerm.Text = "";
        //                    lblInstrumentNo.Text = "";
        //                    lblReceiveAmount.Text = "";
        //                    lblDate.Text = "";
        //                    //gvSOPayment.DataSource = null;
        //                    //gvSOPayment.DataBind();
        //                    // upRM.Update();

        //                }



        //            }

        //        }
        //        else
        //        {


        //            ShowUnSuccessTost("No Record Selected.");
        //        }

        //    }
    }


    protected void gvSOPayment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //     if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    CheckBox chkbox = (CheckBox)e.Row.FindControl("chboxGrid");
        //   // if (e.Row.Cells[3].Text == "BCA")
        //    if (txtBalanceAmount.Text==)
        //    {
        //        chboxGrid.Enabled = false;
        //    }
        //    else
        //    {
        //        chboxGrid.Enabled = true;
        //    }
        //}


        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    Label lblEnabled = (Label)e.Row.FindControl("lblEnabled");

        //    CheckBox chkbox = (CheckBox)e.Row.FindControl("chboxGrid");
        //    if (lblEnabled.Text == "Disable")
        //    {
        //        chkbox.Enabled = false;
        //    }

        //    else
        //    {
        //        chkbox.Enabled = true;
        //    }
        //}




        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    try
        //    {

        //        Label lblsoNo1 = (Label)e.Row.FindControl("lblSONumber");
        //        Label lblBillNo = (Label)e.Row.FindControl("lblBillId");
        //        string sono = lblsoNo1.Text;
        //        string billno = lblBillNo.Text;
        //        DataSet dsBasQty = new DataSet();
        //        //string SP_Text = "Proc_CEMSRevamp_BalnceSOPayment";
        //        //SqlParameter[] param = new SqlParameter[2];
        //        //param[0] = new SqlParameter("@SONumber", sono);
        //        // param[1] = new SqlParameter("@BillNo", billno);

        //        //dsBasQty = DBConnection.ExecuteDataSetSPDB(SP_Text, param);
        //        sopaymentdto.sono = lblsoNo1.Text;
        //        sopaymentdto.billno = lblBillNo.Text;
        //        dsBasQty = sopaymentPresenter.GetBalnceSOPayment(sopaymentdto);
        //        TextBox lblReceiveamt = (TextBox)e.Row.FindControl("txtReciptAmount");
        //        Label lblBalance = (Label)e.Row.FindControl("lblBalanceAmt");
        //        //decimal lblRamt =Convert.ToDecimal(lblReceiveamt.Text);
        //        decimal Bal = 0;

        //        if (dsBasQty.Tables[0].Rows.Count > 0)
        //        {
        //            DataRow DrEditUser = dsBasQty.Tables[0].Rows[0];
        //            Bal = Convert.ToDecimal(DrEditUser["BalanceAmount"].ToString());
        //            if (DrEditUser["BalanceAmount"].ToString() == "")
        //            {
        //                lblBalance.Text = "0";
        //            }
        //            else
        //            {
        //                lblBalance.Text = Convert.ToDecimal(Bal).ToString();
        //            }

        //        }
        //        else
        //        {

        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //}
    }

    //protected void txtReciptAmount_TextChanged(object sender, EventArgs e)
    //{

    //        GridViewRow gvRow = gvSOPayment.Parent.NamingContainer as GridViewRow;
    //        TextBox lblReceiveamt = (TextBox)gvRow.FindControl("txtReciptAmount");
    //        Label lblBalance = (Label)gvRow.FindControl("lblBalanceAmt");
    //        decimal lblRamt = Convert.ToDecimal(lblReceiveamt.Text);
    //        decimal Bal = 0;
    //        DataSet ds= new DataSet();
    //        DataRow DrEditUser = ds.Tables[0].Rows[0]; 
    //        Bal = Convert.ToDecimal(DrEditUser["BalanceAmount"].ToString());
    //        balance = (Bal);


    //        if (lblRamt >= Bal)
    //        {
    //            DBConnection.Show("Can not receive more then balance amount");
    //        }
    //        else
    //        {

    //        }


    //}
    protected void btnCreateLead_Click(object sender, EventArgs e)
    {
        btnAdd.Visible = true;

        DataSet dsBasQty = new DataSet();
        string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
        sopaymentdto.dealerID = DealerID;
        if (Session["CustomerID"] != null && txtSearchTerm.Text!="")
        {
            sopaymentdto.cutomerid = Session["CustomerID"].ToString();
        }
        else
        {
            sopaymentdto.cutomerid = "";

        }
        dsBasQty = sopaymentPresenter.GetCustomerPaymentHistory(sopaymentdto);

        if (Common.IsValidDataSet(dsBasQty))
        {
            gvSOPayment.DataSource = dsBasQty;
            gvSOPayment.DataBind();
            gvSOPayment.UseAccessibleHeader = true;
            gvSOPayment.HeaderRow.TableSection = TableRowSection.TableHeader;
            Session.Remove("CustomerID");
        }
        else
        {
            gvSOPayment.DataSource = null;
            gvSOPayment.DataBind();
        }
        //  FillGrid();
    }

    private void FillShowSOPaymentGrid()
    {
        //sopaymentdto.Name = txtSearch.Text;
        //DataSet dsDetails = sopaymentPresenter.ShowSOPaymentGrid(sopaymentdto);//strSearch, SearchType
        //if (Common.IsValidDataSet(dsDetails))
        //{
        //    gvPayment.DataSource = dsDetails;
        //    gvPayment.DataBind();
        //}
        //else
        //{
        //    gvPayment.DataSource = null;
        //    gvPayment.DataBind();
        //}
    }

    protected void gvPayment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        //gvPayment.PageIndex = e.NewPageIndex;
        //Fillpop();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {

        //strSearch = txtSearch.Text;
        //SearchType = ddlSearchTearm.SelectedValue;
        //FillSearchGrid(strSearch, SearchType);
    }

    //protected void gvPayment_PreRender(object sender, EventArgs e)
    //{

    //}

    private void FillSearchGrid(string strSearch, string SearchType)
    {
        //// SOPaymentManager obj = new SOPaymentManager();
        // sopaymentdto.searchType = SearchType;
        // sopaymentdto.searchTearm = strSearch;
        // DataSet dsDetails = sopaymentPresenter.GetSearch(sopaymentdto);//strSearch, SearchType
        // if (Common.IsValidDataSet(dsDetails))
        // {
        //     gvPayment.DataSource = dsDetails;
        //     gvPayment.DataBind();
        // }
        // else
        // {
        //     gvPayment.DataSource = null;
        //     gvPayment.DataBind();
        // }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        ////   txtSearch.Text = "";
        //   txtSearchTerm.Text = "";
        // // ddlSearchTearm.SelectedIndex = 0;
        //   gvPayment.DataSource = null;
        //   gvPayment.DataBind();
        //   gvSOPayment.DataSource = null;
        //   gvSOPayment.DataBind();
        //   //Fillpop();
    }

    protected void gvSOPayment_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        //if (e.CommandName == "cmdEdit")
        //{
        //    txtCustomerName.Enabled = false;
        //    txtSONumber.Enabled = false;
        //    txtBillNo.Enabled = false;
        //    txtTotalAmount.Enabled = false;
        //    txtBalanceAmount.Enabled = false;
        //    txtStatus.Enabled = false;
        //    hfchkEdit.Value = "1";
        //    int RowIndex = Convert.ToInt32(e.CommandArgument);


        //    HiddenField hfCustomerID1 = (HiddenField)gvSOPayment.Rows[RowIndex].FindControl("hfCustomerID");
        //    Label lblSONumber = (Label)gvSOPayment.Rows[RowIndex].FindControl("lblSONumber");
        //    Label lblBillId = (Label)gvSOPayment.Rows[RowIndex].FindControl("lblBillId");
        //    Label lblTotalAmt = (Label)gvSOPayment.Rows[RowIndex].FindControl("lblTotalAmt");
        //    Label lblBalanceAmt = (Label)gvSOPayment.Rows[RowIndex].FindControl("lblBalanceAmt");
        //    Label lblStatus = (Label)gvSOPayment.Rows[RowIndex].FindControl("lblStatus");
        //    Label lblReceiveAmount = (Label)gvSOPayment.Rows[RowIndex].FindControl("lblReceiveAmount");
        //    HiddenField hfPaymentMode = (HiddenField)gvSOPayment.Rows[RowIndex].FindControl("hfPaymentMode");
        //    Label lblInstrumentNo = (Label)gvSOPayment.Rows[RowIndex].FindControl("lblInstrumentNo");
        //    Label lblDate = (Label)gvSOPayment.Rows[RowIndex].FindControl("lblDate");

        //   // hfCustomerID.Value = hfCustomerID1.Value;

        //    txtCustomerName.Text = hfCustomerID1.Value;
        //    txtSONumber.Text = lblSONumber.Text;
        //    txtBillNo.Text = lblBillId.Text;
        //    txtTotalAmount.Text = lblTotalAmt.Text;
        //    txtBalanceAmount.Text = lblBalanceAmt.Text;
        //    txtStatus.Text = lblStatus.Text;
        //    txtReceiveAmount.Text = lblReceiveAmount.Text;
        //    try
        //    {
        //        ddlPaymentMode.SelectedValue = hfPaymentMode.Value;
        //    }
        //    catch
        //    {

        //    }
        //    txtInstrumentNo.Text = lblInstrumentNo.Text;
        //    txtDate.Text = lblDate.Text;

        //}


    }


    private void FillStatusDropDown()
    {

        //DataSet ds1 = new DataSet();
        //ds1 = sopaymentPresenter.GetStatusddl();


        //if (ds1.Tables[0].Rows.Count > 0)
        //{
        //    ddlStatus.DataSource = ds1.Tables[0];
        //    ddlStatus.DataTextField = "Status";
        //    ddlStatus.DataValueField = "SalesOrderStatusID";
        //    ddlStatus.DataBind();
        //}

    }



    protected void Button1_Click(object sender, EventArgs e)
    {

        Button1.Visible = false;

        btnAddGD.Visible = true;

        int counter = 0;
        hfchkEdit.Value = "1";
        CheckBox chkbox = new CheckBox();
        int Rows = gvSOPayment.Rows.Count;
        int RowIndex = 0;
        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvSOPayment.Rows[i].FindControl("chboxGrid");

            if (chkbox.Checked)
            {
                RowIndex = i;
                counter++;

            }
        }

        if (counter > 1 || counter < 1)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select only one Checkbox')", true);
            btnAddGD.Visible = false;
            Button1.Visible = true;

        }

        else
        {
            //   txtCustomerName.Enabled = false;
            txtBillNO.Enabled = false;
            //   txtBillNo.Enabled = false;
            txtTotalAmount.Enabled = false;
            //    txtBalanceAmount.Enabled = false;
            //  txtStatus.Enabled = false;
            //hfchkEdit.Value = "1";
            //    int RowIndex = Convert.ToInt32(e.CommandArgument);


            HiddenField hfCustomerID1 = (HiddenField)gvSOPayment.Rows[RowIndex].FindControl("hfCustomerID");
            Label lblSONumber = (Label)gvSOPayment.Rows[RowIndex].FindControl("lblSONumber");
            Label lblBillId = (Label)gvSOPayment.Rows[RowIndex].FindControl("lblBillId");
            Label lblTotalAmt = (Label)gvSOPayment.Rows[RowIndex].FindControl("lblTotalAmt");
            Label lblBalanceAmt = (Label)gvSOPayment.Rows[RowIndex].FindControl("lblBalanceAmt");
            HiddenField hfStatus = (HiddenField)gvSOPayment.Rows[RowIndex].FindControl("hfStatus");
            Label lblReceiveAmount = (Label)gvSOPayment.Rows[RowIndex].FindControl("lblReceiveAmount");
            HiddenField hfPaymentMode = (HiddenField)gvSOPayment.Rows[RowIndex].FindControl("hfPaymentMode");
            Label lblInstrumentNo = (Label)gvSOPayment.Rows[RowIndex].FindControl("lblInstrumentNo");
            Label lblDate = (Label)gvSOPayment.Rows[RowIndex].FindControl("lblDate");

            // hfCustomerID.Value = hfCustomerID1.Value;

            //   txtCustomerName.Text = hfCustomerID1.Value;
            txtBillNO.Text = lblBillId.Text;
            //   txtBillNo.Text = lblBillId.Text;
            txtTotalAmount.Text = lblTotalAmt.Text;

            txtReceiveAmount.Text = lblTotalAmt.Text;

            if(txtBalanceAmount.Text=="")
            {
                txtBalanceAmount.Text = lblTotalAmt.Text;
            }
            else
            {
            txtBalanceAmount.Text = lblBalanceAmt.Text;
            }
            //try
            //{
            //    ddlStatus.SelectedValue = hfStatus.Value;
            //}
            //catch
            //{

            //}

            // txtStatus.Text = lblStatus.Text;
            //  txtReceiveAmount.Text = lblReceiveAmount.Text;
            try
            {
                ddlPaymentMode.SelectedValue = hfPaymentMode.Value;
            }
            catch
            {

            }

        }
  }
        
      


    

 

    protected void ddlPaymentMode_TextChanged(object sender, EventArgs e)
    {
        //ddlPaymentMode.Enabled = false;
    }

    protected void txtInstrumentNo_TextChanged(object sender, EventArgs e)
    {
       // txtInstrumentNo.Enabled = false;
    }

    protected void txtInstrumentAmount_TextChanged1(object sender, EventArgs e)
    {
       // txtInstrument_Amount.Text = txtInstrumentAmount.Text;
        txtInstrumentBalanceAmount.Text = txtInstrumentAmount.Text;
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        if (txtBankName.Text == "")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter bank name!!!')", true);
        }
        else if (txtBranchName.Text == "")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter branch name!!!')", true);
        }

        else if (ddlPaymentMode.SelectedItem.Text == "Select")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter payment mode!!!')", true);
        }
        else if (txtInstrumentNo.Text == "")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter Instrument No!!!')", true);
        }
        else if (txtInstrumentAmount.Text == "")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter Instrument Amount!!!')", true);
        }

        else if (txtReceiveAmount.Text == "")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter Assigned Amount!!!')", true);
        }
        else if (txtDate.Text == "")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter Date!!!')", true);
        }
        else
        {


            btnAddGD.Visible = false;
            Button1.Visible = true;


            Decimal Total =Decimal.Round((Convert.ToDecimal(txtReceiveAmount.Text)) + (Convert.ToDecimal(txtTotalAssignedAmount.Text)),0);
            txtTotalAssignedAmount.Text = Total.ToString();
            hfchkEdit.Value = "1";

            Decimal Total1 = Decimal.Round((Convert.ToDecimal(txtInstrumentAmount.Text)) - (Convert.ToDecimal(txtTotalAssignedAmount.Text)),0);
            txtInstrumentBalanceAmount.Text = Total1.ToString();

            InsertToTemp();

            if (txtInstrumentBalanceAmount.Text == "0")
            {
                txtBankName.Enabled = false;
                txtBranchName.Enabled = false;
                ddlPaymentMode.Enabled = false;
                txtInstrumentNo.Enabled = false;
                txtInstrumentAmount.Enabled = false;
                txtDate.Enabled = false;
              //  btnSubmit.Visible = true;
                btnAddGD.Visible = false;
                Button1.Visible = false;
            }
        }
    }


}



