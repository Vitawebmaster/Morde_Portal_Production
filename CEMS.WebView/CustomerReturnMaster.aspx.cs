using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.Model;
using CEMS.WebView.ExtensionMethod;
using System.Web.Services;
using CEMS.DataAccess;
using System.Data.SqlClient;
using DataAccess;
using CEMS.WebView.UserControls;
using System.Net.Mail;

using System.Net;
using iTextSharp.text.pdf;
using System.IO;
using iTextSharp.text;

namespace CEMS.WebView
{
    public partial class CustomerReturnMaster : System.Web.UI.Page
    {
        string strSearch = "";
        string PartNumber;
        CustomerReturnDTO customerReturnDTO = new CustomerReturnDTO();
        ICustomerReturnPresenter customerReturnPresenter = (new Resolver()).ResolverCustomerReturnPresenter();
        CustomerReturnDataAccess customerReturnDataAccess = new CustomerReturnDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                FillWareHouseDD();

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Customer Return";

                if (Request.QueryString["ReturnID"] != null && Request.QueryString["CommandType"] == "View")
                {
                    if (Convert.ToInt32(Request.QueryString["ReturnID"].ToString()) > 0)
                    {
                        int ReturnID = Convert.ToInt32(Request.QueryString["ReturnID"].ToString());
                        ViewCustomerReturData(ReturnID);

                    }
                }
            }
        }

        private void ViewCustomerReturData(int returnID)
        {
            lblbill_No.Visible = true;
            lblcustomerName.Visible = true;
            lblBillDate.Visible = true;
            lblSONumber.Visible = true;
            lblSODate.Visible = true;
            lblWareHouseName.Visible = true;
            ddlWareHouseName.Visible = true;
            btnsearch.Visible = false;
            DataSet ds = customerReturnDataAccess.ViewCustomerReturnData(returnID);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtBillNo.Text = ds.Tables[0].Rows[0]["BillID"].ToString();
                txtSODate.Text = ds.Tables[0].Rows[0]["WhenEntered"].ToString();
                txtCustomerName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
                txtSonum.Text = ds.Tables[0].Rows[0]["SONumber"].ToString();
                txtBillDate.Text = ds.Tables[0].Rows[0]["WhenCreated"].ToString();
                lblbillNo.Text= ds.Tables[0].Rows[0]["BillID"].ToString();
                try
                {
                    ddlWareHouseName.SelectedItem.Text = ds.Tables[0].Rows[0]["WHName"].ToString();
                }
                catch
                {

                }
                gvViewGrid.DataSource = ds.Tables[1];
                gvViewGrid.DataBind();

            }

        }

        private void GetBilldetails(string searchTearm)
        {
            customerReturnDTO.searchTearm = searchTearm;
            customerReturnDTO.DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString());
            DataSet ds = customerReturnPresenter.GetCustomerbillDetails(customerReturnDTO);
            if (Common.IsValidDataSet(ds))
            {
                gvBillDetails.DataSource = ds;
                gvBillDetails.DataBind();

            }
            else
            {
                gvBillDetails.DataSource = null;
                gvBillDetails.DataBind();
            }

        }


        private void FillWareHouseDD()
        {
            string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            DataSet ds = customerReturnPresenter.GetWareHouseName(DealerID);
            if (Common.IsValidDataSet(ds))
            {
                ddlWareHouseName.DataSource = ds;
                ddlWareHouseName.DataTextField = "WHName";
                ddlWareHouseName.DataValueField = "WHID";
                ddlWareHouseName.DataBind();
            }
            else
            {
                ddlWareHouseName.DataSource = null;
                ddlWareHouseName.DataBind();
            }
            ddlWareHouseName.Items.Insert(0, "Select");
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            bool result1;
            int count = 0;

            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            if (UID != "")
            {
                DataSet dsDN = customerReturnDataAccess.GetDealerName(UID);
                if (dsDN.Tables[0].Rows.Count > 0 && dsDN.Tables[0] != null)
                {
                    Session["DN"] = dsDN.Tables[0].Rows[0]["DealerName"].ToString();
                }
                else
                {
                    Session["DN"] = null;
                }
            }

            if (btnSubmit.Text == "Submit")
            {

                foreach (GridViewRow gv in gvBillDetails.Rows)
                {
                    TextBox txtReturnQty = (TextBox)gv.FindControl("txtReturnQty");
                    CheckBox chkGrid = (CheckBox)gv.FindControl("chboxGrid");
                    if (chkGrid.Checked == true && txtReturnQty.Text != "")
                    {
                        count++;
                    }


                }
                if (count == 0)
                {

                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Checkbox selected')", true);
                    uscMsgBox1.AddMessage("No checkbox selected!!!", uscMsgBox.enmMessageType.Attention);
                }
                else
                {
                    int DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
                    DataSet ds2 = new DataSet();
                    customerReturnDTO.BillID = Convert.ToInt32(txtBillNo.Text);
                    customerReturnDTO.CustomerReturnDate = txtCustDate.Text;
                    //   customerReturnDTO.SOID = Convert.ToInt32(txtSONumber.Text);
                    customerReturnDTO.WHID = Convert.ToInt32(ddlWareHouseName.SelectedValue);
                    customerReturnDTO.BillDate = txtBillDate.Text;
                    customerReturnDTO.DealerID = Convert.ToInt32(DealerID);
                    customerReturnDTO.CustomerID = Convert.ToInt32(Session["CustomerID"]);

                    ds2 = customerReturnPresenter.InsertCustomerReturnHDR(customerReturnDTO);

                    if (ds2.Tables[0].Rows.Count > 0)
                    {
                        customerReturnDTO.CustomerReturnID = Convert.ToInt32(ds2.Tables[0].Rows[0]["CustomerReturnID"].ToString());
                        customerReturnDTO.CustomerReturnNo = Convert.ToInt32(ds2.Tables[0].Rows[0]["CustomerReturnNo"].ToString());
                    }


                    foreach (GridViewRow gv in gvBillDetails.Rows)
                    {
                        CheckBox chkGrid = (CheckBox)gv.FindControl("chboxGrid");

                        if (((TextBox)gv.Cells[7].FindControl("txtReturnQty")).Text != "")
                        {

                            // CheckBox chkGrid = (CheckBox)gv.FindControl("chboxGrid");
                            Label lblBillId = (Label)gv.Cells[0].FindControl("lblBillId");
                            Label lblItemID = (Label)gv.Cells[1].FindControl("lblItemID");
                            Label lblDescription = (Label)gv.Cells[4].FindControl("lblDescription");
                            Label lblSoQuantity = (Label)gv.Cells[5].FindControl("lblQuantity");
                            Label lblDeliveredQty = (Label)gv.Cells[6].FindControl("lblDeliveredQty");
                            TextBox txtReturnQty = (TextBox)gv.Cells[7].FindControl("txtReturnQty");
                            TextBox txtDamagedQty = (TextBox)gv.Cells[8].FindControl("txtDamagedQty");
                            DropDownList ddlReasonCode = (DropDownList)gv.Cells[9].FindControl("ddlReasonCode");
                            Label lblUOMID = (Label)gv.Cells[10].FindControl("lblUOMID");

                            if (chkGrid.Checked == true && txtReturnQty.Text != "")
                            {

                                customerReturnDTO.BillID = Convert.ToInt32(lblBillId.Text);
                                customerReturnDTO.ItemID = Convert.ToInt32(lblItemID.Text);
                                customerReturnDTO.ReturnQty = Convert.ToDecimal(txtReturnQty.Text);
                                customerReturnDTO.SOQty = Convert.ToDecimal(lblSoQuantity.Text);
                                customerReturnDTO.DiliveredQty = Convert.ToDecimal(lblDeliveredQty.Text);
                                if (txtDamagedQty.Text != "")
                                {
                                    customerReturnDTO.DamagedQty = Convert.ToDecimal(txtDamagedQty.Text);
                                }
                                else
                                {
                                    customerReturnDTO.DamagedQty = 0;
                                }
                                if (ddlReasonCode.SelectedValue != "")
                                {
                                    customerReturnDTO.ReasonID = Convert.ToInt32(ddlReasonCode.SelectedValue);
                                }
                                else
                                {
                                    customerReturnDTO.ReasonID = 0;
                                }
                                customerReturnDTO.UOM = Convert.ToInt32(lblUOMID.Text);
                                ds2 = customerReturnPresenter.InsertCustomerReturnDTL(customerReturnDTO);


                                if (ds2.Tables[0].Rows.Count > 0)
                                {
                                    //customerReturnDTO.CustomerReturnNo = Convert.ToInt32(ds2.Tables[0].Rows[0]["CustomerReturnNo"].ToString());
                                }

                                if (btnSubmit.Text == "Submit")
                                {
                                    if (PartNumber != "")
                                    {
                                        customerReturnDTO.PartNumber = Convert.ToInt32(lblItemID.Text);
                                        customerReturnDTO.ReturnQty = Convert.ToDecimal(txtReturnQty.Text);
                                        //customerReturnDTO.DamagedQty = Convert.ToInt32(txtDamagedQty.Text);
                                        customerReturnDTO.Description = lblDescription.Text;
                                        customerReturnDTO.UOM = Convert.ToInt32(lblUOMID.Text);

                                        result1 = customerReturnPresenter.UpdateStockItem(customerReturnDTO);

                                        DataSet result2 = customerReturnPresenter.GETMAP(customerReturnDTO);

                                        //ReceiptQty, UOM, PartNumber, Description, WHID
                                        gvBillDetails.DataSource = null;
                                        gvBillDetails.DataBind();
                                        DownLoadPDF(customerReturnDTO.CustomerReturnID);
                                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Receive Successfully!!! " + customerReturnDTO.CustomerReturnNo + "')", true);
                                        uscMsgBox1.AddMessage("Receive Successfully!!! " + customerReturnDTO.CustomerReturnNo + "", uscMsgBox.enmMessageType.Success);
                                    }

                                }
                            }

                        }
                    }
                }

                txtBillNo.Text = "";
                lblbill_No.Visible = false;
                lblcustomerName.Visible = false;
                lblBillDate.Visible = false;
                lblSONumber.Visible = false;
                lblSODate.Visible = false;
                lblWareHouseName.Visible = false;
                ddlWareHouseName.Visible = false;
                txtCustomerName.Visible = false;
                txtSonum.Visible = false;
                txtBillDate.Visible = false;
                lblbillNo.Visible = false;
                txtSODate.Visible = false;
            }
        }

        private void DownLoadPDF(int CustomerReturnID)
        {
            DateTime PDFGenerateDate = DateTime.Now;
            DateTime Dt = DateTime.Parse(PDFGenerateDate.ToString());
            string PDFGeneratedDate = Dt.ToString("dd MMM yyyy hh-mm-ss tt");
            string urlPath = Common.GetBaseURL() + "/CustomerReturnPDF.aspx?CustomerReturnID=" + CustomerReturnID;
            Document itextDoc = new Document(PageSize.A4, 60, 20, 20, 60);
            string FileName = "Customer Return " + CustomerReturnID + " " + PDFGeneratedDate + ".pdf";
            //PdfWriter pdfDoc = PdfWriter.GetInstance(itextDoc, Response.OutputStream);
            PdfWriter pdfDoc = PdfWriter.GetInstance(itextDoc, new FileStream(Server.MapPath("PDF\\Customer Return") + "\\" + FileName, FileMode.Create));
            pdfDoc.PageEvent = new PDFFooter();
            System.Net.WebClient webClient = new System.Net.WebClient();
            Stream responseData = webClient.OpenRead(urlPath);
            StreamReader inputstream = new StreamReader(responseData);
            StringWriter sw = new StringWriter();
            HtmlTextWriter writer = new HtmlTextWriter(sw);
            writer.Write(inputstream.ReadToEnd());
            StringReader sr = new StringReader(sw.ToString());
            List<IElement> elements = iTextSharp.text.html.simpleparser.HTMLWorker.ParseToList(sr, null);
            itextDoc.Open();
            foreach (IElement el in elements)
            {
                itextDoc.Add(el);
            }


            itextDoc.Close();
            //Response.AddHeader("content-disposition", "attachment;filename=" + FileName + "");
            //Response.End();
            responseData.Close();


            SmtpClient smtp = new SmtpClient();
            MailMessage message = new MailMessage();
            //if (CustomerReturnID.ToString() != "")
            //{
            //    //message.Attachments.Add(new Attachment(@"C:\Users\abc\Downloads\Invoice 24 Aug 2016 06-13-26 PM.pdf"));
            //    message.Attachments.Add(new Attachment(Server.MapPath("PDF\\Customer Return") + "\\" + FileName));
            //    smtp.Credentials = new NetworkCredential("cds@morde.in", "Mfpl@1234");
            //    smtp.Port = 25;
            //    smtp.Host = "smtpauth.morde.in";
            //    smtp.EnableSsl = false;
            //    message.IsBodyHtml = true;
            //    message.From = new MailAddress("cds@morde.in");
            //    //message.To.Add("archanavaidya27@gmail.com");
            //    //message.To.Add("pareshpanchal412@gmail.com,atul.p@copiacs.com,mangesh@copia,mangesh@copiacs.com");
            //    message.To.Add("pareshpanchal412@gmail.com");
            //    message.Subject = "Your Document No # " + FileName + " from Morde Foods Pvt. Ltd.";
            //    //message.Body = "<div style=\"font: 15px Calibri, arial;\">";
            //    message.Body = "<table width=100%>";
            //    message.Body += "<tr><td><p>Dear Customer,</p></td></tr>";
            //    message.Body += "<tr><td>Thank you for your business with us.</td></tr>";
            //    message.Body += "<tr><td>Please find attached document for your business with " + Session["DN"].ToString() + ".</td></tr>";
            //    message.Body += "<tr><td><p></p></td></tr>";
            //    message.Body += "<tr><td>Document Name: Customer Return.</td></tr>";
            //    message.Body += "<tr><td><p>Document Number: <b>" + CustomerReturnID + "</b>.<p/></td></tr>";
            //    message.Body += "<tr><td><b>Note: </b> This is electronically generated email and is not monitored. Please do not reply to this email.</td></tr>";
            //    message.Body += "<tr><td>For any further business or enquiries about the transaction, please contact your dealer.</td></tr>";
            //    message.Body += "</table></div>";
            //    smtp.Send(message);
            //}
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

        protected void gvGoodReceipt_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                try
                {
                    DropDownList ddl = (DropDownList)e.Row.FindControl("ddlReasonCode");
                    DataSet ds1 = customerReturnPresenter.GetReasonName();
                    if (ds1.Tables[0].Rows.Count > 0)
                    {
                        ddl.DataSource = ds1.Tables[0];
                        ddl.DataValueField = "ReasonID";
                        ddl.DataTextField = "ReasonName";
                        ddl.DataBind();
                        ddl.Items.Insert(0, "");

                    }


                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
        }



        protected void txtCustDate_Load(object sender, EventArgs e)
        {
            txtCustDate.Text = DateTime.Now.ToString("dd MMM yyyy");
        }

        protected void txtDamagedQty_TextChanged(object sender, EventArgs e)
        {
            foreach (GridViewRow gv in gvBillDetails.Rows)
            {
                CheckBox chkGrid = (CheckBox)gv.FindControl("chboxGrid");

                if (chkGrid.Checked == true)
                {
                    TextBox txtReturnQty = (TextBox)gv.Cells[7].FindControl("txtReturnQty");
                    TextBox txtDamagedQty = (TextBox)gv.Cells[8].FindControl("txtDamagedQty");
                    if (Convert.ToDecimal(txtDamagedQty.Text) > Convert.ToDecimal(txtReturnQty.Text))
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Damaged Qty cannot be greater than Returned Qty!!!')", true);
                        uscMsgBox1.AddMessage("Damaged Qty cannot be greater than Returned Qty!!!", uscMsgBox.enmMessageType.Attention);
                    }
                }


            }
        }

        protected void btnsearch_Click(object sender, EventArgs e)
        {
            lblbill_No.Visible = true;
            lblcustomerName.Visible = true;
            lblBillDate.Visible = true;
            lblSONumber.Visible = true;
            lblSODate.Visible = true;
            lblWareHouseName.Visible = true;
            ddlWareHouseName.Visible = true;
            int DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
            DataSet ds = new DataSet();
            string sp_name = "Proc_MFPL_CustomerReturnDetails";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@BillID", txtBillNo.Text);
            param[1] = new SqlParameter("@DealerID", DealerID);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    // txtSONumber.Text = ds.Tables[0].Rows[0]["SalesOrderID"].ToString();
                    txtSODate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["WhenEntered"].ToString()).ToString("dd MMM yyyy");
                    //   ddlStatus.Text = ds.Tables[0].Rows[0]["StatusName"].ToString();
                    // txtCustContact.Text = ds.Tables[0].Rows[0]["MobileNo"].ToString();
                    txtCustomerName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
                    //   txtAddress.Text = ds.Tables[0].Rows[0]["Address1"].ToString();
                    //    txtCustState.Text = ds.Tables[0].Rows[0]["State"].ToString();
                    //    txtCustDistrict.Text = ds.Tables[0].Rows[0]["DistrictName"].ToString();
                    //    txtCustPincode.Text = ds.Tables[0].Rows[0]["PinCode"].ToString();
                    txtSonum.Text = ds.Tables[0].Rows[0]["SalesOrderID"].ToString();
                    txtBillDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["WhenCreated"].ToString()).ToString("dd MMM yyyy");
                    try
                    {
                        ddlWareHouseName.SelectedValue = ds.Tables[0].Rows[0]["WarehouseId"].ToString();
                    }
                    catch
                    {

                    }
                    Session["CustomerID"] = ds.Tables[0].Rows[0]["CustomerID"].ToString();
                    // gvGoodReceipt.DataBind();

                }
            }

            catch
            {
                throw;
            }
            strSearch = txtBillNo.Text;
            GetBilldetails(strSearch);
            lblbillNo.Text = txtBillNo.Text;
        }

        protected void txtReturnQty_TextChanged(object sender, EventArgs e)
        {
            TextBox ctrl = (TextBox)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            Label lblDeliveredQty = (Label)grdvw.FindControl("lblDeliveredQty");//txtbillQty
            TextBox txtReturnQty = (TextBox)grdvw.FindControl("txtReturnQty");
            if ((Convert.ToDecimal(lblDeliveredQty.Text) < Convert.ToDecimal(txtReturnQty.Text)) )
            {
                txtReturnQty.Text = "";
                uscMsgBox1.AddMessage("Return Quantity Could Not Be greater Than Delivered Qty", uscMsgBox.enmMessageType.Attention);
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Billed Quantity Could Not Be greater Than SO Qty')", true);              
            }
        }
    }
}