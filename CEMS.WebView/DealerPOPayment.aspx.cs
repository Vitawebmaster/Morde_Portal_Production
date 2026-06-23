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

namespace CEMS.WebView
{
    public partial class DealerPOPayment : System.Web.UI.Page
    {

        DealerPOPaymentDTO dealerpopaymentDTO = new DealerPOPaymentDTO();
        IDealerPOPaymentPresenter dealerpopaymentPresenter = (new Resolver()).ResolverDealerPOPaymentPresenter();
        DataTable dtPart = new DataTable();
        int POPaymentID;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillGrid();
                FillPaymentModeDropDown();
                FillStatusDropDown();
                txtInvoiceAmount.Enabled = false;
                txtInvoiceNo.Enabled = false;
                txtTotalAssignedAmount.Text = "0000";
                // txtInvoiceDate.Enabled = false;
                txtInstrumentBalanceAmount.Enabled = false;
                txtBalanceAmount.Enabled = false;
                txtTotalAssignedAmount.Enabled = false;
            }
        }

        protected void btnInstrumentBalance_Click(object sender, EventArgs e)
        {
            Response.Redirect("InstrumentBalance.aspx?id=0");
        }

        private void FillGrid()
        {
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            dealerpopaymentDTO.dealerID = DealerID;
            DataSet ds = dealerpopaymentPresenter.POPaymentDetails(dealerpopaymentDTO);
            if (Common.IsValidDataSet(ds))
            {
                gvDealerPoPayment.DataSource = ds;
                gvDealerPoPayment.DataBind();
                gvDealerPoPayment.UseAccessibleHeader = true;
                gvDealerPoPayment.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvDealerPoPayment.DataSource = null;
                gvDealerPoPayment.DataBind();
            }
        }

        private void FillPaymentModeDropDown()
        {

            DataSet ds1 = new DataSet();
            ds1 = dealerpopaymentPresenter.GetPaymentMode();


            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlPaymentMode.DataSource = ds1.Tables[0];
                ddlPaymentMode.DataTextField = "PaymentMode";
                ddlPaymentMode.DataValueField = "PaymentModeID";
                ddlPaymentMode.DataBind();
            }

        }


        private void FillStatusDropDown()
        {

            //DataSet ds1 = new DataSet();
            //ds1 = dealerpopaymentPresenter.GetStatusddl();


            //if (ds1.Tables[0].Rows.Count > 0)
            //{
            //    ddlStatus.DataSource = ds1.Tables[0];
            //    ddlStatus.DataTextField = "POStatus";
            //    ddlStatus.DataValueField = "POStatusID";
            //    ddlStatus.DataBind();
            //}

        }

        protected void btnCreateLead_Click(object sender, EventArgs e)
        {
            // FillGrid();
        }

        protected void btnPayment_Click(object sender, EventArgs e)
        {


         

            btnPayment.Visible = false;
            Button1.Visible = true;
            int counter = 0;
            hfchkEdit.Value = "1";
            CheckBox chkbox = new CheckBox();
            int Rows = gvDealerPoPayment.Rows.Count;
            int RowIndex = 0;
            // chkbox = (CheckBox)gvDealerPoPayment.FindControl("chboxGrid");

            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDealerPoPayment.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    counter++;

                }
            }

            if (counter > 1 || counter < 1)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select only one Checkbox')", true);

                btnPayment.Visible = true;

                Button1.Visible = false;
            }
            else
            {
                //if (counter>0)
                //   {

                //for (int i = 0; i < Rows; i++)
                //{
                //   chkbox = (CheckBox)gvDealerPoPayment.Rows[i].FindControl("chboxGrid");


                //    txtPONo.Enabled = false;
                //   txtPODate.Enabled = false;
                txtInvoiceNo.Enabled = false;
                //   txtInvoiceDate.Enabled = false;
                txtInvoiceAmount.Enabled = false;
                //    txtPOAmount.Enabled = false;
                txtInstrumentBalanceAmount.Enabled = false;
                hfchkEdit.Value = "1";
                //   int RowIndex = Convert.ToInt32(e.CommandArgument);


                Label lblPONo = (Label)gvDealerPoPayment.Rows[RowIndex].FindControl("lblPONo");
                Label lblPODate = (Label)gvDealerPoPayment.Rows[RowIndex].FindControl("lblPODate");
                Label lblInvoiceNo = (Label)gvDealerPoPayment.Rows[RowIndex].FindControl("lblInvoiceNo");
                Label lblInvoiceDate = (Label)gvDealerPoPayment.Rows[RowIndex].FindControl("lblInvoiceDate");
                Label lblInvoiceAmount = (Label)gvDealerPoPayment.Rows[RowIndex].FindControl("lblInvoiceAmount");
                Label lblPOAmount = (Label)gvDealerPoPayment.Rows[RowIndex].FindControl("lblPOAmount");
                Label lblPaidAmount = (Label)gvDealerPoPayment.Rows[RowIndex].FindControl("lblPaidAmount");
                //  HiddenField hfPaymentMode = (HiddenField)gvDealerPoPayment.Rows[RowIndex].FindControl("hfPaymentMode");
                Label lblInstrumentNo = (Label)gvDealerPoPayment.Rows[RowIndex].FindControl("lblInstrumentNo");
                //Label lblSettlementAmount = (Label)gvDealerPoPayment.Rows[RowIndex].FindControl("lblSettlementAmount");
                Label lblBalanceAmount = (Label)gvDealerPoPayment.Rows[RowIndex].FindControl("lblBalanceAmount");
                Label lblDate = (Label)gvDealerPoPayment.Rows[RowIndex].FindControl("lblDate");
                // Label lblTotalAssignedAmount = (Label)gvDealerPoPayment.Rows[RowIndex].FindControl("lblTotalAssignedAmount");
                HiddenField hfStatus = (HiddenField)gvDealerPoPayment.Rows[RowIndex].FindControl("hfStatus");


                //int Total = ((Convert.ToInt32(txtInvoiceAmount.Text)) + (Convert.ToInt32(lblTotalAssignedAmount.Text)));
                //txtTotalAssignedAmount.Text = Total.ToString();
                //hfchkEdit.Value = "1";




                //  Label lblSettlementAmount = (Label)gvDealerPoPayment.Rows[RowIndex].FindControl("lblSettlementAmount");

                //     hfCustomerID.Value = hfCustomerID1.Value;

                //  txtPONo.Text = lblPONo.Text;
                //   txtPODate.Text = lblPODate.Text;
                txtInvoiceNo.Text = lblInvoiceNo.Text;
                //  txtInvoiceDate.Text = lblInvoiceDate.Text;
                txtInvoiceAmount.Text = lblInvoiceAmount.Text;
                txtAssignedAmount.Text = lblInvoiceAmount.Text;
                //    txtPOAmount.Text = lblPOAmount.Text;
                //   txtPaidAmount.Text = lblPaidAmount.Text;
                if (lblBalanceAmount.Text == "")
                {
                    txtBalanceAmount.Text = lblInvoiceAmount.Text;
                }
                else
                {
                    txtBalanceAmount.Text = lblBalanceAmount.Text;
                }
                try
                {
                    ddlPaymentMode.SelectedValue = hfPaymentMode.Value;
                }
                catch
                {

                }

               

              

                //  txtInstrumentNo.Text = lblInstrumentNo.Text;

                //txtSettlementAmount.Text = lblSettlementAmount.Text;

                //int Total = (Convert.ToInt32(txtInvoiceAmount.Text)) + (Convert.ToInt32(txtSettlementAmount.Text));
                //txtSettlementAmount.Text = Total.ToString();


                //  txtDate.Text = lblDate.Text;
                //try
                //{
                //    ddlStatus.SelectedValue = hfStatus.Value;
                //}
                //catch
                //{

                //}
                // }



                //}
                // else //if (chkbox.Checked == false)
                // {
                // RowIndex = i;
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select the Checkbox')", true);

                //txtPONo.Enabled = false;
                //txtPODate.Enabled = false;
                //txtInvoiceNo.Enabled = false;
                //txtInvoiceDate.Enabled = false;
                //txtInvoiceAmount.Enabled = false;
                //txtPOAmount.Enabled = false;
                //txtBalanceAmount.Enabled = false;
                //txtInstrumentNo.Enabled = false;
                //ddlPaymentMode.Enabled = false;
                //txtDate.Enabled = false;
                //ddlStatus.Enabled = false;
                //txtPaidAmount.Enabled = false;
                // }




            }


        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            dealerpopaymentDTO.dealerID = DealerID;
            dealerpopaymentDTO.InstrumentNo = txtInstrumentNo.Text;
            dealerpopaymentDTO.PaymentMode = ddlPaymentMode.SelectedValue.ToString();
            //dealerpopaymentDTO.InvoiceNo = txtInvoiceAmount.Text;
            int result = 0, count = 0;
            if (gvTempPOPayment.Rows.Count > 0 && Session["SelectedRecords2"] != null)
            {
                DataTable dtparts1 = (DataTable)Session["SelectedRecords2"];
                for (int i = 0; i < dtparts1.Rows.Count; i++)
                {
                    string EXPRPTID = dtparts1.Rows[i]["ID"].ToString();
                    SqlParameter[] parameterParts = new SqlParameter[11];

                    parameterParts[0] = new SqlParameter("@InvoiceNo", dtparts1.Rows[i]["InvoiceNo"].ToString());
                    parameterParts[1] = new SqlParameter("@BankName", dtparts1.Rows[i]["BankName"].ToString());
                    parameterParts[2] = new SqlParameter("@BranchName", dtparts1.Rows[i]["BranchName"].ToString());
                    parameterParts[3] = new SqlParameter("@InstrumentAmount", dtparts1.Rows[i]["InstrumentAmount"].ToString());
                    parameterParts[4] = new SqlParameter("@AssignedAmount", dtparts1.Rows[i]["AssignedAmount"].ToString());
                    parameterParts[5] = new SqlParameter("@InstrumentBalanceAmount", dtparts1.Rows[i]["InstrumentBalanceAmount"].ToString());
                    parameterParts[6] = new SqlParameter("@InvoiceAmount", dtparts1.Rows[i]["InvoiceAmount"].ToString());
                    parameterParts[7] = new SqlParameter("@Date", dtparts1.Rows[i]["Date"].ToString());
                    parameterParts[8] = new SqlParameter("@InstrumentNo", dealerpopaymentDTO.InstrumentNo);
                    parameterParts[9] = new SqlParameter("@DealerID", dealerpopaymentDTO.dealerID);
                    parameterParts[10] = new SqlParameter("@PaymentMode", dealerpopaymentDTO.PaymentMode);

                    //parameterParts[9] = new SqlParameter("@InvoiceDate", dealerpopaymentDTO.InvoiceDate);

                    result = DBConnection.ExecuteNonQuery("proc_CEMSMFPL_DML_InsertPOPayment_Web", parameterParts);

                    if (result > 0)
                    {
                        count++;
                    }
                }
                if (count > 0)
                {
                    Session["SelectedRecords2"] = null;
                    // Clearfields();
                    //ShowSuccessToast("Expense has been created successfully and your Expense Id is = " + ExpReportID.ToString() + "");
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Payment Done!!!')", true);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Expense has been created successfully and your Expense Id is = " + POPaymentID.ToString() + "')", true);
                    count = 0;
                    gvTempPOPayment.DataSource = null;
                    gvTempPOPayment.DataBind();

                    FillGrid();
                }
                // Clearfields();
                //ShowSuccessToast("Expense has been created successfully and your Expense Id is = " + ExpReportID.ToString() + "");
            }



            //bool result = false;
            ////    Roles = ddlRoleName.SelectedValue.ToString();

            ////if (txtPaidAmount.Text == "")
            ////{
            ////    lblValPaidAmount.Visible = true;
            ////}
            //if (txtInstrumentNo.Text == "")
            //{
            //    lblInstrumentNo.Visible = true;
            //}
            //else if (txtDate.Text == "")
            //{
            //    lblDate.Visible = true;
            //}
            //else if (ddlPaymentMode.SelectedValue.ToString() == "")
            //{
            //    lblPaymentMode.Visible = true;
            //}
            ////else if (ddlStatus.SelectedValue.ToString() == "")
            ////{
            ////    lblstatus.Visible = true;
            ////}


            //else
            //{
            //    string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            //    dealerpopaymentDTO.dealerID = DealerID;

            //    //    dealerpopaymentDTO.PONo = txtPONo.Text;
            //    //   dealerpopaymentDTO.PODate = txtPODate.Text;
            //    dealerpopaymentDTO.InvoiceNo = txtInvoiceNo.Text;
            //    //  dealerpopaymentDTO.InvoiceDate = txtInvoiceDate.Text;
            //    dealerpopaymentDTO.InvoiceAmount = txtInvoiceAmount.Text;
            //    //   dealerpopaymentDTO.POAmount = txtPOAmount.Text;
            //    // dealerpopaymentDTO.Status = ddlStatus.SelectedValue.ToString();
            //    //     dealerpopaymentDTO.PaidAmount = txtPaidAmount.Text;







            //    dealerpopaymentDTO.PaymentMode = ddlPaymentMode.SelectedValue.ToString();
            //    dealerpopaymentDTO.InstrumentNo = txtInstrumentNo.Text;
            //    //    dealerpopaymentDTO.SettlementAmount = txtSettlementAmount.Text;
            //    // dealerpopaymentDTO.BalanceAmount = txtBalanceAmount.Text;
            //    //    dealerpopaymentDTO.BalanceAmount = Convert.ToString(Convert.ToDecimal(txtBalanceAmount.Text) - Convert.ToDecimal(txtPaidAmount.Text));
            //    //  dealerpopaymentDTO.BalanceAmount = Convert.ToString(Convert.ToDecimal(txtInvoiceAmount.Text) - Convert.ToDecimal(txtBalanceAmount.Text));
            //    dealerpopaymentDTO.Date = txtDate.Text;

            //    bool resultso = dealerpopaymentPresenter.InsertPOPayment(dealerpopaymentDTO);


            //    if (resultso == true)
            //    {
            //        hfchkEdit.Value = "0";
            //        FillGrid();
            //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Payment Done!!!')", true);

            //        FillGrid();
            //    }
            //    else
            //    {
            //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);

            //        FillGrid();
            //    }
            //}
        }

        protected void gvDealerPoPayment_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    //Label lblEnabled = (Label)e.Row.FindControl("lblEnabled");

            //CheckBox chkbox = (CheckBox)e.Row.FindControl("chboxGrid");
            //if (lblEnabled.Text == "Disable")
            //{
            //    chkbox.Enabled = false;
            //}

            //else
            //{
            //    chkbox.Enabled = true;
            //}




            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    try
            //    {
            //        // lblPOAmount lblBalanceAmount lblPaidAmount
            //        Label lblPOAmount = (Label)e.Row.FindControl("lblPOAmount");
            //        Label lblBalanceAmount = (Label)e.Row.FindControl("lblBalanceAmount");
            //        Label lblPaidAmount = (Label)e.Row.FindControl("lblPaidAmount");
            //        string POAmount = lblPOAmount.Text;
            //        string BalanceAmount = lblBalanceAmount.Text;
            //        string PaidAmount = lblPaidAmount.Text;

            //        DataSet dsBalQty = new DataSet();

            //        //Label lblPOAmount = (Label)e.Row.FindControl("lblPOAmount");
            //        //TextBox txtReceivedQty = (TextBox)e.Row.FindControl("txtReceivedQty");
            //        //Label lblbal = (Label)e.Row.FindControl("lblBalanceQty");
            //        int RQ = 0;
            //        if (dsBalQty.Tables[0].Rows.Count > 0)
            //        {
            //            DataRow DrEditUser = dsBalQty.Tables[0].Rows[0];
            //            RQ = Convert.ToInt32(DrEditUser["BalancedQty"].ToString());
            //            //lblbal.Text = Convert.ToString(Convert.ToInt32(lblQuantity.Text) - Convert.ToInt32(txtReceivedQty.Text));
            //            lblBalanceAmount.Text = RQ.ToString();
            //        }
            //        else
            //        {

            //            lblBalanceAmount.Text = Convert.ToString(Convert.ToInt32(lblPOAmount.Text));
            //        }
            //    }
            //    catch (Exception ex)
            //    {

            //    }
            //}
            //}




        }

        protected void txtInstrumentAmount_TextChanged(object sender, EventArgs e)
        {
          //  txtInstrument_Amount.Text = txtInstrumentAmount.Text;
            txtInstrumentBalanceAmount.Text = txtInstrumentAmount.Text;
            //    txtInstrumentAmount.Enabled = false;
            //    txtInstrument_Amount.Enabled = false;
            hfchkEdit.Value = "1";

        }

        protected void txtInstrumentNo_TextChanged(object sender, EventArgs e)
        {
            //txtInstrumentNo.Enabled = false;
            //hfchkEdit.Value = "1";
        }


        protected void ddlPaymentMode_TextChanged(object sender, EventArgs e)
        {
            //ddlPaymentMode.Enabled = false;
            //hfchkEdit.Value = "1";
        }


        //protected void Button1_Click(object sender, EventArgs e)
        //{

        //    // txtSettlementAmount.Enabled = false;
        //}

        protected void btnadd_Click(object sender, EventArgs e)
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

            else if (txtAssignedAmount.Text == "")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter Assigned Amount!!!')", true);
            }
            else if (txtDate.Text == "")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter Date!!!')", true);
            }
            else
            {

                int Total = (Convert.ToInt32(txtAssignedAmount.Text)) + (Convert.ToInt32(txtTotalAssignedAmount.Text));
                txtTotalAssignedAmount.Text = Total.ToString();
                hfchkEdit.Value = "1";

                int Total1 = (Convert.ToInt32(txtInstrumentAmount.Text)) - (Convert.ToInt32(txtTotalAssignedAmount.Text));
                txtInstrumentBalanceAmount.Text = Total1.ToString();

                btnPayment.Visible = true;
                InsertToTemp();
                Button1.Visible = false;
                txtAssignedAmount.Text = "";

                if (txtInstrumentBalanceAmount.Text == "0")
                {
                    txtBankName.Enabled = false;
                    txtBranchName.Enabled = false;
                    ddlPaymentMode.Enabled = false;
                    txtInstrumentNo.Enabled = false;
                    txtInstrumentAmount.Enabled = false;
                    txtDate.Enabled = false;
                  //  btnSubmit.Visible = true;
                    btnPayment.Visible = false;
                    Button1.Visible = false;
                }
            }
        }

        private void InsertToTemp()//InvoiceNo
        {
         //   ViewState["PONO"] = txt.Text + "|";

          //  ViewState["InvoiceDate"] = txtinv.Text + "|";
            ViewState["InstrumentNo"] = txtInstrumentNo.Text + "|";

            ViewState["InvoiceNo"] = txtInvoiceNo.Text + "|";
            ViewState["BankName"] = txtBankName.Text + "|";
            ViewState["BranchName"] = txtBranchName.Text + "|";
            ViewState["InstrumentAmount"] = txtInstrumentAmount.Text + "|";
            ViewState["AssignedAmount"] = txtAssignedAmount.Text + "|";
            ViewState["InstrumentBalanceAmount"] = txtInstrumentBalanceAmount.Text + "|";
            ViewState["InvoiceAmount"] = txtInvoiceAmount.Text + "|";
            ViewState["Date"] = txtDate.Text + "|";



            CreateTablePart();
            clearPartsData();
        }
        public void clearPartsData()
        {

          //  ddlPaymentMode.SelectedIndex = -1;
          //  ViewState["InvoiceDate"] = null;
            ViewState["InstrumentNo"] = null;

            ViewState["InvoiceNo"] = null;
            ViewState["BankName"] = null;
            ViewState["BranchName"] = null;
            ViewState["InstrumentAmount"] = null;
            ViewState["AssignedAmount"] = null;
            ViewState["InstrumentBalanceAmount"] = null;
            ViewState["InvoiceAmount"] = null;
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
            string[] sa = ViewState["InstrumentNo"].ToString().Split('|');

            string[] sb = ViewState["InvoiceNo"].ToString().Split('|');
            string[] sc = ViewState["BankName"].ToString().Split('|');
            string[] sd = ViewState["BranchName"].ToString().Split('|');
            string[] se = ViewState["InstrumentAmount"].ToString().Split('|');
            string[] sf = ViewState["AssignedAmount"].ToString().Split('|');
            string[] sg = ViewState["InstrumentBalanceAmount"].ToString().Split('|');
            string[] sh = ViewState["InvoiceAmount"].ToString().Split('|');
            string[] si = ViewState["Date"].ToString().Split('|');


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
                dr["InstrumentNo"] = sa[j].ToString();

                dr["InvoiceNo"] = sb[j].ToString();
                dr["BankName"] = sc[j].ToString();
                dr["BranchName"] = sd[j].ToString();
                dr["InstrumentAmount"] = se[j].ToString();
                dr["AssignedAmount"] = sf[j].ToString();
                dr["InstrumentBalanceAmount"] = sg[j].ToString();
                dr["InvoiceAmount"] = sh[j].ToString();
                dr["Date"] = si[j].ToString();
                dtPart.Rows.Add(dr);
            }
            Session["SelectedRecords2"] = dtPart;
            gvTempPOPayment.DataSource = dtPart;
            gvTempPOPayment.DataBind();
            if (gvTempPOPayment.Rows.Count <= 0)
            {
                dtPart = null;
                Session["SelectedRecords2"] = null;
                gvTempPOPayment.DataSource = null;
                gvTempPOPayment.DataBind();

            }
        }
        public DataTable createTableForPart()
        {
            dtPart = new DataTable();
            dtPart.Columns.Add("ID");

         //   dtPart.Columns.Add("InvoiceDate");
            dtPart.Columns.Add("InstrumentNo");

            dtPart.Columns.Add("InvoiceNo");
            dtPart.Columns.Add("BankName");
            dtPart.Columns.Add("BranchName");
            dtPart.Columns.Add("InstrumentAmount");
            dtPart.Columns.Add("AssignedAmount");
            dtPart.Columns.Add("InstrumentBalanceAmount");
            dtPart.Columns.Add("InvoiceAmount");
            dtPart.Columns.Add("Date");


            dtPart.AcceptChanges();
            // Clearfields();
            return dtPart;




        }

        protected void gvTempPOPayment_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            switch (e.CommandName)
            {
                case "Deleterow":
                    string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
                    string pprId = commandArgs[0];
                    //string productId = commandArgs[1];
                    //string modelId = commandArgs[2];
                    DataTable dt1 = (DataTable)Session["SelectedRecords2"];
                    List<DataRow> rows_to_remove = new List<DataRow>();
                    foreach (DataRow row in dt1.Rows)
                    {
                        if (row["ID"].ToString() == pprId)
                        {
                            rows_to_remove.Add(row);
                        }
                    }
                    foreach (DataRow row in rows_to_remove)
                    {
                        dt1.Rows.Remove(row);
                        dt1.AcceptChanges();
                    }
                    // deleteItems(SONo, ItemId);
                    Session["SelectedRecords2"] = dt1;
                    gvTempPOPayment.DataSource = dt1;
                    gvTempPOPayment.DataBind();
                    break;
            }
        }

      
        protected void txtAssignedAmount_TextChanged(object sender, EventArgs e)
        {
            Decimal Total = Decimal.Round((Convert.ToDecimal(txtAssignedAmount.Text)) + (Convert.ToDecimal(txtTotalAssignedAmount.Text)),0);
            txtTotalAssignedAmount.Text = Total.ToString();
            hfchkEdit.Value = "1";

            Decimal Total1 = Decimal.Round((Convert.ToDecimal(txtInstrumentAmount.Text)) - (Convert.ToDecimal(txtTotalAssignedAmount.Text)),0);
            txtInstrumentBalanceAmount.Text = Total1.ToString();


           
        }

       

        

        //protected void txtInstrumentBalanceAmount_TextChanged(object sender, EventArgs e)
        //{
        //    if (txtInstrumentBalanceAmount.Text == "0")
        //    {
        //        txtBankName.Enabled = false;
        //        txtBranchName.Enabled = false;
        //        ddlPaymentMode.Enabled = false;
        //        txtInstrumentNo.Enabled = false;
        //        txtInstrumentAmount.Enabled = false;
        //        txtDate.Enabled = false;
        //        btnSubmit.Visible = true;
        //        btnPayment.Visible = false;
        //        Button1.Visible = false;
        //    }
        //}


    }
}



