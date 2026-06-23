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
    public partial class CityTypeMapping : System.Web.UI.Page
    {
        CityTypeMappingDataAccess cityTypeMappingDataAccess = new CityTypeMappingDataAccess();
        CityTypeMappingDTO cityTypeMappingDTO = new CityTypeMappingDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
           
            if (!IsPostBack == true)
            {
                uscMsgBox1.MsgBoxAnswered += MessageAnswered;
                SetData();
                Fillstate();
                FillCityType();
                FillGrid();
                


            }
        }

       
        private void FillGrid()

        {
            DataSet ds = cityTypeMappingDataAccess.FillGrid();
            if (Common.IsValidDataSet(ds))
            {
                gvCityTypeMapping.DataSource = ds;
                gvCityTypeMapping.DataBind();
                gvCityTypeMapping.UseAccessibleHeader = true;
                gvCityTypeMapping.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvCityTypeMapping.DataSource = null;
                gvCityTypeMapping.DataBind();
            }
        }

        private void FillCityType()
        {
            DataSet ds = cityTypeMappingDataAccess.FillCityType();
            if (Common.IsValidDataSet(ds))
            {

                ddlCityType.DataSource = ds;
                ddlCityType.DataTextField = "CityType";
                ddlCityType.DataValueField = "CityTypeID";
                ddlCityType.DataBind();

            }
            else
            {
                ddlCityType.DataSource = null;
                ddlCityType.DataBind();
            }
        }

        private void Fillstate()
        {
            DataSet ds = cityTypeMappingDataAccess.FillState();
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
          
           
        }

        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "City Type Mapping";
        }

        private void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("CityTypeMapping.aspx");
            }
            else
            {

            }
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillCity(ddlState.SelectedValue.ToString());
        }

        private void FillCity(string StateRegionCode)
        {
            DataSet ds1 = new DataSet();
            ds1 = cityTypeMappingDataAccess.FillCity(StateRegionCode);
            try
            {
                if (Common.IsValidDataSet(ds1))
                {
                    ddlCity.DataSource = ds1.Tables[0];
                    ddlCity.DataTextField = "Name";
                    ddlCity.DataValueField = "CityCode";
                    ddlCity.DataBind();
                }
                else
                {
                    ddlCity.DataSource = null;
                    ddlCity.DataBind();
                }
            }
            catch
            {

            }



        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                cityTypeMappingDTO.StateId = Convert.ToInt32(ddlState.SelectedValue.ToString());
                cityTypeMappingDTO.CityCode = Convert.ToInt32(ddlCity.SelectedValue.ToString());
                cityTypeMappingDTO.CityTypeId = Convert.ToInt32(ddlCityType.SelectedValue.ToString());
                bool result = cityTypeMappingDataAccess.Insert(cityTypeMappingDTO);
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
