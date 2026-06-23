using CEMS.Utility.DataAccessUtility;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class NotificationConfigruation : System.Web.UI.Page
    {
        NotificationConfigruationDataAccess DRDS = new NotificationConfigruationDataAccess();
        string UName;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Notification Configruation";
                setData();
            }
        }

        private void setData()
        {
            // TransactionName();
          //  FillTransactionName();
            UserName();
           
        }

        //private void FillTransactionName()
        //{
        //    DataSet ds = DRDS.GetFillTransactionName();
        //    if (Common.IsValidDataSet(ds))
        //    {
        //        gvNotificationConfig.DataSource = ds;
        //        gvNotificationConfig.DataBind();
        //        gvNotificationConfig.UseAccessibleHeader = true;
        //        gvNotificationConfig.HeaderRow.TableSection = TableRowSection.TableHeader;

        //    }
        //    else
        //    {
        //        gvNotificationConfig.DataSource = null;
        //        gvNotificationConfig.DataBind();
        //    }

        //    ds = null;
       // }

        private void UserName()
        {
            DataSet ds = DRDS.UserName();
            if (Common.IsValidDataSet(ds))
            {
                ddlUserName.DataSource = ds;
                ddlUserName.DataTextField = "Name";
                ddlUserName.DataValueField = "UserID";
                ddlUserName.DataBind();
            }
            else
            {
                ddlUserName.DataSource = null;
                ddlUserName.DataBind();
            }
        }

        protected void gvNotificationConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataSet ds = new DataSet();
                Label lblAccessModuleID = (Label)e.Row.FindControl("lblAccessModuleID");
                Label lblTitle = (Label)e.Row.FindControl("lblTitle");
                CheckBox chkNotification = (CheckBox)e.Row.FindControl("chkNotification");
                CheckBox chkEmailNotification = (CheckBox)e.Row.FindControl("chkEmailNotification");
                CheckBox chkSmsNotification = (CheckBox)e.Row.FindControl("chkSmsNotification");
                ds = DRDS.GetExistingProvision(lblAccessModuleID.Text, ddlUserName.SelectedValue);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {

                    chkNotification.Checked = Convert.ToBoolean(ds.Tables[0].Rows[0]["WebNotification"].ToString());
                    chkEmailNotification.Checked = Convert.ToBoolean(ds.Tables[0].Rows[0]["EmailNotification"].ToString());
                    chkSmsNotification.Checked = Convert.ToBoolean(ds.Tables[0].Rows[0]["SmsNotification"].ToString());

                }

            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {


            foreach (GridViewRow item in gvNotificationConfig.Rows)
            {
                DataSet ds = new DataSet();
                ddlUserName.SelectedValue.ToString();
                Label lblAccessModuleID = (Label)item.FindControl("lblAccessModuleID");
                CheckBox chboxGrid = (CheckBox)item.FindControl("chboxGrid");

                CheckBox chkNotification = (CheckBox)item.FindControl("chkNotification");
                CheckBox chkEmailNotification = (CheckBox)item.FindControl("chkEmailNotification");
                CheckBox chkSmsNotification = item.FindControl("chkSmsNotification") as CheckBox;


                if (chboxGrid.Checked == true)
                {

                    ds = DRDS.ActivateNotificationConfig(lblAccessModuleID.Text, ddlUserName.SelectedValue.ToString(), chkNotification.Checked == false ? "0" : "1", chkEmailNotification.Checked == false ? "0" : "1", chkSmsNotification.Checked == false ? "0" : "1");
                    if (Common.IsValidDataSet(ds))
                    {

                    }
                }
            }
           
                                                                                                                                                    

        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            
            DataSet ds = DRDS.GetFillGridview(ddlUserName.SelectedValue);
            if (Common.IsValidDataSet(ds))
            {
               
                gvNotificationConfig.DataSource = ds; 
                gvNotificationConfig.DataBind();
                gvNotificationConfig.UseAccessibleHeader = true;
                gvNotificationConfig.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {              
                gvNotificationConfig.DataSource = null;
                gvNotificationConfig.DataBind();
            }
            ds = null;          
          
        }

        //private void TransactionName()
        //{
        //    DataSet ds = DRDS.TransactionName();
        //    if (Common.IsValidDataSet(ds))
        //    {
        //        ddlTransacationName.DataSource = ds;
        //        ddlTransacationName.DataTextField = "Title";
        //        ddlTransacationName.DataValueField = "AccessModuleID";
        //        ddlTransacationName.DataBind();
        //    }
        //    else
        //    {
        //        ddlTransacationName.DataSource = null;
        //        ddlTransacationName.DataBind();
        //    }
        //}
    }
}