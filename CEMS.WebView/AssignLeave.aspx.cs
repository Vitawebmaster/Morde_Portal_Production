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
using System.Configuration;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using CEMS.DataAccess;
using System.Text;
using CEMS.WebView.UserControls;

public partial class AssignLeave : System.Web.UI.Page
{
   // public static int EligibleLeaveDays;
    AssignLeaveDTO assignLeaveDTO = new AssignLeaveDTO();
    IAssignLeavePresenter assignLeavePresenter = (new Resolver()).ResolverAssignLeavePresenter();
    AssignLeaveDataAccess assignLeaveDataAccess = new AssignLeaveDataAccess();
    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
    public int DealerID;
    string LeaveDays;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            SetData();
            FillGrid();
            Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            DealerID = Convert.ToInt32(Session["DealerID"]);
            AutoCompleteExtender1.ContextKey = Session["DealerID"].ToString();
            FillDataInDropDown();
        }
    }
    private void SetData()
    {

        Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
        lblPagetitle.Text = "Assign Leave";
    }
    private void FillGrid()
    {
        DataSet ds = assignLeavePresenter.FillDataInGrid();
        if (ds.Tables[0].Rows.Count > 0)
        {
            gvAssignYearlyLeave.DataSource = ds.Tables[0];
            gvAssignYearlyLeave.DataBind();
            gvAssignYearlyLeave.UseAccessibleHeader = true;
            gvAssignYearlyLeave.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        else
        {
            gvAssignYearlyLeave.DataSource = null;
            gvAssignYearlyLeave.DataBind();
        }
    }
    private void FillDataInDropDown()
    {
        try
        {
            //AssignLeaveManager obj = new AssignLeaveManager();
            DataSet ds = assignLeavePresenter.FillDataInDropDown();
            if (Common.IsValidDataSet(ds))
            {
                ddlAddLeaveForYear.DataSource = ds.Tables[0];
                ddlAddLeaveForYear.DataValueField = ds.Tables[0].Columns["LeaveForYear_Id"].ToString();
                ddlAddLeaveForYear.DataTextField = ds.Tables[0].Columns["Years"].ToString();
                ddlAddLeaveForYear.DataBind();

                ddlLeaveType.DataValueField = ds.Tables[1].Columns["LeaveType_ID"].ToString();
                ddlLeaveType.DataTextField = ds.Tables[1].Columns["TypeOfLeave"].ToString();
                ddlLeaveType.DataSource = ds.Tables[1];
                ddlLeaveType.DataBind();
            }
            else
            {
                ddlAddLeaveForYear.DataSource = null;
                ddlLeaveType.DataSource = null;
            }
            ds = null;
            assignLeavePresenter = null;
        }
        catch (Exception)
        {

            throw;
        }
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> GetName(string prefixText, int count,string contextKey)
    {
        DataSet dsDetails = new DataSet();
        SqlParameter[] parameter = new SqlParameter[3];

        parameter[0] = new SqlParameter("@prefixText", prefixText);
        parameter[1] = new SqlParameter("@DealerID", contextKey);
        parameter[2] = new SqlParameter("@Operation", "GetName");
        dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_AssignLeave_Web", parameter);
        List<string> Vendor = new List<string>();
        string Name;
        foreach (DataRow row in dsDetails.Tables[0].Rows)
        {
            Name = row["Name"].ToString();
            Vendor.Add(Name);
        }

        return Vendor;
    }
    protected void btnAssignLeave_Click(object sender, EventArgs e)
    {
        Con.Open();
        SqlCommand cmd = new SqlCommand("proc_CEMSRevamp_DML_AssignLeave_Web", Con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@LeaveType1", ddlLeaveType.SelectedItem.Text);
        cmd.Parameters.AddWithValue("@Operation", "ReadLeaveDays");
        object Ldays = cmd.ExecuteScalar();
        LeaveDays = Ldays.ToString();
            try
            {
            if (txtName.Text != "")
            {
                //AssignLeaveManager obj = new AssignLeaveManager();
                assignLeaveDTO.LeaveType = ddlLeaveType.SelectedItem.Text;
                assignLeaveDTO.LeaveTypeId = ddlLeaveType.Text;
                assignLeaveDTO.LeaveForYear = ddlAddLeaveForYear.SelectedItem.Text;
                assignLeaveDTO.Name = txtName.Text;
                DataSet ds = assignLeavePresenter.SearchData(assignLeaveDTO);//ddlLeaveType.SelectedItem.Text, ddlAddLeaveForYear.SelectedItem.Text, txtName.Text

                if (ds.Tables[0].Rows.Count != 0)
                {
                    //ShowSuccessToast("Leave Type " + ddlLeaveType.SelectedItem.Text + " Allready assigned to " + txtName.Text + " in the year of " + ddlAddLeaveForYear.SelectedItem.Text + " ");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Leave Type " + ddlLeaveType.SelectedItem.Text + " Allready assigned to " + txtName.Text + " in the year of " + ddlAddLeaveForYear.SelectedItem.Text + "')", true);
                    uscMsgBox1.AddMessage("Leave Type " + ddlLeaveType.SelectedItem.Text + " Allready assigned to " + txtName.Text + " in the year of " + ddlAddLeaveForYear.SelectedItem.Text + "", uscMsgBox.enmMessageType.Info);
                }
                else
                {
                    if (txtName.Text == "")
                    {
                        //ShowSuccessToast("Please enter Name for Assign Leave");
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please enter Name for Assign Leave!!!')", true);
                        uscMsgBox1.AddMessage("Please enter Name for Assign Leave!!!", uscMsgBox.enmMessageType.Attention);
                    }
                    else if (ddlAddLeaveForYear.SelectedItem.Text == "Select")
                    {
                        //ShowSuccessToast("Please select Year for Assign Leave");
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select Year for Assign Leave!!!')", true);
                        uscMsgBox1.AddMessage("Please select Year for Assign Leave!!!", uscMsgBox.enmMessageType.Attention);
                    }
                    else if (ddlLeaveType.SelectedItem.Text == "Select")
                    {
                        //ShowSuccessToast("Please select Leave Type for Assign Leave");
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select Leave Type for Assign Leave!!!')", true);
                        uscMsgBox1.AddMessage("Please select Leave Type for Assign Leave!!!", uscMsgBox.enmMessageType.Attention);
                    }
                    else
                    {
                        //AssignLeaveManager obj1 = new AssignLeaveManager();

                        assignLeaveDTO.LeaveType = ddlLeaveType.SelectedItem.Text;
                        assignLeaveDTO.LeaveTypeId = ddlLeaveType.SelectedValue.ToString();
                        assignLeaveDTO.LeaveForYear = ddlAddLeaveForYear.SelectedItem.Text;
                        assignLeaveDTO.Name = txtName.Text;
                        assignLeaveDTO.LeaveDays1 = LeaveDays;
                        bool result = assignLeavePresenter.InsertAssignLeave(assignLeaveDTO);//txtName.Text, ddlAddLeaveForYear.SelectedItem.Text, ddlLeaveType.SelectedItem.Text, ddlLeaveType.Text, LeaveDays
                        if (result == true)
                        {
                            //ShowSuccessToast("Leave Type " + ddlLeaveType.SelectedItem.Text + " has been assigned successfully to " + txtName.Text + " !!!");
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Leave Type " + ddlLeaveType.SelectedItem.Text + " has been assigned successfully to " + txtName.Text + " !!!')", true);
                            uscMsgBox1.AddMessage("Leave Type " + ddlLeaveType.SelectedItem.Text + " has been assigned successfully to " + txtName.Text + " !!!", uscMsgBox.enmMessageType.Success);
                            ClearFields();
                            //FillGrid();
                            //upRM.Update();
                        }
                        else
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured...')", true);
                            uscMsgBox1.AddMessage("Oops some error occured", uscMsgBox.enmMessageType.Error);
                            //upRM.Update();
                        }
                    }
                }
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please Enter Name!!!')", true);
                uscMsgBox1.AddMessage("Please Enter Name!!!", uscMsgBox.enmMessageType.Attention);
            }

            ddlLeaveType.SelectedIndex = -1;
            ddlAddLeaveForYear.SelectedIndex = -1;
            ddlLeaveType.SelectedIndex = -1;
        }
        catch (Exception)
        {
            throw;
        }
    }

    private void ClearFields()
    {
        txtName.Text = "";
        ddlAddLeaveForYear.SelectedIndex = -1;
        ddlLeaveType.SelectedIndex = -1;
    }

    protected void btnSubmit_Click(object sender, ImageClickEventArgs e)
    {

    }

    protected void btnSubmit_Click1(object sender, EventArgs e)
    {
        if (ddlAddLeaveForYear.SelectedItem.Text != "Select" && ddlLeaveType.SelectedItem.Text != "Select")
        {
            int Count=0;
            bool result = false;
            int Rows = gvAssignYearlyLeave.Rows.Count;
            string UserIDs = "";
            //Label UserID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                CheckBox chkbox = (CheckBox)gvAssignYearlyLeave.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked == true)
                {
                    Label CheckUserID = (Label)gvAssignYearlyLeave.Rows[i].FindControl("lblUserID");
                    Label Name = (Label)gvAssignYearlyLeave.Rows[i].FindControl("lblName");
                    assignLeaveDTO.LeaveType = ddlLeaveType.SelectedItem.Text;
                    assignLeaveDTO.LeaveForYear = ddlAddLeaveForYear.SelectedItem.Text;
                    assignLeaveDTO.UserID = CheckUserID.Text;
                    DataSet ds = assignLeavePresenter.SearchData(assignLeaveDTO);
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Leave Type " + ddlLeaveType.SelectedItem.Text + " Allready assigned to " + Name.Text + " in the year of " + ddlAddLeaveForYear.SelectedItem.Text + "')", true);
                        uscMsgBox1.AddMessage("Leave Type " + ddlLeaveType.SelectedItem.Text + " Allready assigned to " + Name.Text + " in the year of " + ddlAddLeaveForYear.SelectedItem.Text + "", uscMsgBox.enmMessageType.Info);
                        return;
                    }
                    RowIndex = i;
                    Label UserID = (Label)gvAssignYearlyLeave.Rows[i].FindControl("lblUserID");
                    Count++;
                    UserIDs = UserID.Text;
                    if (UserIDs != "")
                    {
                        assignLeaveDTO.UserID = UserIDs;
                        assignLeaveDTO.Name = Name.Text;
                        assignLeaveDTO.LeaveForYear = ddlAddLeaveForYear.SelectedItem.Text;
                        assignLeaveDTO.LeaveType = ddlLeaveType.SelectedItem.Text;
                        assignLeaveDTO.LeaveTypeId = ddlLeaveType.SelectedValue;
                        assignLeaveDTO.LeaveDays1 = Session["EligibleLeaveDays"].ToString();
                        //bool result = assignLeavePresenter.Insert(assignLeaveDTO);
                        result = assignLeavePresenter.InsertAssignLeave(assignLeaveDTO);
                        UserID.Text = "";
                        UserIDs = "";
                        //if (Count > 0)
                        //{
                        //    uscMsgBox1.AddMessage("Leave assigned successfully", uscMsgBox.enmMessageType.Success);
                        //    ClearFields();
                        //    FillGrid();
                        //}
                        //else
                        //{
                        //    uscMsgBox1.AddMessage("Please select Checkbox", uscMsgBox.enmMessageType.Attention);
                        //}
                    }
                    
                }
            }
            if (result==true)
            {
                uscMsgBox1.AddMessage("Leave assigned successfully", uscMsgBox.enmMessageType.Success);
                FillGrid();
            }
            else
            {
                uscMsgBox1.AddMessage("Please select Checkbox", uscMsgBox.enmMessageType.Attention);
            }
            
            
        }
        else
        {
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select year for assign leave!!!')", true);
            uscMsgBox1.AddMessage("Please select Leave Type and Year for assign leave!!!", uscMsgBox.enmMessageType.Attention);
        }
    }

    protected void btnDeactivate_Click(object sender, EventArgs e)
    {
        //  WareHouseManager objWarehouse = new WareHouseManager();
        CheckBox chkbox = new CheckBox();
        int Rows = gvAssignYearlyLeave.Rows.Count;
        string UserIDs = "";
        Label UserID = new Label();
        int RowIndex = 0;

        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvAssignYearlyLeave.Rows[i].FindControl("chboxGrid");

            if (chkbox.Checked)
            {
                RowIndex = i;
                UserID = (Label)gvAssignYearlyLeave.Rows[i].FindControl("lblUserID");
                UserIDs += UserID.Text + ",";
            }
        }
        if (UserIDs != "")
        {
            UserIDs = UserIDs.Remove(UserIDs.Length - 1, 1);
            assignLeaveDTO.UserID = UserIDs;
            assignLeaveDTO.status = false;
            bool flag = assignLeavePresenter.ActivateDeactivate(assignLeaveDTO);
            if (flag == true)
            {
                //hfchkEdit.Value = "0";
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
        //hfchkEdit.Value = "0";
        FillGrid();
    }

    protected void btnActivate_Click(object sender, EventArgs e)
    {
        //  WareHouseManager objWarehouse = new WareHouseManager();
        CheckBox chkbox = new CheckBox();
        int Rows = gvAssignYearlyLeave.Rows.Count;
        string UserIDs = "";
        Label UserID = new Label();
        int RowIndex = 0;

        for (int i = 0; i < Rows; i++)
        {
            chkbox = (CheckBox)gvAssignYearlyLeave.Rows[i].FindControl("chboxGrid");

            if (chkbox.Checked)
            {
                RowIndex = i;
                UserID = (Label)gvAssignYearlyLeave.Rows[i].FindControl("lblUserID");
                UserIDs += UserID.Text + ",";
            }
        }
        if (UserIDs != "")
        {
            UserIDs = UserIDs.Remove(UserIDs.Length - 1, 1);
            assignLeaveDTO.UserID = UserIDs;
            assignLeaveDTO.status = true;
            bool flag = assignLeavePresenter.ActivateDeactivate(assignLeaveDTO);
            if (flag == true)
            {
                //hfchkEdit.Value = "0";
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
        //hfchkEdit.Value = "0";
        FillGrid();
    }

    protected void ddlLeaveType_SelectedIndexChanged(object sender, EventArgs e)
    {
        assignLeaveDTO.LeaveTypeId = ddlLeaveType.SelectedValue;
        DataSet ds = assignLeaveDataAccess.getDropDownID(assignLeaveDTO);
        if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
        {
            int EligibleLeave = Convert.ToInt32(ds.Tables[0].Rows[0]["LeaveDays"].ToString());
            Session["EligibleLeaveDays"] = EligibleLeave;
        }
    }

    protected void lnkAssignLeave_Click(object sender, EventArgs e)
    {
        if (ddlLeaveType.SelectedItem.Text != "Select" && ddlAddLeaveForYear.SelectedItem.Text != "Select")
        {
            if (ddlAddLeaveForYear.SelectedItem.Text != "Select")
            {

                //CheckBox chkbox = new CheckBox();
                int Rows = gvAssignYearlyLeave.Rows.Count;
                string UserIDs = "";
                //Label UserID = new Label();
                int RowIndex = 0;
                for (int i = 0; i < Rows; i++)
                {
                    CheckBox chkbox = (CheckBox)gvAssignYearlyLeave.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked == true)
                    {
                        RowIndex = i;
                        Label Name = (Label)gvAssignYearlyLeave.Rows[i].FindControl("lblName");
                        Label UserID = (Label)gvAssignYearlyLeave.Rows[i].FindControl("lblUserID");
                        UserIDs = "" + UserID.Text + " ";
                        //TextBox txtCL = (TextBox)gvAssignYearlyLeave.Rows[i].FindControl("gvtxtCL");
                        //TextBox txtSL = (TextBox)gvAssignYearlyLeave.Rows[i].FindControl("gvtxtSL");
                        //TextBox txtPL = (TextBox)gvAssignYearlyLeave.Rows[i].FindControl("gvtxtPL");
                        //assignLeaveDTO.CL = txtCL.Text;
                        //assignLeaveDTO.SL = txtSL.Text;
                        //assignLeaveDTO.PL = txtPL.Text;

                        if (UserIDs != "")
                        {
                            //if (txtCL.Text == "")
                            //{
                            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Leave type CL can't accept null value!!!')", true);
                            //}
                            //else if (txtSL.Text == "")
                            //{
                            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Leave type SL can't accept null value!!!')", true);
                            //}
                            //else if (txtPL.Text == "")
                            //{
                            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Leave type PL can't accept null value!!!')", true);
                            //}
                            //else
                            //{
                            assignLeaveDTO.UserID = UserIDs;
                            assignLeaveDTO.Name = Name.Text;
                            assignLeaveDTO.LeaveForYear = ddlAddLeaveForYear.SelectedItem.Text;
                            assignLeaveDTO.LeaveType = ddlLeaveType.SelectedItem.Text;
                            assignLeaveDTO.LeaveTypeId = ddlLeaveType.SelectedValue;
                            assignLeaveDTO.LeaveDays1 = Session["EligibleLeaveDays"].ToString();
                            //bool result = assignLeavePresenter.Insert(assignLeaveDTO);
                            bool result = assignLeavePresenter.InsertAssignLeave(assignLeaveDTO);
                            UserID.Text = "";
                            UserIDs = "";
                            FillGrid();
                            //}
                        }
                    }
                    else
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Please select record you want to Submit!!!')", true);
                        uscMsgBox1.AddMessage("Please select record you want to Submit!!!", uscMsgBox.enmMessageType.Attention);
                    }
                }
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Data has been assigned successfully!!!!')", true);
                ClearFields();
                //FillGrid();
            }

            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select year for assign leave!!!')", true);
                uscMsgBox1.AddMessage("Please select year for assign leave!!!", uscMsgBox.enmMessageType.Attention);
            }
        }
        else
        {
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Please select year for assign leave!!!')", true);
            uscMsgBox1.AddMessage("Please select year for assign leave!!!", uscMsgBox.enmMessageType.Attention);
        }
    }
}