using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;

namespace CEMS.WebView
{
    public partial class PhysicalInventoryCountHelp : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string FilePath = Server.MapPath("~/UserManualPDF/3.2 Physical Inventory Count.pdf");
                WebClient User = new WebClient();
                Byte[] FileBuffer = User.DownloadData(FilePath);
                if (FileBuffer != null)
                {
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-length", FileBuffer.Length.ToString());
                    Response.BinaryWrite(FileBuffer);
                    System.IO.FileStream fs = new System.IO.FileStream(FilePath, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                    Response.End();
                    //Response.Write("<script>");
                    //Response.Write("window.open('~/LeaveApplication/41.2 LeaveManagement.pdf, '_newtab');");
                    //Response.Write("</script>");
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}