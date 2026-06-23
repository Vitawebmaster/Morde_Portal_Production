using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using System.Data.SqlClient;
using System.Text;
using System.Net;




namespace CEMS.WebView
{
    public partial class DealerAccountStatement : System.Web.UI.Page
    {
        DealerAccountStatementDataAccess DASDataAccess = new DealerAccountStatementDataAccess();
        DealerAccountStatementDTO DasSTO = new DealerAccountStatementDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                btnPdf.Visible = false;

                SetData();
                if (gvDealerAccountStatement.Rows.Count > 0)
                {
                    lblCredit.Text = "";
                    lblDebit.Text = "";
                    decimal sum = 0;
                    decimal sum1 = 0;
                    decimal a;
                    decimal b;
                    int count = 0;
                    decimal add = 0;
                    decimal c;
                    foreach (GridViewRow row in gvDealerAccountStatement.Rows)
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
                        lblCredit.Text = a.ToString("#,##0.##");
                        lblDebit.Text = b.ToString("#,##0.##");
                        add = Convert.ToDecimal(sum1-sum);
                        c = Convert.ToDecimal(add);
                        lblNetAmount.Text = c.ToString("#,##0.##");


                    }
                }
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {

            txtCustomerName.Text = "";
            txtFromDate.Text = "";
            txtToDate.Text = "";

            gvDealerAccountStatement.DataSource = null;
            gvDealerAccountStatement.DataBind();

            lblDebit.Text = "";
            lblCredit.Text = "";

            lblNetAmount.Text = "";


        }

        private void SetData()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Account Statement-Customer";
            //   FillAccountStatementGrid();

            autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
        }

        private void FilterValues()
        {
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            string WhereText = "";
            string WhereText1 = "";
            string WhereText2 = "";
            DataSet dsDetails = new DataSet();
            if (DealerID != "")
            {
                if (WhereText1 != "")
                {
                    WhereText1 += "and CustomerMaster.Dealerid='" + DealerID + "'";
                }
                else
                {
                    WhereText1 = "where CustomerMaster.Dealerid='" + DealerID + "'";
                }
            }
            if (DealerID != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and CustomerMaster.Dealerid='" + DealerID + "'";
                }
                else
                {
                    WhereText = "where CustomerMaster.Dealerid='" + DealerID + "'";
                }
            }

            if (DealerID != "")
            {
                if (WhereText2 != "")
                {
                    WhereText2 += "and CustomerMaster.Dealerid='" + DealerID + "'";
                }
                else
                {
                    WhereText2 = "where CustomerMaster.Dealerid='" + DealerID + "'";
                }
            }

            if (txtCustomerName.Text != "")
            {
                if (WhereText1 != "")
                {
                    WhereText1 += "and CustomerMaster.CustomerName='" + txtCustomerName.Text + "'";
                }
                else
                {
                    WhereText1 = "where CustomerMaster.CustomerName='" + txtCustomerName.Text + "'";
                }
            }

            if (txtCustomerName.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and CustomerMaster.CustomerName='" + txtCustomerName.Text + "'";
                }
                else
                {
                    WhereText = "where CustomerMaster.CustomerName='" + txtCustomerName.Text + "'";
                }
            }

            if (txtCustomerName.Text != "")
            {
                if (WhereText2 != "")
                {
                    WhereText2 += "and CustomerMaster.CustomerName='" + txtCustomerName.Text + "'";
                }
                else
                {
                    WhereText2 = "where CustomerMaster.CustomerName='" + txtCustomerName.Text + "'";
                }
            }





            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                if (WhereText1 != "")


                {
                    WhereText1 += "and DebitNote.date between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }

                else
                {
                    WhereText1 = "where DebitNote.date between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
            }

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                if (WhereText != "")


                {
                    WhereText += "and CreditNoteMaster.date between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }

                else
                {
                    WhereText = "where CreditNoteMaster.date between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
            }


            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                if (WhereText2 != "")


                {
                    WhereText2 += "and SalesOrderBills.BillDate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }

                else
                {
                    WhereText2 = "where SalesOrderBills.BillDate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
            }







            //  string str = //" select Convert(varchar,date,106) as date ,CreditNoteNo as [docNO],TransactionTypeID,TransactionType.TransactionType, " +
            //             " CustomerMaster.CustomerID,CustomerMaster.CustomerName, " +
            //             " (Case when TransactionTypeID=1 then Amount else 00 end ) as [CreditRs] , " +
            //             " (Case when TransactionTypeID=2 then Amount else 00 end ) as [DebitRs] from CreditNoteMaster " +
            //             " left join TransactionType on CreditNoteMaster.TransactionTypeID=TransactionType.Id " +
            //             " left join CustomerMaster on CustomerMaster.CustomerID=CreditNoteMaster.CustomerID " + WhereText1 +
            //             " union " +
            //             " select Convert(varchar,BillDate,106) as [date],BillNumber as [docNO],'' as TransactionTypeID, " +
            //             " 'Bill' as [TransactionType],CustomerMaster.CustomerID,CustomerMaster.CustomerName, " +
            //             " '' as [CreditRs],TotalInvoiceAmount as [DebitRs] from SalesOrderBills " +
            //             " left join CustomerMaster on CustomerMaster.CustomerID=SalesOrderBills.CustomerID " + WhereText;

            string str = " select CustomerMaster.CustomerName,Convert(varchar,date,106) as date,DebiteNoteNo as docNO,'Debit Memo' as Documenttype,DebitAmount as [Debit Rs],'0' as [Cedit Rs]   from DebitNote " +
                         " left join CustomerMaster on CustomerMaster.CustomerID=DebitNote.CustomerID " + WhereText1 +
                         " union" +
                         " select CustomerMaster.CustomerName,Convert(varchar,date,106) as date,CreditNoteNo as docNO,'Credit Memo' as Documenttype,'0' as [Debit Rs],Amount as [Cedit Rs] from CreditNoteMaster " +
                         " left join CustomerMaster on CustomerMaster.CustomerID=CreditNoteMaster.CustomerID " + WhereText +
                         " union" +
                         " select CustomerMaster.CustomerName,Convert(varchar,BillDate,106) as date ,BillNumber as docNO,'Bill' as Documenttype,TotalInvoiceAmount as [Debit Rs],'' as [Cedit Rs]  from SalesOrderBills " +
                         " left join CustomerMaster on CustomerMaster.CustomerID=SalesOrderBills.CustomerID " + WhereText2;


            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);

            //    return dsDetails;
            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvDealerAccountStatement.DataSource = dsDetails;
                gvDealerAccountStatement.DataBind();
                var id = DealerID.ToString();

                //    var id= Session["dsd"].ToString();


                Session["abc"] = dsDetails;
                // Session.Add("DealerAccount", "pankaj")
                //   Session.Add("abc", dsDetails);
                //Response.Redirect("~/DealerAccountStatementPDF.aspx");

                

                //    DownLoadPDF(dsDetails);
                //DownLoadPDF(Session["dsd"].ToString());
            }

            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //gvDealerAccountStatement.DataSource = null;
                //gvDealerAccountStatement.DataBind();
            }

        }
        //public DataSet DealerDetails(string id)
        //{
        //    SqlParameter[] parameter = new SqlParameter[1];
        //    parameter[0] = new SqlParameter("@DealerID", id);
        //    DataSet ds = DBConnection.ExecuteDataSetSPDB("CEMS_DealerDetailsPdf", parameter);
        //    return ds;
        //    //    words(ds.Tables[0].Rows[0]["NetAmount"]);
        //    //ntd= Convert.ToDecimal(ds.Tables[0].Rows[0]["NetInvoiceAmount"].ToString());


        //}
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


        private void DownloadPDF()
        {
            Decimal debit = 0;
            Decimal credit = 0;
            Decimal netamount = 0;
            DataSet dsDetails = (DataSet)Session["abc"];
            
            using (StringWriter sw = new StringWriter())
            {
                using (HtmlTextWriter hw = new HtmlTextWriter(sw))
                {
                    String id= Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                    SqlParameter[] parameter = new SqlParameter[1];
                    parameter[0] = new SqlParameter("@DealerID", id);
                    DataSet ds = DBConnection.ExecuteDataSetSPDB("CEMS_DealerDetailsPdf", parameter);
                   
                    StringBuilder html = new StringBuilder();
                    html.Append("<div>");
                    //html.Append("<div style='text-align:center;'>");
                    //html.Append("<h2>Account Statement<h2></br/><br/>");
                    //html.Append("<b>" + ds.Tables[0].Rows[0]["DealerName"].ToString() + "</b><br/>");
                    //html.Append("</div>");
                    html.Append("<div style='text-align:center;'>");
                   
                        html.Append("<h2>Account Statement</h2> <br/>");
                   
                   
                    //   html.Append("<b>"+ds.Tables[0].Rows[0]["DealerName"].ToString()+"</b><br/>" +ds.Tables[0].Rows[0]["DealerAddress"]+"<br/>");
                    html.Append("<b>" + ds.Tables[0].Rows[0]["DealerName"].ToString() + "</b><br/>");
                    html.Append("</div>");



                    html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
                    html.Append("<tr>");
                    html.Append("<td style='width:20em'></td>");
                    html.Append("<td style='width:60em' align='center'; style='font-size:8px'>" + ds.Tables[0].Rows[0]["DealerAddress"] + "<br/><br/></td>");
                    html.Append("<td style='width:20em'></td>");

                    html.Append("</tr>");
                    //html.Append("<tr>");
                    //html.Append("<td colspan='3' align='center'; style='font-size:7px'>TIN No:" + ds.Tables[0].Rows[0]["TinNumber"] + " Excise RegNo:" + ds.Tables[0].Rows[0]["dmExciseNo"] + " CST No:" + ds.Tables[0].Rows[0]["CSTNumber"] + " VAT No:" + ds.Tables[0].Rows[0]["VATNumberORLST"] + " PAN No:" + ds.Tables[0].Rows[0]["PermanentAccntNo"] + "</td>");
                    //html.Append("<tr>");
                    html.Append("</table>");

                    html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
                    html.Append("<tr><td style='width:16em' colspan='2' style='font-size:9px'><b>Customer Name:</b>" + dsDetails.Tables[0].Rows[0]["CustomerName"] + "<br/><br/></td>");
                    html.Append("<td style=' width:16em' colspan='2'></td>");
                    html.Append("<td style=' width:16em' colspan='2' style='font-size:9px'></td></tr>");
                    html.Append("</table>");

                    //html.Append("<div>");
                    //html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
                    //html.Append("<tr><td style='width:16em' colspan='2' style='font-size:9px'><b>Debit Total:</b>" + debit + "<br/><b>Credit Total:</b>" + credit + "<br/><br/></td>");
                    //html.Append("<td style=' width:16em' colspan='2'></td>");
                    //html.Append("<td style=' width:16em' colspan='2' style='font-size:9px'><br/><br/></td></tr>");
                    //html.Append("</table");
                    //html.Append("</div>");

                    DataTable dt = dsDetails.Tables[0];
                    html.Append("<table border='0.1' style=' width:100%'>");
                    html.Append("<tbody>");
                    //   html.Append("<tr style='border-bottom: 1px solid black'> ");
                    html.Append("<tr> ");
                  //  html.Append("<th style='font-size:8px' align='center'><b>Customer Name</b></th>");
                    html.Append("<th style='font-size:8px' align='center'><b>Document No</b></th>");
                    //html.Append("<th><b>Description</b></th>");
                    html.Append("<th style='font-size:8px' align='center'><b>Document Date</b></th>");
                    html.Append("<th style='font-size:8px' align='center'><b>Document Type</b></th>");
                    html.Append("<th style='font-size:8px' align='center'><b>Debit Rs</b></th>");
                    html.Append("<th style='font-size:8px' align='center'><b>Credit Rs</b></th>");

                    html.Append("</tr>");
                    html.Append("</tbody>");
                    foreach (DataRow dr in dt.Rows)
                    {


                        html.Append("<tr>");
                    //    html.Append("<td style='font-size:7px' >" + dr["CustomerName"].ToString() + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + dr["docNO"].ToString() + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + dr["date"].ToString() + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + dr["Documenttype"].ToString() + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + Decimal.Round(Convert.ToDecimal(dr["Debit Rs"].ToString()), 0).ToString("#,##0.##") + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + Decimal.Round(Convert.ToDecimal(dr["Cedit Rs"].ToString()), 0).ToString("#,##0.##") + "</td>");


                        html.Append("</tr>");

                       
                            debit = debit + Convert.ToDecimal(dr["Debit Rs"]);
                      
  
                            credit = credit + Convert.ToDecimal(dr["Cedit Rs"]);

                        
                    }
                   
                    html.Append("</table>");
                    netamount = (Convert.ToDecimal(debit) - Convert.ToDecimal(credit));

                    html.Append("<br/>");

                    html.Append("</div>");

                    html.Append("<br/>");

                    html.Append("<table border='0' style='width:100%' cellspacing = '7' cellpadding = '0'>");

                    html.Append("<tr><td style='width:16em' style='font-size:9px'></td>");
                    html.Append("<td style='width:16em' style='font-size:9px'></td>");
                    html.Append("<td style='width:16em'></td>");
                    html.Append("<td style='width:16em'></td>");
                    html.Append("<td valign='top' style='width:16em' style='font-size:9px'><b>Debit Amount:</b> </td>");
                    // string PPP = decimal.Round(Convert.ToDecimal(ds.Tables[0].Rows[0]["NetAmount"].ToString()), 0).ToString("#,##0.##");
                    //   html.Append("<td valign='top' style='width:16em' style='font-size:9px' align='right'>" + PPP + "</td></tr>");
                    string da = decimal.Round(Convert.ToDecimal(debit.ToString()), 0).ToString("#,##0.##");
                    html.Append("<td valign='top' style='width:16em' style='font-size:9px' align='right'>" + da + "</td></tr>");

                    html.Append("<tr><td style='width:16em' style='font-size:9px'></td>");
                    html.Append("<td style='width:16em' style='font-size:9px'></td>");
                    html.Append("<td style='width:16em'></td>");
                    html.Append("<td style='width:16em'></td>");
                    html.Append("<td valign='top' style='width:16em' style='font-size:9px'><b>Credit Amount:</b> </td>");
                    // string PPP = decimal.Round(Convert.ToDecimal(ds.Tables[0].Rows[0]["NetAmount"].ToString()), 0).ToString("#,##0.##");
                    //   html.Append("<td valign='top' style='width:16em' style='font-size:9px' align='right'>" + PPP + "</td></tr>");
                    string ca = decimal.Round(Convert.ToDecimal(credit.ToString()), 0).ToString("#,##0.##");
                    html.Append("<td valign='top' style='width:16em' style='font-size:9px' align='right'>" + ca + "</td></tr>");

                    html.Append("<tr><td style='width:16em' style='font-size:9px'></td>");
                    html.Append("<td style='width:16em' style='font-size:9px'></td>");
                    html.Append("<td style='width:16em'></td>");
                    html.Append("<td style='width:16em'></td>");
                    html.Append("<td valign='top' style='width:16em' style='font-size:9px'><b>Net Amount:</b> </td>");
                    // string PPP = decimal.Round(Convert.ToDecimal(ds.Tables[0].Rows[0]["NetAmount"].ToString()), 0).ToString("#,##0.##");
                    //   html.Append("<td valign='top' style='width:16em' style='font-size:9px' align='right'>" + PPP + "</td></tr>");
                    netamount = Convert.ToDecimal(da) - Convert.ToDecimal(ca);
                    string na = decimal.Round(Convert.ToDecimal(netamount.ToString()), 0).ToString("#,##0.##");
                    html.Append("<td valign='top' style='width:16em' style='font-size:9px' align='right'>" + na + "</td></tr>");

                    html.Append("</table>");

                    html.Append("<br/>");
                    html.Append("<br/>");
                    //html.Append("<br/>");
                    //html.Append("<br/>");
                    //html.Append("<br/>");

                    html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
                    html.Append("<tr>");
                    html.Append("<td style=' width:25em' colspan='4'></td>");
                    html.Append("<td style=' width:25em'></td>");
                    html.Append("<td style=' width:25em' style='font-size:9px'> <br/><br/>Authorized Signatory<br/><br/><br/> </td>");
                    html.Append("</tr>");
                    html.Append("</table>");

                    //html.Append("<table>");
                    //html.Append("<tr><td style='width:16em' colspan='2' style='font-size:9px'><b>Currency: </b> INR <br/><b>Payment Terms(days):</b>" + dsDetails.Tables[0].Rows[0]["date"] + "</td>");
                    //html.Append("<tr><td style='width:16em' colspan='2'></td>");
                    ////  html.Append("<tr><td valign='top' style='width:16em' colspan='2' style='font-size:9px'><b>Sales Person:</b> " + ds.Tables[0].Rows[0]["Name"] + "<br/></td></tr> ");

                    //html.Append("</table>");
                    StringReader sr = new StringReader(html.ToString());
                    Document pdfDoc = new Document(PageSize.A4, 60f, 20f, 20f, 60f);
                    
                    
                    HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
                    PdfWriter writer = PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
                    writer.PageEvent = new PDFFooter();
                    pdfDoc.Open();
                    htmlparser.Parse(sr);
                    pdfDoc.Close();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=AccountStatement"+DateTime.Now+".pdf");
                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    Response.Write(pdfDoc);
                    Response.End();


                }
            }

        }
        

        private void FillAccountStatementGrid()
        {
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            DasSTO.DealerID = DealerID;
            DataSet ds = DASDataAccess.FillAccountStatement(DasSTO);
            if (ds != null)
            {
                gvDealerAccountStatement.DataSource = ds;
                gvDealerAccountStatement.DataBind();
                //gvDealerAccountStatement.UseAccessibleHeader = true;
                //gvDealerAccountStatement.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }
        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> GetDetails(string prefixText)
        //{
        //    DataSet dsDetails = new DataSet();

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

        protected void txtSearchTerm_TextChanged(object sender, EventArgs e)
        {
            string Cid = hfcustomerID.Value;

            //DataSet dsDetails = new DataSet();

            //dsDetails = AutoComplete.FetchAutoComplete(null, txtCustomerName.Text.Replace("'", "''"), "proc_CEMSRevamp_SearchCustomer_Web");
            //if (dsDetails.Tables[0].Rows.Count > 0)
            {
                Session["CustomerID"] = Cid;
            }


        }

        protected void btnSaerch_Click(object sender, EventArgs e)
        {
            FilterValues();
            if(txtCustomerName.Text!="" && Session["CustomerID"]!=null)
            { 
            btnPdf.Visible = true;
            }
            else
            {
                btnPdf.Visible = false;
            }

            lblCredit.Text = "";
            lblDebit.Text = "";
            decimal sum = 0;
            decimal sum1 = 0;

            decimal add = 0;
            decimal a;
            decimal b;
            decimal c;

            foreach (GridViewRow row in gvDealerAccountStatement.Rows)
            {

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

                lblCredit.Text = a.ToString("#,##0.##");
                lblDebit.Text = b.ToString("#,##0.##");
                add = Convert.ToDecimal(sum + sum1);
                c = Convert.ToDecimal(add);
                lblNetAmount.Text = c.ToString("#,##0.##");
            }
        }

        

        protected void btnPdf_Click(object sender, EventArgs e)
        {
            btnPdf.Visible = false;
            if (txtCustomerName.Text != "")
            {
                DownloadPDF();
                

            }
            else
            {
                uscMsgBox1.AddMessage("Please select customer name!!!", uscMsgBox.enmMessageType.Attention);    
            }
            
        }
    }
}