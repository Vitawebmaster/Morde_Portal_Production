using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CEMS.DTO;
using System.IO;
using System.Text;
using System.Data.SqlClient;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System.Configuration;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using CEMS.DataAccess;

namespace CEMS.WebView
{
    public partial class BillDoc : System.Web.UI.Page
    {
        decimal ntd = 0;
        //server side page load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    var id = Request.QueryString["id"].ToString();
                    GenerateHeader(FindInvoiceDetails(id));
                }                
            }
        }


        public DataSet FindInvoiceDetails(string id)
        {
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@BillId", id);
            DataSet ds = DBConnection.ExecuteDataSetSPDB("CEMS_FillPDFDetails", parameter);
            return ds;
            //    words(ds.Tables[0].Rows[0]["NetAmount"]);
            //ntd= Convert.ToDecimal(ds.Tables[0].Rows[0]["NetInvoiceAmount"].ToString());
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

        private void GenerateHeader(DataSet ds)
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
    <p>" + ds.Tables[0].Rows[0]["DealerAddress"] + @"</p>
    <table border='1'  style='border-collapse:collapse; text-align:center;width:100%'>
              <tr>
                  <td> GSTIN No. :" + ds.Tables[0].Rows[0]["dmGSTIN"] + @"</td>         
                  <td> PAN No. : " + ds.Tables[0].Rows[0]["dmPermanentAccntNo"] + @" </td>
                  <td> FSSAI License No.: " + ds.Tables[0].Rows[0]["dmFSSAILicense"] + @" </td>               
                  <td  rowspan = '2' >TAX INVOICE <br/> [As per Section 31 of the CGST Law]</td>                  
              </tr>
              <tr>
                  <td> E - mail ID: " + ds.Tables[0].Rows[0]["Email"] + @"</td>
                  <td colspan=2></td>                               
              </tr>                              
              <tr>
                  <td  colspan = '3'> PLACE OF SUPPLY :" + ds.Tables[0].Rows[0]["DealerState"] + @"[State Code: " + ds.Tables[0].Rows[0]["DealerStateCode"] + @"] </td> 
                  <td  colspan = '2'> Original for Recipient / Duplicate for Transporter / Triplicate for Supplier </td>                                         
              </tr>                                        
              <tr>                                         
                  <td  style = 'text-align:left' rowspan = '5'>
                        Bill To Party:<br/>
                        " + ds.Tables[0].Rows[0]["CustomerName"] + @" <br/>
                        " + ds.Tables[0].Rows[0]["Address1"] + @",<br/>                                                        
                        GSTIN No. :" + ds.Tables[0].Rows[0]["cmGSTIN"] + @"<br/>
                        State :" + ds.Tables[0].Rows[0]["cmState"] + @" [State Code:" + ds.Tables[0].Rows[0]["cmStateCode"] + @"]
                  </td>
                  <td  style = 'text-align:left' rowspan = '5'>
                        Ship To Party <br/>
                        " + ds.Tables[0].Rows[0]["ShipToName"] + @" <br/>
                        " + ds.Tables[0].Rows[0]["ShipToAddress"] + @",<br/>
                        GSTIN No. :" + ds.Tables[0].Rows[0]["shipGSTIN"] + @"<br/>
                        State :" + ds.Tables[0].Rows[0]["ShipToState"] + @"[State Code: " + ds.Tables[0].Rows[0]["ShipToStateCode"] + @"]
                  </td>                  
                  <td  style = 'text-align:left'>Invoice No.:" + ds.Tables[0].Rows[0]["BillNumber"].ToString() + @"</td>
                  <td  style = 'text-align:left'>Dated : " + ds.Tables[0].Rows[0]["BillDate"] + @"</td>
               </tr>
               <tr>                   
                   <td  style = 'text-align:left'>Buyer's Order No.: " + ds.Tables[0].Rows[0]["RefPOID"] + @"</td>
                   <td  style = 'text-align:left'> Dated : " + ds.Tables[0].Rows[0]["PODate"] + @"</td>
               </tr>
               <tr>
                   <td rowspan='2'  style = 'text-align:left'> Vehicle Registration No.<br/></td>
                   <td  style = 'text-align:left'>Delivery Document No.:</td>
              </tr>
              <tr>                  
                   <td  style = 'text-align:left'>Dated :</td>                  
              </tr>              
              <tr>
                   <td  style = 'text-align:left'>HSN Classification :</td>
                   <td  style = 'text-align:left'></td>
              </tr>
    </table>
    <table border = '1' width = '100%' style = 'border-collapse:collapse; text-align:center'>                           
              <tr>
                   <td>Sr No</td>
                   <td>Description of Goods</td>
                   <td>Product Code</td>
                   <td>HSN</td>
                   <td>Quantity KG</td>
                   <td>MRP Per KG</td>
                   <td>Price of Goods Per Kg</td>
                   <td>Total Price of Goods</td>
                   <td>Discount % and Rs Per Kg</td>                   
                   <td>Taxable Value</td>
                   <td  colspan = '2'>S G S T</td>
                   <td  colspan = '2'>C G S T</td>
                   <td  colspan = '2'>I G S T</td>
               </tr>
               <tr>           
                   <td></td>
                   <td></td>
                   <td></td>
                   <td></td>
                   <td></td>
                   <td>Rs</td>
                   <td>Rs</td>
                   <td>Amount Rs</td>
                   <td></td>                   
                   <td>Amount Rs</td>
                   <td>%</td>
                   <td>Amount Rs</td>
                   <td>%</td>
                   <td>Amount Rs</td>
                   <td>%</td>
                   <td>Amount Rs</td>
                </tr>");

            DataTable dt = ds.Tables[1];
            decimal TTaxAmount = 0, TSGSTQtyVal = 0, TCGSTQtyVal = 0, TIGSTQtyVal = 0;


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
                TTaxAmount = TTaxAmount != 0 ? TTaxAmount + Convert.ToDecimal(dr["TaxAmount"]) : Convert.ToDecimal(dr["TaxAmount"]);
                TSGSTQtyVal = TSGSTQtyVal != 0 ? TSGSTQtyVal + Convert.ToDecimal(dr["SGSTQtyValue"]) : Convert.ToDecimal(dr["SGSTQtyValue"]);
                TCGSTQtyVal = TCGSTQtyVal != 0 ? TCGSTQtyVal + Convert.ToDecimal(dr["CGSTQtyValue"]) : Convert.ToDecimal(dr["CGSTQtyValue"]);
                TIGSTQtyVal = TIGSTQtyVal != 0 ? TIGSTQtyVal + Convert.ToDecimal(dr["IGSTQtyValue"]) : Convert.ToDecimal(dr["IGSTQtyValue"]);

                // < tr  style = 'border: none;' >
                html.Append(@" 
                <tr>                                                            
                        <td>" + dr["Index"].ToString() + @"</td>                                         
                        <td>" + dr["Description"].ToString() + @"</td>
                        <td>" + dr["ProductCode"].ToString() + @"</td>                                         
                        <td>" + dr["HSN"].ToString() + @"</td>                                         
                        <td>" + dr["Qty(kg)"].ToString() + @"</td>                                         
                        <td>
                        " + decimal.Round(Convert.ToDecimal(dr["MRP"].ToString()), 2).ToString("#,##0.##") + @"
                        </td>                                         
                        <td>
                        " + decimal.Round(Convert.ToDecimal(dr["BasicPrice"].ToString()), 2).ToString("#,##0.##") + @"
                        </td>                                         
                        <td>
                        " + decimal.Round(Convert.ToDecimal(dr["Price"].ToString()), 2).ToString("#,##0.##") + @"
                        </td>                                         
                        <td>" + dr["Discount"].ToString() + @"% </td>                        
                        <td>" + dr["TaxAmount"].ToString() + @"</td>
                        <td>" + dr["SGST"].ToString() + @"</td>                                         
                        <td>" + dr["SGSTQtyValue"].ToString() + @"</td> 
                        <td>" + dr["CGST"].ToString() + @"</td>                                         
                        <td>" + dr["CGSTQtyValue"].ToString() + @"</td>                                         
                        <td>" + dr["IGST"].ToString() + @"</td>                                         
                        <td>" + dr["IGSTQtyValue"].ToString() + @"</td>                                         
                    </tr>");
            }

            string ta = decimal.Round(Convert.ToDecimal(caltotalamount.ToString()), 0).ToString("#,##0.##");
            Decimal tia = caltotalamount + Convert.ToDecimal(ds.Tables[0].Rows[0]["TotalTax"]);
            string tia1 = decimal.Round(Convert.ToDecimal(tia.ToString()), 0).ToString("#,##0.##");
            string numbers = words(Convert.ToDecimal(tia1.ToString()));

            html.Append(@"<tr>"+

                                                 //    <td></td>

                                    //    <td>
                                    //        Rounded Off
                                    //    </td>

                                    //    <td></td>

                                    //    <td></td>

                                    //    <td></td>

                                    //    <td></td>

                                    //    <td></td>

                                    //    <td></td>

                                    //    <td></td>

                                    //    <td></td>


                                    //    <td></td>



                                    //    <td></td>


                                    //    <td></td>

                                    //    <td> -0.18 </td>


                                    //    <td></td>

                                    //    <td> -0.18 </td>

                                    //    <td></td>

                                    //    <td>
                                    //        -0.45
                                    //    </td>

                                    //</tr>
                                    //< tr  style = 'border: none;' >

                  "" + @"<td></td>                                         
                        <td> Sub Total </td>
                        <td></td>                                           
                        <td></td>                                                       
                        <td> " + sumqty + @"</td>                                         
                        <td></td>                                         
                        <td></td>                                         
                        <td> " + caltotalamount + @"</td>                                         
                        <td></td>                           
                        <td>" + TTaxAmount + @"</td> 
                        <td></td>                                         
                        <td>" + TSGSTQtyVal + @"</td> 
                        <td></td>
                        <td>" + TCGSTQtyVal + @"</td>
                        <td></td>
                        <td>" + TIGSTQtyVal + @"</td>                                         
                    </tr> 
                    <tr>                                         
                        <td></td>                                         
                        <td>TOTAL INVOICE AMOUNT</td>                                         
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
                        <td><b>" + tia1+ @"</b></td>
                    </tr>
                    <tr>
                        <td  border = '1'  colspan = '15' style = 'text-align:left'> Total Invoice Value(in words) : INR " + numbers + @" Only </td>                                         
                        <td  rowspan = '4' colspan='2'>For " + ds.Tables[0].Rows[0]["DealerName"].ToString() + @"</td>                                         
                    </tr>
                    <tr>
                        <td  colspan = '15' style = 'text-align:left'> GST Declaration </td> 
                    </tr>
                    <tr>
                        <td  colspan = '15' style = 'text-align:left'> FSSAI Declaration : I / We hereby certify that food / foods mentioned in this invoice is/ are warranted to be of the nature and quality which it / these purports / purport to be.</td>
                </tr>  
                    <tr>
                        <td  colspan = '15' style = 'text-align:left'> (SUBJECT TO MUMBAI JURISDICTION)</td>
                    </tr>
                </table><br/><br/>");
                html.Append("</div>");

            lblMsg.Text = html.ToString();
        }


        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Verifies that the control is rendered */
        }
    }
}