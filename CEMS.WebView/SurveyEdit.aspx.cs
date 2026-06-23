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
    public partial class SurveyEdit : System.Web.UI.Page
    {
        SurveyListDataAccess SLDA = new SurveyListDataAccess();
        SurveyTextAreaModel STAM = new SurveyTextAreaModel();
        SurveyTextModel STM = new SurveyTextModel();
        SurveyRadioButtonModel SRBM = new SurveyRadioButtonModel();
        SurveyCheckBoxModel SCBM = new SurveyCheckBoxModel();
        SurveyDropDownModel SDDM = new SurveyDropDownModel();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                SetData();
            }
        }

        protected void SetData()
        {
            fillControlType();
            if (Request.QueryString["Id"] != null)
            {
                GetSurveyDetails(Request.QueryString["Id"].ToString());
            }
        }

        private void GetSurveyDetails(string SurveyId)
        {
            DataSet ds = new DataSet();
            ds = SLDA.getSurveyDetails(SurveyId);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                txtSurveyName.Text = ds.Tables[0].Rows[0]["SurveyName"].ToString();
                txtStartDate.Text = ds.Tables[0].Rows[0]["StartDate"].ToString();
                txtEndDate.Text = ds.Tables[0].Rows[0]["EndDate"].ToString();
                txtSurveyDetails.Text = ds.Tables[0].Rows[0]["Details"].ToString();
                if (ds.Tables[1].Rows.Count > 0)
                {
                    gvSurveyQuestionList.DataSource = ds.Tables[1];
                    gvSurveyQuestionList.DataBind();
                }
            }
          // throw new NotImplementedException();
        }

        private void fillControlType()
        {
            DataSet ds = new DataSet();
            ds = SLDA.FillControlType();
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                ddlControlType.DataSource = ds.Tables[0];
                ddlControlType.DataValueField = "Id";
                ddlControlType.DataTextField = "EnumName";
                ddlControlType.DataBind();
            }
        }

        protected void ddlControlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlControlType.SelectedValue == "8")
            {
                IsRadioButton.Visible = false;
                IsDropDown.Visible = false;
                IsCheckBox.Visible = false;
                divMultiLineTextBox.Visible = true;
                IsTextBox.Visible = false;
            }
            else if (ddlControlType.SelectedValue == "2")
            {
                IsRadioButton.Visible = false;
                IsDropDown.Visible = false;
                IsCheckBox.Visible = false;
                IsTextBox.Visible = true;
                divMultiLineTextBox.Visible = false;
            }
            else if (ddlControlType.SelectedValue == "3")
            {
                IsRadioButton.Visible = true;
                IsDropDown.Visible = false;
                IsCheckBox.Visible = false;
                IsTextBox.Visible = false;
                divMultiLineTextBox.Visible = false;
                //IsRadioButton.Visible = true;
            }
            else if (ddlControlType.SelectedValue == "5")
            {
                IsRadioButton.Visible = false;
                IsDropDown.Visible = false;
                IsCheckBox.Visible = true;
                IsTextBox.Visible = false;
                divMultiLineTextBox.Visible = false;
            }
            else if (ddlControlType.SelectedValue == "7")
            {
                IsRadioButton.Visible = false;
                IsDropDown.Visible = true;
                IsCheckBox.Visible = false;
                IsTextBox.Visible = false;
                divMultiLineTextBox.Visible = false;
            }
        }

        protected void btnMultilineTextBox_Click(object sender, EventArgs e)
        {
            if (ddlControlType.SelectedValue == "8")
            {
                SurveyTextAreaDTO STADTO = new SurveyTextAreaDTO();
                STADTO.Question = txtDetails.Text;
                STADTO.ControlType = "8";
                if (ddlIsMandatory.SelectedValue == "1")
                {
                    STADTO.IsMandatory = true;
                }
                else
                {
                    STADTO.IsMandatory = false;
                }
                ManageMultilineTextBoxSession(STADTO);
            }
            else if (ddlControlType.SelectedValue == "2")
            {
                SurveyTextDTO STDTO = new SurveyTextDTO();
                STDTO.Question = txtDetails.Text;
                STDTO.ControlType = "2";
                if (ddlIsMandatory.SelectedValue == "1")
                {
                    STDTO.IsMandatory = true;
                }
                else
                {
                    STDTO.IsMandatory = false;
                }
                ManageTextBoxSession(STDTO);
            }
            else if (ddlControlType.SelectedValue == "3")
            {
                SurveyRadioDTO SRDTO = new SurveyRadioDTO();
                SRDTO.Question = txtDetails.Text;
                SRDTO.Tilte = txtRadioBtnTitle.Text;
                SRDTO.ControlType = "3";
                if (ddlIsMandatory.SelectedValue == "1")
                {
                    SRDTO.IsMandatory = true;
                }
                else
                {
                    SRDTO.IsMandatory = false;
                }
                ManageRadioButtonSession(SRDTO);
            }
            else if (ddlControlType.SelectedValue == "5")
            {
                SurveyCheckBoxDTO SCDTO = new SurveyCheckBoxDTO();
                SCDTO.Question = txtDetails.Text;
                SCDTO.Tilte = txtCheckBoxTitle.Text;
                SCDTO.ControlType = "5";
                if (ddlIsMandatory.SelectedValue == "1")
                {
                    SCDTO.IsMandatory = true;
                }
                else
                {
                    SCDTO.IsMandatory = false;
                }
                ManageCheckBoxSession(SCDTO);
            }
            else if (ddlControlType.SelectedValue == "7")
            {
                SurveyDropDownDTO SDDTO = new SurveyDropDownDTO();
                SDDTO.Question = txtDetails.Text;
                SDDTO.Tilte = txtDropDwonTitle.Text;
                SDDTO.OptionNumber = Convert.ToInt32(txtDropDownSequence.Text);
                SDDTO.ControlType = "7";
                if (ddlIsMandatory.SelectedValue == "1")
                {
                    SDDTO.IsMandatory = true;
                }
                else
                {
                    SDDTO.IsMandatory = false;
                }
                ManageDropDownSession(SDDTO);
            }
        }

        private void ManageDropDownSession(SurveyDropDownDTO SDDTO)
        {
            List<SurveyDropDownDTO> listNew = new List<SurveyDropDownDTO>();
            try
            {

                if (Session["SurveyDropDown"] == null)
                {
                    SDDM.SurveyDropDown = new List<SurveyDropDownDTO>();
                    SurveyDropDownDTO obj = new SurveyDropDownDTO();
                    obj.Question = SDDTO.Question;
                    obj.ControlType = SDDTO.ControlType;
                    obj.Tilte = SDDTO.Tilte;
                    obj.OptionNumber = SDDTO.OptionNumber;
                    obj.IsMandatory = SDDTO.IsMandatory;


                    listNew.Add(obj);
                    SDDM.SurveyDropDown = listNew;
                    Session["SurveyDropDown"] = SDDM;
                }
                else
                { //cast
                    SDDM = (SurveyDropDownModel)Session["SurveyDropDown"];

                    SurveyDropDownDTO obj = new SurveyDropDownDTO();
                    obj.Question = SDDTO.Question;
                    obj.ControlType = SDDTO.ControlType;
                    obj.Tilte = SDDTO.Tilte;
                    obj.OptionNumber = SDDTO.OptionNumber;
                    obj.IsMandatory = SDDTO.IsMandatory;
                    //var cnt = SDDM.SurveyDropDown.Count;
                    //if (SDDM.SurveyDropDown.Any(SDDM => SDDM.OptionNumber == cnt))
                    //{
                    //    obj.OptionNumber = (SDDM.SurveyDropDown.Count + 1);
                    //}
                    //else
                    //{
                    //    obj.OptionNumber = cnt;
                    //}
                    //listNew.Add(obj);
                    SDDM.SurveyDropDown.Add(obj);
                    Session["SurveyDropDown"] = SDDM;

                    //if (IsItemExistInSession(SAM, itemId, ItemNo))
                    //{
                    //}
                }
                SurveyDropDownModel model = (SurveyDropDownModel)Session["SurveyDropDown"];
                BindgvDropDownControl(model);

            }
            catch (Exception ex)

            {
                throw ex;
            }
        }

        private void ManageCheckBoxSession(SurveyCheckBoxDTO SCDTO)
        {
            List<SurveyCheckBoxDTO> listNew = new List<SurveyCheckBoxDTO>();
            try
            {

                if (Session["SurveyCheckBox"] == null)
                {
                    SCBM.SurveyCheckBox = new List<SurveyCheckBoxDTO>();
                    SurveyCheckBoxDTO obj = new SurveyCheckBoxDTO();
                    obj.Question = SCDTO.Question;
                    obj.ControlType = SCDTO.ControlType;
                    obj.Tilte = SCDTO.Tilte;
                    obj.OptionNumber = 1;
                    obj.IsMandatory = SCDTO.IsMandatory;

                    listNew.Add(obj);
                    SCBM.SurveyCheckBox = listNew;
                    Session["SurveyCheckBox"] = SCBM;
                }
                else
                { //cast
                    SCBM = (SurveyCheckBoxModel)Session["SurveyCheckBox"];

                    SurveyCheckBoxDTO obj = new SurveyCheckBoxDTO();
                    obj.Question = SCDTO.Question;
                    obj.ControlType = SCDTO.ControlType;
                    obj.Tilte = SCDTO.Tilte;
                    obj.IsMandatory = SCDTO.IsMandatory;
                    var cnt = SCBM.SurveyCheckBox.Count;
                    if (SCBM.SurveyCheckBox.Any(SCBM => SCBM.OptionNumber == cnt))
                    {
                        obj.OptionNumber = (SCBM.SurveyCheckBox.Count + 1);
                    }
                    else
                    {
                        obj.OptionNumber = cnt;
                    }
                    //listNew.Add(obj);
                    SCBM.SurveyCheckBox.Add(obj);
                    Session["SurveyCheckBox"] = SCBM;

                    //if (IsItemExistInSession(SAM, itemId, ItemNo))
                    //{
                    //}
                }
                SurveyCheckBoxModel model = (SurveyCheckBoxModel)Session["SurveyCheckBox"];
                BindgvCheckBoxControl(model);

            }
            catch (Exception ex)

            {
                throw ex;
            }
        }

        private void ManageRadioButtonSession(SurveyRadioDTO SRDTO)
        {
            List<SurveyRadioDTO> listNew = new List<SurveyRadioDTO>();
            try
            {

                if (Session["SurveyRadioButton"] == null)
                {
                    SRBM.SurveyRadioButton = new List<SurveyRadioDTO>();
                    SurveyRadioDTO obj = new SurveyRadioDTO();
                    obj.Question = SRDTO.Question;
                    obj.ControlType = SRDTO.ControlType;
                    obj.Tilte = SRDTO.Tilte;
                    obj.OptionNumber = 1;
                    obj.IsMandatory = SRDTO.IsMandatory;

                    listNew.Add(obj);
                    SRBM.SurveyRadioButton = listNew;
                    Session["SurveyRadioButton"] = SRBM;
                }
                else
                { //cast
                    SRBM = (SurveyRadioButtonModel)Session["SurveyRadioButton"];

                    SurveyRadioDTO obj = new SurveyRadioDTO();
                    obj.Question = SRDTO.Question;
                    obj.ControlType = SRDTO.ControlType;
                    obj.Tilte = SRDTO.Tilte;
                    obj.IsMandatory = SRDTO.IsMandatory;
                    var cnt = SRBM.SurveyRadioButton.Count;

                    if (SRBM.SurveyRadioButton.Any(SRBM => SRBM.OptionNumber == cnt))
                    {
                        obj.OptionNumber = (SRBM.SurveyRadioButton.Count + 1);
                    }
                    else
                    {
                        obj.OptionNumber = cnt;
                    }
                    //listNew.Add(obj);
                    SRBM.SurveyRadioButton.Add(obj);
                    Session["SurveyRadioButton"] = SRBM;

                    //if (IsItemExistInSession(SAM, itemId, ItemNo))
                    //{
                    //}
                }
                SurveyRadioButtonModel model = (SurveyRadioButtonModel)Session["SurveyRadioButton"];
                BindgvRadioButtonControl(model);

            }
            catch (Exception ex)

            {
                throw ex;
            }
        }

        private void ManageTextBoxSession(SurveyTextDTO STDTO)
        {
            List<SurveyTextDTO> listNew = new List<SurveyTextDTO>();
            try
            {

                if (Session["SurveyText"] == null)
                {
                    STM.SurveyText = new List<SurveyTextDTO>();
                    SurveyTextDTO obj = new SurveyTextDTO();
                    obj.Question = STDTO.Question;
                    obj.ControlType = STDTO.ControlType;
                    obj.QuestionNumber = 1;

                    obj.IsMandatory = STDTO.IsMandatory;
                    listNew.Add(obj);
                    STM.SurveyText = listNew;
                    Session["SurveyText"] = STM;
                }
                else
                { //cast
                    STM = (SurveyTextModel)Session["SurveyText"];

                    SurveyTextDTO obj = new SurveyTextDTO();
                    obj.Question = STDTO.Question;
                    obj.ControlType = STDTO.ControlType;
                    obj.IsMandatory = STDTO.IsMandatory;
                    var cnt = STM.SurveyText.Count;
                    if (STM.SurveyText.Any(STM => STM.QuestionNumber == cnt))
                    {
                        obj.QuestionNumber = (STM.SurveyText.Count + 1);
                    }
                    else
                    {
                        obj.QuestionNumber = cnt;
                    }
                    //listNew.Add(obj);
                    //STAM.SurveyTextArea = listNew;
                    STM.SurveyText.Add(obj);
                    Session["SurveyText"] = STM;

                    //if (IsItemExistInSession(SAM, itemId, ItemNo))
                    //{
                    //}
                }
                SurveyTextModel model = (SurveyTextModel)Session["SurveyText"];
                BindgvTextbox(model);
            }
            catch (Exception ex)

            {
                throw ex;
            }
        }

        private void ManageMultilineTextBoxSession(SurveyTextAreaDTO STADTO)
        {
            List<SurveyTextAreaDTO> listNew = new List<SurveyTextAreaDTO>();
            try
            {

                if (Session["SurveyTextArea"] == null)
                {
                    STAM.SurveyTextArea = new List<SurveyTextAreaDTO>();
                    SurveyTextAreaDTO obj = new SurveyTextAreaDTO();
                    obj.Question = STADTO.Question;
                    obj.ControlType = STADTO.ControlType;
                    obj.QuestionNumber = 1;
                    obj.IsMandatory = STADTO.IsMandatory;

                    listNew.Add(obj);
                    STAM.SurveyTextArea = listNew;
                    Session["SurveyTextArea"] = STAM;
                }
                else
                { //cast
                    STAM = (SurveyTextAreaModel)Session["SurveyTextArea"];

                    SurveyTextAreaDTO obj = new SurveyTextAreaDTO();
                    obj.Question = STADTO.Question;
                    obj.ControlType = STADTO.ControlType;
                    obj.IsMandatory = STADTO.IsMandatory;
                    var cnt = STAM.SurveyTextArea.Count;
                    if (STAM.SurveyTextArea.Any(STAM => STAM.QuestionNumber == cnt))
                    {
                        obj.QuestionNumber = (STAM.SurveyTextArea.Count + 1);
                    }
                    else
                    {
                        obj.QuestionNumber = cnt;
                    }
                    //listNew.Add(obj);
                    //STAM.SurveyTextArea = listNew;
                    STAM.SurveyTextArea.Add(obj);
                    Session["SurveyTextArea"] = STAM;

                    //if (IsItemExistInSession(SAM, itemId, ItemNo))
                    //{
                    //}
                }
                SurveyTextAreaModel model = (SurveyTextAreaModel)Session["SurveyTextArea"];
                BindgvMultilineTextbox(model);
            }
            catch (Exception ex)

            {
                throw ex;
            }
        }

        private void BindgvMultilineTextbox(SurveyTextAreaModel model)
        {
            gvMultilineTextbox.DataSource = model.SurveyTextArea;
            gvMultilineTextbox.DataBind();

        }

        private void BindgvTextbox(SurveyTextModel model)
        {
            gvTextBox.DataSource = model.SurveyText;
            gvTextBox.DataBind();

        }

        private void BindgvRadioButtonControl(SurveyRadioButtonModel model)
        {
            gvRadioButtonControl.DataSource = model.SurveyRadioButton;
            gvRadioButtonControl.DataBind();
        }

        private void BindgvCheckBoxControl(SurveyCheckBoxModel model)
        {
            gvCheckBoxControl.DataSource = model.SurveyCheckBox;
            gvCheckBoxControl.DataBind();
        }

        private void BindgvDropDownControl(SurveyDropDownModel model)
        {
            gvDropDownControl.DataSource = model.SurveyDropDown;
            gvDropDownControl.DataBind();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SurveyTextDTO STDTO = new SurveyTextDTO();
            if (Session["SurveyText"] != null)
            {
                SurveyTextModel STM = (SurveyTextModel)Session["SurveyText"];
                foreach (var item in STM.SurveyText)
                {
                    STDTO.SurveyId =Convert.ToInt32(Request.QueryString["Id"].ToString());
                    STDTO.ControlType = item.ControlType;
                    STDTO.Question = item.Question;
                    STDTO.QuestionNumber = item.QuestionNumber;
                    STDTO.IsMandatory = item.IsMandatory;
                    int result = SLDA.insertSurveyTextQuestions(STDTO);
                }
            }

            SurveyTextAreaDTO STADTO = new SurveyTextAreaDTO();
            if (Session["SurveyTextArea"] != null)
            {
                SurveyTextAreaModel STAM = (SurveyTextAreaModel)Session["SurveyTextArea"];
                foreach (var item in STAM.SurveyTextArea)
                {
                    STDTO.SurveyId = Convert.ToInt32(Request.QueryString["Id"].ToString());
                    STDTO.ControlType = item.ControlType;
                    STDTO.Question = item.Question;
                    STDTO.QuestionNumber = item.QuestionNumber;
                    STDTO.IsMandatory = item.IsMandatory;
                    int result = SLDA.insertSurveyTextQuestions(STDTO);
                }
            }

            SurveyRadioDTO STRDTO = new SurveyRadioDTO();
            if (Session["SurveyRadioButton"] != null)
            {
                SurveyRadioButtonModel SRBM = (SurveyRadioButtonModel)Session["SurveyRadioButton"];
                foreach (var item in SRBM.SurveyRadioButton)
                {
                    STRDTO.SurveyId = Convert.ToInt32(Request.QueryString["Id"].ToString());
                    STRDTO.ControlType = item.ControlType;
                    STRDTO.Question = item.Question;
                    STRDTO.OptionNumber = item.OptionNumber;
                    STRDTO.Tilte = item.Tilte;
                    STDTO.IsMandatory = item.IsMandatory;
                    int result = SLDA.insertRadioButtonQuestions(STRDTO);
                }
            }

            SurveyCheckBoxDTO SCDTO = new SurveyCheckBoxDTO();
            if (Session["SurveyCheckBox"] != null)
            {
                SurveyCheckBoxModel SCBM = (SurveyCheckBoxModel)Session["SurveyCheckBox"];
                foreach (var item in SCBM.SurveyCheckBox)
                {
                    STRDTO.SurveyId = Convert.ToInt32(Request.QueryString["Id"].ToString());
                    STRDTO.ControlType = item.ControlType;
                    STRDTO.Question = item.Question;
                    STRDTO.OptionNumber = item.OptionNumber;
                    STRDTO.Tilte = item.Tilte;
                    STRDTO.IsMandatory = item.IsMandatory;
                    int result = SLDA.insertRadioButtonQuestions(STRDTO);
                }
            }

            SurveyDropDownDTO SDDTO = new SurveyDropDownDTO();
            if (Session["SurveyDropDown"] != null)
            {
                SurveyDropDownModel SDDM = (SurveyDropDownModel)Session["SurveyDropDown"];
                foreach (var item in SDDM.SurveyDropDown)
                {
                    SDDTO.SurveyId = Convert.ToInt32(Request.QueryString["Id"].ToString());
                    SDDTO.ControlType = item.ControlType;
                    SDDTO.Question = item.Question;
                    SDDTO.OptionNumber = item.OptionNumber;
                    SDDTO.Tilte = item.Tilte;
                    SDDTO.IsMandatory = item.IsMandatory;
                    int result = SLDA.insertDropDownQuestions(SDDTO);
                }
            }
            //GetSurveyDetails(Request.QueryString["Id"].ToString());
            Response.Redirect("SurveyList.aspx");
        }
    }
}