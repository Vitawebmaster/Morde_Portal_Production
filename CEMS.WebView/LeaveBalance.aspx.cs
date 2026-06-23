using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;

public partial class LeaveBalance : System.Web.UI.Page
{
    LeaveBalanceDTO leaveBalanceDTO = new LeaveBalanceDTO();
    ILeaveBalancePresenter leaveBalancePresenter = (new Resolver()).ResolverLeaveBalancePresenter();
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!Page.IsPostBack)
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Leave Balance";
            string UName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            Session["UserId"] = UID.ToString();
            ShowLeaveDetails();
        }
    }

    private void ShowLeaveDetails()
    {
        try
        {
            leaveBalanceDTO.UserID = Session["UserId"].ToString(); 
            DataSet ds = leaveBalancePresenter.FillDataInGrid(leaveBalanceDTO);
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvCurrentLeaveBalance.DataSource = ds;
                gvCurrentLeaveBalance.DataBind();
                gvCurrentLeaveBalance.UseAccessibleHeader = true;
                gvCurrentLeaveBalance.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record not found!!!')", true);
            }
        }
        catch (Exception)
        {
            throw;
        }
    }
    //[System.Web.Script.Services.ScriptMethod()]
    //[System.Web.Services.WebMethod]
    //public static List<string> GetName(string prefixText, int count)
    //{
    //    DataSet dsDetails = new DataSet();
    //    SqlParameter[] parameter = new SqlParameter[1];

    //    //parameter[0] = new SqlParameter("@prefixText", prefixText);
    //    parameter[0] = new SqlParameter("@Operation", "GetName");
    //    dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_LeaveBalance_Web", parameter);
    //    List<string> Vendor = new List<string>();
    //    string Name;
    //    foreach (DataRow row in dsDetails.Tables[0].Rows)
    //    {
    //        Name = row["Name"].ToString();
    //        Vendor.Add(Name);
    //    }

    //    return Vendor;
    //}

    //protected void txtName_TextChanged(object sender, EventArgs e)
    //{
    //    //try
    //    //{
    //    //    if (btnClear.Text == "Search")
    //    //    {
    //    //        DataSet ds = new DataSet();
    //    //        SqlParameter[] param = new SqlParameter[2];
    //    //        param[0] = new SqlParameter("@txtName", txtName.Text);
    //    //        param[1] = new SqlParameter("@Operation", "FillGrid");
    //    //        ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_LeaveBalance_Web", param);
    //    //        gvLeaveBalace.DataSource = ds;
    //    //        gvLeaveBalace.DataBind();
    //    //        btnClear.Text = "Clear";
    //    //    }
    //    //    else
    //    //    {
    //    //        btnClear.Text = "Clear";
    //    //    }
    //    //}
    //    //catch (Exception)
    //    //{
    //    //    throw;
    //    //}
    //}

    //protected void btnClear_Click(object sender, EventArgs e)
    //{
    //    txtName.Text = "";
    //    gvCurrentLeaveBalance.DataSource = null;
    //    gvCurrentLeaveBalance.DataBind();

    //    //gvShowLeaveWithAssign.DataSource = null;
    //    //gvShowLeaveWithAssign.DataBind();
    //}

    //protected void btnShowCurrentLeave_Click(object sender, EventArgs e)
    //{
    //    if (txtName.Text == "")
    //    {
    //        //ShowSuccessToast("Please Enter Name!!!!");
    //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Please Enter Name to show leave balance....')", true);
    //    }
    //    else
    //    {
    //        //gvShowLeaveWithAssign.DataSource = null;
    //        //gvShowLeaveWithAssign.DataBind();


    //        try
    //        {
    //            leaveBalanceDTO.UserName = txtName.Text;
    //            DataSet ds = leaveBalancePresenter.FillDD(leaveBalanceDTO);
    //            if (ds.Tables[0].Rows.Count > 0)
    //            {
    //                gvCurrentLeaveBalance.DataSource = ds;
    //                gvCurrentLeaveBalance.DataBind();
    //                gvCurrentLeaveBalance.UseAccessibleHeader = true;
    //                gvCurrentLeaveBalance.HeaderRow.TableSection = TableRowSection.TableHeader;
    //            }
    //            else
    //            {
    //                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record not found!!!')", true);
    //            }
    //        }
    //        catch (Exception)
    //        {
    //            throw;
    //        }
    //    }

        
    //}
    //protected void btnShowLeaveWithAssign_Click(object sender, EventArgs e)
    //{
    //    if (txtName.Text == "")
    //    {
    //        //ShowSuccessToast("Please Enter Name!!!!");
    //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Please Enter Name to show leave balance....')", true);
    //    }
    //    else
    //    {
    //        gvCurrentLeaveBalance.DataSource = null;
    //        gvCurrentLeaveBalance.DataBind();
    //        try
    //        {
    //            leaveBalanceDTO.UserName = txtName.Text;
    //            DataSet ds = leaveBalancePresenter.ShowLeaveWithAssign(leaveBalanceDTO);
    //            if (ds.Tables[0].Rows.Count > 0)
    //            {
    //                //gvShowLeaveWithAssign.DataSource = ds;
    //                //gvShowLeaveWithAssign.DataBind();
    //                //gvShowLeaveWithAssign.UseAccessibleHeader = true;
    //                //gvShowLeaveWithAssign.HeaderRow.TableSection = TableRowSection.TableHeader;
    //            }
    //            else
    //            {
    //                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record not found!!!')", true);
    //            }
    //        }
    //        catch (Exception)
    //        {

    //            throw;
    //        }
    //    }
    //}
}