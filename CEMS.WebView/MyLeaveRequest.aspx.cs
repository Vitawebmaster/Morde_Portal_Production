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
using System.Configuration;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;

public partial class MyLeaveRequest : System.Web.UI.Page
{
    MyLeaveRequestDTO myLeaveRequestDTO = new MyLeaveRequestDTO();
    IMyLeaveRequestPresenter MyLeaveRequestPresenter = (new Resolver()).ResolverMyLeaveRequestPresenter();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "My Leaves";
            string UName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
            txtUserName.Text = UName.ToString();
            ShowMyLeaveRequest();
        }
        
    }

    private void ShowMyLeaveRequest()
    {
        try
        {
         
            myLeaveRequestDTO.UserName = txtUserName.Text;
            DataSet ds = MyLeaveRequestPresenter.ShowMyLeaveRequestStaus(myLeaveRequestDTO);//txtUserName.Text
            if (Common.IsValidDataSet(ds))
            {
                gvMyLeaveRequest.DataSource = ds;
                gvMyLeaveRequest.DataBind();
                gvMyLeaveRequest.UseAccessibleHeader = true;
                gvMyLeaveRequest.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvMyLeaveRequest.DataSource = null;
                gvMyLeaveRequest.DataBind();
            }
            ds = null;
            MyLeaveRequestPresenter = null;
        }
        catch (Exception)
        {
            throw;
        }
    }

   
  
}