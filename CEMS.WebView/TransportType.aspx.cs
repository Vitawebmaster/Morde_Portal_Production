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
    public partial class TransportType : System.Web.UI.Page
    {
        ITransportTypePresenter transportTypePresenter = (new Resolver()).ResolverTransportTypePresenter();
        TransportTypeDTO transportTypeDTO = new TransportTypeDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Transport Type";
                FillData();
            }

        }

        private void FillData()
        {
            DataSet ds = transportTypePresenter.TransportTypeDetails();
            if (Common.IsValidDataSet(ds))
            {
                gvTransportType.DataSource = ds;
                gvTransportType.DataBind();
                gvTransportType.UseAccessibleHeader = true;
                gvTransportType.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvTransportType.DataSource = null;
                gvTransportType.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                //bool result = obj.InsertUOM(txtUOMName.Text, txtUOMDescription.Text);
                transportTypeDTO.TransportType = txtType.Text;
                transportTypeDTO.TransportDes = txtDescription.Text;
                bool result = transportTypePresenter.InsertTransportType(transportTypeDTO);//txtType.Text, txtUOMDescription.Text
                if (result == true)
                {

                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();
                    hfchkEdit.Value = "0";
                    ClearData();

                }
                else
                {
                    ClearData();
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    FillData();

                }
            }
            else
            {
                //transportTypeDTO.TransportTypeID = hfUOMId.Value;
                transportTypeDTO.TransportTypeID = hfTransportId.Value;
                transportTypeDTO.TransportType = txtType.Text;
                transportTypeDTO.TransportDes = txtDescription.Text;
                //bool result = obj.UpdateUOM(hfUOMId.Value, txtUOMName.Text, txtUOMDescription.Text);
                bool result = transportTypePresenter.UpdateTransportType(transportTypeDTO);
                if (result == true)
                {
                    ClearData();
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();
                    btnSubmit.Text = "Submit";
                    hfchkEdit.Value = "0";

                    //upRM.Update();
                }
                else
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    FillData();


                }
            }
        }
        public void ClearData()
        {
            txtType.Text = "";
            txtDescription.Text = "";

            //chkboxSelectAll.Checked = false;

        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            //UOMManager obj = new UOMManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvTransportType.Rows.Count;
            string TransportID = "";
            Label lblTransportTypeID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvTransportType.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblTransportTypeID = (Label)gvTransportType.Rows[i].FindControl("lblTransportTypeID");
                    TransportID += lblTransportTypeID.Text + ",";

                }
            }

            if (TransportID != "")
            {
                TransportID = TransportID.Remove(TransportID.Length - 1, 1);
                transportTypeDTO.TransportTypeID = TransportID;
                transportTypeDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = transportTypePresenter.ActivateDeactivate(transportTypeDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Activated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();

                }
            }
            else
            {
                // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
            }

        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            //UOMManager obj = new UOMManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvTransportType.Rows.Count;
            string TransportID = "";
            Label lblTransportTypeID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvTransportType.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblTransportTypeID = (Label)gvTransportType.Rows[i].FindControl("lblTransportTypeID");
                    TransportID += lblTransportTypeID.Text + ",";

                }
            }

            if (TransportID != "")
            {
                TransportID = TransportID.Remove(TransportID.Length - 1, 1);
                transportTypeDTO.TransportTypeID = TransportID;
                transportTypeDTO.status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = transportTypePresenter.ActivateDeactivate(transportTypeDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();

                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
            }
        }

        protected void gvTransportType_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvTransportType.PageSize;
                int pageIndex = gvTransportType.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvTransportType.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvTransportType.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblTransportTypeID = (Label)gvTransportType.Rows[RowIndex].FindControl("lblTransportTypeID");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblTransportType = (Label)gvTransportType.Rows[RowIndex].FindControl("lblTransportType");
                Label lblTransportDes = (Label)gvTransportType.Rows[RowIndex].FindControl("lblTransportDes");
                hfTransportId.Value = lblTransportTypeID.Text;
                txtType.Text = lblTransportType.Text;
                txtDescription.Text = lblTransportDes.Text;
                btnSubmit.Text = "Update";
            }
        }
    }
}

