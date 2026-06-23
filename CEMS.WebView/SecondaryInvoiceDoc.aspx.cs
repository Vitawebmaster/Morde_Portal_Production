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
    public partial class SecondaryInvoiceDoc : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["SoNumber"] != null)
                {
                    var id = Request.QueryString["SoNumber"].ToString();
                    GenerateHeader(FindInvoiceDetails(id));

                }
            }
        }

        public DataSet FindInvoiceDetails(string id)
        {
            SqlParameter[] parameter = new SqlParameter[1];
            //parameter[0] = new SqlParameter("@SoNumber", SoNumber);
            //DataSet ds = DBConnection.ExecuteDataSetSPDB("pro_cems_PDFDetails_SecondaryInvoice", parameter);
            parameter[0] = new SqlParameter("@BillId", id);
            DataSet ds = DBConnection.ExecuteDataSetSPDB("CEMS_FillPDFDetails", parameter);
            return ds;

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
            //  string numbers = words(Convert.ToDecimal(ds.Tables[0].Rows[0]["TotalInvoiceAmount"].ToString()));

            html.Append("<div>");

            //main header
            html.Append("<div style='text-align:center;'>");
            if (ds.Tables[0].Rows[0]["CashSale"].ToString() == "True" || ds.Tables[0].Rows[0]["CashSale"].ToString() == "true")
            {
                html.Append("<h2>CASH SALE</h2> <br/>");
            }
            else
            {
                html.Append("<h2> TAX INVOICE</h2> <br/>");
            }
            html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
            html.Append("<tr>");
            html.Append("<td style='width:30em'></td>");
            html.Append("<td style='width:30em' align='center'> </td>");
            html.Append("<td style='width:20em' colspan='2' align='right'; style='font-size:12px'>Delivery Cum Challan</td>");

            html.Append("</tr>");
            html.Append("</table>");
            //   html.Append("<b>"+ds.Tables[0].Rows[0]["DealerName"].ToString()+"</b><br/>" +ds.Tables[0].Rows[0]["DealerAddress"]+"<br/>");
            html.Append("<b>" + ds.Tables[0].Rows[0]["DealerName"].ToString() + "</b><br/>");
            html.Append("</div>");



            html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
            html.Append("<tr>");
            html.Append("<td style='width:20em'></td>");
            html.Append("<td style='width:60em' align='center'; style='font-size:8px'>" + ds.Tables[0].Rows[0]["DealerAddress"] + "<br/></td>");
            html.Append("<td style='width:20em'></td>");

            html.Append("</tr>");
            html.Append("<tr>");
            html.Append("<td colspan='3' align='center'; style='font-size:7px'>TIN No:" + ds.Tables[0].Rows[0]["TinNumber"] + " Excise RegNo:" + ds.Tables[0].Rows[0]["dmExciseNo"] + " CST No:" + ds.Tables[0].Rows[0]["dmCSTNumber"] + " VAT No:" + ds.Tables[0].Rows[0]["dmVATNumberORLST"] + " PAN No:" + ds.Tables[0].Rows[0]["dmPermanentAccntNo"] + "<br/> Email:" + ds.Tables[0].Rows[0]["Email"] + "</td>");
            html.Append("<tr>");
            html.Append("</table>");

            html.Append("<div>");
            html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
            html.Append("<tr><td style='width:16em' colspan='2' style='font-size:9px'><b>Invoice No:</b>" + ds.Tables[0].Rows[0]["BillNumber"] + "<br/><b>PO Number:</b>" + ds.Tables[0].Rows[0]["RefPOID"] + "<br/><br/></td>");
            html.Append("<td style=' width:16em' colspan='2'></td>");
            html.Append("<td style=' width:16em' colspan='2' style='font-size:9px'><b>Invoice Date:</b>" + ds.Tables[0].Rows[0]["BillDate"] + "<br/><b>PO Date:</b>" + ds.Tables[0].Rows[0]["PODate"] + "<br/><br/></td></tr>");

            // html.Append("<tr><td style=' width:16em' colspan='2'><b>Bill To: </b><br/>" + ds.Tables[0].Rows[0]["CustomerName"] + "<br/>" + ds.Tables[0].Rows[0]["Address1"] + "<br /><br/></td>");
            if (ds.Tables[0].Rows[0]["CashSale"].ToString() == "False" || ds.Tables[0].Rows[0]["CashSale"].ToString() == "false")
            {
                html.Append("<tr><td style=' width:16em' colspan='2' style='font-size:9px'><b>Bill To: </b></td>");
                html.Append("<td style='width:16em' colspan='2' style='font-size:9px'><b>Ship To: </b></td>");
                html.Append("<td style='width:16em' colspan='2' style='font-size:9px'><b>Bill To Tax Details</b></td></tr> ");
                html.Append("<tr><td valign='top' style='width:16em' colspan='2' style='font-size:9px'>" + ds.Tables[0].Rows[0]["CustomerName"] + "<br/>" + ds.Tables[0].Rows[0]["Address1"] + "</td>");
                html.Append("<td valign='top' style='width:16em' colspan='2' style='font-size:9px'>" + ds.Tables[0].Rows[0]["ShipToName"] + "<br/>" + ds.Tables[0].Rows[0]["ShipToAddress"] + "</td>");
                html.Append("<td style='width:16em' colspan ='2' style='font-size:7px'>TIN No: " + ds.Tables[0].Rows[0]["TIN"] + "<br/> Excise RegNo: " + ds.Tables[0].Rows[0]["ExciseRegNo"] + " <br/> CST No: " + ds.Tables[0].Rows[0]["CSTNumber"] + "<br/> PAN No: " + ds.Tables[0].Rows[0]["PermanentAccNo"] + " <br/> VAT No: " + ds.Tables[0].Rows[0]["VATNumberorLST"] + "</td></tr>");

                html.Append("<tr><td style='width:16em' colspan='2' style='font-size:9px'><b>Currency: </b> INR <br/><b>Payment Terms(days):</b>" + ds.Tables[0].Rows[0]["PaymentTermId"] + "</td>");
                html.Append("<tr><td style='width:16em' colspan='2'></td>");
                html.Append("<tr><td valign='top' style='width:16em' colspan='2' style='font-size:9px'><b>Sales Person:</b> " + ds.Tables[0].Rows[0]["Name"] + "<br/></td></tr> ");

                html.Append("</table>");
                html.Append("</div>");
            }
            else
            {
                html.Append("<tr><td style='width:16em' colspan='2' style='font-size:9px'><b>Currency: </b> INR <br/><b>Payment Terms(days):</b>" + ds.Tables[0].Rows[0]["PaymentTermId"] + "</td>");
                html.Append("<tr><td style='width:16em' colspan='2'></td>");
                html.Append("<tr><td valign='top' style='width:16em' colspan='2' style='font-size:9px'><b>Sales Person:</b> " + ds.Tables[0].Rows[0]["Name"] + "<br/></td></tr> ");

                html.Append("</table>");
                html.Append("</div>");
            }
            html.Append("<br />");

            //addres
            html.Append("<div>");



            //SqlParameter[] parameter = new SqlParameter[1];
            //parameter[0] = new SqlParameter("@BillId",id);
            //DataSet ds1 = DBConnection.ExecuteDataSetSPDB("CEMS_PDFItemDetailsGrid1", parameter);
            DataTable dt = ds.Tables[1];



            html.Append("<table border='0.1' style=' width:100%'>");
            html.Append("<tbody>");
            //   html.Append("<tr style='border-bottom: 1px solid black'> ");
            if (ds.Tables[0].Rows[0]["PrintDiscount"].ToString() == "False")
            {
                html.Append("<tr> ");
                html.Append("<th style='font-size:8px' width='5%' align='center'><b>Sr.</b></th>");
                html.Append("<th style='font-size:8px' width='25%' align='center'><b>Description</b></th>");
                //html.Append("<th><b>Description</b></th>");
                html.Append("<th style='font-size:8px' align='center'><b>Qty.</b></th>");
                html.Append("<th style='font-size:8px' align='center'><b>MRP</b></th>");
                // html.Append("<th style='font-size:8px' align='center'><b>Price</b></th>");
                //  html.Append("<th style='font-size:8px' align='center'><b>Discount</b></th>");
                html.Append("<th style='font-size:8px' align='center'><b>Net Price</b></th>");
                html.Append("<th style='font-size:8px' align='center'><b> Amount</b></th>");
                html.Append("</tr>");
            }
            else
            {
                html.Append("<tr> ");
                html.Append("<th style='font-size:8px' width='5%' align='center'><b>Sr.</b></th>");
                html.Append("<th style='font-size:8px' width='25%' align='center'><b>Description</b></th>");
                //html.Append("<th><b>Description</b></th>");
                html.Append("<th style='font-size:8px' align='center'><b>Qty.</b></th>");
                html.Append("<th style='font-size:8px' align='center'><b>MRP</b></th>");
                html.Append("<th style='font-size:8px' align='center'><b>Price</b></th>");
                html.Append("<th style='font-size:8px' align='center'><b>Discount</b></th>");
                html.Append("<th style='font-size:8px' align='center'><b>Net Price</b></th>");
                html.Append("<th style='font-size:8px' align='center'><b> Amount</b></th>");
                html.Append("</tr>");
            }
            html.Append("</tbody>");

            foreach (DataRow dr in dt.Rows)
            {
                if (ds.Tables[1].Rows[0]["Discount"].ToString() == ds.Tables[1].Rows[0]["BasicPrice"].ToString())
                {
                    html.Append("<tr>");
                    html.Append("<td style='font-size:7px' width='5%' align='right'>" + dr["Index"].ToString() + "</td>");
                    html.Append("<td width='25%' style='font-size:7px'>" + dr["Description"].ToString() + "</td>");
                    html.Append("<td style='font-size:7px' align='right'>" + dr["Qty(kg)"].ToString() + "</td>");
                    html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["MRP"].ToString()), 2).ToString("#,##0.##") + "</td>");
                    html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["BasicPrice"].ToString()), 2).ToString("#,##0.##") + "</td>");
                    html.Append("<td style='font-size:7px' align='right'>" + "" + "</td>");
                    html.Append("<td style='font-size:7px' align='right'>" + "" + "</td>");
                    html.Append("<td style='font-size:7px' align='right'>" + "" + "</td>");

                    html.Append("</tr>");
                }
                else
                {
                    if (ds.Tables[0].Rows[0]["PrintDiscount"].ToString() == "True")
                    {
                        html.Append("<tr>");
                        html.Append("<td style='font-size:7px' width='5%' align='right'>" + dr["Index"].ToString() + "</td>");
                        html.Append("<td width='25%' style='font-size:7px'>" + dr["Description"].ToString() + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + dr["Qty(kg)"].ToString() + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["MRP"].ToString()), 2).ToString("#,##0.##") + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["BasicPrice"].ToString()), 2).ToString("#,##0.##") + "</td>");
                        if (ds.Tables[0].Rows[0]["DiscTypeForPrint"].ToString() == "1")
                        {
                            html.Append("<td style='font-size:7px' align='right'>" + dr["Discount"].ToString() + "</td>");
                        }
                        else if (ds.Tables[0].Rows[0]["DiscTypeForPrint"].ToString() == "2")
                        {
                            decimal disc;
                            decimal discountvalue = Convert.ToDecimal(dr["Discount"]);
                            decimal basicprice = Convert.ToDecimal(dr["BasicPrice"]);
                            disc = (discountvalue / basicprice * 100);
                            string disc1 = decimal.Round(Convert.ToDecimal(disc.ToString()), 2).ToString("#,##0.##");
                            html.Append("<td style='font-size:7px' align='right'>" + disc1 + "</td>");
                        }
                        html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["Price"].ToString()), 2).ToString("#,##0.##") + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["NetAmount"].ToString()), 2).ToString("#,##0.##") + "</td>");

                        html.Append("</tr>");
                    }
                    else if (ds.Tables[0].Rows[0]["PrintDiscount"].ToString() == "False")
                    {
                        html.Append("<tr>");
                        html.Append("<td style='font-size:7px' width='5%' align='right'>" + dr["Index"].ToString() + "</td>");
                        html.Append("<td width='25%' style='font-size:7px'>" + dr["Description"].ToString() + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + dr["Qty(kg)"].ToString() + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["MRP"].ToString()), 2).ToString("#,##0.##") + "</td>");
                        //     html.Append("<td style='font-size:7px' align='right'>" + " " + "</td>");
                        //     html.Append("<td style='font-size:7px' align='right'>" + " "+ "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["Price"].ToString()), 2).ToString("#,##0.##") + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["NetAmount"].ToString()), 2).ToString("#,##0.##") + "</td>");
                        html.Append("</tr>");
                    }
                    else
                    {
                        html.Append("<tr>");
                        html.Append("<td style='font-size:7px' width='5%' align='right'>" + dr["Index"].ToString() + "</td>");
                        html.Append("<td width='25%' style='font-size:7px'>" + dr["Description"].ToString() + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + dr["Qty(kg)"].ToString() + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["MRP"].ToString()), 2).ToString("#,##0.##") + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["BasicPrice"].ToString()), 2).ToString("#,##0.##") + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + dr["Discount"].ToString() + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["Price"].ToString()), 2).ToString("#,##0.##") + "</td>");
                        html.Append("<td style='font-size:7px' align='right'>" + decimal.Round(Convert.ToDecimal(dr["NetAmount"].ToString()), 2).ToString("#,##0.##") + "</td>");
                        html.Append("</tr>");
                    }
                }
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

            }

            html.Append("</table>");
            html.Append("</div>");
            html.Append("<br/>");

            html.Append("<table border='0' style='width:100%' cellspacing = '7' cellpadding = '0'>");

            html.Append("<tr><td style='width:16em' style='font-size:9px'><b>Total Quantity (kg): </b> </td>");
            html.Append("<td style='width:16em' style='font-size:9px'>" + sumqty + "</td>");
            html.Append("<td style='width:16em'></td>");
            html.Append("<td style='width:16em'></td>");
            html.Append("<td valign='top' style='width:16em' style='font-size:9px'><b>Total Amount:</b> </td>");
            // string PPP = decimal.Round(Convert.ToDecimal(ds.Tables[0].Rows[0]["NetAmount"].ToString()), 0).ToString("#,##0.##");
            //   html.Append("<td valign='top' style='width:16em' style='font-size:9px' align='right'>" + PPP + "</td></tr>");
            string ta = decimal.Round(Convert.ToDecimal(caltotalamount.ToString()), 0).ToString("#,##0.##");
            html.Append("<td valign='top' style='width:16em' style='font-size:9px' align='right'>" + ta + "</td></tr>");
            html.Append("<tr><td style='width:16em' style='font-size:9px'><b>Tax Type:</b> </td>");
            Decimal tia = caltotalamount + Convert.ToDecimal(ds.Tables[0].Rows[0]["TotalTax"]);
            string tia1 = decimal.Round(Convert.ToDecimal(tia.ToString()), 0).ToString("#,##0.##");
            string numbers = words(Convert.ToDecimal(tia1.ToString()));
            html.Append("<td style='width:16em' style='font-size:9px' colspan='3'>" + ds.Tables[0].Rows[0]["TaxType"] + " </td>");
            //html.Append("<td style='width:16em' style='font-size:9px'>Tax %</td>");
            //html.Append("<td style='width:16em' style='font-size:9px'>" + ds.Tables[0].Rows[0]["TaxValue"] + "</td>");
            html.Append("<td valign='top' style='width:16em' style='font-size:9px'><b>Taxes:</b> </td>");
            string tx = Decimal.Round(Convert.ToDecimal(ds.Tables[0].Rows[0]["TotalTax"].ToString()), 0).ToString("#,##0.##");
            html.Append("<td valign='top' style='width:16em' style='font-size:9px' align='right'>" + tx + "</td></tr>");

            html.Append("<tr><td style='width:16em' style='font-size:9px'><b>Rs.In words: </b> </td>");
            html.Append("<td style='width:16em' style='font-size:9px' colspan='3'>" + numbers + "</td>");
            //html.Append("<td style='width:16em'></td>");
            html.Append("<td valign='top' style='width:16em' style='font-size:9px'><b>Tax %:</b> </td>");
            //  string tia = Decimal.Round(Convert.ToDecimal(ds.Tables[0].Rows[0]["TotalInvoiceAmount"].ToString()), 0).ToString("#,##0.##");
            // html.Append("<td valign='top' style='width:16em' style='font-size:9px' align='right'>" + tia + "</td></tr>");

            // Decimal tia=caltotalamount+ Convert.ToInt32(ds.Tables[0].Rows[0]["TotalTax"]);
            // string tia1 = decimal.Round(Convert.ToDecimal(tia.ToString()), 0).ToString("#,##0.##");
            //string tia2= words(Convert.ToDecimal(tia1.ToString()));
            html.Append("<td valign='top' style='width:16em' style='font-size:9px' align='right'>" + Decimal.Round(Convert.ToDecimal(ds.Tables[0].Rows[0]["TaxValue"].ToString()), 2).ToString("#,##0.##") + "</td></tr>");

            html.Append("<tr><td style='width:16em' style='font-size:9px'></td>");
            html.Append("<td style='width:16em' style='font-size:9px' colspan='3'></td>");
            //html.Append("<td style='width:16em'></td>");
            html.Append("<td valign='top' style='width:16em' style='font-size:9px'><b>Bill Amount:</b> </td>");
            //  string tia = Decimal.Round(Convert.ToDecimal(ds.Tables[0].Rows[0]["TotalInvoiceAmount"].ToString()), 0).ToString("#,##0.##");
            // html.Append("<td valign='top' style='width:16em' style='font-size:9px' align='right'>" + tia + "</td></tr>");

            // Decimal tia=caltotalamount+ Convert.ToInt32(ds.Tables[0].Rows[0]["TotalTax"]);
            // string tia1 = decimal.Round(Convert.ToDecimal(tia.ToString()), 0).ToString("#,##0.##");
            //string tia2= words(Convert.ToDecimal(tia1.ToString()));
            html.Append("<td valign='top' style='width:16em' style='font-size:9px' align='right'>" + tia1 + "</td></tr>");

            html.Append("</table>");

            //html.Append("<table border = '0' width = '100%' cellspacing = '7' cellpadding = '0'>");
            //html.Append("<tr><td style='width:25em' ></td> ");
            //html.Append("<td style='width:25em'></td>");
            //html.Append("<td style='width:25em'></td>");
            //html.Append("<td style='width:25em'></td>");
            //html.Append("<td style='width:25em'>Total Amount:</td>");
            //html.Append("<td style='width:25em'><b></b>" + ds.Tables[0].Rows[0]["NetAmount"] + "</td></tr>");
            //html.Append("<tr>");
            //html.Append("<td style='width:25em' colspan='3'></td>");

            //html.Append("<td style='width:25em'></td>");
            //html.Append("<td style='width:25em'>Taxes: </td>");
            //html.Append("<td style='width:25em'><b></b>" + ds.Tables[0].Rows[0]["TotalTax"] + "</td>");
            //html.Append("</tr>");
            //html.Append("<tr>");
            //html.Append("<td style='width:25em'>");
            //html.Append(" </td> ");
            //html.Append("<td style='width:25em'></td>");
            //html.Append("<td style='width:25em'></td>");
            //html.Append("<td style='width:25em'>");
            //html.Append(" </td> ");
            // html.Append("<td style='width:25em'> Bill Amount: </td> ");
            //html.Append("<td style='width:25em'><b></b>" + ds.Tables[0].Rows[0]["TotalInvoiceAmount"] + "</td>");
            //html.Append("</tr>");

            //html.Append("</table>");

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

            DataTable dt1 = ds.Tables[2];
            html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
            html.Append("<tbody>");
            html.Append("<tr>");
            html.Append("<th style=' width:25em' colspan='7' style='font-size:8px'><b>Declarations:</b><br/> </th>");
            //html.Append("<td style=' width:25em' colspan='7'><b>Terms And Conditions</b><br/>1 All offers are subject to terms and conditions<br/>2. Product quality is warranted on mentioned temperatures only <br/> Applicable all over India<br/>Please read Carefully</td>");
            //html.Append("<td style=' width:25em'></td>");
            //html.Append("<td style=' width:25em'></td>");
            //html.Append("<td style=' width:25em'></td>");

            //html.Append("<td style=' width:25em'> Authorized for <br/><br/><br/><br/>"+ds.Tables[0].Rows[0]["DealerName"]+"</td>");

            html.Append("</tr>");
            html.Append("</tbody>");

            foreach (DataRow dr in dt1.Rows)
            {
                html.Append("<tr>");
                html.Append("<td style=' width:25em' colspan='7' style='font-size:8px'>" + dr["TermsAndConditions"].ToString() + "</td>");
                html.Append("</tr>");
            }
            //html.Append("<tr>");
            //html.Append("<td style=' width:25em'></td>");
            //html.Append("<td style=' width:25em'></td>");
            //html.Append("<td style='width:25em'></td>");
            //html.Append("<td style=' width:25em'></td>");
            //html.Append("<td style='width:25em'></td>");
            //html.Append("<td style='width:25em'> </td>");

            //html.Append("</tr>");
            //html.Append("<tr>");
            //html.Append("<td style=' width:25em'></td>");
            //html.Append("<td style='width:25em'></td>");
            //html.Append("<td style='width:25em'></td>");
            //html.Append("<td style=' width:25em'></td>");

            //html.Append("<td style=' width:25em' colspan='2'>Distributor Name </td>");

            //html.Append("</tr>");
            html.Append("</table>");

            html.Append("</div>");

            lblMsg.Text = html.ToString();
        }


        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Verifies that the control is rendered */
        }
    }
}

