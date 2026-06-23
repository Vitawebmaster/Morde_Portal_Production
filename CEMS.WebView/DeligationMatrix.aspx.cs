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
    public partial class DeligationMatrix : System.Web.UI.Page
    {
       // public static int DealerID;
        DeligationMatrixDTO deligationMatrixDTO = new DeligationMatrixDTO();
        DeligationMatrixDataAccess deligationMatrixDataAcces = new DeligationMatrixDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //  DataSet ds = new DataSet();
                Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
               // DealerID = Convert.ToInt32(Session["DealerID"].ToString());
                //FillGrid();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Deligation Matrix";

                if (Request.QueryString["id"] != null && Convert.ToInt32(Request.QueryString["id"]) > 0)
                {
                    var DeligationID = Convert.ToInt32(Request.QueryString["id"]);
                    txtDeligationID.Text = Request.QueryString["id"].ToString();
                    if (DeligationID > 0)
                    {
                        SetCustomerData(DeligationID);
                    }
                    if (Request.QueryString["CommandType"] == "Edit")
                    {

                        var Deligationid = Convert.ToInt32(Request.QueryString["id"]);
                        txtDeligationID.Text = Request.QueryString["id"].ToString();
                    }
                }
            }

        }
        private void SetCustomerData(int id)
        {

            var DeligationID1 = Convert.ToInt32(Request.QueryString["id"]);
            txtDeligationID.Text = Request.QueryString["id"].ToString();

            DataSet ds = deligationMatrixDataAcces.GetDeligationDetailsById(id);
            Session["UserID"] = ds.Tables[0].Rows[0]["UserID"].ToString();
            Session["ManagerUserID"] = ds.Tables[0].Rows[0]["ManagerID"].ToString();
            txtDeligationID.Text = ds.Tables[0].Rows[0]["DeligationID"].ToString();
            txtAssignManager.Text = ds.Tables[0].Rows[0]["Assign Manager"].ToString();
            txtUserName.Text = ds.Tables[0].Rows[0]["User Name"].ToString();
        }



        //private void FillGrid()
        //{

        //    try
        //    {
        //        DataSet ds1 = deligationMatrixDataAcces.FillDataInGrid();
        //        if (Common.IsValidDataSet(ds1))
        //        {
        //            gvDeligationMaster.DataSource = ds1;
        //            gvDeligationMaster.DataBind();
        //            gvDeligationMaster.UseAccessibleHeader = true;
        //            gvDeligationMaster.HeaderRow.TableSection = TableRowSection.TableHeader;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}



        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetUsers(string prefixText, int count)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            //parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[1] = new SqlParameter("@Operation", "SearchUser");
            dsDetails = DBConnection.ExecuteDataSetSPDB("SP_CEMS_MFPL_DeligationMatrix", parameter);

            if (dsDetails.Tables[0].Rows.Count > 0)
            {
                //Session["hfItemID"] = dsDetails.Tables[0].Rows[0]["hfItemID"].ToString();

            }
            List<string> ItemCodes = new List<string>();
            string items;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                items = row["Name"].ToString();

                ItemCodes.Add(items);
            }

            return ItemCodes;
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            bool result = false;
            deligationMatrixDTO.UserName = txtUserName.Text;
            deligationMatrixDTO.UserID = Convert.ToInt32(Session["UserID"].ToString());
            deligationMatrixDTO.ManagerName = txtAssignManager.Text;
            deligationMatrixDTO.ManagerID = Convert.ToInt32(Session["ManagerUserID"].ToString());
            if (btnSubmit.Text == "Submit")
            {
                DataSet ds = deligationMatrixDataAcces.CheckData(deligationMatrixDTO);

                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('User " + txtUserName.Text + " allready assigned to " + txtAssignManager.Text + "!!! ')", true);
                    uscMsgBox1.AddMessage("User " + txtUserName.Text + " allready assigned to " + txtAssignManager.Text + "!!!", uscMsgBox.enmMessageType.Info);
                }

                else
                {
                    result = deligationMatrixDataAcces.InsertData(deligationMatrixDTO);

                    if (result == true)
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('User " + txtUserName.Text + " has been assined successfully to " + txtAssignManager.Text + "!!! ')", true);
                        uscMsgBox1.AddMessage("User " + txtUserName.Text + " has been assined successfully to " + txtAssignManager.Text + "!!!", uscMsgBox.enmMessageType.Success);
                        ClearFields();
                        //FillGrid();
                    }

                    else
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error Occured')", true);
                        uscMsgBox1.AddMessage("Some Error Occured", uscMsgBox.enmMessageType.Error);
                        ClearFields();
                    }
                }
            }
            else
            {
                result = deligationMatrixDataAcces.UpdateData(deligationMatrixDTO);

                if (result == true)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('User " + txtUserName.Text + " has been assined successfully to " + txtAssignManager.Text + "!!! ')", true);
                    uscMsgBox1.AddMessage("User " + txtUserName.Text + " has been assined successfully to " + txtAssignManager.Text + "!!!", uscMsgBox.enmMessageType.Success);
                    ClearFields();
                    //FillGrid();
                }

                else
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Some Error Occured')", true);
                    uscMsgBox1.AddMessage("Some Error Occured", uscMsgBox.enmMessageType.Error);
                    ClearFields();
                }

            }
            Session.Remove("UserID");
            Session.Remove("ManagerUserID");
            Response.Redirect("DeligationMatrixList.aspx");

        }
        private void ClearFields()
        {
            txtUserName.Text = "";
            txtAssignManager.Text = "";
            Session["UserID"] = null;
            Session["ManagerUserID"] = null;
        }

        protected void txtUserName_TextChanged(object sender, EventArgs e)
        {
            DataSet ds = deligationMatrixDataAcces.GetUserID(txtUserName.Text);
            if (txtUserName.Text != "")
            {
                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    Session["UserID"] = ds.Tables[0].Rows[0]["UserID"].ToString();
                }
                else
                {
                    Session["UserID"] = null;
                }
            }
        }

        //private void GetUserID()
        //{
        //    DataSet ds = deligationMatrixDataAcces.GetUserID(UserName.ToString());
        //    if (txtUserName.Text != "")
        //    {
        //        if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
        //        {
        //            Session["UserID"] = ds.Tables[0].Rows[0]["UserID"].ToString();
        //        }
        //        else
        //        {
        //            Session["UserID"] = null;
        //        }
        //    }
        //    else
        //    {
        //        if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
        //        {
        //            Session["ManagerUserID"] = ds.Tables[0].Rows[0]["UserID"].ToString();
        //        }
        //        else
        //        {
        //            Session["ManagerUserID"] = null;
        //        }
        //    }
        //}

        protected void txtAssignManager_TextChanged(object sender, EventArgs e)
        {
            DataSet ds = deligationMatrixDataAcces.GetUserID(txtAssignManager.Text);
            if (txtAssignManager.Text != "")
            {
                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    Session["ManagerUserID"] = ds.Tables[0].Rows[0]["UserID"].ToString();
                }
                else
                {
                    Session["ManagerUserID"] = null;
                }
            }
        }

        //protected void gvDeligationMaster_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //   // hfchkEdit.Value = "1";
        //    if (e.CommandName == "Edit")
        //    {
        //        int RowIndex = Convert.ToInt32(e.CommandArgument);
        //        CheckBox chkbox = new CheckBox();
        //        int Rows = gvDeligationMaster.Rows.Count;

        //        for (int i = 0; i < Rows; i++)
        //        {
        //            chkbox = (CheckBox)gvDeligationMaster.Rows[i].FindControl("chboxGrid");
        //            if (chkbox.Checked)
        //            {
        //                RowIndex = i;
        //            }
        //        }
        //        HiddenField HfDeligationId = (HiddenField)gvDeligationMaster.Rows[RowIndex].FindControl("hfDeligationID");
        //        Label UserID = (Label)gvDeligationMaster.Rows[RowIndex].FindControl("lblUserID");
        //        Label UserName = (Label)gvDeligationMaster.Rows[RowIndex].FindControl("lblUserName");
        //        Label ManagerID = (Label)gvDeligationMaster.Rows[RowIndex].FindControl("lblManagerID");
        //        Label ManagerName = (Label)gvDeligationMaster.Rows[RowIndex].FindControl("lblAssignManager");

        //        txtUserName.Text = UserName.Text;
        //        txtAssignManager.Text = ManagerName.Text;
        //      // btnSubmit.Text="Update";
        //    }
        //}
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        protected void btnHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("DeligationMatrixList.aspx");
        }
        //protected void btnActivate_Click(object sender, EventArgs e)
        //{
        //    CheckBox chkbox = new CheckBox();
        //    int Rows = gvDeligationMaster.Rows.Count;
        //    string IDs = "";

        //    int RowIndex = 0;

        //    for (int i = 0; i < Rows; i++)
        //    {
        //        chkbox = (CheckBox)gvDeligationMaster.Rows[i].FindControl("chboxGrid");

        //        if (chkbox.Checked)
        //        {
        //            RowIndex = i;
        //            HiddenField DeligationId = (HiddenField)gvDeligationMaster.Rows[i].FindControl("hfDeligationID");
        //            IDs += DeligationId.Value + ",";
        //        }
        //    }
        //    if (IDs != "")
        //    {
        //        IDs = IDs.Remove(IDs.Length - 1, 1);
        //        deligationMatrixDTO.DeligationID = IDs;
        //        deligationMatrixDTO.status = true;
        //        bool flag = deligationMatrixDataAcces.ActivateDeactivate(deligationMatrixDTO);
        //        if (flag == true)
        //        {
        //            hfchkEdit.Value = "0";
        //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Activated successfully!!!')", true);
        //            FillGrid();
        //        }
        //    }
        //    else
        //    {
        //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
        //    }
        //    hfchkEdit.Value = "0";
        //    FillGrid();
        //}
        //protected void btnDeactivate_Click(object sender, EventArgs e)
        //{
        //    CheckBox chkbox = new CheckBox();
        //    int Rows = gvDeligationMaster.Rows.Count;
        //    string IDs = "";

        //    int RowIndex = 0;

        //    for (int i = 0; i < Rows; i++)
        //    {
        //        chkbox = (CheckBox)gvDeligationMaster.Rows[i].FindControl("chboxGrid");

        //        if (chkbox.Checked)
        //        {
        //            RowIndex = i;
        //            HiddenField DeligationId = (HiddenField)gvDeligationMaster.Rows[i].FindControl("hfDeligationID");
        //            IDs += DeligationId.Value + ",";
        //        }
        //    }
        //    if (IDs != "")
        //    {
        //        IDs = IDs.Remove(IDs.Length - 1, 1);
        //        deligationMatrixDTO.DeligationID = IDs;
        //        deligationMatrixDTO.status = false;
        //        bool flag = deligationMatrixDataAcces.ActivateDeactivate(deligationMatrixDTO);
        //        if (flag == true)
        //        {
        //            hfchkEdit.Value = "0";
        //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Records Deactivated successfully!!!')", true);
        //            FillGrid();
        //        }
        //    }
        //    else
        //    {
        //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No Record Selected!!!')", true);
        //    }
        //    hfchkEdit.Value = "0";
        //    FillGrid();
        //}
    }
}

