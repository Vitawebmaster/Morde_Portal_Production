using CEMS.Utility.DataAccessUtility;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class PhysicalInventoryList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Physical Inventory List";
                FillPIListGrid();
            }
        }

        private void FillPIListGrid()
        {
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@dealerID", DealerID);
            DataSet dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMS_PIList", sp);

            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvPIList.DataSource = dsDetails;
                gvPIList.DataBind();
                gvPIList.UseAccessibleHeader = true;
                gvPIList.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvPIList.DataSource = null;
                gvPIList.DataBind();
            }
        }

        protected void lnkGeneratePDF_Click(object sender, EventArgs e)
        {
            LinkButton ctrl = (LinkButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            LinkButton lnkGeneratePDF = (LinkButton)grdvw.FindControl("lnkGeneratePDF");
            var id = gvPIList.DataKeys[grdvw.RowIndex].Value.ToString();
            DownLoadPDF(id);

        }

        private void DownLoadPDF(string id)
        {
            string urlPath = Common.GetBaseURL() + "/PhysicalInventoryPdf.aspx?id=" + id;
            Document itextDoc = new Document(PageSize.A4, 60, 20, 20, 60);
            PdfWriter pdfDoc = PdfWriter.GetInstance(itextDoc, Response.OutputStream);
            pdfDoc.PageEvent = new PDFFooter();
            System.Net.WebClient webClient = new System.Net.WebClient();
            //passing url of local web page to read its html content
            //Stream responseData = webClient.OpenRead("http://localhost:2525/PhysicalInventoryPdf.aspx?id=" + id);
            //Stream responseData = webClient.OpenRead("http://dev4.copia21.com/PhysicalInventoryPdf.aspx?id=" + id);
            Stream responseData = webClient.OpenRead(urlPath);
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
            Response.AddHeader("content-disposition", "attachment;filename=Inventory" + ISO_Date() + ".pdf");
            Response.End();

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
        static String ISO_Date()
        {
            return DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff");
        }

        protected void gvPIList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmdView")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);
                Label lblPIID = (Label)gvPIList.Rows[RowIndex].FindControl("lblPIID");
                try
                {
                    Response.Redirect("CreatePhysicalInventory.aspx?PIID=" + lblPIID.Text + "&CommandType=View");
                }

                catch
                {
                    throw;
                }

            }
        }
    }
}