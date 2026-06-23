using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.WebView.ExtensionMethod;

namespace CEMS.WebView.ViewModel
{
    public class BaseUI : System.Web.UI.Page
    {
        //constructor will call automatically
        //but function needs to call explicitly
        //find virtula function

        protected void OnCustomInit()
        {
            if (CookieInformationExtesionMethod.IsCookieNull())
            {
                Response.Redirect("NewLogin.aspx");
            }
        }
    }
}
