using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class MFPLAccountStatement : System.Web.UI.Page
    {
        MFPLAccountStatementDataAccess mfplccountStatementDataAccess = new MFPLAccountStatementDataAccess();
        MFPLAccountStatementDTO mfplaccountStatementDTO = new MFPLAccountStatementDTO();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {

                SetData();
                if (gvAccountStatement.Rows.Count > 0)
                {
                    lblCredit.Text = "";
                    lblDebit.Text = "";
                    decimal sum = 0;
                    decimal sum1 = 0;
                    decimal a;
                    decimal b;
                    int count = 0;
                    decimal c;
                    foreach (GridViewRow row in gvAccountStatement.Rows)
                    {
                        count++;
                        Label lblDebitRs = (Label)row.FindControl("lblDebitRs");
                        Label lblCreditRs = (Label)row.FindControl("lblCreditRs");


                        if (lblDebitRs.Text == "")
                        {
                            lblDebitRs.Text = "0";


                        }

                        sum1 = Convert.ToDecimal(lblDebitRs.Text) + sum1;
                        lblDebit.Text = Convert.ToString(sum1);

                        if (lblCreditRs.Text == "")
                        {
                            lblCreditRs.Text = "0";


                        }
                        sum = Convert.ToDecimal(lblCreditRs.Text) + sum;
                        lblCredit.Text = Convert.ToString(sum);
                        a = Convert.ToDecimal(sum);
                        b = Convert.ToDecimal(sum1);
                        c = Convert.ToDecimal(lblNetAmount.Text);
                        lblCredit.Text = a.ToString("#,##0.##");
                        lblDebit.Text = b.ToString("#,##0.##");
                        lblNetAmount.Text = Convert.ToString(sum + sum1);
                        lblNetAmount.Text = c.ToString("#,##0.##");
                    }

                }
            }


        }


        protected void btnClear_Click(object sender, EventArgs e)
        {

            ddlDistributorName.SelectedIndex = 0;
            txtFromDate.Text = "";
            txtToDate.Text = "";


            gvAccountStatement.DataSource = null;
            gvAccountStatement.DataBind();

            lblCredit.Text = "";
            lblDebit.Text = "";
            lblNetAmount.Text = "";

        }



        private void SetData()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Account Statement-MFPL";
            // FillAccountStatementGrid();
            FillDealerDD();
        }

        private void FillAccountStatementGrid()
        {
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            mfplaccountStatementDTO.DealerID = DealerID;
            DataSet ds = mfplccountStatementDataAccess.FillAccountStatement(mfplaccountStatementDTO);
            if (ds != null)
            {
                gvAccountStatement.DataSource = ds;
                gvAccountStatement.DataBind();
                //gvAccountStatement.UseAccessibleHeader = true;
                //gvAccountStatement.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }
        private void FillDealerDD()
        {
            DataSet ds = mfplccountStatementDataAccess.GetDealerName();
            if (Common.IsValidDataSet(ds))
            {
                ddlDistributorName.DataSource = ds;
                ddlDistributorName.DataTextField = "DealerName";
                ddlDistributorName.DataValueField = "DealerID";
                ddlDistributorName.DataBind();
            }
            else
            {
                ddlDistributorName.DataSource = null;
                ddlDistributorName.DataBind();
            }
            // ddlDealerName.Items.Insert(0, "Select");
        }
        private void FilterValues()
        {
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            string WhereText = "";
            string WhereText1 = "";
            DataSet dsDetails = new DataSet();
            
            //WhereText1 = "where DealerMaster.DealerID=" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            
            //WhereText = "where DealerMaster.DealerID=" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            if (DealerID != "")
            {
                if (WhereText1 != "")
                {
                    WhereText1 += "and DealerMaster.DealerID='" + DealerID + "'";
                }
                else
                {
                    WhereText1 = "where DealerMaster.DealerID='" + DealerID + "'";
                }
            }

            if (DealerID != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and DealerMaster.DealerID='" + DealerID + "'";
                }
                else
                {
                    WhereText = "where DealerMaster.DealerID='" + DealerID + "'";
                }
            }

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                if (WhereText1 != "")


                {
                    WhereText1 += "and AccountStatementForCloseItem.DocumentDate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }

                else
                {
                    WhereText1 = "where AccountStatementForCloseItem.DocumentDate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
            }

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                if (WhereText != "")


                {
                    WhereText += "and AccountStatementForOpenItem.DocumentDate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }

                else
                {
                    WhereText = "where AccountStatementForOpenItem.DocumentDate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
            }
            

            string str = " select Convert(varchar,AccountStatementForCloseItem.DocumentDate,106) as DocumentDate ,DocNumber, " +
                         " (select case when DocType='UA' then 'Opening Balance' " +
                         " when DocType='DZ' then 'Receipts' " +
                         " when DocType='DG' then 'Customer Credit Memo' " +
                         " when DocType='AB' then 'Journal for Advance adjustment' " +
                         " when DocType='FC' then 'Credit Memo' " +
                         " when DocType='FD' then 'Debit Memo' " +
                         " when DocType='FR' then 'Sales Return' " +
                         " when DocType='RV' then 'Sales Invoice' " +
                         " when DocType='ZI' then 'Reverse Sales Invoice' " +
                         " when DocType='SA' then 'E1 Commission Credit Note' " +
                         " end) as [DocType], " +
                         " Text,DealerMaster.DealerName,DealerMaster.DealerID,AccountStatementForCloseItem.CustomerAccount, " +
                         " (Case when Convert(Decimal(18,2),AmountInLocalCurr) < 0 then AmountInLocalCurr * -1 else 0 end ) as [CreditRs] , " +
                         " (Case when Convert(Decimal(18,2),AmountInLocalCurr) > 0 then AmountInLocalCurr else 0 end ) as [DebitRs] " +
                         " from AccountStatementForCloseItem " +
                         " left join DealerMaster on AccountStatementForCloseItem.CustomerAccount= DealerMaster.Dealer_SAP_ID " + WhereText1 +
                         " union " +
                         " select Convert(varchar,AccountStatementForOpenItem.DocumentDate,106) as DocumentDate,DocNumber, " +
                         " (select case when DocType='UA' then 'Opening Balance' " +
                         " when DocType='DZ' then 'Receipts' " +
                         " when DocType='DG' then 'Customer Credit Memo' " +
                         " when DocType='AB' then 'Journal for Advance adjustment' " +
                         " when DocType='FC' then 'Credit Memo' " +
                         " when DocType='FD' then 'Debit Memo' " +
                         " when DocType='FR' then 'Sales Return' " +
                         " when DocType='RV' then 'Sales Invoice' " +
                         " when DocType='ZI' then 'Reverse Sales Invoice' " +
                         " when DocType='SA' then 'E1 Commission Credit Note' " +
                         " end) as [DocType], " +
                         " Text,DealerMaster.DealerName,DealerMaster.DealerID,AccountStatementForOpenItem.CustomerAccount, " +
                         " (Case when Convert(Decimal(18,2),AmountInLocalCurr) < 0 then AmountInLocalCurr * -1 else 0 end ) as [CreditRs], " +
                         " (Case when Convert(Decimal(18,2),AmountInLocalCurr) > 0 then AmountInLocalCurr else 0 end ) as [DebitRs] " +
                         " from AccountStatementForOpenItem " +
                         " left join DealerMaster on AccountStatementForOpenItem.CustomerAccount= DealerMaster.Dealer_SAP_ID " + WhereText;



            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);

            //    return dsDetails;
            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvAccountStatement.DataSource = dsDetails;
                gvAccountStatement.DataBind();
            }

            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //gvAccountStatement.DataSource = null;
                //gvAccountStatement.DataBind();
            }

        }

        protected void btnSaerch_Click(object sender, EventArgs e)
        {
            FilterValues();
            lblCredit.Text = "";
            lblDebit.Text = "";
            decimal sum = 0;
            decimal sum1 = 0;
            decimal a;
            decimal b;
            decimal c;
            decimal add = 0;
            //  decimal temp = 0;
            foreach (GridViewRow row in gvAccountStatement.Rows)
            {

                Label lblDebitRs = (Label)row.FindControl("lblDebitRs");
                Label lblCreditRs = (Label)row.FindControl("lblCreditRs");

                //if (lblCreditRs.Text!="")
                //{
                //    temp = Convert.ToDecimal(lblCreditRs.Text);

                //}
                //if (temp < 0)
                //{
                //    temp = temp * (-1);
                //}
                if (lblDebitRs.Text == "")
                {
                    lblDebitRs.Text = "0";


                }

                sum1 = Convert.ToDecimal(lblDebitRs.Text) + sum1;
                lblDebit.Text = Convert.ToString(sum1);

                if (lblCreditRs.Text == "")
                {
                    lblCreditRs.Text = "0";



                }
                sum = Convert.ToDecimal(lblCreditRs.Text) + sum;
                lblCredit.Text = Convert.ToString(sum);


                a = Convert.ToDecimal(sum);
                b = Convert.ToDecimal(sum1);
                //if (a < 0)
                //{
                //    a = a * (-1);
                //}

                lblCredit.Text = a.ToString("#,##0.##");
                lblDebit.Text = b.ToString("#,##0.##");
                add = Convert.ToDecimal(sum1 - sum);
                c = Convert.ToDecimal(add);
                lblNetAmount.Text = c.ToString("#,##0.##");


            }
        }


        private void DownLoadPDF(string id)
        {
            string urlPath = Common.GetBaseURL() + "/SalesOrderView.aspx?id=" + id;
            Document itextDoc = new Document(PageSize.A4, 60, 20, 20, 20);
            PdfWriter pdfDoc = PdfWriter.GetInstance(itextDoc, Response.OutputStream);
            pdfDoc.PageEvent = new PDFFooter();
            System.Net.WebClient webClient = new System.Net.WebClient();
            //passing url of local web page to read its html content
            // Stream responseData = webClient.OpenRead("http://localhost:49396/MFPLAccountStatementPDF.aspx?id=" + id);
            Stream responseData = webClient.OpenRead(urlPath);
            //Stream responseData = webClient.OpenRead("http://dev4.copia21.com/SalesOrderView.aspx?id=" + id);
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
            //Close the document
            itextDoc.Close();
            //set the Response object
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=TestPage.pdf");
            Response.End();
        }





        public class PDFFooter : PdfPageEventHelper
        {


            PdfContentByte cb;


            PdfTemplate headerTemplate, footerTemplate;


            BaseFont bf = null;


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


                PdfPTable pdfTab = new PdfPTable(3);


                String text = "Page " + writer.PageNumber + " of " + writer.PageNumber;




                {
                    cb.BeginText();
                    cb.SetFontAndSize(bf, 12);
                    cb.SetTextMatrix(document.PageSize.GetRight(180), document.PageSize.GetBottom(30));
                    cb.ShowText(text);
                    cb.EndText();
                    float len = bf.GetWidthPoint(text, 12);
                    cb.AddTemplate(footerTemplate, document.PageSize.GetRight(180) + len, document.PageSize.GetBottom(30));
                }

                PdfPCell pdfCell6 = new PdfPCell();
                PdfPCell pdfCell7 = new PdfPCell(new Phrase("TIME:" + string.Format("{0:t}", DateTime.Now), baseFontBig));



                pdfCell6.HorizontalAlignment = Element.ALIGN_CENTER;
                pdfCell7.HorizontalAlignment = Element.ALIGN_CENTER;



                pdfCell6.VerticalAlignment = Element.ALIGN_MIDDLE;
                pdfCell7.VerticalAlignment = Element.ALIGN_MIDDLE;



                pdfCell6.Border = 0;
                pdfCell7.Border = 0;



                pdfTab.AddCell(pdfCell6);
                pdfTab.AddCell(pdfCell7);

                pdfTab.TotalWidth = document.PageSize.Width - 80f;
                pdfTab.WidthPercentage = 70;


                pdfTab.WriteSelectedRows(0, -1, 40, document.PageSize.Height - 30, writer.DirectContent);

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
                headerTemplate.ShowText((writer.PageNumber - 1).ToString());
                headerTemplate.EndText();

                footerTemplate.BeginText();
                footerTemplate.SetFontAndSize(bf, 12);
                footerTemplate.SetTextMatrix(0, 0);
                footerTemplate.ShowText((writer.PageNumber - 1).ToString());
                footerTemplate.EndText();


            }
        }

        protected void btnPDF_Click(object sender, EventArgs e)
        {

            // var id = lblDocumentno.ToString();
            // DownLoadPDF(id);


        }
    }
}