using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OfficeOpenXml;
using System.IO;
using CEMS.DataAccess;
using System.Data;
using System.Configuration;
using CEMS.WebView.ExtensionMethod;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;
using CEMS.Test.ExtensionMethod;
using CEMS.DTO.CustomerMasterUpload;


namespace CEMS.WebView
{
    public partial class CustomerMasterUpload : System.Web.UI.Page
    {
        int dealerid;
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack)
            {

                hfDealerID.Value = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                hfDealerID.Value = dealerid.ToString();
                SetData();
            }
        }

        public void SetData()
        {
            BindDistributor();

        }
        protected void BindDistributor()
        {
            var service = new CustomerMasterUploadDataAccess();
            DataSet ds1 = new DataSet();
            ds1 = service.FillDropdown();

            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlDistributor.DataSource = ds1.Tables[0];
                ddlDistributor.DataTextField = "DealerName";
                ddlDistributor.DataValueField = "DealerID";
                ddlDistributor.DataBind();
            }

        }

        protected void ddlDistributor_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        //    var service = new CustomerMasterUploadDataAccess();
        //    int dealerID = 0;
        //    if (ddlDistributor.SelectedIndex > 1)
        //    {
        //        dealerID = Convert.ToInt32(ddlDistributor.SelectedValue);
        //        DataSet ds = service.GetWareHouseForDealer(dealerID);
        //        if (ds != null && ds.Tables[0].Rows.Count > 0)
        //        {
        //            ddlWarehouse.DataSource = ds.Tables[0];
        //            ddlWarehouse.DataTextField = "WHName";
        //            ddlWarehouse.DataValueField = "WHID";
        //            ddlWarehouse.DataBind();
        //            if (ds.Tables[0].Rows.Count == 1)
        //            {
        //                ddlWarehouse.SelectedIndex = 1;
        //            }
        //            lblWareHouse.Visible = true;
        //            ddlWarehouse.Visible = true;
        //        }
        //        else
        //        {
        //            lblWareHouse.Visible = false;
        //            ddlWarehouse.Visible = false;
        //        }

        //    }

        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (FileUpload.HasFile)
            {
                if (Path.GetExtension(FileUpload.FileName) == ".xlsx")
                {                    
                    string Extension = Path.GetExtension(FileUpload.FileName);
                    string FileName = FileUpload.FileName;
                    ExcelPackage package = new ExcelPackage(FileUpload.FileContent);
                    DataTable dt = package.ToDataTable();
                    int GSTRegCol = 53,SEZCusCol=54; //Put your column X number here                    
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (dt.Rows[i][GSTRegCol].ToString() == "1"|| (dt.Rows[i][GSTRegCol].ToString()).ToUpper() == "YES")
                        { dt.Rows[i][GSTRegCol] = "Yes"; }
                        else if(dt.Rows[i][GSTRegCol].ToString() == "0" || (dt.Rows[i][GSTRegCol].ToString()).ToUpper() == "NO")
                        { dt.Rows[i][GSTRegCol] = "No"; }

                        if (dt.Rows[i][SEZCusCol].ToString() == "1"|| (dt.Rows[i][SEZCusCol].ToString()).ToUpper() == "YES")
                        { dt.Rows[i][SEZCusCol] = "Yes"; }
                        else if (dt.Rows[i][SEZCusCol].ToString() == "0"|| (dt.Rows[i][SEZCusCol].ToString()).ToUpper() == "NO")
                        { dt.Rows[i][SEZCusCol] = "No"; }
                    }
                    gvQuickSaleUpload.DataSource = dt;
                    gvQuickSaleUpload.DataBind();
                    UploadExcelData(ExcelPackageExtensions.ValidateAndUploadfromCustomerExcel(dt), FileName);                    
                }
            }
        }

        private void UploadExcelData(List<CustomerMasterUploadDTO> list, string fileName)
        {
            try
            {
                var service = new CustomerMasterUploadDataAccess();
                 service.SaveUploadedData(list, Convert.ToInt32(ddlDistributor.SelectedValue), CookieInformationExtesionMethod.GetCookieInfo().UserId, fileName);

            }
            catch (Exception ex)
            {

                throw ex;

            }
        }
    }
}