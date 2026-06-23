using CEMS.DataAccess;
using CEMS.Utility.DataAccessUtility;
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
    public partial class NotificationSettings : System.Web.UI.Page
    {
        NotificationSettingsDataAccess nsds = new NotificationSettingsDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDesignation();
                UserBind();
            }
        }

        private void GetData()
        {
            string UserId = ddlUserId.SelectedValue.ToString();

            DataSet ds = nsds.FillGrid(UserId);
            try
            {
                if (ds.Tables[0].Rows.Count > 0 && ds.Tables[0] != null)
                {
                    gvNotification.DataSource = ds.Tables[0];
                    gvNotification.DataBind();
                }
                else
                {
                    gvNotification.DataSource = null;
                    gvNotification.DataBind();
                }


            }
            catch
            {
            }
        }



        private void UserBind()
        {

            DataSet ds = nsds.Getusername();
            if (Common.IsValidDataSet(ds))
            {
                ddlUserId.DataSource = ds;
                ddlUserId.DataTextField = "Name";
                ddlUserId.DataValueField = "UserID";
                ddlUserId.DataBind();
            }
            else
            {
                ddlUserId.DataSource = null;
                ddlUserId.DataBind();
            }

        }

        private void BindDesignation()
        {

            DataSet ds = nsds.GetDesignationname();
            if (Common.IsValidDataSet(ds))
            {
                ddldesignation.DataSource = ds;
                ddldesignation.DataTextField = "Designations";
                ddldesignation.DataValueField = "DesignationID";
                ddldesignation.DataBind();
            }
            else
            {
                ddldesignation.DataSource = null;
                ddldesignation.DataBind();
            }

        }

        protected void gvNotification_RowDataBound(object sender, GridViewRowEventArgs e)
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
                string Userid = ddlUserId.SelectedValue.ToString();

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
                }
                if (ckbox_Web == "True"|| ckbox_Web == "true")
                {
                    ckboxWeb.Checked = true;
                }
                else
                {
                    ckboxWeb.Checked = false;
                }
                if (ckbox_SMS == "True" || ckbox_SMS == "true")
                {
                    ckboxSMS.Checked = true;
                }
                else
                {
                    ckboxSMS.Checked = false;
                }

            }
        }

        protected void ddlUserId_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvNotification.DataSource = null;
            gvNotification.DataBind();
            if (ddlUserId.SelectedIndex > 0)
            {
                GetData();
            }
            else
            {
                gvNotification.DataSource = null;
                gvNotification.DataBind();
            }
        }

        //protected void ddlSeacrchBy_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    lblUserId.Visible = false;
        //    ddlUserId.Visible = false;
        //    lbldesignation.Visible = false;
        //    ddldesignation.Visible = false;
        //    if (ddlSeacrchBy.SelectedValue == "0")
        //    {
        //        lblUserId.Visible = false;
        //        ddlUserId.Visible = false;
        //        lbldesignation.Visible = false;
        //        ddldesignation.Visible = false;
        //    }


        //    if (ddlSeacrchBy.SelectedValue == "1")
        //    {
        //        BindDesignation();
        //        lbldesignation.Visible = true;
        //        ddldesignation.Visible = true;
        //    }


        //    if (ddlSeacrchBy.SelectedValue == "2")
        //    {
        //        UserBind();
        //        lblUserId.Visible = true;
        //        ddlUserId.Visible = true;
        //        BindDesignation();
        //        lbldesignation.Visible = true;
        //        ddldesignation.Visible = true;
        //    }

        //}

        protected void ddldesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataSet ds = nsds.GetusernameByDesignation(ddldesignation.SelectedValue);
            if (Common.IsValidDataSet(ds))
            {
                ddlUserId.DataSource = ds;
                ddlUserId.DataTextField = "Name";
                ddlUserId.DataValueField = "UserID";
                ddlUserId.DataBind();
            }
            else
            {
                ddlUserId.DataSource = null;
                ddlUserId.DataBind();
            }

            if (ddldesignation.SelectedValue == "0")
            {
                UserBind();
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (ddlUserId.SelectedValue=="0")
            {
                uscMsgBox1.AddMessage("Select the User Please", uscMsgBox.enmMessageType.Attention);
            }
            else
            {
                int ds = 0;
                int ds1 = 0;
                ds = nsds.ResetValues(ddlUserId.SelectedValue);
                if (ds > 0)
                {
                    foreach (GridViewRow gv in gvNotification.Rows)
                    {
                        CheckBox ckboxEmail = (CheckBox)gv.FindControl("ckboxEmail");
                        CheckBox ckboxWeb = (CheckBox)gv.FindControl("ckboxWeb");
                        CheckBox ckboxSMS = (CheckBox)gv.FindControl("ckboxSMS");
                        Label lblid = (Label)gv.FindControl("lblid");
                        string UpdatedBy = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserId"];
                        string userid = ddlUserId.SelectedValue.ToString();
                        string ckbox_Email = ckboxEmail.Checked.ToString();
                        string ckbox_Web = ckboxWeb.Checked.ToString();
                        string ckbox_SMS = ckboxSMS.Checked.ToString();
                        string Id = lblid.Text;

                        ds1 = nsds.SetValues(userid, ckbox_Email, ckbox_SMS, ckbox_Web, Id, UpdatedBy);

                    }
                    if (ds1 > 0)
                    {
                        uscMsgBox1.AddMessage("Added to the list ", uscMsgBox.enmMessageType.Success);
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
}