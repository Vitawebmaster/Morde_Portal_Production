using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class CustomerReturnPDF : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["CustomerReturnID"] != null)
            {
                var id = Request.QueryString["CustomerReturnID"].ToString();
                GenerateHeader(FindCustomerReturnDetails(id));

            }
        }

        private DataSet FindCustomerReturnDetails(string id)
        {
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@CustomerReturnID", id);
            DataSet ds = DBConnection.ExecuteDataSetSPDB("Proc_FillCustomerReturnPDF", parameter);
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
            StringBuilder html = new StringBuilder();
            html.Append("<div>");

            //main header
            html.Append("<div style='text-align:center;'>");
            html.Append("<h2>Customer Return</h2> <br/>");
            html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
            html.Append("<tr>");
            html.Append("<td style='width:30em'></td>");
            html.Append("<td style='width:30em' align='center'> </td>");
            html.Append("</tr>");
            html.Append("</table>");

            html.Append("<b>" + ds.Tables[0].Rows[0]["DealerName"].ToString() + "</b><br/>");
            html.Append("</div>");

            html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
            html.Append("<tr>");
            html.Append("<td style='width:20em'></td>");
            html.Append("<td style='width:60em' align='center'; style='font-size:8px'>" + ds.Tables[0].Rows[0]["DealerAddress"] + "<br/></td>");
            html.Append("<td style='width:20em'></td>");
            html.Append("</table>");

            html.Append("<div>");
            html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
            html.Append("<tr><td style='width:16em' colspan='2' style='font-size:9px'><b>Customer Return No:</b>" + ds.Tables[0].Rows[0]["CustomerReturnNo"] + "<br/><b>SO Number:</b>" + ds.Tables[0].Rows[0]["SalesOrderNo"] + "<br/><br/></td>");
            html.Append("<td style=' width:16em' colspan='2'></td>");
            html.Append("<td style=' width:16em' colspan='2' style='font-size:9px'><b>Customer Return Date:</b>" + ds.Tables[0].Rows[0]["CustReturnDate"] + "<br/><b>SO Date:</b>" + ds.Tables[0].Rows[0]["SODate"] + "<br/><br/></td></tr>");
      
            html.Append("<td style=' width:16em' colspan='2' style='font-size:9px'><b>Bill Number:</b>" + ds.Tables[0].Rows[0]["BillID"] + "<br/><b>Warehouse Name:</b>" + ds.Tables[0].Rows[0]["WHName"] + "<br/><br/></td></tr>");
            html.Append("<td style=' width:16em' colspan='2'></td>");
            html.Append("<td style=' width:16em' colspan='2' style='font-size:9px'><b>Bill Date:</b>" + ds.Tables[0].Rows[0]["BillDate"]  + "<br/><br/></td></tr>");

            html.Append("<tr><td style=' width:16em' colspan='2' style='font-size:9px'><b>From: </b></td>");
            html.Append("<td style=' width:16em' colspan='2'></td>");
            html.Append("<td style='width:16em' colspan='2' style='font-size:9px'><b>To</b></td></tr> ");
            html.Append("<tr><td valign='top' style='width:16em' colspan='2' style='font-size:9px'>" + ds.Tables[0].Rows[0]["CustomerName"] + "<br/>" + ds.Tables[0].Rows[0]["Address1"] + "</td>");
            html.Append("<td style=' width:16em' colspan='2'></td>");
            html.Append("<tr><td valign='top' style='width:16em' colspan='2' style='font-size:9px'>" + ds.Tables[0].Rows[0]["DealerName"] + "<br/>" + ds.Tables[0].Rows[0]["DealerAddress"] + "</td>");

            html.Append("</table>");
            html.Append("</div>");
            html.Append("<br />");
            html.Append("<br />");
            html.Append("<br />");
            //address
            html.Append("<div>");

            DataTable dt = ds.Tables[1];

            html.Append("<table border='0.1' style=' width:100%'>");
            html.Append("<tbody>");
            html.Append("<tr> ");
            html.Append("<th style='font-size:8px' width='25%' align='center'><b>Description</b></th>");
            html.Append("<th style='font-size:8px' align='center'><b>UOM</b></th>");
            html.Append("<th style='font-size:8px' align='center'><b>SOQty.</b></th>");
            html.Append("<th style='font-size:8px' align='center'><b>Delivered Qty</b></th>");
            html.Append("<th style='font-size:8px' align='center'><b>Return Qty</b></th>");
            html.Append("<th style='font-size:8px' align='center'><b>Damage Qty</b></th>");
            html.Append("<th style='font-size:8px' align='center'><b>Reason Name</b></th>");

            html.Append("</tr>");

            html.Append("</tbody>");

            foreach (DataRow dr in dt.Rows)
            {
                html.Append("<tr>");
                html.Append("<td width='25%' style='font-size:7px'>" + dr["Description"].ToString() + "</td>");
                html.Append("<td style='font-size:7px' align='right'>" + dr["UOMName"].ToString() + "</td>");
                html.Append("<td style='font-size:7px' align='right'>" + dr["SOQty"].ToString() + "</td>");
                html.Append("<td style='font-size:7px' align='right'>" + dr["DeliveredQty"].ToString() + "</td>");
                html.Append("<td style='font-size:7px' align='right'>" + dr["ReturnQty"].ToString() + "</td>");
                html.Append("<td style='font-size:7px' align='right'>" + dr["DamagedQty"].ToString() + "</td>");
                html.Append("<td style='font-size:7px' align='right'>" + dr["ReasonName"].ToString() + "</td>");
                html.Append("</tr>");


                if (sumqty != 0)
                {
                    sumqty = sumqty + Convert.ToDecimal(dr["ReturnQty"]);
                }
                else
                {
                    sumqty = Convert.ToDecimal(dr["ReturnQty"]);
                }

            }

            html.Append("</table>");
            html.Append("</div>");
            html.Append("<br/>");
            html.Append("<br/>");
            html.Append("<br/>");
            html.Append("<br/>");
            html.Append("<br/>");
            html.Append("<br/>");
            html.Append("<br/>");
            html.Append("<br/>");
            html.Append("<br/>");
            html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
            html.Append("<tr>");
            html.Append("<td style=' width:25em' colspan='4'></td>");
            html.Append("<td style=' width:25em'></td>");
            html.Append("<td style=' width:25em' style='font-size:9px'> <br/><br/>Authorized Signatory<br/><br/><br/> </td>");
            html.Append("</tr>");
            html.Append("</table>");

            html.Append("</div>");

            lblMsg.Text = html.ToString();
        }
    }
}