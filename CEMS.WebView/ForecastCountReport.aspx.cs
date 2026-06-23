using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DataAccess;
using System.Data.SqlClient;
using System.Data;
using CEMS.Utility.DataAccessUtility;
using System.Configuration;
using CEMS.DTO;
using CEMS.WebView.UserControls;
using OfficeOpenXml;
using System.IO;

namespace CEMS.WebView

{
    public partial class ForecastCountReport : System.Web.UI.Page

    {
        ForecastCountDataAccess forecastdataaccess = new ForecastCountDataAccess();
        PrimaryDeliveryPerformanceReportDataAccess PDRDA = new PrimaryDeliveryPerformanceReportDataAccess();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Forecast Count Report";

                string Userid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

                DataSet ds = forecastdataaccess.GetDesignation(Userid);
                if (ds != null)
                {
                    string designation = ds.Tables[0].Rows[0]["Designations"].ToString();
                    if (designation == "Area Sales Manager")
                    {
                        asm.Visible = false;
                        asm.Visible = false;
                    }

                    else
                    {
                        asm.Visible = true;
                        asm.Visible = true;
                    }
                }

                string Dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
                if (Dealerid != "1")
                {
                    Distributor.Visible = false;
                    Distributor.Visible = false;
                    asm.Visible = false;
                    asm.Visible = false;
                }
                else
                {
                    Distributor.Visible = true;
                    Distributor.Visible = true;
                    //asm.Visible = true;
                    //asm.Visible = true;
                }
                FillItemName();
                FillASM();
                //FillDistributor();
                GetDealerName();
                FillTemplateName();
                Label1.Visible = false;
                Label2.Visible = false;
                Label3.Visible = false;
                Label4.Visible = false;
                lblASMTitle.Visible = false;
                lblTitle.Visible = false;
                lblDistributorTitle.Visible = false;
                lblItemsTitle.Visible = false;

                //Session.Remove("Session["StarMonth"]");
                Session["StarMonth"] = "First Month";
                Session["BetweenMonth"] = "Second Month";
                Session["EndMonth"] = "Third Month";
                Session["strdown"] = "";
            }

            btnDownload.Visible = false;
        }

        private void FillASM()
        {
            DataSet ds = forecastdataaccess.GetASMName();
            if (Common.IsValidDataSet(ds))
            {
                ddlASMName.DataSource = ds;
                ddlASMName.DataTextField = "Name";
                ddlASMName.DataValueField = "UserID";
                ddlASMName.DataBind();
            }
            else
            {
                ddlASMName.DataSource = null;
                ddlASMName.DataBind();
            }
            ddlASMName.Items.Insert(0, new ListItem("Select", "0"));
        }


        //private void FillDistributor()
        //{
        //    DataSet ds = forecastdataaccess.GetDistributorName();
        //    if (Common.IsValidDataSet(ds))
        //    {
        //        ddlDistributor.DataSource = ds;
        //        ddlDistributor.DataTextField = "DealerName";
        //        ddlDistributor.DataValueField = "DealerID";
        //        ddlDistributor.DataBind();
        //    }
        //    else
        //    {
        //        ddlDistributor.DataSource = null;
        //        ddlDistributor.DataBind();
        //    }
        //    ddlDistributor.Items.Insert(0, new ListItem("Select", "0"));
        //}

        private void GetDealerName()
        {
            string userid = "";
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            string FunctionalTeamID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["FunctionalTeam"];
            if (DID == "1")
            {
                userid = "";
            }
            else
            {
                userid = UID;
            }
            DataSet ds = PDRDA.FillDealerName(userid);
            try
            {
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
            }
            catch
            {

            }
        }

        private void FillItemName()
        {
            DataSet ds = forecastdataaccess.GetItemName();
            if (Common.IsValidDataSet(ds))
            {
                ddlItems.DataSource = ds;
                ddlItems.DataTextField = "Description";
                ddlItems.DataValueField = "ItemID";
                ddlItems.DataBind();
            }
            else
            {
                ddlItems.DataSource = null;
                ddlItems.DataBind();
            }
            ddlItems.Items.Insert(0, new ListItem("Select", "0"));
        }
        private void FillTemplateName()
        {
            DataSet ds = forecastdataaccess.GetForecastTemplateName();
            if (Common.IsValidDataSet(ds))
            {
                ddlForecastName.DataSource = ds;
                ddlForecastName.DataTextField = "TemplateName";
                ddlForecastName.DataValueField = "ID";
                ddlForecastName.DataBind();
            }
            else
            {
                ddlForecastName.DataSource = null;
                ddlForecastName.DataBind();
            }
            ddlForecastName.Items.Insert(0, new ListItem("Select", "0"));
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Label1.Visible = false;
            lblTitle.Visible = false;
            Label2.Visible = false;
            lblASMTitle.Visible = false;
            Label3.Visible = false;
            lblDistributorTitle.Visible = false;
            Label4.Visible = false;
            lblItemsTitle.Visible = false;

            if (ddlForecastName.SelectedIndex > 0 || ddlASMName.SelectedIndex > 0 || ddlDistributor.SelectedIndex > 0 || ddlItems.SelectedIndex > 0)
            {
                if (ddlForecastName.SelectedIndex == 0)
                {
                    Session["StarMonth"] = "First Month";
                    Session["BetweenMonth"] = "Second Month";
                    Session["EndMonth"] = "Third Month";
                }

                FilterValues();

            }
            else
            {
                gvForecast.DataSource = null;
                gvForecast.DataBind();
            }


            //lblTitle.Visible = true;
            //Label1.Visible = true;


            //if (ddlDistributor.SelectedValue != "0")
            //{
            //    lblDistributorTitle.Visible = true;
            //    Label3.Visible = true;
            //}

            //else
            //{
            //    lblDistributorTitle.Visible = false;
            //    Label3.Visible = false;
            //}


            //if (ddlASMName.SelectedValue != "0")
            //{
            //    lblASMTitle.Visible = true;
            //    Label2.Visible = true;
            //}
            //else
            //{
            //    lblASMTitle.Visible = false;
            //    Label2.Visible = false;
            //}
        }


        protected void FilterValues()
        {
            //string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            //string Dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            //string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

            lblTitle.Text = ddlForecastName.SelectedItem.Text;
            lblASMTitle.Text = ddlASMName.SelectedItem.Text;
            lblDistributorTitle.Text = ddlDistributor.SelectedItem.Text;
            lblItemsTitle.Text = ddlItems.SelectedItem.Text;
            string WhereText = "";

            DataSet dsDetails = new DataSet();

            //if (ddlForecastName.SelectedItem.Text != "")
            //{
            //    if (WhereText != "")
            //    {
            //        WhereText += "or ForeCastTemplate.TemplateName= '" + ddlForecastName.SelectedItem.Text + "'";
            //    }
            //    else
            //    {
            //        WhereText = "where ForeCastTemplate.TemplateName= '" + ddlForecastName.SelectedItem.Text + "'";
            //    }
            //}



            //if (ddlDistributor.SelectedItem.Text != "")
            //{

            //    if (WhereText != "")
            //    {
            //        WhereText += "or dm.DealerName= '" + ddlDistributor.SelectedItem.Text + "'";
            //    }
            //    else
            //    {
            //        WhereText = "where dm.DealerName= '" + ddlDistributor.SelectedItem.Text + "'";
            //    }
            //}

            if (ddlForecastName.SelectedIndex > 0)
            {
                Label1.Visible = true;
                lblTitle.Visible = true;

                if (WhereText != "")
                {
                    WhereText += " and ForeCastTemplate.ID = '" + ddlForecastName.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText += "where ForeCastTemplate.ID = '" + ddlForecastName.SelectedValue.ToString() + "'";
                }


            }

            if (ddlItems.SelectedIndex > 0)
            {
                Label4.Visible = true;
                lblItemsTitle.Visible = true;
                if (WhereText != "")
                {
                    WhereText += " and im.ItemID = '" + ddlItems.SelectedValue.ToString() + "'";
                }
                else
                {
                    WhereText += "where  im.ItemID = '" + ddlItems.SelectedValue.ToString() + "'";
                }


            }
            //if (DID == "5")
            //{
            if (ddlDistributor.SelectedIndex > 0)
            {
                Label3.Visible = true;
                lblDistributorTitle.Visible = true;
                if (WhereText != "")
                {
                    WhereText += " and f.DistributorID = '" + ddlDistributor.SelectedValue.ToString() + "'";
                    
                    //WhereText += " and f.DistributorID in (select DealerID from dealermaster ASM='" + DID + "')";
                }
                else
                {
                    WhereText += " where f.DistributorID = '" + ddlDistributor.SelectedValue.ToString() + "'";
                    //WhereText += " where f.DistributorID in (select DealerID from dealermaster ASM='" + DID + "')";
                }
                //}

            }
            

                if (ddlASMName.SelectedIndex > 0)
                {
                    Label2.Visible = true;
                    lblASMTitle.Visible = true;
                    if (WhereText != "")
                    {
                    WhereText += " and UserMaster.UserID = '" + ddlASMName.SelectedValue.ToString() + "'";
                    // WhereText += " and UserMaster.UserID = '" + UID + "'";
                }
                    else
                    {
                    // WhereText += "where UserMaster.UserID = '" + UID + "'";
                    WhereText += " where UserMaster.UserID = '" + ddlASMName.SelectedValue.ToString() + "'";
                }

                }

            
            if (WhereText == "")
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
            }
            else
            {

                string str = " select distinct UserMaster.Name,im.Description,f.ID,ForeCastTemplate.ID as TemplateID, ForeCastTemplate.TemplateName ,dm.DealerID,ForecastStatus.Description as Status ,dm.DealerName,f.Quantity as MonthOneQty, " +
                               " f.BetweenMonthQuantity as MonthTwoQty,f.EndMonthQuantity as MonthThreeQty, " +
                               " fw.WeekOneQty,fw.WeekTwoQty,fw.WeekThreeQty,fw.WeekFourQty,fw.WeekFiveQty " +
                               " from ForeCast f " +
                               " left join DealerMaster dm on f.DistributorID=dm.DealerID " +
                               " left join ForecastWeekwise fw on f.ForecastTemplateID=fw.ForecastID " +
                               " left join ForecastStatus on ForecastStatus.ID=f.DistributorForecastStatusID " +
                               " left join UserMaster on dm.ASM=UserMaster.UserID " +
                               " left join ItemMaster im on f.ItemID=im.ItemID" +
                               " inner join ForeCastTemplate ForeCastTemplate on ForeCastTemplate.ID=f.ForecastTemplateID " + WhereText;
                Session["strdown"] = str;
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
                if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
                {
                    btnDownload.Visible = true;
                    DataTable table;
                    table = dsDetails.Tables[0];

                    gvForecast.DataSource = dsDetails;
                    gvForecast.DataBind();
                    gvForecast.UseAccessibleHeader = true;
                    gvForecast.HeaderRow.TableSection = TableRowSection.TableHeader;



                    //lblTitle.Text = dsDetails.Tables[0].Rows[0]["TemplateName"].ToString();
                    //lblASMTitle.Text = dsDetails.Tables[0].Rows[0]["Name"].ToString();
                    //lblDistributorTitle.Text = dsDetails.Tables[0].Rows[0]["DealerName"].ToString();

                    //Control HeaderTemplate = gvForecast.Controls[0].Controls[0];
                    //Label lblHeaderTemplateName = HeaderTemplate.FindControl("lblHeaderTemplateName") as Label;
                    //lblHeaderTemplateName.Text = dsDetails.Tables[0].Rows[0]["Template Name"].ToString();

                    if (Session["StarMonth"].ToString() != "" && Session["BetweenMonth"].ToString() != "" && Session["EndMonth"].ToString() != "")
                    {
                        Control HeaderTemplate = gvForecast.Controls[0].Controls[0];
                        Label lblHeaderStartMonth = HeaderTemplate.FindControl("lblHeaderStartMonth") as Label;
                        lblHeaderStartMonth.Text = Session["StarMonth"].ToString();

                        Label lblHeaderBetweenMonth = HeaderTemplate.FindControl("lblHeaderBetweenMonth") as Label;
                        lblHeaderBetweenMonth.Text = Session["BetweenMonth"].ToString();

                        Label lblHeaderEndMonth = HeaderTemplate.FindControl("lblHeaderEndMonth") as Label;
                        lblHeaderEndMonth.Text = Session["EndMonth"].ToString();
                    }

                }
                else
                {
                    gvForecast.DataSource = null;
                    gvForecast.DataBind();
                    uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                    btnDownload.Visible = false;
                }
            }
        }

        protected void ddlForecastName_TextChanged(object sender, EventArgs e)
        {
            if (ddlForecastName.SelectedIndex != 0)
            {
                string templateid = ddlForecastName.SelectedValue;
                DataSet ds = forecastdataaccess.GetMonthName(templateid);
                if (ds != null)
                {
                    string Startmonth = ds.Tables[0].Rows[0]["StartMonth"].ToString();
                    string Betweenmonth = ds.Tables[0].Rows[0]["BetweenMonth"].ToString();
                    string Endmonth = ds.Tables[0].Rows[0]["EndMonth"].ToString();

                    Session["StarMonth"] = Startmonth;
                    Session["BetweenMonth"] = Betweenmonth;
                    Session["EndMonth"] = Endmonth;
                }
            }
            //else
            //{
            //    Session["StarMonth"] = "";
            //    Session["BetweenMonth"] ="";
            //    Session["EndMonth"] = "";
            //}

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            gvForecast.DataSource = null;
            gvForecast.DataBind();
            ddlForecastName.SelectedIndex = 0;
            ddlASMName.SelectedIndex = 0;
            ddlDistributor.SelectedIndex = 0;
            ddlItems.SelectedIndex = 0;
            lblTitle.Text = null;
            lblASMTitle.Text = null;
            lblDistributorTitle.Text = null;
        }

        protected void ddlASMName_SelectedIndexChanged(object sender, EventArgs e)
        {
            string a = ddlASMName.SelectedValue.ToString();

            DataSet ds1 = forecastdataaccess.Fill_DealerName(a);
            try
            {
                if (Common.IsValidDataSet(ds1))
                {
                    ddlDistributor.DataSource = ds1;
                    ddlDistributor.DataTextField = "DealerName";
                    ddlDistributor.DataValueField = "DealerID";
                    ddlDistributor.DataBind();

                }
                else
                {
                    ddlDistributor.DataSource = null;
                    ddlDistributor.DataBind();
                }
            }
            catch
            {

            }
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, Session["strdown"].ToString());

            if (Common.IsValidDataSet(ds))
            {

                DownloadToExcel(ds, "Forecast_Count_Report_" + DateTime.Now);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "script2", "alert('No data found');", true);
            }
            //Session.Remove("strdown");

        }

        private void DownloadToExcel(DataSet ds, string Worksheet)
        {
            if (Common.IsValidDataSet(ds))
            {
                var fileInfo = new FileInfo(Path.GetTempPath() + "\\" + "Forecast_Count_Report_" + (DateTime.Now.Date.Day) + "_" + (DateTime.Now.Date.Month) + "_" + (DateTime.Now.Date.Year) + "_" + (DateTime.Now.Hour) + "_" + (DateTime.Now.Minute) + "_" + (DateTime.Now.Second) + ".xlsx");

                using (var xls = new ExcelPackage(fileInfo))
                {
                    ExcelWorksheet worksheet;

                    try
                    {
                        worksheet = xls.Workbook.Worksheets.Add(Worksheet);
                    }
                    catch (Exception)
                    {
                        xls.Workbook.Worksheets.Delete(Worksheet);
                        worksheet = xls.Workbook.Worksheets.Add(Worksheet);
                    }

                    foreach (DataTable table in ds.Tables)
                    {
                        table.Columns.Remove("ID");
                        table.Columns.Remove("TemplateID");
                        table.Columns.Remove("DealerID");
                        table.Columns["TemplateName"].ColumnName = "Template Name";
                        table.Columns["Template Name"].SetOrdinal(0);
                        table.Columns["DealerName"].ColumnName = "Dealer Name";
                        table.Columns["Dealer Name"].SetOrdinal(1);
                        table.Columns["Status"].ColumnName = "Status";
                        table.Columns["Status"].SetOrdinal(2);
                        table.Columns["Name"].ColumnName = "ASM Name";
                        table.Columns["ASM Name"].SetOrdinal(3);
                        table.Columns["Description"].ColumnName = "Item Name";
                        table.Columns["Item Name"].SetOrdinal(4);
                        table.Columns["MonthOneQty"].ColumnName = Session["StarMonth"].ToString(); ;
                        table.Columns[Session["StarMonth"].ToString()].SetOrdinal(5);
                        table.Columns["MonthTwoQty"].ColumnName = Session["BetweenMonth"].ToString();
                        table.Columns[Session["BetweenMonth"].ToString()].SetOrdinal(6);
                        table.Columns["MonthThreeQty"].ColumnName = Session["EndMonth"].ToString();
                        table.Columns[Session["EndMonth"].ToString()].SetOrdinal(7);
                        table.Columns["WeekOneQty"].ColumnName = "W1";
                        table.Columns["W1"].SetOrdinal(8);
                        table.Columns["WeekTwoQty"].ColumnName = "W2";
                        table.Columns["W2"].SetOrdinal(9);
                        table.Columns["WeekThreeQty"].ColumnName = "W3";
                        table.Columns["W3"].SetOrdinal(10);
                        table.Columns["WeekFourQty"].ColumnName = "W4";
                        table.Columns["W4"].SetOrdinal(11);
                        table.Columns["WeekFiveQty"].ColumnName = "W5";
                        table.Columns["W5"].SetOrdinal(12);



                        for (int i = 1; i < table.Columns.Count + 1; i++)
                        {
                            worksheet.Cells[1, i].Value = table.Columns[i - 1].ColumnName;
                        }

                        for (int j = 0; j < table.Rows.Count; j++)
                        {
                            for (int k = 0; k < table.Columns.Count; k++)
                            {
                                worksheet.Cells[j + 2, k + 1].Value = table.Rows[j].ItemArray[k].ToString();
                            }
                        }
                    }

                    xls.Save();
                }

                Response.Clear();
                Response.ContentType = "application/vnd.ms-excel";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + fileInfo.Name);
                Response.WriteFile(fileInfo.FullName);
                Response.Flush();

                if (fileInfo.Exists)
                    fileInfo.Delete();
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "script", "alert('No Data Found');", true);
            }
        }
    }
}