using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;
namespace CEMS.WebView
{
    public partial class ReasonMaster : System.Web.UI.Page
    {
        ReasonMasterDTO reasonmasterDTO = new ReasonMasterDTO();
        IReasonMasterPresenter reasonMasterPresenter = (new Resolver()).ResolverReasonMasterPresenter();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Reason Master";
                FillGrid();
            }
        }

        private void FillGrid()
        {

            //string ProdNo = txtSearchProd.Text;
            DataSet ds1 = new DataSet();
            try
            {

                ds1 = reasonMasterPresenter.GetReasonMasterDetails();
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    gvReasonMaster.DataSource = ds1;
                    gvReasonMaster.DataBind();
                    gvReasonMaster.UseAccessibleHeader = true;
                    gvReasonMaster.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvReasonMaster.DataSource = null;
                    gvReasonMaster.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            // hfchkEdit.Value = "0";
            //// ProductManager obj = new ProductManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvReasonMaster.Rows.Count;
            string ReasonIDs = "";
            Label lblReasonID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvReasonMaster.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblReasonID = (Label)gvReasonMaster.Rows[i].FindControl("lblReasonID");
                    ReasonIDs += lblReasonID.Text + ",";
                }
            }
            if (ReasonIDs != "")
            {
                ReasonIDs = ReasonIDs.Remove(ReasonIDs.Length - 1, 1);
                reasonmasterDTO.ReasonID = ReasonIDs;
                reasonmasterDTO.status = true;
                int flag = reasonMasterPresenter.ActivateDeactivate(reasonmasterDTO);//ProductIDs, true
                if (flag == 1)
                {

                    FillGrid();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Activated Successfully')", true);
                    uscMsgBox1.AddMessage("Activated Successfully", uscMsgBox.enmMessageType.Success);
                    FillGrid();

                }
            }
            else
            {

                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
            }

        }

        protected void btnDeActivate_Click(object sender, EventArgs e)
        {
            // hfchkEdit.Value = "0";
            //// ProductManager obj = new ProductManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvReasonMaster.Rows.Count;
            string ReasonIDs = "";
            Label lblReasonID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvReasonMaster.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblReasonID = (Label)gvReasonMaster.Rows[i].FindControl("lblReasonID");
                    ReasonIDs += lblReasonID.Text + ",";
                }
            }
            if (ReasonIDs != "")
            {
                ReasonIDs = ReasonIDs.Remove(ReasonIDs.Length - 1, 1);
                reasonmasterDTO.ReasonID = ReasonIDs;
                reasonmasterDTO.status = false;
                int flag = reasonMasterPresenter.ActivateDeactivate(reasonmasterDTO);//ProductIDs, true
                if (flag == 1)
                {

                    FillGrid();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Deactivated Successfully')", true);
                    uscMsgBox1.AddMessage("Deactivated Successfully", uscMsgBox.enmMessageType.Success);
                    FillGrid();

                }
            }
            else
            {

                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
                uscMsgBox1.AddMessage("No Record Selected", uscMsgBox.enmMessageType.Attention);
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            // hfchkEdit.Value = "0";
            //DealerMaster2Manager obj = new DealerMaster2Manager();
            if (btnSubmit.Text == "Submit")
            {
                reasonmasterDTO.ReasonCode = txtReasonCode.Text;
                reasonmasterDTO.ReasonName = txtReasonName.Text;


                bool result = reasonMasterPresenter.InsertReason(reasonmasterDTO);

                if (result == true)

                {

                    //   ShowSuccessToast("Record Inserted Successfully");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);

                    FillGrid();
                    hfchkEdit.Value = "0";
                    ClearData();

                }
                else
                {
                    //  ShowUnSuccessTost("Oops some error occured");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    ClearData();
                    FillGrid();
                }
            }

            else
            {
                //transportTypeDTO.TransportTypeID = hfUOMId.Value;
                reasonmasterDTO.ReasonID = hfReasonID.Value;
                reasonmasterDTO.ReasonCode = txtReasonCode.Text;
                reasonmasterDTO.ReasonName = txtReasonName.Text;
                //bool result = obj.UpdateUOM(hfUOMId.Value, txtUOMName.Text, txtUOMDescription.Text);
                bool result = reasonMasterPresenter.UpdateReasonMaster(reasonmasterDTO);
                if (result == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillGrid();
                  
                    btnSubmit.Text = "Submit";
                    hfchkEdit.Value = "0";



                    //upRM.Update();
                }
                else
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    FillGrid();


                }
            }
        }

        //protected void gvReasonMaster_RowEditing(object sender, GridViewEditEventArgs e)
        //{
        //    Label lblstatus = (Label)gvReasonMaster.Rows[e.NewEditIndex].FindControl("lblStateStatus");
        //    string status = lblstatus.Text;
        //    if (status != "Deactive")
        //    {
        //        hfchkEdit.Value = "1";
        //        gvReasonMaster.EditIndex = e.NewEditIndex;

        //        Label lblStateID = (Label)gvReasonMaster.Rows[e.NewEditIndex].FindControl("lblStateID");

        //        Label lblReasonName = (Label)gvReasonMaster.Rows[e.NewEditIndex].FindControl("lblStateName");
        //        hfReasonID.Value = lblStateID.Text;

        //        txtReasonCode.Text = lblRegionCode.Text;
        //        txtReasonName.Text = lblReasonName.Text;
        //        btnSubmit.Text = "Update";
        //    }
        //    else
        //    {
        //        hfchkEdit.Value = "0";
        //        //lblMessage.ForeColor = System.Drawing.Color.Red;
        //        //ShowUnSuccessTost("Record is Deactivated You Can Not Edit It!");
        //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record is Deactivated You Can Not Edit It!!!')", true);
        //    }
        //}
        private void ClearData()
        {
            txtReasonCode.Text = ""; ;
            txtReasonName.Text = ""; ;
            //  hfchkEdit.Value = "0";

        }

        protected void gvReasonMaster_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvReasonMaster.PageSize;
                int pageIndex = gvReasonMaster.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvReasonMaster.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvReasonMaster.Rows[i].FindControl("chkboxSelectAll");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblReasonID = (Label)gvReasonMaster.Rows[RowIndex].FindControl("lblReasonID");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblReasonName = (Label)gvReasonMaster.Rows[RowIndex].FindControl("lblReasonName");
                Label lblReasonCode = (Label)gvReasonMaster.Rows[RowIndex].FindControl("lblReasonCode");
                hfReasonID.Value = lblReasonID.Text;
                txtReasonCode.Text = lblReasonCode.Text;
                txtReasonName.Text = lblReasonName.Text;
                btnSubmit.Text = "Update";
            }
        }
    }
}