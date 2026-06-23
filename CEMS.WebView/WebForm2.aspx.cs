using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{

    public partial class WebForm2 : System.Web.UI.Page
    {
       
        protected void Page_Load(object sender, EventArgs e)
        {

            
        }

        //protected void btnmac_Click(object sender, EventArgs e)
        //{
        //    // string ip = null;
        //    WebClient client = new WebClient();
        //    // Add a user agent header in case the requested URI contains a query.
        //    client.Headers.Add("user-agent", "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; .NET CLR1.0.3705;)");
        //    try
        //    {

        //        string baseurl = "http://checkip.dyndns.org/";


        //        Stream data = client.OpenRead(baseurl);
        //        StreamReader reader = new StreamReader(data);
        //        string s = reader.ReadToEnd();

        //        s = s.Replace("<html><head><title></title></head><body>", "").Replace("</body></html>", "").ToString();
        //        int i = s.IndexOf(':');
        //        // Remainder of string starting at ':' then one more space that's why i added +1
        //        string d = s.Substring(i + 1);
        //        // string host;
        //        // host = System.Net.Dns.GetHostEntry(d).HostName;
        //        lblIP.Text = d.Trim();

        //        // LblIPaddress.Text = s;
        //        //  return   ip = s;
        //        // return ip = d.Trim();
        //        Label1.Text = s;
        //        data.Close();
        //        reader.Close();


        //        string ip = null;
        //        ip = d.Trim();


        //        //XmlDocument doc = new XmlDocument();
        //        //doc.Load("http://www.freegeoip.net/xml");
        //        //XmlNodeList nodeLstCity = doc.GetElementsByTagName("City");
        //        //XmlNodeList nodeLstCountryName = doc.GetElementsByTagName("CountryName");
        //        ////  localIP = "" + nodeLstCity[0].InnerText + "<br>" + localIP;
        //        ////localIP = "" + nodeLstCountryName[0].InnerText + "<br>" + localIP;
        //        ////localIP1 = "" + nodeLstCity[0].InnerText + "<br>" + localIP;
        //        //ViewState["Country"] = nodeLstCountryName[0].InnerText;
        //        //ViewState["City"] = nodeLstCity[0].InnerText;
        //        //Response.Write(ViewState["City"]);
        //        //Response.Write(ViewState["Country"]);

        //        //GeoService.GeoIPService service = new GeoService.GeoIPService();
        //        //GeoService.GeoIP output = service.GetGeoIP(d.Trim());
        //        //lblCountry.Text = "Country: " + output.CountryName;
        //        //lblCity.Text = "City: " + output.CityName;
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}



    }
}



