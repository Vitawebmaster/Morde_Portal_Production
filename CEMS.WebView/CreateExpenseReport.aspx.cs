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
//using System.Globalization.CultureInfo;

public partial class CreateExpenseReport : System.Web.UI.Page
{

    CreateExpenseReportDTO createExpenseReportDTO = new CreateExpenseReportDTO();
    ICreateExpenseReportPresenter createExpenseReportPresenter = (new Resolver()).ResolverCreateExpenseReportPresenter();
    int ExpReportID;
    DataTable dtPart = new DataTable();
    DataTable dtTaxDetails = new DataTable();
    DataTable dtTax = new DataTable();




    protected void Page_Load(object sender, EventArgs e)
    {

        ddlTransportType.Visible = false;
        lblTransportType.Visible = false;
        ddlModeofTransport.Visible = false;
        lblModeofTransport.Visible = false;
        txtTransportDailyLimit.Visible = false;
        lblTransportDailyLimit.Visible = false;
        txtAmountSpend.Visible = false;
        lblAmountSpend.Visible = false;
        txtVendor.Visible = false;
        lblVendor.Visible = false;
        txtComment.Visible = false;
        lblComment.Visible = false;
        ddlReciept.Visible = false;
        lblReceipt.Visible = false;
        ddlLodgingType.Visible = false;
        lblLodgingType.Visible = false;
        ddlCityType.Visible = false;
        lblCityType.Visible = false;
        txtLodgingDailyLimit.Visible = false;
        lblLodgingDailyLimit.Visible = false;
        txtFoodDailyLimit.Visible = false;
        lblFoodDailyLimit.Visible = false;
        ddlMonthlyEntitlement.Visible = false;
        lblMonthlyEntitlement.Visible = false;
        txtMonthlyDailyLimit.Visible = false;
        lblMonthlyDailyLimit.Visible = false;
        lblUploadImage.Visible = false;
        FileUpload1.Visible = false;
        Button1.Visible = false;
        btnAddExpense.Visible = false;

        if (!Page.IsPostBack)
        {
            SetData();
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
            FillModeofTransport();
            FillLodgingType();
            FillLocation(createExpenseReportDTO);
            FillDesignation(createExpenseReportDTO);
            ddlTourType.SelectedIndex = 0;
        }
    }

    private void SetData()
    {
        Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
        lblPagetitle.Text = "Create Expence Report";
    }
    private void FillDesignation(CreateExpenseReportDTO createExpenseReportDTO)
    {
        createExpenseReportDTO.UserID = Session["UID"].ToString();
        DataSet ds = createExpenseReportPresenter.SearchDesignation(createExpenseReportDTO);
        if (Common.IsValidDataSet(ds))
        {
            //createExpenseReportDTO.UserID = txtUserID.Text;
            createExpenseReportDTO.EmployeeName = txtEmployeeName.Text;
            txtDesignation.Text = ds.Tables[0].Rows[0]["Designations"].ToString();
            lblDesignation.Text = ds.Tables[0].Rows[0]["Designations"].ToString();
        }
    }

    private void FillLocation(CreateExpenseReportDTO createExpenseReportDTO)
    {
        DataSet ds = createExpenseReportPresenter.SearchLocation(createExpenseReportDTO);
        if (Common.IsValidDataSet(ds))
        {
            createExpenseReportDTO.UserID = txtUserID.Text;
            createExpenseReportDTO.EmployeeName = txtEmployeeName.Text;
            txtlocation.Text = ds.Tables[0].Rows[0]["Location"].ToString();
            lblLocation.Text = ds.Tables[0].Rows[0]["Location"].ToString();
        }
    }
   
    private void FillLodgingType()
    {
        DataSet ds = createExpenseReportPresenter.FillLodgingType();
        if (Common.IsValidDataSet(ds))
        {

            ddlLodgingType.DataSource = ds;
            ddlLodgingType.DataTextField = "LodgingType";
            ddlLodgingType.DataValueField = "LodgingTypeID";
            ddlLodgingType.DataBind();
        }
        else
        {
            ddlLodgingType.DataSource = null;
            ddlLodgingType.DataBind();

        }
        ddlLodgingType.Items.Insert(0, "Select");
    }

    private void FillModeofTransport()
    {
        DataSet ds = createExpenseReportPresenter.FillModeofTransport();
        if (Common.IsValidDataSet(ds))
        {
            ddlModeofTransport.DataSource = ds;
            ddlModeofTransport.DataTextField = "ModeofTransport";
            ddlModeofTransport.DataValueField = "ModeofTransportID";
            ddlModeofTransport.DataBind();
        }
        else
        {
            ddlModeofTransport.DataSource = null;
            ddlModeofTransport.DataBind();
        }
        ddlModeofTransport.Items.Insert(0, "Select");
    }

   
    private void FillTransportType()
    {
        DataSet ds = createExpenseReportPresenter.FillTransportType();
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

    
    private void FillTourType()
    {
        DataSet ds = createExpenseReportPresenter.FillTourType();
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

    private void FillDataInDropDown()
    {
        try
        {
            DataSet ds = createExpenseReportPresenter.FillDD();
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

    protected void ddlExpnseType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlExpnseType.SelectedItem.Text == "Other")
        {
            //txtMonthlyDailyLimit.Visible = false;
            //lblMonthlyDailyLimit.Visible = false;
        }
        
    }

    protected void btnUpload_Click(object sender, EventArgs e)
    {
       
    }


    private void Clearfields()
    {
        // txtReportName.Text = " ";
        // txtTourName.Text = "";
        txtTransportDailyLimit.Text = "";
        txtLodgingDailyLimit.Text = "";
        txtAmountSpend.Text = "";
        txtVendor.Text = "";
        txtComment.Text = "";
        txtFoodDailyLimit.Text = "";
        txtTotalAmount.Text = "";
        gvTempAddExpenseGrid.DataSource = null;
        gvTempAddExpenseGrid.DataBind();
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
        ddlTourType.Enabled = false;
        txtReportName.Enabled = false;
        txtTourName.Enabled = false;
        insertEDItemsToTemp();
        //if (ddlExpnseType.SelectedItem.Text == "Travel")
        //{
        //    if (Convert.ToInt32(txtAmountSpend.Text) > Convert.ToInt32(txtTransportDailyLimit.Text) || txtAmountSpend.Text == "0")
        //    {
        //        txtAmountSpend.Text = "0";
        //        //MessageBox.Show("please enter the amount spend less than equal to transport Daily Limit");

        //        insertEDItemsToTemp();
        //    }
        //}
        //if (ddlExpnseType.SelectedItem.Text == "Food")
        //{
        //    if (Convert.ToInt32(txtAmountSpend.Text) > Convert.ToInt32(txtFoodDailyLimit.Text) || txtAmountSpend.Text == "0")
        //    {
        //        txtAmountSpend.Text = " ";
        //       // MessageBox.Show("please enter the amount spend less than equal to Food Daily Limit");
        //    }
        //    else
        //    {
        //        insertEDItemsToTemp();
        //    }
        //}


        //if (ddlExpnseType.SelectedItem.Text == "other")
        //{
        //    if (Convert.ToInt32(txtAmountSpend.Text) > Convert.ToInt32(txtMonthlyDailyLimit.Text) || txtAmountSpend.Text == "0")
        //    {
        //        txtAmountSpend.Text = " ";
        //       // MessageBox.Show("please enter the amount spend less than equal to Monthly Daily Limit");
        //    }
        //    else
        //    {
        //        insertEDItemsToTemp();
        //    }
        //}
        //if (ddlExpnseType.SelectedItem.Text == "Lodging")
        //{
        //    if (Convert.ToInt32(txtAmountSpend.Text) > Convert.ToInt32(txtLodgingDailyLimit.Text) || txtAmountSpend.Text == "0")
        //    {
        //        txtAmountSpend.Text = " ";
        //       // MessageBox.Show("please enter the amount spend less than equal to Lodging Daily Limit");
        //    }
        //    else
        //    {
        //        insertEDItemsToTemp();
        //    }

        //UpdatePanel1.Update();
        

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
        ViewState["Expense_Type"] = ddlExpnseType.SelectedItem.Text + "|";
        ViewState["Transport_Type"] = ddlTransportType.SelectedItem.Text + "|";
        ViewState["Mode_Of_Transport"] = ddlTransportType.SelectedItem.Text + "|";
        ViewState["Transport_DailyLimit"] = txtTransportDailyLimit.Text + "|";
        ViewState["Lodging_Type"] = ddlLodgingType.SelectedItem.Text + "|";
        ViewState["CityType"] = ddlCityType.SelectedItem.Text + "|";
        ViewState["Lodging_DailyLimit"] = txtLodgingDailyLimit.Text + "|";
        ViewState["FoodLimit"] = txtFoodDailyLimit.Text + "|";
        ViewState["Amount_Spend"] = txtAmountSpend.Text + "|";
        ViewState["Vendor_Name"] = txtVendor.Text + "|";

        // ViewState["Reciept"] = txtReceiptCopy.Text + "|";
        ViewState["Attach_Reciept"] = ddlReciept.SelectedItem.Text + "|";
        ViewState["Comment"] = txtComment.Text + "|";
        ViewState["MonthlyEntitlement"] = ddlMonthlyEntitlement.SelectedItem.Text + "|";
        ViewState["MonthlyDailyLimit"] = txtMonthlyDailyLimit.Text + "|";


        ViewState["TotalAmount"] = txtTotalAmount.Text + "|";


        ViewState["UploadImage"] = hdnfield1.Value + "|";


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
        string[] sj = ViewState["Expense_Type"].ToString().Split('|');
        string[] sk = ViewState["Transport_Type"].ToString().Split('|');
        string[] sl = ViewState["Mode_Of_Transport"].ToString().Split('|');
        string[] sm = ViewState["Transport_DailyLimit"].ToString().Split('|');
        string[] sn = ViewState["Lodging_Type"].ToString().Split('|');
        string[] so = ViewState["CityType"].ToString().Split('|');
        string[] sp = ViewState["Lodging_DailyLimit"].ToString().Split('|');
        string[] sq = ViewState["FoodLimit"].ToString().Split('|');
        string[] sr = ViewState["Amount_Spend"].ToString().Split('|');
        string[] ss = ViewState["Vendor_Name"].ToString().Split('|');
        // string[] st = ViewState["Reciept"].ToString().Split('|');
        string[] st = ViewState["Attach_Reciept"].ToString().Split('|');
        string[] su = ViewState["Comment"].ToString().Split('|');
        string[] sv = ViewState["MonthlyEntitlement"].ToString().Split('|');
        string[] sw = ViewState["MonthlyDailyLimit"].ToString().Split('|');


        string[] sx = ViewState["TotalAmount"].ToString().Split('|');

        string[] sy = ViewState["UploadImage"].ToString().Split('|');

        int recordnum = sa.Length;
        int count = 0;
        dtPart = (DataTable)Session["SelectedRecords2"];
        if (dtPart != null)
        {
            count = dtPart.Rows.Count;
        }
        else
        {
            createTableForPart();
        }

        //Session["PPR"] = dtPPR;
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
            dr["Expense_Type"] = sj[j].ToString();
            dr["Transport_Type"] = sk[j].ToString();
            dr["Mode_Of_Transport"] = sl[j].ToString();
            dr["Transport_DailyLimit"] = sm[j].ToString();
            dr["Lodging_Type"] = sn[j].ToString();
            dr["CityType"] = so[j].ToString();
            dr["Lodging_DailyLimit"] = sp[j].ToString();
            dr["FoodLimit"] = sq[j].ToString();
            dr["Amount_Spend"] = sr[j].ToString();
            dr["Vendor_Name"] = ss[j].ToString();
            // dr["Reciept"] = st[j].ToString();
            dr["Attach_Reciept"] = st[j].ToString();
            dr["Comment"] = su[j].ToString();
            dr["MonthlyEntitlement"] = sv[j].ToString();
            dr["MonthlyDailyLimit"] = sw[j].ToString();



            dr["TotalAmount"] = sx[j].ToString();
            dr["UploadImage"] = sy[j].ToString();

            dtPart.Rows.Add(dr);
        }
        Session["SelectedRecords2"] = dtPart;
        gvTempAddExpenseGrid.DataSource = dtPart;
        gvTempAddExpenseGrid.DataBind();
        if (gvTempAddExpenseGrid.Rows.Count <= 0)
        {
            dtPart = null;
            Session["SelectedRecords2"] = null;
            gvTempAddExpenseGrid.DataSource = null;
            gvTempAddExpenseGrid.DataBind();

        }
    }

    public void clearPartsData()
    {
        //txtUserID.Text = "";
        //txtReportDate.Text = "";
        ddlExpnseType.SelectedIndex = 0;
        // ddlExpenseDetails.Items.Clear();
        //txtTravelDestinationName.Text = "";
        ddlReciept.SelectedIndex = -1;
        txtVendor.Text = "";
        txtFoodDailyLimit.Text = "";
        // ddlPaidFrom.SelectedIndex = 0;
        ddlStatus.SelectedIndex = -1;
        //txtAmount.Text = "";
        // txtDiscription.Text = "";
        // txtExpenseDate.Text = "";
        //Report_Name
        txtAmountSpend.Text = "";
        txtComment.Text = "";
        ddlMonthlyEntitlement.SelectedIndex = -1;
        ddlModeofTransport.SelectedIndex = -1;
        ddlTransportType.SelectedIndex = -1;
        ddlLodgingType.SelectedIndex = -1;
        ddlCityType.SelectedIndex = -1;
        txtMonthlyDailyLimit.Text = "";

        //txtReportName.Text = "";
        // txtTourName.Text = "";
        // txtTotalAmount.Text = "";

        ViewState["Report_Name"] = null;
        ViewState["UserId"] = null;
        ViewState["Emp_Name"] = null;
        ViewState["Report_Date"] = null;
        ViewState["Location"] = null;
        ViewState["Designation"] = null;
        ViewState["Status"] = null;
        ViewState["Tour_Name"] = null;
        ViewState["Tour_Type"] = null;
        ViewState["Expence_Type"] = null;
        ViewState["Transport_Type"] = null;
        ViewState["Mode_Of_Transport"] = null;
        ViewState["Transport_DailyLimit"] = null;
        ViewState["Lodging_Type"] = null;
        ViewState["CityType"] = null;
        ViewState["Lodging_DailyLimit"] = null;
        ViewState["FoodLimit"] = null;
        ViewState["Amount_Spend"] = null;
        ViewState["Vendor_Name"] = null;
        //  ViewState["Reciept"] = null;
        ViewState["Attach_Reciept"] = null;
        ViewState["Comment"] = null;
        ViewState["MonthlyEntitlement"] = null;
        ViewState["MonthlyDailyLimit"] = null;
        ViewState["TotalAmount"] = null;

        ViewState["UploadImage"] = null;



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
        dtPart.Columns.Add("Expense_Type");
        dtPart.Columns.Add("Transport_Type");
        dtPart.Columns.Add("Mode_Of_Transport");
        dtPart.Columns.Add("Transport_DailyLimit");
        dtPart.Columns.Add("Lodging_Type");
        dtPart.Columns.Add("CityType");
        dtPart.Columns.Add("Lodging_DailyLimit");
        dtPart.Columns.Add("FoodLimit");
        dtPart.Columns.Add("Amount_Spend");
        dtPart.Columns.Add("Vendor_Name");
        // dtPart.Columns.Add("Reciept");
        dtPart.Columns.Add("Attach_Reciept");
        dtPart.Columns.Add("Comment");
        dtPart.Columns.Add("MonthlyEntitlement");
        dtPart.Columns.Add("MonthlyDailyLimit");


        dtPart.Columns.Add("TotalAmount");

        dtPart.Columns.Add("UploadImage");



        dtPart.AcceptChanges();
        //Clearfields();
        return dtPart;
        //StartUpLoad();




    }
    protected void gvTempAddExpenseGrid_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridView grid = sender as GridView;

        switch (e.CommandName)
        {
            case "Deleterow":
                string[] commandArgs = e.CommandArgument.ToString().Split(new char[] { ',' });
                string pprId = commandArgs[0];
                //string productId = commandArgs[1];
                //string modelId = commandArgs[2];
                DataTable dt1 = (DataTable)Session["SelectedRecords2"];
                List<DataRow> rows_to_remove = new List<DataRow>();
                foreach (DataRow row in dt1.Rows)
                {
                    if (row["ID"].ToString() == pprId)
                    {
                        rows_to_remove.Add(row);
                    }
                }

                foreach (DataRow row in rows_to_remove)
                {
                    dt1.Rows.Remove(row);
                    dt1.AcceptChanges();
                }
                // deleteItems(SONo, ItemId);
                Session["SelectedRecords2"] = dt1;
                gvTempAddExpenseGrid.DataSource = dt1;
                gvTempAddExpenseGrid.DataBind();

                break;
        }
    }

    protected void ddlTourType_SelectedIndexChanged1(object sender, EventArgs e)
    {

        if (ddlTourType.SelectedItem.Value == "1")
        {
            ddlExpnseType.Enabled = true;
            ddlExpnseType.Items.Clear();
            ddlExpnseType.Items.Add(new ListItem("Select"));
            ddlExpnseType.Items.Add(new ListItem("Travel"));
            ddlExpnseType.Items.Add("Food");
            ddlExpnseType.Items.Add("other");
            ddlExpnseType.SelectedItem.Text = "Select";
        }
        if (ddlTourType.SelectedItem.Value == "2")
        {
            ddlExpnseType.Enabled = true;
            ddlExpnseType.Items.Clear();
            ddlExpnseType.Items.Add(new ListItem("Select"));
            ddlExpnseType.Items.Add(new ListItem("Travel"));
            ddlExpnseType.Items.Add("Food");
            ddlExpnseType.Items.Add("other");
            ddlExpnseType.Items.Add("Lodging");
            ddlExpnseType.SelectedItem.Text = "Select";
        }
       
       // UpdatePanel2.Update();
        
    }


    protected void ddlTransportType_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblTransportType.Visible = true;
        ddlTransportType.Visible = true;
        ddlModeofTransport.Visible = true;
        lblModeofTransport.Visible = true;
        txtTransportDailyLimit.Visible = true;
        lblTransportDailyLimit.Visible = true;
        txtAmountSpend.Visible = true;
        lblAmountSpend.Visible = true;
        txtVendor.Visible = true;
        lblVendor.Visible = true;
        ddlReciept.Visible = true;
        lblReceipt.Visible = true;
        txtComment.Visible = true;
        lblComment.Visible = true;
        lblUploadImage.Visible = true;
        FileUpload1.Visible = true;
        Button1.Visible = true;
        btnAddExpense.Visible = true;

       
    }

    protected void ddlExpnseType_SelectedIndexChanged1(object sender, EventArgs e)
    {
        ddlTransportType.Visible = true;
        lblTransportType.Visible = true;
        txtAmountSpend.Visible = true;
        lblAmountSpend.Visible = true;
        txtVendor.Visible = true;
        lblVendor.Visible = true;
        ddlReciept.Visible = true;
        lblReceipt.Visible = true;
        txtComment.Visible = true;
        lblComment.Visible = true;
        lblUploadImage.Visible = true;
        FileUpload1.Visible = true;
        Button1.Visible = true;
        btnAddExpense.Visible = true;
        ddlLodgingType.Visible = true; ;
        lblLodgingType.Visible = true;
        ddlCityType.Visible = true;
        lblCityType.Visible = true;
        txtLodgingDailyLimit.Visible = true;
        lblLodgingDailyLimit.Visible = true;

        if (ddlExpnseType.SelectedItem.Text == "Travel")
        {
            ddlTransportType.Visible = true;
            ddlModeofTransport.Visible = true;
            lblTransportType.Visible = true;
            lblModeofTransport.Visible = true;
            txtTransportDailyLimit.Visible = true;
            lblTransportDailyLimit.Visible = true;
            lblLodgingType.Visible = false;
            ddlLodgingType.Visible = false;
            lblCityType.Visible = false;
            ddlCityType.Visible = false;
            lblLodgingDailyLimit.Visible = false;
            txtLodgingDailyLimit.Visible = false;
            lblFoodDailyLimit.Visible = false;
            txtFoodDailyLimit.Visible = false;
            lblMonthlyDailyLimit.Visible = false;
            txtMonthlyDailyLimit.Visible = false;
            ddlMonthlyEntitlement.Visible = false;
            lblMonthlyEntitlement.Visible = false;
            return;
        }
       

        if (ddlExpnseType.SelectedItem.Text == "Lodging")
        {
            ddlLodgingType.Enabled = true;
            ddlLodgingType.Visible = true;
            lblLodgingType.Visible = true;
            ddlCityType.Visible = true;
            lblCityType.Visible = true;
            txtLodgingDailyLimit.Visible = true;
            lblLodgingDailyLimit.Visible = true;
            lblTransportType.Visible = false;
            lblModeofTransport.Visible = false;
            lblTransportDailyLimit.Visible = false;
            txtTransportDailyLimit.Visible = false;
            lblMonthlyEntitlement.Visible = false;
            lblMonthlyDailyLimit.Visible = false;
            txtMonthlyDailyLimit.Visible = false;
            lblFoodDailyLimit.Visible = false;
            txtFoodDailyLimit.Visible = false;
            ddlCityType.Enabled = true;
            ddlTransportType.Visible = false;
            ddlModeofTransport.Visible = false;
            ddlMonthlyEntitlement.Visible = false;
        }
       

        if (ddlExpnseType.SelectedItem.Text == "Food")
        {
            txtFoodDailyLimit.Enabled = false;
            txtFoodDailyLimit.Visible = true;
            lblFoodDailyLimit.Visible = true;
            ddlTransportType.Visible = false;
            lblMonthlyDailyLimit.Visible = false;
            txtMonthlyDailyLimit.Visible = false;
            ddlModeofTransport.Visible = false;
            lblModeofTransport.Visible = false;
            lblTransportType.Visible = false;
            ddlLodgingType.Visible = false;
            lblLodgingType.Visible = false;
            ddlCityType.Visible = false;
            lblCityType.Visible = false;
            ddlMonthlyEntitlement.Visible = false;
            lblMonthlyEntitlement.Visible = false;
            txtMonthlyDailyLimit.Visible = false;
            lblLodgingDailyLimit.Visible = false;
            txtLodgingDailyLimit.Visible = false;
            lblMonthlyDailyLimit.Visible = false;
            lblTransportDailyLimit.Visible = false;
            txtTransportDailyLimit.Visible = false;

        }
       

        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Designation", ddlExpnseType.SelectedItem.Text);
            param[1] = new SqlParameter("@Operation", "FoodLimits");
            ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);

            txtFoodDailyLimit.Text = ds.Tables[0].Rows[0]["Limits"].ToString();

        }
        catch (Exception ex)
        {

        }

        if (ddlExpnseType.SelectedItem.Text == "other")
        {
            ddlMonthlyEntitlement.Visible = true;
            txtMonthlyDailyLimit.Visible = true;
            lblMonthlyEntitlement.Visible = true;
            lblMonthlyDailyLimit.Visible = true;
            ddlTransportType.Visible = false;
            lblTransportType.Visible = false;
            ddlCityType.Visible = false;
            ddlModeofTransport.Visible = false;
            lblModeofTransport.Visible = false;
            txtTransportDailyLimit.Visible = false;
            lblTransportDailyLimit.Visible = false;
            ddlLodgingType.Visible = false;
            lblLodgingType.Visible = false;
            lblCityType.Visible = false;
            txtLodgingDailyLimit.Visible = false;
            lblLodgingDailyLimit.Visible = false;
            txtFoodDailyLimit.Visible = false;
            lblFoodDailyLimit.Visible = false;
        }
        //else
        //{                                                                          
        //    txtMonthlyDailyLimit.Enabled = false;
        //}
     
        UpdatePanel1.Update();
     
    }
   


    protected void ddlLodgingType_SelectedIndexChanged(object sender, EventArgs e)
    {

        ddlLodgingType.Visible = true;
        ddlCityType.Visible = true;
        txtLodgingDailyLimit.Visible = true;
        lblLodgingDailyLimit.Visible = true;
        lblCityType.Visible = true;
        lblLodgingType.Visible = true;

        txtAmountSpend.Visible = true;
        lblAmountSpend.Visible = true;

        txtVendor.Visible = true;
        lblVendor.Visible = true;


        ddlReciept.Visible = true;
        lblReceipt.Visible = true;

        txtComment.Visible = true;
        lblComment.Visible = true;

        lblUploadImage.Visible = true;
        FileUpload1.Visible = true;

        Button1.Visible = true;
        btnAddExpense.Visible = true;
    }

    


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int resultPPR = 0, count = 0;
      
        try
        {
            if (gvTempAddExpenseGrid.Rows.Count > 0 && Session["SelectedRecords2"] != null)
            {
                createExpenseReportDTO.ExpRptID = Convert.ToString(ExpReportID);
                createExpenseReportDTO.Report_Name = txtReportName.Text;
                createExpenseReportDTO.Emp_Name = txtEmployeeName.Text;
                createExpenseReportDTO.Report_Date = txtReportDate.Text;
                createExpenseReportDTO.Location = txtlocation.Text;
                createExpenseReportDTO.Designation = txtDesignation.Text;
                createExpenseReportDTO.Status = ddlStatus.Text;
                createExpenseReportDTO.Tour_Name = txtTourName.Text;
                createExpenseReportDTO.Tour_Type = ddlTourType.Text;
                createExpenseReportDTO.Expense_Type = ddlExpnseType.Text;
                createExpenseReportDTO.Transport_Type = ddlTransportType.Text;
                createExpenseReportDTO.Mode_Of_Transport = ddlModeofTransport.Text;
                createExpenseReportDTO.Transport_DailyLimit = txtTransportDailyLimit.Text;
                createExpenseReportDTO.Lodging_Type = ddlLodgingType.Text;
                createExpenseReportDTO.CityType = ddlCityType.Text;
                createExpenseReportDTO.Lodging_DailyLimit = txtLodgingDailyLimit.Text;
                createExpenseReportDTO.Amount_Spend = txtAmountSpend.Text;
                createExpenseReportDTO.Vendor_Name = txtVendor.Text;
                // createExpenseReportDTO.Reciept = txtReceiptCopy.Text;
                createExpenseReportDTO.Attach_Reciept = ddlReciept.Text;
                createExpenseReportDTO.Expense_Comment = txtComment.Text;
                createExpenseReportDTO.FoodLimit = txtFoodDailyLimit.Text;
                createExpenseReportDTO.UserID = txtUserID.Text;
                createExpenseReportDTO.MonthlyEntitlement = ddlMonthlyEntitlement.Text;
                createExpenseReportDTO.MonthlyDaliyLimit = txtMonthlyDailyLimit.Text;
                createExpenseReportDTO.TotalAmount = txtTotalAmount.Text;


                createExpenseReportDTO.UploadImage = hdnfield1.Value;



                
                DataSet ds = createExpenseReportPresenter.InsertExpense(createExpenseReportDTO);
                

                if (ds != null)
                {
                    ExpReportID = Convert.ToInt32(ds.Tables[0].Rows[0]["Exp_Report_ID"].ToString());
                    //Clearfields();
                    //ShowSuccessToast("Expense has been created successfully and your Expense Id is = " + ExpReportID.ToString() + "");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Expense has been created successfully and your Expense Id is = " + ExpReportID.ToString() + "')", true);

                }
                else
                {
                    //ClientScript.RegisterClientScriptBlock(this.Page.GetType(), "updatealert", @"&lt;script language='javascript'>setTimeout(""alert('Oops some error occured')"",500); </script>");
                    //ShowSuccessToast("Ooops!!! Some Issue Occured!!!!");
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Ooops!!! Some Issue Occured!!!!')", true);
                }
            }


            if (gvTempAddExpenseGrid.Rows.Count > 0 && Session["SelectedRecords2"] != null)
            {
                DataTable dtparts1 = (DataTable)Session["SelectedRecords2"];
                for (int i = 0; i < dtparts1.Rows.Count; i++)
                {
                    string EXPRPTID = dtparts1.Rows[i]["ID"].ToString();
                    SqlParameter[] parameterParts = new SqlParameter[26];

                    parameterParts[0] = new SqlParameter("@Report_Name", dtparts1.Rows[i]["Report_Name"].ToString());
                    parameterParts[1] = new SqlParameter("@Emp_Name", dtparts1.Rows[i]["Emp_Name"].ToString());
                    parameterParts[2] = new SqlParameter("@Report_Date", dtparts1.Rows[i]["Report_Date"].ToString());
                    parameterParts[3] = new SqlParameter("@Location", dtparts1.Rows[i]["Location"].ToString());
                    parameterParts[4] = new SqlParameter("@Designation", dtparts1.Rows[i]["Designation"].ToString());
                    parameterParts[5] = new SqlParameter("@Status", dtparts1.Rows[i]["Status"].ToString());
                    parameterParts[6] = new SqlParameter("@Tour_Name", dtparts1.Rows[i]["Tour_Name"].ToString());
                    parameterParts[7] = new SqlParameter("@Tour_Type", dtparts1.Rows[i]["Tour_Type"].ToString());
                    parameterParts[8] = new SqlParameter("@Expense_Type", dtparts1.Rows[i]["Expense_Type"].ToString());
                    parameterParts[9] = new SqlParameter("@Transport_Type", dtparts1.Rows[i]["Transport_Type"].ToString());
                    parameterParts[10] = new SqlParameter("@Mode_Of_Transport", dtparts1.Rows[i]["Mode_Of_Transport"].ToString());
                    parameterParts[11] = new SqlParameter("@Transport_DailyLimit", dtparts1.Rows[i]["Transport_DailyLimit"].ToString());
                    parameterParts[12] = new SqlParameter("@Lodging_Type", dtparts1.Rows[i]["Lodging_Type"].ToString());
                    parameterParts[13] = new SqlParameter("@Lodging_DailyLimit", dtparts1.Rows[i]["Lodging_DailyLimit"].ToString());
                    parameterParts[14] = new SqlParameter("@Amount_Spend", dtparts1.Rows[i]["Amount_Spend"].ToString());
                    parameterParts[15] = new SqlParameter("@Vendor_Name", dtparts1.Rows[i]["Vendor_Name"].ToString());
                    //  parameterParts[16] = new SqlParameter("@Reciept", dtparts1.Rows[i]["Reciept"].ToString());
                    parameterParts[16] = new SqlParameter("@Attach_Reciept", dtparts1.Rows[i]["Attach_Reciept"].ToString());
                    parameterParts[17] = new SqlParameter("@Comment", dtparts1.Rows[i]["Comment"].ToString());
                    parameterParts[18] = new SqlParameter("@FoodLimit", dtparts1.Rows[i]["FoodLimit"].ToString());
                    parameterParts[19] = new SqlParameter("@CityType", dtparts1.Rows[i]["CityType"].ToString());
                    parameterParts[20] = new SqlParameter("@UserID", dtparts1.Rows[i]["UserId"].ToString());
                    parameterParts[21] = new SqlParameter("@ExpReportIDERD", ExpReportID);
                    parameterParts[22] = new SqlParameter("@MonthlyEntitlement", dtparts1.Rows[i]["MonthlyEntitlement"].ToString());
                    //parameterParts[24] = new SqlParameter("@MonthlyDaliyLimit", dtparts1.Rows[i]["MonthlyDaliyLimit"].ToString());
                    parameterParts[23] = new SqlParameter("@MonthlyDaliyLimit", dtparts1.Rows[i]["MonthlyDailyLimit"].ToString());
                    parameterParts[24] = new SqlParameter("@Operation", "InsertExpenseReportDetails");
                   
                    parameterParts[25] = new SqlParameter("@UploadImage", dtparts1.Rows[i]["UploadImage"].ToString());
                   
                    resultPPR = DBConnection.ExecuteNonQuery("proc_CEMSRevamp_DML_ExpenseManagement_Web", parameterParts);

                    if (resultPPR > 0)
                    {
                        count++;
                    }
                }
                if (count > 0)
                {
                    Session["SelectedRecords2"] = null;
                    //ShowSuccessToast("Expense has been created successfully and your Expense Id is = " + ExpReportID.ToString() + "");
                    
                    gvTempAddExpenseGrid.DataSource = null;
                    gvTempAddExpenseGrid.DataBind();
                   // upRM.Update();
                    Clearfields();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Expense has been created successfully and your Expense Id is = " + ExpReportID.ToString() + "')", true);
                    // gvTempAddExpenseGrid.DataSource = null;
                 
                    //UpdatePanel1.Update();
                  
                    count = 0;


                }
               
            }

        }
        catch (Exception)
        {
            throw;

        }
    }

    protected void ddlModeofTransport_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblTransportType.Visible = true;
        ddlTransportType.Visible = true;
        ddlModeofTransport.Visible = true;
        lblModeofTransport.Visible = true;

        txtTransportDailyLimit.Visible = true;
        lblTransportDailyLimit.Visible = true;


        txtAmountSpend.Visible = true;
        lblAmountSpend.Visible = true;

        txtVendor.Visible = true;
        lblVendor.Visible = true;


        ddlReciept.Visible = true;
        lblReceipt.Visible = true;

        txtComment.Visible = true;
        lblComment.Visible = true;

        lblUploadImage.Visible = true;
        FileUpload1.Visible = true;

        Button1.Visible = true;

        btnAddExpense.Visible = true;

      
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@ModeofTransport", ddlModeofTransport.SelectedItem.Text);
            param[1] = new SqlParameter("@Operation", "Limits");
            ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);

            txtTransportDailyLimit.Text = ds.Tables[0].Rows[0]["DailyLimit"].ToString();

        }
        catch (Exception ex)
        {

        }
        //  }

    }

    protected void ddlCityType_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlLodgingType.Visible = true;
        ddlCityType.Visible = true;
        txtLodgingDailyLimit.Visible = true;
        lblLodgingDailyLimit.Visible = true;
        lblCityType.Visible = true;
        lblLodgingType.Visible = true;


        txtAmountSpend.Visible = true;
        lblAmountSpend.Visible = true;

        txtVendor.Visible = true;
        lblVendor.Visible = true;


        ddlReciept.Visible = true;
        lblReceipt.Visible = true;

        txtComment.Visible = true;
        lblComment.Visible = true;

        lblUploadImage.Visible = true;
        FileUpload1.Visible = true;

        Button1.Visible = true;
        btnAddExpense.Visible = true;


        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@CityType", ddlCityType.SelectedItem.Text);
            param[1] = new SqlParameter("@Operation", "LodgingLimit1");
            ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);

            txtLodgingDailyLimit.Text = ds.Tables[0].Rows[0]["Limits"].ToString();

        }
        catch (Exception ex)
        {

        }
    }

    protected void ddlMonthlyEntitlement_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlMonthlyEntitlement.Visible = true;
        lblMonthlyEntitlement.Visible = true;
        txtMonthlyDailyLimit.Visible = true;
        lblMonthlyDailyLimit.Visible = true;

        txtAmountSpend.Visible = true;
        lblAmountSpend.Visible = true;

        txtVendor.Visible = true;
        lblVendor.Visible = true;


        ddlReciept.Visible = true;
        lblReceipt.Visible = true;

        txtComment.Visible = true;
        lblComment.Visible = true;

        lblUploadImage.Visible = true;
        FileUpload1.Visible = true;

        Button1.Visible = true;

        ddlTransportType.Visible = false;
        lblTransportType.Visible = false;

        ddlModeofTransport.Visible = false;
        lblModeofTransport.Visible = false;

        txtTransportDailyLimit.Visible = false;
        lblTransportDailyLimit.Visible = false;
        try
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@MonthlyEntitlementDes", ddlMonthlyEntitlement.SelectedItem.Text);
            param[1] = new SqlParameter("@Operation", "Monthly");
            ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);
            txtMonthlyDailyLimit.Text = ds.Tables[0].Rows[0]["Limits"].ToString();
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

    protected void txtAmountSpend_TextChanged(object sender, EventArgs e)
    {
        if (ddlExpnseType.SelectedItem.Text == "Travel")
        {
            lblTransportType.Visible = true;
            ddlTransportType.Visible = true;
            ddlModeofTransport.Visible = true;
            lblModeofTransport.Visible = true;

            txtTransportDailyLimit.Visible = true;
            lblTransportDailyLimit.Visible = true;
            txtAmountSpend.Visible = true;
            lblAmountSpend.Visible = true;

            txtVendor.Visible = true;
            lblVendor.Visible = true;


            ddlReciept.Visible = true;
            lblReceipt.Visible = true;

            txtComment.Visible = true;
            lblComment.Visible = true;
            lblUploadImage.Visible = true;
            FileUpload1.Visible = true;

            Button1.Visible = true;
            btnAddExpense.Visible = true;
        }
        if (ddlExpnseType.SelectedItem.Text == "Food")
        {
            txtFoodDailyLimit.Visible = true;
            lblFoodDailyLimit.Visible = true;

            txtAmountSpend.Visible = true;
            lblAmountSpend.Visible = true;

            txtVendor.Visible = true;
            lblVendor.Visible = true;


            ddlReciept.Visible = true;
            lblReceipt.Visible = true;

            txtComment.Visible = true;
            lblComment.Visible = true;

            lblUploadImage.Visible = true;
            FileUpload1.Visible = true;

            Button1.Visible = true;
            btnAddExpense.Visible = true;

            ddlTransportType.Visible = false;
            lblTransportType.Visible = false;

            ddlModeofTransport.Visible = false;
            lblModeofTransport.Visible = false;

            txtTransportDailyLimit.Visible = false;
            lblTransportDailyLimit.Visible = false;

        }


        if (ddlExpnseType.SelectedItem.Text == "other")
        {
            ddlMonthlyEntitlement.Visible = true;
            lblMonthlyEntitlement.Visible = true;
            txtMonthlyDailyLimit.Visible = true;
            lblMonthlyDailyLimit.Visible = true;

            txtAmountSpend.Visible = true;
            lblAmountSpend.Visible = true;

            txtVendor.Visible = true;
            lblVendor.Visible = true;


            ddlReciept.Visible = true;
            lblReceipt.Visible = true;

            txtComment.Visible = true;
            lblComment.Visible = true;

            lblUploadImage.Visible = true;
            FileUpload1.Visible = true;

            Button1.Visible = true;
            btnAddExpense.Visible = true;



        }

        if (ddlExpnseType.SelectedItem.Text == "Lodging")
        {
            ddlLodgingType.Visible = true;
            ddlCityType.Visible = true;
            txtLodgingDailyLimit.Visible = true;
            lblLodgingDailyLimit.Visible = true;
            lblCityType.Visible = true;
            lblLodgingType.Visible = true;
            txtAmountSpend.Visible = true;
            lblAmountSpend.Visible = true;

            txtVendor.Visible = true;
            lblVendor.Visible = true;


            ddlReciept.Visible = true;
            lblReceipt.Visible = true;

            txtComment.Visible = true;
            lblComment.Visible = true;

            lblUploadImage.Visible = true;
            FileUpload1.Visible = true;

            Button1.Visible = true;
            btnAddExpense.Visible = true;

        }


        if (ddlExpnseType.SelectedItem.Text == "Travel")
        {
            //if (Convert.ToInt32(txtAmountSpend.Text) > Convert.ToInt32(txtTransportDailyLimit.Text))
            //{
            //    txtAmountSpend.Text = "0";
            //    //MessageBox.Show("please enter the amount spend less than equal to transport Daily Limit");
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('please enter the amount spend less than equal to transport Daily Limit!!!!')", true);
            //    txtAmountSpend.Focus();
            //}

            //else
            //{
               CalculateTotalAmmount();
            //}
        }
        if (ddlExpnseType.SelectedItem.Text == "Food")
        {
            //if (Convert.ToInt32(txtAmountSpend.Text) > Convert.ToInt32(txtFoodDailyLimit.Text))
            //{
            //    txtAmountSpend.Text = "0";
            //    //MessageBox.Show("please enter the amount spend less than equal to Food Daily Limit");
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('please enter the amount spend less than equal to Food Daily Limit!!!')", true);
            //    txtAmountSpend.Focus();
            //}
            //else
            //{
                CalculateTotalAmmount();
            //}
        }


        if (ddlExpnseType.SelectedItem.Text == "other")
        {
            //if (Convert.ToInt32(txtAmountSpend.Text) > Convert.ToInt32(txtMonthlyDailyLimit.Text))
            //{
            //    txtAmountSpend.Text = "0";
            //    //MessageBox.Show("please enter the amount spend less than equal to Monthly Daily Limit");
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('please enter the amount spend less than equal to Monthly Daily Limit!!!')", true);
            //    txtAmountSpend.Focus();
            //}
            //else
            //{
                CalculateTotalAmmount();
            //}
        }
        if (ddlExpnseType.SelectedItem.Text == "Lodging")
        {
            //if (Convert.ToInt32(txtAmountSpend.Text) > Convert.ToInt32(txtLodgingDailyLimit.Text))
            //{
            //    txtAmountSpend.Text = "0";

            //    //MessageBox.Show("please enter the amount spend less than equal to Lodging Daily Limit");
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('please enter the amount spend less than equal to Lodging Daily Limit!!!')", true);
            //    txtAmountSpend.Focus();
            //}

            //else
            //{
                CalculateTotalAmmount();
            //}
          
            UpdatePanel1.Update();
           

        }

    }

    private void CalculateTotalAmmount()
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

    protected void Button1_Click1(object sender, EventArgs e)
    {
        if (FileUpload1.HasFile)
        {
            try
            {
                hdnfield1.Value = FileUpload1.FileName;
                string filename = Path.GetFileName(hdnfield1.Value);
                FileUpload1.SaveAs(Server.MapPath("~/ExpenceImage/") + filename);

               // Response.Write("file Upload Sucessfully");
            }
            catch (Exception ex)
            {

            }
        }
        if (ddlExpnseType.SelectedItem.Text == "Travel")
        {
            lblTransportType.Visible = true;
            ddlTransportType.Visible = true;
            ddlModeofTransport.Visible = true;
            lblModeofTransport.Visible = true;

            txtTransportDailyLimit.Visible = true;
            lblTransportDailyLimit.Visible = true;
            txtAmountSpend.Visible = true;
            lblAmountSpend.Visible = true;

            txtVendor.Visible = true;
            lblVendor.Visible = true;


            ddlReciept.Visible = true;
            lblReceipt.Visible = true;

            txtComment.Visible = true;
            lblComment.Visible = true;
            lblUploadImage.Visible = true;
            FileUpload1.Visible = true;

            Button1.Visible = true;
            btnAddExpense.Visible = true;
        }

        if (ddlExpnseType.SelectedItem.Text == "Food")
        {
            lblTransportType.Visible = false;
            ddlTransportType.Visible = false;
            ddlModeofTransport.Visible = false;
            lblModeofTransport.Visible = false;

            txtTransportDailyLimit.Visible = false;
            lblTransportDailyLimit.Visible = false;

            txtFoodDailyLimit.Visible = true;
            lblFoodDailyLimit.Visible = true;

            lblUploadImage.Visible = true;
            FileUpload1.Visible = true;

            ddlReciept.Visible = true;
            lblReceipt.Visible = true;

            txtAmountSpend.Visible = true;
            lblAmountSpend.Visible = true;

            txtVendor.Visible = true;
            lblVendor.Visible = true;

            txtComment.Visible = true;
            lblComment.Visible = true;
            Button1.Visible = true;
            btnAddExpense.Visible = true;
        }

        if (ddlExpnseType.SelectedItem.Text == "other")
        {
            lblTransportType.Visible = false;
            ddlTransportType.Visible = false;
            ddlModeofTransport.Visible = false;
            lblModeofTransport.Visible = false;
            txtTransportDailyLimit.Visible = false;
            lblTransportDailyLimit.Visible = false;
            txtFoodDailyLimit.Visible = false;
            lblFoodDailyLimit.Visible = false;


            txtMonthlyDailyLimit.Visible = true;
            lblMonthlyDailyLimit.Visible = true;
            lblMonthlyEntitlement.Visible = true;
            ddlMonthlyEntitlement.Visible = true;
            lblMonthlyDailyLimit.Visible = true;
            txtMonthlyDailyLimit.Visible = true;

            lblUploadImage.Visible = true;
            FileUpload1.Visible = true;

            txtAmountSpend.Visible = true;
            lblAmountSpend.Visible = true;

            txtVendor.Visible = true;
            lblVendor.Visible = true;
            ddlReciept.Visible = true;
            lblReceipt.Visible = true;

            txtComment.Visible = true;
            lblComment.Visible = true;

            Button1.Visible = true;
            btnAddExpense.Visible = true;


        }

        if (ddlExpnseType.SelectedItem.Text == "Lodging")
        {
            lblTransportType.Visible = false;
            ddlTransportType.Visible = false;
            ddlModeofTransport.Visible = false;
            lblModeofTransport.Visible = false;

            txtTransportDailyLimit.Visible = false;
            lblTransportDailyLimit.Visible = false;

            ddlLodgingType.Visible = true;
            lblLodgingType.Visible = true;

            ddlCityType.Visible = true;
            lblCityType.Visible = true;

            txtLodgingDailyLimit.Visible = true;
            lblLodgingDailyLimit.Visible = true;


            ddlReciept.Visible = true;
            lblReceipt.Visible = true;

            txtComment.Visible = true;
            lblComment.Visible = true;


            txtAmountSpend.Visible = true;
            lblAmountSpend.Visible = true;

            txtVendor.Visible = true;
            lblVendor.Visible = true;
            lblUploadImage.Visible = true;
            FileUpload1.Visible = true;
            btnAddExpense.Visible = true;

            Button1.Visible = true;


        }

        
    }

    protected void txtVendor_TextChanged(object sender, EventArgs e)
    {
        lblTransportType.Visible = true;
        ddlTransportType.Visible = true;
        ddlModeofTransport.Visible = true;
        lblModeofTransport.Visible = true;

        txtTransportDailyLimit.Visible = true;
        lblTransportDailyLimit.Visible = true;
        txtAmountSpend.Visible = true;
        lblAmountSpend.Visible = true;

        txtVendor.Visible = true;
        lblVendor.Visible = true;


        ddlReciept.Visible = true;
        lblReceipt.Visible = true;

        txtComment.Visible = true;
        lblComment.Visible = true;
    }

    protected void ddlReciept_SelectedIndexChanged(object sender, EventArgs e)

    {
        if (ddlExpnseType.SelectedItem.Text == "Travel")
        {

            lblTransportType.Visible = true;
            ddlTransportType.Visible = true;
            ddlModeofTransport.Visible = true;
            lblModeofTransport.Visible = true;

            txtTransportDailyLimit.Visible = true;
            lblTransportDailyLimit.Visible = true;
            txtAmountSpend.Visible = true;
            lblAmountSpend.Visible = true;

            txtVendor.Visible = true;
            lblVendor.Visible = true;

            ddlReciept.Visible = true;
            lblReceipt.Visible = true;

            lblUploadImage.Visible = true;
            FileUpload1.Visible = true;

            txtComment.Visible = true;
            lblComment.Visible = true;

            Button1.Visible = true;
            btnAddExpense.Visible = true;
        }

        if (ddlExpnseType.SelectedItem.Text == "Food")
        {
            lblTransportType.Visible = false;
            ddlTransportType.Visible = false;
            ddlModeofTransport.Visible = false;
            lblModeofTransport.Visible = false;

            txtTransportDailyLimit.Visible = false;
            lblTransportDailyLimit.Visible = false;

            txtFoodDailyLimit.Visible = true;
            lblFoodDailyLimit.Visible = true;

            lblUploadImage.Visible = true;
            FileUpload1.Visible = true;

            ddlReciept.Visible = true;
            lblReceipt.Visible = true;

            txtAmountSpend.Visible = true;
            lblAmountSpend.Visible = true;

            txtVendor.Visible = true;
            lblVendor.Visible = true;

            txtComment.Visible = true;
            lblComment.Visible = true;
            Button1.Visible = true;
            btnAddExpense.Visible = true;
        }
        if (ddlExpnseType.SelectedItem.Text == "other")
        {
            lblTransportType.Visible = false;
            ddlTransportType.Visible = false;
            ddlModeofTransport.Visible = false;
            lblModeofTransport.Visible = false;
            txtTransportDailyLimit.Visible = false;
            lblTransportDailyLimit.Visible = false;
            txtFoodDailyLimit.Visible = false;
            lblFoodDailyLimit.Visible = false;


            txtMonthlyDailyLimit.Visible = true;
            lblMonthlyDailyLimit.Visible = true;
            lblMonthlyEntitlement.Visible = true;
            ddlMonthlyEntitlement.Visible = true;
            lblMonthlyDailyLimit.Visible = true;
            txtMonthlyDailyLimit.Visible = true;

            lblUploadImage.Visible = true;
            FileUpload1.Visible = true;

            txtAmountSpend.Visible = true;
            lblAmountSpend.Visible = true;

            txtVendor.Visible = true;
            lblVendor.Visible = true;
            ddlReciept.Visible = true;
            lblReceipt.Visible = true;

            txtComment.Visible = true;
            lblComment.Visible = true;

            Button1.Visible = true;
            btnAddExpense.Visible = true;


        }

        if (ddlExpnseType.SelectedItem.Text == "Lodging")
        {
            lblTransportType.Visible = false;
            ddlTransportType.Visible = false;
            ddlModeofTransport.Visible = false;
            lblModeofTransport.Visible = false;

            txtTransportDailyLimit.Visible = false;
            lblTransportDailyLimit.Visible = false;

            ddlLodgingType.Visible = true;
            lblLodgingType.Visible = true;

            ddlCityType.Visible = true;
            lblCityType.Visible = true;

            txtLodgingDailyLimit.Visible = true;
            lblLodgingDailyLimit.Visible = true;


            ddlReciept.Visible = true;
            lblReceipt.Visible = true;

            txtComment.Visible = true;
            lblComment.Visible = true;


            txtAmountSpend.Visible = true;
            lblAmountSpend.Visible = true;

            txtVendor.Visible = true;
            lblVendor.Visible = true;
            lblUploadImage.Visible = true;
            FileUpload1.Visible = true;
            btnAddExpense.Visible = true;

            Button1.Visible = true;


        }



    }
}
