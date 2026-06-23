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
    public partial class CityMaster : System.Web.UI.Page
    {
        ICityMasterPresenter cityMasterPresenter = (new Resolver()).ResolverCityMasterPresenter();
        CityMasterDTO cityMasterDTO = new CityMasterDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                SetData();
                FillCityData();
                FillStateDD();

            }

        }

        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "City Master";
        }

        private void FillStateDD()
        {
           
            DataSet ds = cityMasterPresenter.FillDropDownState();
            if (Common.IsValidDataSet(ds))
            {
                ddlState.DataSource = ds;
                ddlState.DataTextField = "State";
                ddlState.DataValueField = "Region_Code";
                ddlState.DataBind();
            }
            else
            {
                ddlState.DataSource = null;
                ddlState.DataBind();
            }
            //ddlState.Items.Insert(0,"Select");
        }

        private void FillCityData()
        {
            DataSet ds = cityMasterPresenter.CitySearchDetails();
            if (Common.IsValidDataSet(ds))
            {
                gvCity.DataSource = ds;
                gvCity.DataBind();
                gvCity.UseAccessibleHeader = true;
                gvCity.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvCity.DataSource = null;
                gvCity.DataBind();
            }
           // upRM.Update();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            hfchkEdit.Value = "0";
            //RegionManager objRegionManager = new RegionManager();
            if (btnSubmit.Text == "Submit")
            {
                cityMasterDTO.CityName = txtCityName.Text;
                cityMasterDTO.StateSAPID = txtStateSAPID.Text;
                cityMasterDTO.CityID = txtCityID.Text;
                cityMasterDTO.StateID= ddlState.SelectedValue.ToString();
                bool result = cityMasterPresenter.InsertCityDetails(cityMasterDTO);//txtRegionName.Text
                if (result == true)
                {
                    //ShowSuccessToast("Record Inserted Successfully");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!!", uscMsgBox.enmMessageType.Success);
                    ClearData();
                    FillCityData();
                    //upRM.Update();
                }
                else
                {
                    //ShowUnSuccessTost("Oops some error occured");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!", uscMsgBox.enmMessageType.Error);
                    ClearData();
                    FillCityData();
                    //upRM.Update();
                }
            }
            else
            {
                cityMasterDTO.Id = Session["ID"].ToString();
                cityMasterDTO.CityID = txtCityID.Text;
                cityMasterDTO.CityName = txtCityName.Text;
                cityMasterDTO.StateID = ddlState.SelectedValue.ToString();
                cityMasterDTO.StateSAPID = txtStateSAPID.Text;
                bool result = cityMasterPresenter.UpdateCityDetails(cityMasterDTO);//hfRegionID.Value, txtRegionName.Text
                if (result == true)
                {
                    //ShowSuccessToast("Record updated Successfully");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    ddlState.Items.Insert(0,"Select");
                    ClearData();
                    FillCityData();
                    //upRM.Update();
                }
                else
                {
                    //ShowUnSuccessTost("Oops some error occured");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!!", uscMsgBox.enmMessageType.Error);
                    //upRM.Update();
                }
            }
            ClearData();
            FillCityData();

        }

        private void ClearData()
        {
            txtCityName.Text = "";
            ddlState.SelectedIndex = -1;
            txtStateSAPID.Text = "";
            txtCityID.Text = "";
            //btnSubmit.Text = "Submit";
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            hfchkEdit.Value = "0";
            //RegionManager objRegionManager = new RegionManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvCity.Rows.Count;
            string CityId = "";
            Label lblId = new Label();
            int RowIndex = 0;

            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCity.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblId = (Label)gvCity.Rows[i].FindControl("lblId");
                    CityId += lblId.Text + ",";
                }
            }
            if (CityId != "")
            {
                CityId = CityId.Remove(CityId.Length - 1, 1);

                cityMasterDTO.Id = CityId;
                cityMasterDTO.status = true;
                bool flag = cityMasterPresenter.ActivateDeactivate(cityMasterDTO);
                if (flag == true)
                {
                    //ShowSuccessToast("Records activated successfully.");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records activated successfully!!", uscMsgBox.enmMessageType.Success);
                    FillCityData();
                    ClearData();
                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
            }
            FillCityData();
        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            hfchkEdit.Value = "0";
            //RegionManager objRegionManager = new RegionManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvCity.Rows.Count;
            string CityId = "";
            Label lblId = new Label();
            int RowIndex = 0;

            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCity.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblId = (Label)gvCity.Rows[i].FindControl("lblId");
                    CityId += lblId.Text + ",";
                }

            }
            if (CityId != "")
            {
                CityId = CityId.Remove(CityId.Length - 1, 1);

                cityMasterDTO.Id = CityId;
                cityMasterDTO.status = false;
                bool flag = cityMasterPresenter.ActivateDeactivate(cityMasterDTO);//RegionIds, false
                if (flag == true)
                {
                    //ShowSuccessToast("Records deactivated successfully.");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records deactivated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillCityData();
                    ClearData();
                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
            }
            FillCityData();

        }

        protected void gvCity_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvCity.PageSize;
                int pageIndex = gvCity.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvCity.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvCity.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                    Label id= (Label)gvCity.Rows[RowIndex].FindControl("lblId");
                    Session["ID"] = id.Text;
                    Label lblCityCode = (Label)gvCity.Rows[RowIndex].FindControl("lblCityCode");
                    // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                    Label lblCityName = (Label)gvCity.Rows[RowIndex].FindControl("lblCityName");
                    Label lblStateName = (Label)gvCity.Rows[RowIndex].FindControl("lblStateName");
                    Label lblRegionCode = (Label)gvCity.Rows[RowIndex].FindControl("lblRegionCode");

                    //Label lblStateStatus = (Label)gvCity.Rows[RowIndex].FindControl("lblStateStatus");
                    //hfCityId.Value = lblCityCode.Text;
                    txtCityName.Text = lblCityName.Text;
                    txtStateSAPID.Text = lblRegionCode.Text;
                    ddlState.SelectedItem.Text = lblStateName.Text;
                    txtCityID.Text = lblCityCode.Text;
                    // txtDescription.Text = lblTransportDes.Text;
                    btnSubmit.Text = "Update";
                    ddlState.SelectedIndex = -1;
                   
                }
               
            }
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            CheckRegionCode();
        }

        private void CheckRegionCode()
        {
            cityMasterDTO.StateID = ddlState.SelectedItem.Text;
            DataSet ds = cityMasterPresenter.CheckRegionCodeID(cityMasterDTO);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                txtStateSAPID.Text = ds.Tables[0].Rows[0]["Region_Code"].ToString();
            }
        }
    }
}