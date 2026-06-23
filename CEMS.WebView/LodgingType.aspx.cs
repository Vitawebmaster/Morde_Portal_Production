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
    public partial class LodgingType : System.Web.UI.Page
    {
        ILodingTypePresenter lodingTypePresenter = (new Resolver()).ResolverLodingTypePresenter();
        LodingTypeDTO lodingTypeDTO = new LodingTypeDTO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Lodging Type";
                LodingType();
            }

        }

        private void LodingType()
        {
            DataSet ds = lodingTypePresenter.LodingType1();
            if (Common.IsValidDataSet(ds))
            {
                gvLodingType.DataSource = ds;
                gvLodingType.DataBind();
            }
            else
            {
                gvLodingType.DataSource = null;
                gvLodingType.DataBind();
            }

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {

                lodingTypeDTO.LodgingType = txtLodgingType.Text;
                //lodingTypeDTO.ownstay = txtownstay.Text;
                


                bool result =lodingTypePresenter.InsertLodgingType(lodingTypeDTO);
                if (result == true)
                {

                    //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
                    LodingType();
                    hfchkEdit.Value = "0";
                    ClearData();

                }
                else
                {
                    ClearData();
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    LodingType();

                }
            }
            else
            {

                lodingTypeDTO.LodgingTypeID = hfLodgingTypeId.Value;
                lodingTypeDTO.LodgingType = txtLodgingType.Text;
                //lodingTypeDTO.ownstay = txtownstay.Text;
                



                bool result = lodingTypePresenter.UpdateLodgingType(lodingTypeDTO);
                if (result == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    LodingType();
                    btnSubmit.Text = "Submit";
                    hfchkEdit.Value = "0";

                }
                else
                {
                    ClearData();
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    LodingType();


                }
            }

        }
        public void ClearData()
        {
            txtLodgingType.Text = "";
            //txtownstay.Text = "";

        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvLodingType.Rows.Count;
            string LodgingTypeID = "";
            Label lblLodgingTypeID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvLodingType.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblLodgingTypeID = (Label)gvLodingType.Rows[i].FindControl("lblLodgingTypeID");
                    LodgingTypeID += lblLodgingTypeID.Text + ",";

                }
            }

            if (LodgingTypeID != "")
            {
                LodgingTypeID = LodgingTypeID.Remove(LodgingTypeID.Length - 1, 1);
                lodingTypeDTO.LodgingTypeID = LodgingTypeID;
                lodingTypeDTO.status = true;

                bool flag = lodingTypePresenter.ActivateDeactivate(lodingTypeDTO);
                if (flag == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    LodingType();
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
            int Rows = gvLodingType.Rows.Count;
            string LodgingTypeID = "";
            Label lblLodgingTypeID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvLodingType.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblLodgingTypeID = (Label)gvLodingType.Rows[i].FindControl("lblLodgingTypeID");
                    LodgingTypeID += lblLodgingTypeID.Text + ",";

                }
            }

            if (LodgingTypeID != "")
            {
                LodgingTypeID = LodgingTypeID.Remove(LodgingTypeID.Length - 1, 1);
                lodingTypeDTO.LodgingTypeID = LodgingTypeID;
                lodingTypeDTO.status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = lodingTypePresenter.ActivateDeactivate(lodingTypeDTO);
                if (flag == true)
                {
                    ClearData();
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                    LodingType();

                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
            }



        }

        protected void gvLodingType_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvLodingType.PageSize;
                int pageIndex = gvLodingType.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvLodingType.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvLodingType.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }
                Label lblLodgingTypeId = (Label)gvLodingType.Rows[RowIndex].FindControl("lblLodgingTypeID");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblLodgingType = (Label)gvLodingType.Rows[RowIndex].FindControl("lblLodgingType");
                //Label lblownstay = (Label)gvLodingType.Rows[RowIndex].FindControl("lblownstay");
              

                hfLodgingTypeId.Value = lblLodgingTypeId.Text;
                txtLodgingType.Text = lblLodgingType.Text;
                //txtownstay.Text = lblownstay.Text;
               

                btnSubmit.Text = "Update";

            }
        }

    }
}
    