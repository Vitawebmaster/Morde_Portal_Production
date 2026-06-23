using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CEMS.DataAccess;

namespace CEMS.WebView
{
    public partial class SurveyList : System.Web.UI.Page
    {
        SurveyListDataAccess SLDA = new SurveyListDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                fillSurveyGrid("");
            }
        }

        private void fillSurveyGrid(string status)
        {
            DataSet ds = new DataSet();
            ds = SLDA.GetSurveyList(status);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                gvSurveyList.DataSource = ds.Tables[0];
                gvSurveyList.DataBind();
                gvSurveyList.UseAccessibleHeader = true;
                gvSurveyList.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            //throw new NotImplementedException();
        }

        protected void ibtnPriview_Click(object sender, ImageClickEventArgs e)
        {
            ImageButton ctrl = (ImageButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            Label lblID = (Label)grdvw.FindControl("lblID");
            Response.Redirect("SurveyDisplay.aspx#/takesurvey?Id=" + lblID.Text);
        }

        protected void IbtnEdit_Click(object sender, ImageClickEventArgs e)
        {

            ImageButton ctrl = (ImageButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            Label lblID = (Label)grdvw.FindControl("lblID");
            Label lblStatusID = (Label)grdvw.FindControl("lblStatusID");
            if (lblStatusID.Text != "4" && lblStatusID.Text != "5" && lblStatusID.Text != "3" && lblStatusID.Text != "6")
            {
                Response.Redirect("SurveyEdit.aspx?Id=" + lblID.Text);
            }
            else {
                fillSurveyGrid("");
            }
        }

        protected void IbtnView_Click(object sender, ImageClickEventArgs e)
        {
            ImageButton ctrl = (ImageButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            Label lblID = (Label)grdvw.FindControl("lblID");
            Response.Redirect("SurveyCreate.aspx?SurveyId="+lblID.Text);
        }

        protected void btnAssign_Click(object sender, EventArgs e)
        {
            Button ctrl = (Button)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            Label lblID = (Label)grdvw.FindControl("lblID");
            Label lblStatusID = (Label)grdvw.FindControl("lblStatusID");
            if (lblStatusID.Text != "4" && lblStatusID.Text != "5" && lblStatusID.Text != "6")
            {
                Response.Redirect("SurveyAssign.aspx?Id=" + lblID.Text);
            }
            else
            {
                fillSurveyGrid("");
            }
        }

        protected void ibtnSubmit_Click(object sender, ImageClickEventArgs e)
        {
            ImageButton ctrl = (ImageButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            Label lblID = (Label)grdvw.FindControl("lblID");
            Label lblStatusID = (Label)grdvw.FindControl("lblStatusID");
            if (lblStatusID.Text != "5"&& lblStatusID.Text != "6")
            {
                Response.Redirect("SurveySubmit.aspx?Id=" + lblID.Text);
            }
            else
            {
                fillSurveyGrid("");
            }
        }

        protected void ibtnClose_Click(object sender, ImageClickEventArgs e)
        {
            ImageButton ctrl = (ImageButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            Label lblID = (Label)grdvw.FindControl("lblID");
            CloseSurvey(lblID.Text);
        }

        private void CloseSurvey(string SurveyID)
        {
            //throw new NotImplementedException();
            int result = SLDA.CloseSurvey(SurveyID);
            fillSurveyGrid("");
        }

        protected void btnAddSurvey_Click(object sender, EventArgs e)
        {
            Response.Redirect("SurveyCreate.aspx");
        }

        protected void btnStatusAll_Click(object sender, EventArgs e)
        {
            fillSurveyGrid("");
        }
        protected void btnStatusCreated_Click(object sender, EventArgs e)
        {
            fillSurveyGrid("1");
        }
        protected void btnStatusReadyToAssign_Click(object sender, EventArgs e)
        {
            fillSurveyGrid("2");
        }
        protected void btnStatusAssigned_Click(object sender, EventArgs e)
        {
            fillSurveyGrid("3");
        }
        protected void btnStatusSurveySent_Click(object sender, EventArgs e)
        {
            fillSurveyGrid("4");
        }
        protected void btnStatusCompleted_Click(object sender, EventArgs e)
        {
            fillSurveyGrid("5");
        }
    }
}