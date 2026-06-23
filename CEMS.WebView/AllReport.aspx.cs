using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using CEMS.DataAccess;
using CEMS.WebView.UserControls;


namespace CEMS.WebView
{
    public partial class AllReport : System.Web.UI.Page
    {
        public string str;
        AllReportDTO allReportDTO = new AllReportDTO();
        AllReportDataAccess allReportDataAccess = new AllReportDataAccess();

        private string FilterStatus;
        private string FilterDate;
        private string FilterDistrubutor;
        private string FilterDesignation;
        private string FilterState;
        private string FilterCity;
        private string FilterEmpName;
        private string FilteruserName1;
        private string FilteruserName;



        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        DataSet ds = new DataSet();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtFromDate.Text = DateTime.Now.AddDays(-7).ToString("dd MMM yyyy");
                txtToDate.Text = DateTime.Now.ToString("dd MMM yyyy");
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "All Report";
                //    DesignationBind();
                FillStateNameDD();
                FillDesignation();
                Filldistrubutor();
                FillStatus();
                FillDropdown();
                ddlDesignation.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            }
        }


        private void FillStatus()
        {
            DataSet ds1 = new DataSet();
            ds1 = allReportDataAccess.GetPoStatus();
            ddlStatus.DataSource = ds1;
            ddlStatus.DataTextField = "POStatus";
            ddlStatus.DataValueField = "POStatusID";
            ddlStatus.DataBind();
            ddlStatus.Items.Insert(0, "Select");
        }

        private void Filldistrubutor()

        {
            string uid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            allReportDTO.userid = Convert.ToInt32(uid);
            DataSet ds = allReportDataAccess.Filldistrubutor(allReportDTO);
            if (Common.IsValidDataSet(ds))
            {
                ddlDistributor.DataSource = ds;
                ddlDistributor.DataTextField = "DealerName";
                ddlDistributor.DataValueField = "DealerID";
                ddlDistributor.DataBind();
            }
            else
            {
                ddlDistributor.DataSource = null;
                ddlDistributor.DataBind();
            }
            ddlDistributor.Items.Insert(0, "Select");
        }

        private void FillDesignation()
        {
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            allReportDTO.desinationId = Convert.ToInt32(DID);
            DataSet ds = allReportDataAccess.FillDesignation(allReportDTO);
            if (Common.IsValidDataSet(ds))
            {
                ddlDesignation.DataSource = ds;
                ddlDesignation.DataTextField = "Designations";
                ddlDesignation.DataValueField = "DesignationID";
                ddlDesignation.DataBind();
            }
            else
            {
                ddlDesignation.DataSource = null;
                ddlDesignation.DataBind();
            }

        }
        private void FillDDEmployeeuser()
        {
            DataSet ds = allReportDataAccess.FillDDUser(ddlEmployeeName.SelectedValue);
            if (Common.IsValidDataSet(ds))
            {
                ddlUserName.DataSource = ds;
                ddlUserName.DataTextField = "UserName";
                ddlUserName.DataValueField = "UserID";
                ddlUserName.DataBind();
            }
            else
            {
                ddlUserName.DataSource = null;
                ddlUserName.DataBind();
            }

        }

        private void FillDropdown()
        {
            DataSet ds = allReportDataAccess.FillDropdown();
            if (Common.IsValidDataSet(ds))
            {
                ddl_username.DataSource = ds;
                ddl_username.DataTextField = "Name";
                ddl_username.DataValueField = "UserID";
                ddl_username.DataBind();
            }
            else
            {
                ddl_username.DataSource = null;
                ddl_username.DataBind();
            }

        }

        private void FillDDEmployee()
        {
            DataSet ds = allReportDataAccess.FillDDEmployee(ddlDesignation.SelectedValue);
            if (Common.IsValidDataSet(ds))
            {
                ddlEmployeeName.DataSource = ds;
                ddlEmployeeName.DataTextField = "Name";
                ddlEmployeeName.DataValueField = "UserID";
                ddlEmployeeName.DataBind();
            }
            else
            {
                ddlEmployeeName.DataSource = null;
                ddlEmployeeName.DataBind();
            }



        }

        private void FillCity(string StateRegionCode)
        {
            DataSet ds1 = new DataSet();
            ds1 = allReportDataAccess.FillCity(StateRegionCode);
            ddlCity.DataSource = ds1.Tables[0];
            ddlCity.DataTextField = "Name";
            ddlCity.DataValueField = "CityCode";
            ddlCity.DataBind();
            ddlCity.Items.Insert(0, "Select");

        }

        private void FillStateNameDD()
        {
            DataSet ds = allReportDataAccess.GetStateName();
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

        //private void DesignationBind()
        //{
        //    DataSet ds = allReportDataAccess.DesignationBind();
        //    if (Common.IsValidDataSet(ds))
        //    {
        //        ddlDesignation.DataSource = ds;
        //        ddlDesignation.DataTextField = "Designations";
        //        ddlDesignation.DataValueField = "DesignationID";
        //        ddlDesignation.DataBind();
        //    }
        //    else
        //    {
        //        ddlDesignation.DataSource = null;
        //        ddlDesignation.DataBind();
        //    }
        //}
        protected void ddlStateName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlState.SelectedIndex != 0)
            {
                FillCity(ddlState.SelectedValue.ToString());
            }
            else
            {
                ddlCity.Items.Clear();
                ddlCity.Items.Insert(0, "Select");
            }
        }

        protected void ddlDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlEmployeeName.SelectedIndex = -1;
            ddlUserName.SelectedIndex = -1;
            ddlUserName.Items.Clear();
            FillDDEmployee();
            if (ddlDesignation.SelectedValue == Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"])
            {
                ddlEmployeeName.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

                ddlEmployeeName.Enabled = false;

            }
            else
            {
                ddlEmployeeName.Enabled = true;
            }

        }

        private void FillName(string desinationId)
        {
            DataSet ds1 = new DataSet();
            allReportDTO.desinationId = Convert.ToInt32(desinationId);
            ds1 = allReportDataAccess.FillName(allReportDTO);
            ddlCity.DataSource = ds1.Tables[0];


            ddlEmployeeName.DataTextField = "desinationId";
            ddlEmployeeName.DataValueField = "Name";
            ddlEmployeeName.DataBind();
        }

        private void sostatusbind()
        {
            DataSet ds1 = new DataSet();
            ds1 = allReportDataAccess.sostatusbind();
            ddlStatus.DataSource = ds1;
            ddlStatus.DataTextField = "Status";
            ddlStatus.DataValueField = "SalesOrderStatusID";
            ddlStatus.DataBind();
            ddlStatus.Items.Insert(0, "Select");

        }

        private void ClearFields()
        {
            FillStateNameDD();
            ddlCity.SelectedIndex = -1;
            ddlDistributor.SelectedIndex = -1;
            try
            {
                ddlDesignation.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"].ToString();
            }
            catch
            {

            }
            // ddlEmployeeName.Items.Clear();
            ddlStatus.SelectedIndex = -1;
            ddlUserName.SelectedIndex = -1;
            ddl_username.SelectedIndex = -1;
            ddlsearch.SelectedIndex = -1;
            lbl_designation.Visible = false;
            ddlDesignation.Visible = false;
            lbl_EmployeeName.Visible = false;
            ddlEmployeeName.Visible = false;
            lbl_user.Visible = false;
            ddlUserName.Visible = false;
            lbl_user1.Visible = false;
            ddl_username.Visible = false;
            gvAllReport.DataSource = null;
            gvAllReport.DataBind();
        }

        protected void ddlDocumnetType_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbl_status.Visible = true;
            ddlStatus.Visible = true;
            lbltotalpoammount.Text = "";
            lbltitle.Visible = true;

            if (ddlDocumnetType.SelectedValue == "2")
            {
                sostatusbind();

            }

            if (ddlDocumnetType.SelectedValue == "4")
            {
                lbl_status.Visible = false;
                ddlStatus.Visible = false;
            }

            if (ddlDocumnetType.SelectedValue == "3")
            {
                lbl_status.Visible = false;
                ddlStatus.Visible = false;
            }
            ClearFields();
        }


        protected void btnsearch_Click(object sender, EventArgs e)
        {
            lbltotalpoammount.Text = "";
            lbltitle.Visible = true;
            if (ddlDocumnetType.SelectedValue == "1")
            {
                FilterValuesforPO();

            }
            if (ddlDocumnetType.SelectedValue == "2")
            {
                FilterValuesforSO();

            }
            if (ddlDocumnetType.SelectedValue == "3")
            {
                FilterValuesforBillingList();

            }
            if (ddlDocumnetType.SelectedValue == "4")
            {
                FilterValuesforGRReport();

            }
        }



        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> SearchStudent(string prefixText, int count, string contextKey)
        {

            DataSet dsDetails = new DataSet();


            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@description", prefixText);



            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_PODescriptionItem123", parameter);
            List<string> ItemCodes = new List<string>();
            string items;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                items = row["Description"].ToString();

                ItemCodes.Add(items);
            }

            return ItemCodes;
        }

        private void FilterValuesforPO()
        {
            int count = 0;
            string str = "";
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd")

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (ddlDocumnetType.SelectedValue == "1")
                {
                    FilterDate = "and CONVERT(varchar,po.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                }

            }
            else
            {
                FilterDate = "";
            }

            if (ddlStatus.SelectedIndex > 0)
            {
                FilterStatus = "and psm.POStatus='" + ddlStatus.SelectedItem.Text + "'";

            }
            else
            {
                FilterStatus = "";
            }



            if (ddlDistributor.SelectedIndex > 0)
            {
                FilterDistrubutor = "and dm.dealerid='" + ddlDistributor.SelectedValue.ToString() + "'";
            }
            else
            {
                FilterDistrubutor = "";
            }


            if (ddlsearch.SelectedValue == "1")
            {
                if (ddlDesignation.SelectedIndex > 0)
                {
                    if (ddlDesignation.SelectedValue == "1")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            FilterDesignation += "and dm.zsm='" + ddlUserName.SelectedValue + "'";
                        }

                    }


                    else if (ddlDesignation.SelectedValue == "2")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            if (FilterDesignation != "")
                            {
                                FilterDesignation += "and dm.asm='" + ddlUserName.SelectedValue + "'";
                            }

                        }
                        else
                        {
                            if (FilterDesignation != "")
                            {
                                FilterDesignation += "and dm.zsm='" + ddlEmployeeName.SelectedValue + "'";
                            }

                        }
                    }


                    else if (ddlDesignation.SelectedValue == "5")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            if (FilterDesignation != "")
                            {
                                FilterDesignation += "and dm.SE_OR_SSE='" + ddlUserName.SelectedValue + "'";
                            }

                        }
                        else
                        {
                            if (FilterDesignation != "")
                            {
                                FilterDesignation += "and dm.asm='" + ddlEmployeeName.SelectedValue + "'";
                            }

                        }
                    }

                    else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                    {
                        if (FilterDesignation != "")
                        {
                            FilterDesignation += "and dm.SE_OR_SSE ='" + ddlEmployeeName.SelectedValue + "'";
                        }

                    }

                    else
                    {
                        count++;

                    }
                }
            }



            if (ddlState.SelectedIndex > 0)
            {
                FilterState = "and sm.Region_Code='" + ddlState.SelectedValue.ToString() + "'";
            }
            else
            {
                FilterState = "";
            }
            if (ddlCity.SelectedIndex > 0)
            {
                FilterCity = "and cm.CityCode='" + ddlCity.SelectedValue + "'";
            }
            else
            {
                FilterCity = "";
            }


            if (ddlsearch.SelectedValue == "2")
            {
                if (ddl_username.SelectedIndex > 0)
                {
                    FilteruserName1 = "and dm.SE_OR_SSE='" + ddl_username.SelectedValue + "'";
                }
                else
                {
                    FilteruserName1 = "";
                }
            }
            string AllFilters = " " + FilterDate + " " + FilterStatus + " " + FilterDistrubutor + " " + FilterDesignation + " " + FilterEmpName + " " + FilterState + " " + FilterCity + " " + FilteruserName + "" + FilteruserName1 + "";

            if (ddlDocumnetType.SelectedValue == "1")
            {
                str = "select po.PONumber,Convert(varchar,po.WhenEntered,106) as [PO Created Date],sm.State,cm.Name as [City]," +
                      " dm.DealerName,po.TotalPrice,psm.POStatus from purchaseOrder po, DealerMaster dm, StateMaster sm " +
                      ",UserMaster um, DesignationsMaster desm,POStatusMaster psm,CityMaster cm " +
                      "where dm.DealerID=po.DealerID and sm.Region_Code=dm.RegionStateID " +
                      "and um.UserID=po.UserID and desm.DesignationID=um.DesignationID " +
                      "and po.POStatusID=psm.POStatusID and cm.CityCode=dm.DealerCity " +
                       " and cm.RegionCode=dm.RegionStateID "// and dm1.ManagerID=um.UserID and dm1.UserID=um.UserID
                         + AllFilters +
                         " order by po.WhenEntered";
            }
            if (count == 0)
            {

                SqlCommand cmd = new SqlCommand(str, Con);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvAllReport.DataSource = ds;
                    gvAllReport.DataBind();



                    DataTable table;
                    table = ds.Tables[0];


                    object sumObject;
                    decimal a;
                    sumObject = table.Compute("Sum(TotalPrice)", "");
                    lbltotalpoammount.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    lbltitle.Visible = true;
                    lbltotalpoammount.Visible = true;

                    lbltotalpoammount.Text = a.ToString("#,##0.##");

                }
                else
                {
                    uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                    gvAllReport.DataSource = null;
                    gvAllReport.DataBind();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                gvAllReport.DataSource = null;
                gvAllReport.DataBind();
            }
        }



        private void FilterValuesforSO()


        {

            int count = 0;
            string str = "";


            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (ddlDocumnetType.SelectedValue == "1")
                {
                    FilterDate = "and CONVERT(varchar,so.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                }

            }
            else
            {
                FilterDate = "";
            }
            if (ddlStatus.SelectedIndex > 0)
            {
                FilterStatus = "and sos.Salesorderstatusid='" + ddlStatus.SelectedValue.ToString() + "'";

            }
            else
            {
                FilterStatus = "";
            }

            if (ddlDistributor.SelectedIndex > 0)
            {
                FilterDistrubutor = "and dm.dealerid='" + ddlDistributor.SelectedValue.ToString() + "'";
            }
            else
            {
                FilterDistrubutor = "";
            }
            if (ddlsearch.SelectedValue == "1")
            {
                if (ddlDesignation.SelectedIndex > 0)
                {
                    if (ddlDesignation.SelectedValue == "1")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            FilterDesignation += "and dm.zsm='" + ddlUserName.SelectedValue + "'";
                        }

                    }


                    else if (ddlDesignation.SelectedValue == "2")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            if (FilterDesignation != "")
                            {
                                FilterDesignation += "and dm.asm='" + ddlUserName.SelectedValue + "'";
                            }

                        }
                        else
                        {
                            if (FilterDesignation != "")
                            {
                                FilterDesignation += "and dm.zsm='" + ddlEmployeeName.SelectedValue + "'";
                            }

                        }
                    }


                    else if (ddlDesignation.SelectedValue == "5")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            if (FilterDesignation != "")
                            {
                                FilterDesignation += "and dm.SE_OR_SSE='" + ddlUserName.SelectedValue + "'";
                            }

                        }
                        else
                        {
                            if (FilterDesignation != "")
                            {
                                FilterDesignation += "and dm.asm='" + ddlEmployeeName.SelectedValue + "'";
                            }

                        }
                    }

                    else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                    {
                        if (FilterDesignation != "")
                        {
                            FilterDesignation += "and dm.SE_OR_SSE ='" + ddlEmployeeName.SelectedValue + "'";
                        }

                    }

                    else
                    {
                        count++;

                    }
                }
            }
            if (ddlState.SelectedIndex > 0)
            {
                FilterState = "and sm.Region_Code='" + ddlState.SelectedValue.ToString() + "'";
            }
            else
            {
                FilterState = "";
            }
            if (ddlCity.SelectedIndex > 0)
            {
                FilterCity = "and cm.CityCode='" + ddlCity.SelectedValue + "'";
            }
            else
            {
                FilterCity = "";
            }
            if (ddlsearch.SelectedValue == "2")
            {
                if (ddl_username.SelectedIndex > 0)
                {
                    FilteruserName1 = "and dm.SE_OR_SSE='" + ddl_username.SelectedValue + "'";
                }
                else
                {
                    FilteruserName1 = "";
                }
            }

            string AllFilters = " " + FilterDate + " " + FilterStatus + " " + FilterDistrubutor + " " + FilterDesignation + " " + FilterEmpName + " " + FilterState + " " + FilterCity + " " + FilteruserName + "" + FilteruserName1 + "";
            if (ddlDocumnetType.SelectedValue == "2")
            {
                str = " select so.SalesOrderNo,so.TotalPrice,Convert(varchar,so.WhenEntered,106) as [SO Created Date],sm.State,cm.Name as [City],um.Name,dm.DealerName,sos.Status " +
                      " from SalesOrder so, DealerMaster dm, StateMaster sm, CityMaster cm " +
                      " ,UserMaster um, DesignationsMaster desm,SalesOrderStatus sos  " +//, DeligationMaster dm1
                      " where dm.DealerID=so.DealerID and sm.Region_Code=dm.RegionStateID and um.UserID=dm.SE_OR_SSE and " +
                      " desm.DesignationID=um.DesignationID and so.SalesOrderStatusID=sos.SalesOrderStatusID " +
                      " and cm.CityCode=dm.DealerCity and cm.RegionCode=dm.RegionStateID   "//and dm1.ManagerID=um.UserID and dm1.UserID=um.UserID
                         + AllFilters +
                         "  order by so.WhenEntered";

            } 
            if (count == 0)
            {
                SqlCommand cmd = new SqlCommand(str, Con);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvAllReport.DataSource = ds;
                    gvAllReport.DataBind();

                    DataTable table;
                    table = ds.Tables[0];


                    object sumObject;
                    decimal a;
                    sumObject = table.Compute("Sum(TotalPrice)", "");
                    lbltotalpoammount.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    lbltitle.Visible = true;
                    lbltotalpoammount.Visible = true;

                    lbltotalpoammount.Text = a.ToString("#,##0.##");
                }
                else
                {
                    uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                    gvAllReport.DataSource = null;
                    gvAllReport.DataBind();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                gvAllReport.DataSource = null;
                gvAllReport.DataBind();
            }


        }



        private void FilterValuesforBillingList()
        {
            int count = 0;
            string str = "";


            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd"

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();//"yyyyMMdd"

                if (ddlDocumnetType.SelectedValue == "3")
                {
                    FilterDate = "and CONVERT(varchar,sob.WhenCreated,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                }
            }
            else
            {
                FilterDate = "";
            }




            if (ddlDistributor.SelectedIndex > 0)
            {
                FilterDistrubutor = "and dm.dealerid='" + ddlDistributor.SelectedValue.ToString() + "'";
            }
            else
            {
                FilterDistrubutor = "";
            }


            if (ddlsearch.SelectedValue == "1")
            {
                if (ddlDesignation.SelectedIndex > 0)
                {
                    if (ddlDesignation.SelectedValue == "1")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            FilterDesignation += "and dm.zsm='" + ddlUserName.SelectedValue + "'";
                        }

                    }


                    else if (ddlDesignation.SelectedValue == "2")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            if (FilterDesignation != "")
                            {
                                FilterDesignation += "and dm.asm='" + ddlUserName.SelectedValue + "'";
                            }

                        }
                        else
                        {
                            if (FilterDesignation != "")
                            {
                                FilterDesignation += "and dm.zsm='" + ddlEmployeeName.SelectedValue + "'";
                            }

                        }
                    }


                    else if (ddlDesignation.SelectedValue == "5")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            if (FilterDesignation != "")
                            {
                                FilterDesignation += "and dm.SE_OR_SSE='" + ddlUserName.SelectedValue + "'";
                            }

                        }
                        else
                        {
                            if (FilterDesignation != "")
                            {
                                FilterDesignation += "and dm.asm='" + ddlEmployeeName.SelectedValue + "'";
                            }

                        }
                    }

                    else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                    {
                        if (FilterDesignation != "")
                        {
                            FilterDesignation += "and dm.SE_OR_SSE ='" + ddlEmployeeName.SelectedValue + "'";
                        }

                    }

                    else
                    {
                        count++;

                    }
                }
            }



            if (ddlState.SelectedIndex > 0)
            {
                FilterState = "and sm.Region_Code='" + ddlState.SelectedValue.ToString() + "'";
            }
            else
            {
                FilterState = "";
            }
            if (ddlCity.SelectedIndex > 0)
            {
                FilterCity = "and cm.CityCode='" + ddlCity.SelectedValue + "'";
            }
            else
            {
                FilterCity = "";
            }


            if (ddlsearch.SelectedValue == "2")
            {
                if (ddl_username.SelectedIndex > 0)
                {
                    FilteruserName1 = "and dm.SE_OR_SSE='" + ddl_username.SelectedValue + "'";
                }
                else
                {
                    FilteruserName1 = "";
                }
            }







            string AllFilters = " " + FilterDate + " " + FilterStatus + " " + FilterDistrubutor + " " + FilterDesignation + " " + FilterEmpName + " " + FilterState + " " + FilterCity + " " + FilteruserName + "" + FilteruserName1 + "";
            if (ddlDocumnetType.SelectedValue == "3")
            {
                str = " select so.SalesOrderNo ,sob.BillNumber,sobb.TotalInvoiceAmount ,Convert(varchar,sob.WhenCreated,106) as [Bill Date] ,cms.CustomerName,sm.State,cm.Name as [City] , um.Name,dm.DealerName  " +
                      " from SalesOrder so, DealerMaster dm , StateMaster sm , CityMaster cm " +
                      " , UserMaster um, DesignationsMaster desm,SalesOrderStatus sos,SalesOrderBills sob,SalesOrderBills sobb,CustomerMaster cms  " +//, DeligationMaster dm1
                      " where dm.DealerID=so.DealerID and sm.Region_Code=dm.RegionStateID and um.UserID=dm.SE_OR_SSE and " +
                      " desm.DesignationID=um.DesignationID and so.SalesOrderStatusID=sos.SalesOrderStatusID " +
                      " and cm.CityCode=dm.DealerCity and cm.RegionCode=dm.RegionStateID " +
                      " and sobb.SONumber=so.SalesOrderID and cms.CustomerID=sobb.CustomerId   "//and dm1.ManagerID=um.UserID and dm1.UserID=um.UserID
                               + AllFilters +
                               " order by sob.WhenCreated ";

            }
            if (count == 0)
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvAllReport.DataSource = ds;
                    gvAllReport.DataBind();

                    DataTable table;
                    table = ds.Tables[0];


                    object sumObject;
                    decimal a;
                    sumObject = table.Compute("Sum(TotalInvoiceAmount)", "");
                    lbltotalpoammount.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    lbltitle.Visible = true;
                    lbltotalpoammount.Visible = true;

                    lbltotalpoammount.Text = a.ToString("#,##0.##");
                }
                else
                {
                    uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                    gvAllReport.DataSource = null;
                    gvAllReport.DataBind();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                gvAllReport.DataSource = null;
                gvAllReport.DataBind();
            }

        }


        private void FilterValuesforGRReport()
        {
            int count = 0;
            string str = "";
            string WhereText = "";

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();

                //if (ddlDocumnetType.SelectedValue == "4")
                //{
                //    FilterDate = "and CONVERT(varchar,gr.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                //}

                if (WhereText != "")


                {
                    WhereText += "and CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                }
                else
                {
                    WhereText = "where CONVERT(varchar,GoodReceipt.WhenEntered,106) between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                }
            }






            if (ddlDistributor.SelectedIndex > 0)
            {
                if (WhereText != "")

                {
                    WhereText += "and dealermaster.dealerId='" + ddlDistributor.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where dealermaster.dealerId='" + ddlDistributor.SelectedValue.ToString() + "'";
                }
            }




            if (ddlsearch.SelectedValue == "1")
            {
                if (ddlDesignation.SelectedIndex > 0)
                {
                    if (ddlDesignation.SelectedValue == "1")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            if(WhereText!="")
                            {
                                WhereText += "and dealermaster.zsm='" + ddlUserName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText = "where dealermaster.zsm='" + ddlUserName.SelectedValue + "'";
                            }
                        }
                        

                    }


                    else if (ddlDesignation.SelectedValue == "2")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            //if (FilterDesignation != "")
                            {
                                if (WhereText!="")
                                {
                                    WhereText += "and dealermaster.asm='" + ddlUserName.SelectedValue + "'";
                                }
                                else
                                {
                                    WhereText += "where dealermaster.asm='" + ddlUserName.SelectedValue + "'";
                                }
                            }
                           

                        }
                        else
                        {
                            //if (FilterDesignation != "")
                            {
                                if (WhereText!="")
                                {
                                    WhereText += "and dealermaster.zsm='" + ddlEmployeeName.SelectedValue + "'";
                                }
                                else
                                {
                                    WhereText = "where dealermaster.zsm='" + ddlEmployeeName.SelectedValue + "'";
                                }
                            }
                            

                        }
                    }


                    else if (ddlDesignation.SelectedValue == "5")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            //if (FilterDesignation != "")
                            {
                                if (WhereText!="")
                                {
                                    WhereText += "and dealermaster.SE_OR_SSE='" + ddlUserName.SelectedValue + "'";
                                }
                                else
                                {
                                    WhereText = "where dealermaster.SE_OR_SSE='" + ddlUserName.SelectedValue + "'";
                                }
                            }
                            

                        }
                        else
                        {
                            //if (FilterDesignation != "")
                            {
                                if(WhereText!="")
                                {
                                    WhereText += "and dealermaster.asm='" + ddlEmployeeName.SelectedValue + "'";
                                }
                                else
                                {
                                    WhereText += "where dealermaster.asm='" + ddlEmployeeName.SelectedValue + "'";
                                }
                            }

                            

                        }
                    }

                    else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                    {
                       // if (FilterDesignation != "")
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.SE_OR_SSE ='" + ddlEmployeeName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText = "where dealermaster.SE_OR_SSE ='" + ddlEmployeeName.SelectedValue + "'";
                            }
                        }
                            

                    }

                    else
                    {
                        count++;

                    }
                }
            }


            if (ddlState.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and statemaster.Region_Code='" + ddlState.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where statemaster.Region_Code='" + ddlState.SelectedValue.ToString() + "'";
                }
            }

            if (ddlCity.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and CityMaster.CityCode='" + ddlCity.SelectedValue + "'";
                }
                else
                {
                    WhereText = "where CityMaster.CityCode='" + ddlCity.SelectedValue + "'";
                }
            }



            if (ddlsearch.SelectedValue == "2")
            {
                if (ddl_username.SelectedIndex > 0)
                {
                    if (WhereText != "")
                    {
                        WhereText += "and dealermaster.SE_OR_SSE='" + ddl_username.SelectedValue + "'";
                    }
                    else
                    {
                        WhereText = "where dealermaster.SE_OR_SSE='" + ddl_username.SelectedValue + "'";
                    }
                }

            }








          //  string AllFilters = " " + FilterDate + " " + FilterStatus + " " + FilterDistrubutor + " " + FilterDesignation + " " + FilterEmpName + " " + FilterState + " " + FilterCity + " " + FilteruserName + "" + FilteruserName1 + "";
            if (ddlDocumnetType.SelectedValue == "4")
            {
                //str = " select gr.GoodReceiptNo,gr.InvoiceNo,po.PONumber,inhdr.InvoiceAmount,Convert(varchar,gr.WhenEntered,106) as [Good Receipt Date],sm.State,cm.Name as [City], " +
                //      " dm.DealerName " +
                //      " from GoodReceipt gr, DealerMaster dm, StateMaster sm, CityMaster cm, PurchaseOrder po , InvoiceHDR inhdr ,DesignationsMaster desm, UserMaster um  " +//,DeligationMaster dm1
                //      " where dm.DealerID=gr.DealerID and sm.Region_Code=dm.RegionStateID " +
                //      " and cm.CityCode=dm.DealerCity and cm.RegionCode=dm.RegionStateID " +
                //      " and po.POID=gr.POID and desm.DesignationID=um.DesignationID " + AllFilters +//and dm1.ManagerID=um.UserID  and dm1.UserID=um.UserID 
                //        " order by gr.WhenEntered ";

                str = " select PurchaseOrder.PONumber,InvoiceHDR.InvoiceAmount,GoodReceipt.GoodReceiptNo  AS [GR No],Convert(varchar,GoodReceipt.WhenEntered,106) as [GR Date],GoodReceipt.InvoiceNo, " +
                                 " sum(GoodsReceiptItem.ReceiptQty) as ReceiptQty  from GoodReceipt " +
                                 " left join DealerMaster on dealermaster.dealerid=GoodReceipt.dealerid  " +
                                 " left join statemaster on dealermaster.RegionStateID=statemaster.Region_Code " +
                                 " left join CityMaster on dealermaster.DealerCity=CityMaster.CityCode and dealermaster.RegionStateID=statemaster.Region_Code " +
                               //" and GoodsReceiptItem.GoodReceiptNo=GoodReceipt.GoodReceiptNo " +
                               " left join GoodsReceiptItem on GoodsReceiptItem.POReceiptID=GoodReceipt.POReceiptID  " +
                                 " left join GoodsReceiptReversal on GoodsReceiptReversal.ItemID=GoodsReceiptItem.itemId " +
                                 " left join InvoiceHDR on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo " +
                                 " left join  InvoiceDetailMaster on GoodsReceiptItem.InvoiceDetailID=InvoiceDetailMaster.InvoiceDetailID " +
                                 " left join PurchaseOrder on PurchaseOrder.POID=GoodReceipt.POID " + WhereText +
                                 " group by PurchaseOrder.PONumber,InvoiceHDR.InvoiceAmount,GoodReceipt.GoodReceiptNo ,GoodReceipt.WhenEntered,GoodReceipt.InvoiceNo ";
            }
            if (count == 0)
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvAllReport.DataSource = ds;
                    gvAllReport.DataBind();

                    DataTable table;
                    table = ds.Tables[0];


                    object sumObject;
                    decimal a;
                    sumObject = table.Compute("Sum(InvoiceAmount)", "");
                    lbltotalpoammount.Text = sumObject.ToString();
                    a = Convert.ToDecimal(sumObject);
                    lbltitle.Visible = true;
                    lbltotalpoammount.Visible = true;

                    lbltotalpoammount.Text = a.ToString("#,##0.##");
                }
                else
                {
                    uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                    gvAllReport.DataSource = null;
                    gvAllReport.DataBind();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                gvAllReport.DataSource = null;
                gvAllReport.DataBind();
            }

        }

        protected void ddlEmployeeName_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillDDEmployeeuser();
            if (ddlEmployeeName.SelectedItem.Text == "Select")
            {
                ddlUserName.SelectedItem.Text = "Select";
            }


        }

        protected void ddlsearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillDDEmployee();

            ddlEmployeeName.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];





            if (ddlEmployeeName.SelectedValue == Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"])
            {

                ddlEmployeeName.Enabled = false;
                FillDDEmployeeuser();
            }
            else
            {
                ddlEmployeeName.Enabled = true;
                ddlUserName.DataSource = null;
                ddlUserName.DataBind();
            }
            if (ddlsearch.SelectedValue == "1")
            {
                lbl_designation.Visible = true;
                ddlDesignation.Visible = true;
                lbl_EmployeeName.Visible = true;
                ddlEmployeeName.Visible = true;
                lbl_user.Visible = true;
                ddlUserName.Visible = true;
                lbl_user1.Visible = false;
                ddl_username.Visible = false;
            }
            else if (ddlsearch.SelectedValue == "2")
            {
                lbl_designation.Visible = false;
                ddlDesignation.Visible = false;
                lbl_EmployeeName.Visible = false;
                ddlEmployeeName.Visible = false;
                lbl_user.Visible = false;
                ddlUserName.Visible = false;
                lbl_user1.Visible = true;
                ddl_username.Visible = true;
            }

            else
            {
                lbl_designation.Visible = false;
                ddlDesignation.Visible = false;
                lbl_EmployeeName.Visible = false;
                ddlEmployeeName.Visible = false;
                lbl_user.Visible = false;
                ddlUserName.Visible = false;
                lbl_user1.Visible = false;
                ddl_username.Visible = false;
            }

        }

        protected void btnsearchbyitem_Click(object sender, EventArgs e)
        {
            Response.Redirect("ProductsAllReports.aspx");
        }

        protected void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();
            txtFromDate.Text = DateTime.Now.AddDays(-7).ToString("dd MMM yyyy");
            txtToDate.Text = DateTime.Now.ToString("dd MMM yyyy");
            gvAllReport.DataSource = null;
            gvAllReport.DataBind();
            lbltotalpoammount.Text = "";
            ddlDocumnetType.SelectedIndex = -1;
        }

        protected void gvAllReport_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                if (ddlDocumnetType.SelectedValue == "1")
                {
                    e.Row.Cells[5].HorizontalAlign = HorizontalAlign.Right;
                    decimal d = Decimal.Parse(e.Row.Cells[5].Text);
                    decimal rounded = Decimal.Round(d, 2);
                    e.Row.Cells[5].Text = rounded.ToString("#,##0.##");


                }
                if (ddlDocumnetType.SelectedValue == "2")
                {
                    e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Right;
                    decimal d = Decimal.Parse(e.Row.Cells[1].Text);
                    decimal rounded = Decimal.Round(d, 2);
                    e.Row.Cells[1].Text = rounded.ToString("#,##0.##");

                }
                if (ddlDocumnetType.SelectedValue == "3")
                {
                    e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Right;
                    decimal d = Decimal.Parse(e.Row.Cells[2].Text);
                    decimal rounded = Decimal.Round(d, 2);
                    e.Row.Cells[2].Text = rounded.ToString("#,##0.##");

                }
                if (ddlDocumnetType.SelectedValue == "4")
                {
                    e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Right;
                    decimal d = Decimal.Parse(e.Row.Cells[1].Text);
                    decimal rounded = Decimal.Round(d, 2);
                    e.Row.Cells[1].Text = rounded.ToString("#,##0.##");

                    e.Row.Cells[5].HorizontalAlign = HorizontalAlign.Right;
                    decimal d1 = Decimal.Parse(e.Row.Cells[5].Text);
                    decimal rounded1 = Decimal.Round(d, 2);
                    e.Row.Cells[5].Text = rounded.ToString("#,##0.##");

                }



            }
            //if (e.Row.RowType == DataControlRowType.Header)
            //{
            //    foreach (TableCell cell in e.Row.Cells)
            //    {
            //        cell.HorizontalAlign = HorizontalAlign.Center;
            //    }
            //}
        }
    }

}