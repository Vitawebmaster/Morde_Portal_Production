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
    public partial class TourLimits : System.Web.UI.Page
    {
        ITourLimtsPresenter tourLimtsPresenter = (new Resolver()).ResolverTourLimitsPresenter();
        TourLimitsDTO tourLimitsDTO = new TourLimitsDTO();

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Tour Limit";
                FillGrid();
                FillDataInDropdownTourLimits();
                FillTourType();
                FillTransportType();
                ModeOfTransportBind();


            }
        }

        private void ModeOfTransportBind()
        {
            DataSet ds = tourLimtsPresenter.ModeOfTransportBind();
            if (Common.IsValidDataSet(ds))
            {

                ddlModeOfTransport.DataSource = ds;
                ddlModeOfTransport.DataTextField = "ModeOfTransport";
                ddlModeOfTransport.DataValueField = "ModeOfTransportID";
                ddlModeOfTransport.DataBind();
            }
            else
            {
                ddlModeOfTransport.DataSource = null;
                ddlModeOfTransport.DataBind();

            }

            ddlModeOfTransport.Items.Insert(0, "Select");
        }

        private void FillTransportType()
        {
            DataSet ds = tourLimtsPresenter.FillTransportType();
            if (Common.IsValidDataSet(ds))
            {

                ddlTransportType.DataSource = ds;
                ddlTransportType.DataTextField = "TransportDes";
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
        protected void gvUOM_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTourLimits.PageIndex = e.NewPageIndex;
        }

        private void FillTourType()
        {
            DataSet ds = tourLimtsPresenter.FillTourType();
            if (Common.IsValidDataSet(ds))
            {

                ddlTourType.DataSource = ds;
                ddlTourType.DataTextField = "TourDescription";
                ddlTourType.DataValueField = "ID";
                ddlTourType.DataBind();

            }
            else
            {
                ddlTourType.DataSource = null;
                ddlTourType.DataBind();
            }
            ddlTourType.Items.Insert(0, "Select");
        }

        private void FillDataInDropdownTourLimits()
        {
            DataSet ds = tourLimtsPresenter.FillTourLimitsDropdown();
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
            ddlDesignation.Items.Insert(0, "Select");
        }

        private void FillGrid()

        {
            DataSet ds = tourLimtsPresenter.FillGrid();
            if (Common.IsValidDataSet(ds))
            {
                gvTourLimits.DataSource = ds;
                gvTourLimits.DataBind();
                gvTourLimits.UseAccessibleHeader = true;
                gvTourLimits.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            else
            {
                gvTourLimits.DataSource = null;
                gvTourLimits.DataBind();
            }
        }
        public void ClearData()
        {
            ddlDesignation.SelectedIndex = -1;
            txtDescription.Text = "";
            ddlTourType.SelectedIndex = -1;
            ddlTransportType.SelectedIndex = -1;
            txtDailyLimit.Text = "";
            ddlModeOfTransport.SelectedIndex = -1;

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            bool result;

            if (btnSubmit.Text == "Submit")
            {
                tourLimitsDTO.Designation = ddlDesignation.SelectedValue.ToString();
                tourLimitsDTO.Description = txtDescription.Text;
                tourLimitsDTO.TourType = ddlTourType.SelectedValue.ToString();
                tourLimitsDTO.TransportType = ddlTransportType.SelectedValue.ToString();
                tourLimitsDTO.ModeOfTransport = ddlModeOfTransport.SelectedValue.ToString();
                tourLimitsDTO.DailyLimit = txtDailyLimit.Text;
                result = tourLimtsPresenter.INSERTTourLimits(tourLimitsDTO);
                if (result == true)
                {
                    //ShowSuccessToast("Record Inserted Successfully")
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!!", uscMsgBox.enmMessageType.Success);
                    FillGrid();
                    ClearData();
                    hfchkEdit.Value = "0";
                }
                else
                {
                    //ShowUnSuccessTost("Oops some error occured");
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    FillGrid();
                    ClearData();

                }


            }

            else
            {
                tourLimitsDTO.ID = Session["Id"].ToString();
                tourLimitsDTO.Designation = ddlDesignation.SelectedValue;
                tourLimitsDTO.Description = txtDescription.Text;
                tourLimitsDTO.TourType = ddlTourType.SelectedValue;
                tourLimitsDTO.TransportType = ddlTransportType.SelectedValue;
                tourLimitsDTO.ModeOfTransport = ddlModeOfTransport.SelectedValue;
                tourLimitsDTO.DailyLimit = txtDailyLimit.Text;
                result = tourLimtsPresenter.UpdateTourLimits(tourLimitsDTO);
                if (result == true)
                {
                    ClearData();
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillGrid();
               
                    btnSubmit.Text = "Submit";
                    hfchkEdit.Value = "0";
                }
                else
                {
                    //ShowUnSuccessTost("Oops some error occured");
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    FillGrid();
                    ClearData();

                }
            }
        }


        protected void ddlDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillDataInTextControl(ddlDesignation.SelectedItem.Text);
        }

        private void FillDataInTextControl(string DesignationDescription)
        {
            tourLimitsDTO.Designation = DesignationDescription;
            //string DescriptionName= DesignationDescription
            DataSet ds = tourLimtsPresenter.GetDescription(tourLimitsDTO);
            if (Common.IsValidDataSet(ds))
            {
                txtDescription.Text = ds.Tables[0].Rows[0][0].ToString();
            }
            else
            {
                //ddlDistrict.DataSource = null;
                //ddlDistrict.DataBind();
            }

        }

        protected void gvTourLimits_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);
                int pageSize = gvTourLimits.PageSize;
                int pageIndex = gvTourLimits.PageIndex;
                int pageAdder = pageSize * pageIndex;
                //UOMManager obj = new UOMManager();
                CheckBox chkbox = new CheckBox();
                int Rows = gvTourLimits.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvTourLimits.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }
                Label lblID = (Label)gvTourLimits.Rows[RowIndex].FindControl("lblID");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblDesignationId = (Label)gvTourLimits.Rows[RowIndex].FindControl("DesignationID");
                Label lblDesignation = (Label)gvTourLimits.Rows[RowIndex].FindControl("lblDesignation");
                Label lblDescription = (Label)gvTourLimits.Rows[RowIndex].FindControl("lblDescription");
                HiddenField hfID = (HiddenField)gvTourLimits.Rows[RowIndex].FindControl("hfID");
                //Label lblTourType = (Label)gvTourLimits.Rows[RowIndex].FindControl("lblTourType");
                HiddenField hfTransportTypeID = (HiddenField)gvTourLimits.Rows[RowIndex].FindControl("hfTransportTypeID");
                //Label lblTransportType = (Label)gvTourLimits.Rows[RowIndex].FindControl("lblTransportType");
                HiddenField hfModeOfTransport = (HiddenField)gvTourLimits.Rows[RowIndex].FindControl("hfModeOfTransport");
                Label lblModeOfTransport = (Label)gvTourLimits.Rows[RowIndex].FindControl("lblModeOfTransport");
                Label lblDailyLimit = (Label)gvTourLimits.Rows[RowIndex].FindControl("lblDailyLimit");
                //  hfUserID.Value = lblID.Text;
                {
                    try
                    {
                        ddlDesignation.SelectedValue = lblDesignationId.Text;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    try
                    {
                        ddlTourType.SelectedValue = hfID.Value;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    try
                    {
                        ddlTransportType.SelectedValue = hfTransportTypeID.Value;
                    }
                    catch (Exception ex)
                    {
                        throw ex;

                    }
                    try
                    {
                        ddlModeOfTransport.SelectedValue = hfModeOfTransport.Value;
                        ddlModeOfTransport.SelectedItem.Text = lblModeOfTransport.Text;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
                tourLimitsDTO.ID = lblID.Text;
                Session["Id"] = lblID.Text;
                ddlDesignation.SelectedItem.Text = lblDesignation.Text;
                txtDescription.Text = lblDescription.Text;
                //ddlTourType.SelectedItem.Text = lblTourType.Text;
                //  ddlTransportType.SelectedItem.Text = lblTransportType.Text;
                txtDailyLimit.Text = lblDailyLimit.Text;
                btnSubmit.Text = "Update";
            }
        }
        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvTourLimits.Rows.Count;
            string ID = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvTourLimits.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvTourLimits.Rows[i].FindControl("lblID");
                    ID += lblID.Text + ",";

                }
            }

            if (ID != "")
            {

                ID = ID.Remove(ID.Length - 1, 1);
                tourLimitsDTO.ID = ID;
                tourLimitsDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, true);
                int flag = tourLimtsPresenter.ActivateDeactivate(tourLimitsDTO);
                if (flag == 1)
                {
                    //ShowSuccessToast("Records Activated successfully.");
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillGrid();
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

            //UOMManager obj = new UOMManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvTourLimits.Rows.Count;
            string ID = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvTourLimits.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvTourLimits.Rows[i].FindControl("lblID");
                    ID += lblID.Text + ",";

                }
            }

            if (ID != "")
            {
                ID = ID.Remove(ID.Length - 1, 1);
                tourLimitsDTO.ID = ID;
                tourLimitsDTO.status = false;
                int flag = tourLimtsPresenter.ActivateDeactivate(tourLimitsDTO);//ProductIDs, true
                if (flag == 1)
                {

                    FillGrid();
                    // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('deactivated Successfully')", true);
                    uscMsgBox1.AddMessage("Records Deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillGrid();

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
