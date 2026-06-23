using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Security.Cryptography;
using System.Web.UI.HtmlControls;
using System.Data.OleDb;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System.IO;
using CEMS.Utility.BusinessComponentUtility;
using System.Configuration;
using CEMS.DataAccess;
//using OfficeOpenXml;
using CEMS.WebView.UserControls;
using OfficeOpenXml;

namespace CEMS.WebView
{
    public partial class UserMaster : System.Web.UI.Page
    {
        UserMasterDTO userMasterDTO = new UserMasterDTO();
        IUserMasterPresenter userMasterPresenter = (new Resolver()).ResolveUserMasterPresenter();
        UserMasterDataAccess umds = new UserMasterDataAccess();
        string strSearch = "";
        string SearchType = "";

        //public int UID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                SetPageName();
                SetData();
                StateBind();
                DesignationBind();
            }
        }

        private void SetPageName()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "User Master";
        }

        private void DesignationBind()
        {
            DataSet ds = userMasterPresenter.DesignationBind();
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

        private void StateBind()
        {

            DataSet ds = umds.GetState();
            if (Common.IsValidDataSet(ds))
            {
                ddlStateName.DataSource = ds;
                ddlStateName.DataTextField = "State";
                ddlStateName.DataValueField = "Region_Code";
                ddlStateName.DataBind();
            }
            else
            {
                ddlStateName.DataSource = null;
                ddlStateName.DataBind();
            }

        }

        private void RegionBind()
        {
            userMasterDTO.stateid = ddlStateName.SelectedValue.ToString();
            DataSet ds = umds.GetRegion(userMasterDTO);
            if (Common.IsValidDataSet(ds))
            {
                ddlRegion.DataSource = ds;
                ddlRegion.DataTextField = "RegionName";
                ddlRegion.DataValueField = "RegionID";
                ddlRegion.DataBind();
            }
            else
            {
                ddlRegion.DataSource = null;
                ddlRegion.DataBind();
            }

        }


        private void SetData()
        {

            FillUserGrid();
            FillDistributorDropDown();
            FillRoleDropDown();
            //FillPositionDropDown();
            FillFunctionalTeamDropDown();
        }
        private void FillFunctionalTeamDropDown()
        {
            DataSet ds = userMasterPresenter.GetFunctionalTeamDetails();
            if (Common.IsValidDataSet(ds))
            {
                ddlFunctionalTeam.DataSource = ds;
                ddlFunctionalTeam.DataTextField = "TeamType";
                ddlFunctionalTeam.DataValueField = "FunctionalTeamID";
                ddlFunctionalTeam.DataBind();
            }
            else
            {
                ddlFunctionalTeam.DataSource = null;
                ddlFunctionalTeam.DataBind();
            }
            //ddlFunctionalTeam.Items.Insert(0, "Select");
        }
        private void FillUserGrid()
        {
            //UserManager obj = new UserManager();
            //DataSet ds = obj.GetUserDetails();
            DataSet ds = userMasterPresenter.GetUserDetails();
            if (Common.IsValidDataSet(ds))
            {
                gvUser.DataSource = ds;
                gvUser.DataBind();
                gvUser.UseAccessibleHeader = true;
                gvUser.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvUser.DataSource = null;
                gvUser.DataBind();
            }
        }
        private void FillDistributorDropDown()
        {
            //UserManager obj = new UserManager();
            //DataSet ds = obj.GetDealers();

            DataSet ds = userMasterPresenter.GetDealers();
            if (Common.IsValidDataSet(ds))
            {
                ddlDealer.DataSource = ds;
                ddlDealer.DataTextField = "DealerName";
                ddlDealer.DataValueField = "DealerID";
                ddlDealer.DataBind();
            }
            else
            {
                ddlDealer.DataSource = null;
                ddlDealer.DataBind();
            }
            ddlDealer.Items.Insert(0, "Select");
        }
        private void FillRoleDropDown()
        {
            //UserManager objUserManager = new UserManager();
            //DataSet dsUserRoleIDDetails = objUserManager.GetRoleID();
            DataSet dsUserRoleIDDetails = userMasterPresenter.GetRoleID();
            if (Common.IsValidDataSet(dsUserRoleIDDetails))
            {
                ddlRoleName.Items.Clear();
                ddlRoleName.DataSource = dsUserRoleIDDetails;
                ddlRoleName.DataTextField = "RoleName";
                ddlRoleName.DataValueField = "RoleID";
                ddlRoleName.DataBind();
            }
            else
            {
                ddlRoleName.Items.Clear();
                ddlRoleName.DataSource = null;
                ddlRoleName.DataBind();
            }
            //  ddlRoleName.Items.Insert(0, "Select");
        }
        //private void FillPositionDropDown()
        //{
        //    //UserManager objUserManager = new UserManager();
        //    //DataSet dsUserRoleIDDetails = objUserManager.GetPosition();
        //    DataSet dsUserRoleIDDetails = userMasterPresenter.GetPosition();
        //    if (Common.IsValidDataSet(dsUserRoleIDDetails))
        //    {
        //        //ddlPosition.Items.Clear();
        //        ddlPosition.DataSource = dsUserRoleIDDetails;
        //        ddlPosition.DataTextField = "Position";
        //        ddlPosition.DataValueField = "PositionID";
        //        ddlPosition.DataBind();
        //    }
        //    else
        //    {
        //        ////ddlPosition.Items.Clear();
        //        ddlPosition.DataSource = null;
        //        ddlPosition.DataBind();
        //    }
        //    ddlPosition.Items.Insert(0, "Select");
        //}

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //hfChkEdit.Value = "0";

            //UserManager objUserManager = new UserManager();

            string Roles = "";

            if (btnSubmit.Text == "Submit")
            {
                if (txtPassword.Text == "")
                {
                    txtPassword.Text = Guid.NewGuid().ToString().Substring(0, 6);
                }
                bool result = false;
                Roles = ddlRoleName.SelectedValue;
                userMasterDTO.RoleID = Roles;
                userMasterDTO.Name = txtName.Text;
                userMasterDTO.Email = txtEmail.Text;
                userMasterDTO.PhoneNo = txtPhoneNo.Text;
                userMasterDTO.Location = txtLocation.Text;
                userMasterDTO.DOB = txtDOB.Text;
                userMasterDTO.Gender = int.Parse(rblGender.SelectedItem.Value);
                userMasterDTO.Password = Crypts.Encrypt(txtPassword.Text);
                userMasterDTO.EmployeeID = txtEmployeeID.Text;
                userMasterDTO.DealerID = ddlDealer.SelectedValue;
                userMasterDTO.Designations = ddlDesignation.SelectedValue;
                userMasterDTO.FunctionalTeamID = ddlFunctionalTeam.SelectedValue;
                userMasterDTO.stateid = ddlStateName.SelectedValue;
                userMasterDTO.RegionID = ddlRegion.SelectedValue;

                //  userMasterDTO.

                result = userMasterPresenter.InsertUserDetails(userMasterDTO);


                if (result == true)
                {

                    //FillUserGrid();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillUserGrid();
                    hfchkEdit.Value = "0";
                    ClearData();

                }
                else
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    ClearData();
                    FillUserGrid();
                }
            }
            //else
            //{
            //    string Password = "";

            //    if (txtPassword.Text != "")
            //    {
            //        Password = txtPassword.Text;

            //    //if (txtPassword.Text != "")
            //   // {
            //        Roles = ddlRoleName.SelectedValue.ToString();
            //        //bool result = objUserManager.UpdateUserDetails();
            //        userMasterDTO.UserID = hfUserID.Value;
            //        userMasterDTO.RoleID = Roles;
            //        userMasterDTO.Name = txtName.Text;
            //        userMasterDTO.Email = txtEmail.Text;
            //        userMasterDTO.PhoneNo = txtPhoneNo.Text;
            //        userMasterDTO.Location = txtLocation.Text;
            //        userMasterDTO.DOB = txtDOB.Text;
            //        userMasterDTO.Gender = int.Parse(rblGender.SelectedItem.Value);
            //        userMasterDTO.Password = Crypts.Encrypt(txtPassword.Text);
            //        userMasterDTO.EmployeeID = txtEmployeeID.Text;
            //        userMasterDTO.DealerID = ddlDealer.SelectedValue;
            //        userMasterDTO.Designations = ddlDesignation.SelectedValue;
            //        userMasterDTO.FunctionalTeamID = ddlFunctionalTeam.SelectedValue;
            //        bool result = userMasterPresenter.UpdateUserDetails(userMasterDTO);
            //        //hfUserID.Value, Roles, txtName.Text, txtEmail.Text, txtPhoneNo.Text, txtLocation.Text, txtDOB.Text, int.Parse(rblGender.SelectedItem.Value), Crypts.Encrypt(txtPassword.Text), txtEmployeeID.Text, "", "", "", ddlDealer.SelectedValue, ddlPosition.SelectedValue
            //        if (result == true)
            //        {
            //            ClearData();
            //            hfchkEdit.Value = "0";
            //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
            //        }



            //        else
            //        {
            //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
            //        }
            //        FillUserGrid();
            //    }
            else
            {
                string Password = "";

                if (txtPassword.Text != "")
                {
                    Password = txtPassword.Text;
                }
                else
                {
                    Password = lblPassword.Text;
                }
                Roles = ddlRoleName.SelectedValue;
                userMasterDTO.UserID = hfUserID.Value;
                userMasterDTO.RoleID = Roles;
                userMasterDTO.Name = txtName.Text;
                userMasterDTO.Email = txtEmail.Text;
                userMasterDTO.PhoneNo = txtPhoneNo.Text;
                userMasterDTO.Location = txtLocation.Text;
                userMasterDTO.DOB = txtDOB.Text;
                userMasterDTO.Gender = int.Parse(rblGender.SelectedItem.Value);
                userMasterDTO.Password = Crypts.Encrypt(Password);
                userMasterDTO.EmployeeID = txtEmployeeID.Text;
                userMasterDTO.DealerID = ddlDealer.SelectedValue;
                userMasterDTO.Designations = ddlDesignation.SelectedValue;
                userMasterDTO.FunctionalTeamID = ddlFunctionalTeam.SelectedValue;
                userMasterDTO.stateid = ddlStateName.SelectedValue;
                userMasterDTO.RegionID = ddlRegion.SelectedValue;
                //bool result = objUserManager.UpdateUserDetails(hfUserID.Value, Roles, txtName.Text, txtEmail.Text, txtPhoneNo.Text, txtLocation.Text, txtDOB.Text, int.Parse(rblGender.SelectedItem.Value), Crypts.Encrypt(lblPassword.Text), txtEmployeeID.Text, "", "", "", ddlDealer.SelectedValue, ddlPosition.SelectedValue);
                bool result = userMasterPresenter.UpdateUserDetails(userMasterDTO);
                if (result == true)
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillUserGrid();
                    btnSubmit.Text = "Submit";
                    hfchkEdit.Value = "0";

                }
                else
                {
                    ClearData();
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    FillUserGrid();
                    //btnSubmit.Text = "Submit";
                    //hfchkEdit.Value = "0";
                }
            }

        }

        //}
        public void ClearData()
        {
            txtEmployeeID.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            txtPhoneNo.Text = "";
            ddlDealer.SelectedIndex = 0;
            txtLocation.Text = "";
            ddlRoleName.SelectedIndex = 0;
            txtPassword.Text = "";
            txtDOB.Text = "";
            chkboxSelectAll.Checked = false;
            ddlDesignation.SelectedIndex = -1;
            ddlFunctionalTeam.SelectedIndex = -1;
            lblPassword.Text = "";
            rblGender.SelectedIndex = -1;
            ddlRegion.SelectedIndex = -1;
            ddlStateName.SelectedIndex = -1;


        }
        protected void btnActivate_Click(object sender, EventArgs e)
        {
            //UserManager obj = new UserManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvUser.Rows.Count;
            string UserIds = "";
            Label lblUserID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvUser.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblUserID = (Label)gvUser.Rows[i].FindControl("lblUserID");
                    UserIds += lblUserID.Text + ",";
                }
            }

            if (UserIds != "")
            {

                UserIds = UserIds.Remove(UserIds.Length - 1, 1);
                userMasterDTO.UserID = UserIds;
                userMasterDTO.status = true;
                //bool flag = obj.ActivateDeactivate(UserIds, true);
                bool flag = userMasterPresenter.ActivateDeactivate(userMasterDTO);
                if (flag == true)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Activated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillUserGrid();
                    ClearData();
                    // hfchkEdit.Value = "0";
                }
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected.!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected.!!!", uscMsgBox.enmMessageType.Error);
            }
        }
        protected void btnDeactivate_Click(object sender, EventArgs e)
        {
            //UserManager obj = new UserManager();
            CheckBox chkbox = new CheckBox();
            int Rows = gvUser.Rows.Count;
            string UserIds = "";
            Label lblUserID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvUser.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    lblUserID = (Label)gvUser.Rows[i].FindControl("lblUserID");
                    UserIds += lblUserID.Text + ",";

                }
            }

            if (UserIds != "")
            {
                UserIds = UserIds.Remove(UserIds.Length - 1, 1);
                userMasterDTO.UserID = UserIds;
                //bool flag = obj.ActivateDeactivate(UserIds, false);
                bool flag = userMasterPresenter.ActivateDeactivate(userMasterDTO);//UserIds, false
                if (flag == true)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
                    uscMsgBox1.AddMessage("Records Deactivated successfully!!!", uscMsgBox.enmMessageType.Success);
                    FillUserGrid();
                    ClearData();

                }
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected.!!!')", true);
                uscMsgBox1.AddMessage("No Record Selected.!!!", uscMsgBox.enmMessageType.Error);
            }
        }
        protected void gvUser_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                

                int RowIndex = Convert.ToInt32(e.CommandArgument);
                Label lblUserID = (Label)gvUser.Rows[RowIndex].FindControl("lblUserID");
                HiddenField hfRoleID = (HiddenField)gvUser.Rows[RowIndex].FindControl("hfRoleID");
                HiddenField hfDealerID = (HiddenField)gvUser.Rows[RowIndex].FindControl("hfDealerID");
                Label lblRoleName = (Label)gvUser.Rows[RowIndex].FindControl("lblRoleName");
                //RadioButton rbl = (RadioButton)gvUser.Rows[RowIndex].FindControl("lblGender");
                HiddenField hfFunctionalTeamID = (HiddenField)gvUser.Rows[RowIndex].FindControl("hfFunctionalTeamID");
                HiddenField hfDesignationID = (HiddenField)gvUser.Rows[RowIndex].FindControl("hfDesignationID");
                HiddenField hfregion = (HiddenField)gvUser.Rows[RowIndex].FindControl("hfregion");
                HiddenField hfstate = (HiddenField)gvUser.Rows[RowIndex].FindControl("hfstate");
                //lblPassword.Text = Crypts.Decrypt(hfPassword.Value);
                HiddenField hfPassword = (HiddenField)gvUser.Rows[RowIndex].FindControl("hfPassword");
                rfvPassword.Enabled = false;
                Label lblName = (Label)gvUser.Rows[RowIndex].FindControl("lblName");
                Label lblEmail = (Label)gvUser.Rows[RowIndex].FindControl("lblEmail");
                Label lblPhone = (Label)gvUser.Rows[RowIndex].FindControl("lblPhoneNo");
                Label Gender = (Label)gvUser.Rows[RowIndex].FindControl("lblGender");
                Label Location = (Label)gvUser.Rows[RowIndex].FindControl("lblLocation");
                Label lblRoleID = (Label)gvUser.Rows[RowIndex].FindControl("lblRole");
                Label lblEmployeeID = (Label)gvUser.Rows[RowIndex].FindControl("lblEmployeeID");
                Label DesignationID = (Label)gvUser.Rows[RowIndex].FindControl("lblDesignations");
                Label FuctionalTeam = (Label)gvUser.Rows[RowIndex].FindControl("lblFunctionalTeam");
                //Label Designation = (Label)gvUser.Rows[RowIndex].FindControl("ddlDealer");
                //Label FuctionalTeam = (Label)gvUser.Rows[RowIndex].FindControl("ddlFunctionalTeam");
                hfUserID.Value = lblUserID.Text;
                try
                {
                    //ddlRegion.SelectedValue = hfRegionID.Value;
                    //FillZoneDropDown(ddlRegion.SelectedValue.ToString());

                    //ddlZone.SelectedValue = hfZoneID.Value;
                    //FillNodeDropDown(ddlZone.SelectedValue.ToString());

                    //ddlNode.SelectedValue = hfNodeID.Value;
                    if (hfDealerID.Value == "")
                    {
                        hfDealerID.Value = "0";
                    }
                    ddlDealer.SelectedValue = hfDealerID.Value;
                }
                catch (Exception)
                { }

                txtName.Text = lblName.Text;
                txtEmail.Text = lblEmail.Text;
                txtPhoneNo.Text = lblPhone.Text;
                try
                {
                    if(hfstate.Value=="")
                    {
                        hfstate.Value = "0";
                    }
                    ddlStateName.SelectedValue = hfstate.Value;
                }
                catch
                {
                    throw;
                }
                RegionBind();
                try
                {
                    if (hfregion.Value == "")
                    {
                        hfregion.Value = "0";
                    }
                    ddlRegion.SelectedValue = hfregion.Value;
                }
                catch
                {

                }
               
                try
                {
                    if (Gender.Text == "Male")
                    {
                        rblGender.SelectedValue = "1";
                    }
                    if (Gender.Text == "Female")
                    {
                        rblGender.SelectedValue = "0";
                    }
                }
                catch
                {

                }
                //txtLocation.Text = Location.Text;
                txtEmployeeID.Text = lblEmployeeID.Text;
                txtLocation.Text = Location.Text;
                //rblGender.SelectedValue = rbl.Text;
                if (hfPassword.Value != "")
                {
                    lblPassword.Text = CEMS.Utility.BusinessComponentUtility.Crypts.Decrypt(hfPassword.Value);
                    txtPassword.Text = CEMS.Utility.BusinessComponentUtility.Crypts.Decrypt(hfPassword.Value);
                    txtPassword.TextMode = TextBoxMode.Password;

                }
                // string[] RoleIDs = lblRoleName.Text.Split(',');

                try
                {
                    if (hfDesignationID.Value == "")
                    {
                        hfDesignationID.Value = "0";
                    }
                    if (hfFunctionalTeamID.Value == "")
                    {
                        hfFunctionalTeamID.Value = "0";
                    }
                    if (hfRoleID.Value == "")
                    {
                        hfRoleID.Value = "0";
                    }
                    ddlDesignation.SelectedValue = hfDesignationID.Value;

                    ddlRoleName.SelectedValue = hfRoleID.Value;
                }

                catch
                {
                    throw;
                }
                try
                {
                    ddlFunctionalTeam.SelectedValue = hfFunctionalTeamID.Value;

                }
                catch
                {

                }
                btnSubmit.Text = "Update";

            }
        }
        protected void btnreset_Click(object sender, EventArgs e)
        {
            //ClientScript.RegisterStartupScript(this.GetType(), "", "$('.table').stop().slideToggle();", true);
            //hfChkEdit.Value = "0";
            //UserManager objUserManager = new UserManager();

            CheckBox chkbox = new CheckBox();
            bool result = false;
            int Rows = gvUser.Rows.Count;
            int RowIndex = 0;
            {
                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvUser.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }
                Label lblUserID = (Label)gvUser.Rows[RowIndex].FindControl("lblUserID");

                //result = objUserManager.ResetDevice(lblUserID.Text);
                result = userMasterPresenter.ResetDevice(userMasterDTO);//lblUserID.Text
                if (result == true)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Device Reset Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Device Reset Successfully!!!", uscMsgBox.enmMessageType.Success);
                    //lblMessage1.Text = "Device Reset Successfully";
                    ClearData();
                    // hfchkEdit.Value = "0";
                    FillUserGrid();
                }
                else
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Device has already been reset!!!')", true);
                    uscMsgBox1.AddMessage("Device has already been reset!!!", uscMsgBox.enmMessageType.Info);
                    //lblMessage1.Text = "Device has already been reset";
                }
            }
        }
        public override void VerifyRenderingInServerForm(Control control)
        {
            //required to avoid the run time error "  
            //Control 'GridView1' of type 'Grid View' must be placed inside a form tag with runat=server."  
        }

        private void ExportGridToExcel()
        {
            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";
            string FileName = "UserReport" + DateTime.Now + ".xls";
            StringWriter strwritter = new StringWriter();
            HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
            gvUser.GridLines = GridLines.Both;
            gvUser.HeaderStyle.Font.Bold = true;

            gvUser.RenderControl(htmltextwrtter);
            Response.Write(strwritter.ToString());
            Response.End();

        }


        protected void btnExportToExcel_Click(object sender, EventArgs e)
        {
            ExportGridToExcel();
        }

        protected void gvUser_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvUser.PageIndex = e.NewPageIndex;
            FillUserGrid();
        }

        protected void gvUser_PreRender(object sender, EventArgs e)
        {
            gvUser.UseAccessibleHeader = true;
            gvUser.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        protected void btnResetMACAddress_Click(object sender, EventArgs e)
        {
            // UserMasterDataAccess userdataAccess = new UserMasterDataAccess();
            UserMasterDataAccess UserdataAccess = new UserMasterDataAccess();
            Session["UserID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
            int id = Convert.ToInt32(Session["UserID"]);
            bool result = UserdataAccess.UpdateMACReset(id);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Your MAC Address Reset!!!')", true);
        }

        protected void ddlStateName_SelectedIndexChanged(object sender, EventArgs e)
        {
            RegionBind();
        }

        protected void btndownloadExcel_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            int DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
            string strQuery = "Proc_DownloadUserExcel";
            SqlParameter[] spname = new SqlParameter[0];
            ds = DBConnection.ExecuteDataSetSPDB(strQuery, spname);
            DownloadToExcel(ds, "UserMaster");
        }
        static String ISO_Date()
        {
            return DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff");
        }


        private void DownloadToExcel(DataSet ds, string Worksheet)
        {
            if (Common.IsValidDataSet(ds))
            {
                var fileInfo = new FileInfo(Path.GetTempPath() + "\\" + "UserMaster" + "_" + ISO_Date() + ".xlsx");

                using (var xls = new ExcelPackage(fileInfo))
                {
                    ExcelWorksheet worksheet;

                    try
                    {
                        worksheet = xls.Workbook.Worksheets.Add(Worksheet);
                    }
                    catch (Exception)
                    {
                        xls.Workbook.Worksheets.Delete(Worksheet);
                        worksheet = xls.Workbook.Worksheets.Add(Worksheet);
                    }

                    foreach (DataTable table in ds.Tables)
                    {
                        //Add a new worksheet to workbook with the Datatable name
                        for (int i = 1; i < table.Columns.Count + 1; i++)
                        {
                            worksheet.Cells[1, i].Value = table.Columns[i - 1].ColumnName;
                        }

                        for (int j = 0; j < table.Rows.Count; j++)
                        {
                            for (int k = 0; k < table.Columns.Count; k++)
                            {
                                worksheet.Cells[j + 2, k + 1].Value = table.Rows[j].ItemArray[k].ToString();
                            }
                        }
                    }

                    xls.Save();
                }

                Response.Clear();
                Response.ContentType = "application/vnd.ms-excel";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + fileInfo.Name);
                Response.WriteFile(fileInfo.FullName);
                Response.Flush();

                if (fileInfo.Exists)
                    fileInfo.Delete();

            }
            else
            {
                // ClientScript.RegisterStartupScript(this.GetType(), "script", "alert('No Data Found');", true);
            }
        }
    }

}

