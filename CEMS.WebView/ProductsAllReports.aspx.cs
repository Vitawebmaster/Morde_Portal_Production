using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class ProductsAllReports : System.Web.UI.Page
    {
        public string str;
        ProductsAllReportsDTO allReportDTO = new ProductsAllReportsDTO();
        ProductsAllReportsDataAccess allReportDataAccess = new ProductsAllReportsDataAccess();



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
                //  DesignationBind();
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
            DataSet ds = allReportDataAccess.Filldistrubutor();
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
        //    string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
        //    allReportDTO.desinationId = Convert.ToInt32(DID);
        //    DataSet ds = allReportDataAccess.DesignationBind(allReportDTO);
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
        protected void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();
            gvProductAllReport.DataSource = null;
            gvProductAllReport.DataBind();
            lbltotalpoammount.Text = "";
            ddlDocumnetType.SelectedIndex = -1;
        }
        protected void ddlDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlEmployeeName.SelectedIndex = -1;
            ddlUserName.SelectedIndex = -1;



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
                ddlDesignation.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            }
            catch
            {
            }
            try
            {
                ddlEmployeeName.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            }
            catch
            {
            }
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
            gvProductAllReport.DataSource = null;
            gvProductAllReport.DataBind();
        }

        protected void ddlDocumnetType_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbl_status.Visible = true;
            ddlStatus.Visible = true;
            lbltotalpoammount.Text = "";
            lbltitle.Visible = true;

            if (ddlDocumnetType.SelectedValue=="2")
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
            string WhereText = "";

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd"

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (ddlDocumnetType.SelectedValue == "1")
                {
                    if (WhereText != "")
                    {
                        WhereText = "and Convert(varchar,PurchaseOrderItem.WhenEntered,106)  between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                    }
                    else
                    {
                        WhereText = "where Convert(varchar,PurchaseOrderItem.WhenEntered,106)  between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                    }
                }

            }

            if (txtDescription.Text != "" )
            {
                if (WhereText != "")
                {
                    WhereText += "and ItemMaster.Description='" + txtDescription.Text + "'";
                }
                else
                {
                    WhereText = "where ItemMaster.Description='" + txtDescription.Text + "'";
                }
            }

            if (ddlState.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and StateMaster.Region_Code='" + ddlState.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where StateMaster.Region_Code='" + ddlState.SelectedValue.ToString() + "'";
                }
            }

            if (ddlStatus.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and POStatusMaster.POStatusid='" + ddlStatus.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where POStatusMaster.POStatusid='" + ddlStatus.SelectedValue.ToString() + "'";
                }
            }

            if (ddlDistributor.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and DealerMaster.dealerid='" + ddlDistributor.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where DealerMaster.dealerid='" + ddlDistributor.SelectedValue.ToString() + "'";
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
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.zsm='" + ddlUserName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.zsm='" + ddlUserName.SelectedValue + "'";
                            }
                        }

                    }
                    else if (ddlDesignation.SelectedValue == "2")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.asm='" + ddlUserName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.asm='" + ddlUserName.SelectedValue + "'";
                            }
                        }
                        else
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.zsm='" + ddlEmployeeName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.zsm='" + ddlEmployeeName.SelectedValue + "'";
                            }
                        }
                    }


                    else if (ddlDesignation.SelectedValue == "5")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.SE_OR_SSE='" + ddlUserName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.SE_OR_SSE='" + ddlUserName.SelectedValue + "'";
                            }
                        }
                        else
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.asm='" + ddlEmployeeName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.asm='" + ddlEmployeeName.SelectedValue + "'";
                            }
                        }
                    }

                    else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                    {
                        if (WhereText != "")
                        {
                            WhereText += "and dealermaster.SE_OR_SSE ='" + ddlEmployeeName.SelectedValue + "'";
                        }
                        else
                        {
                            WhereText += "Where dealermaster.SE_OR_SSE ='" + ddlEmployeeName.SelectedValue + "'";
                        }
                    }

                    else
                    {
                        count++;

                    }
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

                    {
                        if (WhereText != "")
                        {
                            WhereText += "and dealermaster.SE_OR_SSE='" + ddl_username.SelectedValue + "'";
                        }
                        else
                        {
                            WhereText += "Where dealermaster.SE_OR_SSE='" + ddl_username.SelectedValue + "'";
                        }
                    }



                }
            }




            if (ddlDocumnetType.SelectedValue == "1")
            {
                str = " select ItemMaster.Description,PurchaseOrder.PONumber,DealerMaster.dealername,StateMaster.State, " +
                       " (CityMaster.Name) as [City Name], " +
                       " Convert(varchar,PurchaseOrderItem.WhenEntered,106) as [PoCreationDate],POItemPriceDLT.SubtotalQty, " +
                       " POStatusMaster.POStatus " +
                       " from PurchaseOrderItem " +
                       " left join ItemMaster on ItemMaster.ItemID=PurchaseOrderItem.ModelID " +
                       " left join PurchaseOrder on PurchaseOrderItem.POID=PurchaseOrder.POID " +
                       " inner join POItemPriceDLT on POItemPriceDLT.poitemid=PurchaseOrderItem.poitemid " +
                       " left join POStatusMaster on POStatusMaster.POStatusID=PurchaseOrder.POStatusID " +
                       " left join DealerMaster on DealerMaster.DealerID=PurchaseOrder.DealerID " +
                       " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID " +
                       " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode " +

                        WhereText +
                              " order by PoCreationDate ";


            }

            if (count == 0)
            {
                SqlCommand cmd = new SqlCommand(str, Con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvProductAllReport.DataSource = ds;
                    gvProductAllReport.DataBind();

                    DataTable table;
                    table = ds.Tables[0];


                    object sumObject;
                    decimal a;
                    sumObject = table.Compute("Sum(SubtotalQty)", "");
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
                    gvProductAllReport.DataSource = null;
                    gvProductAllReport.DataBind();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                gvProductAllReport.DataSource = null;
                gvProductAllReport.DataBind();
            }
        }



        private void FilterValuesforSO()
        {
            int count = 0;


            string WhereText = "";
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd"

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (ddlDocumnetType.SelectedValue == "2")
                {
                    if (WhereText != "")
                    {
                        WhereText = "and Convert(varchar,SalesOrderItems.WhenEntered,106)  between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                    }
                    else
                    {
                        WhereText = "where Convert(varchar,SalesOrderItems.WhenEntered,106)  between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                    }
                }

            }
            if (ddlStatus.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText = "and SalesOrderStatus.SalesOrderStatusID ='" + ddlStatus.SelectedValue + "'";

                }
                else
                {
                    WhereText = "where SalesOrderStatus.SalesOrderStatusID='" + ddlStatus.SelectedValue + "'";
                }
            }




            if (ddlDistributor.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and DealerMaster.dealerid='" + ddlDistributor.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where DealerMaster.dealerid='" + ddlDistributor.SelectedValue.ToString() + "'";
                }
            }


            if (txtDescription.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and ItemMaster.Description='" + txtDescription.Text + "'";
                }
                else
                {
                    WhereText = "where ItemMaster.Description='" + txtDescription.Text + "'";
                }
            }

            if (ddlStatus.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and SalesOrderStatus.Statusid='" + ddlStatus.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where SalesOrderStatus.Statusid='" + ddlStatus.SelectedValue.ToString() + "'";
                }
            }

            if (ddlState.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and StateMaster.Region_Code='" + ddlState.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where StateMaster.Region_Code='" + ddlState.SelectedValue.ToString() + "'";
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
            if (ddlsearch.SelectedValue == "1")
            {
                if (ddlDesignation.SelectedIndex > 0)
                {

                    if (ddlDesignation.SelectedValue == "1")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.zsm='" + ddlUserName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.zsm='" + ddlUserName.SelectedValue + "'";
                            }
                        }

                    }
                    else if (ddlDesignation.SelectedValue == "2")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.asm='" + ddlUserName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.asm='" + ddlUserName.SelectedValue + "'";
                            }
                        }
                        else
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.zsm='" + ddlEmployeeName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.zsm='" + ddlEmployeeName.SelectedValue + "'";
                            }
                        }
                    }


                    else if (ddlDesignation.SelectedValue == "5")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.SE_OR_SSE='" + ddlUserName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.SE_OR_SSE='" + ddlUserName.SelectedValue + "'";
                            }
                        }
                        else
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.asm='" + ddlEmployeeName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.asm='" + ddlEmployeeName.SelectedValue + "'";
                            }
                        }
                    }

                    else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                    {
                        if (WhereText != "")
                        {
                            WhereText += "and dealermaster.SE_OR_SSE ='" + ddlEmployeeName.SelectedValue + "'";
                        }
                        else
                        {
                            WhereText += "Where dealermaster.SE_OR_SSE ='" + ddlEmployeeName.SelectedValue + "'";
                        }
                    }
                    else
                    {
                        count++;

                    }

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
                        WhereText += "Where dealermaster.SE_OR_SSE='" + ddl_username.SelectedValue + "'";
                    }
                }
            }



            if (ddlDocumnetType.SelectedValue == "2")
            {
                str = " select SalesOrder.SalesOrderNo,ObjectTypeMaster.ObjectType,ItemMaster.Description,DealerMaster.DealerName,(UserMaster.Name) as [User Name],StateMaster.State,SubTotal,Convert(varchar,SalesOrderItems.WhenEntered,106) as [SoCreationDate], SalesOrderStatus.Status, " +
                      " (CityMaster.Name) as [City Name] " +
                      " from SalesOrderItems " +
                      " left join ItemMaster on ItemMaster.ItemID=SalesOrderItems.ModelID " +
                      " left join SalesOrder on salesorder.SalesOrderID=SalesOrderItems.SalesOrderID " +
                      " left join DealerMaster on DealerMaster.DealerID=SalesOrder.DealerID " +
                      " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID " +
                      " left join UserMaster on UserMaster.UserID=SalesOrder.UserID " +
                      " left join ObjectTypeMaster on ObjectTypeMaster.ObjectID=SalesOrder.ObjectTypeID " +
                      " left join SalesOrderStatus on SalesOrderStatus.SalesOrderStatusID=SalesOrder.SalesOrderStatusID " +
                       " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode " +
                        WhereText;





            }

            if (count == 0)
            {
                SqlCommand cmd = new SqlCommand(str, Con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvProductAllReport.DataSource = ds;
                    gvProductAllReport.DataBind();

                    DataTable table;
                    table = ds.Tables[0];


                    object sumObject;
                    decimal a;
                    sumObject = table.Compute("Sum(SubTotal)", "");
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
                    gvProductAllReport.DataSource = null;
                    gvProductAllReport.DataBind();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                gvProductAllReport.DataSource = null;
                gvProductAllReport.DataBind();
            }


        }



        private void FilterValuesforBillingList()
        {
            int count = 0;
            string WhereText = "";

            string str = "";

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd"

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (ddlDocumnetType.SelectedValue == "3")
                {
                    if (WhereText != "")
                    {
                        WhereText = "and Convert(varchar,SalesOrderBills.WhenCreated,106)  between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                    }
                    else
                    {
                        WhereText = "where Convert(varchar,SalesOrderBills.WhenCreated,106)  between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                    }
                }

            }
            if (ddlDistributor.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and DealerMaster.dealerid='" + ddlDistributor.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where DealerMaster.dealerid='" + ddlDistributor.SelectedValue.ToString() + "'";
                }
            }

            if (txtDescription.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and ItemMaster.Description='" + txtDescription.Text + "'";
                }
                else
                {
                    WhereText = "where ItemMaster.Description='" + txtDescription.Text + "'";
                }
            }

            if (ddlState.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and StateMaster.Region_Code='" + ddlState.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where StateMaster.Region_Code='" + ddlState.SelectedValue.ToString() + "'";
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
                        WhereText += "Where dealermaster.SE_OR_SSE='" + ddl_username.SelectedValue + "'";
                    }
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
            if (ddlsearch.SelectedValue == "1")
            {
                if (ddlDesignation.SelectedIndex > 0)
                {
                    if (ddlDesignation.SelectedValue == "1")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.zsm='" + ddlUserName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.zsm='" + ddlUserName.SelectedValue + "'";
                            }
                        }

                    }
                    else if (ddlDesignation.SelectedValue == "2")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.asm='" + ddlUserName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.asm='" + ddlUserName.SelectedValue + "'";
                            }
                        }
                        else
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.zsm='" + ddlEmployeeName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.zsm='" + ddlEmployeeName.SelectedValue + "'";
                            }
                        }
                    }


                    else if (ddlDesignation.SelectedValue == "5")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.SE_OR_SSE='" + ddlUserName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.SE_OR_SSE='" + ddlUserName.SelectedValue + "'";
                            }
                        }
                        else
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.asm='" + ddlEmployeeName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.asm='" + ddlEmployeeName.SelectedValue + "'";
                            }
                        }
                    }

                    else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                    {
                        if (WhereText != "")
                        {
                            WhereText += "and dealermaster.SE_OR_SSE ='" + ddlEmployeeName.SelectedValue + "'";
                        }
                        else
                        {
                            WhereText += "Where dealermaster.SE_OR_SSE ='" + ddlEmployeeName.SelectedValue + "'";
                        }
                    }
                    else
                    {
                        count++;
                    }


                }
            }


            if (ddlDocumnetType.SelectedValue == "3")
            {
                str = " select SalesOrderBills.BillNumber,SalesOrder.SalesOrderNo,ItemMaster.Description,CustomerMaster.CustomerName,DealerMaster.DealerName, " +
                      " StateMaster.State, " +
                         " (CityMaster.Name) as [City Name], " +
                      "SalesOrderBillItems.UnitPrice, Convert(varchar, SalesOrderBills.WhenCreated, 106) as [BillingDate] " +
                      " from SalesOrderBillItems " +
                      " left join ItemMaster on ItemMaster.ItemID=SalesOrderBillItems.itemId " +
                      " left join SalesOrderBills on SalesOrderBills.BillId=SalesOrderBillItems.BillId " +
                      " left join CustomerMaster on CustomerMaster.CustomerID=SalesOrderBills.CustomerId " +
                      " left join DealerMaster on DealerMaster.DealerID=SalesOrderBills.DealerID " +
                      " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateID " +
                      " left join SalesOrder on SalesOrder.SalesOrderID=SalesOrderBills.SONumber " +
                      " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode " +
                        WhereText;

            }

            if (count == 0)
            {

                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvProductAllReport.DataSource = ds;
                    gvProductAllReport.DataBind();

                    DataTable table;
                    table = ds.Tables[0];


                    object sumObject;
                    decimal a;
                    sumObject = table.Compute("Sum(UnitPrice)", "");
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
                    gvProductAllReport.DataSource = null;
                    gvProductAllReport.DataBind();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                gvProductAllReport.DataSource = null;
                gvProductAllReport.DataBind();
            }

        }

        private void FilterValuesforGRReport()
        {
            int count = 0;
            string WhereText = "";

            string str = "";

            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                DateTime FromDate = DateTime.Parse(txtFromDate.Text);
                string ProperFromDate = FromDate.ToString();//"yyyyMMdd"

                DateTime ToDate = DateTime.Parse(txtToDate.Text);
                string ProperToDate = ToDate.ToString();
                if (ddlDocumnetType.SelectedValue == "4")
                {
                    if (WhereText != "")
                    {
                        WhereText = "and Convert(varchar,GoodsReceiptItem.WhenEntered,106)  between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                    }
                    else
                    {
                        WhereText = "where Convert(varchar,GoodsReceiptItem.WhenEntered,106)  between '" + txtFromDate.Text + "'  and '" + txtToDate.Text + "'";
                    }
                }

            }

            if (ddlDistributor.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and DealerMaster.dealerid='" + ddlDistributor.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where DealerMaster.dealerid='" + ddlDistributor.SelectedValue.ToString() + "'";
                }
            }

            if (txtDescription.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and ItemMaster.Description='" + txtDescription.Text + "'";
                }
                else
                {
                    WhereText = "where ItemMaster.Description='" + txtDescription.Text + "'";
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
                        WhereText += "Where dealermaster.SE_OR_SSE='" + ddl_username.SelectedValue + "'";
                    }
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

            if (ddlState.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and StateMaster.Region_Code='" + ddlState.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText = "where StateMaster.Region_Code='" + ddlState.SelectedValue.ToString() + "'";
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
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.zsm='" + ddlUserName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.zsm='" + ddlUserName.SelectedValue + "'";
                            }
                        }

                    }
                    else if (ddlDesignation.SelectedValue == "2")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.asm='" + ddlUserName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.asm='" + ddlUserName.SelectedValue + "'";
                            }
                        }
                        else
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.zsm='" + ddlEmployeeName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.zsm='" + ddlEmployeeName.SelectedValue + "'";
                            }
                        }
                    }


                    else if (ddlDesignation.SelectedValue == "5")
                    {
                        if (ddlUserName.SelectedIndex > 0)
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.SE_OR_SSE='" + ddlUserName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.SE_OR_SSE='" + ddlUserName.SelectedValue + "'";
                            }
                        }
                        else
                        {
                            if (WhereText != "")
                            {
                                WhereText += "and dealermaster.asm='" + ddlEmployeeName.SelectedValue + "'";
                            }
                            else
                            {
                                WhereText += "Where dealermaster.asm='" + ddlEmployeeName.SelectedValue + "'";
                            }
                        }
                    }

                    else if (ddlDesignation.SelectedValue == "7" || ddlDesignation.SelectedValue == "9")
                    {
                        if (WhereText != "")
                        {
                            WhereText += "and dealermaster.SE_OR_SSE ='" + ddlEmployeeName.SelectedValue + "'";
                        }
                        else
                        {
                            WhereText += "Where dealermaster.SE_OR_SSE ='" + ddlEmployeeName.SelectedValue + "'";
                        }
                    }
                    else
                    {
                        count++;
                    }


                }
            }

            if (ddlDocumnetType.SelectedValue == "4")
            {
                str = " select GoodsReceiptItem.InvoiceNo,GoodReceipt.GoodReceiptNo,DealerMaster.DealerName, " +
                    " StateMaster.State,ItemMaster.Description,GoodsReceiptItem.ReceiptQty, " +
                    " Convert(varchar,GoodsReceiptItem.WhenEntered,106) as [BillingDate],(case when InvoiceHDR.InvoiceAmount is null then '0' else InvoiceHDR.InvoiceAmount end) as [InvoiceAmount], " +
                     " (CityMaster.Name) as [City Name] " +
                    " from GoodsReceiptItem " +
                      " left join ItemMaster on ItemMaster.ItemID=GoodsReceiptItem.Itemid " +
                      " left join GoodReceipt on GoodReceipt.POReceiptID=GoodsReceiptItem.POReceiptID " +
                      " left join DealerMaster on DealerMaster.DealerID=GoodReceipt.DealerID " +
                      " left join InvoiceHDR on InvoiceHDR.InvoiceNo=GoodReceipt.InvoiceNo " +
                      " left join StateMaster on StateMaster.Region_Code=DealerMaster.RegionStateid " +
                      " left join CityMaster on CityMaster.citycode=DealerMaster.DealerCity and StateMaster.region_Code=citymaster.regioncode " +
                      WhereText;
            }
            if (count == 0)
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
                if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    gvProductAllReport.DataSource = ds;
                    gvProductAllReport.DataBind();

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
                    gvProductAllReport.DataSource = null;
                    gvProductAllReport.DataBind();
                }
            }
            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
                gvProductAllReport.DataSource = null;
                gvProductAllReport.DataBind();
            }

        }
        protected void btnsearchbyitem_Click(object sender, EventArgs e)
        {
            Response.Redirect("AllReport.aspx");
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



            ddlEmployeeName.Enabled = false;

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

        protected void gvProductAllReport_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                if (ddlDocumnetType.SelectedValue == "1")
                {
                    e.Row.Cells[6].HorizontalAlign = HorizontalAlign.Right;
                    decimal d = Decimal.Parse(e.Row.Cells[6].Text);
                    decimal rounded = Decimal.Round(d, 2);
                    e.Row.Cells[6].Text = rounded.ToString("#,##0.##");


                }
                if (ddlDocumnetType.SelectedValue == "2")
                {
                    e.Row.Cells[6].HorizontalAlign = HorizontalAlign.Right;
                    decimal d = Decimal.Parse(e.Row.Cells[6].Text);
                    decimal rounded = Decimal.Round(d, 2);
                    e.Row.Cells[6].Text = rounded.ToString("#,##0.##");

                }
                if (ddlDocumnetType.SelectedValue == "3")
                {
                    e.Row.Cells[7].HorizontalAlign = HorizontalAlign.Right;
                    decimal d = Decimal.Parse(e.Row.Cells[7].Text);
                    decimal rounded = Decimal.Round(d, 2);
                    e.Row.Cells[7].Text = rounded.ToString("#,##0.##");

                }
                if (ddlDocumnetType.SelectedValue == "4")
                {
                    e.Row.Cells[5].HorizontalAlign = HorizontalAlign.Right;
                    decimal d = Decimal.Parse(e.Row.Cells[5].Text);
                    decimal rounded = Decimal.Round(d, 2);
                    e.Row.Cells[5].Text = rounded.ToString("#,##0.##");

                    e.Row.Cells[7].HorizontalAlign = HorizontalAlign.Right;
                    decimal d1 = Decimal.Parse(e.Row.Cells[7].Text);
                    decimal rounded1 = Decimal.Round(d1, 2);
                    e.Row.Cells[7].Text = rounded1.ToString("#,##0.##");

                }


            }
        }

        //protected void txtDescription_TextChanged(object sender, EventArgs e)
        //{
        //    if (txtDescription.Text != "")
        //    {
        //        Session["ItemID"] = hfProductID.Value;
        //    }
        //    else
        //    {
        //        Session["ItemID"] = null;
        //    }
        //}

    }
}