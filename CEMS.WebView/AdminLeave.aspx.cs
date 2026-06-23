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
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Configuration;
using CEMS.WebView.UserControls;

public partial class AdminLeave : System.Web.UI.Page
{
    AdminLeaveDTO adminLeaveDTO = new AdminLeaveDTO();
    IAdminLeavePresenter adminLeavePresenter = (new Resolver()).ResolverAdminLeavePresenter();
    //public string lblHolidayID;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            SetData();
            FillGrid();
            //HolidayCalendar();
        }
    }

    private void SetData()
    {

        Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
        lblPagetitle.Text = "Leave Admin";
    }
    private void FillGrid()
    {
        DataSet ds = adminLeavePresenter.FillDataInGrid();
        if (ds.Tables[0].Rows.Count > 0)
        {
            gvAdminLeave.DataSource = ds.Tables[0];
            gvAdminLeave.DataBind();
            gvAdminLeave.UseAccessibleHeader = true;
            gvAdminLeave.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        else
        {
            gvAdminLeave.DataSource = null;
            gvAdminLeave.DataBind();
        }
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        if (Button1.Text == "Submit")
        {
            adminLeaveDTO.TypeOfLeave = txtTypeOfLeave.Text;
            adminLeaveDTO.TypeOfLeave = txtTypeOfLeave.Text;
            adminLeaveDTO.Description = txtDescription.Text;
            adminLeaveDTO.EligibleDays = txtEligibleDays.Text;
            DataSet ds = adminLeavePresenter.CheckData(adminLeaveDTO);

            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Type of leave " + txtTypeOfLeave.Text + " already exist!!!')", true);
                uscMsgBox1.AddMessage("Type of leave " + txtTypeOfLeave.Text + " already exist!!!", uscMsgBox.enmMessageType.Attention);
            }
            else
            {
                if (txtTypeOfLeave.Text == "")
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Please enter type of leave')", true);
                    uscMsgBox1.AddMessage("Please enter type of leave", uscMsgBox.enmMessageType.Attention);
                }
                else if (txtDescription.Text == "")
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Please enter Description!!!')", true);
                    uscMsgBox1.AddMessage("Please enter Description!!!", uscMsgBox.enmMessageType.Attention);
                }
                else if (txtEligibleDays.Text == "")
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Please enter Eligible Days!!!')", true);
                    uscMsgBox1.AddMessage("Please enter Eligible Days!!!", uscMsgBox.enmMessageType.Attention);
                }
                else
                {
                    try
                    {
                        bool result = adminLeavePresenter.AddAdminLeave(adminLeaveDTO);

                        if (result == true)
                        {
                            FillGrid();
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Leave " + txtTypeOfLeave.Text + " has been added successfully!!!')", true);
                            uscMsgBox1.AddMessage("Leave " + txtTypeOfLeave.Text + " has been added successfully!!!", uscMsgBox.enmMessageType.Success);
                            Clearfields();
                            //FillGrid();
                        }

                        else
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Opps Some Issue Occured!!!')", true);
                            uscMsgBox1.AddMessage("Opps Some Issue Occured!!!", uscMsgBox.enmMessageType.Error);
                        }
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
            }
        }
        else
        {
            try
            {
                adminLeaveDTO.LeaveTypeID = txtLeaveTypeID.Text;
                adminLeaveDTO.TypeOfLeave = txtTypeOfLeave.Text;
                adminLeaveDTO.Description = txtDescription.Text;
                adminLeaveDTO.EligibleDays = txtEligibleDays.Text;
                bool result = adminLeavePresenter.Update(adminLeaveDTO);

                if (result == true)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Data has been Updated successfully!!!!')", true);
                    uscMsgBox1.AddMessage("Data has been Updated successfully!!!", uscMsgBox.enmMessageType.Success);
                    ClearFields();
                    FillGrid();
                }
                else
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Please click on edit to Update required record!!!!')", true);
                    uscMsgBox1.AddMessage("Please click on edit to Update required record!!!", uscMsgBox.enmMessageType.Attention);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }


    private void Clearfields()
    {
        txtTypeOfLeave.Text = "";
        txtDescription.Text = "";
        txtEligibleDays.Text = "";
    }

    private void VisibleTrueControl()
    {
        //btnUpdate.Visible = true;
        //btnDelete.Visible = true;
        btnCancel.Visible = true;
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        //try
        //{
        //    adminLeaveDTO.LeaveTypeID = txtLeaveTypeID.Text;
        //    adminLeaveDTO.TypeOfLeave = txtTypeOfLeave.Text;
        //    adminLeaveDTO.Description = txtDescription.Text;
        //    bool result = adminLeavePresenter.Update(adminLeaveDTO);

        //    if (result == true)
        //    {
        //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Data has been Updated successfully!!!!')", true);
        //        ClearFields();
        //        FillGrid();
        //    }
        //    else
        //    {
        //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Please click on edit to Update required record!!!!')", true);
        //    }
        //}
        //catch (Exception)
        //{
        //    throw;
        //}
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
       
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        //VisibleFalseControl();
        txtLeaveTypeID.Visible = false;
        ClearFields();
    }


    private void VisibleFalseControl()
    {
      //  btnUpdate.Visible = false;
        //btnDelete.Visible = false;
        btnCancel.Visible = false;
        Button1.Visible = false;
    }


    private void ClearFields()
    {
        txtTypeOfLeave.Text = "";
        txtDescription.Text = "";
        txtLeaveTypeID.Text = "";
        txtEligibleDays.Text = "";
    }

    protected void gvAdminLeave_RowCommand(object sender, GridViewCommandEventArgs e)
    {
       // btnUpdate.Visible = true;
        btnActivate.Visible = true;
        btnDeactivate.Visible = true;
        hfchkEdit.Value = "1";
        //VisibleTrueControl();
        Control ctrl = e.CommandSource as Control;
        if (ctrl != null)
        {
            GridViewRow gv = ctrl.Parent.NamingContainer as GridViewRow;
            try
            {
                Label lblLeaveTypeID = (Label)gv.FindControl("lblLeaveTypeID");
                DataSet ds = new DataSet();
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@LeaveType_ID", lblLeaveTypeID.Text);
                param[1] = new SqlParameter("@Operation", "FillDa");
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_AdminLeave_Web", param);

                txtLeaveTypeID.Text = ds.Tables[0].Rows[0]["LeaveType_ID"].ToString();
                txtTypeOfLeave.Text = ds.Tables[0].Rows[0]["TypeOfLeave"].ToString();
                txtDescription.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                txtEligibleDays.Text = ds.Tables[0].Rows[0]["LeaveDays"].ToString();
                Button1.Text = "Update";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

    protected void lnkDelete_Click(object sender, EventArgs e)
    {
        CheckBox chkbox = new CheckBox();
        int Rows = gvAdminLeave.Rows.Count;
        string LeaeTypeIDs = "";
        Label LeaeTypeID = new Label();
        int RowIndex = 0;
        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvAdminLeave.Rows[i].FindControl("chboxGrid");
            if (chkbox.Checked == true)
            {
                RowIndex = i;
                LeaeTypeID = (Label)gvAdminLeave.Rows[i].FindControl("lblLeaveTypeID");
                LeaeTypeIDs = "" + LeaeTypeID.Text + " ";
                if (LeaeTypeIDs != "")
                {
                    adminLeaveDTO.LeaveTypeID = LeaeTypeIDs;
                    bool result = adminLeavePresenter.Delete(adminLeaveDTO);
                    LeaeTypeID.Text = "";
                    LeaeTypeIDs = "";
                }
            }

          
        }
        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Data has been deleted successfully!!!!')", true);
        uscMsgBox1.AddMessage("Data has been deleted successfully!!!!", uscMsgBox.enmMessageType.Success);
        ClearFields();
        FillGrid();
    }

    protected void btnActivate_Click(object sender, EventArgs e)
    {
        //  WareHouseManager objWarehouse = new WareHouseManager();
        CheckBox chkbox = new CheckBox();
        int Rows = gvAdminLeave.Rows.Count;
        string LeaveTypeIDs = "";
        Label lblLeaveTypeID = new Label();
        int RowIndex = 0;

        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvAdminLeave.Rows[i].FindControl("chboxGrid");

            if (chkbox.Checked)
            {
                RowIndex = i;
                lblLeaveTypeID = (Label)gvAdminLeave.Rows[i].FindControl("lblLeaveTypeID");
                LeaveTypeIDs += lblLeaveTypeID.Text + ",";
            }
        }
        if (LeaveTypeIDs != "")
        {
            LeaveTypeIDs = LeaveTypeIDs.Remove(LeaveTypeIDs.Length - 1, 1);
            adminLeaveDTO.lblLeaveTypeID = LeaveTypeIDs;
            adminLeaveDTO.status = true;
            bool flag = adminLeavePresenter.ActivateDeactivate(adminLeaveDTO);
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
            uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
        }
        hfchkEdit.Value = "0";
        FillGrid();
    }

    protected void btnDeactivate_Click(object sender, EventArgs e)
    {
        //  WareHouseManager objWarehouse = new WareHouseManager();
        CheckBox chkbox = new CheckBox();
        int Rows = gvAdminLeave.Rows.Count;
        string LeaveTypeIDs = "";
        Label lblLeaveTypeID = new Label();
        int RowIndex = 0;

        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvAdminLeave.Rows[i].FindControl("chboxGrid");

            if (chkbox.Checked)
            {
                RowIndex = i;
                lblLeaveTypeID = (Label)gvAdminLeave.Rows[i].FindControl("lblLeaveTypeID");
                LeaveTypeIDs += lblLeaveTypeID.Text + ",";
            }
        }
        if (LeaveTypeIDs != "")
        {
            LeaveTypeIDs = LeaveTypeIDs.Remove(LeaveTypeIDs.Length - 1, 1);
            adminLeaveDTO.lblLeaveTypeID = LeaveTypeIDs;
            adminLeaveDTO.status = false;
            bool flag = adminLeavePresenter.ActivateDeactivate(adminLeaveDTO);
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
            uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
        }
        hfchkEdit.Value = "0";
        FillGrid();
    }

    //protected void gvAdminLeave_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        //getting username from particular row
    //        string username = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LeaveType_ID"));
    //        LinkButton lnkbtnresult = (LinkButton)e.Row.FindControl("lnkdelete");
    //        //lnkbtnresult.Attributes.Add("onclick", "javascript:return ConfirmationBox('" + username + "')");
    //    }
    //}
}