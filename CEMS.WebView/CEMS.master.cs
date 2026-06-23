using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using CEMS.DataAccess;


public partial class CEMS_Revamp : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
       // MasterDataAccess MDA = new MasterDataAccess();
        if (!Page.IsPostBack)
        {
            CheckCookie();
        }
    }

    //private void SetModules()
    //{
    //    string RoleID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["RoleID"];

    //    AccessModuleManager AMM = new AccessModuleManager();

    //    DataSet ds = AMM.GetModules(RoleID);

    //    ContentPlaceHolder cph = Page.Master.FindControl("ContentPlaceHolder1") as ContentPlaceHolder;

    //    if (Common.IsValidDataSet(ds))
    //    {
    //        int Rows = ds.Tables[0].Rows.Count;
    //        int TotalRows = GetTotalModules();

    //        for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
    //        {

    //            for (int i = 1; i <= TotalRows; i++)
    //            {
    //                Control Ctrl = form1.FindControl(("ctrl" + i.ToString()));

    //                try
    //                {
    //                    if (Ctrl.ID == ("ctrl" + ds.Tables[0].Rows[j]["AccessModuleID"].ToString()))
    //                    {
    //                        Ctrl.Visible = true;
    //                    }
    //                }
    //                catch { }
    //            }
    //        }
    //    }
    //}

    //private int GetTotalModules()
    //{
    //    int count = 0;
    //    AccessModuleManager obj = new AccessModuleManager();
    //    DataSet ds = obj.GetTotalModules();

    //    if (Common.IsValidDataSet(ds))
    //    {
    //        count = Convert.ToInt32(ds.Tables[0].Rows[0]["Count"]);
    //    }

    //   return count + 1;
    //}

    private void CheckCookie()
    {
        if (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"]] != null && (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"] != null))
        {
          
        }
        else
        {
            Response.Redirect("NewLogIn.aspx");
        }
    }

    public void CreateFilterQuery()
    {
       
    }

    public void SetPageName(string PageName)
    {
        //lblPageName.Text = PageName;
    }

    protected void lbLogin_Click(object sender, EventArgs e)
    {
        HttpCookie UserLoginCookieName = new HttpCookie(ConfigurationManager.AppSettings["UserLoginCookieName"]);
        UserLoginCookieName.Expires = DateTime.Now.AddDays(-1);
        Response.AppendCookie(UserLoginCookieName);
        Response.Redirect("~/NewLogin.aspx");
    }

}
