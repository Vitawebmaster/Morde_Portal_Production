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
namespace CEMS.WebView
{
    public partial class UOMConversion : System.Web.UI.Page
    {
        IUOMConversionPresenter uOMConversionPresenter = (new Resolver()).ResolverUOMConversionPresenter();
        UOMConversionDTO uOMConversionDTO = new UOMConversionDTO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                FillAUOMdropdown();
                FillBUOMdropdown();
                FillGrid();
            }
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            
            CheckBox chkbox = new CheckBox();
            int Rows = gvUOMConversion.Rows.Count;
            string IDs = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvUOMConversion.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvUOMConversion.Rows[i].FindControl("lblID");
                    IDs += lblID.Text + ",";
                }
            }
            if (IDs != "")
            {
                IDs = IDs.Remove(IDs.Length - 1, 1);
                uOMConversionDTO.ID = IDs;
                uOMConversionDTO.status = true;
                int flag = uOMConversionPresenter.ActivateDeactivate(uOMConversionDTO);//ProductIDs, true
                if (flag == 1)
                {

                    FillGrid();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Activated Successfully')", true);
                    FillGrid();

                }
            }
            else
            {

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
            }

        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
          
            CheckBox chkbox = new CheckBox();
            int Rows = gvUOMConversion.Rows.Count;
            string IDs = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvUOMConversion.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvUOMConversion.Rows[i].FindControl("lblID");
                    IDs += lblID.Text + ",";
                }
            }
            if (IDs != "")
            {
                IDs = IDs.Remove(IDs.Length - 1, 1);
                uOMConversionDTO.ID = IDs;
                uOMConversionDTO.status = false;
                int flag = uOMConversionPresenter.ActivateDeactivate(uOMConversionDTO);
                if (flag == 1)
                {

                    FillGrid();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Deactivated Successfully')", true);
                    FillGrid();

                }
            }
            else
            {

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected')", true);
            }

        }

        private void FillGrid()
        {
            DataSet ds = uOMConversionPresenter.FillDataInGrid();
            if (Common.IsValidDataSet(ds))
            {
                gvUOMConversion.DataSource = ds;
                gvUOMConversion.DataBind();
                gvUOMConversion.UseAccessibleHeader = true;
                gvUOMConversion.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvUOMConversion.DataSource = null;
                gvUOMConversion.DataBind();
            }
        }

        private void FillBUOMdropdown()
        {
            DataSet ds = uOMConversionPresenter.FillDDBUOMdropdown();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlBuom.DataSource = ds.Tables[0];
                ddlBuom.DataTextField = "UOMName";
                ddlBuom.DataValueField = "UOMID";
                ddlBuom.DataBind();
            }
        }

        private void FillAUOMdropdown()
        {
            DataSet ds = uOMConversionPresenter.FillDD();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlAUOM.DataSource = ds.Tables[0];
                ddlAUOM.DataTextField = "UOMDescription";
                ddlAUOM.DataValueField = "UOMDescription";
                ddlAUOM.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (ddlBuom.SelectedItem.Text == "Select")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Plese Select B UOM!!!')", true);
            }
            else if (txtBUOMQty.Text == "")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter B UOM Qty!!!')", true);
            }
            else if (ddlAUOM.SelectedItem.Text == "Select")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Plese Select A UOM!!!')", true);
            }
            else if (txtAUOMQty.Text == "")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter A UOM Qty!!!')", true);
            }
            else
            {
                //bool result = obj.InsertUOM(txtUOMName.Text, txtUOMDescription.Text);
                uOMConversionDTO.BaseUOMQty = txtBUOMQty.Text;
                uOMConversionDTO.AltUOMqty = txtAUOMQty.Text;
                uOMConversionDTO.ddlBuom = ddlBuom.SelectedItem.Text;
                uOMConversionDTO.ddlAUOM = ddlAUOM.SelectedItem.Text;
                bool result = uOMConversionPresenter.InsertUOM(uOMConversionDTO);//txtUOMName.Text, txtUOMDescription.Text
                if (result == true)
                {
                    //ShowSuccessToast("Record Inserted Successfully");
                    ClearData();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    // FillGrid();
                }
                else
                {
                    //ShowUnSuccessTost("Oops some error occured");
                    ClearData();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    //  FillGrid();

                    //upRM.Update();
                }
            }

        }

        public void ClearData()
        {
            txtAUOMQty.Text = "";
            txtBUOMQty.Text = "";
            ddlBuom.SelectedIndex = -1;
            ddlAUOM.SelectedIndex = -1;
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearData();
            gvUOMConversion.DataSource = null;
            gvUOMConversion.DataBind();
        }


    }
}