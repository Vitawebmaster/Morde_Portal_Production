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
    public partial class TourType : System.Web.UI.Page
    {

        ITourTypePresenter tourTypePresenter = (new Resolver()).ResolverITourTypePresenter();
        TourTypeDTO tourTypeDTO = new TourTypeDTO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Tour Type";
                gridlines();
            }

          
        }
        private void gridlines()
        {
            DataSet ds = tourTypePresenter.gridlines();
            if (Common.IsValidDataSet(ds))
            {
                gvCpcCust.DataSource = ds;
                gvCpcCust.DataBind();
            }
            else
            {
                gvCpcCust.DataSource = null;
                gvCpcCust.DataBind();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            bool result;

            tourTypeDTO.TourType = txtTourType.Text;
            tourTypeDTO.TourDescription = txtTourDescription.Text;
            Label lb = (Label)gvCpcCust.FindControl("");
            if (btnSubmit.Text == "Submit")
            {
                tourTypeDTO.TourType = txtTourType.Text;
                tourTypeDTO.TourDescription = txtTourDescription.Text;
                result = tourTypePresenter.INSERTTourType(tourTypeDTO);
                hfchkEdit.Value = "0";
                if (result == true)
                {
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    gridlines();
                    ClearData();
                }
                else
                {
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    gridlines();
                    ClearData();
                }

            }
            else
            {

                tourTypeDTO.ID = Session["ID"].ToString();
                tourTypeDTO.TourType = txtTourType.Text;
                tourTypeDTO.TourDescription = txtTourDescription.Text;
                result = tourTypePresenter.UpdateTourType(tourTypeDTO);
                hfchkEdit.Value = "0";
                if (result == true)
                {

                    ClearData();
                    uscMsgBox1.AddMessage("Record Updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Updated Successfully!!!')", true);
                    gridlines();
                    btnSubmit.Text = "Submit";
                    hfchkEdit.Value = "0";

                }
                else
                {
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    gridlines();
                    ClearData();
                }
            }
        }
        public void ClearData()
        {
            txtTourType.Text = "";
            txtTourDescription.Text = "";
            //ddlBuom.SelectedIndex = -1;
            // ddlAUOM.SelectedIndex = -1;
        }
        protected void gvUOM_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvCpcCust.PageIndex = e.NewPageIndex;
        }

               
        protected void gvCpcCust_RowCommand1(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
        {
            int RowIndex = Convert.ToInt32(e.CommandArgument);
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
            int pageSize = gvCpcCust.PageSize;
            int pageIndex = gvCpcCust.PageIndex;
            int pageAdder = pageSize * pageIndex;

            //UOMManager obj = new UOMManager();

            CheckBox chkbox = new CheckBox();
            int Rows = gvCpcCust.Rows.Count;
            //int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCpcCust.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                }
            }

            Label lblID = (Label)gvCpcCust.Rows[RowIndex].FindControl("lblID");
                Session["ID"] = lblID.Text;
            // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
            Label lblTourType = (Label)gvCpcCust.Rows[RowIndex].FindControl("lblTourType");
            Label lblTourDescription = (Label)gvCpcCust.Rows[RowIndex].FindControl("lblTourDescription");
            ID = lblID.Text;
            txtTourType.Text = lblTourType.Text;
            txtTourDescription.Text = lblTourDescription.Text;
            btnSubmit.Text = "Update";
        }


    }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvCpcCust.Rows.Count;
            string ID = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCpcCust.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvCpcCust.Rows[i].FindControl("lblID");
                    ID += lblID.Text + ",";

                }
            }

            if (ID != "")
            {

                ID = ID.Remove(ID.Length - 1, 1);
               tourTypeDTO.ID = ID;
                tourTypeDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UOMIds, true);
                bool flag = tourTypePresenter.ActivateDeactivate(tourTypeDTO);
                if (flag == true)
                {
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    gridlines();
                    ClearData();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }
        }

        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            //UOMManager obj = new UOMManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvCpcCust.Rows.Count;
            string ID = "";
            Label lblID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvCpcCust.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblID = (Label)gvCpcCust.Rows[i].FindControl("lblID");
                    ID += lblID.Text + ",";

                }
            }

            if (ID != "")
            {
                ID = ID.Remove(ID.Length - 1, 1);
                tourTypeDTO.ID = ID;
                tourTypeDTO.status = false;
               
                bool flag = tourTypePresenter.ActivateDeactivate(tourTypeDTO);
                if (flag == true)
                {
                    uscMsgBox1.AddMessage("Records deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records deactivated successfully!!!')", true);
                    gridlines();
                    ClearData();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            }

        }
    }

}

