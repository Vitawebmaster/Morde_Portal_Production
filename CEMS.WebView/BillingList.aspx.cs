using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System.Configuration;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using CEMS.DataAccess;
using CEMS.WebView.UserControls;
using System.Text;

namespace CEMS.WebView
{
    public partial class BillingList : System.Web.UI.Page
    {
        BillingListDTO billingListDTO = new BillingListDTO();
        IBillingListPresenter billingListPresenter = (new Resolver()).ResolverBillingListPresenter();
        BillingListDataAccess BLDA = new BillingListDataAccess();
        string searchval;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                SetData();
                FillddlObjectType();
            }
        }

        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Secondary Invoice List";
            autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
        }

        private void FillddlObjectType()
        {
            DataSet ds1 = new DataSet();
            try
            {
                ds1 = BLDA.GetObjectType();
                ddlObjectType.DataSource = ds1;
                ddlObjectType.DataValueField = "ObjectID";
                ddlObjectType.DataTextField = "ObjectType";
                ddlObjectType.DataBind();


            }
            catch
            {
                ddlObjectType.DataSource = null;
                ddlObjectType.DataBind();
            }
        }

        private void FillGrid(string searchval)
        {
            DataSet ds1 = new DataSet();

            {
                try
                {
                    if (searchval == "BillNo")
                    {
                        billingListDTO.searchtearm = txtBillNo.Text;
                        billingListDTO.searchval = searchval;
                    }
                    else if (searchval == "CustomerName")
                    {
                        billingListDTO.searchtearm1 = txtCustomerName.Text;
                        billingListDTO.searchval = searchval;
                    }

                    else if (searchval == "BillDate")
                    {
                        billingListDTO.Fromdate = Convert.ToDateTime(txtFromDate.Text);

                        billingListDTO.Todate = Convert.ToDateTime(txtToDate.Text);
                        billingListDTO.searchval = searchval;
                    }
                    else if (searchval == "SONumber")
                    {
                        billingListDTO.searchtearm2 = txtSONumber.Text;
                        billingListDTO.searchval = searchval;
                    }
                    else
                    {
                        billingListDTO.searchval = searchval;
                    }

                    string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                    billingListDTO.DealerID = DealerID;
                    ds1 = billingListPresenter.FillGV(billingListDTO);
                    if (ds1.Tables[0].Rows.Count > 0 && ds1 != null)
                    {
                        gvBillingList.DataSource = ds1;
                        gvBillingList.DataBind();
                        gvBillingList.UseAccessibleHeader = true;
                        gvBillingList.HeaderRow.TableSection = TableRowSection.TableHeader;
                    }
                    else
                    {
                        gvBillingList.DataSource = null;
                        gvBillingList.DataBind();
                    }

                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        protected void ddlSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSearchBy.SelectedValue == "BillDate")
            {

                txtFromDate.Focus();



            }
            else if (ddlSearchBy.SelectedValue == "BillNo")
            {

                txtBillNo.Focus();
            }
            else if (ddlSearchBy.SelectedValue == "CustomerName")
            {


                txtCustomerName.Focus();
            }

            else if (ddlSearchBy.SelectedValue == "SONumber")
            {
                txtSONumber.Focus();


            }

        }
        private void FilterValues()


        {

            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            string WhereText = "";
            DataSet dsDetails = new DataSet();

            if (DealerID != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and so.DealerID='" + DealerID + "'";
                }
                else
                {
                    WhereText = "where so.DealerID='" + DealerID + "'";
                }
            }


            if (txtCustomerName.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and cm.CustomerID='" + Session["CustomerID"].ToString() + "'";
                }
                else
                {
                    WhereText = "where cm.CustomerID='" + Session["CustomerID"].ToString() + "'";
                }
            }




            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                if (WhereText != "")


                {
                    WhereText += "and Convert(varchar,sob.BillDate,106) between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
                else
                {
                    WhereText = "where Convert(varchar,sob.BillDate,106) between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
            }




            if (txtBillNo.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and sob.billNumber= '" + txtBillNo.Text + "'";
                }
                else
                {
                    WhereText = "where sob.billNumber= '" + txtBillNo.Text + "'";
                }
            }

            if (ddlObjectType.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and so.ObjectTypeId='" + ddlObjectType.SelectedValue + "'";
                }
                else
                {
                    WhereText = "where so.ObjectTypeId='" + ddlObjectType.SelectedValue + "'";
                }
            }

            if (txtSONumber.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and so.SalesOrderNo='" + txtSONumber.Text + "'";
                }
                else
                {
                    WhereText = "where so.SalesOrderNo='" + txtSONumber.Text + "'";
                }
            }



            //     string AllFilters = "" + FilterDealerName + " " + FilterCustomerName + " " + FilterStatus + " " + FilterBillNo + " ";


            string str = " select sob.BillId,sob.billNumber,sob.BillDate,so.SalesOrderNo,so.SalesOrderID, " +
                         " cm.CustomerName, sob.WhenCreated,sob.TotalInvoiceAmount,'' as [Quantity], so.ObjectTypeId, ObjectTypeMaster.ObjectType from SalesOrderBills sob " +
                         " join  SalesOrder so on so.SalesOrderID=sob.SONumber " +
                         " join CustomerMaster cm on so.CustomerId= cm.CustomerID " +
                         " join ObjectTypeMaster on ObjectTypeMaster.ObjectID=so.ObjectTypeId " + WhereText
                         + "Order by sob.BillDate desc ";


            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);

            //    return dsDetails;
            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvBillingList.DataSource = dsDetails;
                gvBillingList.DataBind();

            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
            }
            //  Session.Remove("ItemId");
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            FilterValues();

            lblTotalValue.Text = "";
            lblTotalQuantity.Text = "";
            decimal sum = 0;
            decimal sum1 = 0;
            decimal a;
            decimal b;
            decimal c;
            decimal add = 0;
            //  decimal temp = 0;
            foreach (GridViewRow row in gvBillingList.Rows)
            {

                Label lblTotalAmt = (Label)row.FindControl("lblTotalAmt");
                Label lblQuantity = (Label)row.FindControl("lblQuantity");


                if (lblTotalAmt.Text == "")
                {
                    lblTotalAmt.Text = "0";


                }

                sum1 = Convert.ToDecimal(lblTotalAmt.Text) + sum1;
                lblTotalValue.Text = Convert.ToString(sum1);

                if (lblQuantity.Text == "")
                {
                    lblQuantity.Text = "0";



                }
                sum = Convert.ToDecimal(lblQuantity.Text) + sum;
                lblTotalQuantity.Text = Convert.ToString(sum);


                a = Convert.ToDecimal(sum);
                b = Convert.ToDecimal(sum1);


                lblTotalQuantity.Text = a.ToString("#,##0.##");
                lblTotalValue.Text = b.ToString("#,##0.##");
                add = Convert.ToDecimal(sum + sum1);
                c = Convert.ToDecimal(add);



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

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            string Cid = hfcustomerID.Value;
            //DataSet dsDetails = new DataSet();

            //dsDetails = AutoComplete.FetchAutoComplete(null, txtCustomerName.Text.Replace("'", "''"), "proc_CEMSRevamp_SearchCustomer_Web");
            //if (dsDetails.Tables[0].Rows.Count > 0)
            {
                Session["CustomerID"] = Cid;
            }
        }


        private void DownLoadPDF(string id)
        {
            

            string urlPath = Common.GetBaseURL() + "/BillDoc.aspx?id=" + id;
            //string abc = GenerateHeader(FindInvoiceDetails(id));
            Document itextDoc = new Document(PageSize.A4.Rotate(), 60, 20, 20, 60);
            PdfWriter pdfDoc = PdfWriter.GetInstance(itextDoc, Response.OutputStream);
            pdfDoc.PageEvent = new PDFFooter();

            System.Net.WebClient webClient = new System.Net.WebClient();
            //passing url of local web page to read its html content
            //Stream responseData = webClient.OpenRead("http://dev4.copia21.com/BillDoc.aspx?id=" + id);

            // convert string to stream
           // byte[] byteArray = Encoding.UTF8.GetBytes(abc);
            //byte[] byteArray = Encoding.ASCII.GetBytes(contents);
           // MemoryStream responseData = new MemoryStream(byteArray);

            Stream responseData = webClient.OpenRead(urlPath);
            // Stream responseData = webClient.OpenRead("http://localhost:2525/BillDoc.aspx?id=" + id);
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
            Response.AddHeader("content-disposition", "attachment;filename=Invoice" + DateTime.Now + ".pdf");
            Response.End();
        }



        protected void lnkGenenratePDF_Click(object sender, EventArgs e)
        {
            LinkButton ctrl = (LinkButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            LinkButton lnkGeneratePDF = (LinkButton)grdvw.FindControl("lnkGeneratePDF");
            //upBL.Triggers.Add(new PostBackTrigger { ControlID = lnkGeneratePDF.UniqueID});

            var id = gvBillingList.DataKeys[grdvw.RowIndex].Value.ToString();
            DownLoadPDF(id);



        }

        //public class PDFFooter : PdfPageEventHelper
        //{
        //    PdfContentByte cb;
        //    // write on top of document
        //    public override void OnOpenDocument(PdfWriter writer, Document document)
        //    {
        //        base.OnOpenDocument(writer, document);
        //        PdfPTable tabFot = new PdfPTable(new float[] { 1F });
        //        tabFot.SpacingAfter = 10F;
        //        PdfPCell cell;
        //        tabFot.TotalWidth = 300F;
        //        cell = new PdfPCell(new Phrase("Morde Food Private Ltd"));
        //        tabFot.AddCell(cell);
        //        tabFot.WriteSelectedRows(0, -1, 150, document.Top, writer.DirectContent);
        //    }

        //    // write on start of each page
        //    public override void OnStartPage(PdfWriter writer, Document document)
        //    {
        //        base.OnStartPage(writer, document);
        //    }

        //    // write on end of each page
        //    public override void OnEndPage(PdfWriter writer, Document document)
        //    {
        //        base.OnEndPage(writer, document);
        //        PdfPTable tabFot = new PdfPTable(new float[] { 1F });
        //        PdfPCell cell;


        //        tabFot.TotalWidth = 300F;
        //        cell = new PdfPCell(new Phrase("Footer"));
        //        tabFot.AddCell(cell);
        //        tabFot.WriteSelectedRows(0, -1, 150, document.Bottom, writer.DirectContent);
        //    }

        //    //write on close of document
        //    public override void OnCloseDocument(PdfWriter writer, Document document)
        //    {
        //        base.OnCloseDocument(writer, document);
        //    }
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
                   // cb.AddTemplate(footerTemplate, document.PageSize.GetRight(180) + len, document.PageSize.GetBottom(30));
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

        protected void Button1_Click(object sender, EventArgs e)
        {
            txtFromDate.Text = "";
            txtToDate.Text = "";
            txtSONumber.Text = "";
            txtBillNo.Text = "";
            txtCustomerName.Text = "";
        }

        protected void gvBillingList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string WhereText = "";
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblBillId = (Label)e.Row.FindControl("lblBillId");
                Label lblQuantity = (Label)e.Row.FindControl("lblQuantity");

                WhereText = " Where SalesOrderBillItems.billid='" + lblBillId.Text + "'";
                string str = " select sum(Convert(decimal(18,2),BilledQty)) as Quantity from SalesOrderBillItems " + WhereText;
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblQuantity.Text = ds.Tables[0].Rows[0]["Quantity"].ToString();
                }
            }
        }

        protected void gvBillingList_Sorting(object sender, GridViewSortEventArgs e)
        {
            FilterValues();

            DataSet ds = (DataSet)gvBillingList.DataSource;
            DataTable dt = new DataTable();
            dt = ds.Tables[0];
            {
                string SortDir = string.Empty;
                if (dir == SortDirection.Ascending)
                {
                    dir = SortDirection.Descending;
                    SortDir = "Desc";
                }
                else
                {
                    dir = SortDirection.Ascending;
                    SortDir = "Asc";
                }

                DataView sortedView = new DataView(ds.Tables[0]);
                sortedView.Sort = e.SortExpression + " " + SortDir;

                DataTable dtSorted = sortedView.ToTable();

                DataSet dsSorted = new DataSet();

                dsSorted.Tables.Add(dtSorted);

                gvBillingList.DataSource = dsSorted;
                gvBillingList.DataBind();
            }
        }

        public SortDirection dir
        {
            get
            {
                if (ViewState["dirState"] == null)
                {
                    ViewState["dirState"] = SortDirection.Ascending;
                }
                return (SortDirection)ViewState["dirState"];
            }
            set
            {
                ViewState["dirState"] = value;
            }

        }

        protected void gvBillingList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmdView")
            {

                int RowIndex = Convert.ToInt32(e.CommandArgument);


                Label lblBillId = (Label)gvBillingList.Rows[RowIndex].FindControl("lblBillId");
                try
                {
                    Response.Redirect("SalesOrderBilling.aspx?BillId=" + lblBillId.Text + "&CommandType=View");
                }

                catch
                {
                    throw;
                }

            }
        }


        public DataSet FindInvoiceDetails(string id)
        {
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@BillId", id);
            DataSet ds = DBConnection.ExecuteDataSetSPDB("CEMS_FillPDFDetails", parameter);
            return ds;



        }

        private string GenerateHeader(DataSet ds)
        {
            decimal sumqty = 0;
            decimal caltotalamount = 0;
            StringBuilder html = new StringBuilder();


            //    html.Append("<div>");

            //main header
            //html.Append("<div style='text-align:center;'>");
            //if (ds.Tables[0].Rows[0]["CashSale"].ToString() == "True" || ds.Tables[0].Rows[0]["CashSale"].ToString() == "true")
            //{
            //    html.Append("<h2>CASH SALE</h2> <br/>");
            //}
            //else
            //{
            //    html.Append("<h2> TAX INVOICE</h2> <br/>");
            //}
            //html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
            //html.Append("<tr>");
            //html.Append("<td style='width:30em'></td>");
            //html.Append("<td style='width:30em' align='center'> </td>");
            //html.Append("<td style='width:20em' colspan='2' align='right'; style='font-size:12px'>Delivery Cum Challan</td>");

            //html.Append("</tr>");
            //html.Append("</table>");

            //html.Append("<b>" + ds.Tables[0].Rows[0]["DealerName"].ToString() + "</b><br/>");
            //html.Append("</div>");



            //html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
            //html.Append("<tr>");
            //html.Append("<td style='width:20em'></td>");
            //html.Append("<td style='width:60em' align='center'; style='font-size:8px'>" + ds.Tables[0].Rows[0]["DealerAddress"] + "<br/></td>");
            //html.Append("<td style='width:20em'></td>");

            //html.Append("</tr>");
            //html.Append("<tr>");
            //html.Append("<td colspan='3' align='center'; style='font-size:7px'>TIN No:" + ds.Tables[0].Rows[0]["TinNumber"] + " Excise RegNo:" + ds.Tables[0].Rows[0]["dmExciseNo"] + " CST No:" + ds.Tables[0].Rows[0]["dmCSTNumber"] + " VAT No:" + ds.Tables[0].Rows[0]["dmVATNumberORLST"] + " PAN No:" + ds.Tables[0].Rows[0]["dmPermanentAccntNo"] + "<br/> Email:" + ds.Tables[0].Rows[0]["Email"] + "</td>");
            //html.Append("<tr>");
            //html.Append("</table>");

            //html.Append("<div>");
            //html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
            //html.Append("<tr><td style='width:16em' colspan='2' style='font-size:9px'><b>Invoice No:</b>" + ds.Tables[0].Rows[0]["BillNumber"] + "<br/><b>PO Number:</b>" + ds.Tables[0].Rows[0]["RefPOID"] + "<br/><br/></td>");
            //html.Append("<td style=' width:16em' colspan='2'></td>");
            //html.Append("<td style=' width:16em' colspan='2' style='font-size:9px'><b>Invoice Date:</b>" + ds.Tables[0].Rows[0]["BillDate"] + "<br/><b>PO Date:</b>" + ds.Tables[0].Rows[0]["PODate"] + "<br/><br/></td></tr>");


            //if (ds.Tables[0].Rows[0]["CashSale"].ToString() == "False" || ds.Tables[0].Rows[0]["CashSale"].ToString() == "false")
            //{
            //    html.Append("<tr><td style=' width:16em' colspan='2' style='font-size:9px'><b>Bill To: </b></td>");
            //    html.Append("<td style='width:16em' colspan='2' style='font-size:9px'><b>Ship To: </b></td>");
            //    html.Append("<td style='width:16em' colspan='2' style='font-size:9px'><b>Bill To Tax Details</b></td></tr> ");
            //    html.Append("<tr><td valign='top' style='width:16em' colspan='2' style='font-size:9px'>" + ds.Tables[0].Rows[0]["CustomerName"] + "<br/>" + ds.Tables[0].Rows[0]["Address1"] + "</td>");
            //    html.Append("<td valign='top' style='width:16em' colspan='2' style='font-size:9px'>" + ds.Tables[0].Rows[0]["ShipToName"] + "<br/>" + ds.Tables[0].Rows[0]["ShipToAddress"] + "</td>");
            //    html.Append("<td style='width:16em' colspan ='2' style='font-size:7px'>TIN No: " + ds.Tables[0].Rows[0]["TIN"] + "<br/> Excise RegNo: " + ds.Tables[0].Rows[0]["ExciseRegNo"] + " <br/> CST No: " + ds.Tables[0].Rows[0]["CSTNumber"] + "<br/> PAN No: " + ds.Tables[0].Rows[0]["PermanentAccNo"] + " <br/> VAT No: " + ds.Tables[0].Rows[0]["VATNumberorLST"] + "</td></tr>");

            //    html.Append("<tr><td style='width:16em' colspan='2' style='font-size:9px'><b>Currency: </b> INR <br/><b>Payment Terms(days):</b>" + ds.Tables[0].Rows[0]["PaymentTermId"] + "</td>");
            //    html.Append("<tr><td style='width:16em' colspan='2'></td>");
            //    html.Append("<tr><td valign='top' style='width:16em' colspan='2' style='font-size:9px'><b>Sales Person:</b> " + ds.Tables[0].Rows[0]["Name"] + "<br/></td></tr> ");

            //    html.Append("</table>");
            //    html.Append("</div>");
            //}
            //else
            //{
            //    html.Append("<tr><td style='width:16em' colspan='2' style='font-size:9px'><b>Currency: </b> INR <br/><b>Payment Terms(days):</b>" + ds.Tables[0].Rows[0]["PaymentTermId"] + "</td>");
            //    html.Append("<tr><td style='width:16em' colspan='2'></td>");
            //    html.Append("<tr><td valign='top' style='width:16em' colspan='2' style='font-size:9px'><b>Sales Person:</b> " + ds.Tables[0].Rows[0]["Name"] + "<br/></td></tr> ");

            //    html.Append("</table>");
            //    html.Append("</div>");
            //}
            //html.Append("<br />");

            ////addres
            //html.Append("<div>");


            //DataTable dt = ds.Tables[1];



            //html.Append("<table border='0.1' style=' width:100%'>");
            //html.Append("<tbody>");

            //if (ds.Tables[0].Rows[0]["PrintDiscount"].ToString() == "False")
            //{
            //    html.Append("<tr> ");
            //    html.Append("<th style='font-size:8px' width='5%' align='center'><b>Sr.</b></th>");
            //    html.Append("<th style='font-size:8px' width='25%' align='center'><b>Description</b></th>");

            //    html.Append("<th style='font-size:8px' align='center'><b>Qty.</b></th>");
            //    html.Append("<th style='font-size:8px' align='center'><b>MRP</b></th>");

            //    html.Append("<th style='font-size:8px' align='center'><b>Net Price</b></th>");
            //    html.Append("<th style='font-size:8px' align='center'><b> Amount</b></th>");
            //    html.Append("</tr>");
            //}
            //else
            //{
            //    html.Append("<tr> ");
            //    html.Append("<th style='font-size:8px' width='5%' align='center'><b>Sr.</b></th>");
            //    html.Append("<th style='font-size:8px' width='25%' align='center'><b>Description</b></th>");

            //    html.Append("<th style='font-size:8px' align='center'><b>Qty.</b></th>");
            //    html.Append("<th style='font-size:8px' align='center'><b>MRP</b></th>");
            //    html.Append("<th style='font-size:8px' align='center'><b>Price</b></th>");
            //    html.Append("<th style='font-size:8px' align='center'><b>Discount</b></th>");
            //    html.Append("<th style='font-size:8px' align='center'><b>Net Price</b></th>");
            //    html.Append("<th style='font-size:8px' align='center'><b> Amount</b></th>");
            //    html.Append("</tr>");
            //}
            //html.Append("</tbody>");

            //foreach (DataRow dr in dt.Rows)
            //{
            //    if (ds.Tables[1].Rows[0]["Discount"].ToString() == ds.Tables[1].Rows[0]["BasicPrice"].ToString())
            //    {
            //        html.Append("<tr>");
            //        html.Append("<td style='font-size:7px' width='5%' align='right'>" + dr["Index"].ToString() + "</td>");
            //        html.Append("<td width='25%' style='font-size:7px'>" + dr["Description"].ToString() + "</td>");
            //        html.Append("<td style='font-size:7px' align='right'>" + dr["Qty(kg)"].ToString() + "</td>");
            //        html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["MRP"].ToString()), 2).ToString("#,##0.##") + "</td>");
            //        html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["BasicPrice"].ToString()), 2).ToString("#,##0.##") + "</td>");
            //        html.Append("<td style='font-size:7px' align='right'>" + "" + "</td>");
            //        html.Append("<td style='font-size:7px' align='right'>" + "" + "</td>");
            //        html.Append("<td style='font-size:7px' align='right'>" + "" + "</td>");

            //        html.Append("</tr>");
            //    }
            //    else
            //    {
            //        if (ds.Tables[0].Rows[0]["PrintDiscount"].ToString() == "True")
            //        {
            //            html.Append("<tr>");
            //            html.Append("<td style='font-size:7px' width='5%' align='right'>" + dr["Index"].ToString() + "</td>");
            //            html.Append("<td width='25%' style='font-size:7px'>" + dr["Description"].ToString() + "</td>");
            //            html.Append("<td style='font-size:7px' align='right'>" + dr["Qty(kg)"].ToString() + "</td>");
            //            html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["MRP"].ToString()), 2).ToString("#,##0.##") + "</td>");
            //            html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["BasicPrice"].ToString()), 2).ToString("#,##0.##") + "</td>");
            //            if (ds.Tables[0].Rows[0]["DiscTypeForPrint"].ToString() == "1")
            //            {
            //                html.Append("<td style='font-size:7px' align='right'>" + dr["Discount"].ToString() + "</td>");
            //            }
            //            else if (ds.Tables[0].Rows[0]["DiscTypeForPrint"].ToString() == "2")
            //            {
            //                decimal disc;
            //                decimal discountvalue = Convert.ToDecimal(dr["Discount"]);
            //                decimal basicprice = Convert.ToDecimal(dr["BasicPrice"]);
            //                disc = (discountvalue / basicprice * 100);
            //                string disc1 = decimal.Round(Convert.ToDecimal(disc.ToString()), 2).ToString("#,##0.##");
            //                html.Append("<td style='font-size:7px' align='right'>" + disc1 + "</td>");
            //            }
            //            html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["Price"].ToString()), 2).ToString("#,##0.##") + "</td>");
            //            html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["NetAmount"].ToString()), 2).ToString("#,##0.##") + "</td>");

            //            html.Append("</tr>");
            //        }
            //        else if (ds.Tables[0].Rows[0]["PrintDiscount"].ToString() == "False")
            //        {
            //            html.Append("<tr>");
            //            html.Append("<td style='font-size:7px' width='5%' align='right'>" + dr["Index"].ToString() + "</td>");
            //            html.Append("<td width='25%' style='font-size:7px'>" + dr["Description"].ToString() + "</td>");
            //            html.Append("<td style='font-size:7px' align='right'>" + dr["Qty(kg)"].ToString() + "</td>");
            //            html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["MRP"].ToString()), 2).ToString("#,##0.##") + "</td>");

            //            html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["Price"].ToString()), 2).ToString("#,##0.##") + "</td>");
            //            html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["NetAmount"].ToString()), 2).ToString("#,##0.##") + "</td>");
            //            html.Append("</tr>");
            //        }
            //        else
            //        {
            //            html.Append("<tr>");
            //            html.Append("<td style='font-size:7px' width='5%' align='right'>" + dr["Index"].ToString() + "</td>");
            //            html.Append("<td width='25%' style='font-size:7px'>" + dr["Description"].ToString() + "</td>");
            //            html.Append("<td style='font-size:7px' align='right'>" + dr["Qty(kg)"].ToString() + "</td>");
            //            html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["MRP"].ToString()), 2).ToString("#,##0.##") + "</td>");
            //            html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["BasicPrice"].ToString()), 2).ToString("#,##0.##") + "</td>");
            //            html.Append("<td style='font-size:7px' align='right'>" + dr["Discount"].ToString() + "</td>");
            //            html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["Price"].ToString()), 2).ToString("#,##0.##") + "</td>");
            //            html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["NetAmount"].ToString()), 2).ToString("#,##0.##") + "</td>");
            //            html.Append("</tr>");
            //        }
            //    }
            //    if (sumqty != 0)
            //    {
            //        sumqty = sumqty + Convert.ToDecimal(dr["Qty(kg)"]);
            //    }
            //    else
            //    {
            //        sumqty = Convert.ToDecimal(dr["Qty(kg)"]);
            //    }
            //    if (caltotalamount != 0)
            //    {
            //        caltotalamount = caltotalamount + Convert.ToDecimal(dr["NetAmount"]);
            //    }
            //    else
            //    {
            //        caltotalamount = Convert.ToDecimal(dr["NetAmount"]);
            //    }

            //}

            //html.Append("</table>");
            //html.Append("</div>");
            //html.Append("<br/>");

            //html.Append("<table border='0' style='width:100%' cellspacing = '7' cellpadding = '0'>");

            //html.Append("<tr><td style='width:16em' style='font-size:9px'><b>Total Quantity (kg): </b> </td>");
            //html.Append("<td style='width:16em' style='font-size:9px'>" + sumqty + "</td>");
            //html.Append("<td style='width:16em'></td>");
            //html.Append("<td style='width:16em'></td>");
            //html.Append("<td valign='top' style='width:16em' style='font-size:9px'><b>Total Amount:</b> </td>");

            //string ta = decimal.Round(Convert.ToDecimal(caltotalamount.ToString()), 0).ToString("#,##0.##");
            //html.Append("<td valign='top' style='width:16em' style='font-size:9px' align='right'>" + ta + "</td></tr>");
            //html.Append("<tr><td style='width:16em' style='font-size:9px'><b>Tax Type:</b> </td>");
            //Decimal tia = caltotalamount + Convert.ToDecimal(ds.Tables[0].Rows[0]["TotalTax"]);
            //string tia1 = decimal.Round(Convert.ToDecimal(tia.ToString()), 0).ToString("#,##0.##");
            //string numbers = words(Convert.ToDecimal(tia1.ToString()));
            //html.Append("<td style='width:16em' style='font-size:9px' colspan='3'>" + ds.Tables[0].Rows[0]["TaxType"] + " </td>");

            //html.Append("<td valign='top' style='width:16em' style='font-size:9px'><b>Taxes:</b> </td>");
            //string tx = Decimal.Round(Convert.ToDecimal(ds.Tables[0].Rows[0]["TotalTax"].ToString()), 0).ToString("#,##0.##");
            //html.Append("<td valign='top' style='width:16em' style='font-size:9px' align='right'>" + tx + "</td></tr>");

            //html.Append("<tr><td style='width:16em' style='font-size:9px'><b>Rs.In words: </b> </td>");
            //html.Append("<td style='width:16em' style='font-size:9px' colspan='3'>" + numbers + "</td>");

            //html.Append("<td valign='top' style='width:16em' style='font-size:9px'><b>Tax %:</b> </td>");

            //html.Append("<td valign='top' style='width:16em' style='font-size:9px' align='right'>" + Decimal.Round(Convert.ToDecimal(ds.Tables[0].Rows[0]["TaxValue"].ToString()), 2).ToString("#,##0.##") + "</td></tr>");

            //html.Append("<tr><td style='width:16em' style='font-size:9px'></td>");
            //html.Append("<td style='width:16em' style='font-size:9px' colspan='3'></td>");

            //html.Append("<td valign='top' style='width:16em' style='font-size:9px'><b>Bill Amount:</b> </td>");

            //html.Append("<td valign='top' style='width:16em' style='font-size:9px' align='right'>" + tia1 + "</td></tr>");

            //html.Append("</table>");


            //html.Append("<br/>");
            //html.Append("<br/>");


            //html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
            //html.Append("<tr>");
            //html.Append("<td style=' width:25em' colspan='4'></td>");
            //html.Append("<td style=' width:25em'></td>");
            //html.Append("<td style=' width:25em' style='font-size:9px'> <br/><br/>Authorized Signatory<br/><br/><br/> </td>");
            //html.Append("</tr>");
            //html.Append("</table>");

            //DataTable dt1 = ds.Tables[2];
            //html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
            //html.Append("<tbody>");
            //html.Append("<tr>");
            //html.Append("<th style=' width:25em' colspan='7' style='font-size:8px'><b>Declarations:</b><br/> </th>");


            //html.Append("</tr>");
            //html.Append("</tbody>");

            //foreach (DataRow dr in dt1.Rows)
            //{
            //    html.Append("<tr>");
            //    html.Append("<td style=' width:25em' colspan='7' style='font-size:8px'>" + dr["TermsAndConditions"].ToString() + "</td>");
            //    html.Append("</tr>");
            //}

            //html.Append("</table>");



            html.Append(@"<h3>" + ds.Tables[0].Rows[0]["DealerName"].ToString() + @"</h3>
    <p>
       " + ds.Tables[0].Rows[0]["DealerAddress"] + @"

    </p>
    <table border='1'  style='border - collapse:collapse; text - align:center;width:100 %;'>
              <tr>
      
                  <td> GSTIN No. : 27AAECM5895L1ZQ </td>
         
                     <td> PAN No. : " + ds.Tables[0].Rows[0]["dmPermanentAccntNo"] + @" </td>

                        < td> FSSAI License No.:  10012022000152 </td>
               
                           <td  rowspan = '2' colspan = '2'>
                                  TAX INVOICE <br/>
                  
                                  [As per Section 31 of the CGST Law]

                              </td>
                  
                          </tr>
                  

                          <tr>
                  
                              <td> E - mail ID: " + ds.Tables[0].Rows[0]["Email"] + @"</td>

                                   <td> Website :  </td>
                          
                                      <td> Tel:         Fax:  </td>
                               
                                       </tr>
                               

                                       <tr>
                               
                                           <td  colspan = '3'> PLACE OF SUPPLY :  Karnataka[State Code: 24] </td>
                                    

                                                <td  colspan = '2'> Original for Recipient / Duplicate for Transporter / Triplicate for Supplier </td>
                                         
                                                 </tr>
                                         
                                                 <tr>
                                         
                                                     <td  style = 'text-align:left' rowspan = '6'>
                                                         Bill To Party:<br/>
                                                         " + ds.Tables[0].Rows[0]["CustomerName"] + @" <br/>
                                                        " + ds.Tables[0].Rows[0]["Address1"] + @",<br/>
                                                        
                                                         GSTIN No. :  27AACCM2974Q1ZS <br/>
                                                         State : Karnataka[State Code: 24]
                                                     </td>
                                         

                                                     <td  style = 'text-align:left' rowspan = '6'>
                                                         Ship To Party <br/>
                                                        " + ds.Tables[0].Rows[0]["ShipToName"] + @" <br/>
                                                        " + ds.Tables[0].Rows[0]["ShipToAddress"] + @",<br/>
                                                         
                                                         GSTIN No. :  27AACCM2974Q1ZS <br/>
                                                         State : Karnataka[State Code: 24]
                                                     </td>
                                         
                                                     <td  style = 'text-align:left'>
                                                         Contract No.: 100025

                                                     </td>
                                         

                                                     <td  style = 'text-align:left'>

                                                         Invoice No.:  " + ds.Tables[0].Rows[0]["BillNumber"].ToString() + @"
                                                     </td>
                                         

                                                     <td  style = 'text-align:left'>
                                                         Dated : " + ds.Tables[0].Rows[0]["BillDate"] + @"
                                                     </td>
                                         

                                                 </tr>
                                         
                                                 <tr>
                                         
                                                     <td  style = 'text-align:left'>
                                                         Contract Date:  25 - Dec - 2014

                                                     </td>
                                         

                                                     <td  style = 'text-align:left'>

                                                         Buyer's Order No.: " + ds.Tables[0].Rows[0]["RefPOID"] + @"
                                                     </td>
                                         

                                                     <td  style = 'text-align:left'>
                                                         Dated : " + ds.Tables[0].Rows[0]["PODate"] + @"
                                                     </td>
                                         

                                                 </tr>
                                         

                                                 <tr>
                                         
                                                     <td  style = 'text-align:left'>
                                                         Despatched Through : ROAD

                                                     </td>
                                         

                                                     <td  style = 'text-align:left'>

                                                         Date & Time of Issue of Invoice <br/>
                                                         2 - Dec - 2014 at 15:39
                                                     </td>
                                         

                                                     <td  style = 'text-align:left'>
                                                         Vehicle Registration No.<br/>
                                                         KA - 05 / AB - 9848
                                                     </td>
                                         

                                                 </tr>
                                         

                                                 <tr>
                                         
                                                     <td  style = 'text-align:left'>
                                                         Transporter Name:Shiv Krupa Transport

                                                     </td>
                                         

                                                     <td  style = 'text-align:left'>

                                                         Date & Time of Removal of Goods
                                         
                                                         2 - Dec - 2014 at 17:00


                                                     </td>
                                         

                                                     <td  style = 'text-align:left'>
                                                         Delivery Document No.:

                                                         LR 001

                                                     </td>
                                         

                                                 </tr>
                                         

                                                 <tr>
                                         
                                                     <td  style = 'text-align:left'>
                                                         Category of Consignee:

                                                         Industrial / Direct Supplies


                                                     </td>
                                         

                                                     <td  style = 'text-align:left'>
                                                         Electronic Reference Number : 000000001


                                                     </td>
                                         

                                                     <td  style = 'text-align:left'>
                                                         Dated : 24 - May - 2017


                                                     </td>
                                         

                                                 </tr>
                                         

                                                 <tr>
                                         
                                                     <td  style = 'text-align:left'>
                                                         Payment Term :

                                                         " + ds.Tables[0].Rows[0]["PaymentTermId"] + @" Days from Invoice Date




                                                     </td>
                                         

                                                     <td  style = 'text-align:left'>
                                                         HSN Classification :


                                                     </td>
                                         

                                                     <td  style = 'text-align:left'>
                                                         Cocoa & Cocoa Preparation
                                         
                                                         And / Or Sugar & Sugar Confectionery

                                                     </td>
                                         

                                                 </tr>
                                         


                                             </table>
                                         
<br/>
<br/>
                                             <table border = '1' width = '100%' style = 'border-collapse:collapse; text-align:center'>
                                         
                                                 <tr>
                                         
                                                     <td>
                                                         Sr No
                                                     </td>
                                         
                                                     <td>
                                                         Description of Goods

                                                     </td>
                                         
                                                     <td>
                                                         Product Code

                                                     </td>
                                         
                                                     <td>
                                                         HSN

                                                     </td>
                                         
                                                     <td>
                                                         Quantity Units(Nos)

                                                     </td>
                                         
                                                     <td>
                                                         Quantity KG

                                                     </td>
                                         
                                                     <td>
                                                         MRP Per KG

                                                     </td>
                                         
                                                     <td>
                                                         Price of Goods Per Kg

                                                     </td>
                                         
                                                     <td>
                                                         Total Price of Goods

                                                     </td>
                                         
                                                     <td>
                                                         Discount % and Rs Per Kg


                                                     <td>
                                                         Frieght Per Kg
                                         
                                                         Rs

                                                     </td>
                                         

                                                     <td>
                                                         Taxable Value


                                                     </td>
                                         

                                                     <td  colspan = '2'>
                                                         S G S T


                                                     </td>
                                         

                                                     <td  colspan = '2'>
                                                         C G S T

                                                     </td>
                                         
                                                     <td  colspan = '2'>
                                                         I G S T

                                                     </td>
                                         
                                                 </tr>
                          
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td>
                                                         Rs


                                                     </td>
                                         
                                                     <td>
                                                         Rs


                                                     </td>
                                         
                                                     <td>
                                                         Amount Rs


                                                     </td>
                                         
                                                     <td></td>
                                         

                                                     <td>

                                                         Rs


                                                     </td>
                                         


                                                     <td>
                                                         Amount Rs

                                                     </td>
                                         

                                                     <td>
                                         
                                                         %
                                         



                                                     </td>
                                         
                                                     <td>
                                                         Amount Rs



                                                     </td>
                                         

                                                     <td>
                                         
                                                         %
                                         


                                                     </td>
                                         
                                                     <td>
                                                         Amount Rs



                                                     </td>
                                         
                                                     <td>
                                         
                                                         %
                                         


                                                     </td>
                                         
                                                     <td>
                                                         Amount Rs



                                                     </td>
                                         
                                                 </tr>
                                         
                      ");

            DataTable dt = ds.Tables[1];
            foreach (DataRow dr in dt.Rows)
            {
                if (sumqty != 0)
                {
                    sumqty = sumqty + Convert.ToDecimal(dr["Qty(kg)"]);
                }
                else
                {
                    sumqty = Convert.ToDecimal(dr["Qty(kg)"]);
                }
                if (caltotalamount != 0)
                {
                    caltotalamount = caltotalamount + Convert.ToDecimal(dr["NetAmount"]);
                }
                else
                {
                    caltotalamount = Convert.ToDecimal(dr["NetAmount"]);
                }

                html.Append(@" <tr>
                                  
                                                 <tr  style = 'border: none;'>
                                         
                                                     <td>
                                                         " + dr["Index"].ToString() + @"
                                                     </td>
                                         
                                                     <td>
                                                        " + dr["Description"].ToString() + @"
                                                     </td>
                                         
                                                     <td>
                                                         CH D45
                                                     </td>
                                         
                                                     <td>
                                                         1806 20 00
                                                     </td>
                                         
                                                     <td>
                                                         500 C / B
                                                     </td>
                                         
                                                     <td>
                                                        " + dr["Qty(kg)"].ToString() + @"
                                                     </td>
                                         
                                                     <td>
                                                      " + decimal.Round(Convert.ToDecimal(dr["MRP"].ToString()), 2).ToString("#,##0.##") + @"

                                                     </td>
                                         
                                                     <td>
                                                       " + decimal.Round(Convert.ToDecimal(dr["BasicPrice"].ToString()), 2).ToString("#,##0.##") + @"

                                                     </td>
                                         
                                                     <td>
                                                       " + decimal.Round(Convert.ToDecimal(dr["Price"].ToString()), 2).ToString("#,##0.##") + @"

                                                     </td>
                                         
                                                     <td>
                                                         0 %
                                         
                                                     </td>
                                         

                                                     <td>

                                                         5.00


                                                     </td>
                                         


                                                     <td>
                                                         1, 231, 550.00

                                                     </td>
                                         

                                                     <td>
                                                         14 %
                                         

                                                     </td>
                                         
                                                     <td>
                                                         172, 417.00

                                                     </td>
                                         

                                                     <td>
                                                         14 %
                                         

                                                     </td>
                                         
                                                     <td>
                                                         172, 417.00

                                                     </td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                 </tr>
                                         

                                               
                                         ");
            }

            string ta = decimal.Round(Convert.ToDecimal(caltotalamount.ToString()), 0).ToString("#,##0.##");
            Decimal tia = caltotalamount + Convert.ToDecimal(ds.Tables[0].Rows[0]["TotalTax"]);
            string tia1 = decimal.Round(Convert.ToDecimal(tia.ToString()), 0).ToString("#,##0.##");
            string numbers = words(Convert.ToDecimal(tia1.ToString()));

            html.Append(@"<tr  style = 'border: none'>
                                         
                                                     <td></td>
                                         
                                                     <td>
                                                         Rounded Off
                                                     </td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         

                                                     <td></td>
                                         


                                                     <td></td>
                                         

                                                     <td></td>
                                         
                                                     <td> -0.18 </td>
                                         

                                                     <td></td>
                                         
                                                     <td> -0.18 </td>
                                         
                                                     <td></td>
                                         
                                                     <td>
                                                         -0.45
                                                     </td>
                                         
                                                 </tr>
                                         

                                                 <tr  style = 'border: none'>
                                         
                                                     <td></td>
                                         
                                                     <td> Sub Total </td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td>
                                                         705 Nos
                                                     </td>
                                         
                                                     <td>
                                                     " + sumqty + @"
                                                     </td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td>
                                                       " + caltotalamount + @"
                                                     </td>
                                         
                                                     <td></td>
                                         

                                                     <td></td>
                                         


                                                     <td>
                                                         1, 865, 505.00
                                                     </td>
                                         

                                                     <td></td>
                                         
                                                     <td>
                                                         211, 607.00
                                                     </td>
                                         

                                                     <td></td>
                                         
                                                     <td>
                                                         211, 607.00
                                                     </td>
                                         
                                                     <td></td>
                                         
                                                     <td>
                                                         55, 582.00
                                                     </td>
                                         
                                                 </tr>
                                         

                                                 <tr  style = 'border: none'>
                                         
                                                     <td></td>
                                         
                                                     <td>
                                                         TOTAL INVOICE AMOUNT
                                                     </td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         

                                                     <td></td>
                                         


                                                     <td></td>
                                         

                                                     <td></td>
                                         
                                                     <td></td>
                                         

                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td></td>
                                         
                                                     <td>
                                                       " + tia1 + @"

                                                     </td>
                                         
                                                 </tr>
                                         

                                                 <tr>
                                         
                                                     <td  colspan = '16' style = 'text-align:left'> Total Invoice Value(in words) : INR " + numbers + @" Only </td>
                                         
                                                     <td  rowspan = '4'></td>
                                         
                                                     <td  rowspan = '4'>
                                                         For " + ds.Tables[0].Rows[0]["DealerName"].ToString() + @"
                                                     </td>
                                         
                                                 </tr>
                                         

                                                 <tr>
                                         
                                                     <td  colspan = '16' style = 'text-align:left'> GST Declaration </td>
                                         

                                                 </tr>
                                         


                                                 <tr>
                                         
                                                     <td  colspan = '16' style = 'text-align:left'> FSSAI Declaration : I / We hereby certify that food / foods mentioned in this invoice is/ are warranted to be of the nature and quality which it / these purports / purport to be.</td>
                                         

                                                 </tr>
                                         


                                                 <tr>
                                         
                                                     <td  colspan = '16' style = 'text-align:left'> (SUBJECT TO MUMBAI JURISDICTION)</td>
                                                

                                                        </tr>
                                                

                                                    </table>
                                                
                                                    <br/>
                                                

                                                    <br/>
                                              


                                                                                                ");
            //    html.Append("</div>");

            return html.ToString();
        }

        public string words(decimal numbers)
        {
            int number = Convert.ToInt32(Decimal.Round(numbers, 0));

            if (number == 0) return "Zero";
            if (number == -2147483648) return "Minus Two Hundred and Fourteen Crore Seventy Four Lakh Eighty Three Thousand Six Hundred and Forty Eight";
            int[] num = new int[4];
            int first = 0;
            int u, h, t;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            if (number < 0)
            {
                sb.Append("Minus ");
                number = -number;
            }
            string[] words0 = {"" ,"One ", "Two ", "Three ", "Four ",
"Five " ,"Six ", "Seven ", "Eight ", "Nine "};
            string[] words1 = {"Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ",
"Fifteen ","Sixteen ","Seventeen ","Eighteen ", "Nineteen "};
            string[] words2 = {"Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ",
"Seventy ","Eighty ", "Ninety "};
            string[] words3 = { "Thousand ", "Lakh ", "Crore " };
            num[0] = number % 1000; // units
            num[1] = number / 1000;
            num[2] = number / 100000;
            num[1] = num[1] - 100 * num[2]; // thousands
            num[3] = number / 10000000; // crores
            num[2] = num[2] - 100 * num[3]; // lakhs
            for (int i = 3; i > 0; i--)
            {
                if (num[i] != 0)
                {
                    first = i;
                    break;
                }
            }
            for (int i = first; i >= 0; i--)
            {
                if (num[i] == 0) continue;
                u = num[i] % 10; // ones
                t = num[i] / 10;
                h = num[i] / 100; // hundreds
                t = t - 10 * h; // tens
                if (h > 0) sb.Append(words0[h] + "Hundred ");
                if (u > 0 || t > 0)
                {
                    if (h > 0 || i == 0) sb.Append("and ");
                    if (t == 0)
                        sb.Append(words0[u]);
                    else if (t == 1)
                        sb.Append(words1[u]);
                    else
                        sb.Append(words2[t - 2] + words0[u]);
                }
                if (i != 0) sb.Append(words3[i - 1]);
            }
            return sb.ToString().TrimEnd();
        }
    }
}