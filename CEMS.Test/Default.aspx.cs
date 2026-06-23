using OfficeOpenXml;
using System;
using System.IO;
using CEMS.Test.ExtensionMethod;
using CEMS.DTO.Invoice;
using CEMS.DataAccess;
using System.Data;

namespace CEMS.Test
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (FileUpload1.HasFile)
            {
                if (Path.GetExtension(FileUpload1.FileName) == ".xlsx")
                {
                    ExcelPackage package = new ExcelPackage(FileUpload1.FileContent);
                    DataTable dt = package.ToDataTable();
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                    SaveExcelData(ExcelPackageExtensions.ValidateAndGenerateListFromDataTable(dt));
                    
                    //just for display purpose
                   
                }
            }
        }

        private void SaveExcelData(InvoiceDto invoice)
        {
            try
            {
                var service = new InvoiceUploadDataAccess();
                service.SaveInvoice(invoice);                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}