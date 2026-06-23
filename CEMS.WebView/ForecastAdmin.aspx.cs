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
namespace CEMS.WebView

{
    public partial class ForecastAdmin : System.Web.UI.Page

    {
        ForecastCountDataAccess forecastdataaccess = new ForecastCountDataAccess();
        PrimaryDeliveryPerformanceReportDataAccess PDRDA = new PrimaryDeliveryPerformanceReportDataAccess();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Forecast Admin";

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
                FillStatus();
                FillASM();
                //FillDistributor();
                GetDealerName();
                FillTemplateName();
                Label1.Visible = false;
                Label2.Visible = false;
                Label3.Visible = false;
                lblASMTitle.Visible = false;
                lblTitle.Visible = false;
                lblDistributorTitle.Visible = false;

                //Session.Remove("Session["StarMonth"]");

                Session["StarMonth"] = null;
                Session["BetweenMonth"] = null;
                Session["EndMonth"] = null;

            }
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

        private void FillStatus()

        {
            DataSet ds = forecastdataaccess.GetForecastStatus();
            if (Common.IsValidDataSet(ds))
            {
                ddlStatus.DataSource = ds;
                ddlStatus.DataTextField = "Description";
                ddlStatus.DataValueField = "ID";
                ddlStatus.DataBind();
            }
            else
            {
                ddlStatus.DataSource = null;
                ddlStatus.DataBind();
            }
            ddlStatus.Items.Insert(0, new ListItem("Select", "0"));
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "View")
            {
                FilterValues();

                lblTitle.Visible = true;
                Label1.Visible = true;


                if (ddlDistributor.SelectedValue != "0")
                {
                    lblDistributorTitle.Visible = true;
                    Label3.Visible = true;
                }

                else
                {
                    lblDistributorTitle.Visible = false;
                    Label3.Visible = false;
                }


                if (ddlASMName.SelectedValue != "0")
                {
                    lblASMTitle.Visible = true;
                    Label2.Visible = true;
                }
                else
                {
                    lblASMTitle.Visible = false;
                    Label2.Visible = false;
                }
            }
            else
            {


                int result = 0;
                result = forecastdataaccess.UpdateForecastStaus(ddlStatus.SelectedItem.Value.ToString(), ddlForecastName.SelectedItem.Value.ToString(), txtComments.Text,ddlDistributor.SelectedValue.ToString());
                //result = foecastdataacess.CancelForecastStaus();
                ddlForecastName.Enabled = true;
                ddlASMName.Enabled = true;
                ddlDistributor.Enabled = true;
                lblStatus.Visible = false;
                ddlStatus.Visible = false;
                txtComments.Visible = false;
                lblComments.Visible = false;

                btnSubmit.Text = "View";
                btnClear.Text = "Clear";

              
            }
        }



        protected void FilterValues()
        {
            string WhereText = "";

            DataSet dsDetails = new DataSet();

           

            if (ddlForecastName.SelectedIndex > 0)
            {

                WhereText += " and ForeCastTemplate.ID = '" + ddlForecastName.SelectedValue.ToString() + "'";
            }


            if (ddlDistributor.SelectedIndex > 0)
            {

                WhereText += " and f.DistributorID = '" + ddlDistributor.SelectedValue.ToString() + "'";
            }

            if (ddlASMName.SelectedIndex > 0)
            {
                WhereText += " and UserMaster.UserID = '" + ddlASMName.SelectedValue.ToString() + "'";
            }



            //string str = " select distinct UserMaster.Name,f.ID,ForeCastTemplate.ID as TemplateID, ForeCastTemplate.TemplateName ,dm.DealerID,ForecastStatus.Description as Status ,dm.DealerName,f.Quantity as MonthOneQty, " +
            //             " f.BetweenMonthQuantity as MonthTwoQty,f.EndMonthQuantity as MonthThreeQty, " +
            //             " fw.WeekOneQty,fw.WeekTwoQty,fw.WeekThreeQty,fw.WeekFourQty,fw.WeekFiveQty " +
            //             " from ForeCast f " +
            //             " left join DealerMaster dm on f.DistributorID=dm.DealerID " +
            //             " left join ForecastWeekwise fw on f.ForecastTemplateID=fw.ForecastID " +
            //             " left join ForecastStatus on ForecastStatus.ID=f.DistributorForecastStatusID " +
            //             " left join UserMaster on dm.ASM=UserMaster.UserID " +
            //             " inner join ForeCastTemplate ForeCastTemplate on ForeCastTemplate.ID=f.ForecastTemplateID " + WhereText;
            string str = @" select distinct UserMaster.Name ,im.Description,f.ID, ForeCastTemplate.ID as TemplateID, ForeCastTemplate.TemplateName ,dm.DealerID,ForecastStatus.Description as Status ,dm.DealerName,f.Quantity as MonthOneQty,
                                f.BetweenMonthQuantity as MonthTwoQty,f.EndMonthQuantity as MonthThreeQty, 
                                sum(fw.WeekOneQty) as WeekOneQty,sum(fw.WeekTwoQty) as WeekTwoQty,sum(fw.WeekThreeQty) as WeekThreeQty,sum(fw.WeekFourQty) as WeekFourQty,sum(fw.WeekFiveQty) as WeekFiveQty
                                from ForeCast f left join DealerMaster dm on f.DistributorID = dm.DealerID
                                left join ForecastWeekwise fw on ForecastTemplateID = fw.ForecastID
                                left join ForecastStatus on ForecastStatus.ID = f.DistributorForecastStatusID
                                left join UserMaster on dm.ASM = UserMaster.UserID
                                left join ItemMaster im on f.ItemID = im.ItemID
                                inner join ForeCastTemplate ForeCastTemplate on ForeCastTemplate.ID = f.ForecastTemplateID " + WhereText +
                          "group by UserMaster.Name ,im.Description,f.ID, ForeCastTemplate.ID , ForeCastTemplate.TemplateName ,dm.DealerID,ForecastStatus.Description  ,dm.DealerName,f.Quantity ," +
                          "f.BetweenMonthQuantity ,f.EndMonthQuantity ";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                DataTable table;
                table = dsDetails.Tables[0];

                gvForecast.DataSource = dsDetails;
                gvForecast.DataBind();
                gvForecast.UseAccessibleHeader = true;
                gvForecast.HeaderRow.TableSection = TableRowSection.TableHeader;

                lblTitle.Text = ddlForecastName.SelectedItem.Text;
                lblASMTitle.Text = ddlASMName.SelectedItem.Text;
                lblDistributorTitle.Text = ddlDistributor.SelectedItem.Text;

                //lblTitle.Text = dsDetails.Tables[0].Rows[0]["TemplateName"].ToString();
                //lblASMTitle.Text = dsDetails.Tables[0].Rows[0]["Name"].ToString();
                //lblDistributorTitle.Text = dsDetails.Tables[0].Rows[0]["DealerName"].ToString();

                //Control HeaderTemplate = gvForecast.Controls[0].Controls[0];
                //Label lblHeaderTemplateName = HeaderTemplate.FindControl("lblHeaderTemplateName") as Label;
                //lblHeaderTemplateName.Text = dsDetails.Tables[0].Rows[0]["Template Name"].ToString();


                Control HeaderTemplate = gvForecast.Controls[0].Controls[0];
                Label lblHeaderStartMonth = HeaderTemplate.FindControl("lblHeaderStartMonth") as Label;
                lblHeaderStartMonth.Text = Session["StarMonth"].ToString();

                Label lblHeaderBetweenMonth = HeaderTemplate.FindControl("lblHeaderBetweenMonth") as Label;
                lblHeaderBetweenMonth.Text = Session["BetweenMonth"].ToString();

                Label lblHeaderEndMonth = HeaderTemplate.FindControl("lblHeaderEndMonth") as Label;
                lblHeaderEndMonth.Text = Session["EndMonth"].ToString();

            }


            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);

            }
        }

        protected void ddlForecastName_TextChanged(object sender, EventArgs e)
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

        protected void btnClear_Click(object sender, EventArgs e)
        {
            gvForecast.DataSource = null;
            gvForecast.DataBind();
            ddlForecastName.SelectedIndex = 0;
            ddlASMName.SelectedIndex = 0;
            ddlDistributor.SelectedIndex = 0;
            lblTitle.Text = null;
            lblASMTitle.Text = null;
            lblDistributorTitle.Text = null;
            txtComments.Text = null;
            txtComments.Visible = false;
            lblComments.Visible = false;
            ddlStatus.Visible = false;
            lblStatus.Visible = false;
            lblTitle.Visible = false;
            lblASMTitle.Visible = false;
            lblDistributorTitle.Visible = false;
            lblTitle.Visible = false;
            Label1.Visible = false;
            Label2.Visible = false;
            Label3.Visible = false;
            ddlForecastName.Enabled = true;
            ddlASMName.Enabled = true;
            ddlDistributor.Enabled = true; 
          
            btnSubmit.Text = "View";
            btnClear.Text = "Clear";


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

        protected void gvForecast_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);
                Label lblDealerID = (Label)gvForecast.Rows[RowIndex].FindControl("lblDealerID");
                Label lblTemplateID = (Label)gvForecast.Rows[RowIndex].FindControl("lblTemplateID");
                ddlForecastName.SelectedValue = lblTemplateID.Text;
                ddlDistributor.SelectedValue = lblDealerID.Text;
            }
            ddlForecastName.Enabled = false;
            ddlASMName.Enabled = false;
            ddlDistributor.Enabled = false;
            lblStatus.Visible = true;
            ddlStatus.Visible = true;
            txtComments.Visible = true;
            lblComments.Visible = true;
            btnSubmit.Text = "Update";
            btnClear.Text = "Cancel";

        }
    }
}