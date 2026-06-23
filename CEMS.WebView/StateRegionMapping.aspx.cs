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
    public partial class StateRegionMapping : System.Web.UI.Page
    {
        StateRegionMappingDataAccess stateRegionMappingDataAccess = new StateRegionMappingDataAccess();
        StateRegionMappingDTO stateRegionMappingDTO = new StateRegionMappingDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            if (!IsPostBack == true)
            {
                FillddlState();
                FillddlRegionName();
                FillGrid();
                SetData();
            }

        }
        private void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("StateRegionMapping.aspx");
            }
            else
            {

            }
        }
        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "State Region Mapping";
        }
        private void FillGrid()
        {
            DataSet ds = stateRegionMappingDataAccess.FillGrid();
            if (Common.IsValidDataSet(ds))
            {
                gvstateRegionMapping.DataSource = ds;
                gvstateRegionMapping.DataBind();
                gvstateRegionMapping.UseAccessibleHeader = true;
                gvstateRegionMapping.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvstateRegionMapping.DataSource = null;
                gvstateRegionMapping.DataBind();
            }
        }

        private void FillddlRegionName()
        {
            DataSet ds = stateRegionMappingDataAccess.FillddlRegionName();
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

        private void FillddlState()
        {
            DataSet ds = stateRegionMappingDataAccess.FillddlState();
            if (Common.IsValidDataSet(ds))
            {
                ddlState.DataSource = ds;
                ddlState.DataTextField = "State";
                ddlState.DataValueField = "StateID";
                ddlState.DataBind();
            }
            else
            {
                ddlState.DataSource = null;
                ddlState.DataBind();
            }
            ddlState.Items.Insert(0, "Select");
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                stateRegionMappingDTO.State = ddlState.SelectedValue.ToString();
                stateRegionMappingDTO.RegionName = ddlRegionName.SelectedValue.ToString();
                bool result = stateRegionMappingDataAccess.Insert(stateRegionMappingDTO);
                if (result == true)
                {
                    uscMsgBox1.AddMessage1("Record Saved Successfully is: ", uscMsgBox.enmMessageType.Success, true, "");
                }
                else
                {
                    uscMsgBox1.AddMessage1("Record Already Exists!!!", uscMsgBox.enmMessageType.Success, true, "");
                }
            }
        }
    }
}
