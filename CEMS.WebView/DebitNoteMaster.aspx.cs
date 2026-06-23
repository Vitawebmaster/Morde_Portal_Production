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
using System.Data.SqlClient;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using CEMS.WebView.UserControls;
using System.Net.Mail;
using System.Net;
using CEMS.DataAccess;

namespace CEMS.WebView
{
    public partial class DebitNoteMaster : System.Web.UI.Page
    {
        IDebitNoteMasterPresenter debitNoteMasterPresenter = (new Resolver()).ResolverDebitNoteMasterPresenter();
        DebitNoteMasterDTO debitNoteMasterDTO = new DebitNoteMasterDTO();
        QuickSaleDataAcess QSDataAccess = new QuickSaleDataAcess();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {



                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Debit Memo";
                string UName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                // string Location = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Location"];
                txtUser.Text = UName.ToString();
                //lblEmployeeName.Text = UName.ToString();
                FillDropDownName();
                FillDropDownInvoiceNo();
                FillDropDownPo();
                FillGrid();
                FillTransactionType();
                //    ddlCust_VenName.Text = "MFPL";
                //   ddlCust_VenName.Enabled = false;

                autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();

            }
        }

        private void FillGrid()
        {

            //string ProdNo = txtSearchProd.Text;
            DataSet ds1 = new DataSet();
            try
            {

                debitNoteMasterDTO.DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                ds1 = debitNoteMasterPresenter.GetDebitGrid(debitNoteMasterDTO);

                if (Common.IsValidDataSet(ds1))
                {
                    gvDebitNote.DataSource = ds1;
                    gvDebitNote.DataBind();
                    gvDebitNote.UseAccessibleHeader = true;
                    gvDebitNote.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvDebitNote.DataSource = null;
                    gvDebitNote.DataBind();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        protected void txtPOCreation_Load(object sender, EventArgs e)
        {
            //txtPOCreation.Text = System.DateTime.Now.ToString();
            txtPOCreation.Text = DateTime.Now.ToString("dd MMM yyyy");
        }

        private void FillTransactionType()
        {
            DataSet ds = debitNoteMasterPresenter.FillTransaction();
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                ddlTransactionType.DataSource = ds;
                ddlTransactionType.DataValueField = "Id";
                ddlTransactionType.DataTextField = "TransactionType";
                ddlTransactionType.DataBind();
            }

            else
            {
                ddlTransactionType.DataSource = null;
                ddlTransactionType.DataBind();
            }
        }



        private void FillDropDownInvoiceNo()
        {
            DataSet ds = debitNoteMasterPresenter.FillDDInvoiceNo();
            //if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            //{
            //    ddlInvoiceNo.DataSource = ds;
            //    ddlInvoiceNo.DataValueField = "InvoiceID";
            //    ddlInvoiceNo.DataTextField = "InvoiceNo";
            //    ddlInvoiceNo.DataBind();
            //}

            //else
            //{
            //    ddlInvoiceNo.DataSource = null;
            //    ddlInvoiceNo.DataBind();
            //}
        }

        private void FillDropDownName()
        {
            //DataSet ds = debitNoteMasterPresenter.FillDDCustomerName();
            //if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            //{
            //    ddlCust_VenName.DataSource = ds;
            //    ddlCust_VenName.DataValueField = "CustomerID";
            //    ddlCust_VenName.DataTextField = "CustomerName";
            //    ddlCust_VenName.DataBind();
            //}

            //else
            //{
            //    ddlCust_VenName.DataSource = null;
            //    ddlCust_VenName.DataBind();
            //}
        }

        private void FillDropDownPo()
        {
            DataSet ds = debitNoteMasterPresenter.FillDDPoNo();
            //     if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            //{
            //    ddlPoNo.DataSource = ds;
            //    ddlPoNo.DataValueField = "POID";
            //    ddlPoNo.DataTextField = "PONumber";
            //    ddlPoNo.DataBind();
            //}

            //else
            //{
            //    ddlPoNo.DataSource = null;
            //    ddlPoNo.DataBind();
            //}
        }

        //protected void ddlInvoiceNo_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    DataSet ds = new DataSet();
        //    string sp_name = "Proc_CEMSMFPL_InvoiceData";
        //    SqlParameter[] param = new SqlParameter[1];
        //    param[0] = new SqlParameter("@InvoiceNo", ddlInvoiceNo.SelectedValue);

        //    try
        //    {
        //        ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);

        //        if (ds.Tables[0].Rows.Count > 0)
        //        {
        //            txtPONo.Text = ds.Tables[0].Rows[0]["PONO"].ToString();


        //        }
        //    }

        //    catch
        //    {
        //        throw;
        //    }


        //DataSet dsDetails = new DataSet();

        //dsDetails = AutoComplete.FetchAutoComplete(null, ddlCust_VenName.Text.Replace("'", "''"), "Proc_MFPL_PoDetails");
        //if (dsDetails.Tables[0].Rows.Count > 0)
        //{
        //    Session["PONO"] = dsDetails.Tables[0].Rows[0]["PONO"].ToString();
        //}



        //DataSet dsDetails = AutoComplete.FetchAutoComplete(null, ddlCust_VenName.Text.Replace("'", "''"), "Proc_MFPL_PoDetails");

        //DataTable dt = dsDetails.Tables[0];
        //if (dt.Rows.Count > 0)
        //{

        //    if (dt.Rows[0]["PONO"] != null)
        //    {
        //        txtPONo.Text = dt.Rows[0]["PONO"].ToString();
        //    }
        //    else
        //    {
        //        debitNoteMasterDTO.PoNo = txtPONo.Text;
        //    }

        //}
        //}

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            if (UID != "")
            {
                DataSet dsDN = QSDataAccess.GetDealerName(UID);
                if (dsDN.Tables[0].Rows.Count > 0 && dsDN.Tables[0] != null)
                {
                    Session["DN"] = dsDN.Tables[0].Rows[0]["DealerName"].ToString();
                }
                else
                {
                    Session["DN"] = null;
                }
            }
            string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            if (btnSubmit.Text == "Submit")
            {

                if (ddlTransactionType.SelectedValue == "1")
                {
                    debitNoteMasterDTO.CustomerID = "1";
                }
                else
                {
                    debitNoteMasterDTO.CustomerID = Session["CustomerID"].ToString();
                }

                // customer name is only for refrence to avoid confusion of MFPL and actual customers in future /// 
                debitNoteMasterDTO.CustomerName = ddlCust_VenName.Text;
                debitNoteMasterDTO.TransactionType = ddlTransactionType.SelectedValue.ToString();
                debitNoteMasterDTO.hfUserID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                debitNoteMasterDTO.Date = txtPOCreation.Text;
                debitNoteMasterDTO.billno = txtInvoiceNo.Text;
                ///  debitNoteMasterDTO.PoNo = txtPONo.Text;
                debitNoteMasterDTO.DebitAmount = txtCreditAmt.Text;
                debitNoteMasterDTO.Comments = txtComments.Text;
                debitNoteMasterDTO.DealerID = DealerId;
                DataSet result = debitNoteMasterPresenter.InsertDebit(debitNoteMasterDTO);

                if (result != null && result.Tables[0].Rows.Count > 0)

                {
                    if (result.Tables[0].Rows.Count > 0)
                    {
                        string DebiteNoteNo = result.Tables[0].Rows[0]["DebiteNoteNo"].ToString();
                        Session["DebiteNoteNo"] = DebiteNoteNo.ToString();
                        string DebiteNoteID = result.Tables[0].Rows[0]["ID"].ToString();
                        FillGrid();
                        DownLoadPDF(DebiteNoteID);
                       
                        uscMsgBox1.AddMessage(" Record submitted successfully and your Debite Note No is: " + DebiteNoteNo + "!!!", uscMsgBox.enmMessageType.Success);


                        //UpdatePanel2.Update();
                    }
                }
                else
                {
                   
                    uscMsgBox1.AddMessage("some error occoured!!!", uscMsgBox.enmMessageType.Error);



                }
            }
            ddlCust_VenName.Text = "";
            ddlTransactionType.SelectedIndex = -1;
            txtInvoiceNo.Text = "";
            txtCreditAmt.Text = "";
            txtComments.Text = "";

        }
       
        private void DownLoadPDF(string id)
        {
            DateTime PDFGenerateDate = DateTime.Now;
            DateTime Dt = DateTime.Parse(PDFGenerateDate.ToString());
            string PDFGeneratedDate = Dt.ToString("dd MMM yyyy hh-mm-ss tt");
            Document itextDoc = new Document(PageSize.A4, 60, 20, 20, 60);
            string FileName = "Debit Memo  " + Session["DebiteNoteNo"].ToString() + " " + PDFGeneratedDate + ".pdf";
            //PdfWriter pdfDoc = PdfWriter.GetInstance(itextDoc, Response.OutputStream);
            string urlPath = Common.GetBaseURL() + "/DebitNoteViewPdf.aspx?id=" + id;
            PdfWriter pdfDoc = PdfWriter.GetInstance(itextDoc, new FileStream(Server.MapPath("PDF\\Debit Memo") + "\\" + FileName, FileMode.Create));
            pdfDoc.PageEvent = new PDFFooter();
            System.Net.WebClient webClient = new System.Net.WebClient();
            //passing url of local web page to read its html content
            Stream responseData = webClient.OpenRead(urlPath);
            // Stream responseData = webClient.OpenRead("http://localhost:2525/DebitNoteViewPdf.aspx?id=" + id);
            //Stream responseData = webClient.OpenRead("http://dev4.copia21.com/DebitNoteViewPdf.aspx?id=" + id);
            //converting stream into stream reader object
            StreamReader inputstream = new StreamReader(responseData);
            //If you want to read text from other source like plain text file or user input, ignore all above lines
            StringWriter sw = new StringWriter();
            HtmlTextWriter writer = new HtmlTextWriter(sw);
            writer.Write(inputstream.ReadToEnd());
            StringReader sr = new StringReader(sw.ToString());
            //Parse into IElement
            List<IElement> elements = HTMLWorker.ParseToList(sr, null);
            //Open the Document
            itextDoc.Open();
            //loop through all elements
            foreach (IElement el in elements)
            {
                //add individual element to Document
                itextDoc.Add(el);
            }
            itextDoc.Close();
            responseData.Close();
            SmtpClient smtp = new SmtpClient();
            MailMessage message = new MailMessage();
            //if (id != "")
            //{
            //    //message.Attachments.Add(new Attachment(@"C:\Users\abc\Downloads\Invoice 24 Aug 2016 06-13-26 PM.pdf"));
            //    message.Attachments.Add(new Attachment(Server.MapPath("PDF\\Debit Memo") + "\\" + FileName));
            //    smtp.Credentials = new NetworkCredential("cds@morde.in", "Mfpl@1234");
            //    smtp.Port = 25;
            //    smtp.Host = "smtpauth.morde.in";
            //    smtp.EnableSsl = false;
            //    message.IsBodyHtml = true;
            //    message.From = new MailAddress("cds@morde.in");
            //    //message.To.Add("pareshpanchal412@gmail.com,atul.p@copiacs.com,mangesh@copia,mangesh@copiacs.com");
            //    message.To.Add("pareshpanchal412@gmail.com");
            //    message.Subject = "Your Document No #  " + Session["DebiteNoteNo"].ToString() + " from Morde Foods Pvt. Ltd.";
            //    //message.Body = "<div style=\"font: 15px Calibri, arial;\">";
            //    message.Body = "<table width=100%>";
            //    message.Body += "<tr><td><p>Dear Customer,</p></td></tr>";
            //    message.Body += "<tr><td>Thank you for your business with us.</td></tr>";
            //    message.Body += "<tr><td>Please find attached document for your business with " + Session["DN"].ToString() + ".</td></tr>";
            //    message.Body += "<tr><td><p></p></td></tr>";
            //    message.Body += "<tr><td>Document Name: Debit Memo.</td></tr>";
            //    message.Body += "<tr><td>Document Number: <b>" + Session["DebiteNoteNo"].ToString() + "</b>.</td></tr>";
            //    message.Body += "<tr><td><p><p/></td></tr>";
            //    message.Body += "<tr><td><b>Note: </b> This is electronically generated email and is not monitored. Please do not reply to this email.</td></tr>";
            //    message.Body += "<tr><td>For any further business or enquiries about the transaction, please contact your dealer.</td></tr>";
            //    message.Body += "</table></div>";
            //    smtp.Send(message);
            //}
        }

        protected void lnkGenenratePDF_Click(object sender, EventArgs e)
        {
            LinkButton ctrl = (LinkButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            var id = gvDebitNote.DataKeys[grdvw.RowIndex].Value.ToString();
            DownLoadPDF(id);


        }

        public class PDFFooter : PdfPageEventHelper
        {

            // This is the contentbyte object of the writer
            PdfContentByte cb;

            // we will put the final number of pages in a template
            PdfTemplate headerTemplate, footerTemplate;

            // this is the BaseFont we are going to use for the header / footer
            BaseFont bf = null;

            // This keeps track of the creation time
            DateTime PrintTime = DateTime.Now;


            #region Fields
            private string _header;
            #endregion

            #region Properties
            public string Header
            {
                get { return _header; }
                set { _header = value; }
            }
            #endregion


            public override void OnOpenDocument(PdfWriter writer, Document document)
            {
                try
                {
                    PrintTime = DateTime.Now;
                    bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    cb = writer.DirectContent;
                    headerTemplate = cb.CreateTemplate(50, 50);
                    footerTemplate = cb.CreateTemplate(50, 50);
                }
                catch (DocumentException de)
                {

                }
                catch (System.IO.IOException ioe)
                {

                }
            }

            public override void OnEndPage(iTextSharp.text.pdf.PdfWriter writer, iTextSharp.text.Document document)
            {
                base.OnEndPage(writer, document);

                iTextSharp.text.Font baseFontNormal = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);

                iTextSharp.text.Font baseFontBig = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK);

                //  Phrase p1Header = new Phrase("Sample Header Here", baseFontNormal);

                //Create PdfTable object
                PdfPTable pdfTab = new PdfPTable(3);

                //We will have to create separate cells to include image logo and 2 separate strings
                //Row 1
                //PdfPCell pdfCell1 = new PdfPCell();
                //  PdfPCell pdfCell2 = new PdfPCell(p1Header);
                //PdfPCell pdfCell3 = new PdfPCell();
                String text = "Page " + writer.PageNumber + " of " + writer.PageNumber;



                //Add paging to footer
                {
                    cb.BeginText();
                    cb.SetFontAndSize(bf, 12);
                    cb.SetTextMatrix(document.PageSize.GetRight(180), document.PageSize.GetBottom(30));
                    cb.ShowText(text);
                    cb.EndText();
                    float len = bf.GetWidthPoint(text, 12);
                    cb.AddTemplate(footerTemplate, document.PageSize.GetRight(180) + len, document.PageSize.GetBottom(30));
                }
                //Row 2
                //  PdfPCell pdfCell4 = new PdfPCell(new Phrase("Sub Header Description", baseFontNormal));
                //Row 3


                //   PdfPCell pdfCell5 = new PdfPCell(new Phrase("Date:" + PrintTime.ToShortDateString(), baseFontBig));
                PdfPCell pdfCell6 = new PdfPCell();
                PdfPCell pdfCell7 = new PdfPCell(new Phrase("TIME:" + string.Format("{0:t}", DateTime.Now), baseFontBig));


                //set the alignment of all three cells and set border to 0
                //pdfCell1.HorizontalAlignment = Element.ALIGN_CENTER;
                //    pdfCell2.HorizontalAlignment = Element.ALIGN_CENTER;
                //pdfCell3.HorizontalAlignment = Element.ALIGN_CENTER;
                //       pdfCell4.HorizontalAlignment = Element.ALIGN_CENTER;
                //      pdfCell5.HorizontalAlignment = Element.ALIGN_CENTER;
                pdfCell6.HorizontalAlignment = Element.ALIGN_CENTER;
                pdfCell7.HorizontalAlignment = Element.ALIGN_CENTER;


                //    pdfCell2.VerticalAlignment = Element.ALIGN_BOTTOM;
                //pdfCell3.VerticalAlignment = Element.ALIGN_MIDDLE;
                //    pdfCell4.VerticalAlignment = Element.ALIGN_TOP;
                //    pdfCell5.VerticalAlignment = Element.ALIGN_MIDDLE;
                pdfCell6.VerticalAlignment = Element.ALIGN_MIDDLE;
                pdfCell7.VerticalAlignment = Element.ALIGN_MIDDLE;


                //     pdfCell4.Colspan = 3;



                //pdfCell1.Border = 0;
                //       pdfCell2.Border = 0;
                //pdfCell3.Border = 0;
                //      pdfCell4.Border = 0;
                //     pdfCell5.Border = 0;
                pdfCell6.Border = 0;
                pdfCell7.Border = 0;


                //add all three cells into PdfTable
                //pdfTab.AddCell(pdfCell1);
                //    pdfTab.AddCell(pdfCell2);
                //pdfTab.AddCell(pdfCell3);
                //    pdfTab.AddCell(pdfCell4);
                //   pdfTab.AddCell(pdfCell5);
                pdfTab.AddCell(pdfCell6);
                pdfTab.AddCell(pdfCell7);

                pdfTab.TotalWidth = document.PageSize.Width - 80f;
                pdfTab.WidthPercentage = 70;
                //pdfTab.HorizontalAlignment = Element.ALIGN_CENTER;


                //call WriteSelectedRows of PdfTable. This writes rows from PdfWriter in PdfTable
                //first param is start row. -1 indicates there is no end row and all the rows to be included to write
                //Third and fourth param is x and y position to start writing
                pdfTab.WriteSelectedRows(0, -1, 40, document.PageSize.Height - 30, writer.DirectContent);
                //set pdfContent value

                //Move the pointer and draw line to separate header section from rest of page
                //cb.MoveTo(40, document.PageSize.Height - 100);
                //cb.LineTo(document.PageSize.Width - 40, document.PageSize.Height - 100);
                //cb.Stroke();


                //Move the pointer and draw line to separate footer section from rest of page
                cb.MoveTo(40, document.PageSize.GetBottom(50));
                cb.LineTo(document.PageSize.Width - 40, document.PageSize.GetBottom(50));
                cb.Stroke();
            }

            public override void OnCloseDocument(PdfWriter writer, Document document)
            {
                base.OnCloseDocument(writer, document);

                headerTemplate.BeginText();
                headerTemplate.SetFontAndSize(bf, 12);
                headerTemplate.SetTextMatrix(0, 0);
                // headerTemplate.ShowText((writer.PageNumber - 1).ToString());
                headerTemplate.EndText();

                footerTemplate.BeginText();
                footerTemplate.SetFontAndSize(bf, 12);
                footerTemplate.SetTextMatrix(0, 0);
                //  footerTemplate.ShowText((writer.PageNumber - 1).ToString());
                footerTemplate.EndText();


            }
        }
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
        protected void ddlCust_VenName_TextChanged(object sender, EventArgs e)
        {
            string Cid = hfcustomerID.Value;


            Session["CustomerID"] = Cid;

            if (Cid == "")
            {
                uscMsgBox1.AddMessage(" This is not a valid Customer ", uscMsgBox.enmMessageType.Info);
                ddlCust_VenName.Text = "";

                // uscMsgBox1.MsgBoxAnswered += MessageAnswered;

            }
        }


        protected void ddlTransactionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlTransactionType.SelectedValue == "1")
            {
                ddlCust_VenName.Text = "MFPL";
                ddlCust_VenName.Enabled = false;
            }
            else
            {
                ddlCust_VenName.Text = "";
                ddlCust_VenName.Enabled = true;
                autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            }
        }

        protected void gvDebitNote_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            DebitNoteMasterDataAccess DebitDataAccess = new DebitNoteMasterDataAccess();
            if (e.CommandName == "cmdView")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);
                Label lblID = (Label)gvDebitNote.Rows[RowIndex].FindControl("lblID");
                try
                {
                    DataSet ds = DebitDataAccess.GetDebitViewTransaction(Convert.ToInt32(lblID.Text));
                    txtComments.Text = ds.Tables[0].Rows[0]["Comments"].ToString();
                    ddlCust_VenName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
                    txtCreditAmt.Text = ds.Tables[0].Rows[0]["DebitAmount"].ToString();
                    txtInvoiceNo.Text = ds.Tables[0].Rows[0]["InvoiveNO"].ToString();
                    txtDate.Text = ds.Tables[0].Rows[0]["Date"].ToString();
                    ddlTransactionType.SelectedItem.Text = ds.Tables[0].Rows[0]["TransactionType"].ToString();

                    txtComments.Enabled = false;
                    ddlCust_VenName.Enabled = false;
                    txtCreditAmt.Enabled = false;
                    txtInvoiceNo.Enabled = false;
                    txtDate.Enabled = false;
                    ddlTransactionType.Enabled = false;
                    btnSubmit.Visible = false;
                }

                catch
                {
                    throw;
                }

            }
        }
    }
}