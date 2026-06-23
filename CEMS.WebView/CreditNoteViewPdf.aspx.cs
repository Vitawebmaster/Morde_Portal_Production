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
    public partial class CreditNoteViewPdf : System.Web.UI.Page
    {
        //server side page load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    var id = Request.QueryString["id"].ToString();
                    GenerateHeader(FindCreditNoteDetails(id));
                }
            }
        }


        public DataSet FindCreditNoteDetails(string id)
        {
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@CreditNoteID", id);
            DataSet ds = DBConnection.ExecuteDataSetSPDB("CEMS_FillCreditNotePdfDetails", parameter);
            return ds;
        }

        private void GenerateHeader(DataSet ds)
        {
            StringBuilder html = new StringBuilder();
            html.Append("<div>");

            //main header
            html.Append("<div style='text-align:center;'>");
            html.Append("<h2>Account Note</h2> <br/>");
            //   html.Append("<b>"+ds.Tables[0].Rows[0]["DealerName"].ToString()+"</b><br/>" +ds.Tables[0].Rows[0]["DealerAddress"]+"<br/>");
            html.Append("<b>" + ds.Tables[0].Rows[0]["CustomerName"].ToString() + "</b><br/>");
            html.Append("</div>");
            html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
            html.Append("<tr>");
            html.Append("<td style='width:30em'></td>");
            html.Append("<td style='width:40em' align='center'; style='font-size:9px'>" + ds.Tables[0].Rows[0]["Address1"] + "<br/></td>");
            html.Append("<td style='width:30em'></td>");

            html.Append("</tr>");
            html.Append("</table>");

            html.Append("<div>");

            html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");

            html.Append("<tr><td style='width:20em' colspan='2'><b>Bill No:</b>" + ds.Tables[0].Rows[0]["BillNo"] + "<br/><b>Amount:</b>" + ds.Tables[0].Rows[0]["Amount"] + "</td>" );
            //html.Append("<td style=' width:20em'>");
            //html.Append("</td>");
            html.Append("<td style='width:30em'></td>");
            html.Append("<td style=' width:15em' colspan='2'> </td>");

            html.Append("</tr>");

            

            html.Append("</table>");
            html.Append("</div>");

            html.Append("<br />");

            DataTable dt = ds.Tables[1];
            html.Append("<table border='1' style=' width:100%'>");
            html.Append("<tbody>");
            html.Append("<tr style='border-bottom: 1px solid black'> ");
            html.Append("<th><b>Bill No</b></th>");
            //html.Append("<th><b>Description</b></th>");
            html.Append("<th><b>Bill Date</b></th>");
            html.Append("<th><b>Sales Order No</b></th>");
            html.Append("<th><b>Amount</b></th>");
            html.Append("<th width='30%'><b>Comments</b></th>");

            html.Append("</tr>");
            html.Append("</tbody>");
            foreach (DataRow dr in dt.Rows)
            {
                html.Append("<tr>");
                html.Append("<td style='font-size:10px'>" + dr["BillNo"].ToString() + "</td>");
                html.Append("<td style='font-size:10px'>" + dr["BillDate"].ToString() + "</td>");
                html.Append("<td style='font-size:10px'>" + dr["SoNo"].ToString() + "</td>");
                html.Append("<td style='font-size:10px'>" + dr["Amount"].ToString() + "</td>");
                html.Append("<td width='30%' style='font-size:10px'>" + dr["Comments"].ToString() + "</td>");
                html.Append("</tr>");
            }
            html.Append("</table>");

            html.Append("<br/><br/>");
            html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
            html.Append("<tr>");
            html.Append("<td style=' width:25em' colspan='4'></td>");
            html.Append("<td style=' width:25em' colspan='2'> <br/><br/>Authorized Signatory<br/><br/><br/> </td>");
            html.Append("</tr>");
            html.Append("</table>");
            lblMsg.Text = html.ToString();
        }


        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Verifies that the control is rendered */
        }
    }
}