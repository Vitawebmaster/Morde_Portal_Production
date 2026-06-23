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
    public partial class FoodLimits : System.Web.UI.Page
    {
        IFoodLimitsPresenter foodLimitsPresenter = (new Resolver()).ResolverFoodLimitsPresenter();
        FoodLimitsDTO foodLimitsDTO = new FoodLimitsDTO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Food Limits";
                FoodLimit();
                DesignationBind();
            }
        }

        private void DesignationBind()
        {
            DataSet ds = foodLimitsPresenter.DesignationBind();
            if (Common.IsValidDataSet(ds))
            {
                ddlDesignation.DataSource = ds;
                ddlDesignation.DataTextField = "Designations";
                ddlDesignation.DataValueField = "DesignationID";
                ddlDesignation.DataBind();
            }
            else
            {
                ddlDesignation.DataSource = null;
                ddlDesignation.DataBind();
            }
           // ddlDesignation.Items.Insert(0, "Select");

        }

        private void FoodLimit()
        {
            DataSet ds = foodLimitsPresenter.FoodLimit();
            if (Common.IsValidDataSet(ds))
            {
                gvFoodLimit.DataSource = ds;
                gvFoodLimit.DataBind();
                gvFoodLimit.UseAccessibleHeader = true;
                gvFoodLimit.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            else
            {
                gvFoodLimit.DataSource = null;
                gvFoodLimit.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            bool result;
            if (btnSubmit.Text == "Submit")
            {
                foodLimitsDTO.Designation = ddlDesignation.SelectedValue.ToString();
                foodLimitsDTO.Limits = txtLimits.Text;

                result = foodLimitsPresenter.INSERTFoodLimits(foodLimitsDTO);

                if (result == true)
                {
                    //ShowSuccessToast("Record Inserted Successfully")

                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FoodLimit();

                    hfchkEdit.Value = "0";
                    ClearData();


                }
                else
                {
                    //ShowUnSuccessTost("Oops some error occured");
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    FoodLimit();
                    ClearData();

                }


            }

            else
            {
                foodLimitsDTO.FoodLimitID = Session["FoodLimitID"].ToString();
                foodLimitsDTO.Designation = ddlDesignation.SelectedValue.ToString();
                foodLimitsDTO.Limits = txtLimits.Text;


                result = foodLimitsPresenter.UpdateFoodLimits(foodLimitsDTO);
                if (result == true)
                {
                    ClearData();
                    //ShowSuccessToast("Record Inserted Successfully");
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FoodLimit();
                    FoodLimit();
                    
                    btnSubmit.Text = "Submit";
                    hfchkEdit.Value = "0";
                }
                else
                {
                    //ShowUnSuccessTost("Oops some error occured");
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    FoodLimit();
                    ClearData();

                }
            }

        }
        public void ClearData()
        {
            ddlDesignation.SelectedIndex = -1;
            txtLimits.Text = "";
        }

        protected void gvFoodLimit_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {

                int RowIndex = Convert.ToInt32(e.CommandArgument);

                int pageSize = gvFoodLimit.PageSize;
                int pageIndex = gvFoodLimit.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvFoodLimit.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvFoodLimit.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblFoodLimitID = (Label)gvFoodLimit.Rows[RowIndex].FindControl("lblFoodLimitID");

                Label lblDesignationId = (Label)gvFoodLimit.Rows[RowIndex].FindControl("lblDesignationId");
                Label lblLimits = (Label)gvFoodLimit.Rows[RowIndex].FindControl("lblLimits");

                HiddenField hfLodgingLimitID = (HiddenField)gvFoodLimit.Rows[RowIndex].FindControl("hfFoodLimitId");


                try
                {
                    ddlDesignation.SelectedValue = lblDesignationId.Text;


                }
                catch (Exception ex)
                {
                    throw ex;

                }




                foodLimitsDTO.FoodLimitID = lblFoodLimitID.Text;

                Session["FoodLimitID"] = lblFoodLimitID.Text;

               

                txtLimits.Text = lblLimits.Text;

                btnSubmit.Text = "Update";
            }


        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvFoodLimit.Rows.Count;
            string FoodLimitID = "";
            Label lblFoodLimitID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvFoodLimit.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblFoodLimitID = (Label)gvFoodLimit.Rows[i].FindControl("lblFoodLimitID");
                    FoodLimitID += lblFoodLimitID.Text + ",";

                }
            }

            if (FoodLimitID != "")
            {

                FoodLimitID = FoodLimitID.Remove(FoodLimitID.Length - 1, 1);
                foodLimitsDTO.FoodLimitID = FoodLimitID;
                foodLimitsDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, true);
                int flag = foodLimitsPresenter.ActivateDeactivate(foodLimitsDTO);
                if (flag == 1)
                {
                    //ShowSuccessToast("Records Activated successfully.");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FoodLimit();
                    ClearData();
                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("'No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
            }


        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvFoodLimit.Rows.Count;
            string FoodLimitID = "";
            Label lblFoodLimitID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvFoodLimit.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblFoodLimitID = (Label)gvFoodLimit.Rows[i].FindControl("lblFoodLimitID");
                    FoodLimitID += lblFoodLimitID.Text + ",";

                }
            }

            if (FoodLimitID != "")
            {
                FoodLimitID = FoodLimitID.Remove(FoodLimitID.Length - 1, 1);
                foodLimitsDTO.FoodLimitID = FoodLimitID;
                foodLimitsDTO.status = false;
                int flag = foodLimitsPresenter.ActivateDeactivate(foodLimitsDTO);
                if (flag == 1)
                {

                    FoodLimit();
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('deactivated Successfully')", true);
                    uscMsgBox1.AddMessage("Records Deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FoodLimit();
                }
            }
            else
            {

                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
            }

        }

    }
}


