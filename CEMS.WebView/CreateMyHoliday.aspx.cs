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
    public partial class CreateMyHoliday : System.Web.UI.Page
    {
        CreateMyHolidayDataAccess createMyHolidayDataAccess = new CreateMyHolidayDataAccess();
        CreateMyHolidayDTO createMyHolidayDTO = new CreateMyHolidayDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            if (!IsPostBack == true)
            {
                SetData();
                Fillstate();
                FillGrid();
            }
        }



        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Create My Holidays";
        }
        private void FillGrid()
        {
            DataSet ds = createMyHolidayDataAccess.FillGrid();
            if (Common.IsValidDataSet(ds))
            {
                gvMyHolidays.DataSource = ds;
                gvMyHolidays.DataBind();
                gvMyHolidays.UseAccessibleHeader = true;
                gvMyHolidays.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvMyHolidays.DataSource = null;
                gvMyHolidays.DataBind();
            }
        }


       

        private void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("CreateMyHoliday.aspx");
            }
            else
            {

            }
        }

        private void Fillstate()
        {
            DataSet ds = createMyHolidayDataAccess.FillState();
            if (Common.IsValidDataSet(ds))
            {

                ddlState.DataSource = ds;
                ddlState.DataTextField = "State";
                ddlState.DataValueField = "Region_Code";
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
                createMyHolidayDTO.StateId = Convert.ToInt32(ddlState.SelectedValue.ToString());
                createMyHolidayDTO.MyHolidayName = txtMyHoliday.Text;
                createMyHolidayDTO.Date = txtDate.Text;
                createMyHolidayDTO.Comment = txtComment.Text;
               
                bool result = createMyHolidayDataAccess.Insert(createMyHolidayDTO);
                if (result == true)
                {
                    uscMsgBox1.AddMessage1("Record Saved Successfully : ", uscMsgBox.enmMessageType.Success, true, "");
                    FillGrid();
                }
                else
                {
                    uscMsgBox1.AddMessage1("Record not Saved Sucessfully!!!", uscMsgBox.enmMessageType.Success, true, "");
                }
            }
        }
    }
}