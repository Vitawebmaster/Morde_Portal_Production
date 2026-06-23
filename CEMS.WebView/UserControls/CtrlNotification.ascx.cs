using System;
using System.Data;
using CEMS.WebView.ExtensionMethod;
using CEMS.DataAccess;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Web.Services;

namespace CEMS.WebView.UserControls
{
    public partial class CtrlNotification : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bind();
            }
        }
        private void Bind()
        {
            MasterDataAccess MDA = new MasterDataAccess();
            string UserId = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
            DataSet ds = new DataSet();
            ds = MDA.GetApprovalCount(UserId);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtNotificationCount.Text = ds.Tables[0].Rows.Count.ToString();
                txtNotificationCount.Visible = true;
                rptNotification.DataSource = ds;
                rptNotification.DataBind();

            }
            else
            {
                txtNotificationCount.Visible = false;
                txtNotificationCount.Text = "";
            }

            // SetNavigateURL();
        }

        private void SetNavigateURL()
        {
            foreach (RepeaterItem item in rptNotification.Items)
            {
                var hdnType = item.FindControl("hdnType") as HiddenField;
                var lnk = item.FindControl("lnkNavigate") as LinkButton;
                if (hdnType.Value == "Phyical Inventory")
                {
                    lnk.PostBackUrl = "/PIAdvanceApproval.aspx";
                    //lnk.NavigateUrl = "/PIAdvanceApproval.aspx";
                }
                if (hdnType.Value == "Stock Disposition")
                {
                    if (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"] == "43")
                    {
                        lnk.PostBackUrl = "/StockDistributionArrroval_BackOffice.aspx";
                        // lnk.NavigateUrl = "/StockDistributionArrroval_BackOffice.aspx";
                    }
                    else
                    {
                        lnk.PostBackUrl = "/StockDispositionApprovalNew.aspx";
                        // lnk.NavigateUrl = "/StockDispositionApprovalNew.aspx";
                    }

                }
                if (hdnType.Value == "Sample Approval (Factory)")
                {
                    lnk.PostBackUrl = "/SampleRequestApproval_Factory.aspx";
                    // lnk.NavigateUrl = "/SampleRequestApproval_Factory.aspx";
                }
                if (hdnType.Value == "Sample Approval (Back Office)")
                {
                    lnk.PostBackUrl = "/SampleRequestForSalesEmployeeApprovalList.aspx";
                    // lnk.NavigateUrl = "/SampleRequestForSalesEmployeeApprovalList.aspx";
                }
                if (hdnType.Value == "Sample Request(Back From HQ)")
                {
                    lnk.PostBackUrl = "/SampleRequestListForSalesEmployee.aspx";
                    // lnk.NavigateUrl = "/SampleRequestListForSalesEmployee.aspx";
                }
                if (hdnType.Value == "Leave Approval")
                {
                    lnk.PostBackUrl = "/LeaveApprovalNew.aspx";
                    // lnk.NavigateUrl = "/LeaveApprovalNew.aspx";
                }
                if (hdnType.Value == "Expence")
                {
                    lnk.PostBackUrl = "/ExpenseApprovalNew.aspx";
                    // lnk.NavigateUrl = "/ExpenseApprovalNew.aspx";
                }

                if (hdnType.Value == "Purchase Orders")
                {
                    lnk.PostBackUrl = "";
                }

                if (hdnType.Value == "Goods Receipt")
                {
                    lnk.PostBackUrl = "";
                }

                if (hdnType.Value == "Phyical Inventory")
                {
                    lnk.PostBackUrl = "";
                }

                if (hdnType.Value == "Stock Disposition")
                {
                    lnk.PostBackUrl = "";
                }
                if (hdnType.Value == "Payment Notification")
                {
                    lnk.PostBackUrl = "";
                }
                //if (hdnType.Value == "Tasks")
                //{
                //    lnk.PostBackUrl = "/Tasks.aspx";
                //}

            }



        }

        private void BindNotification(string hdnType)
        {

            MasterDataAccess MDA = new MasterDataAccess();
            string UserId = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
            DataSet ds = new DataSet();
            ds = MDA.GetApprovalCountPerModule(UserId, hdnType);
            if (ds.Tables[0].Rows.Count > 0)
            {
                RptNotificationList.DataSource = ds;
                RptNotificationList.DataBind();

            }
            else
            {
                txtNotificationCount.Visible = false;
                txtNotificationCount.Text = "";
            }
        }

        //protected void displayTutorial_Click(object sender, EventArgs e)
        //{
        //    foreach (RepeaterItem item in rptNotification.Items)
        //    {
        //        var hdnType = item.FindControl("hdnType") as HiddenField;
        //        if (hdnType.Value == "Purchase Orders")
        //        {
        //            //string UserId = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
        //            //string DesignationId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
        //            //MasterDataAccess MDA = new MasterDataAccess();
        //            //DataSet ds = new DataSet();
        //            //ds = MDA.UpdateReadStatus(DesignationId, UserId);
        //            BindNotification(hdnType.Value);

        //        }
        //        if (hdnType.Value == "Goods Receipt")
        //        {
        //            //string UserId = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
        //            //string DesignationId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
        //            //MasterDataAccess MDA = new MasterDataAccess();
        //            //DataSet ds = new DataSet();
        //            //ds = MDA.UpdateReadStatus(DesignationId, UserId);
        //            BindNotification(hdnType.Value);

        //        }

        //    }

        //    //Bind();
        //}


        protected void lnkNavigate_Click(object sender, EventArgs e)
        {
            Response.Redirect("Notification.aspx");
        }

    }
}