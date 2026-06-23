using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using CEMS.WebView.ExtensionMethod;
using CEMS.DataAccess;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Web.Services;


namespace CEMS.WebView
{
    /// <summary>
    /// Summary description for WebViewHandler
    /// </summary>
    public class WebViewHandler : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
        {

            if (context.Request.QueryString["GetSubNoti"] != "")
            {
                context.Response.ContentType = "text/plain";

                string Type = context.Request.QueryString["Type"];
                string HTML = "";
                String Click = context.Request.QueryString["Click"];
                string UserId = context.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                DataSet ds = new DataSet();
                MasterDataAccess MDA = new MasterDataAccess();
                ds = MDA.GetApprovalCountPerModule(UserId, Type);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    HTML += @"<h5 class='title'>";
                    HTML += @"" + ds.Tables[0].Rows[0]["Type"].ToString() + "";
                    HTML += @"</h5><div style='height:100%;overflow:auto'>";

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        HTML += @"<ul class='dropdown - list normal - list'>";
                        HTML += @"<li class='new'>";
                        HTML += @"<span class='label label-danger'><i class='fa fa-bolt'></i></span>";
                        HTML += @"<span class='name'>";
                        HTML += @"" + ds.Tables[0].Rows[i]["Message"].ToString() + "";
                        HTML += @"</span >";
                        HTML += @"<em class='small'></em>";
                        HTML += @"</li>";
                        HTML += @"</ul > ";
                    }
                    HTML += "</div>";
                    if (Click == "True")
                    {
                        UpdateNotification(Type, context);

                    }
                    context.Response.Write(HTML);
                }

                else
                {

                }
            }

        }

        private void UpdateNotification(string type, HttpContext context)
        {
            DataSet ds1 = new DataSet();
            MasterDataAccess MDA = new MasterDataAccess();
            DataSet dsDealerID = new DataSet();
            string UserID = Convert.ToString(context.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"]);
            string DesignationId = context.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];

            context.Response.ContentType = "text/plain";
            if (type == "Purchase Orders")
            {
                ds1 = MDA.UpdateReadStatus(DesignationId, UserID);
            }
            if (type == "Goods Receipt")
            {
                ds1 = MDA.UpdateGoodsReceiptReadStatus(DesignationId, UserID);
            }
            if (type == "Goods Receipt Reversal")
            {
                ds1 = MDA.UpdateGoodsReceiptReversalReadStatus(DesignationId, UserID);
            }

            if (type == "Payment Notification")
            {
                ds1 = MDA.UpdatePaymentNotificationReadStatus(DesignationId, UserID);
            }
            if (type == "Stock Disposition Created")
            {
                ds1 = MDA.UpdateStockDispositionReadStatus(DesignationId, UserID);
            }
            if (type == "Phyical Inventory Created")
            {
                ds1 = MDA.UpdatePIReadStatus(DesignationId, UserID);
            }
            if (type == "Customer Resturn")
            {
                ds1 = MDA.UpdateCustomerReturnReadStatus(DesignationId, UserID);
            }
            if (type == "Sales Order")
            {
                ds1 = MDA.UpdateSalesOrderReadStatus(DesignationId, UserID);
            }

            if (type == "Push To Process")
            {
                ds1 = MDA.UpdatePushToProcessReadStatus(DesignationId, UserID);
            }
            if (type == "SAP Claims Update")
            {
                ds1 = MDA.UpdateClaimsNo(DesignationId, UserID);
            }

            if (type == "Discount Matrix")
            {
                ds1 = MDA.UpdateDiscountMatrix(DesignationId, UserID);
            }
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}