using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Globalization;


namespace CEMS.Utility.DataAccessUtility
{
    /// <summary>
    /// Summary description for Common
    /// </summary>
    public class Common
    {
        public static string AccessQuery = "";
        public static string AccessJoin = "";
        public Common()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        #region Public Implementations

        public static bool IsValidDataSet(DataSet dsToValidate)
        {
            bool isValid = false;
            if (dsToValidate != null)
            {
                foreach (DataTable dt in dsToValidate.Tables)
                {
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            isValid = true;
                            //break;
                        }
                        else
                        {
                            isValid = false;
                            break;
                        }
                    }
                    else
                    {
                        isValid = false;
                        break;
                    }
                }
            }
            return isValid;
        }

        public static string HtmlEncode(string Content)
        {
            // Change html content to encoded content
            // Encoded html will keep ASP.Net validation happy
            Content = Content.Replace("<", "{").Replace(">", "}");
            return Content;
        }

        public static string HtmlDecode(string Content)
        {
            // Change html content to encoded content
            // Encoded html will keep ASP.Net validation happy
            Content = Content.Replace("{", "<").Replace("}", ">");
            return Content;
        }


        #endregion

        public static DataSet GetCustomersAjax(string Input)
        {
            DataSet ds = new DataSet();
            string CommandString = "select CustomerID,CustomerName from CustomerMaster where IsActive=1 and CustomerName like'%" + Input + "%' order by CustomerName";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public static string GetBaseURL()
        {
            try
            {
                string tmpStr = "https://" + HttpContext.Current.Request.Url.Host;
                if (!HttpContext.Current.Request.Url.IsDefaultPort)
                    tmpStr += ":" + HttpContext.Current.Request.Url.Port;
                //  tmpStr += "/" + HttpContext.Current.Request.Url.LocalPath.Split('/')[1].ToString();
                return tmpStr + "" + HttpContext.Current.Request.Url.LocalPath.Split('/')[0].ToString();
                //string tmpStr = HttpContext.Current.Request.Url.ToString().Substring(0, HttpContext.Current.Request.Url.OriginalString.LastIndexOf(HttpContext.Current.Request.FilePath.Substring(HttpContext.Current.Request.FilePath.LastIndexOf("/"))));
                //return HttpContext.Current.Request.Url.ToString().Substring(0, HttpContext.Current.Request.Url.OriginalString.LastIndexOf(HttpContext.Current.Request.FilePath.Substring(HttpContext.Current.Request.FilePath.LastIndexOf("/"))));
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
