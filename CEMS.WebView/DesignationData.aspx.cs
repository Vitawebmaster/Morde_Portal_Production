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
    public partial class DesignationData : System.Web.UI.Page
    {
        IDesignationDataPresenter designationDataPresenter = (new Resolver()).ResolverIDesignationDataPresenter();
        DesignationDataDTO designationDataDTO = new DesignationDataDTO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                FillDataInGrid();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Designation Data";
            }

        }

        private void FillDataInGrid()
        {
            DataSet ds = designationDataPresenter.DesignationData();
            if (Common.IsValidDataSet(ds))
            {
                gvDesignationData.DataSource = ds;
                gvDesignationData.DataBind();
            }
            else
            {
                gvDesignationData.DataSource = null;
                gvDesignationData.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            bool result;

            designationDataDTO.Designation = txtDesignations.Text;
            designationDataDTO.Description = txtDescription.Text;

            if (btnSubmit.Text == "Submit")
            {
                designationDataDTO.Designation = txtDesignations.Text;
                designationDataDTO.Description = txtDescription.Text;
                result = designationDataPresenter.InsertDesignationData(designationDataDTO);
                if (result == true)
                {
                    //ShowSuccessToast("Record Inserted Successfully");
                    uscMsgBox1.AddMessage("Record Inserted Successfully", uscMsgBox.enmMessageType.Success);
                  //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    FillDataInGrid();
                    ClearData();
                    hfchkEdit.Value = "0";
                }
                else
                {
                    //ShowUnSuccessTost("Oops some error occured");
                    uscMsgBox1.AddMessage("Oops some error occured", uscMsgBox.enmMessageType.Error);
                   // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    FillDataInGrid();
                    ClearData();

                }
            }
            else
            {

                designationDataDTO.DesignationDataID = Session["DesignationID"].ToString();
                designationDataDTO.Designation = txtDesignations.Text;
                designationDataDTO.Description = txtDescription.Text;
                result = designationDataPresenter.UpdateDesignationData(designationDataDTO);
                if (result == true)
                {
                    //ShowSuccessToast("Record Inserted Successfully");
                    uscMsgBox1.AddMessage("Record Updated Successfully", uscMsgBox.enmMessageType.Success);
                 //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Updated Successfully!!!')", true);
                    FillDataInGrid();
                    ClearData();
                    btnSubmit.Text = "Submit";
                    hfchkEdit.Value = "0";
                }
                else
                {
                    //ShowUnSuccessTost("Oops some error occured");
                    uscMsgBox1.AddMessage("Oops some error occured", uscMsgBox.enmMessageType.Error);
               //     ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    FillDataInGrid();
                    ClearData();

                }
            }




        }
        public void ClearData()
        {
            txtDesignations.Text = "";
            txtDescription.Text = "";
            //ddlBuom.SelectedIndex = -1;
            // ddlAUOM.SelectedIndex = -1;
        }


        protected void gvUOM_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvDesignationData.PageIndex = e.NewPageIndex;
        }


        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvDesignationData.Rows.Count;
            string ID = "";
            Label lblDesignationID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDesignationData.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDesignationID = (Label)gvDesignationData.Rows[i].FindControl("lblDesignationID");
                    ID += lblDesignationID.Text + ",";

                }
            }

            if (ID != "")
            {

                ID = ID.Remove(ID.Length - 1, 1);
                designationDataDTO.DesignationDataID = ID;
                designationDataDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, true);
                bool flag = designationDataPresenter.ActivateDeactivate(designationDataDTO);
                if (flag == true)
                {
                    //ShowSuccessToast("Records Activated successfully.");
                    uscMsgBox1.AddMessage("Records Activated successfully", uscMsgBox.enmMessageType.Success);
                   // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    FillDataInGrid();
                    ClearData();
                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
               // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }



        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            //UOMManager obj = new UOMManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvDesignationData.Rows.Count;
            string ID = " ";
            Label lblDesignationID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDesignationData.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblDesignationID = (Label)gvDesignationData.Rows[i].FindControl("lblDesignationID");
                    ID += lblDesignationID.Text + ",";

                }
            }

            if (ID != "")
            {
                ID = ID.Remove(ID.Length - 1, 1);
                designationDataDTO.DesignationDataID = ID;
                designationDataDTO.status = false;

                bool flag = designationDataPresenter.ActivateDeactivate(designationDataDTO);
                if (flag == true)
                {
                    uscMsgBox1.AddMessage("Records deactivated successfully", uscMsgBox.enmMessageType.Success);
                 //   ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records deactivated successfully!!!')", true);
                    FillDataInGrid();
                    ClearData();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
                //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }

        }



        protected void gvDesignationData_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvDesignationData.PageSize;
                int pageIndex = gvDesignationData.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvDesignationData.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvDesignationData.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }


                Label lblDesignationID = (Label)gvDesignationData.Rows[RowIndex].FindControl("lblDesignationID");
                Session["DesignationID"] = lblDesignationID.Text;
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblDesignations = (Label)gvDesignationData.Rows[RowIndex].FindControl("lblDesignations");
                Label lblDescripiton = (Label)gvDesignationData.Rows[RowIndex].FindControl("lblDescripiton");
                ID = lblDesignationID.Text;
                txtDesignations.Text = lblDesignations.Text;
                txtDescription.Text = lblDescripiton.Text;
                btnSubmit.Text = "Update";
            }

        }
    }
}