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



namespace CEMS.WebView
{
    public partial class CreateExpenceRpt : System.Web.UI.Page
    {

        CreateExpenceRptDTO createExpenceRptDTO = new CreateExpenceRptDTO();
        CreateExpenceRptDataAccess createExpenceRptDataAccess = new CreateExpenceRptDataAccess();
        TourPlanDataAccess tpds = new TourPlanDataAccess();
        TourPlanDTO tpdto = new TourPlanDTO();
        //ICreateExpenseReportPresenter createExpenseReportPresenter = (new Resolver()).ResolverCreateExpenseReportPresenter();
        int ExpReportID;
        DataTable dtPart = new DataTable();
        DataTable dtTaxDetails = new DataTable();
        DataTable dtTax = new DataTable();



        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string Date = System.DateTime.Now.ToString();
                DateTime Dt = DateTime.Parse(Date);
                string ProperDate = Dt.ToString("dd/MM/yyyy");
                txtReportDate.Text = ProperDate.ToString();
                lblExpenseDate.Text = ProperDate;
                string UName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                // string Location = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Location"];
                txtEmployeeName.Text = UName.ToString();
                lblEmployeeName.Text = UName.ToString();
                lblStatus.Text = "New Report";
                //  txtlocation.Text = Location.ToString();
                txtUserID.Text = UID.ToString();
                Session["UID"] = UID.ToString();
                FillDataInDropDown();
                FillTourType();
                FillTransportType();
                // FillModeofTransport();
                FillLodgingType();
                FillLocation(createExpenceRptDTO);
                FillDesignation(createExpenceRptDTO);
                AssignFoodLimit(UID);
                FillBindstateRegion();
                ddlTourType.SelectedIndex = 0;
                SetPageName();
            }
        }
        private void SetPageName()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Expense Management";
        }
        private void FillBindstateRegion()
        {
            DataSet ds = new DataSet();
            string uid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

            ds = tpds.AllstateRegion();
            if (ds.Tables[0].Rows.Count > 0)
            {

                ddlState.DataSource = ds.Tables[0];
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
        private void AssignFoodLimit(string uID)

        {
            DataSet ds = createExpenceRptDataAccess.AssignFoodLimit(uID);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                txtFoodDailyLimit.Text = ds.Tables[0].Rows[0]["Limits"].ToString();
            }
        }

        private void FillDataInDropDown()
        {
            try
            {
                DataSet ds = createExpenceRptDataAccess.FillDD();
                if (ds.Tables[3].Rows.Count > 0)
                {
                    ddlStatus.DataValueField = ds.Tables[3].Columns["Expense_Status_ID"].ToString();
                    ddlStatus.DataTextField = ds.Tables[3].Columns["Expense_Status"].ToString();
                    ddlStatus.DataSource = ds.Tables[3];
                    ddlStatus.DataBind();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void FillTourType()
        {
            DataSet ds = createExpenceRptDataAccess.FillTourType();
            if (Common.IsValidDataSet(ds))
            {

                ddlTourType.DataSource = ds;
                ddlTourType.DataTextField = "TourDescription";
                ddlTourType.DataValueField = "ID";
                ddlTourType.DataBind();

                //foreach (DataRow tr in ds.Tables[0].Rows)
                //{
                //      rdbTourType.Items.Add(new ListItem( tr["TourDescription"].ToString(),tr["ID"].ToString()));
                //}
            }
            else
            {
                ddlTourType.DataSource = null;
                ddlTourType.DataBind();
            }
            ddlTourType.Items.Insert(0, "Select");
        }

        private void FillTransportType()
        {
            DataSet ds = createExpenceRptDataAccess.FillTransportType();
            if (Common.IsValidDataSet(ds))
            {
                ddlTransportType.DataSource = ds;
                ddlTransportType.DataTextField = "TransportDes";
                ddlTransportType.DataValueField = "TransportTypeID";
                ddlTransportType.DataBind();
            }
            else
            {
                ddlTransportType.DataSource = null;

                ddlTransportType.DataBind();
            }

            ddlTransportType.Items.Insert(0, "Select");
        }

        private void FillModeofTransport()
        {
            //DataSet ds = createExpenceRptDataAccess.FillModeofTransport();
            //if (Common.IsValidDataSet(ds))
            //{
            //    ddlModeofTransport.DataSource = ds;
            //    ddlModeofTransport.DataTextField = "ModeofTransport";
            //    ddlModeofTransport.DataValueField = "ModeofTransportID";
            //    ddlModeofTransport.DataBind();
            //}
            //else
            //{
            //    ddlModeofTransport.DataSource = null;
            //    ddlModeofTransport.DataBind();
            //}
            //ddlModeofTransport.Items.Insert(0, "Select");
        }

        private void FillLodgingType()


        {
            DataSet ds = createExpenceRptDataAccess.FillLodgingType();
            if (Common.IsValidDataSet(ds))
            {

                ddlLodgingType.DataSource = ds;
                ddlLodgingType.DataTextField = "LodgingType";
                ddlLodgingType.DataValueField = "LodgingTypeID";
                ddlLodgingType.DataBind();

                ddlCityType.DataSource = ds.Tables[1];
                ddlCityType.DataTextField = "CityType";
                ddlCityType.DataValueField = "CityTypeID";
                ddlCityType.DataBind();

                ddlMonthlyEntitlement.DataSource = ds.Tables[2];
                ddlMonthlyEntitlement.DataTextField = "MonthlyEntitlementsDes";
                ddlMonthlyEntitlement.DataValueField = "MonthlyEntitlementsID";
                ddlMonthlyEntitlement.DataBind();
            }
            else
            {
                ddlLodgingType.DataSource = null;
                ddlLodgingType.DataBind();

            }
            ddlLodgingType.Items.Insert(0, "Select");
        }

        private void FillLocation(CreateExpenceRptDTO createExpenceRptDTO)
        {
            createExpenceRptDTO.UserID = Session["UID"].ToString();
            DataSet ds = createExpenceRptDataAccess.SearchLocation(createExpenceRptDTO);
            if (Common.IsValidDataSet(ds))
            {
                createExpenceRptDTO.UserID = txtUserID.Text;
                createExpenceRptDTO.EmployeeName = txtEmployeeName.Text;
                txtlocation.Text = ds.Tables[0].Rows[0]["Location"].ToString();
                lblLocation.Text = ds.Tables[0].Rows[0]["Location"].ToString();
            }

        }

        private void FillDesignation(CreateExpenceRptDTO createExpenceRptDTO)
        {
            createExpenceRptDTO.UserID = Session["UID"].ToString();
            DataSet ds = createExpenceRptDataAccess.SearchDesignation(createExpenceRptDTO);
            if (Common.IsValidDataSet(ds))
            {
                //createExpenseReportDTO.UserID = txtUserID.Text;
                createExpenceRptDTO.EmployeeName = txtEmployeeName.Text;
                txtDesignation.Text = ds.Tables[0].Rows[0]["Designations"].ToString();
                lblDesignation.Text = ds.Tables[0].Rows[0]["Designations"].ToString();
            }

        }
        private string _PostedFiles;

        public string PostedFiles
        {
            get { return _PostedFiles; }
            set { _PostedFiles = value; }

        }
        private void ShowSuccessToast(string Message)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm(); ShowSuccessToast('" + Message + "');", true);
        }

        private void Clearfields()
        {

            txtTransportDailyLimit.Text = "";
            txtLodgingDailyLimit.Text = "";
            txtAmountSpend.Text = "";
            txtVendor.Text = "";
            txtComment.Text = "";
            txtFoodDailyLimit.Text = "";
            txtTotalAmount.Text = "";
            //   gvTempAddExpenseGrid.DataSource = null;
            //  gvTempAddExpenseGrid.DataBind();
            txtReportName.Text = "";
            txtTotalAmount.Text = "";
            txtTourName.Text = "";
            ddlTourType.SelectedIndex = -1;
            txtReportName.Enabled = true;
            txtTourName.Enabled = true;
            ddlTourType.Enabled = true;

        }

        protected void btnAddExpense_Click(object sender, EventArgs e)
        {
            btnSubmit.Visible = true;
            //ddlTourType.Enabled = false;
            //txtReportName.Enabled = false;
            //txtTourName.Enabled = false;
            if (FileUpload1.HasFile)
            {
                try
                {
                    hdnfield1.Value = FileUpload1.FileName;
                    string filename = Path.GetFileName(hdnfield1.Value);
                    FileUpload1.SaveAs(Server.MapPath("~/ExpenceImage/") + filename);
                    StatusLabel.Text = "Upload status: File uploaded!";
                    // Response.Write("file Upload Sucessfully");
                }
                catch (Exception ex)
                {
                    StatusLabel.Text = "Upload status: The file could not be uploaded. The following error occured: " + ex.Message;

                }
            }
            insertEDItemsToTemp();

            StatusLabel.Text = "";
            updateTravel.Update();

        }

        private void insertEDItemsToTemp()
        {
            ViewState["Report_Name"] = txtReportName.Text + "|";
            ViewState["UserId"] = txtUserID.Text + "|";
            ViewState["Emp_Name"] = txtEmployeeName.Text + "|";
            ViewState["Report_Date"] = txtReportDate.Text + "|";
            ViewState["Location"] = txtlocation.Text + "|";
            ViewState["Designation"] = txtDesignation.Text + "|";
            ViewState["Status"] = ddlStatus.SelectedItem.Text + "|";
            ViewState["Tour_Name"] = txtTourName.Text + "|";
            ViewState["Tour_Type"] = ddlTourType.SelectedItem.Text + "|";
            ViewState["Transport_Type"] = ddlTransportType.SelectedItem.Text + "|";
            ViewState["Mode_Of_Transport"] = ddlModeofTransport.SelectedItem.Text + "|";
            ViewState["Transport_DailyLimit"] = txtTransportDailyLimit.Text + "|";
            //ViewState["Lodging_Type"] = ddlLodgingType.SelectedItem.Text + "|";
            //ViewState["CityType"] = ddlCityType.SelectedItem.Text + "|";
            //ViewState["Lodging_DailyLimit"] = txtLodgingDailyLimit.Text + "|";
            //ViewState["FoodLimit"] = txtFoodDailyLimit.Text + "|";
            ViewState["Amount_Spend"] = txtAmountSpend.Text + "|";
            ViewState["Vendor_Name"] = txtVendor.Text + "|";
            ViewState["Attach_Reciept"] = ddlReciept.SelectedItem.Text + "|";
            ViewState["Comment"] = txtComment.Text + "|";
            //ViewState["MonthlyEntitlement"] = ddlMonthlyEntitlement.SelectedItem.Text + "|";
            //ViewState["MonthlyDailyLimit"] = txtMonthlyDailyLimit.Text + "|";
            ViewState["TotalAmount"] = txtTotalAmount.Text + "|";
            ViewState["UploadImage"] = hdnfield1.Value + "|";
            ViewState["ExpenseType"] = ddlTransportType.SelectedItem.Text + "|";
            CreateTablePart();
            clearPartsData();
        }

        public void CreateTablePart()
        {

            string[] sa = ViewState["Report_Name"].ToString().Split('|');
            string[] sb = ViewState["UserId"].ToString().Split('|');
            string[] sc = ViewState["Emp_Name"].ToString().Split('|');
            string[] sd = ViewState["Report_Date"].ToString().Split('|');
            string[] se = ViewState["Location"].ToString().Split('|');
            string[] sf = ViewState["Designation"].ToString().Split('|');
            string[] sg = ViewState["Status"].ToString().Split('|');
            string[] sh = ViewState["Tour_Name"].ToString().Split('|');
            string[] si = ViewState["Tour_Type"].ToString().Split('|');
            string[] sj = ViewState["Transport_Type"].ToString().Split('|');
            string[] sk = ViewState["Mode_Of_Transport"].ToString().Split('|');
            string[] sl = ViewState["Transport_DailyLimit"].ToString().Split('|');
            //string[] sm = ViewState["Lodging_Type"].ToString().Split('|');
            //string[] sn = ViewState["CityType"].ToString().Split('|');
            //string[] so = ViewState["Lodging_DailyLimit"].ToString().Split('|');
            //string[] sp = ViewState["FoodLimit"].ToString().Split('|');
            string[] sq = ViewState["Amount_Spend"].ToString().Split('|');
            string[] sr = ViewState["Vendor_Name"].ToString().Split('|');
            string[] ss = ViewState["Attach_Reciept"].ToString().Split('|');
            string[] st = ViewState["Comment"].ToString().Split('|');
            //string[] su = ViewState["MonthlyEntitlement"].ToString().Split('|');
            //string[] sv = ViewState["MonthlyDailyLimit"].ToString().Split('|');
            string[] sw = ViewState["TotalAmount"].ToString().Split('|');
            string[] sx = ViewState["UploadImage"].ToString().Split('|');
            string[] sy = ViewState["ExpenseType"].ToString().Split('|');

            int recordnum = sa.Length;
            int count = 0;
            dtPart = (DataTable)Session["TravelData"];
            if (dtPart != null)
            {
                count = dtPart.Rows.Count;
            }
            else
            {
                createTableForPart();
            }


            for (int j = 0; j < recordnum - 1; j++)
            {
                DataRow dr = dtPart.NewRow();
                dr["ID"] = (count + 1).ToString();
                dr["Report_Name"] = sa[j].ToString();
                dr["UserId"] = sb[j].ToString();
                dr["Emp_Name"] = sc[j].ToString();
                dr["Report_Date"] = sd[j].ToString();
                dr["Location"] = se[j].ToString();
                dr["Designation"] = sf[j].ToString();
                dr["Status"] = sg[j].ToString();
                dr["Tour_Name"] = sh[j].ToString();
                dr["Tour_Type"] = si[j].ToString();
                dr["Transport_Type"] = sj[j].ToString();
                dr["Mode_Of_Transport"] = sk[j].ToString();
                dr["Transport_DailyLimit"] = sl[j].ToString();
                //dr["Lodging_Type"] = sm[j].ToString();
                //dr["CityType"] = sn[j].ToString();
                //dr["Lodging_DailyLimit"] = so[j].ToString();
                //dr["FoodLimit"] = sp[j].ToString();
                dr["Amount_Spend"] = sq[j].ToString();
                dr["Vendor_Name"] = sr[j].ToString();
                dr["Attach_Reciept"] = ss[j].ToString();
                dr["Comment"] = st[j].ToString();
                //dr["MonthlyEntitlement"] = su[j].ToString();
                //dr["MonthlyDailyLimit"] = sv[j].ToString();
                dr["TotalAmount"] = sw[j].ToString();
                dr["UploadImage"] = sx[j].ToString();
                dr["ExpenseType"] = sy[j].ToString();

                dtPart.Rows.Add(dr);
            }

            Session["TravelData"] = dtPart;
            CtrlExpenseGrid.Bind(dtPart);



        }

        public void clearPartsData()
        {

            ddlReciept.SelectedIndex = -1;
            txtVendor.Text = "";
            //txtFoodDailyLimit.Text = "";
            ddlStatus.SelectedIndex = -1;
            txtAmountSpend.Text = "";
            txtComment.Text = "";
            txtTransportDailyLimit.Text = "";
            //ddlMonthlyEntitlement.SelectedIndex = -1;
            ddlModeofTransport.SelectedIndex = -1;
            ddlTransportType.SelectedIndex = -1;
            //ddlLodgingType.SelectedIndex = -1;
            //ddlCityType.SelectedIndex = -1;
            //txtMonthlyDailyLimit.Text = "";



            ViewState["Report_Name"] = null;
            ViewState["UserId"] = null;
            ViewState["Emp_Name"] = null;
            ViewState["Report_Date"] = null;
            ViewState["Location"] = null;
            ViewState["Designation"] = null;
            ViewState["Status"] = null;
            ViewState["Tour_Name"] = null;
            ViewState["Tour_Type"] = null;
            ViewState["Transport_Type"] = null;
            ViewState["Mode_Of_Transport"] = null;
            ViewState["Transport_DailyLimit"] = null;
            //ViewState["Lodging_Type"] = null;
            //ViewState["CityType"] = null;
            //ViewState["Lodging_DailyLimit"] = null;
            //ViewState["FoodLimit"] = null;
            ViewState["Amount_Spend"] = null;
            ViewState["Vendor_Name"] = null;
            ViewState["Attach_Reciept"] = null;
            ViewState["Comment"] = null;
            //ViewState["MonthlyEntitlement"] = null;
            //ViewState["MonthlyDailyLimit"] = null;
            ViewState["TotalAmount"] = null;
            ViewState["UploadImage"] = null;
            ViewState["ExpenseType"] = null;
        }

        public DataTable createTableForPart()
        {
            dtPart = new DataTable();
            dtPart.Columns.Add("ID");
            dtPart.Columns.Add("Report_Name");
            dtPart.Columns.Add("UserId");
            dtPart.Columns.Add("Emp_Name");
            dtPart.Columns.Add("Report_Date");
            dtPart.Columns.Add("Location");
            dtPart.Columns.Add("Designation");
            dtPart.Columns.Add("Status");
            dtPart.Columns.Add("Tour_Name");
            dtPart.Columns.Add("Tour_Type");
            dtPart.Columns.Add("Transport_Type");
            dtPart.Columns.Add("Mode_Of_Transport");
            dtPart.Columns.Add("Transport_DailyLimit");
            //dtPart.Columns.Add("Lodging_Type");
            //dtPart.Columns.Add("CityType");
            //dtPart.Columns.Add("Lodging_DailyLimit");
            //dtPart.Columns.Add("FoodLimit");
            dtPart.Columns.Add("Amount_Spend");
            dtPart.Columns.Add("Vendor_Name");
            dtPart.Columns.Add("Attach_Reciept");
            dtPart.Columns.Add("Comment");
            //dtPart.Columns.Add("MonthlyEntitlement");
            //dtPart.Columns.Add("MonthlyDailyLimit");
            dtPart.Columns.Add("TotalAmount");
            dtPart.Columns.Add("UploadImage");
            dtPart.Columns.Add("ExpenseType");
            dtPart.AcceptChanges();

            return dtPart;


        }


        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            int resultPPR = 0, count = 0;

            try
            {
                if (Session["TravelData"] != null || Session["FoodExpense"] != null || Session["LodgingExpense"] != null || Session["OtherExpense"] != null)
                {
                    createExpenceRptDTO.ExpRptID = Convert.ToString(ExpReportID);
                    createExpenceRptDTO.Report_Name = txtReportName.Text;/////
                    createExpenceRptDTO.Emp_Name = txtEmployeeName.Text;
                    createExpenceRptDTO.Report_Date = txtReportDate.Text;
                    createExpenceRptDTO.Location = txtlocation.Text;
                    createExpenceRptDTO.Designation = txtDesignation.Text;
                    createExpenceRptDTO.Status = ddlStatus.Text;
                    createExpenceRptDTO.Tour_Name = txtTourName.Text;////
                    createExpenceRptDTO.Tour_Type = ddlTourType.Text;////
                    createExpenceRptDTO.Transport_Type = ddlTransportType.Text;
                    createExpenceRptDTO.Mode_Of_Transport = ddlModeofTransport.Text;
                    createExpenceRptDTO.Transport_DailyLimit = txtTransportDailyLimit.Text;
                    createExpenceRptDTO.Lodging_Type = ddlLodgingType.Text;
                    createExpenceRptDTO.CityType = ddlCityType.Text;
                    createExpenceRptDTO.Lodging_DailyLimit = txtLodgingDailyLimit.Text;
                    createExpenceRptDTO.Amount_Spend = txtAmountSpend.Text;
                    createExpenceRptDTO.Vendor_Name = txtVendor.Text;
                    createExpenceRptDTO.Attach_Reciept = ddlReciept.Text;
                    createExpenceRptDTO.Expense_Comment = txtComment.Text;
                    createExpenceRptDTO.FoodLimit = txtFoodDailyLimit.Text;
                    createExpenceRptDTO.UserID = txtUserID.Text;
                    createExpenceRptDTO.MonthlyEntitlement = ddlMonthlyEntitlement.Text;
                    createExpenceRptDTO.MonthlyDaliyLimit = txtMonthlyDailyLimit.Text;
                    createExpenceRptDTO.TotalAmount = txtTotalAmount.Text;
                    createExpenceRptDTO.UploadImage = hdnfield1.Value;
                    createExpenceRptDTO.UploadFoodImage = hdnfield2.Value;
                    createExpenceRptDTO.UploadLodgingImage = hdnfield3.Value;
                    createExpenceRptDTO.UploadOtherImage = hdnfield4.Value;
                    createExpenceRptDTO.StateID = ddlState.SelectedValue.ToString();
                    createExpenceRptDTO.DistrictID = ddlCityCode.SelectedValue.ToString();

                    DataSet ds = createExpenceRptDataAccess.InsertExpense(createExpenceRptDTO);
                    if (ds != null)
                    {
                        ExpReportID = Convert.ToInt32(ds.Tables[0].Rows[0]["Exp_Report_ID"].ToString());
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Ooops!!! Some Issue Occured!!!!')", true);
                    }

                    if (Session["FoodExpense"] != null)
                    {


                        //createExpenceRptDTO.FoodDailyLimit = txtFoodDailyLimit.Text;
                        //createExpenceRptDTO.FoodAmmountSpend = txtFoodAmmountSpend.Text;
                        //createExpenceRptDTO.FoodVender = txtFoodVender.Text;
                        //createExpenceRptDTO.FoodReceipt = ddlFoodReceipt.SelectedItem.Text;
                        //createExpenceRptDTO.FoodComment = txtFoodComment.Text;
                        DataTable dtFoodExpense = (DataTable)Session["FoodExpense"];
                        for (int f = 0; f < dtFoodExpense.Rows.Count; f++)
                        {
                            SqlParameter[] parameterParts = new SqlParameter[15];
                            parameterParts[0] = new SqlParameter("@Report_Name", dtFoodExpense.Rows[f]["Report_Name"].ToString());
                            parameterParts[1] = new SqlParameter("@Tour_Name", dtFoodExpense.Rows[f]["Tour_Name"].ToString());
                            parameterParts[2] = new SqlParameter("@Tour_Type", dtFoodExpense.Rows[f]["Tour_Type"].ToString());
                            parameterParts[3] = new SqlParameter("@TotalAmount", dtFoodExpense.Rows[f]["TotalAmount"].ToString());
                            parameterParts[4] = new SqlParameter("@FoodLimit", dtFoodExpense.Rows[f]["FoodDailyLimit"].ToString());
                            parameterParts[5] = new SqlParameter("@FoodAmtSpend", dtFoodExpense.Rows[f]["AmountSpend"].ToString());
                            parameterParts[6] = new SqlParameter("@FoodVendor", dtFoodExpense.Rows[f]["FoodVender"].ToString());
                            parameterParts[7] = new SqlParameter("@FoodReceipt", dtFoodExpense.Rows[f]["FoodReceipt"].ToString());

                            parameterParts[8] = new SqlParameter("@FoodComment", dtFoodExpense.Rows[f]["FoodComment"].ToString());
                            parameterParts[9] = new SqlParameter("@ExpReportIDERD", ExpReportID);
                            parameterParts[10] = new SqlParameter("@UploadFoodImage", dtFoodExpense.Rows[f]["UploadFoodImage"].ToString());
                            parameterParts[11] = new SqlParameter("@TabName", "Food");
                            parameterParts[12] = new SqlParameter("@Operation", "InsertExpenseReportDetails");
                            parameterParts[13] = new SqlParameter("@ExpenseType", dtFoodExpense.Rows[f]["ExpenseType"].ToString());
                            parameterParts[14] = new SqlParameter("@Amount_Spend", dtFoodExpense.Rows[f]["AmountSpend"].ToString());


                            resultPPR = DBConnection.ExecuteNonQuery("proc_CEMSRevamp_DML_ExpenseManagement_Web", parameterParts);

                            if (resultPPR > 0)
                            {
                                count++;
                            }
                        }

                    }

                    if (Session["TravelData"] != null)
                    {
                        DataTable dtparts1 = (DataTable)Session["TravelData"];
                        for (int i = 0; i < dtparts1.Rows.Count; i++)
                        {
                            string EXPRPTID = dtparts1.Rows[i]["ID"].ToString();
                            SqlParameter[] parameterParts = new SqlParameter[21];

                            parameterParts[0] = new SqlParameter("@Report_Name", dtparts1.Rows[i]["Report_Name"].ToString());
                            parameterParts[1] = new SqlParameter("@Emp_Name", dtparts1.Rows[i]["Emp_Name"].ToString());
                            parameterParts[2] = new SqlParameter("@Report_Date", dtparts1.Rows[i]["Report_Date"].ToString());
                            parameterParts[3] = new SqlParameter("@Location", dtparts1.Rows[i]["Location"].ToString());
                            parameterParts[4] = new SqlParameter("@Designation", dtparts1.Rows[i]["Designation"].ToString());
                            parameterParts[5] = new SqlParameter("@Status", dtparts1.Rows[i]["Status"].ToString());
                            parameterParts[6] = new SqlParameter("@Tour_Name", dtparts1.Rows[i]["Tour_Name"].ToString());
                            parameterParts[7] = new SqlParameter("@Tour_Type", dtparts1.Rows[i]["Tour_Type"].ToString());
                            parameterParts[8] = new SqlParameter("@Transport_Type", dtparts1.Rows[i]["Transport_Type"].ToString());
                            parameterParts[9] = new SqlParameter("@Mode_Of_Transport", dtparts1.Rows[i]["Mode_Of_Transport"].ToString());
                            parameterParts[10] = new SqlParameter("@Transport_DailyLimit", dtparts1.Rows[i]["Transport_DailyLimit"].ToString());
                            //parameterParts[11] = new SqlParameter("@Lodging_Type", dtparts1.Rows[i]["Lodging_Type"].ToString());
                            //parameterParts[12] = new SqlParameter("@Lodging_DailyLimit", dtparts1.Rows[i]["Lodging_DailyLimit"].ToString());
                            //parameterParts[13] = new SqlParameter("@Amount_Spend", dtparts1.Rows[i]["Amount_Spend"].ToString());
                            parameterParts[11] = new SqlParameter("@Vendor_Name", dtparts1.Rows[i]["Vendor_Name"].ToString());
                            parameterParts[12] = new SqlParameter("@Attach_Reciept", dtparts1.Rows[i]["Attach_Reciept"].ToString());
                            parameterParts[13] = new SqlParameter("@Comment", dtparts1.Rows[i]["Comment"].ToString());
                            //parameterParts[17] = new SqlParameter("@FoodLimit", dtparts1.Rows[i]["FoodLimit"].ToString());
                            //parameterParts[18] = new SqlParameter("@CityType", dtparts1.Rows[i]["CityType"].ToString());
                            parameterParts[14] = new SqlParameter("@UserID", dtparts1.Rows[i]["UserId"].ToString());
                            parameterParts[15] = new SqlParameter("@ExpReportIDERD", ExpReportID);
                            //parameterParts[21] = new SqlParameter("@MonthlyEntitlement", dtparts1.Rows[i]["MonthlyEntitlement"].ToString());
                            //parameterParts[22] = new SqlParameter("@MonthlyDaliyLimit", dtparts1.Rows[i]["MonthlyDailyLimit"].ToString());
                            parameterParts[16] = new SqlParameter("@TabName", "Travel");
                            parameterParts[17] = new SqlParameter("@Operation", "InsertExpenseReportDetails");
                            parameterParts[18] = new SqlParameter("@UploadImage", dtparts1.Rows[i]["UploadImage"].ToString());
                            parameterParts[19] = new SqlParameter("@Amount_Spend", dtparts1.Rows[i]["Amount_Spend"].ToString());
                            parameterParts[20] = new SqlParameter("@ExpenseType", dtparts1.Rows[i]["ExpenseType"].ToString());
                            resultPPR = DBConnection.ExecuteNonQuery("proc_CEMSRevamp_DML_ExpenseManagement_Web", parameterParts);

                            if (resultPPR > 0)
                            {
                                count++;
                            }
                        }
                    }

                    if (Session["LodgingExpense"] != null)
                    {
                        DataTable dtLodgingExpense = (DataTable)Session["LodgingExpense"];
                        for (int f = 0; f < dtLodgingExpense.Rows.Count; f++)
                        {
                            SqlParameter[] parameterParts = new SqlParameter[17];
                            parameterParts[0] = new SqlParameter("@Report_Name", dtLodgingExpense.Rows[f]["Report_Name"].ToString());
                            parameterParts[1] = new SqlParameter("@Tour_Name", dtLodgingExpense.Rows[f]["Tour_Name"].ToString());
                            parameterParts[2] = new SqlParameter("@Tour_Type", dtLodgingExpense.Rows[f]["Tour_Type"].ToString());
                            parameterParts[3] = new SqlParameter("@TotalAmount", dtLodgingExpense.Rows[f]["TotalAmount"].ToString());

                            parameterParts[4] = new SqlParameter("@Lodging_Type", dtLodgingExpense.Rows[f]["Lodging_Type"].ToString());
                            parameterParts[5] = new SqlParameter("@CityType", dtLodgingExpense.Rows[f]["City_Type"].ToString());
                            parameterParts[6] = new SqlParameter("@Lodging_DailyLimit", dtLodgingExpense.Rows[f]["Lodging_Daily_Limit"].ToString());
                            parameterParts[7] = new SqlParameter("@LodgingAmountSpend", dtLodgingExpense.Rows[f]["Amount_Spend"].ToString());
                            parameterParts[8] = new SqlParameter("@LodgingVendor", dtLodgingExpense.Rows[f]["Vendor"].ToString());
                            parameterParts[9] = new SqlParameter("@LodgingReceipt", dtLodgingExpense.Rows[f]["Receipt"].ToString());
                            parameterParts[10] = new SqlParameter("@LodgingComment", dtLodgingExpense.Rows[f]["LodgingComment"].ToString());
                            parameterParts[11] = new SqlParameter("@UploadLodgingImage", dtLodgingExpense.Rows[f]["UploadLodgingImage"].ToString());

                            parameterParts[12] = new SqlParameter("@ExpReportIDERD", ExpReportID);
                            parameterParts[13] = new SqlParameter("@TabName", "Lodging");
                            parameterParts[14] = new SqlParameter("@Operation", "InsertExpenseReportDetails");
                            parameterParts[15] = new SqlParameter("@ExpenseType", dtLodgingExpense.Rows[f]["ExpenseType"].ToString());
                            parameterParts[16] = new SqlParameter("@Amount_Spend", dtLodgingExpense.Rows[f]["Amount_Spend"].ToString());
                            resultPPR = DBConnection.ExecuteNonQuery("proc_CEMSRevamp_DML_ExpenseManagement_Web", parameterParts);

                            if (resultPPR > 0)
                            {
                                count++;
                            }
                        }
                    }
                    if (Session["OtherExpense"] != null)
                    {
                        DataTable dtOtherExpense = (DataTable)Session["OtherExpense"];
                        for (int f = 0; f < dtOtherExpense.Rows.Count; f++)
                        {
                            SqlParameter[] parameterParts = new SqlParameter[16];
                            parameterParts[0] = new SqlParameter("@Report_Name", dtOtherExpense.Rows[f]["Report_Name"].ToString());
                            parameterParts[1] = new SqlParameter("@Tour_Name", dtOtherExpense.Rows[f]["Tour_Name"].ToString());
                            parameterParts[2] = new SqlParameter("@Tour_Type", dtOtherExpense.Rows[f]["Tour_Type"].ToString());
                            parameterParts[3] = new SqlParameter("@TotalAmount", dtOtherExpense.Rows[f]["TotalAmount"].ToString());

                            parameterParts[4] = new SqlParameter("@MonthlyEntitlement", dtOtherExpense.Rows[f]["Monthly_Entitlement"].ToString());
                            parameterParts[5] = new SqlParameter("@MonthlyDaliyLimit", dtOtherExpense.Rows[f]["Monthly_Daily_Limit"].ToString());
                            parameterParts[6] = new SqlParameter("@OtherAmountSpend", dtOtherExpense.Rows[f]["Other_Amount_Spend"].ToString());
                            parameterParts[7] = new SqlParameter("@OtherVendor", dtOtherExpense.Rows[f]["Vendor"].ToString());
                            parameterParts[8] = new SqlParameter("@OtherReceipt", dtOtherExpense.Rows[f]["Receipt"].ToString());
                            parameterParts[9] = new SqlParameter("@OtherComment", dtOtherExpense.Rows[f]["Other_Comment"].ToString());
                            parameterParts[10] = new SqlParameter("@UploadOtherImage", dtOtherExpense.Rows[f]["UploadOtherImage"].ToString());

                            parameterParts[11] = new SqlParameter("@ExpReportIDERD", ExpReportID);

                            parameterParts[12] = new SqlParameter("@TabName", "Other");
                            parameterParts[13] = new SqlParameter("@Operation", "InsertExpenseReportDetails");
                            parameterParts[14] = new SqlParameter("@ExpenseType", dtOtherExpense.Rows[f]["ExpenseType"].ToString());
                            parameterParts[15] = new SqlParameter("@Amount_Spend", dtOtherExpense.Rows[f]["Other_Amount_Spend"].ToString());
                            resultPPR = DBConnection.ExecuteNonQuery("proc_CEMSRevamp_DML_ExpenseManagement_Web", parameterParts);

                            if (resultPPR > 0)
                            {
                                count++;
                            }
                        }

                    }

                    if (count > 0)
                    {
                        Session.Remove("TravelData");
                        Session.Remove("FoodExpense");
                        Session.Remove("LodgingExpense");
                        Session.Remove("OtherExpense");

                        //  gvTempAddExpenseGrid.DataSource = null;
                        // gvTempAddExpenseGrid.DataBind();
                        Clearfields();
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Expense has been created successfully and your Expense Id is = " + ExpReportID.ToString() + "')", true);
                        count = 0;
                    }

                }

            }
            catch (Exception)
            {
                throw;

            }
        }

        [System.Web.Services.WebMethod]
        public static string GetDailyLimit(int id)
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@ModeofTransport", id);
            param[1] = new SqlParameter("@Operation", "Limits");
            ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);

            return ds.Tables[0].Rows[0]["DailyLimit"].ToString();

        }

        protected void ddlModeofTransport_SelectedIndexChanged1(object sender, EventArgs e)
        {
            try
            {
                DataSet ds = new DataSet();
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@ModeofTransport", ddlModeofTransport.SelectedValue);
                param[1] = new SqlParameter("@UserID", txtUserID.Text);
                param[2] = new SqlParameter("@Operation", "Limits");
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);
                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    txtTransportDailyLimit.Text = ds.Tables[0].Rows[0]["DailyLimit"].ToString();
                }
                else
                {
                    txtTransportDailyLimit.Text = "";
                }
            }
            catch (Exception ex)
            {

            }
        }

        protected void ddlCityType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataSet ds = new DataSet();
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@UserID", txtUserID.Text);
                param[1] = new SqlParameter("@CityType", ddlCityType.SelectedValue);
                param[2] = new SqlParameter("@Operation", "LodgingLimit1");
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);
                if(Common.IsValidDataSet(ds))
                { 
                txtLodgingDailyLimit.Text = ds.Tables[0].Rows[0]["Limits"].ToString();
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        protected void ddlMonthlyEntitlement_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataSet ds = new DataSet();
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@MonthlyEntitlementDes", ddlMonthlyEntitlement.SelectedValue);
                param[1] = new SqlParameter("@Operation", "Monthly");
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);
                if (Common.IsValidDataSet(ds))
                {
                    txtMonthlyDailyLimit.Text = ds.Tables[0].Rows[0]["Limits"].ToString();
                }

            }
            catch (Exception ex)
            {

            }

        }

        protected void rdbDayTour_CheckedChanged(object sender, EventArgs e)
        {
            Response.Write("day");
        }

        protected void rdbOutTour_CheckedChanged(object sender, EventArgs e)
        {
            Response.Write("out");
        }

        protected void btnTravelUpload_Click(object sender, EventArgs e)
        {
            //if (FileUpload1.HasFile)
            //{
            //    //try
            //    //{
            //    //    hdnfield1.Value = FileUpload1.FileName;
            //    //    string filename = Path.GetFileName(hdnfield1.Value);
            //    //    FileUpload1.SaveAs(Server.MapPath("~/ExpenceImage/") + filename);
            //    //    StatusLabel.Text = "Upload status: File uploaded!";
            //    //    // Response.Write("file Upload Sucessfully");
            //    //}
            //    //catch (Exception ex)
            //    //{
            //    //    StatusLabel.Text = "Upload status: The file could not be uploaded. The following error occured: " + ex.Message;

            //    //}
            //}
        }



        #region Food
        protected void btnFoodAddExpense_Click(object sender, EventArgs e)
        {

            //ddlTourType.Enabled = false;
            //txtReportName.Enabled = false;
            //txtTourName.Enabled = false;

            //call user control


            if (FileUpload2.HasFile)
            {
                try
                {
                    hdnfield2.Value = FileUpload2.FileName;
                    string filename = Path.GetFileName(hdnfield2.Value);
                    FileUpload2.SaveAs(Server.MapPath("~/ExpenceImage/") + filename);
                    StatusLabel2.Text = "Upload status: File uploaded!";
                    // Response.Write("file Upload Sucessfully");
                }
                catch (Exception ex)
                {
                    StatusLabel2.Text = "Upload status: The file could not be uploaded. The following error occured: " + ex.Message;
                }
            }
            StatusLabel2.Text = "";
            ctrlExpenseFood.Bind(AddToFoodSession());

            ClearFoodControls();

            updateFood.Update();
            //AddToFoodSession();

        }

        private DataTable AddToFoodSession()
        {
            if (Session["FoodExpense"] == null)
            {
                DataTable dt = CreateTableForFood();
                return AddFoodExpenseRowToDataTable(dt);
            }
            else
            {
                //cast
                //DataTable dt1 = CreateTableForFood();
                DataTable dtFood = (DataTable)Session["FoodExpense"];
                return AddFoodExpenseRowToDataTable(dtFood);
            }
        }

        private DataTable AddFoodExpenseRowToDataTable(DataTable dtFood)
        {
            //add new row
            DataRow dr = dtFood.NewRow();
            dr["ID"] = Guid.NewGuid();
            dr["Report_Name"] = txtReportName.Text.ToString().Trim();
            dr["Tour_Name"] = txtTourName.Text.ToString().Trim();
            dr["Tour_Type"] = ddlTourType.SelectedItem.Text;
            dr["TotalAmount"] = txtTotalAmount.Text.ToString().Trim().Replace(",", "");
            dr["AmountSpend"] = txtFoodAmmountSpend.Text.ToString().Trim().Replace(",", "");
            dr["FoodDailyLimit"] = txtFoodDailyLimit.Text.ToString().Trim();
            dr["FoodVender"] = txtFoodVender.Text.ToString().Trim();
            dr["FoodReceipt"] = ddlFoodReceipt.SelectedItem.Text;
            dr["UploadFoodImage"] = hdnfield2.Value;
            dr["FoodComment"] = txtFoodComment.Text.ToString().Trim();
            dr["ExpenseType"] = "Food";

            dtFood.Rows.Add(dr);
            Session["FoodExpense"] = dtFood;
            return dtFood;
        }

        public DataTable CreateTableForFood()
        {
            var dtFood = new DataTable();
            dtFood.Columns.Add("ID");
            dtFood.Columns.Add("Report_Name");
            dtFood.Columns.Add("Tour_Name");
            dtFood.Columns.Add("Tour_Type");
            dtFood.Columns.Add("TotalAmount");
            dtFood.Columns.Add("AmountSpend");
            dtFood.Columns.Add("FoodDailyLimit");
            dtFood.Columns.Add("FoodVender");
            dtFood.Columns.Add("FoodReceipt");
            dtFood.Columns.Add("UploadFoodImage");
            dtFood.Columns.Add("FoodComment");
            dtFood.Columns.Add("ExpenseType");
            dtFood.AcceptChanges();
            return dtFood;
        }

        private void ClearFoodControls()

        {
            txtFoodAmmountSpend.Text = "";
            // txtFoodDailyLimit.Text = "";
            txtFoodVender.Text = "";
            ddlFoodReceipt.SelectedIndex = -1;
            txtFoodComment.Text = "";
        }

        #endregion

        #region Lodging

        protected void btnLodgingAddExpense_Click(object sender, EventArgs e)
        {

            //ddlTourType.Enabled = false;
            //txtReportName.Enabled = false;
            //txtTourName.Enabled = false;
            //call user control
            if (FileUpload3.HasFile)
            {
                try
                {
                    hdnfield3.Value = FileUpload3.FileName;
                    string filename = Path.GetFileName(hdnfield3.Value);
                    FileUpload3.SaveAs(Server.MapPath("~/ExpenceImage/") + filename);
                    StatusLabel3.Text = "Upload status: File uploaded!";
                    // Response.Write("file Upload Sucessfully");
                }
                catch (Exception ex)
                {
                    StatusLabel3.Text = "Upload status: The file could not be uploaded. The following error occured: " + ex.Message;
                }
            }
            ctrlExpenselodging.Bind(AddToLodgingSession());
            StatusLabel3.Text = "";
            ClearLodgingControls();
            updateLodging.Update();
        }

        private DataTable AddToLodgingSession()
        {

            if (Session["LodgingExpense"] == null)
            {
                DataTable dt = CreateTableForLodging();
                return AddLodgingExpenseRowToDataTable(dt);
            }
            else
            {
                //cast
                DataTable dt = (DataTable)Session["LodgingExpense"];
                return AddLodgingExpenseRowToDataTable(dt);
            }
            //throw new NotImplementedException();
        }

        private DataTable AddLodgingExpenseRowToDataTable(DataTable dtLodging)
        {
            //add new row
            DataRow dr = dtLodging.NewRow();
            dr["ID"] = Guid.NewGuid();
            dr["Report_Name"] = txtReportName.Text.ToString().Trim();
            dr["Tour_Name"] = txtTourName.Text.ToString().Trim();
            dr["Tour_Type"] = ddlTourType.SelectedItem.Text;
            dr["TotalAmount"] = txtTotalAmount.Text.ToString().Trim().Replace(",", "");
            dr["Lodging_Type"] = ddlLodgingType.SelectedItem.Text.ToString().Trim();
            dr["City_Type"] = ddlCityType.SelectedItem.Text.ToString().Trim();
            dr["Lodging_Daily_Limit"] = txtLodgingDailyLimit.Text.ToString().Trim();
            dr["Amount_Spend"] = txtLodgingAmountSpend.Text.ToString().Trim().Replace(",", ""); ;
            dr["Vendor"] = txtLodgingVendor.Text.ToString().Trim();
            dr["Receipt"] = ddlLodgingReceipt.Text.ToString().Trim();
            dr["UploadLodgingImage"] = hdnfield3.Value;
            dr["LodgingComment"] = txtLodgingComment.Text.ToString().Trim();
            dr["ExpenseType"] = ddlLodgingType.SelectedItem.Text.ToString().Trim();

            dtLodging.Rows.Add(dr);
            Session["LodgingExpense"] = dtLodging;
            return dtLodging;
        }

        private DataTable CreateTableForLodging()
        {
            var dtLodging = new DataTable();
            dtLodging.Columns.Add("ID");
            dtLodging.Columns.Add("Report_Name");
            dtLodging.Columns.Add("Tour_Name");
            dtLodging.Columns.Add("Tour_Type");
            dtLodging.Columns.Add("TotalAmount");
            dtLodging.Columns.Add("Lodging_Type");
            dtLodging.Columns.Add("City_Type");
            dtLodging.Columns.Add("Lodging_Daily_Limit");
            dtLodging.Columns.Add("Amount_Spend");
            dtLodging.Columns.Add("Vendor");
            dtLodging.Columns.Add("Receipt");
            dtLodging.Columns.Add("UploadLodgingImage");
            dtLodging.Columns.Add("LodgingComment");
            dtLodging.Columns.Add("ExpenseType");
            dtLodging.AcceptChanges();
            return dtLodging;
        }

        private void ClearLodgingControls()
        {
            ddlLodgingType.SelectedIndex = -1;
            ddlCityType.SelectedIndex = -1;
            txtLodgingDailyLimit.Text = "";
            txtLodgingAmountSpend.Text = "";
            txtLodgingVendor.Text = "";
            ddlLodgingReceipt.SelectedIndex = -1;
            txtLodgingComment.Text = "";
        }

        #endregion

        #region Other
        protected void btnOtherAddExpense_Click(object sender, EventArgs e)
        {
            //Call User Control
            //ddlTourType.Enabled = false;
            //txtReportName.Enabled = false;
            //txtTourName.Enabled = false;
            if (FileUpload4.HasFile)
            {
                try
                {
                    hdnfield4.Value = FileUpload4.FileName;
                    string filename = Path.GetFileName(hdnfield4.Value);
                    FileUpload4.SaveAs(Server.MapPath("~/ExpenceImage/") + filename);
                    StatusLabel4.Text = "Upload status: File uploaded!";
                    // Response.Write("file Upload Sucessfully");
                }
                catch (Exception ex)
                {
                    StatusLabel4.Text = "Upload status: The file could not be uploaded. The following error occured: " + ex.Message;
                }
            }
            StatusLabel4.Text = "";
            ctrlExpeseOther.Bind(AddToOtherSession());

            ClearOtherControls();
            Updateother.Update();
        }

        private DataTable AddToOtherSession()
        {
            if (Session["OtherExpense"] == null)
            {
                DataTable dtOther = CreateTableForOther();
                return AddOtherExpenseRowToDataTable(dtOther);
            }
            else
            {
                //cast
                DataTable dt = (DataTable)Session["OtherExpense"];
                return AddOtherExpenseRowToDataTable(dt);
            }
        }

        private DataTable AddOtherExpenseRowToDataTable(DataTable dtOther)
        {
            //add new row
            DataRow dr = dtOther.NewRow();
            dr["ID"] = Guid.NewGuid();
            dr["Report_Name"] = txtReportName.Text.ToString().Trim();
            dr["Tour_Name"] = txtTourName.Text.ToString().Trim();
            dr["Tour_Type"] = ddlTourType.SelectedItem.Text;
            dr["TotalAmount"] = txtTotalAmount.Text.ToString().Trim().Replace(",", ""); ;
            dr["Monthly_Entitlement"] = ddlMonthlyEntitlement.SelectedItem.Text.ToString().Trim();
            dr["Monthly_Daily_Limit"] = txtMonthlyDailyLimit.Text.ToString().Trim();
            dr["Other_Amount_Spend"] = txtOtherAmountSpend.Text.ToString().Trim().Replace(",", ""); ;
            dr["Vendor"] = txtOtherVendor.Text.ToString().Trim();
            dr["Receipt"] = ddlOtherReceipt.SelectedItem.Text.Trim();
            dr["UploadOtherImage"] = hdnfield4.Value;
            dr["Other_Comment"] = txtOtherComment.Text.ToString().Trim();
            dr["ExpenseType"] = ddlMonthlyEntitlement.SelectedItem.Text.ToString().Trim();
            dtOther.Rows.Add(dr);
            Session["OtherExpense"] = dtOther;
            return dtOther;
        }

        private DataTable CreateTableForOther()
        {
            var dtOther = new DataTable();
            dtOther.Columns.Add("ID");
            dtOther.Columns.Add("Report_Name");
            dtOther.Columns.Add("Tour_Name");
            dtOther.Columns.Add("Tour_Type");
            dtOther.Columns.Add("TotalAmount");
            dtOther.Columns.Add("Monthly_Entitlement");
            dtOther.Columns.Add("Monthly_Daily_Limit");
            dtOther.Columns.Add("Other_Amount_Spend");
            dtOther.Columns.Add("Vendor");
            dtOther.Columns.Add("Receipt");
            dtOther.Columns.Add("ExpenseType");
            dtOther.Columns.Add("UploadOtherImage");
            dtOther.Columns.Add("Other_Comment");
            dtOther.AcceptChanges();
            return dtOther;
        }
        #endregion

        private void ClearOtherControls()
        {
            ddlMonthlyEntitlement.SelectedIndex = -1;
            txtMonthlyDailyLimit.Text = "";
            txtOtherAmountSpend.Text = "";
            txtOtherVendor.Text = "";
            ddlOtherReceipt.SelectedIndex = -1;
            txtOtherComment.Text = "";
        }

        protected void txtAmountSpend_TextChanged(object sender, EventArgs e)
        {
            decimal total;
            if (txtTotalAmount.Text != "")
            {
                total = (Convert.ToDecimal(txtAmountSpend.Text)) + (Convert.ToDecimal(txtTotalAmount.Text));


                txtTotalAmount.Text = total.ToString();
            }

            else
            {
                txtTotalAmount.Text = Convert.ToString(txtAmountSpend.Text);
            }





        }


        protected void txtFoodAmmountSpend_TextChanged(object sender, EventArgs e)
        {
            decimal total1;
            if (txtTotalAmount.Text != "")
            {
                total1 = (Convert.ToDecimal(txtFoodAmmountSpend.Text)) + (Convert.ToDecimal(txtTotalAmount.Text));


                txtTotalAmount.Text = total1.ToString();
            }

            else
            {
                txtTotalAmount.Text = Convert.ToString(txtFoodAmmountSpend.Text);
            }
        }

        protected void txtOtherAmountSpend_TextChanged(object sender, EventArgs e)
        {

            decimal total2;
            if (txtTotalAmount.Text != "")
            {
                total2 = (Convert.ToDecimal(txtOtherAmountSpend.Text)) + (Convert.ToDecimal(txtTotalAmount.Text));


                txtTotalAmount.Text = total2.ToString();
            }

            else
            {
                txtTotalAmount.Text = Convert.ToString(txtOtherAmountSpend.Text);
            }
        }

        protected void txtLodgingAmountSpend_TextChanged(object sender, EventArgs e)
        {

            decimal total3;
            if (txtTotalAmount.Text != "")
            {
                total3 = (Convert.ToDecimal(txtLodgingAmountSpend.Text)) + (Convert.ToDecimal(txtTotalAmount.Text));


                txtTotalAmount.Text = total3.ToString();
            }

            else
            {
                txtTotalAmount.Text = Convert.ToString(txtLodgingAmountSpend.Text);
            }
        }

        protected void btnFoodUpload_Click(object sender, EventArgs e)
        {
            //if (FileUpload2.HasFile)
            //{
            //    try
            //    {
            //        hdnfield2.Value = FileUpload2.FileName;
            //        string filename = Path.GetFileName(hdnfield2.Value);
            //        FileUpload2.SaveAs(Server.MapPath("~/ExpenceImage/") + filename);
            //        StatusLabel2.Text = "Upload status: File uploaded!";
            //        // Response.Write("file Upload Sucessfully");
            //    }
            //    catch (Exception ex)
            //    {
            //        StatusLabel2.Text = "Upload status: The file could not be uploaded. The following error occured: " + ex.Message;
            //    }
            //}
        }

        protected void btnLodgingUpload_Click(object sender, EventArgs e)
        {
            //if (FileUpload3.HasFile)
            //{
            //    try
            //    {
            //        hdnfield3.Value = FileUpload3.FileName;
            //        string filename = Path.GetFileName(hdnfield3.Value);
            //        FileUpload3.SaveAs(Server.MapPath("~/ExpenceImage/") + filename);
            //        StatusLabel3.Text = "Upload status: File uploaded!";
            //        // Response.Write("file Upload Sucessfully");
            //    }
            //    catch (Exception ex)
            //    {
            //        StatusLabel3.Text = "Upload status: The file could not be uploaded. The following error occured: " + ex.Message;
            //    }
            //}
        }



        protected void btnOtherUpload_Click(object sender, EventArgs e)
        {
            //if (FileUpload4.HasFile)
            //{
            //    try
            //    {
            //        hdnfield4.Value = FileUpload4.FileName;
            //        string filename = Path.GetFileName(hdnfield4.Value);
            //        FileUpload4.SaveAs(Server.MapPath("~/ExpenceImage/") + filename);
            //        StatusLabel4.Text = "Upload status: File uploaded!";
            //        // Response.Write("file Upload Sucessfully");
            //    }
            //    catch (Exception ex)
            //    {
            //        StatusLabel4.Text = "Upload status: The file could not be uploaded. The following error occured: " + ex.Message;
            //    }
            //}
        }

        protected void ddlTransportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlTransportType.SelectedIndex > 0)
            {
                int TransportTypeID = Convert.ToInt32(ddlTransportType.SelectedValue);
                try
                {
                    DataSet ds = createExpenceRptDataAccess.FillDDModeOfTransport(TransportTypeID.ToString());
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        ddlModeofTransport.DataValueField = "ModeofTransportID";
                        ddlModeofTransport.DataTextField = "ModeOfTransport";
                        ddlModeofTransport.DataSource = ds.Tables[0];
                        ddlModeofTransport.DataBind();
                        txtTransportDailyLimit.Text = "";
                    }
                    else
                    {
                        ddlModeofTransport.DataSource = null;
                        ddlModeofTransport.DataBind();
                        txtTransportDailyLimit.Text = "";
                    }
                }
                catch (Exception)
                {
                    throw;
                }
            }
            updateTravel.Update();
        }

        protected void btnBACK_Click(object sender, EventArgs e)
        {
            Response.Redirect("ExpenceManagement.aspx");
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillBindCity();
        }

        private void FillBindCity()
        {
            DataSet ds = new DataSet();

            tpdto.state = ddlState.SelectedValue.ToString();
            ds = tpds.AllcityRegion(tpdto);


            if (ds.Tables[1].Rows.Count > 0)
            {

                ddlCityCode.DataSource = ds.Tables[1]; ;
                ddlCityCode.DataTextField = "Name";
                ddlCityCode.DataValueField = "CityCode";
                ddlCityCode.DataBind();


            }
            else
            {
                ddlCityCode.DataSource = null;
                ddlCityCode.DataBind();
            }
        }

        protected void imgHelp_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "ExpenceManagementHelp.aspx"));
        }
    }
}