using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.WebView.ExtensionMethod;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class ChequeReceiptAPPayment : System.Web.UI.Page
    {
        ChequeReceiptARPaymentDTO chequeReceiptARPaymentDTO = new ChequeReceiptARPaymentDTO();
        ChequeReceiptARPaymentDataAccess chequeReceiptARPaymentDataAccess = new ChequeReceiptARPaymentDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Cheque Receipt";
                FillGrid1();
            }


        }
        private void FillGrid1()
        {
            var DealerID = CookieInformationExtesionMethod.GetCookieInfo().DealerId;
            chequeReceiptARPaymentDTO.dealerid = DealerID.ToString();

            DataSet ds1 = new DataSet();

            if (ds1 != null)
            {
                ds1 = chequeReceiptARPaymentDataAccess.GetGrid1(chequeReceiptARPaymentDTO);
                gvsoinstrument.DataSource = ds1;
                gvsoinstrument.DataBind();
                gvsoinstrument.UseAccessibleHeader = true;

            }
            else
            {
                gvsoinstrument.DataSource = null;
                gvsoinstrument.DataBind();
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //if (txtInstrumentNo.Text == "")
            //{
            //    uscMsgBox1.AddMessage("Please enter Instrument No!!!", uscMsgBox.enmMessageType.Attention);
            //}
            //else if (txtBankName.Text == "")
            //{
            //    uscMsgBox1.AddMessage("Please enter Bank Name!!!", uscMsgBox.enmMessageType.Attention);
            //}
            //else if (txtBranchName.Text == "")
            //{
            //    uscMsgBox1.AddMessage("Please enter Branch Name!!!", uscMsgBox.enmMessageType.Attention);
            //}
            //else if (txtInstrumentAmount.Text == "")
            //{
            //    uscMsgBox1.AddMessage("Please enter Instrument Amount!!!", uscMsgBox.enmMessageType.Attention);
            //}
            //else
            {
                Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                chequeReceiptARPaymentDTO.dealerid = Session["DealerID"].ToString();
                chequeReceiptARPaymentDTO.instrumentNo = txtInstrumentNo.Text;
                chequeReceiptARPaymentDTO.instrumentamount = txtInstrumentAmount.Text;
                chequeReceiptARPaymentDTO.bankname = txtBankName.Text;
                chequeReceiptARPaymentDTO.branchname = txtBranchName.Text;
                chequeReceiptARPaymentDTO.PaymentMode = "1";
                chequeReceiptARPaymentDTO.Balance = txtInstrumentAmount.Text;
                int resultDebit = chequeReceiptARPaymentDataAccess.InsertInstrumentAP(chequeReceiptARPaymentDTO);
                if (resultDebit > 0)
                {
                    txtInstrumentNo.Text = "";
                    txtInstrumentAmount.Text = "";
                    txtBranchName.Text = "";
                    txtBranchName.Text = "";

                    uscMsgBox1.AddMessage("Transaction Created Successfully!!!", uscMsgBox.enmMessageType.Success);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Transaction Created Successfully!!! ')", true);
                    FillGrid1();
                }
                else
                {
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!! ')", true);
                }
            }
        }
    }
}