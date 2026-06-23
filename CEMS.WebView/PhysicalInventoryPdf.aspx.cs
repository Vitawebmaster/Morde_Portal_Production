using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.Utility.DataAccessUtility;
using System.Data;
using System.Data.SqlClient;
using System.Text;


namespace CEMS.WebView
{
    public partial class PhysicalInventoryPdf : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    var id = Request.QueryString["id"].ToString();
                    GenerateHeader(FindPhysicalInventoryDetails(id));
                    // FillGrid(id);
                    //  FillPdfGrid(id);
                    // FillGridNew(id);
                    // FillPdfGridItemDetails(id);
                  //  gvPIDetails.Columns[0].Visible = false;
                   

                    // gvDebitNote.GridLines = GridLines.None;


                }

            }
        }

        public DataSet FindPhysicalInventoryDetails(string No)
        {
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@PINO", No);
            DataSet ds = DBConnection.ExecuteDataSetSPDB("PICountPdfDetails", parameter);
            return ds;
        }

        private void GenerateHeader(DataSet ds)
        {
            StringBuilder html = new StringBuilder();
            html.Append("<div>");

            //main header
            html.Append("<div style='text-align:center;'>");
            html.Append("<h2>Physical Inventory</h2> <br/>");
            //   html.Append("<b>"+ds.Tables[0].Rows[0]["DealerName"].ToString()+"</b><br/>" +ds.Tables[0].Rows[0]["DealerAddress"]+"<br/>");
            //html.Append("<b>" + ds.Tables[0].Rows[0]["CustomerName"].ToString() + "</b><br/>");
            html.Append("</div>");
            //html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");
            //html.Append("<tr>");
            //html.Append("<td style='width:30em'></td>");
            //html.Append("<td style='width:40em' align='center'; style='font-size:9px'>" + ds.Tables[0].Rows[0]["Address1"] + "<br/></td>");
            //html.Append("<td style='width:30em'></td>");

            //html.Append("</tr>");
            //html.Append("</table>");

            html.Append("<div>");

            html.Append("<table border='0' width='100%' cellspacing='7' cellpadding='0'>");

            html.Append("<tr><td style='width:20em' colspan='2'><b>Document No:</b>" + ds.Tables[0].Rows[0]["PINO"] + "<br/><b>Created Date:</b>" + ds.Tables[0].Rows[0]["PIDate"] + "<br/><b>Created By:</b>" + ds.Tables[0].Rows[0]["Name"] + "<br/><b>Status:</b>" + ds.Tables[0].Rows[0]["PhyStatus"] + "</td>");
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
            //html.Append("<th><b>Bill No</b></th>");
            html.Append("<th width='40%'><b>Description</b></th>");
            html.Append("<th width='30%'><b>Unit of Measure</b></th>");
            html.Append("<th><b>Physical Quantity</b></th>");
            //html.Append("<th><b>Amount</b></th>");
            //html.Append("<th width='30%'><b>Comments</b></th>");

            html.Append("</tr>");
            html.Append("</tbody>");
            foreach (DataRow dr in dt.Rows)
            {
                html.Append("<tr>");
           //     html.Append("<td style='font-size:10px'>" + dr["PINO"].ToString() + "</td>");
                html.Append("<td style='font-size:10px' width='40%'>" + dr["ForPrintingonInvoice"].ToString() + "</td>");
                html.Append("<td style='font-size:10px' width='30%'>" + dr["UOMName"].ToString() + "</td>");
                html.Append("<td style='font-size:10px'>" + dr["Physical Quantity"].ToString() + "</td>");
            //    html.Append("<td width='30%' style='font-size:10px'>" + dr["Comments"].ToString() + "</td>");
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