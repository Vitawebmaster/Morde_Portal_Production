using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DataAccess;
using CEMS.DTO;
using System.Data;
using System.Data.SqlClient;
using CEMS.Utility.DataAccessUtility;
using System.Configuration;
using CEMS.WebView.ViewModel;
using CEMS.WebView.ExtensionMethod;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class CFormTracking : System.Web.UI.Page
    {
        int CFId;
       // public static string DealerName;
        string PartNumber;
        CFormTrackingDataAccess cFormTrackingDataAccess = new CFormTrackingDataAccess();
        CFormTrackingDTO cFormTrackingDTO = new CFormTrackingDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillGrid();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "CForm Tracking";

            }
        }

        private void SetSelectedCForm()
        {

            ManageCFormTracking obj = (ManageCFormTracking)Session["ManagecFormSettlement"];
            obj.SelectedCForm = null;

            int count = 0;
            foreach (GridViewRow row in gvCformTracking.Rows)
            {

                Label lblInvoiceNo = (Label)row.FindControl("lblInvoiceNo");
                CheckBox chkbox = (CheckBox)row.FindControl("chboxGrid");

                if (chkbox.Checked)
                {
                    count++;

                    if (obj.SelectedCForm == null)
                    {
                        obj.SelectedCForm = new List<int>();
                    }
                    obj.SelectedCForm.Add(Convert.ToInt32(lblInvoiceNo.Text));
                }
            }
            if (count == 0)
            {
                uscMsgBox1.AddMessage("Please select the Checkbox!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Select the Checkbox')", true);
                MulitView1.ActiveViewIndex = 0;
            }
        }

        private void FillGrid()
        {
            DataSet ds = new DataSet();
            cFormTrackingDTO.DealerID = Convert.ToInt32(CookieInformationExtesionMethod.GetCookieInfo().DealerId.ToString());
            ManageCFormTracking viewModel = new ManageCFormTracking();
            ds = cFormTrackingDataAccess.CFormTrackingDetailsGrid(cFormTrackingDTO);
            try {

                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    //add ds into session
                    var obj = new ManageCFormTracking();
                    obj.OpenCForm = ds;
                    Session["ManagecFormSettlement"] = obj;
                    gvCformTracking.DataSource = obj.OpenCForm;
                    gvCformTracking.DataBind();
                }
                else
                {
                    gvCformTracking.DataSource = null;
                    gvCformTracking.DataBind();
                  //  uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                }
            }
            catch
            {

            }
        }


        protected void btnBackStep2_Click(object sender, EventArgs e)
        {
            MulitView1.ActiveViewIndex = 0;
        }

        protected void btnBackStep3_Click(object sender, EventArgs e)
        {
            MulitView1.ActiveViewIndex = 1;
        }

        protected void btnNextStep1_Click(object sender, EventArgs e)
        {
            MulitView1.ActiveViewIndex = 1;
            SetSelectedCForm();
        }

        protected void btnNextStep2_Click(object sender, EventArgs e)
        {
            MulitView1.ActiveViewIndex = 2;

            BindSelectedInvoices();
            lblCFormNo.Text = txtCFormNo.Text;
            lblCFormAmount.Text = txtCFormAmount.Text;
        }

        private void BindSelectedInvoices()
        {
            ManageCFormTracking obj = (ManageCFormTracking)Session["ManagecFormSettlement"];
            DataView view = new DataView(obj.OpenCForm.Tables[0]);
            var sb = new System.Text.StringBuilder();
            var i = 1;
            foreach (var item in obj.SelectedCForm)
            {
                if (i < obj.SelectedCForm.Count)
                {
                    sb.Append("'" + item + "'");
                    sb.Append(",");
                }
                else
                {
                    sb.Append("'" + item + "'");
                }
                i++;
            }

            view.RowFilter = "InvoiceNo IN (" + sb.ToString().Trim() + ")";
            gvSelectedCform.DataSource = view.ToTable();
            gvSelectedCform.DataBind();
        }

        protected void lnkSettle_Click(object sender, EventArgs e)
        {
            //LinkButton ctrl = (LinkButton)sender;
            //GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            //var invoiceId = gvSelectedCform.DataKeys[grdvw.RowIndex].Value.ToString();
            //Response.Write(invoiceId);
            //LinkButton lnkCancel = (LinkButton)grdvw.FindControl("lnkCancel");
            //btnSubmit.Visible = true;
            //ctrl.Visible = false;
            //lnkCancel.Visible = true;
        }

        protected void lnkCancel_Click(object sender, EventArgs e)
        {
            //     LinkButton ctrl1 = (LinkButton)sender;
            //     GridViewRow grdvw = (GridViewRow)ctrl1.Parent.Parent;
            //     var invoiceId = gvSelectedCform.DataKeys[grdvw.RowIndex].Value.ToString();
            //     Response.Write(invoiceId);


            ////     TextBox txtSettlementAmount = (TextBox)grdvw.FindControl("txtSettlementAmount");
            //     LinkButton lnkSettle = (LinkButton)grdvw.FindControl("lnkSettle");

            //     btnSubmit.Visible = true;
            //     ctrl1.Visible = false;
            //     lnkSettle.Visible = true;
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow row in gvSelectedCform.Rows)
            {
                cFormTrackingDTO.CFAmount = lblCFormAmount.Text;
                cFormTrackingDTO.CFNo = lblCFormNo.Text;
                cFormTrackingDTO.CFDate = txtCFormDate.Text;
                Label lblInvoiceNo = (Label)row.FindControl("lblInvoiceNo");
                cFormTrackingDTO.InvoiceNumber = lblInvoiceNo.Text;
                //      Label lblPONo = (Label)row.FindControl("lblPONo");
                DataSet ds1 = new DataSet();
                ds1 = cFormTrackingDataAccess.InsertCFTracking(cFormTrackingDTO);
                uscMsgBox1.AddMessage("Done", uscMsgBox.enmMessageType.Success);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Done')", true);

                Session.Remove("ManagecFormSettlement");
                Response.Redirect("~/cformtracking.aspx");
            }

        }


    }
}