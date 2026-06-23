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
    public partial class Designationhierarchy : System.Web.UI.Page
    {
        DesignationhierarchyDataAccess designationhierarchyDataAccess = new DesignationhierarchyDataAccess();
        DesignationhierarchyDTO designationhierarchyDTO = new DesignationhierarchyDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            if (!IsPostBack == true)
            {
                FillddlDesignation();
                FillddlpDesignation();
                FillGrid();
                SetData();
            }
        }

        private void FillGrid()
        {
            DataSet ds = designationhierarchyDataAccess.FillGrid();
            if (Common.IsValidDataSet(ds))
            {
                gvDesignationhirarenchy.DataSource = ds;
                gvDesignationhirarenchy.DataBind();
                gvDesignationhirarenchy.UseAccessibleHeader = true;
                gvDesignationhirarenchy.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvDesignationhirarenchy.DataSource = null;
                gvDesignationhirarenchy.DataBind();
            }
        }

        private void FillddlpDesignation()
        {
            DataSet ds = designationhierarchyDataAccess.FillddlpDesignation();
            if (Common.IsValidDataSet(ds))
            {
                ddlChildDesignationID.DataSource = ds;
                ddlChildDesignationID.DataTextField = "Designations";
                ddlChildDesignationID.DataValueField = "DesignationID";
                ddlChildDesignationID.DataBind();
            }
            else
            {
                ddlChildDesignationID.DataSource = null;
                ddlChildDesignationID.DataBind();
            }
            ddlChildDesignationID.Items.Insert(0, "Select");
        }

        private void FillddlDesignation()
        {
            DataSet ds = designationhierarchyDataAccess.FillddlDesignation();
            if (Common.IsValidDataSet(ds))
            {
                ddlParentDesignation.DataSource = ds;
                ddlParentDesignation.DataTextField = "Designations";
                ddlParentDesignation.DataValueField ="DesignationID";
                ddlParentDesignation.DataBind();
            }
            else
            {
                ddlParentDesignation.DataSource = null;
                ddlParentDesignation.DataBind();
            }
            ddlParentDesignation.Items.Insert(0, "Select");
        }

        private void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("Designationhierarchy.aspx");
            }
            else
            {

            }
        }
        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Designation hierarchy";
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                designationhierarchyDTO.ParentDesignationID = ddlParentDesignation.SelectedValue.ToString();
                designationhierarchyDTO.ChildDesignationID = ddlChildDesignationID.SelectedValue.ToString();
                bool result = designationhierarchyDataAccess.Insert(designationhierarchyDTO);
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