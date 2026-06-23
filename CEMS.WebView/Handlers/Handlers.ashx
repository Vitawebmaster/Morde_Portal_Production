<%@ WebHandler Language="C#" Class="AutoComplete" %>

using System;
using System.Web;

public class AutoComplete : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) {
        
        string Input = context.Request.Form["Initials"];
        string SearchType = context.Request.Form["SearchType"];

        if (Input != "")
        {
            System.Web.Script.Serialization.JavaScriptSerializer oSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            string JSon = "";

            switch (SearchType)
            {
                case "Customer":
                    {
                        JSon = oSerializer.Serialize(GetCustomers(Input));
                        break;
                    }
                default:
                    break;
            }



            context.Response.Write(JSon);
        }
        else
        {
            context.Response.Write("");
        }
        
    }

    public string GetCustomers(string Input)
    {
        System.Data.DataSet dsCustomers = Common.GetCustomersAjax(Input);
        int Rows = 0;
        string Html = "";
        string CustomerName = "";
        string CustomerID = "";
        if (Common.IsValidDataSet(dsCustomers))
        {
            Rows = dsCustomers.Tables[0].Rows.Count;

            for (int i = 0; i < Rows; i++)
            {
                CustomerID = dsCustomers.Tables[0].Rows[i]["CustomerID"].ToString();
                CustomerName = dsCustomers.Tables[0].Rows[i]["CustomerName"].ToString();

                Html += "<div class='AjaxResult' data-id='" + CustomerID + "'>" +
                             CustomerName +
                        "</div>";
            }
        }

        return Html;
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}