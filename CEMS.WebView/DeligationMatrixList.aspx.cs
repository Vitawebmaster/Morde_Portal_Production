using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using CEMS.DataAccess;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class DeligationMatrixList : System.Web.UI.Page
    {
        DeligationMatrixDTO deligationMatrixDTO = new DeligationMatrixDTO();
        DeligationMatrixDataAccess deligationMatrixDataAcces = new DeligationMatrixDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Deligation Matrix List";
                FillGrid();
            }
        }
        private void FillGrid()
        {

            try
            {
                DataSet ds1 = deligationMatrixDataAcces.FillDataInGrid();
                if (Common.IsValidDataSet(ds1))
                {
                    gvDeligationMaster.DataSource = ds1;
                    gvDeligationMaster.DataBind();
                    gvDeligationMaster.UseAccessibleHeader = true;
                    gvDeligationMaster.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void gvDeligationMaster_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();
            switch (e.CommandName)
            {
                case "Edit":
                    commandArgs = e.CommandArgument.ToString();
                    Response.Redirect("DeligationMatrix.aspx?id=" + commandArgs + "&CommandType=Edit");
                    break;
            }

            //hfchkEdit.Value = "1";
            //if (e.CommandName == "cmdEdit")
            //{
            //    int RowIndex = Convert.ToInt32(e.CommandArgument); ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowForm();", true);
            //    int pageSize = gvDeligationMaster.PageSize;
            //    int pageIndex = gvDeligationMaster.PageIndex;
            //    int pageAdder = pageSize * pageIndex;

            //    //UOMManager obj = new UOMManager();

            //    CheckBox chkbox = new CheckBox();
            //    int Rows = gvDeligationMaster.Rows.Count;
            //    //int RowIndex = 0;
            //    for (int i = 0; i < Rows; i++)
            //    {
            //        chkbox = (CheckBox)gvDeligationMaster.Rows[i].FindControl("chboxGrid");
            //        if (chkbox.Checked)
            //        {
            //            RowIndex = i;
            //        }
            //    }

            //    Label lblManagerID = (Label)gvDeligationMaster.Rows[RowIndex].FindControl("lblManagerID");
            //    // HiddenField hfReportID = (HiddenField)gvReport.Rows[RowIndex].FindControl("hfReportID");
            //    Label lblAssignManager = (Label)gvDeligationMaster.Rows[RowIndex].FindControl("lblAssignManager");
            //    Label lblUserID = (Label)gvDeligationMaster.Rows[RowIndex].FindControl("lblUserID");
            //    Label lblUserName = (Label)gvDeligationMaster.Rows[RowIndex].FindControl("lblUserName");
            //    //hfTransportId.Value = lblTransportTypeID.Text;
            //    txtAssignManager.Text = lblAssignManager.Text;
            //    txtUserName.Text = lblUserName.Text;
            //    btnAddNew.Text = "Update";
            //}

        }
        protected void btnActivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvDeligationMaster.Rows.Count;
            string IDs = "";

            int RowIndex = 0;

            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDeligationMaster.Rows[i].FindControl("chboxGrid");

                if (chkbox.Checked)
                {
                    RowIndex = i;
                    HiddenField DeligationId = (HiddenField)gvDeligationMaster.Rows[i].FindControl("hfDeligationID");
                    IDs += DeligationId.Value + ",";
                }
            }
            if (IDs != "")
            {
                IDs = IDs.Remove(IDs.Length - 1, 1);
                deligationMatrixDTO.DeligationID = IDs;
                deligationMatrixDTO.status = true;
                bool flag = deligationMatrixDataAcces.ActivateDeactivate(deligationMatrixDTO);
                if (flag == true)
                {
                    hfchkEdit.Value = "0";
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillGrid();
                }
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!", uscMsgBox.enmMessageType.Error);
            }
            hfchkEdit.Value = "0";
            FillGrid();
        }
        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            CheckBox chkbox = new CheckBox();
            int Rows = gvDeligationMaster.Rows.Count;
            string IDs = "";

            int RowIndex = 0;

            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvDeligationMaster.Rows[i].FindControl("chboxGrid");

                if (chkbox.Checked)
                {
                    RowIndex = i;
                    HiddenField DeligationId = (HiddenField)gvDeligationMaster.Rows[i].FindControl("hfDeligationID");
                    IDs += DeligationId.Value + ",";
                }
            }
            if (IDs != "")
            {
                IDs = IDs.Remove(IDs.Length - 1, 1);
                deligationMatrixDTO.DeligationID = IDs;
                deligationMatrixDTO.status = false;
                bool flag = deligationMatrixDataAcces.ActivateDeactivate(deligationMatrixDTO);
                if (flag == true)
                {
                    hfchkEdit.Value = "0";
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillGrid();
                }
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Error);
            }
            hfchkEdit.Value = "0";
            FillGrid();
        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("DeligationMatrix.aspx?");

        }

    }
}