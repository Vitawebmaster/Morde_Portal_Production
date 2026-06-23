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
using CEMS.DTO;


public partial class MyExpense : System.Web.UI.Page
{
    MyExpenseDTO myExpenseDTO = new MyExpenseDTO();
    IMyExpensePresenter myExpensePresenter = (new Resolver()).ResolveMyExpensePresenter();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "My Expense Report";
            string UName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
            txtUserName.Text = UName.ToString();
            FillGrid();
        }
    }

    private void FillGrid()

    {
        try
        {
            // MyExpenseManager obj = new MyExpenseManager();

            myExpenseDTO.UserName = txtUserName.Text;
            DataSet ds = myExpensePresenter.FillDataInGrid(myExpenseDTO);//txtUserName.Text
            if (Common.IsValidDataSet(ds))
            {
                gvExpenseApproveReject.DataSource = ds;
               gvExpenseApproveReject.DataBind();
            }
            else
            {
                gvExpenseApproveReject.DataSource = null;
                gvExpenseApproveReject.DataBind();
            }
            ds = null;
            // obj = null;
        }
        catch (Exception)
        {

            throw;
        } 
    }
    private void ShowSuccessToast(string Message)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm(); ShowSuccessToast('" + Message + "');", true);
    }

    protected void gvExpenseApproveReject_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //VisibleTrueControls();
        //FillDropDown();
        try
        {
            Control ctrl = e.CommandSource as Control;
            if (ctrl != null)
            {
                GridViewRow gvrow = ctrl.Parent.NamingContainer as GridViewRow;
                Label EXPRPRID = (Label)gvrow.FindControl("lblExpReportID");
                Label Name = (Label)gvrow.FindControl("lblEmpName");

                DataSet ds = new DataSet();
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@ExpReportID", EXPRPRID.Text);
                param[1] = new SqlParameter("@Emp_Name", Name.Text);
                param[2] = new SqlParameter("@Operation","MyExpenseDertails");
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);

                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvexpenses.DataSource = ds;
                    gvexpenses.DataBind();
                }
                else
                {
                    gvexpenses.DataSource = null;
                    gvexpenses.DataBind();
                }
            }
        }
        catch (Exception)
        {

            throw;
        }
      
    }

}