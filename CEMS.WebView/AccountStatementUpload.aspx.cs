using OfficeOpenXml;
using System.Collections.Generic;
using System;
using System.IO;
using CEMS.Test.ExtensionMethod;
using CEMS.DTO.AccountStatement;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Configuration;
using System.Web.UI.WebControls;
using CEMS.DataAccess;

namespace CEMS.WebView
{
    public partial class AccountStatementUpload : System.Web.UI.Page
    {
        AccountStatementForOpenItemDto itemclose = new AccountStatementForOpenItemDto();
       // public static int DealerID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                hfUserID.Value = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                txtName.Text = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                //Session["DealerID"] = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);

                SetData();
                
            }
        }

        private void SetData()
        {
         
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Account Statement Upload";
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            //itemclose.DealerID = Convert.ToInt32(Session["DealerID"]);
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

                    //dt.Columns.Add(new DataColumn("UserID", typeof(Int32)));
                    //for (int i = 0; i < dt.Rows.Count; i++)
                    //{
                    //    DataRow row = dt.NewRow();
                    //    //row("UserID") = i + ". row";
                    //    row[i]["UserID"]= Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                    //    dt.Rows.Add(row);
                    //}


                    if (ddlAS.SelectedValue == "2")
                    {
                        SaveExcelCloseData(ExcelPackageExtensions.ValidateAndGenerateCloseAccountListFromDataTable(dt), FileName);
                    }

                    if (ddlAS.SelectedValue == "3")
                    {
                        SaveExcelOpenData(ExcelPackageExtensions.ValidateAndGenerateOpenAccountListFromDataTable(dt), FileName);
                    }

                }
            }
        }



        private void SaveExcelCloseData(List<AccountStatementForCloseItemDTo> listOfClosedAccountStatement,string filename)
        {
            try
            {
                var service = new AccountStatementDataAccess();
                var userID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
                service.SaveCloseAccountStatement(listOfClosedAccountStatement, Convert.ToInt32(userID), filename);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        private void SaveExcelOpenData(List<AccountStatementForOpenItemDto> listOfOpenAccountStatement,string filename)
        {
            try
            {
                var service = new AccountStatementDataAccess();
                var userID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
                service.SaveOpenAccountStatement(listOfOpenAccountStatement, Convert.ToInt32(userID),filename);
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