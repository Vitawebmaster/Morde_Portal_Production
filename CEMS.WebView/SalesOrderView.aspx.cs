using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CEMS.DTO;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;

using CEMS.DataAccess;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;

namespace CEMS.WebView
{
    public partial class SalesOrderView : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    var id = Request.QueryString["id"].ToString();
                    // FillGrid(id);
                    FillPdfGrid(id);
                    // FillGridNew(id);
                    // FillPdfGridItemDetails(id);
                    GridView1.Columns[0].Visible = false;

                }

            }
        }
        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Verifies that the control is rendered */
        }

        public DataSet FillGV1(string BillNo)
        {

            //string strHTMLFormat = "";
            DataSet ds = new DataSet();
            //string CommandString = "";//[dbo].[Proc_CEMS_FillGridGRList]
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@BillId", BillNo);
            ds = DBConnection.ExecuteDataSetSPDB("CEMS_PDFItemDetailsGrid", sp);

            try
            {

                GridView1.DataSource = ds;
                GridView1.DataBind();
        
                //if (ds != null)
                //{
                    
                //    var Description = Convert.ToString(ds.Tables[0].Rows[0]["Description"]);
                //    var BilledQty = Convert.ToString(ds.Tables[0].Rows[0]["BilledQty"]);
                //    var UOMName = Convert.ToString(ds.Tables[0].Rows[0]["UOMName"]);
                //    var TotalDiscountAmt = Convert.ToString(ds.Tables[0].Rows[0]["TotalDiscountAmt"]);
                //    var NetAmount = Convert.ToString(ds.Tables[0].Rows[0]["NetAmount"]);

                //    strHTMLFormat = strHTMLFormat + "<table width='100%' cellspacing='0' cellpadding='2'>";
                //    strHTMLFormat = strHTMLFormat + " <tr><td colspan = '2'></td></tr>";
                //    strHTMLFormat = strHTMLFormat + " <tr><td><b>Item Description: </b>" + Description + "</td></tr>";
                //    strHTMLFormat = strHTMLFormat + " <tr><td colspan = '2'></td></tr>";
                //    strHTMLFormat = strHTMLFormat + " <tr><td><b>Quantity: </b>" + BilledQty + "</td></tr>";
                //    strHTMLFormat = strHTMLFormat + " <tr><td colspan = '2'></td></tr>";
                //    strHTMLFormat = strHTMLFormat + " <tr><td><b>UOM: </b>" + UOMName + "</td></tr>";
                   

                //    strHTMLFormat = strHTMLFormat + " <tr><td colspan = '2'></td></tr>";
                //    strHTMLFormat = strHTMLFormat + " <tr><td><b>NetAmount: </b>" + NetAmount + "</td></tr>";
                //    strHTMLFormat = strHTMLFormat + " <tr><td colspan = '2'></td></tr>";
                //    strHTMLFormat = strHTMLFormat + " <tr><td><b>Discount: </b>" + TotalDiscountAmt + "</td></tr>";
                //    strHTMLFormat = strHTMLFormat + " <tr><td>/td></tr>";
                //    strHTMLFormat = strHTMLFormat + "</table>";
                //}
                //lblmsg1.Text = strHTMLFormat;
            }

            catch (Exception)
            {
                throw;
            }
            return ds;

        }

        //private void FillGridNew(string id)
        //{
        //    DataSet ds1 = null;
        //  //  BillingListDTO billingListDTO = new BillingListDTO();
        //    {
        //        try
        //        {
        //            var BillNo = id.ToString();
        //            // billingListDTO.searchtearm = id;


        //            //BillingListDataAccess service = new BillingListDataAccess();
        //            //ds1 = FillGV1();

        //            if (ds1.Tables[0].Rows.Count > 0 && ds1 != null)
        //            {
        //                GridView1.DataSource = ds1;
        //                GridView1.DataBind();
        //                GridView1.UseAccessibleHeader = true;
        //                GridView1.HeaderRow.TableSection = TableRowSection.TableHeader;
        //            }
        //            else
        //            {
        //                GridView1.DataSource = null;
        //                GridView1.DataBind();
        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex;
        //        }
        //    }
        //}

        //private void FillGrid(string id)
        //{
        //    DataSet ds1 = null;
        //    BillingListDTO billingListDTO = new BillingListDTO();
        //    {
        //        try
        //        {
        //            billingListDTO.searchtearm = id;
        //            billingListDTO.searchval = "BillNo";

        //            BillingListDataAccess service = new BillingListDataAccess();
        //            ds1 = service.FillGV(billingListDTO);

        //            if (ds1.Tables[0].Rows.Count > 0 && ds1 != null)
        //            {
        //                gvBillingList.DataSource = ds1;
        //                gvBillingList.DataBind();
        //                gvBillingList.UseAccessibleHeader = true;
        //                gvBillingList.HeaderRow.TableSection = TableRowSection.TableHeader;
        //            }
        //            else
        //            {
        //                gvBillingList.DataSource = null;
        //                gvBillingList.DataBind();
        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex;
        //        }
        //    }
        //}

        private void FillPdfGrid(string id)
        {
            string strHTMLFormat = "";
            DataSet ds = new DataSet();
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@BillId", id);




            ds = DBConnection.ExecuteDataSetSPDB("CEMS_FillPDFDetails", parameter);
            if (ds != null)
            {
                var BillNo = id.ToString();
                DateTime Date = Convert.ToDateTime(ds.Tables[0].Rows[0]["BillDate"]);
                var TotalInvoiceAmount = Convert.ToString(ds.Tables[0].Rows[0]["TotalInvoiceAmount"]);
                var DealerName = Convert.ToString(ds.Tables[0].Rows[0]["DealerName"]);
                var DealerAddress = Convert.ToString(ds.Tables[0].Rows[0]["DealerAddress"]);
                var CustomerName = Convert.ToString(ds.Tables[0].Rows[0]["CustomerName"]);
                var Address1 = Convert.ToString(ds.Tables[0].Rows[0]["Address1"]);
                var NetAmount = Convert.ToString(ds.Tables[0].Rows[0]["NetAmount"]);
                var TotalTax = Convert.ToString(ds.Tables[0].Rows[0]["TotalTax"]);

                strHTMLFormat = strHTMLFormat + "<div>";
                strHTMLFormat = strHTMLFormat + " <h1><u><center>Bill Document</center></u></h1>";
                strHTMLFormat = strHTMLFormat + "</div>";
                strHTMLFormat = strHTMLFormat + "<br/>";
                strHTMLFormat = strHTMLFormat + "<div style='height: 220px;'>";
                strHTMLFormat = strHTMLFormat + "<table width='100 %' cellspacing='7' cellpadding='0'>";
                strHTMLFormat = strHTMLFormat + "<tr>";
                strHTMLFormat = strHTMLFormat + "<td colspan='2' style='width: 20px'>"+DealerName+"<br/>"+DealerAddress+"</td>";
                strHTMLFormat = strHTMLFormat + "<td></td>";
                strHTMLFormat = strHTMLFormat + "<td></td>";
                strHTMLFormat = strHTMLFormat + "<td colspan='2' style=' width: 20px'>Bill No:" +BillNo+"<br/> Bill Date:"+Date+"</td>";
                strHTMLFormat = strHTMLFormat + "</tr>";
                
                strHTMLFormat = strHTMLFormat + "<tr>";
                strHTMLFormat = strHTMLFormat + "<td colspan='2' style=' width: 20px'>Bill To:"+ CustomerName +"<br/>"+Address1+"</td>";
                strHTMLFormat = strHTMLFormat + "<td></td>";
                strHTMLFormat = strHTMLFormat + "<td></td>";
                strHTMLFormat = strHTMLFormat + "<td colspan='2' style='width: 20px'>Ship To:"+CustomerName+"<br/>"+Address1+"</td>"; 
                strHTMLFormat = strHTMLFormat + "</tr>";
                strHTMLFormat = strHTMLFormat + "<tr></tr>";
                strHTMLFormat = strHTMLFormat + "<tr></tr>";
                strHTMLFormat = strHTMLFormat + "<tr>";
                strHTMLFormat = strHTMLFormat + "<td colspan='2'style=' width: 20px'>Currency: INR <br/>Payment Terms: 30 days</td><td colspan='2' style=' width: 20px'>Due Date: <br/>Net Amount:" + NetAmount + "</td><td colspan='2' style=' width: 20px'>Taxes:"+TotalTax+ "<br/>Bill Amount:" + TotalInvoiceAmount + "  </td>";
                //strHTMLFormat = strHTMLFormat + "<td></td>";
                strHTMLFormat = strHTMLFormat + "</tr>";
                strHTMLFormat = strHTMLFormat + "<tr>";
                strHTMLFormat = strHTMLFormat + "<td></td>";
                strHTMLFormat = strHTMLFormat + "<td></td>";
                strHTMLFormat = strHTMLFormat + "<td></td>";
                strHTMLFormat = strHTMLFormat + "<td></td>";
                strHTMLFormat = strHTMLFormat + "<td colspan='2' style= ' width: 20px'><br/><br/>Authoritative Signature</td>";
                //strHTMLFormat = strHTMLFormat + "<td </td>";

                strHTMLFormat = strHTMLFormat + "</table>";
                strHTMLFormat = strHTMLFormat + "</div>";
                
                
                strHTMLFormat = strHTMLFormat + " < div style = 'height:400px;'>";
                strHTMLFormat = strHTMLFormat + "<table>";
                strHTMLFormat = strHTMLFormat + FillGV1(BillNo);
                strHTMLFormat = strHTMLFormat + "</table>";
                strHTMLFormat = strHTMLFormat + "</div>";
                //strHTMLFormat = strHTMLFormat + "<div style= height:300px'>";
                //strHTMLFormat = strHTMLFormat + "<table width='100 %' cellspacing='7' cellpadding='0'>";
                //strHTMLFormat = strHTMLFormat + "<tr>";
                //strHTMLFormat = strHTMLFormat + "<td style=' width: 20px'></td>";
                //strHTMLFormat = strHTMLFormat + "<td style=' width: 20px'></td>";
                //strHTMLFormat = strHTMLFormat + "<td style=' width: 20px'></td>";
                //strHTMLFormat = strHTMLFormat + "<td style=' width: 20px'></td>";
                //strHTMLFormat = strHTMLFormat + "<td colspan='2' style= ' width: 20px'>Taxes:" +TotalTax+ "<br/> Net Amount:" +NetAmount + "<br/> Bill Amount: " +TotalInvoiceAmount +  "</td>";
                
                //strHTMLFormat = strHTMLFormat + "</tr>";
                //strHTMLFormat = strHTMLFormat + "</table>";
                //strHTMLFormat = strHTMLFormat + "</div>";
            }
            lblMsg.Text = strHTMLFormat;
        }
        
    }
}
