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
    public partial class CityType : System.Web.UI.Page
    {
        ICityTypePresenter cityTypePresenter = (new Resolver()).ResolverCityTypePresenter();
        CityTypeDTO cityTypeDTO = new CityTypeDTO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                SetData();
                CityType1();
            }
        }

        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "City Type";
        }
        private void CityType1()
        {
            DataSet ds = cityTypePresenter.CityTypeDetails();
            if (Common.IsValidDataSet(ds))
            {
                gvCityType.DataSource = ds;
                gvCityType.DataBind();
            }
            else
            {
                gvCityType.DataSource = null;
                gvCityType.DataBind();
            }

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                
                cityTypeDTO.CityType = txtcitytype.Text;
                //cityTypeDTO.Tier1 = txtTier1.Text;
                //cityTypeDTO.Tier2 = txtTier2.Text;
                //cityTypeDTO.Tier3 = txtTier3.Text;

             
                bool result = cityTypePresenter.InsertCityType(cityTypeDTO);
                if (result == true)
                {

                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
                    CityType1();
                    hfchkEdit.Value = "0";
                    ClearData();

                }
                else
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    CityType1();

                }
            }
            else
            {
               
                cityTypeDTO.CityTypeID = hfCityTypeID.Value;
                cityTypeDTO.CityType = txtcitytype.Text;
                //cityTypeDTO.Tier1 = txtTier1.Text;
                //cityTypeDTO.Tier2 = txtTier2.Text;
                //cityTypeDTO.Tier3 = txtTier3.Text;


               
                bool result = cityTypePresenter.UpdateCityType(cityTypeDTO);
                if (result == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    CityType1();
                    btnSubmit.Text = "Submit";
                    hfchkEdit.Value = "0";

                }
                else
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    CityType1();

                }
            }
            
        }
        public void ClearData()
        {
            txtcitytype.Text = "";
            //txtTier1.Text = "";
            //txtTier2.Text = "";
            //txtTier3.Text = "";

        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvCityType.Rows.Count;
            string CityTypeID = "";
            Label lblCityTypeID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCityType.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblCityTypeID = (Label)gvCityType.Rows[i].FindControl("lblCityTypeID");
                    CityTypeID += lblCityTypeID.Text + ",";

                }
            }

            if (CityTypeID != "")
            {
                CityTypeID = CityTypeID.Remove(CityTypeID.Length - 1, 1);
               cityTypeDTO.CityTypeID = CityTypeID;
                cityTypeDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag = cityTypePresenter.ActivateDeactivate(cityTypeDTO);//TransportID, false
                if (flag == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    CityType1();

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
            int Rows =gvCityType.Rows.Count;
            string CityTypeID = "";
            Label lblCityTypeID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCityType.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblCityTypeID = (Label)gvCityType.Rows[i].FindControl("lblCityTypeID");
                    CityTypeID += lblCityTypeID.Text + ",";

                }
            }

            if (CityTypeID != "")
            {
                CityTypeID = CityTypeID.Remove(CityTypeID.Length - 1, 1);
                cityTypeDTO.CityTypeID = CityTypeID;
                cityTypeDTO.status = false;
                //bool flag = obj.ActivateDeactivate(UOMIds, false);
                bool flag =cityTypePresenter.ActivateDeactivate(cityTypeDTO);
                if (flag == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                    CityType1();

                }
            }
            else
            {
                //ShowUnSuccessTost("No Record Selected.");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
            }

        }

        protected void gvCityType_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
                int pageSize = gvCityType.PageSize;
                int pageIndex = gvCityType.PageIndex;
                int pageAdder = pageSize * pageIndex;

                //UOMManager obj = new UOMManager();

                CheckBox chkbox = new CheckBox();
                int Rows = gvCityType.Rows.Count;
                //int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvCityType.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblCityTypeID = (Label)gvCityType.Rows[RowIndex].FindControl("lblCityTypeID");
                // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
                Label lblcitytype = (Label)gvCityType.Rows[RowIndex].FindControl("lblcitytype");
                //Label lblTier1 = (Label)gvCityType.Rows[RowIndex].FindControl("lblTier1");
                //Label lblTier2 = (Label)gvCityType.Rows[RowIndex].FindControl("lblTier2");
                //Label lblTier3 = (Label)gvCityType.Rows[RowIndex].FindControl("lblTier3");
              
                hfCityTypeID.Value = lblCityTypeID.Text;
                txtcitytype.Text = lblcitytype.Text;
                //txtTier1.Text = lblTier1.Text;
                //txtTier2.Text = lblTier2.Text;
                //txtTier3.Text = lblTier3.Text;
                
                btnSubmit.Text = "update";
            }
        }
    }
}
   
