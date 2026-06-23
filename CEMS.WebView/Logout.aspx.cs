using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using CEMS.Utility.DataAccessUtility;

namespace CEMS.WebView
{
    public partial class Logout : System.Web.UI.Page
    {
        DataSet ds = new DataSet();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"]]!=null)
            { 
            Session["UserID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
            int id =Convert.ToInt32(Session["UserID"]);
            
            if (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"]] != null)
            {

                HttpCookie myCookie = new HttpCookie(ConfigurationManager.AppSettings["UserLoginCookieName"]);
                myCookie.Expires = DateTime.Now.AddDays(-1d);
               
                Response.Cookies.Add(myCookie);

               
            }

            // Session.Abandon();

            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_Logout_Updatedate";

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@UserID", id);



            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }
            if (RowsAffected > 0)
            {
                result = true;
            }

            Session.Abandon();
            Session.RemoveAll();


            Response.Redirect("NewLogIn.aspx");

        }
            else
            {
                Response.Redirect("NewLogIn.aspx");

            }
        }
      

    }
}