using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using CEMS.DataAccess;
using System.Configuration;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class MFPLNewsView : System.Web.UI.Page
    {
        MFPLNewsViewDataAccess mfplView = new MFPLNewsViewDataAccess();
        MFPLNewsDto mfpldto = new MFPLNewsDto();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillGrid();
            }

        }

        public void FillGrid()

        {
            string assignto;
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            if (DID == "1")
            {
                assignto = "2";
            }
            else
            {
                assignto = "3";
            }

            mfpldto.userid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            DataSet ds = mfplView.FillGrid(assignto, mfpldto);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvMFPLNewsView.DataSource = ds;
                    gvMFPLNewsView.DataBind();
                    gvMFPLNewsView.UseAccessibleHeader = true;
                    gvMFPLNewsView.HeaderRow.TableSection = TableRowSection.TableHeader;

                }
                else
                {
                    gvMFPLNewsView.DataSource = null;
                    gvMFPLNewsView.DataBind();
                }
            }
            catch { }
        }

        protected void gvMFPLNewsView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = sender as GridView;
            string commandArgs = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "YoutubeLink":
                    string commandArgs3 = e.CommandArgument.ToString();

                    break;

                case "cmdView":
                    string commandArgs1 = e.CommandArgument.ToString();
                    Response.Redirect("NewsReader.aspx?id=" + commandArgs1 + "&CommandType = View");
                    break;

                case "cmdDelete":
                    string commandArgs2 = e.CommandArgument.ToString();
                    Session["commandArgs2"] = commandArgs2;
                    DeleteNewsReader(commandArgs2);
                    break;

            }
        }

        private void DeleteNewsReader(string id)
        {

            mfpldto.userid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            mfpldto.Status = "1";
            DataSet ds = mfplView.InsertStatus(id, mfpldto);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                uscMsgBox2.AddMessage2("Record Deleted Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");
                FillGrid();
            }
            else

            {
                uscMsgBox2.AddMessage2("Some Error Occured", uscMsgBox.enmMessageType.Success, true, "");
                FillGrid();
            }
            
        }
    }
}