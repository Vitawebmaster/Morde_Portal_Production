using OfficeOpenXml;
using System;
using System.IO;
using CEMS.Test.ExtensionMethod;
using CEMS.DTO.Invoice;
using CEMS.DataAccess;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;


using CEMS.WebView.ExtensionMethod;


namespace CEMS.WebView
{
    public partial class InvoiceUploading : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Invoice Uploading";

                hfUserID.Value = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                txtName.Text = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (FileUpload1.HasFile)
            {
                if (Path.GetExtension(FileUpload1.FileName) == ".xlsx")
                {
                    string Extension = Path.GetExtension(FileUpload1.FileName);
                    string FileName = FileUpload1.FileName;

                    ExcelPackage package = new ExcelPackage(FileUpload1.FileContent);
                    DataTable dt = package.ToDataTable();
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                    SaveExcelData(ExcelPackageExtensions.ValidateAndGenerateListFromDataTable(dt), FileName);
                  //just for display purpose

                }
            }
        }

        private void SaveExcelData(InvoiceDto invoice,string FileName)
        {
            try
            {
                var service = new InvoiceUploadDataAccess();
                service.SaveInvoice(invoice, CookieInformationExtesionMethod.GetCookieInfo().UserId, FileName);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            GridView1.DataSource = null;
            GridView1.DataBind();
        }
    }
}