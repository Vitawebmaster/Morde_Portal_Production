using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using System.Configuration;
using CEMS.Utility.DataAccessUtility;
using System.Globalization;
using System.IO;
using CEMS.DataAccess;
using CEMS.WebView.UserControls;

using System.Web.UI.WebControls.WebParts;

namespace CEMS.WebView
{
    public partial class PJPAdmin : System.Web.UI.Page
    {
        PJPAdminDataAccess pJPAdminDataAccess = new PJPAdminDataAccess();
        PJPAdminDTO pJPAdminDTO = new PJPAdminDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            if (!IsPostBack == true)
            {
                string UName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                Session["UserName"] = UName.ToString();

                string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                Session["UserID"] = UID.ToString();
             
                FillddlRegionName();
                SetData();
            }
        }


        private void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("PJPMaster.aspx");
            }
            else
            {

            }
        }

        protected void btnBACK_Click(object sender, EventArgs e)
        {
            Response.Redirect("PJPMaster.aspx");
        }
        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "PJP Admin";
        }
        private void FillddlRegionName()
        {
            DataSet ds = pJPAdminDataAccess.FillddlRegionName();
            if (Common.IsValidDataSet(ds))
            {
                ddlRegionName.DataSource = ds;
                ddlRegionName.DataTextField = "RegionName";
                ddlRegionName.DataValueField = "RegionID";
                ddlRegionName.DataBind();
            }
            else
            {
                ddlRegionName.DataSource = null;
                ddlRegionName.DataBind();
            }
            ddlRegionName.Items.Insert(0, "Select");
        }

       
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                pJPAdminDTO.CitiesMarketName = txtCitiesMarketName.Text;
                pJPAdminDTO.RegionName = ddlRegionName.SelectedValue.ToString();
                pJPAdminDTO.FirstMonth = txtFirstMonth.Text;
                pJPAdminDTO.SecondMonth = txtSecondMonth.Text;
                pJPAdminDTO.ThirdMonth = txtThirdMonth.Text;
                pJPAdminDTO.UserID = Session["UserID"].ToString();
                bool result = pJPAdminDataAccess.Insert(pJPAdminDTO);
                if (result == true)
                {
                    uscMsgBox1.AddMessage1("Record Saved Successfully : ", uscMsgBox.enmMessageType.Success, true, "");
                }
                else
                {
                    uscMsgBox1.AddMessage1("Record Already Exists!!!", uscMsgBox.enmMessageType.Success, true, "");
                }
            }
        }
    }

}