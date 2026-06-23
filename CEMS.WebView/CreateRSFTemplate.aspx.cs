using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.WebView.ViewModel;
using System.Configuration;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class CreateRSFTemplate : System.Web.UI.Page
    {
        CreateRSFTemplateDataAccess createRSFTemplateDataAccess = new CreateRSFTemplateDataAccess();
        CreateForecastDTO createForecastDTO = new CreateForecastDTO();
        ForecastViewModel sessionModel = new ForecastViewModel();
        DataTable dtPart = new DataTable();
        public string headerid;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                Session["ForecastTemplate"] = null;
                setdata();
                string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                Session["UserID"] = UID;
                var Id = Convert.ToInt32(Request.QueryString["id"]);
                ddlStatus.Visible = false;

                txtId.Text = Request.QueryString["id"].ToString();
                if (Id > 0)
                {
                    SetForecastData(Id);
                    FillStatus();
                    ddlStatus.Visible = true;
                    lblStatus.Visible = true;
                }

            }
        }

        private void SetForecastData(int id)
        {
            createForecastDTO.HeaderId = id.ToString();
            Session["ForecastID"] = id.ToString();
            ForecastViewModel viewModel = new ForecastViewModel();
            viewModel.Forecast = createRSFTemplateDataAccess.GetDetailsById(createForecastDTO); ;//DLPQty
            Session["ForecastTemplate"] = viewModel;
            var result = viewModel.Forecast.Where(model => model.id == Request.QueryString["id"].ToString()).FirstOrDefault();
            txtTemplateName.Text = result.TemplateName;
            ddlFromYear.SelectedValue = result.FromYearID.ToString();
            ddlFromMonth.SelectedValue = result.FromMonthID.ToString();
            ddlToYear.SelectedValue = result.ToYearID.ToString();
            ddlToMonth.SelectedValue = result.ToMonthID.ToString();
            ddlStatus.SelectedValue = result.StatusID.ToString();
            txtMonth.Text = ddlFromMonth.SelectedItem.Text;
            FillWeek1();
            gvTp.DataSource = viewModel.Forecast;
            gvTp.DataBind();

          


        }


        private void setdata()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Create RSF Template";
            FillFromYear();
            FillToYear();
            FillFromMonth();
            FillToMonth();
            FillWeek1();
            FillStatus();
        }

        private void FillStatus()
        {

            DataSet ds = createRSFTemplateDataAccess.GetStatus();
            if (Common.IsValidDataSet(ds))
            {
                ddlStatus.DataSource = ds;
                ddlStatus.DataTextField = "Title";
                ddlStatus.DataValueField = "ID";
                ddlStatus.DataBind();
            }
            else
            {
                ddlStatus.DataSource = null;
                ddlStatus.DataBind();
            }

        }

        private void FillFromYear()
        {

            DataSet ds = createRSFTemplateDataAccess.GetYear();
            if (Common.IsValidDataSet(ds))
            {
                ddlFromYear.DataSource = ds;
                ddlFromYear.DataTextField = "Year";
                ddlFromYear.DataValueField = "YearID";
                ddlFromYear.DataBind();
            }
            else
            {
                ddlFromYear.DataSource = null;
                ddlFromYear.DataBind();
            }

        }


        private void FillToYear()
        {

            DataSet ds = createRSFTemplateDataAccess.GetYear();
            if (Common.IsValidDataSet(ds))
            {
                ddlToYear.DataSource = ds;
                ddlToYear.DataTextField = "Year";
                ddlToYear.DataValueField = "YearID";
                ddlToYear.DataBind();
            }
            else
            {
                ddlToYear.DataSource = null;
                ddlToYear.DataBind();
            }
        }


        private void FillFromMonth()
        {
            DataSet ds = createRSFTemplateDataAccess.GetMonth();
            if (Common.IsValidDataSet(ds))
            {
                ddlFromMonth.DataSource = ds;
                ddlFromMonth.DataTextField = "MonthName";
                ddlFromMonth.DataValueField = "ID";
                ddlFromMonth.DataBind();
            }
            else
            {
                ddlFromMonth.DataSource = null;
                ddlFromMonth.DataBind();
            }
        }


        private void FillToMonth()
        {
            DataSet ds = createRSFTemplateDataAccess.GetMonth();
            if (Common.IsValidDataSet(ds))
            {
                ddlToMonth.DataSource = ds;
                ddlToMonth.DataTextField = "MonthName";
                ddlToMonth.DataValueField = "ID";
                ddlToMonth.DataBind();
            }
            else
            {
                ddlToMonth.DataSource = null;
                ddlToMonth.DataBind();
            }
        }


        private void FillWeek1()
        {

            //createForecastDTO.HeaderId = Session["ForecastID"].ToString();
            var Id = Convert.ToInt32(Request.QueryString["id"]);
            createForecastDTO.ForeCastTemplateID = Id;

            DataSet ds = createRSFTemplateDataAccess.GetWeekNumber(createForecastDTO);
            if (Common.IsValidDataSet(ds))
            {
                ddlWeek1.DataSource = ds;
                ddlWeek1.DataTextField = "WeekNo";
                ddlWeek1.DataValueField = "ID";
                ddlWeek1.DataBind();
            }
            else
            {
                ddlWeek1.DataSource = null;
                ddlWeek1.DataBind();
            }
        }


        protected void ddlFromMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtMonth.Text = ddlFromMonth.SelectedItem.Text;
            string FromMonthid = ddlFromMonth.SelectedValue;
            DataSet ds = createRSFTemplateDataAccess.GetFillMonth(FromMonthid);
            if (Common.IsValidDataSet(ds))
            {
                ddlToMonth.DataSource = ds;
                ddlToMonth.DataTextField = "MonthName";
                ddlToMonth.DataValueField = "ID";
                ddlToMonth.DataBind();
            }
            else
            {
                ddlToMonth.DataSource = null;
                ddlToMonth.DataBind();
            }
            //ddlFromYear.SelectedIndex = 0;
            ddlToYear.Items.Add("Select");
            ddlToYear.SelectedIndex = 0;
            Autoyear();
            UpdatePanel2.Update();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")

                if (Convert.ToInt32(txtId.Text) > 0)
                {

                    updatedata();
                }

                else
                {
                    save();
                }
            Response.Redirect("RSFTemplateList.aspx");
        }

        private void save()
        {
            createForecastDTO.TemplateName = txtTemplateName.Text;

            if (ddlFromYear.SelectedValue != null && ddlFromYear.SelectedValue != "0")
            {
                createForecastDTO.FromYearID = Convert.ToInt32(ddlFromYear.SelectedValue.ToString());
            }
            else
            {
                ddlFromYear.SelectedValue = "0";
            }

            if (ddlFromMonth.SelectedValue != null && ddlFromMonth.SelectedValue != "0")
            {
                createForecastDTO.FromMonthID = Convert.ToInt32(ddlFromMonth.SelectedValue.ToString());
            }
            else
            {
                ddlFromMonth.SelectedValue = "0";
            }

            if (ddlToYear.SelectedValue != null && ddlToYear.SelectedValue != "0")
            {
                createForecastDTO.ToYearID = Convert.ToInt32(ddlToYear.SelectedValue.ToString());
            }
            else
            {
                ddlToYear.SelectedValue = "0";
            }

            if (ddlToMonth.SelectedValue != null && ddlToMonth.SelectedValue != "0")
            {
                createForecastDTO.ToMonthID = Convert.ToInt32(ddlToMonth.SelectedValue.ToString());
            }
            else
            {
                ddlToMonth.SelectedValue = "0";
            }

            createForecastDTO.UserID = Convert.ToInt32(Session["UserID"]);
            DataSet ds = createRSFTemplateDataAccess.InsertForeCastTemplate(createForecastDTO);
            if (ds != null)
            {
                headerid = ds.Tables[0].Rows[0]["ID"].ToString();

                foreach (GridViewRow row in gvTp.Rows)
                {
                    Label lblWeekNumber = (Label)row.FindControl("lblWeekNumber");
                    Label lblFromDate = (Label)row.FindControl("lblFromDate");
                    Label lblToDate = (Label)row.FindControl("lblToDate");
                    Label lblWeeknoid = (Label)row.FindControl("lblWeeknoid");

                    createForecastDTO.ForeCastTemplateID = Convert.ToInt32(headerid);
                    createForecastDTO.fromDate = lblFromDate.Text;
                    createForecastDTO.toDate = lblToDate.Text;
                    createForecastDTO.weeknoid = Convert.ToInt32(lblWeeknoid.Text);
                    createForecastDTO.UserID = Convert.ToInt32(Session["UserID"]);
                    createForecastDTO.MonthNumber = Convert.ToInt32(ddlFromMonth.SelectedValue.ToString());
                    DataSet ds1 = createRSFTemplateDataAccess.InsertForeCastTemplateDetails(createForecastDTO);
                    clearfields();

                }
            }
        }

        private void updatedata()
        {
            createForecastDTO.TemplateName = txtTemplateName.Text;

            if (ddlFromYear.SelectedValue != null && ddlFromYear.SelectedValue != "0")
            {
                createForecastDTO.FromYearID = Convert.ToInt32(ddlFromYear.SelectedValue.ToString());
            }
            else
            {
                ddlFromYear.SelectedValue = "0";
            }

            if (ddlFromMonth.SelectedValue != null && ddlFromMonth.SelectedValue != "0")
            {
                createForecastDTO.FromMonthID = Convert.ToInt32(ddlFromMonth.SelectedValue.ToString());
            }
            else
            {
                ddlFromMonth.SelectedValue = "0";
            }

            if (ddlToYear.SelectedValue != null && ddlToYear.SelectedValue != "0")
            {
                createForecastDTO.ToYearID = Convert.ToInt32(ddlToYear.SelectedValue.ToString());
            }
            else
            {
                ddlToYear.SelectedValue = "0";
            }

            if (ddlToMonth.SelectedValue != null && ddlToMonth.SelectedValue != "0")
            {
                createForecastDTO.ToMonthID = Convert.ToInt32(ddlToMonth.SelectedValue.ToString());
            }
            else
            {
                ddlToMonth.SelectedValue = "0";
            }

            if (ddlStatus.SelectedValue != null && ddlStatus.SelectedValue != "0")
            {
                createForecastDTO.StatusID = Convert.ToInt32(ddlStatus.SelectedValue.ToString());
            }
            else
            {
                ddlStatus.SelectedValue = "0";
            }

            createForecastDTO.HeaderId = Session["ForecastID"].ToString();
            DataSet ds = createRSFTemplateDataAccess.UpdateForeCastTemplate(createForecastDTO);

            foreach (GridViewRow row in gvTp.Rows)
            {
                Label lblWeekNumber = (Label)row.FindControl("lblWeekNumber");
                Label lblFromDate = (Label)row.FindControl("lblFromDate");
                Label lblToDate = (Label)row.FindControl("lblToDate");
                Label lblWeeknoid = (Label)row.FindControl("lblWeeknoid");
                Label lbldetailid = (Label)row.FindControl("lbldetailid");
                createForecastDTO.iddetail = lbldetailid.Text;
                createForecastDTO.ForeCastTemplateID = Convert.ToInt32(createForecastDTO.HeaderId);
                createForecastDTO.fromDate = lblFromDate.Text;
                createForecastDTO.toDate = lblToDate.Text;
                createForecastDTO.weeknoid = Convert.ToInt32(lblWeeknoid.Text);
                createForecastDTO.UserID = Convert.ToInt32(Session["UserID"]);
                createForecastDTO.MonthNumber = Convert.ToInt32(ddlFromMonth.SelectedValue.ToString());
                DataSet ds1 = createRSFTemplateDataAccess.UpdateForeCastTemplateDetails(createForecastDTO);
            }
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "Update")
            {
                btnAdd.Text = "Add";                
            }
            if (ddlWeek1.SelectedItem.Text == "Select")
            {
                uscMsgBox1.AddMessage("Please Select Week", uscMsgBox.enmMessageType.Attention);
            }
            else if (txtFromDate1.Text == "")
            {
                uscMsgBox1.AddMessage("Please Provide From Date", uscMsgBox.enmMessageType.Attention);
            }
            else if (txtToDate1.Text == "")
            {
                uscMsgBox1.AddMessage("Please Provide To Date", uscMsgBox.enmMessageType.Attention);
            }
            else
            {
                string duplicateweek = ddlWeek1.SelectedValue.ToString();

                //int count = 0;
                //foreach (GridViewRow item in gvTp.Rows)
                //{

                //    Label lblWeekNumber = item.FindControl("lblWeekNumber") as Label;
                //    if (ddlWeek1.SelectedItem.Text == lblWeekNumber.Text)
                //    {
                //        count++;
                //    }
                //}


                ManageSession(createForecastDTO);
                ForecastViewModel model = (ForecastViewModel)Session["ForecastTemplate"];
                BindItemGrid(model);
                clearfields();
                ddlWeek1.Items.Remove(ddlWeek1.Items.FindByValue(duplicateweek));
            }



        }
        private void clearfields()
        {
            //ddlWeek1.SelectedIndex = 0;
            FillWeek1();
            txtFromDate1.Text = "";
            txtToDate1.Text = "";
            Session.Remove("Index");
            ddlToYear.SelectedIndex = 0;
            ddlFromMonth.SelectedIndex = 0;
            ddlToMonth.SelectedIndex = 0;
            ddlFromYear.SelectedIndex = 0;
        }

        private void BindItemGrid(ForecastViewModel model)
        {
            gvTp.DataSource = model.Forecast;
            gvTp.DataBind();
        }

        private bool IsItemExistInSession(ForecastViewModel model, int Index)
        {
            return model.Forecast.Any(m => m.Index == Index);
        }

        private void ManageSession(CreateForecastDTO createForecastDTO)
        {
            int Index = 0;

            List<CreateForecastDTO> list = new List<CreateForecastDTO>();

            if (Session["Index"] != null)
            {
                Index = Convert.ToInt32(Session["Index"].ToString());
            }

            try
            {
                if (Session["ForecastTemplate"] == null)
                {
                    sessionModel.Forecast = new List<CreateForecastDTO>();
                    //value set



                    createForecastDTO.WeekNo = ddlWeek1.SelectedItem.Text;
                    createForecastDTO.weeknoid = Convert.ToInt32(ddlWeek1.SelectedValue);
                    createForecastDTO.fromDate = txtFromDate1.Text;
                    createForecastDTO.toDate = txtToDate1.Text;
                    createForecastDTO.Index = 1;
                    createForecastDTO.iddetail = "0";

                    //insert into session
                    list.Add(createForecastDTO);
                    sessionModel.Forecast = list;
                    Session["ForecastTemplate"] = sessionModel;
                }
                else
                {
                    //cast
                    sessionModel = (ForecastViewModel)Session["ForecastTemplate"];
                    ////value set   

                    if (IsItemExistInSession(sessionModel, Index))
                    {
                        var obj = sessionModel.Forecast.SingleOrDefault(model => model.Index == Index);

                        obj.WeekNo = ddlWeek1.SelectedItem.Text;

                        obj.weeknoid = Convert.ToInt32( ddlWeek1.SelectedValue.ToString());
                        obj.fromDate = txtFromDate1.Text;
                        obj.toDate = txtToDate1.Text;
                    }

                    else
                    {
                        CreateForecastDTO obj = new CreateForecastDTO();
                        var cnt = sessionModel.Forecast.Count;
                        if (sessionModel.Forecast.Any(model => model.Index == cnt))
                        {
                            obj.Index = (sessionModel.Forecast.Count + 1);
                        }

                        else
                        {
                            obj.Index = cnt;
                        }

                        obj.WeekNo = ddlWeek1.SelectedItem.Text;
                        obj.weeknoid = Convert.ToInt32(ddlWeek1.SelectedValue.ToString());
                        obj.fromDate = txtFromDate1.Text;
                        obj.toDate = txtToDate1.Text;
                        createForecastDTO.iddetail = "0";
                        sessionModel.Forecast.Add(obj);
                        Session["ForecastTemplate"] = sessionModel;
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }

        }

        protected void lnkEdit_Click(object sender, EventArgs e)
        {
               btnAdd.Text = "Update";              
            
            LinkButton ctrl = (LinkButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            var id = (int)gvTp.DataKeys[grdvw.RowIndex].Value;            
           // grdvw.Cells.RemoveAt(id);
            binddata(id);
        }
        private void binddata(int Index)
        {

            sessionModel = (ForecastViewModel)Session["ForecastTemplate"];
            var obj = sessionModel.Forecast.SingleOrDefault(m => m.Index == Index);
            //ddlWeek1.SelectedItem.Text = obj.WeekNo;
            if (ddlWeek1.SelectedValue != obj.weeknoid.ToString())
            {
                ddlWeek1.Items.Insert(0, obj.WeekNo);
                try
                { ddlWeek1.SelectedValue = obj.weeknoid.ToString(); }
                catch
                { }
                
            }
            txtFromDate1.Text = Convert.ToDateTime(obj.fromDate).Date.ToString("dd-MMM-yyyy");
            txtToDate1.Text = Convert.ToDateTime(obj.toDate).Date.ToString("dd-MMM-yyyy");
            Session["Index"] = obj.Index;
        }

        protected void ddlFromYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            Autoyear();
        }
        private void Autoyear()
        {
            string FromMonthid = ddlFromMonth.SelectedValue;
            string Fromyearid = ddlFromYear.SelectedValue;
            DataSet ds = createRSFTemplateDataAccess.GetFillyear(FromMonthid, Fromyearid);
            if (Common.IsValidDataSet(ds))
            {
                ddlToYear.DataSource = ds;
                ddlToYear.DataTextField = "Year";
                ddlToYear.DataValueField = "YearID";
                ddlToYear.DataBind();
            }
            else
            {
                ddlToYear.DataSource = null;
                ddlToYear.DataBind();
            }
        }

        protected void lnkRemove_Click(object sender, EventArgs e)
        {

        }
        protected void imgHelp_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "PurchaseOrderHelp.aspx"));
        }
    }
}

