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
    public partial class LodgingLimits : System.Web.UI.Page
    {
        ILodgingLimitsPresenter lodgingLimitsPresenter = (new Resolver()).ResolverLodgingLimitsPresenter();
        LodgingLimitsDTO lodgingLimitsDTO = new LodgingLimitsDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack==true)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Lodging Limits";
                DesignationBind();
                LodgingTypeBind();
                CityTypeBind();
                LodgingLimitsBind();
                ClearData();
            }

        }

        private void LodgingLimitsBind()
        {
            DataSet ds = lodgingLimitsPresenter.LodgingLimitsBind();
            if (Common.IsValidDataSet(ds))
            {
                gvLodgingLimits.DataSource = ds;
                gvLodgingLimits.DataBind();
                gvLodgingLimits.UseAccessibleHeader = true;
                gvLodgingLimits.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            else
            {
                gvLodgingLimits.DataSource = null;
                gvLodgingLimits.DataBind();
            }
        }

        private void CityTypeBind()
        {
            DataSet ds = lodgingLimitsPresenter.CityTypeBind();
            if (Common.IsValidDataSet(ds))
            {
                ddlcitytype.DataSource = ds;
                ddlcitytype.DataTextField = "CityType";
                ddlcitytype.DataValueField = "CityTypeID";
                ddlcitytype.DataBind();
            }
            else
            {
                ddlcitytype.DataSource = null;
                ddlcitytype.DataBind();
            }
            ddlcitytype.Items.Insert(0, "Select");
        }

        private void LodgingTypeBind()
        {
            DataSet ds = lodgingLimitsPresenter.LodgingTypeBind();
            if (Common.IsValidDataSet(ds))
            {
              ddlLodgingType.DataSource = ds;
                ddlLodgingType.DataTextField = "LodgingType";
                ddlLodgingType.DataValueField = "LodgingTypeID";
                ddlLodgingType.DataBind();
            }
            else
            {
                ddlLodgingType.DataSource = null;
                ddlLodgingType.DataBind();
            }
            ddlLodgingType.Items.Insert(0, "Select");
        }

        private void DesignationBind()
        {
            DataSet ds = lodgingLimitsPresenter.DesignationBind();
            if (Common.IsValidDataSet(ds))
            {
               ddldesignation.DataSource = ds;
                ddldesignation.DataTextField = "Designations";
                ddldesignation.DataValueField = "DesignationID";
                ddldesignation.DataBind();
            }
            else
            {
                ddldesignation.DataSource = null;
                ddldesignation.DataBind();
            }
            ddldesignation.Items.Insert(0, "Select");
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            bool result;

            //tourLimitsDTO.Designation = ddlDesignation.SelectedValue.ToString();
            //tourLimitsDTO.Description = txtDescription.Text;
            //tourLimitsDTO.TourType = ddlTourType.SelectedValue.ToString();
            //tourLimitsDTO.TransportType = ddlTransportType.SelectedValue.ToString();
            //tourLimitsDTO.DailyLimit = txtDailyLimit.Text;

            if (btnSubmit.Text == "Submit")
            {
                lodgingLimitsDTO.Designation =ddldesignation.SelectedValue.ToString();
                lodgingLimitsDTO.LodgingType = ddlLodgingType.Text;
                lodgingLimitsDTO.CityType = ddlcitytype.SelectedValue.ToString();
                lodgingLimitsDTO.Limits = txtlimits.Text;

                result = lodgingLimitsPresenter.INSERTLodgingLimits(lodgingLimitsDTO);
                    
                if (result == true)
                {
                    //ShowSuccessToast("Record Inserted Successfully")
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
                    LodgingLimitsBind();
                   
                    hfchkEdit.Value = "0";
                    ClearData();
                }
                else
                {
                    //ShowUnSuccessTost("Oops some error occured");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    LodgingLimitsBind();
                    ClearData();

                }


            }

            else
            {
                lodgingLimitsDTO.LodgingLimitID = Session["LodgingLimitID"].ToString();
                lodgingLimitsDTO.Designation =ddldesignation.SelectedValue.ToString();
                lodgingLimitsDTO.LodgingType =ddlLodgingType.SelectedValue.ToString();
                lodgingLimitsDTO.CityType = ddlcitytype.SelectedValue.ToString();
                lodgingLimitsDTO.Limits = txtlimits.Text;
                //  tourLimitsDTO.DailyLimit = txtDailyLimit.Text;

                result = lodgingLimitsPresenter.UpdateLodgingLimits(lodgingLimitsDTO);
                if (result == true)
                {
                     ClearData();
                    //ShowSuccessToast("Record Inserted Successfully");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    LodgingLimitsBind();
                   
                    btnSubmit.Text = "Submit";
                    hfchkEdit.Value = "0";
                }
                else
                {
                    //ShowUnSuccessTost("Oops some error occured");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    LodgingLimitsBind();
                    ClearData();

                }
            }

        }
        public void ClearData()
        {
            txtlimits.Text = "";
            ddlcitytype.SelectedIndex = -1;
            ddldesignation.SelectedIndex = -1;
            ddlLodgingType.SelectedIndex = -1;
        }

        protected void gvLodgingLimits_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {

                int RowIndex = Convert.ToInt32(e.CommandArgument);

                int pageSize = gvLodgingLimits.PageSize;
                int pageIndex = gvLodgingLimits.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvLodgingLimits.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvLodgingLimits.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblLodgingLimitID = (Label)gvLodgingLimits.Rows[RowIndex].FindControl("lblLodgingLimitID");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
               Label lblDesignationId = (Label)gvLodgingLimits.Rows[RowIndex].FindControl("lblDesignationId");
                Label lblDesignation = (Label)gvLodgingLimits.Rows[RowIndex].FindControl("lblDesignation");

                Label lblCityType = (Label)gvLodgingLimits.Rows[RowIndex].FindControl("lblCityTypeId");
                Label  lblLodgingType = (Label)gvLodgingLimits.Rows[RowIndex].FindControl("lblLodgingTypeId");
                HiddenField hfLodgingLimitID = (HiddenField)gvLodgingLimits.Rows[RowIndex].FindControl("hfLodgingLimitID");
              
                Label lblLimits = (Label)gvLodgingLimits.Rows[RowIndex].FindControl("lblLimits");

                //  hfUserID.Value = lblID.Text;
                {
                    try
                    {
                        ddldesignation.SelectedValue = lblDesignationId.Text;


                    }
                    catch (Exception ex)
                    {
                        throw ex;

                    }
                    try
                    {
                        ddlLodgingType.SelectedValue = lblLodgingType.Text;
                    }

                    catch (Exception ex)
                    {
                        throw ex;

                    }

                    try
                    {
                        ddlcitytype.SelectedValue = lblCityType.Text;
                    }
                    catch (Exception ex)
                    {
                        throw ex;

                    }


                }

                lodgingLimitsDTO.LodgingLimitID = lblLodgingLimitID.Text;

                Session["LodgingLimitID"] = lblLodgingLimitID.Text;

              


                txtlimits.Text = lblLimits.Text;

                btnSubmit.Text = "Update";
            }
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvLodgingLimits.Rows.Count;
            string LodgingLimitID = "";
            Label lblLodgingLimitID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvLodgingLimits.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblLodgingLimitID = (Label)gvLodgingLimits.Rows[i].FindControl("lblLodgingLimitID");
                    LodgingLimitID += lblLodgingLimitID.Text + ",";

                }
            }

            if (LodgingLimitID != "")
            {

                LodgingLimitID = LodgingLimitID.Remove(LodgingLimitID.Length - 1, 1);
                lodgingLimitsDTO.LodgingLimitID = LodgingLimitID;
                lodgingLimitsDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, true);
                int flag = lodgingLimitsPresenter.ActivateDeactivate(lodgingLimitsDTO);
                if (flag == 1)
                {
                    //ShowSuccessToast("Records Activated successfully.");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Activated successfully!!!!", uscMsgBox.enmMessageType.Success);
                    LodgingLimitsBind();
                    ClearData();
                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
               // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
            }


        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvLodgingLimits.Rows.Count;
            string LodgingLimitID = "";
            Label lblLodgingLimitID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvLodgingLimits.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblLodgingLimitID = (Label)gvLodgingLimits.Rows[i].FindControl("lblLodgingLimitID");
                    LodgingLimitID += lblLodgingLimitID.Text + ",";

                }
            }

            if (LodgingLimitID != "")
            {
                LodgingLimitID = LodgingLimitID.Remove(LodgingLimitID.Length - 1, 1);
                lodgingLimitsDTO.LodgingLimitID = LodgingLimitID;
                lodgingLimitsDTO.status = false;
                int flag =lodgingLimitsPresenter.ActivateDeactivate(lodgingLimitsDTO);
                if (flag == 1)
                {

                    LodgingLimitsBind();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('deactivated Successfully')", true);
                    uscMsgBox1.AddMessage("Records Deactivated successfully!!!!", uscMsgBox.enmMessageType.Success);
                    LodgingLimitsBind();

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

       
