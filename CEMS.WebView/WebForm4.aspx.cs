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
using CEMS.DTO; 


namespace CEMS.WebView
{
    public partial class WebForm4 : System.Web.UI.Page
    {

        StockDataAccess StockDataAccess = new StockDataAccess();
        StockUploadDTO StockUploadDTO = new StockUploadDTO();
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
            var service = new QuickSaleUploadDataAccess();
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

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (FileUpload.HasFile)

            {
                if (Path.GetExtension(FileUpload.FileName) == ".xlsx")
                {
                    if (Path.GetExtension(FileUpload.FileName) == ".xlsx")
                    {
                        string Extension = Path.GetExtension(FileUpload.FileName);
                        string FileName = FileUpload.FileName;
                        ExcelPackage package = new ExcelPackage(FileUpload.FileContent);
                        DataTable dt = package.ToDataTable();
                        gvstockUpload.DataSource = dt;
                        gvstockUpload.DataBind();


                        //StockUploadDTO.closingstock= dt.Rows[0]["Closing Stock"].ToString();
                        //StockUploadDTO.Description = dt.Rows[0]["Description"].ToString();
                        //StockUploadDTO.MAP = dt.Rows[0]["MAP"].ToString();
                        //StockUploadDTO.Stockvalue = dt.Rows[0]["Stock value"].ToString();
                        //StockUploadDTO.SAPCODE = dt.Rows[0]["SAP Code"].ToString();
                        //    result = schemesDataAccess.InsertDiscountSchemes(schemesDTO);
                        //  string a = dt.Rows[0]["SAP Code"].ToString();
                      

                        UploadExcelData(ExcelPackageExtensions.ValidateAndUploadstock(dt), FileName);
                       
                    }
                }
            }
        }

        private void UploadExcelData(List<StockUploadDTO> list, string fileName)
        {
            try
            {
                StockUploadDTO.DealerID = ddlDistributor.SelectedValue.ToString();
                StockUploadDTO.warehouse = ddlWarehouse.SelectedValue.ToString();
                var service = new StockDataAccess();
                service.Uploadstock(list,fileName, StockUploadDTO);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            // throw new NotImplementedException();
            //lblMsg.ForeColor = System.Drawing.Color.Red;

            //lblMsg.Text = "File Upload successfully";
            // throw new NotImplementedException();
        }

       

        protected void ddlDistributor_SelectedIndexChanged(object sender, EventArgs e)
        {
            var service = new QuickSaleUploadDataAccess();
            int dealerID = 0;
            if (ddlDistributor.SelectedIndex > 1)
            {
                dealerID = Convert.ToInt32(ddlDistributor.SelectedValue);
                DataSet ds = service.GetWareHouseForDealer(dealerID);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    ddlWarehouse.DataSource = ds.Tables[0];
                    ddlWarehouse.DataTextField = "WHName";
                    ddlWarehouse.DataValueField = "WHID";
                    ddlWarehouse.DataBind();
                    if (ds.Tables[0].Rows.Count == 1)
                    {
                        ddlWarehouse.SelectedIndex = 1;
                    }
                    lblWareHouse.Visible = true;
                    ddlWarehouse.Visible = true;
                }
                else
                {
                    lblWareHouse.Visible = false;
                    ddlWarehouse.Visible = false;
                }

            }
        }
    }
}