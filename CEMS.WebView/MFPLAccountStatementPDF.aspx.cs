using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class MFPLAccountStatementPDF : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    var id = Request.QueryString["id"].ToString();
              
                    FillPdfGrid(id);

                    gvGridView1.Columns[0].Visible = false;

                }

            }
        }
        public override void VerifyRenderingInServerForm(Control control)
        {
       
        }

        public DataSet FillGV1(string ID)
        {

          
            DataSet ds = new DataSet();
        
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@DocNumber", ID);
            ds = DBConnection.ExecuteDataSetSPDB("CEMS_FillPDFDetailsAcountStatement", sp);

            try
            {

                gvGridView1.DataSource = ds;
                gvGridView1.DataBind();


          
            }

            catch (Exception)
            {
                throw;
            }
            return ds;

        }

     

        private void FillPdfGrid(string DocNumber)
        {
            string strHTMLFormat = "";
            DataSet ds = new DataSet();
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@DocNumber", DocNumber);




            ds = DBConnection.ExecuteDataSetSPDB("CEMS_FillPDFDetailsAcountStatement", parameter);
            if (ds != null)
            {
                var DocNo = DocNumber.ToString();
                DateTime DocumentDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["DocumentDate"]);
               
                var DocType = Convert.ToString(ds.Tables[0].Rows[0]["DocType"]);
                var Text = Convert.ToString(ds.Tables[0].Rows[0]["Text"]);
                var CreditRs = Convert.ToString(ds.Tables[0].Rows[0]["CreditRs"]);
                var DebitRs = Convert.ToString(ds.Tables[0].Rows[0]["DebitRs"]);
            

               //strHTMLFormat = strHTMLFormat + "<div>";
               // strHTMLFormat = strHTMLFormat + " <h1><u><center>Bill Document</center></u></h1>";
               // strHTMLFormat = strHTMLFormat + "</div>";
               // strHTMLFormat = strHTMLFormat + "<br/>";
               // strHTMLFormat = strHTMLFormat + "<div style='height: 220px;'>";
               // strHTMLFormat = strHTMLFormat + "<table width='100 %' cellspacing='7' cellpadding='0'>";
               // strHTMLFormat = strHTMLFormat + "<tr>";
                //strHTMLFormat = strHTMLFormat + "<td colspan='2' style='width: 20px'>" + DealerName + "<br/>" + DealerAddress + "</td>";
                //strHTMLFormat = strHTMLFormat + "<td></td>";
                //strHTMLFormat = strHTMLFormat + "<td></td>";
                //strHTMLFormat = strHTMLFormat + "<td colspan='2' style=' width: 20px'>Bill No:" + BillNo + "<br/> Bill Date:" + Date + "</td>";
                //strHTMLFormat = strHTMLFormat + "</tr>";

                //strHTMLFormat = strHTMLFormat + "<tr>";
                //strHTMLFormat = strHTMLFormat + "<td colspan='2' style=' width: 20px'>Bill To:" + CustomerName + "<br/>" + Address1 + "</td>";
                //strHTMLFormat = strHTMLFormat + "<td></td>";
                //strHTMLFormat = strHTMLFormat + "<td></td>";
                //strHTMLFormat = strHTMLFormat + "<td colspan='2' style='width: 20px'>Ship To:" + CustomerName + "<br/>" + Address1 + "</td>";
                //strHTMLFormat = strHTMLFormat + "</tr>";
                //strHTMLFormat = strHTMLFormat + "<tr></tr>";
                //strHTMLFormat = strHTMLFormat + "<tr></tr>";
                //strHTMLFormat = strHTMLFormat + "<tr>";
                //strHTMLFormat = strHTMLFormat + "<td colspan='2'style=' width: 20px'>Currency: INR <br/>Payment Terms: 30 days</td><td colspan='2' style=' width: 20px'>Due Date: <br/>Net Amount:" + NetAmount + "</td><td colspan='2' style=' width: 20px'>Taxes:" + TotalTax + "<br/>Bill Amount:" + TotalInvoiceAmount + "  </td>";

                //strHTMLFormat = strHTMLFormat + "</tr>";
                //strHTMLFormat = strHTMLFormat + "<tr>";
                //strHTMLFormat = strHTMLFormat + "<td></td>";
                //strHTMLFormat = strHTMLFormat + "<td></td>";
                //strHTMLFormat = strHTMLFormat + "<td></td>";
                //strHTMLFormat = strHTMLFormat + "<td></td>";
                //strHTMLFormat = strHTMLFormat + "<td colspan='2' style= ' width: 20px'><br/><br/>Authoritative Signature</td>";


                //strHTMLFormat = strHTMLFormat + "</table>";
                //strHTMLFormat = strHTMLFormat + "</div>";


                //strHTMLFormat = strHTMLFormat + " < div style = 'height:400px;'>";
                strHTMLFormat = strHTMLFormat + "<table>";
                strHTMLFormat = strHTMLFormat + FillGV1(ID);
                strHTMLFormat = strHTMLFormat + "</table>";
                //strHTMLFormat = strHTMLFormat + "</div>";

            }
            lblMsg.Text = strHTMLFormat;
        }

    }
}
