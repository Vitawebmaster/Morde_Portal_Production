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
    public partial class FunctionalTeam : System.Web.UI.Page
    {
        IFunctionalTeamPresenter functionalTeamPresenter = (new Resolver()).ResolverFunctionalTeamPresenter();
        FunctionalTeamDTO functionalTeamDTO = new FunctionalTeamDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Functional Team";
                FillData();

            }

        }

        private void FillData()
        {
            DataSet ds = functionalTeamPresenter.FunctionalTeamDetails();
            if (Common.IsValidDataSet(ds))
            {
                gvFunctionalTeam.DataSource = ds;
                gvFunctionalTeam.DataBind();
                gvFunctionalTeam.UseAccessibleHeader = true;
                gvFunctionalTeam.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvFunctionalTeam.DataSource = null;
                gvFunctionalTeam.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                functionalTeamDTO.TeamType = txtTeamType.Text;
                bool result = functionalTeamPresenter.InsertFunctionalTeam(functionalTeamDTO);
                if (result == true)
                {

                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();
                    hfchkEdit.Value = "0";
                    ClearData();

                }
                else
                {

                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    FillData();
                    ClearData();
                    

                }
            }
            else
            {
                //transportTypeDTO.TransportTypeID = hfUOMId.Value;
                functionalTeamDTO.FunctionalTeamID = hfFunctinalId.Value;
                functionalTeamDTO.TeamType = txtTeamType.Text;
                bool result = functionalTeamPresenter.UpdateFunctionalTeam(functionalTeamDTO);
                if (result == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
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
                    uscMsgBox1.AddMessage("Oops some error occured!!!!", uscMsgBox.enmMessageType.Error);
                    FillData();


                }
            }


        }

        public void ClearData()
        {
            txtTeamType.Text = "";
            
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            hfchkEdit.Value = "0";
            CheckBox chkbox = new CheckBox();
            int Rows = gvFunctionalTeam.Rows.Count;
            string FunctionalId = "";
            Label lblFunctionalTeamID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvFunctionalTeam.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblFunctionalTeamID = (Label)gvFunctionalTeam.Rows[i].FindControl("lblFunctionalTeamID");
                    FunctionalId += lblFunctionalTeamID.Text + ",";

                }
            }

            if (FunctionalId != "")
            {
                FunctionalId = FunctionalId.Remove(FunctionalId.Length - 1, 1);
                functionalTeamDTO.FunctionalTeamID = FunctionalId;
                functionalTeamDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = functionalTeamPresenter.ActivateDeactivate(functionalTeamDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();

                }
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
            }


        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            hfchkEdit.Value = "0";
            CheckBox chkbox = new CheckBox();
            int Rows = gvFunctionalTeam.Rows.Count;
            string FunctionalId = "";
            Label lblFunctionalTeamID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvFunctionalTeam.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblFunctionalTeamID = (Label)gvFunctionalTeam.Rows[i].FindControl("lblFunctionalTeamID");
                    FunctionalId += lblFunctionalTeamID.Text + ",";

                }
            }

            if (FunctionalId != "")
            {
                FunctionalId = FunctionalId.Remove(FunctionalId.Length - 1, 1);
                functionalTeamDTO.FunctionalTeamID = FunctionalId;
                functionalTeamDTO.status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = functionalTeamPresenter.ActivateDeactivate(functionalTeamDTO);
                if (flag == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                        uscMsgBox1.AddMessage("Records Deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillData();

                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
            }

        }

        protected void gvFunctionalTeam_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvFunctionalTeam.PageSize;
                int pageIndex = gvFunctionalTeam.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvFunctionalTeam.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvFunctionalTeam.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblFunctionalTeamID = (Label)gvFunctionalTeam.Rows[RowIndex].FindControl("lblFunctionalTeamID");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblTeamType = (Label)gvFunctionalTeam.Rows[RowIndex].FindControl("lblTeamType");
               // Label lblTransportDes = (Label)gvTransportType.Rows[RowIndex].FindControl("lblTransportDes");
                hfFunctinalId.Value = lblFunctionalTeamID.Text;
                txtTeamType.Text = lblTeamType.Text;
               // txtDescription.Text = lblTransportDes.Text;
                btnSubmit.Text = "Update";
            }
        }
    }
}