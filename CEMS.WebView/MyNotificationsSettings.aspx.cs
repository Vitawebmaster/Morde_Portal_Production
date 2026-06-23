using CEMS.DataAccess;
using CEMS.WebView.UserControls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class MyNotificationsSettings : System.Web.UI.Page
    {
        NotificationSettingsDataAccess nsds = new NotificationSettingsDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                GetData();
            }
        }

        private void GetData()
        {
            string UserId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"];

            DataSet ds = nsds.FillGrid(UserId);
            try
            {
                if (ds.Tables[0].Rows.Count > 0 && ds.Tables[0] != null)
                {
                    gvMyNotification.DataSource = ds.Tables[0];
                    gvMyNotification.DataBind();
                }
                else
                {
                    gvMyNotification.DataSource = null;
                    gvMyNotification.DataBind();
                }
            }
            catch
            {
            }
        }

        protected void gvMyNotification_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var ckbox_Email = "0";
                var ckbox_Web = "0";
                var ckbox_SMS = "0";
                Label lblid = (Label)e.Row.FindControl("lblid");
                CheckBox ckboxEmail = (CheckBox)e.Row.FindControl("ckboxEmail");
                CheckBox ckboxWeb = (CheckBox)e.Row.FindControl("ckboxWeb");
                CheckBox ckboxSMS = (CheckBox)e.Row.FindControl("ckboxSMS");


                string Id = lblid.Text;
                string Userid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"];

                DataSet ds = nsds.FillGrid1(Userid, Id);



                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    ckbox_Email = ds.Tables[0].Rows[0]["EmailNotification"].ToString();
                    ckbox_Web = ds.Tables[0].Rows[0]["WebNotification"].ToString();
                    ckbox_SMS = ds.Tables[0].Rows[0]["SMSNotification"].ToString();
                }
                if (ckbox_Email == "True" || ckbox_Email == "true")
                {
                    ckboxEmail.Checked = true;
                    
                }
                else
                {
                    ckboxEmail.Checked = false;
                    ckboxEmail.Enabled = false;
                }
                if (ckbox_Web == "True" || ckbox_Web == "true")
                {
                    ckboxWeb.Checked = true;
                }
                else
                {
                    ckboxWeb.Checked = false;
                    ckboxWeb.Enabled = false;
                }
                if (ckbox_SMS == "True" || ckbox_SMS == "true")
                {
                    ckboxSMS.Checked = true;
                }
                else
                {
                    ckboxSMS.Checked = false;
                    ckboxSMS.Enabled = false;
                }

            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int ds = 0;
            int ds1 = 0;
            ds = nsds.ResetValues(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"]);
            if (ds > 0)
            {
                foreach (GridViewRow gv in gvMyNotification.Rows)
                {
                    CheckBox ckboxEmail = (CheckBox)gv.FindControl("ckboxEmail");
                    CheckBox ckboxWeb = (CheckBox)gv.FindControl("ckboxWeb");
                    CheckBox ckboxSMS = (CheckBox)gv.FindControl("ckboxSMS");
                    Label lblid = (Label)gv.FindControl("lblid");

                    string userid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"];
                    string UpdatedBy = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"];
                    string ckbox_Email = ckboxEmail.Checked.ToString();
                    string ckbox_Web = ckboxWeb.Checked.ToString();
                    string ckbox_SMS = ckboxSMS.Checked.ToString();
                    string Id = lblid.Text;

                    ds1 = nsds.SetValues(userid, ckbox_Email, ckbox_SMS, ckbox_Web, Id, UpdatedBy);

                }
                if (ds1 > 0)
                {
                    uscMsgBox1.AddMessage("Your List is Updated", uscMsgBox.enmMessageType.Success);
                }
                else
                {
                    uscMsgBox1.AddMessage("Error", uscMsgBox.enmMessageType.Error);
                }
            }
            GetData();

        }
    }
}