using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.WebView.UserControls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class SampleRequestform_approval_hq : System.Web.UI.Page
    {
        SampleRequestForSalesEmployeeDataAccess srds = new SampleRequestForSalesEmployeeDataAccess();
        SampleRequestForSalesEmployeeDTO srdto = new SampleRequestForSalesEmployeeDTO();

        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            if (!IsPostBack)
            {

                var SRID = Convert.ToInt32(Request.QueryString["id"]);

                Session["SRID"] = SRID;
                Grid(SRID);
            }
        }

        private void Grid(int Id)
        {
            DataSet ds = new DataSet();
            ds = srds.GetApprovalOdRejectGrid(Id);
            if (ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0)
            {
                gvSRListapproveSalesRep.DataSource = ds.Tables[2];
                gvSRListapproveSalesRep.DataBind();

            }
            else
            {
                gvSRListapproveSalesRep.DataSource = null;
                gvSRListapproveSalesRep.DataBind();
            }
        }

        public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("SampleRequestForSalesEmployeeApprovalList.aspx");
            }

        }

        private void Factory()
        {
            int ds = 0;
            int counter = 0;
            CheckBox chkbox = new CheckBox();
            int Rows = gvSRListapproveSalesRep.Rows.Count;
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvSRListapproveSalesRep.Rows[i].FindControl("chkbox");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    counter++;
                }
            }
            if (counter == 0)
            {
                uscMsgBox1.AddMessage1("Please Select the Checkbox", uscMsgBox.enmMessageType.Attention,true,"");
            }
            else
            {
                foreach (GridViewRow gv in gvSRListapproveSalesRep.Rows)
                {
                    CheckBox ck = (CheckBox)gv.FindControl("chkbox");
                    if (ck.Checked == true)
                    {
                        Label lblSampleRequestID = (Label)gv.FindControl("lblSampleRequestID");
                        TextBox txtApprovedQty = (TextBox)gv.FindControl("txtApprovedQty");
                        srdto.status = "3";// Assigned To Factory
                        srdto.Assignto = "43";// person in the factory
                        srdto.Assigntofactory = "1";//In Factory
                        srdto.QtyAssignedByHq = txtApprovedQty.Text;
                        srdto.sampID = lblSampleRequestID.Text;
                        ds = srds.HQActionOnRequest1(srdto);

                    }
                }
                if (ds > 0)
                {
                    uscMsgBox1.AddMessage("Done", uscMsgBox.enmMessageType.Success);
                }
                else
                {
                    uscMsgBox1.AddMessage("Some error occured", uscMsgBox.enmMessageType.Success);
                }
            }
        }


        protected void btnassignToFactory_Click(object sender, EventArgs e)
        {
            Factory();
        }

        protected void gvSRListapproveSalesRep_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                TextBox txtApprovedQty = (TextBox)e.Row.FindControl("txtApprovedQty");
                CheckBox ck = (CheckBox)e.Row.FindControl("chkbox");
                Label lblSampleRequestID = (Label)e.Row.FindControl("lblSampleRequestID");

                DataSet ds = srds.GetApprovalOdRejectGrid1(lblSampleRequestID.Text);
                try
                {
                    txtApprovedQty.Text = ds.Tables[2].Rows[0]["QtyApprovedByHq"].ToString();

                    if (txtApprovedQty.Text != "")
                    {
                        txtApprovedQty.Enabled = false;
                        ck.Enabled = false;
                    }
                }

                catch
                {
                    throw;
                }
               
            }
        }
    }
}