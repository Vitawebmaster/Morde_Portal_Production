using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CEMS.DataAccess;
using CEMS.WebView.Model;
using CEMS.DTO;

namespace CEMS.WebView
{
    public partial class SurveyAssign : System.Web.UI.Page
    {
        SurveyAssignModel SAM = new SurveyAssignModel();
        SurveyListDataAccess SLDA = new SurveyListDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                SetData();
                Session.Remove("SurveyAssign");
                if (Request.QueryString["Id"] != null)
                {
                    lblSurveyId.Text = Request.QueryString["Id"].ToString();
                    DataSet ds = new DataSet();
                    ds = SLDA.getQuestions(Request.QueryString["Id"].ToString());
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
                        lblSurveyName.Text = ds.Tables[1].Rows[0]["SurveyName"].ToString();
                        lblStartDate.Text = ds.Tables[1].Rows[0]["StartDate"].ToString();
                        lblEndDate.Text = ds.Tables[1].Rows[0]["EndDate"].ToString();
                        lblDetails.Text = ds.Tables[1].Rows[0]["Details"].ToString();

                    }


                }
            }
        }

        protected void SetData()
        {
            fillAssigntoddl();
            fillStateddl();
        }

        private void fillStateddl()
        {
            DataSet ds = new DataSet();
            ds = SLDA.getState();
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                ddlState.DataSource = ds.Tables[0];
                ddlState.DataValueField = "Region_Code";
                ddlState.DataTextField = "State";
                ddlState.DataBind();
            }
        }

        private void fillAssigntoddl()
        {
            DataSet ds = new DataSet();
            ds = SLDA.getAssignTo();
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                ddlAssignTo.DataSource = ds.Tables[0];
                ddlAssignTo.DataValueField = "Id";
                ddlAssignTo.DataTextField = "AssignTo";
                ddlAssignTo.DataBind();
            }
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlState.SelectedIndex > 0)
            {
                DataSet ds = new DataSet();
                ds = SLDA.getCity(ddlState.SelectedValue.ToString());

                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    ddlcity.DataSource = ds.Tables[0];
                    ddlcity.DataValueField = "CityCode";
                    ddlcity.DataTextField = "Name";
                    ddlcity.DataBind();
                }
            }

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            SurveyAssignDTO SDTO = new SurveyAssignDTO();
            SDTO.AssignTo = ddlAssignTo.SelectedItem.Text;
            SDTO.State = ddlState.SelectedItem.Text;
            if (ddlcity.SelectedValue == "0")
            {
                SDTO.City = "All";
            }
            else
            {
                SDTO.City = ddlcity.SelectedItem.Text;
            }
            SDTO.AssignToId = ddlAssignTo.SelectedValue.ToString();
            SDTO.StateCode = ddlState.SelectedValue.ToString();
            SDTO.CityCode = ddlcity.SelectedValue.ToString();
            ManageSession(SDTO);
        }

        private void ManageSession(SurveyAssignDTO sDTO)
        {
            List<SurveyAssignDTO> listNew = new List<SurveyAssignDTO>();
            try
            {

                if (Session["SurveyAssign"] == null)
                {
                    SAM.AssignSurvey = new List<SurveyAssignDTO>();
                    SurveyAssignDTO obj = new SurveyAssignDTO();
                    obj.AssignToId = sDTO.AssignToId;
                    obj.StateCode = sDTO.StateCode;
                    obj.CityCode = sDTO.CityCode;
                    obj.AssignTo = sDTO.AssignTo;
                    obj.State = sDTO.State;
                    obj.City = sDTO.City;
              
                    listNew.Add(obj);
                    SAM.AssignSurvey = listNew;
                    Session["SurveyAssign"] = SAM;
                }
                else
                { //cast
                    SAM = (SurveyAssignModel)Session["SurveyAssign"];
                    if (IsItemExistInSession())
                    {
                    }
                    else
                    {
                        SurveyAssignDTO obj = new SurveyAssignDTO();
                        obj.AssignToId = sDTO.AssignToId;
                        obj.StateCode = sDTO.StateCode;
                        obj.CityCode = sDTO.CityCode;
                        obj.AssignTo = sDTO.AssignTo;
                        obj.State = sDTO.State;
                        obj.City = sDTO.City;
                        SAM.AssignSurvey.Add(obj);

                        Session["SurveyAssign"] = SAM;
                    }

                    //if (IsItemExistInSession(SAM, itemId, ItemNo))
                    //{
                    //}
                }
                SurveyAssignModel model = (SurveyAssignModel)Session["SurveyAssign"];
                BindAssignTorid(model);
            }
            catch (Exception ex)

            {
                throw ex;
            }
        }
        private bool IsItemExistInSession()
        {
            return false;
        }

        private void BindAssignTorid(SurveyAssignModel model)
        {
            gvAssinmentDetails.DataSource = model.AssignSurvey;
            gvAssinmentDetails.DataBind();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (Session["SurveyAssign"] != null && lblSurveyId.Text!="")
            {
                SurveyAssignModel model = (SurveyAssignModel)Session["SurveyAssign"];
                foreach (var item in model.AssignSurvey)
                {
                    SurveyAssignDTO obj = new SurveyAssignDTO();
                    obj.SurveyId =Convert.ToInt32(lblSurveyId.Text);
                    obj.AssignToId = item.AssignToId;
                    obj.StateCode = item.StateCode;
                    obj.CityCode = item.CityCode;
                    if (txtEmails.Text != "")
                    {
                        obj.Email = txtEmails.Text;
                    }
                    else
                    {
                        obj.Email = null;
                    }

                    int Result = SLDA.insertAssignSurvey(obj);
                    if (Result > 0)
                    {
                    }
                        
                }
            }
        }
    }
}