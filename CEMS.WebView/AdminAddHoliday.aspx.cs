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
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;

public partial class AdminAddHoliday : System.Web.UI.Page
{
    AdminAddHolidayDTO adminAddHolidayDTO = new AdminAddHolidayDTO();
    IAdminAddHolidayPresenter adminAddHolidayPresenter = (new Resolver()).ResolverAdminAddHolidayPresenter();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            SetData();
            FillDropDown();
            HolidayCalendar();
        }
    }

    private void SetData()
    {

        Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
        lblPagetitle.Text = "Holiday Admin";
    }
    private void HolidayCalendar()
    {
        DataSet ds = adminAddHolidayPresenter.HCalendar();

        if (ds.Tables[0].Rows.Count > 0)
        {
            gvHolydayCalender.DataSource = ds;
            gvHolydayCalender.DataBind();

            gvHolydayCalender.UseAccessibleHeader = true;
            gvHolydayCalender.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
    }

    protected void btnAddHoliday_Click(object sender, EventArgs e)
    {
        if (btnAddHoliday.Text == "Submit")
        {
            try
            {
                if (txtHName.Text == "")
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Please Enter Holiday Name!!!!')", true);
                    uscMsgBox1.AddMessage("Please Enter Holiday Name!!!", uscMsgBox.enmMessageType.Attention);
                }
                //else if (txtHdate.Text == "")
                //{
                //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Please Enter Date!!!')", true);
                //}

                else if (ddlState.Text == "")
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Please Enter State!!!')", true);
                    uscMsgBox1.AddMessage("Please Enter State!!!", uscMsgBox.enmMessageType.Attention);
                }
                else if (txtFromDate.Text == "")
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Please Enter From date!!!')", true);
                    uscMsgBox1.AddMessage("Please Enter From date!!!", uscMsgBox.enmMessageType.Attention);
                }
                else if (txtToDate.Text == "")
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Please Enter To date!!!')", true);
                    uscMsgBox1.AddMessage("Please Enter End date!!!", uscMsgBox.enmMessageType.Attention);
                }

                else
                {
                    adminAddHolidayDTO.HolidayName = txtHName.Text;
                    adminAddHolidayDTO.HolidayDate = txtHdate.Text;
                    adminAddHolidayDTO.HolidayStates = ddlState.SelectedItem.Text;
                    adminAddHolidayDTO.FromDate = txtFromDate.Text;
                    adminAddHolidayDTO.ToDate = txtToDate.Text;
                    bool result = adminAddHolidayPresenter.AddNewHoliday(adminAddHolidayDTO);

                    if (result == true)
                    {
                        txtHName.Text = "";
                        txtHdate.Text = "";
                        //ddlHday.SelectedIndex = -1;
                        ddlState.SelectedIndex = -1;
                        txtFromDate.Text = "";
                        txtToDate.Text = "";
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Record has been added Successfully!!!')", true);
                        uscMsgBox1.AddMessage("Record has been added Successfully!!!", uscMsgBox.enmMessageType.Success);
                        HolidayCalendar();
                    }
                }

            }
            catch (Exception)
            {
                throw;
            }
        }
        else
        {
            try
            {
                adminAddHolidayDTO.HolidayName = txtHName.Text;
                adminAddHolidayDTO.HolidayDate = txtHdate.Text;
                adminAddHolidayDTO.HolidayStates = ddlState.SelectedItem.Text;
                adminAddHolidayDTO.HolidayID = txtHolidayID.Text;
                bool result = adminAddHolidayPresenter.UpdateHoliday(adminAddHolidayDTO);

                if (result == true)
                {

                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Data has been Updated successfully!!!!')", true);
                    uscMsgBox1.AddMessage("Data has been Updated successfully!!!", uscMsgBox.enmMessageType.Success);
                    ClearFields();
                    HolidayCalendar();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
 
    protected void gvHolydayCalender_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        hfchkEdit.Value = "1";
        btnActivate.Visible = true;
        btnDeactivate.Visible = true;
        //FillDropDown();
        //txtHolidayID.Visible = true;
        VisibleTrueControl();
        Control ctrl = e.CommandSource as Control;
        if (ctrl != null)
        {
            GridViewRow gv = ctrl.Parent.NamingContainer as GridViewRow;
            try
            {
               
                Label lblHolidayID = (Label)gv.FindControl("lblHoliday_ID");
                DataSet ds = new DataSet();
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@HolidayID", lblHolidayID.Text);
                param[1] = new SqlParameter("@Operation", "FillData");
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_AdminLeave_Web", param);

                txtHolidayID.Text = ds.Tables[0].Rows[0]["Holiday_ID"].ToString();
                txtHName.Text = ds.Tables[0].Rows[0]["Holiday_Name"].ToString();
                txtHdate.Text = ds.Tables[0].Rows[0]["Date"].ToString();
                txtFromDate.Text = ds.Tables[0].Rows[0]["FromDate"].ToString();
                txtToDate.Text = ds.Tables[0].Rows[0]["ToDate"].ToString();
                //ddlHday.SelectedItem.Text = ds.Tables[0].Rows[0]["Day"].ToString();
                ddlState.SelectedItem.Text = ds.Tables[0].Rows[0]["State"].ToString();
                btnAddHoliday.Text = "Update";
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        else
        {
            hfchkEdit.Value = "0";
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record is Deactivated You Can Not Edit It!!!')", true);
            uscMsgBox1.AddMessage("Record is Deactivated You Can Not Edit It!!!", uscMsgBox.enmMessageType.Info);
        }
    }

    private void FillDropDown()
    {
        DataSet ds = adminAddHolidayPresenter.FillDD();
        //SqlParameter[] param = new SqlParameter[1];
        //param[0] = new SqlParameter("@Operation", "FillStateDropDown");
        //ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_AdminLeave_Web", param);
        if (ds.Tables[0].Rows.Count > 0)
        {
            ddlState.DataSource = ds.Tables[0];
            ddlState.DataTextField = "state";
            ddlState.DataValueField = "state";
            ddlState.DataBind();

        }

        ddlState.Items.Insert(0, "Select");
    }

    private void VisibleTrueControl()
    {
        //btnUpdate.Visible = true;
        btnDelete.Visible = true;
        btnCancel.Visible = true;
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        //try
        //{
        //    adminAddHolidayDTO.HolidayName = txtHName.Text;
        //    adminAddHolidayDTO.HolidayDate = txtHdate.Text;
        //    adminAddHolidayDTO.HolidayStates = ddlState.SelectedItem.Text;
        //    adminAddHolidayDTO.HolidayID = txtHolidayID.Text;
        //    bool result = adminAddHolidayPresenter.UpdateHoliday(adminAddHolidayDTO);

        //    if (result == true)
        //    {

        //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Data has been Updated successfully!!!!')", true);

        //        ClearFields();
        //        HolidayCalendar();
        //    }
        //}
        //catch (Exception)
        //{
        //    throw;
        //}

    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        try
        {
            adminAddHolidayDTO.HolidayID = txtHolidayID.Text;
            bool result = adminAddHolidayPresenter.DeleteHoliday(adminAddHolidayDTO);
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@lblHolidayID", txtHolidayID.Text);
            param[1] = new SqlParameter("@Operation", "DeleteHoliday");
            int resultPPR = DBConnection.ExecuteNonQuery("proc_CEMSRevamp_DML_AdminLeave_Web", param);
            if (result == true)
            {
                //ShowSuccessToast("Data has been deleted successfully!!!!");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Data has been deleted successfully!!!!')", true);
                uscMsgBox1.AddMessage("Data has been deleted successfully!!!", uscMsgBox.enmMessageType.Success);
            }
            else
            {
                uscMsgBox1.AddMessage("Please select CheckBox!!!", uscMsgBox.enmMessageType.Attention);
            }
            //upRM.Update();
            ClearFields();
            HolidayCalendar();
        }
        catch (Exception)
        {
            throw;
        }
    }

    private void ClearFields()
    {
        txtHName.Text = "";
        txtHdate.Text = "";
        //ddlHday.SelectedIndex = -1;
        ddlState.SelectedIndex = -1;
        txtFromDate.Text = "";
        txtToDate.Text = "";
        txtHolidayID.Text = "";
        //btnUpdate.Visible = false;
        //btnDelete.Visible = false;
        //btnCancel.Visible = false;

    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        //VisibleFalseControl();
        txtHolidayID.Visible = false;
        ClearFields();
    }

    private void VisibleFalseControl()
    {
        //btnUpdate.Visible = false;
        btnDelete.Visible = false;
        btnCancel.Visible = false;
    }

    protected void btnActivate_Click(object sender, EventArgs e)
    {
        CheckBox chkbox = new CheckBox();
        int Rows = gvHolydayCalender.Rows.Count;
        string HolidayIDs = "";
        Label HolidayID = new Label();
        int RowIndex = 0;

        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvHolydayCalender.Rows[i].FindControl("chboxGrid");

            if (chkbox.Checked)
            {
                RowIndex = i;
                HolidayID = (Label)gvHolydayCalender.Rows[i].FindControl("lblHoliday_ID");
                HolidayIDs += HolidayID.Text + ",";
            }
        }
        if (HolidayIDs != "")
        {
            HolidayIDs = HolidayIDs.Remove(HolidayIDs.Length - 1, 1);
            adminAddHolidayDTO.HolidayID = HolidayIDs;
            adminAddHolidayDTO.status = true;
            bool flag = adminAddHolidayPresenter.ActivateDeactivate(adminAddHolidayDTO);
            if (flag == true)
            {
                hfchkEdit.Value = "0";
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                HolidayCalendar();
            }
        }
        else
        {
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
        }
        hfchkEdit.Value = "0";
        HolidayCalendar();

    }

    protected void btnDeactivate_Click(object sender, EventArgs e)
    {
        CheckBox chkbox = new CheckBox();
        int Rows = gvHolydayCalender.Rows.Count;
        string HolidayIDs = "";
        Label HolidayID = new Label();
        int RowIndex = 0;

        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvHolydayCalender.Rows[i].FindControl("chboxGrid");

            if (chkbox.Checked)
            {
                RowIndex = i;
                HolidayID = (Label)gvHolydayCalender.Rows[i].FindControl("lblHoliday_ID");
                HolidayIDs += HolidayID.Text + ",";
            }
        }
        if (HolidayIDs != "")
        {
            HolidayIDs = HolidayIDs.Remove(HolidayIDs.Length - 1, 1);
            adminAddHolidayDTO.HolidayID = HolidayIDs;
            adminAddHolidayDTO.status = false;
            bool flag = adminAddHolidayPresenter.ActivateDeactivate(adminAddHolidayDTO);
            if (flag == true)
            {
                hfchkEdit.Value = "0";
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                uscMsgBox1.AddMessage("Records Deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                HolidayCalendar();
            }
        }
        else
        {
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
            uscMsgBox1.AddMessage("No Record Selected!!!", uscMsgBox.enmMessageType.Attention);
        }
        hfchkEdit.Value = "0";
        HolidayCalendar();
    }
}