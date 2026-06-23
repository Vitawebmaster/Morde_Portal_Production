using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CEMS.DataAccess;
using System.Configuration;

namespace CEMS.WebView
{
    public partial class SurveyCreate : System.Web.UI.Page
    {
       
        SurveyListDataAccess SLDA = new SurveyListDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
               
               
                if (Request.QueryString["SurveyId"] != null)
                {
                    //lblSurveyId.Text = Request.QueryString["Id"].ToString();

                    DataSet ds = new DataSet();
                    ds = SLDA.getQuestions(Request.QueryString["SurveyId"].ToString());
                    if (ds != null && ds.Tables[0].Rows.Count > 0)
                    {
                        gvSurveyQuestions.DataSource = ds.Tables[0];
                        gvSurveyQuestions.DataBind();
                    }
                    else
                    {
                        gvSurveyQuestions.DataSource = null;
                        gvSurveyQuestions.DataBind();

                    }
                    if (ds != null && ds.Tables[1].Rows.Count > 0)
                    {
                        txtSurveyName.Text = ds.Tables[1].Rows[0]["SurveyName"].ToString();
                        txtStartDate.Text = ds.Tables[1].Rows[0]["StartDate"].ToString();
                        txtEndDate.Text = ds.Tables[1].Rows[0]["EndDate"].ToString();
                        txtDetails.Text = ds.Tables[1].Rows[0]["Details"].ToString();
                        btnSave.Visible = false;
                    }


                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string UserId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            int result = 0;
            result = SLDA.createSurvey(txtSurveyName.Text, txtStartDate.Text, txtEndDate.Text, txtDetails.Text, UserId);
            if (result > 0)
            {
                Response.Redirect("SurveyList.aspx");
            }
        }
    }
}