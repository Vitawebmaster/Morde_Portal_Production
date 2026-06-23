using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class ModeofTransport : System.Web.UI.Page
    {
       
        IModeofTransportPresenter modeofTransportPresenter = (new Resolver()).ResolverModeofTransportPresenter();
        ModeofTransferDTO modeofTransferDTO = new ModeofTransferDTO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
               
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Mode Of Transport";
                ModeofTrans();
                Transportype();
            }
        }

        private void Transportype()
        {
            DataSet ds = modeofTransportPresenter.Transportype();
            if (Common.IsValidDataSet(ds))
            {
                ddlTransportType.DataSource = ds;
                ddlTransportType.DataTextField = "TransportType";
                ddlTransportType.DataValueField = "TransportTypeID";
                ddlTransportType.DataBind();
            }
            else
            {
                ddlTransportType.DataSource = null;

                ddlTransportType.DataBind();
            }

            ddlTransportType.Items.Insert(0, "Select");
        }

        private void ModeofTrans()
        {
            DataSet ds = modeofTransportPresenter.ModeofTrans();
            if (Common.IsValidDataSet(ds))
            {
                gvModeofTransport.DataSource = ds;
                gvModeofTransport.DataBind();
            }
            else
            {
                gvModeofTransport.DataSource = null;
                gvModeofTransport.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                ModeofTrans();

                modeofTransferDTO.ModeofTransport = txtModeofTransport.Text;
                modeofTransferDTO.TransportType = ddlTransportType.SelectedItem.Text;
                modeofTransferDTO.TransportTypeID = ddlTransportType.SelectedValue;
                bool result = modeofTransportPresenter.Insert(modeofTransferDTO);
                if (result == true)
                {
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
                    ModeofTrans();
                    hfchkEdit.Value = "0";
                    ClearData();
                }
                else
                {
                    ClearData();
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                }
            }
            else
            {

                modeofTransferDTO.ModeofTransportID = hfModeofTransportID.Value;
                modeofTransferDTO.ModeofTransport = txtModeofTransport.Text;
                modeofTransferDTO.TransportType = ddlTransportType.SelectedItem.Text;
                modeofTransferDTO.TransportTypeID = ddlTransportType.SelectedValue;

                //cityTypeDTO.Tier1 = txtTier1.Text;
                //cityTypeDTO.Tier2 = txtTier2.Text;
                //cityTypeDTO.Tier3 = txtTier3.Text;



                bool result = modeofTransportPresenter.Update(modeofTransferDTO);
                if (result == true)
                {
                    ClearData();
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    ModeofTrans();
                    btnSubmit.Text = "Submit";
                    hfchkEdit.Value = "0";


                }
                else
                {
                    ClearData();
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    ModeofTrans();

                }
            }
        }
        public void ClearData()
        {
            txtModeofTransport.Text = " ";

        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvModeofTransport.Rows.Count;
            string ModeofTransportID = "";
            Label lblModeofTransportID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvModeofTransport.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblModeofTransportID = (Label)gvModeofTransport.Rows[i].FindControl("lblModeofTransportID");
                    ModeofTransportID += lblModeofTransportID.Text + ",";

                }
            }

            if (ModeofTransportID != "")
            {
                ModeofTransportID = ModeofTransportID.Remove(ModeofTransportID.Length - 1, 1);
               modeofTransferDTO.ModeofTransportID = ModeofTransportID;
                modeofTransferDTO.status = true;
                
                bool flag = modeofTransportPresenter.ActivateDeactivate(modeofTransferDTO);
                if (flag == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    ModeofTrans();

                }
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
            }

        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvModeofTransport.Rows.Count;
            string ModeofTransportID = "";
            Label lblModeofTransportID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvModeofTransport.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblModeofTransportID = (Label)gvModeofTransport.Rows[i].FindControl("lblModeofTransportID");
                    ModeofTransportID += lblModeofTransportID.Text + ",";

                }
            }

            if (ModeofTransportID != "")
            {
                ModeofTransportID = ModeofTransportID.Remove(ModeofTransportID.Length - 1, 1);
                modeofTransferDTO.ModeofTransportID = ModeofTransportID;
                modeofTransferDTO.status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = modeofTransportPresenter.ActivateDeactivate(modeofTransferDTO);
                if (flag == true)
                {
                    ClearData();
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                    ModeofTrans();

                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
            }

        }

        protected void gvModeofTransport_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvModeofTransport.PageSize;
                int pageIndex = gvModeofTransport.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvModeofTransport.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvModeofTransport.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblModeofTransportID = (Label)gvModeofTransport.Rows[RowIndex].FindControl("lblModeofTransportID");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblModeofTransport = (Label)gvModeofTransport.Rows[RowIndex].FindControl("lblModeofTransport");
                Label TransportType = (Label)gvModeofTransport.Rows[RowIndex].FindControl("lblTransportType");
                //Label lblTier1 = (Label)gvCityType.Rows[RowIndex].FindControl("lblTier1");
                //Label lblTier2 = (Label)gvCityType.Rows[RowIndex].FindControl("lblTier2");
                //Label lblTier3 = (Label)gvCityType.Rows[RowIndex].FindControl("lblTier3");

                hfModeofTransportID.Value = lblModeofTransportID.Text;
                txtModeofTransport.Text = lblModeofTransport.Text;
                ddlTransportType.SelectedItem.Text = TransportType.Text;
                //txtTier1.Text = lblTier1.Text;
                //txtTier2.Text = lblTier2.Text;
                //txtTier3.Text = lblTier3.Text;

                btnSubmit.Text = "Update";
            }
        }
    }
}
    