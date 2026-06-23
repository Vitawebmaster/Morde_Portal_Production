using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Web;
using CEMS.WebView.Model;

namespace CEMS.WebView.ExtensionMethod
{
    public static class CookieInformationExtesionMethod
    {
        public static CookieDetails GetCookieInfo()
        {

            CookieDetails result = null;

            if (HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"]] != null)
            {
                try
                {

                    var userId = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                    var name = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                    var roleid = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["RoleID"];
                    var RoleName = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["RoleName"];
                    var dealerId = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                    var dealerCity = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerCity"];
                    var dealerStateId = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"];
                    var priceGroup = HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["PriceGroup"];
                    result = new CookieDetails(Convert.ToInt32(userId), name, Convert.ToInt32(roleid), RoleName, Convert.ToInt32(dealerId), dealerCity, Convert.ToInt32(dealerStateId), Convert.ToInt32(priceGroup));
                }
                catch
                {
                    //Response.Redirect("Logout.aspx");
                }
            }

            return result;

        }
        public static bool IsCookieNull()
        {
            if (HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"]] == null)
            {
                return true;
            }
            return false;
        }
    }
}
