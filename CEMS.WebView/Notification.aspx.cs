using CEMS.DataAccess;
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
    public partial class Notification : System.Web.UI.Page
    {
        NotificationDataAccess NDA = new NotificationDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bind();
            }
        }



        private void Bind()
        {
            NotificationDataAccess NDA = new NotificationDataAccess();
            string UserId = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
            DataSet ds = new DataSet();
            ds = NDA.Getnotifications(UserId);
            if (ds.Tables[0].Rows.Count > 0)
            {

                gvNotification.DataSource = ds;
                gvNotification.DataBind();

            }

        }

        protected void gvNotification_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "cmdDetails":
                    Assignto(commandArgs);
                    break;

                  

            }
        }

        private void Assignto(string commandArgs)
        {
            
            string UserId = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
            DataSet ds = new DataSet();
            ds = NDA.GetnotificationDetails(UserId, commandArgs);
            if (ds.Tables[0].Rows.Count > 0)
            {

                gvgetnotification.DataSource = ds;
                gvgetnotification.DataBind();

            }
        }

        protected void gvNotification_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblType = (Label)e.Row.FindControl("lblType");
                LinkButton lnkcmDetails = (LinkButton)e.Row.FindControl("lnkcmDetails");
                if (lblType.Text == "Phyical Inventory" || lblType.Text== "Stock Disposition" || lblType.Text== "Sample Request(Back From HQ)" || lblType.Text== "Leave Approval" || lblType.Text== "Expence" || lblType.Text== "Sample Approval (Back Office)" ||lblType.Text== "Sample Approval (Factory)" )
                {
                    lnkcmDetails.Visible = false;
                }
            }
        }

        protected void gvgetnotification_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
          //  string commandArgs = e.CommandArgument.ToString();
            string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });

            string Type = commandArgs[0];
            string No = commandArgs[1];

            switch (e.CommandName)
            {
                case "cmdDelete":
                    Delete(Type, No);
                    break;
                    
            }
        }

        private void Delete(string Type, string No)
        {

            if(Type == "Purchase Orders")
            {
                DeletePO(No);
            }

            if (Type == "Goods Receipt")
            {
                DeleteGoodsReceipt(No);
            }

            if (Type == "Goods Receipt Reversal")
            {
                DeleteGRReversal(No);
            }

            if (Type == "Payment Notification")
            {
                DeletePaymentNotification(No);
            }

            if (Type == "Stock Disposition Created")
            {
                DeleteStockDisposition(No);
            }

            if (Type == "Phyical Inventory Created")
            {
                DeletePI(No);
            }

            if (Type == "Customer Resturn")
            {
                DeleteCustomerReturn(No);
            }

            if (Type == "Sales Order")
            {
                DeleteSalesOrder(No);
            }

            if (Type == "Push To Process")
            {
                DeletePushProcess(No);
            }

        }

        private void DeletePushProcess(string No)
        {
            int ds = 0;
            string UserId = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
            string Designation = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"]);
            ds = NDA.TempDeletePushProcess(UserId, Designation,No);
            if(ds > 0)
            {
                string commandArgs = "Push To Process";
                DataSet ds1 = new DataSet();
                ds1 = NDA.GetnotificationDetails(UserId, commandArgs);
                if (ds1.Tables[0].Rows.Count > 0)
                {

                    gvgetnotification.DataSource = ds1;
                    gvgetnotification.DataBind();
                    Bind();
                }
            }
           
        }

        private void DeleteSalesOrder(string No)
        {
            int ds = 0;
            string UserId = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
            string Designation = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"]);
            ds = NDA.TempDeleteSalesOrder(UserId, Designation,No);

            if (ds > 0)
            {
                string commandArgs = "Sales Order";
                DataSet ds1 = new DataSet();
                ds1 = NDA.GetnotificationDetails(UserId, commandArgs);
                if (ds1.Tables[0].Rows.Count > 0)
                {

                    gvgetnotification.DataSource = ds1;
                    gvgetnotification.DataBind();

                    Bind();
                }
            }
        }

        private void DeleteCustomerReturn(string No)
        {
            int ds = 0;
            string UserId = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
            string Designation = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"]);
            ds = NDA.TempDeleteCustomerReturn(UserId, Designation,No);

            if (ds > 0)
            {
                string commandArgs = "Customer Resturn";
                DataSet ds1 = new DataSet();
                ds1 = NDA.GetnotificationDetails(UserId, commandArgs);
                if (ds1.Tables[0].Rows.Count > 0)
                {

                    gvgetnotification.DataSource = ds1;
                    gvgetnotification.DataBind();

                    Bind();

                }
            }
        }

        private void DeletePI(string No)
        {
            int ds = 0;
            string UserId = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
            string Designation = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"]);
            ds = NDA.TempDeletePI(UserId, Designation,No);

            if (ds > 0)
            {
                string commandArgs = "Phyical Inventory Created";
                DataSet ds1 = new DataSet();
                ds1 = NDA.GetnotificationDetails(UserId, commandArgs);
                if (ds1.Tables[0].Rows.Count > 0)
                {

                    gvgetnotification.DataSource = ds1;
                    gvgetnotification.DataBind();

                    Bind();

                }
            }
        }

        private void DeleteStockDisposition(string No)
        {
            int ds = 0;
            string UserId = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
            string Designation = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"]);
            ds = NDA.TempDeleteStockDisposition(UserId, Designation,No);

            if (ds > 0)
            {
                string commandArgs = "Stock Disposition Created";
                DataSet ds1 = new DataSet();
                ds1 = NDA.GetnotificationDetails(UserId, commandArgs);
                if (ds1.Tables[0].Rows.Count > 0)
                {

                    gvgetnotification.DataSource = ds1;
                    gvgetnotification.DataBind();

                    Bind();

                }
            }
        }

        private void DeletePaymentNotification(string No)
        {
            int ds = 0;
            string UserId = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
            string Designation = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"]);
            ds = NDA.TempDeletePaymentNotification(UserId, Designation,No);

            if (ds > 0)
            {
                string commandArgs = "Payment Notification";
                DataSet ds1 = new DataSet();
                ds1 = NDA.GetnotificationDetails(UserId, commandArgs);
                if (ds1.Tables[0].Rows.Count > 0)
                {

                    gvgetnotification.DataSource = ds1;
                    gvgetnotification.DataBind();

                    Bind();

                }
            }
        }

        private void DeleteGRReversal(string No)
        {
            int ds = 0;
            string UserId = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
            string Designation = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"]);
            ds = NDA.TempDeleteGRReversal(UserId, Designation,No);

            if (ds > 0)
            {
                string commandArgs = "Goods Receipt Reversal";
                DataSet ds1 = new DataSet();
                ds1 = NDA.GetnotificationDetails(UserId, commandArgs);
                if (ds1.Tables[0].Rows.Count > 0)
                {

                    gvgetnotification.DataSource = ds1;
                    gvgetnotification.DataBind();

                    Bind();

                }
            }
        }

        private void DeleteGoodsReceipt(string No)
        {
            int ds = 0;
            string UserId = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
            string Designation = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"]);
            ds = NDA.TempDeleteGoodsReceipt(UserId, Designation,No);

            if (ds > 0)
            {
                string commandArgs = "Goods Receipt";
                DataSet ds1 = new DataSet();
                ds1 = NDA.GetnotificationDetails(UserId, commandArgs);
                if (ds1.Tables[0].Rows.Count > 0)
                {

                    gvgetnotification.DataSource = ds1;
                    gvgetnotification.DataBind();

                    Bind();

                }
            }
        }

        private void DeletePO(string No)
        {
            int ds = 0;
            string UserId = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
            string Designation = Convert.ToString(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"]);
            ds = NDA.TempDeletePo(UserId, Designation,No);

            if (ds > 0)
            {
                string commandArgs = "Purchase Orders";
                DataSet ds1 = new DataSet();
                ds1 = NDA.GetnotificationDetails(UserId, commandArgs);
                if (ds1.Tables[0].Rows.Count > 0 && ds1!=null)
                {

                    gvgetnotification.DataSource = ds1;
                    gvgetnotification.DataBind();

                    Bind();

                }
            }
        }
    }
}
