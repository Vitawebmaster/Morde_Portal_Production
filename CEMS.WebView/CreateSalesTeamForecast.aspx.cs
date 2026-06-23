using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;
using DataAccess;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Hosting;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class CreateSalesTeamForecast : System.Web.UI.Page
    {
        CreateDistributorForecastDataAccess dataaccess = new CreateDistributorForecastDataAccess();
        CreateForecastDTO createForecastDTO = new CreateForecastDTO();
        private Repeater sender;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Create Sales Team Forecast";
                string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                Session["DealerID"] = DealerID;
                setdata();
                var templateid = Convert.ToInt32(Request.QueryString["TemplateID"]);
                Session["QueryString"] = templateid.ToString();
                Session["PreYearName1"] = null;
                Session["PreYearName2"] = null;
                Session["year"] = null;
                lblStatus.Visible = false;
                ddlStatus.Visible = false;
                FillTemplateName(DealerID);
                if (templateid > 0)
                {
                    SetData(templateid);
                    FillTemplateName1(templateid);
                    FillStatus();
                    ddlStatus.Visible = true;
                    lblStatus.Visible = true;
                }
            }
        }
        private void SetData(int id)
        {
            FillFromYear();
            FillToYear();
            FillFromMonth();
            FillToMonth();
            FillStatus();

            DataSet ds = dataaccess.GetForecastData(id);

            txtId.Text = ds.Tables[0].Rows[0]["TemplateID"].ToString();
            FillTemplateName1(Convert.ToInt32(txtId.Text));

            try
            {
                ddlTemplateName.SelectedValue = ds.Tables[0].Rows[0]["TemplateID"].ToString();
            }
            catch
            {
                throw;
            }

            try
            {
                ddlFromYear.SelectedValue = ds.Tables[0].Rows[0]["fromyearid"].ToString();
            }
            catch (Exception)
            {

                throw;
            }


            try
            {
                ddlToYear.SelectedValue = ds.Tables[0].Rows[0]["toyearid"].ToString();
            }
            catch (Exception)
            {

                throw;
            }


            try
            {
                ddlFromMonth.SelectedValue = ds.Tables[0].Rows[0]["frommonthid"].ToString();
            }
            catch (Exception)
            {

                throw;
            }

            try
            {
                ddlToMonth.SelectedValue = ds.Tables[0].Rows[0]["tomonthid"].ToString();
            }
            catch (Exception)
            {

                throw;
            }

            try
            {
                ddlDistributor.SelectedValue = ds.Tables[0].Rows[0]["DistributorID"].ToString();
            }
            catch (Exception)
            {

                throw;
            }


            try
            {
                ddlStatus.SelectedValue = ds.Tables[0].Rows[0]["statusid"].ToString();
            }
            catch (Exception)
            {

                throw;
            }

            FillGrid();

        }


        private void FillTemplateName1(int id)
        {
            DataSet ds = dataaccess.GetTemplateNameForEdit(Convert.ToInt32(id));
            if (Common.IsValidDataSet(ds))
            {
                ddlTemplateName.DataSource = ds;
                ddlTemplateName.DataTextField = "TemplateName";
                ddlTemplateName.DataValueField = "ID";
                ddlTemplateName.DataBind();
            }
            else
            {
                ddlTemplateName.DataSource = null;
                ddlTemplateName.DataBind();
            }
        }
        private void setdata()
        {
            FillDistributorName(Session["UserID"].ToString());

            FillFromYear();
            FillToYear();
            FillFromMonth();
            FillToMonth();
            FillStatus();
        }
        private void FillTemplateName(string dealerid)
        {
            DataSet ds = dataaccess.GetTemplateName(dealerid);
            if (Common.IsValidDataSet(ds))
            {
                ddlTemplateName.DataSource = ds;
                ddlTemplateName.DataTextField = "TemplateName";
                ddlTemplateName.DataValueField = "ID";
                ddlTemplateName.DataBind();
            }
            else
            {
                ddlTemplateName.DataSource = null;
                ddlTemplateName.DataBind();
            }
        }
        private void FillDistributorName(string dealerid)
        {
            //createForecastDTO.UserID = Convert.ToInt32(Session["UserID"]);
            string UserID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            DataSet ds = dataaccess.GetDistributorNameSales(UserID);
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
        private void FillFromYear()
        {
            DataSet ds = dataaccess.GetYear();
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
            DataSet ds = dataaccess.GetYear();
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
            DataSet ds = dataaccess.GetMonth();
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
            DataSet ds = dataaccess.GetMonth();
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
        private void FillStatus()
        {
            DataSet ds = dataaccess.GetStatus();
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
        private void FillStatus1()
        {
            DataSet ds = dataaccess.GetStatus1();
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

        TextBox WeekOne = new TextBox();

        TextBox WeekTwo = new TextBox();

        TextBox WeekThree = new TextBox();

        TextBox WeekFour = new TextBox();

        TextBox WeekFive = new TextBox();

        protected void ddlTemplateName_SelectedIndexChanged(object sender, EventArgs e)
        {
            hfTemplateID.Value = ddlTemplateName.SelectedValue.ToString();
            FillFromYear();
            FillToYear();
            FillFromMonth();
            FillToMonth();
            FillStatus1();

            DataSet ds = dataaccess.GetData(hfTemplateID.Value);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                ddlFromYear.SelectedValue = ds.Tables[0].Rows[0]["YearID"].ToString();
                ddlToYear.SelectedValue = ds.Tables[1].Rows[0]["YearID"].ToString();
                ddlFromMonth.SelectedValue = ds.Tables[2].Rows[0]["ID"].ToString();
                ddlToMonth.SelectedValue = ds.Tables[3].Rows[0]["ID"].ToString();
                ddlStatus.SelectedValue = ds.Tables[4].Rows[0]["ID"].ToString();
            }
        }
        protected void btnGo_Click(object sender, EventArgs e)
        {

            FillGrid();
        }

        private void FillGrid()
        {
            hfTemplateID.Value = ddlTemplateName.SelectedValue.ToString();
            FillFromMonth();
            FillToMonth();

            DataSet ds = dataaccess.GetData(hfTemplateID.Value);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                ddlFromYear.SelectedValue = ds.Tables[0].Rows[0]["YearID"].ToString();
                ddlToYear.SelectedValue = ds.Tables[1].Rows[0]["YearID"].ToString();
                ddlFromMonth.SelectedValue = ds.Tables[2].Rows[0]["ID"].ToString();
                ddlToMonth.SelectedValue = ds.Tables[3].Rows[0]["ID"].ToString();
                //ddlStatus.SelectedValue = ds.Tables[4].Rows[0]["ID"].ToString();
            }

            string frommonthid = ddlFromMonth.SelectedValue;
            string tomonthid = ddlToMonth.SelectedValue;

            DataSet monthds = dataaccess.GetMonthNameAsLabel(frommonthid, tomonthid);
            if (monthds.Tables[0] != null && monthds.Tables[0].Rows.Count > 0)
            {
                string startmonth = monthds.Tables[0].Rows[0]["MonthName"].ToString();
                string startmonthid = monthds.Tables[0].Rows[0]["ID"].ToString();

                string betweenmonth = monthds.Tables[0].Rows[1]["MonthName"].ToString();
                string betweenmonthid = monthds.Tables[0].Rows[1]["ID"].ToString();

                string endmonth = monthds.Tables[0].Rows[2]["MonthName"].ToString();

                string endmonthid = monthds.Tables[0].Rows[2]["ID"].ToString();




                Session["startmonth"] = startmonth;
                Session["startmonthid"] = startmonthid;

                Session["betweenmonth"] = betweenmonth;
                Session["betweenmonthid"] = betweenmonthid;

                Session["endmonth"] = endmonth;
                Session["endmonthid"] = endmonthid;

                //string frommonthid = ddlFromMonth.SelectedValue;
                //Session["year"] = ddlFromYear.SelectedItem.Text;
                //string tomonthid = ddlToMonth.SelectedValue;

            }

            //for previous year code start
            DataSet dsyear = dataaccess.GetPreviousANDLastToPreviousYear(ddlFromYear.SelectedItem.Text);

            if (dsyear.Tables[0] != null && dsyear.Tables[0].Rows.Count > 0)

            {
                string PreYear1id = dsyear.Tables[0].Rows[1]["YearID"].ToString();
                string PreYear2id = dsyear.Tables[0].Rows[0]["YearID"].ToString();


                Session["PreYear1Id"] = PreYear1id;
                Session["PreYear2Id"] = PreYear2id;

                string PreYearName1 = dsyear.Tables[0].Rows[1]["Year"].ToString();
                string PreYearName2 = dsyear.Tables[0].Rows[0]["Year"].ToString();

                Session["PreYearName1"] = PreYearName1;
                Session["PreYearName2"] = PreYearName2;


            }


            //end


            FillDistributorName(Session["DealerID"].ToString());
            DataSet datset = dataaccess.GetRepeaterData(ddlDistributor.SelectedValue);
            if (Common.IsValidDataSet(datset))
            {
                rptForecast.DataSource = datset;
                rptForecast.DataBind();
                Session["Dataset"] = datset;
            }
            else
            {
                rptForecast.DataSource = null;
                rptForecast.DataBind();
            }
        }
        protected void rptForecast_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {

            int count = 0;
            if (e.Item.ItemType == ListItemType.Header)
            {

                Label lblStartmonth = rptForecast.Controls[0].Controls[0].FindControl("lblStartmonth") as Label;
                lblStartmonth.Text = Session["startmonth"].ToString();

                Label lblStartmonthid = rptForecast.Controls[0].Controls[0].FindControl("lblStartmonthid") as Label;
                lblStartmonthid.Text = Session["startmonthid"].ToString();


                Label lblBetweenmonth = rptForecast.Controls[0].Controls[0].FindControl("lblBetweenmonth") as Label;
                lblBetweenmonth.Text = Session["betweenmonth"].ToString();

                Label lblBetweenmonthid = rptForecast.Controls[0].Controls[0].FindControl("lblBetweenmonthid") as Label;
                lblBetweenmonthid.Text = Session["betweenmonthid"].ToString();



                Label lblEndmonth = rptForecast.Controls[0].Controls[0].FindControl("lblEndmonth") as Label;
                lblEndmonth.Text = Session["endmonth"].ToString();

                Label lblEndmonthid = rptForecast.Controls[0].Controls[0].FindControl("lblEndmonthid") as Label;
                lblEndmonthid.Text = Session["endmonthid"].ToString();


                TextBox txtStartmonth = rptForecast.Controls[0].Controls[0].FindControl("txtStartmonth") as TextBox;

                TextBox txtBetweenmonth = rptForecast.Controls[0].Controls[0].FindControl("txtBetweenmonth") as TextBox;

                TextBox txtEndmonth = rptForecast.Controls[0].Controls[0].FindControl("txtEndmonth") as TextBox;






            }

            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {

                string a = ddlFromYear.SelectedItem.ToString();

                Label lblFromYear = e.Item.FindControl("lblFromYear") as Label;
                lblFromYear.Text = a;


                Label lblPrevious1Year = e.Item.FindControl("lblPrevious1Year") as Label;
                lblPrevious1Year.Text = Session["PreYearName1"].ToString();

                Label lblPrevious2Year = e.Item.FindControl("lblPrevious2Year") as Label;
                lblPrevious2Year.Text = Session["PreYearName2"].ToString();


                TextBox txtStartmonth = e.Item.FindControl("txtStartmonth") as TextBox;
                TextBox txtBetweenmonth = e.Item.FindControl("txtBetweenmonth") as TextBox;
                TextBox txtEndmonth = e.Item.FindControl("txtEndmonth") as TextBox;
                Label lblProductid = e.Item.FindControl("lblProductid") as Label;

                Label lblPrevious1Startmonth = e.Item.FindControl("lblPrevious1Startmonth") as Label;
                Label lblPrevious1Betweenmonth = e.Item.FindControl("lblPrevious1Betweenmonth") as Label;
                Label lblPrevious1Endmonth = e.Item.FindControl("lblPrevious1Endmonth") as Label;

                Label lblPrevious2Startmonth = e.Item.FindControl("lblPrevious2Startmonth") as Label;
                Label lblPrevious2Betweenmonth = e.Item.FindControl("lblPrevious2Betweenmonth") as Label;
                Label lblPrevious2Endmonth = e.Item.FindControl("lblPrevious2Endmonth") as Label;



                var templateid = Convert.ToInt32(Request.QueryString["TemplateID"]);
                //for WeekColumns
                hfTemplateID.Value = ddlTemplateName.SelectedValue.ToString();
                DataSet WeekData = dataaccess.GetWeekData(hfTemplateID.Value.ToString());
                if (WeekData.Tables[0] != null && WeekData.Tables[0].Rows.Count > 0)
                {



                    WeekOne = e.Item.FindControl("txtWeekonequantity") as TextBox;
                    WeekTwo = e.Item.FindControl("txtWeektwoquantity") as TextBox;
                    WeekThree = e.Item.FindControl("txtWeekthreequantity") as TextBox;

                    WeekFour = e.Item.FindControl("txtWeekfourquantity") as TextBox;

                    WeekFive = e.Item.FindControl("txtWeekfivequnatity") as TextBox;



                    if (ddlDistributor.SelectedValue != null && ddlDistributor.SelectedValue != "0")
                    {
                        createForecastDTO.DistributorID = Convert.ToInt32(ddlDistributor.SelectedValue.ToString());
                    }
                    else
                    {
                        ddlDistributor.SelectedValue = "0";
                    }


                    if (ddlTemplateName.SelectedValue != null && ddlTemplateName.SelectedValue != "0")
                    {
                        createForecastDTO.ForeCastTemplateID = Convert.ToInt32(ddlTemplateName.SelectedValue.ToString());
                    }
                    else
                    {
                        ddlTemplateName.SelectedValue = "0";
                    }

                    createForecastDTO.ItemID = Convert.ToInt32(lblProductid.Text);

                    DataSet FellWeekData = dataaccess.FellWeekData(createForecastDTO);
                    if (FellWeekData.Tables[0] != null && FellWeekData.Tables[0].Rows.Count > 0)
                    {
                        WeekOne.Text = FellWeekData.Tables[0].Rows[0]["WeekOneQty"].ToString();
                        WeekTwo.Text = FellWeekData.Tables[0].Rows[0]["WeekTwoQty"].ToString();
                        WeekThree.Text = FellWeekData.Tables[0].Rows[0]["WeekThreeQty"].ToString();
                        WeekFour.Text = FellWeekData.Tables[0].Rows[0]["WeekFourQty"].ToString();
                        WeekFive.Text = FellWeekData.Tables[0].Rows[0]["WeekFiveQty"].ToString();

                    }



                    int RowCount = WeekData.Tables[0].Rows.Count;
                    if (RowCount == 1)
                    {
                        WeekOne.Enabled = true;

                        WeekTwo.Enabled = false;
                        WeekThree.Enabled = false;
                        WeekFour.Enabled = false;
                        WeekFive.Enabled = false;
                    }
                    else if (RowCount == 2)
                    {
                        WeekOne.Enabled = true;
                        WeekTwo.Enabled = true;
                        WeekThree.Enabled = false;
                        WeekFour.Enabled = false;
                        WeekFive.Enabled = false;
                    }
                    else if (RowCount == 3)
                    {
                        WeekOne.Enabled = true;
                        WeekTwo.Enabled = true;
                        WeekThree.Enabled = true;
                        WeekFour.Enabled = false;
                        WeekFive.Enabled = false;
                    }
                    else if (RowCount == 4)
                    {
                        WeekOne.Enabled = true;
                        WeekTwo.Enabled = true;
                        WeekThree.Enabled = true;
                        WeekFour.Enabled = true;
                        WeekFive.Enabled = false;
                    }
                    else if (RowCount == 5)
                    {
                        WeekOne.Enabled = true;
                        WeekTwo.Enabled = true;
                        WeekThree.Enabled = true;
                        WeekFour.Enabled = true;
                        WeekFive.Enabled = true;
                    }
                }


                DataSet ds = dataaccess.GetDetailofForecastQuantiy(templateid, Convert.ToInt32(lblProductid.Text));
                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    txtStartmonth.Text = ds.Tables[0].Rows[0]["Quantity"].ToString();
                    txtBetweenmonth.Text = ds.Tables[0].Rows[0]["BetweenMonthQuantity"].ToString();
                    txtEndmonth.Text = ds.Tables[0].Rows[0]["EndMonthQuantity"].ToString();
                }

                DataSet dsmonth = dataaccess.GetMonthID(templateid, Convert.ToInt32(lblProductid.Text));
                if (dsmonth.Tables[0] != null && dsmonth.Tables[0].Rows.Count > 0)
                {
                    string StartmonthID = dsmonth.Tables[0].Rows[0]["MonthNumberID"].ToString();
                    Session["StartmonthID"] = StartmonthID;

                    string BetweenmonthID = dsmonth.Tables[0].Rows[0]["BetweenMonthID"].ToString();
                    Session["BetweenmonthID"] = BetweenmonthID;

                    string EndmonthID = dsmonth.Tables[0].Rows[0]["EndMonthID"].ToString();
                    Session["EndmonthID"] = EndmonthID;

                }


                //DataSet dspriviousquantity = dataaccess.GetForecastPreviousQuantity(templateid, lblProductid.Text, Convert.ToInt32(Session["PreYear1Id"]), Convert.ToInt32(Session["PreYear2Id"]), Convert.ToInt32(Session["DealerID"]));

                //if (dspriviousquantity.Tables[0] != null && dspriviousquantity.Tables[0].Rows.Count > 0)
                //{
                //    lblPrevious1Startmonth.Text = dspriviousquantity.Tables[0].Rows[0]["Previous1Quantity"].ToString();
                //    lblPrevious1Betweenmonth.Text = dspriviousquantity.Tables[0].Rows[0]["Previous1BetweenMonthQuantity"].ToString();
                //    lblPrevious1Endmonth.Text = dspriviousquantity.Tables[0].Rows[0]["Previous1EndMonthQuantity"].ToString();

                //    lblPrevious2Startmonth.Text = dspriviousquantity.Tables[0].Rows[0]["Previous2Quantity"].ToString();
                //    lblPrevious2Betweenmonth.Text = dspriviousquantity.Tables[0].Rows[0]["Previous2BetweenMonthQuantity"].ToString();
                //    lblPrevious2Endmonth.Text = dspriviousquantity.Tables[0].Rows[0]["Previous2EndMonthQuantity"].ToString();
                //}

                DataSet dsMonth = dataaccess.GetPreviousQuantity_New(Convert.ToInt32(lblProductid.Text), ddlFromMonth.SelectedValue, Convert.ToInt32(Session["StartmonthID"]), Convert.ToInt32(ddlFromYear.SelectedValue), Convert.ToInt32(ddlToYear.SelectedValue), Convert.ToInt32(Session["DealerID"]), Convert.ToInt32(Session["BetweenmonthID"]), Convert.ToInt32(Session["EndmonthID"]));

                if (dsMonth.Tables[0] != null && dsMonth.Tables[0].Rows.Count > 0)
                {
                    lblPrevious1Startmonth.Text = dsMonth.Tables[0].Rows[0]["Previous1Qty_one"].ToString();
                }

                if (dsMonth.Tables[1] != null && dsMonth.Tables[1].Rows.Count > 0)
                {
                    lblPrevious1Betweenmonth.Text = dsMonth.Tables[1].Rows[0]["Previous1Qty_two"].ToString();

                }

                if (dsMonth.Tables[2] != null && dsMonth.Tables[2].Rows.Count > 0)
                {
                    lblPrevious1Endmonth.Text = dsMonth.Tables[2].Rows[0]["Previous1Qty_three"].ToString();
                }

                if (dsMonth.Tables[3] != null && dsMonth.Tables[3].Rows.Count > 0)
                {
                    lblPrevious2Startmonth.Text = dsMonth.Tables[3].Rows[0]["Previous2Qty_one"].ToString();
                }

                if (dsMonth.Tables[4] != null && dsMonth.Tables[4].Rows.Count > 0)
                {
                    lblPrevious2Betweenmonth.Text = dsMonth.Tables[4].Rows[0]["Previous2Qty_two"].ToString();
                }

                if (dsMonth.Tables[5] != null && dsMonth.Tables[5].Rows.Count > 0)
                {
                    lblPrevious2Endmonth.Text = dsMonth.Tables[5].Rows[0]["Previous2Qty_three"].ToString();
                }
            }
        }
        protected void rptForecast_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (Convert.ToInt32(txtId.Text) > 0)
            {
                update();
            }
            else
            {
                save();
            }

            Repeater rpt = sender as Repeater;
            string commandArgs = e.CommandArgument.ToString();
            Label lblProductid = e.Item.FindControl("lblProductid") as Label;

            switch (e.CommandName)
            {
                case "Split":
                    //Response.Redirect("WeekWiseSplit.aspx?id=" + ddlTemplateName.SelectedValue + " &FromOtherPage=" + "true");
                    Response.Redirect("WeekWiseSplit.aspx?id=" + ddlTemplateName.SelectedValue + "&productid=" + lblProductid.Text + "&monthid=" + ddlFromMonth.SelectedValue + " &FromOtherPage=" + "true");
                    break;
            }


        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            if (Convert.ToInt32(txtId.Text) > 0)
            {

                DataSet WeekData = dataaccess.GetWeekData(hfTemplateID.Value.ToString());
                foreach (RepeaterItem item in rptForecast.Items)
                {
                    if (WeekData.Tables[0] != null && WeekData.Tables[0].Rows.Count > 0)
                    {
                        WeekOne = item.FindControl("txtWeekonequantity") as TextBox;
                        WeekTwo = item.FindControl("txtWeektwoquantity") as TextBox;
                        WeekThree = item.FindControl("txtWeekthreequantity") as TextBox;

                        WeekFour = item.FindControl("txtWeekfourquantity") as TextBox;

                        WeekFive = item.FindControl("txtWeekfivequnatity") as TextBox;
                        if (WeekOne.Text == "")
                        {
                            WeekOne.Text = "0.00";
                        }
                        if (WeekOne.Text == "0")
                        {
                            WeekOne.Text = "0.00";
                        }

                        if (WeekTwo.Text == "")
                        {
                            WeekTwo.Text = "0.00";
                        }
                        if (WeekTwo.Text == "0")
                        {
                            WeekTwo.Text = "0.00";
                        }

                        if (WeekThree.Text == "")
                        {
                            WeekThree.Text = "0.00";
                        }
                        if (WeekThree.Text == "0")
                        {
                            WeekThree.Text = "0.00";
                        }
                        if (WeekFour.Text == "")
                        {
                            WeekFour.Text = "0.00";
                        }
                        if (WeekFour.Text == "0")
                        {
                            WeekFour.Text = "0.00";
                        }
                        if (WeekFive.Text == "")
                        {
                            WeekFive.Text = "0.00";
                        }
                        if (WeekFive.Text == "0")
                        {
                            WeekFive.Text = "0.00";
                        }

                        TextBox StartMoth = (TextBox)item.FindControl("txtStartmonth") as TextBox;
                        if (WeekOne.Text != "0.00" && WeekTwo.Text == "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                        {
                            if (StartMoth.Text != "")
                            {
                                if (WeekOne.Text != StartMoth.Text)
                                {
                                    uscMsgBox1.AddMessage("Value Should be match with week Value", uscMsgBox.enmMessageType.Attention);
                                    break;
                                }
                                else
                                {
                                    update();
                                    Response.Redirect("SalesForecastList.aspx");
                                    uscMsgBox1.AddMessage("Recored Updated Successfully", uscMsgBox.enmMessageType.Success);
                                }
                            }
                        }
                        else if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                        {
                            if (StartMoth.Text != "")
                            {
                                decimal W1 = Convert.ToDecimal(WeekOne.Text);
                                decimal W2 = Convert.ToDecimal(WeekTwo.Text);
                                decimal M = Convert.ToDecimal(StartMoth.Text);
                                decimal Total = W1 + W2;
                                if (Total != M)
                                {
                                    uscMsgBox1.AddMessage("Value Should be match with week Value", uscMsgBox.enmMessageType.Attention);
                                    break;
                                }
                                else
                                {
                                    update();
                                    Response.Redirect("~/SalesForecastList.aspx");
                                    uscMsgBox1.AddMessage("Recored Updated Successfully", uscMsgBox.enmMessageType.Success);
                                }
                            }

                        }
                        else if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                        {
                            if (StartMoth.Text != "")
                            {
                                decimal W1 = Convert.ToDecimal(WeekOne.Text);
                                decimal W2 = Convert.ToDecimal(WeekTwo.Text);
                                decimal W3 = Convert.ToDecimal(WeekThree.Text);
                                decimal M = Convert.ToDecimal(StartMoth.Text);
                                decimal Total = W1 + W2 + W3;
                                if (Total != M)
                                {
                                    uscMsgBox1.AddMessage("Value Should be match with week Value", uscMsgBox.enmMessageType.Attention);
                                    break;
                                }
                                else
                                {
                                    update();
                                    Response.Redirect("SalesForecastList.aspx");
                                    uscMsgBox1.AddMessage("Recored Updated Successfully", uscMsgBox.enmMessageType.Success);
                                }
                            }

                        }
                        else if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text == "0.00")
                        {
                            if (StartMoth.Text != "")
                            {
                                decimal W1 = Convert.ToDecimal(WeekOne.Text);
                                decimal W2 = Convert.ToDecimal(WeekTwo.Text);
                                decimal W3 = Convert.ToDecimal(WeekThree.Text);
                                decimal W4 = Convert.ToDecimal(WeekFour.Text);
                                decimal M = Convert.ToDecimal(StartMoth.Text);
                                decimal Total = W1 + W2 + W3 + W4;
                                if (Total != M)
                                {
                                    uscMsgBox1.AddMessage("Value Should be match with week Value", uscMsgBox.enmMessageType.Attention);
                                    break;
                                }
                                else
                                {
                                    update();
                                    Response.Redirect("SalesForecastList.aspx");
                                    uscMsgBox1.AddMessage("Recored Updated Successfully", uscMsgBox.enmMessageType.Success);
                                }
                            }

                        }
                        else if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text != "0.00")
                        {
                            if (StartMoth.Text != "")
                            {
                                decimal W1 = Convert.ToDecimal(WeekOne.Text);
                                decimal W2 = Convert.ToDecimal(WeekTwo.Text);
                                decimal W3 = Convert.ToDecimal(WeekThree.Text);
                                decimal W4 = Convert.ToDecimal(WeekFour.Text);
                                decimal W5 = Convert.ToDecimal(WeekFive.Text);
                                decimal M = Convert.ToDecimal(StartMoth.Text);
                                decimal Total = W1 + W2 + W3 + W4 + W5;
                                if (Total != M)
                                {
                                    uscMsgBox1.AddMessage("Value Should be match with week Value", uscMsgBox.enmMessageType.Attention);
                                    break;
                                }
                                else
                                {
                                    update();
                                    Response.Redirect("SalesForecastList.aspx");
                                    uscMsgBox1.AddMessage("Recored Updated Successfully", uscMsgBox.enmMessageType.Success);
                                }
                            }

                        }
                    }
                }

            }

            else
            {

                DataSet WeekData = dataaccess.GetWeekData(hfTemplateID.Value.ToString());
                foreach (RepeaterItem item in rptForecast.Items)
                {
                    if (WeekData.Tables[0] != null && WeekData.Tables[0].Rows.Count > 0)
                    {
                        WeekOne = item.FindControl("txtWeekonequantity") as TextBox;
                        WeekTwo = item.FindControl("txtWeektwoquantity") as TextBox;
                        WeekThree = item.FindControl("txtWeekthreequantity") as TextBox;

                        WeekFour = item.FindControl("txtWeekfourquantity") as TextBox;

                        WeekFive = item.FindControl("txtWeekfivequnatity") as TextBox;
                        if (WeekOne.Text == "")
                        {
                            WeekOne.Text = "0.00";
                        }
                        if (WeekOne.Text == "0")
                        {
                            WeekOne.Text = "0.00";
                        }

                        if (WeekTwo.Text == "")
                        {
                            WeekTwo.Text = "0.00";
                        }
                        if (WeekTwo.Text == "0")
                        {
                            WeekTwo.Text = "0.00";
                        }

                        if (WeekThree.Text == "")
                        {
                            WeekThree.Text = "0.00";
                        }
                        if (WeekThree.Text == "0")
                        {
                            WeekThree.Text = "0.00";
                        }
                        if (WeekFour.Text == "")
                        {
                            WeekFour.Text = "0.00";
                        }
                        if (WeekFour.Text == "0")
                        {
                            WeekFour.Text = "0.00";
                        }
                        if (WeekFive.Text == "")
                        {
                            WeekFive.Text = "0.00";
                        }
                        if (WeekFive.Text == "0")
                        {
                            WeekFive.Text = "0.00";
                        }


                        TextBox StartMoth = (TextBox)item.FindControl("txtStartmonth") as TextBox;
                        if (WeekOne.Text != "0.00" && WeekTwo.Text == "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                        {
                            if (StartMoth.Text != "")
                            {
                                if (WeekOne.Text != StartMoth.Text)
                                {
                                    uscMsgBox1.AddMessage("Value Should be match with week Value", uscMsgBox.enmMessageType.Attention);
                                }
                                else
                                {
                                    save();
                                    Response.Redirect("SalesForecastList.aspx");
                                    uscMsgBox1.AddMessage("Recored Inserted Successfully", uscMsgBox.enmMessageType.Success);
                                }
                            }
                        }
                        else if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                        {
                            if (StartMoth.Text != "")
                            {
                                decimal W1 = Convert.ToDecimal(WeekOne.Text);
                                decimal W2 = Convert.ToDecimal(WeekTwo.Text);
                                decimal M = Convert.ToDecimal(StartMoth.Text);
                                decimal Total = W1 + W2;
                                if (Total != M)
                                {
                                    uscMsgBox1.AddMessage("Value Should be match with week Value", uscMsgBox.enmMessageType.Attention);
                                }
                                else
                                {
                                    save();
                                    Response.Redirect("SalesForecastList.aspx");
                                    uscMsgBox1.AddMessage("Recored Inserted Successfully", uscMsgBox.enmMessageType.Success);
                                }
                            }

                        }
                        else if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                        {
                            if (StartMoth.Text != "")
                            {
                                decimal W1 = Convert.ToDecimal(WeekOne.Text);
                                decimal W2 = Convert.ToDecimal(WeekTwo.Text);
                                decimal W3 = Convert.ToDecimal(WeekThree.Text);
                                decimal M = Convert.ToDecimal(StartMoth.Text);
                                decimal Total = W1 + W2 + W3;
                                if (Total != M)
                                {
                                    uscMsgBox1.AddMessage("Value Should be match with week Value", uscMsgBox.enmMessageType.Attention);
                                }
                                else
                                {
                                    save();
                                    Response.Redirect("SalesForecastList.aspx");
                                    uscMsgBox1.AddMessage("Recored Inserted Successfully", uscMsgBox.enmMessageType.Success);
                                }
                            }

                        }
                        else if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text == "0.00")
                        {
                            if (StartMoth.Text != "")
                            {
                                decimal W1 = Convert.ToDecimal(WeekOne.Text);
                                decimal W2 = Convert.ToDecimal(WeekTwo.Text);
                                decimal W3 = Convert.ToDecimal(WeekThree.Text);
                                decimal W4 = Convert.ToDecimal(WeekFour.Text);
                                decimal M = Convert.ToDecimal(StartMoth.Text);
                                decimal Total = W1 + W2 + W3 + W4;
                                if (Total != M)
                                {
                                    uscMsgBox1.AddMessage("Value Should be match with week Value", uscMsgBox.enmMessageType.Attention);
                                }
                                else
                                {
                                    save();
                                    Response.Redirect("SalesForecastList.aspx");
                                    uscMsgBox1.AddMessage("Recored Inserted Successfully", uscMsgBox.enmMessageType.Success);
                                }
                            }

                        }
                        else if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text != "0.00")
                        {
                            if (StartMoth.Text != "")
                            {
                                decimal W1 = Convert.ToDecimal(WeekOne.Text);
                                decimal W2 = Convert.ToDecimal(WeekTwo.Text);
                                decimal W3 = Convert.ToDecimal(WeekThree.Text);
                                decimal W4 = Convert.ToDecimal(WeekFour.Text);
                                decimal W5 = Convert.ToDecimal(WeekFive.Text);
                                decimal M = Convert.ToDecimal(StartMoth.Text);
                                decimal Total = W1 + W2 + W3 + W4 + W5;
                                if (Total != M)
                                {
                                    uscMsgBox1.AddMessage("Value Should be match with week Value", uscMsgBox.enmMessageType.Attention);
                                }
                                else
                                {
                                    save();
                                    Response.Redirect("SalesForecastList.aspx");
                                    uscMsgBox1.AddMessage("Recored Inserted Successfully", uscMsgBox.enmMessageType.Success);
                                }
                            }

                        }
                    }
                }

            }
        }


        public void save()
        {
            if (ddlDistributor.SelectedValue != null && ddlDistributor.SelectedValue != "0")
            {
                createForecastDTO.DistributorID = Convert.ToInt32(ddlDistributor.SelectedValue.ToString());
            }
            else
            {
                ddlDistributor.SelectedValue = "0";
            }


            if (ddlTemplateName.SelectedValue != null && ddlTemplateName.SelectedValue != "0")
            {
                createForecastDTO.ForeCastTemplateID = Convert.ToInt32(ddlTemplateName.SelectedValue.ToString());
            }
            else
            {
                ddlTemplateName.SelectedValue = "0";
            }

            createForecastDTO.UserID = Convert.ToInt32(Session["UserID"]);
            createForecastDTO.MonthNumberID = Convert.ToInt32(Session["startmonthid"]);
            createForecastDTO.BetweenMonthID = Convert.ToInt32(Session["betweenmonthid"]);
            createForecastDTO.EndMonthID = Convert.ToInt32(Session["endmonthid"]);
            createForecastDTO.DistributorForecastStatusID = 3;

            foreach (RepeaterItem item in rptForecast.Items)
            {
                TextBox txtStartmonth = (TextBox)item.FindControl(("txtStartmonth")) as TextBox;
                TextBox txtBetweenmonth = (TextBox)item.FindControl(("txtBetweenmonth")) as TextBox;
                TextBox txtEndmonth = (TextBox)item.FindControl(("txtEndmonth")) as TextBox;

                WeekOne = item.FindControl("txtWeekonequantity") as TextBox;
                WeekTwo = item.FindControl("txtWeektwoquantity") as TextBox;
                WeekThree = item.FindControl("txtWeekthreequantity") as TextBox;

                WeekFour = item.FindControl("txtWeekfourquantity") as TextBox;

                WeekFive = item.FindControl("txtWeekfivequnatity") as TextBox;

                Label lblStartmonthid = (Label)item.FindControl("lblStartmonthid") as Label;

                Label lblBetweenmonthid = (Label)item.FindControl("lblBetweenmonthid") as Label;

                Label lblEndmonthid = (Label)item.FindControl("lblEndmonthid") as Label;

                Label lblProductid = (Label)item.FindControl("lblProductid") as Label;

                if (WeekOne.Text == "")
                {
                    WeekOne.Text = "0.00";
                }
                if (WeekOne.Text == "0")
                {
                    WeekOne.Text = "0.00";
                }

                if (WeekTwo.Text == "")
                {
                    WeekTwo.Text = "0.00";
                }
                if (WeekTwo.Text == "0")
                {
                    WeekTwo.Text = "0.00";
                }

                if (WeekThree.Text == "")
                {
                    WeekThree.Text = "0.00";
                }
                if (WeekThree.Text == "0")
                {
                    WeekThree.Text = "0.00";
                }
                if (WeekFour.Text == "")
                {
                    WeekFour.Text = "0.00";
                }
                if (WeekFour.Text == "0")
                {
                    WeekFour.Text = "0.00";
                }
                if (WeekFive.Text == "")
                {
                    WeekFive.Text = "0.00";
                }
                if (WeekFive.Text == "0")
                {
                    WeekFive.Text = "0.00";
                }

                if ((txtStartmonth.Text != "") && (txtBetweenmonth.Text != "") && (txtEndmonth.Text != ""))
                {
                    createForecastDTO.Quantity = txtStartmonth.Text;
                    createForecastDTO.BetweenMonthQuantity = txtBetweenmonth.Text;
                    createForecastDTO.EndMonthQuantity = txtEndmonth.Text;
                    createForecastDTO.ItemID = Convert.ToInt32(lblProductid.Text);
                    DataSet ds1 = dataaccess.InsertSalesForeCast(createForecastDTO);
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text != "0.00")
                    {
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text == "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {
                        WeekTwo.Text = "0.00";
                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text == "0.00")
                    {


                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }


                }

                if ((txtStartmonth.Text != "") && (txtBetweenmonth.Text == "") && (txtEndmonth.Text == ""))
                {
                    txtBetweenmonth.Text = "0";
                    txtEndmonth.Text = "0";
                    createForecastDTO.Quantity = txtStartmonth.Text;
                    createForecastDTO.BetweenMonthQuantity = txtBetweenmonth.Text;
                    createForecastDTO.EndMonthQuantity = txtEndmonth.Text;
                    createForecastDTO.ItemID = Convert.ToInt32(lblProductid.Text);
                    DataSet ds1 = dataaccess.InsertSalesForeCast(createForecastDTO);

                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text != "0.00")
                    {
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text == "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {
                        WeekTwo.Text = "0.00";
                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text == "0.00")
                    {


                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                }


                if ((txtStartmonth.Text != "") && (txtBetweenmonth.Text != "") && (txtEndmonth.Text == ""))
                {
                    txtEndmonth.Text = "0";
                    createForecastDTO.Quantity = txtStartmonth.Text;
                    createForecastDTO.BetweenMonthQuantity = txtBetweenmonth.Text;
                    createForecastDTO.EndMonthQuantity = txtEndmonth.Text;
                    createForecastDTO.ItemID = Convert.ToInt32(lblProductid.Text);
                    DataSet ds1 = dataaccess.InsertSalesForeCast(createForecastDTO);

                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text != "0.00")
                    {
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text == "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {
                        WeekTwo.Text = "0.00";
                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text == "0.00")
                    {


                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                }


                if ((txtStartmonth.Text == "") && (txtBetweenmonth.Text == "") && (txtEndmonth.Text != ""))
                {
                    txtStartmonth.Text = "0";
                    txtBetweenmonth.Text = "0";
                    createForecastDTO.Quantity = txtStartmonth.Text;
                    createForecastDTO.BetweenMonthQuantity = txtBetweenmonth.Text;
                    createForecastDTO.EndMonthQuantity = txtEndmonth.Text;
                    createForecastDTO.ItemID = Convert.ToInt32(lblProductid.Text);
                    DataSet ds1 = dataaccess.InsertSalesForeCast(createForecastDTO);

                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text != "0.00")
                    {
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text == "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {
                        WeekTwo.Text = "0.00";
                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text == "0.00")
                    {


                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                }


                if ((txtStartmonth.Text == "") && (txtBetweenmonth.Text != "") && (txtEndmonth.Text != ""))
                {
                    txtStartmonth.Text = "0";
                    createForecastDTO.Quantity = txtStartmonth.Text;
                    createForecastDTO.BetweenMonthQuantity = txtBetweenmonth.Text;
                    createForecastDTO.EndMonthQuantity = txtEndmonth.Text;
                    createForecastDTO.ItemID = Convert.ToInt32(lblProductid.Text);
                    DataSet ds1 = dataaccess.InsertSalesForeCast(createForecastDTO);

                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text != "0.00")
                    {
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text == "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {
                        WeekTwo.Text = "0.00";
                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text == "0.00")
                    {


                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                }



                if ((txtStartmonth.Text == "") && (txtBetweenmonth.Text != "") && (txtEndmonth.Text == ""))
                {
                    txtStartmonth.Text = "0";
                    txtEndmonth.Text = "0";
                    createForecastDTO.Quantity = txtStartmonth.Text;
                    createForecastDTO.BetweenMonthQuantity = txtBetweenmonth.Text;
                    createForecastDTO.EndMonthQuantity = txtEndmonth.Text;
                    createForecastDTO.ItemID = Convert.ToInt32(lblProductid.Text);
                    DataSet ds1 = dataaccess.InsertSalesForeCast(createForecastDTO);

                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text != "0.00")
                    {
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text == "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {
                        WeekTwo.Text = "0.00";
                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text == "0.00")
                    {


                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                }

                if ((txtStartmonth.Text != "") && (txtBetweenmonth.Text == "") && (txtEndmonth.Text != ""))
                {
                    txtBetweenmonth.Text = "0";
                    createForecastDTO.Quantity = txtStartmonth.Text;
                    createForecastDTO.BetweenMonthQuantity = txtBetweenmonth.Text;
                    createForecastDTO.EndMonthQuantity = txtEndmonth.Text;
                    createForecastDTO.ItemID = Convert.ToInt32(lblProductid.Text);
                    DataSet ds1 = dataaccess.InsertSalesForeCast(createForecastDTO);

                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text != "0.00")
                    {
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text == "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {
                        WeekTwo.Text = "0.00";
                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text == "0.00")
                    {


                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.InsertForecastWeekwise(createForecastDTO);

                    }
                }





            }


            //DataSet ds = dataaccess.GetUpdateStatus(ddlTemplateName.SelectedValue.ToString());
        }


        public void update()
        {


            if (ddlDistributor.SelectedValue != null && ddlDistributor.SelectedValue != "0" && ddlDistributor.SelectedValue != "")
            {
                createForecastDTO.DistributorID = Convert.ToInt32(ddlDistributor.SelectedValue.ToString());
            }
            else
            {
                ddlDistributor.SelectedValue = "0";
            }


            if (ddlTemplateName.SelectedValue != null && ddlTemplateName.SelectedValue != "0")
            {
                createForecastDTO.ForeCastTemplateID = Convert.ToInt32(ddlTemplateName.SelectedValue.ToString());
            }
            else
            {
                ddlTemplateName.SelectedValue = "0";
            }


            if (ddlStatus.SelectedValue != null && ddlStatus.SelectedValue != "0")
            {
                createForecastDTO.DistributorForecastStatusID = Convert.ToInt32(ddlStatus.SelectedValue.ToString());
            }
            else
            {
                ddlStatus.SelectedValue = "0";
            }

            createForecastDTO.UserID = Convert.ToInt32(Session["UserID"]);
            createForecastDTO.MonthNumberID = Convert.ToInt32(Session["startmonthid"]);
            createForecastDTO.BetweenMonthID = Convert.ToInt32(Session["betweenmonthid"]);
            createForecastDTO.EndMonthID = Convert.ToInt32(Session["endmonthid"]);

            foreach (RepeaterItem item in rptForecast.Items)
            {
                TextBox txtStartmonth = (TextBox)item.FindControl(("txtStartmonth")) as TextBox;
                TextBox txtBetweenmonth = (TextBox)item.FindControl(("txtBetweenmonth")) as TextBox;
                TextBox txtEndmonth = (TextBox)item.FindControl(("txtEndmonth")) as TextBox;

                WeekOne = item.FindControl("txtWeekonequantity") as TextBox;
                WeekTwo = item.FindControl("txtWeektwoquantity") as TextBox;
                WeekThree = item.FindControl("txtWeekthreequantity") as TextBox;

                WeekFour = item.FindControl("txtWeekfourquantity") as TextBox;

                WeekFive = item.FindControl("txtWeekfivequnatity") as TextBox;

                Label lblStartmonthid = (Label)item.FindControl("lblStartmonthid") as Label;

                Label lblBetweenmonthid = (Label)item.FindControl("lblBetweenmonthid") as Label;

                Label lblEndmonthid = (Label)item.FindControl("lblEndmonthid") as Label;

                Label lblProductid = (Label)item.FindControl("lblProductid") as Label;

                if (WeekOne.Text == "")
                {
                    WeekOne.Text = "0.00";
                }
                if (WeekOne.Text == "0")
                {
                    WeekOne.Text = "0.00";
                }

                if (WeekTwo.Text == "")
                {
                    WeekTwo.Text = "0.00";
                }
                if (WeekTwo.Text == "0")
                {
                    WeekTwo.Text = "0.00";
                }

                if (WeekThree.Text == "")
                {
                    WeekThree.Text = "0.00";
                }
                if (WeekThree.Text == "0")
                {
                    WeekThree.Text = "0.00";
                }
                if (WeekFour.Text == "")
                {
                    WeekFour.Text = "0.00";
                }
                if (WeekFour.Text == "0")
                {
                    WeekFour.Text = "0.00";
                }
                if (WeekFive.Text == "")
                {
                    WeekFive.Text = "0.00";
                }
                if (WeekFive.Text == "0")
                {
                    WeekFive.Text = "0.00";
                }

                if ((txtStartmonth.Text != "" || txtStartmonth.Text == "0") && (txtBetweenmonth.Text != "" || txtBetweenmonth.Text == "0") && (txtEndmonth.Text != "" || txtEndmonth.Text == "0"))
                {
                    createForecastDTO.Quantity = txtStartmonth.Text;
                    createForecastDTO.BetweenMonthQuantity = txtBetweenmonth.Text;
                    createForecastDTO.EndMonthQuantity = txtEndmonth.Text;
                    createForecastDTO.ItemID = Convert.ToInt32(lblProductid.Text);
                    DataSet ds1 = dataaccess.UpdateSalesForeCast(createForecastDTO);

                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text != "0.00")
                    {
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text == "0.00" && WeekThree.Text == "" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {
                        WeekTwo.Text = "0.00";
                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text == "0.00")
                    {


                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                }

                if ((txtStartmonth.Text != "" || txtStartmonth.Text == "0") && (txtBetweenmonth.Text == "" || txtBetweenmonth.Text == "0") && (txtEndmonth.Text == "" || txtEndmonth.Text == "0"))
                {
                    txtBetweenmonth.Text = "0";
                    txtEndmonth.Text = "0";
                    createForecastDTO.Quantity = txtStartmonth.Text;
                    createForecastDTO.BetweenMonthQuantity = txtBetweenmonth.Text;
                    createForecastDTO.EndMonthQuantity = txtEndmonth.Text;
                    createForecastDTO.ItemID = Convert.ToInt32(lblProductid.Text);
                    DataSet ds1 = dataaccess.UpdateSalesForeCast(createForecastDTO);

                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text != "0.00")
                    {
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text == "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {
                        WeekTwo.Text = "0.00";
                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text == "0.00")
                    {


                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                }


                if ((txtStartmonth.Text != "" || txtStartmonth.Text == "0") && (txtBetweenmonth.Text != "" || txtBetweenmonth.Text == "0") && (txtEndmonth.Text == "" || txtEndmonth.Text == "0"))
                {
                    txtEndmonth.Text = "0";
                    createForecastDTO.Quantity = txtStartmonth.Text;
                    createForecastDTO.BetweenMonthQuantity = txtBetweenmonth.Text;
                    createForecastDTO.EndMonthQuantity = txtEndmonth.Text;
                    createForecastDTO.ItemID = Convert.ToInt32(lblProductid.Text);
                    DataSet ds1 = dataaccess.UpdateSalesForeCast(createForecastDTO);

                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text != "0.00")
                    {
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text == "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {
                        WeekTwo.Text = "0.00";
                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text == "0.00")
                    {


                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                }


                if ((txtStartmonth.Text == "" || txtStartmonth.Text == "0") && (txtBetweenmonth.Text == "" || txtBetweenmonth.Text == "0") && (txtEndmonth.Text != "" || txtEndmonth.Text == "0"))
                {
                    txtStartmonth.Text = "0";
                    txtBetweenmonth.Text = "0";
                    createForecastDTO.Quantity = txtStartmonth.Text;
                    createForecastDTO.BetweenMonthQuantity = txtBetweenmonth.Text;
                    createForecastDTO.EndMonthQuantity = txtEndmonth.Text;
                    createForecastDTO.ItemID = Convert.ToInt32(lblProductid.Text);
                    DataSet ds1 = dataaccess.UpdateSalesForeCast(createForecastDTO);

                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text != "0.00")
                    {
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text == "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {
                        WeekTwo.Text = "0.00";
                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text == "0.00")
                    {


                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                }


                if ((txtStartmonth.Text == "" || txtStartmonth.Text == "0") && (txtBetweenmonth.Text != "" || txtBetweenmonth.Text == "0") && (txtEndmonth.Text != "" || txtEndmonth.Text == "0"))
                {
                    txtStartmonth.Text = "0";
                    createForecastDTO.Quantity = txtStartmonth.Text;
                    createForecastDTO.BetweenMonthQuantity = txtBetweenmonth.Text;
                    createForecastDTO.EndMonthQuantity = txtEndmonth.Text;
                    createForecastDTO.ItemID = Convert.ToInt32(lblProductid.Text);
                    DataSet ds1 = dataaccess.UpdateSalesForeCast(createForecastDTO);

                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text != "0.00")
                    {
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text == "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {
                        WeekTwo.Text = "0.00";
                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text == "0.00")
                    {


                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                }


                if ((txtStartmonth.Text == "" || txtStartmonth.Text == "0") && (txtBetweenmonth.Text != "" || txtBetweenmonth.Text == "0") && (txtEndmonth.Text == "" || txtEndmonth.Text == "0"))
                {
                    txtStartmonth.Text = "0";
                    txtEndmonth.Text = "0";
                    createForecastDTO.Quantity = txtStartmonth.Text;
                    createForecastDTO.BetweenMonthQuantity = txtBetweenmonth.Text;
                    createForecastDTO.EndMonthQuantity = txtEndmonth.Text;
                    createForecastDTO.ItemID = Convert.ToInt32(lblProductid.Text);
                    DataSet ds1 = dataaccess.UpdateSalesForeCast(createForecastDTO);

                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text != "0.00")
                    {
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text == "0.00" && WeekThree.Text == "" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {
                        WeekTwo.Text = "0.00";
                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text == "0.00")
                    {


                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                }

                if ((txtStartmonth.Text != "" || txtStartmonth.Text == "0") && (txtBetweenmonth.Text == "" || txtBetweenmonth.Text == "0") && (txtEndmonth.Text != "" || txtEndmonth.Text == "0"))
                {
                    txtBetweenmonth.Text = "0";
                    createForecastDTO.Quantity = txtStartmonth.Text;
                    createForecastDTO.BetweenMonthQuantity = txtBetweenmonth.Text;
                    createForecastDTO.EndMonthQuantity = txtEndmonth.Text;
                    createForecastDTO.ItemID = Convert.ToInt32(lblProductid.Text);
                    DataSet ds1 = dataaccess.UpdateSalesForeCast(createForecastDTO);

                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text != "0.00")
                    {
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text == "0.00" && WeekThree.Text == "" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {
                        WeekTwo.Text = "0.00";
                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text == "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekThree.Text = "0.00";
                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text == "0.00" && WeekFive.Text == "0.00")
                    {

                        WeekFour.Text = "0.00";
                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                    if (WeekOne.Text != "0.00" && WeekTwo.Text != "0.00" && WeekThree.Text != "0.00" && WeekFour.Text != "0.00" && WeekFive.Text == "0.00")
                    {


                        WeekFive.Text = "0.00";
                        createForecastDTO.WOne = Convert.ToDecimal(WeekOne.Text);
                        createForecastDTO.WTwo = Convert.ToDecimal(WeekTwo.Text);
                        createForecastDTO.WThree = Convert.ToDecimal(WeekThree.Text);
                        createForecastDTO.WFour = Convert.ToDecimal(WeekFour.Text);
                        createForecastDTO.WFive = Convert.ToDecimal(WeekFive.Text);
                        DataSet ds2 = dataaccess.UpdateForecastWeekwise(createForecastDTO);

                    }
                }


            }
            if (ddlStatus.SelectedValue.ToString() == "4" || ddlStatus.SelectedValue.ToString() == "1002")
            {

                ExportFunction("attachment;filename= BasicPrice" + "_" + ISO_Date() + ".xlsx", "application /vnd.ms-excel");


            }
        }

        private string SendEmailUsingGmail(string SalesOfficeName, string fileInfo)
        {
            try
            {

                string AppLocation = "";
                string filePath = fileInfo;
                //var fileInfo = new FileInfo(Path.GetTempPath() + "\\" + "BasicPrice" + "_" + ISO_Date() + ".xlsx");
                // AppLocation = System.IO.Path.GetDirectoryName(filePath);
                //  AppLocation = AppLocation.Replace("file:\\", "");
                string file = filePath;
                MailMessage Msg = new MailMessage();
                // Sender e-mail address.
                Msg.From = new MailAddress("Enterprise.Reporting@morde.com","www.morde.net");
               
                // Recipient e-mail address.
                //Msg.To.Add(txtEmailID.Text);
                Msg.To.Add("sdeshpande000@gmail.com");
                Msg.To.Add("atul.p@copiacs.com");
                //Msg.To.Add("harshu2012@gmail.com");
                Msg.Subject = "Sales Resubmit Fore Cast";
                Msg.Body = " Dealer Name : " + ddlDistributor.SelectedItem.ToString() + "  Template Name :  " + ddlTemplateName.SelectedItem.ToString() + " ";
                System.Net.Mail.Attachment attachment;
                attachment = new System.Net.Mail.Attachment(file);
                Msg.Attachments.Add(attachment);
                Msg.Subject = "Template Details ";
                // your remote SMTP server IP.
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp.gmail.com";
                smtp.Port = 587;
                //smtp.Credentials = new System.Net.NetworkCredential("lmstiplapps.2016@gmail.com ", "tipl@2016");//tiplapps@lms_2016
                smtp.Credentials = new System.Net.NetworkCredential("Enterprise.Reporting@morde.com", "jsfoftipafafuoep");
                smtp.EnableSsl = true;
                smtp.Send(Msg);
                smtp.Dispose();
                Msg = null;
                return SalesOfficeName;
            }
            catch (Exception ex)
            {
                throw (ex);
            }

        }

        private void ExportFunction(string header, string contentType)
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];


            FillDistributorName(Session["DealerID"].ToString());
            Label lblProductid = new Label();
            lblProductid.Text = "Test";

            hfTemplateID.Value = ddlTemplateName.SelectedValue.ToString();

            if (ddlDistributor.SelectedValue != null && ddlDistributor.SelectedValue != "0")
            {
                createForecastDTO.DistributorID = Convert.ToInt32(ddlDistributor.SelectedValue.ToString());
            }
            else
            {
                ddlDistributor.SelectedValue = "0";
            }


            if (ddlTemplateName.SelectedValue != null && ddlTemplateName.SelectedValue != "0")
            {
                createForecastDTO.ForeCastTemplateID = Convert.ToInt32(ddlTemplateName.SelectedValue.ToString());
            }
            else
            {
                ddlTemplateName.SelectedValue = "0";
            }

            // createForecastDTO.ItemID = Convert.ToInt32(lblProductid.Text);

            int templateid = Convert.ToInt32(Request.QueryString["TemplateID"]);

            // Convert.ToInt32(lblProductid.Text), ddlFromMonth.SelectedValue, Convert.ToInt32(Session["StartmonthID"]), Convert.ToInt32(ddlFromYear.SelectedValue), Convert.ToInt32(ddlToYear.SelectedValue), Convert.ToInt32(Session["DealerID"]), Convert.ToInt32(Session["BetweenmonthID"]), Convert.ToInt32(Session["EndmonthID"])



            DataSet ds = dataaccess.GetExcelData(ddlDistributor.SelectedValue, createForecastDTO, ddlFromMonth.SelectedValue, Convert.ToInt32(Session["StartmonthID"]), Convert.ToInt32(ddlFromYear.SelectedValue), Convert.ToInt32(ddlToYear.SelectedValue), Convert.ToInt32(Session["BetweenmonthID"]), Convert.ToInt32(Session["EndmonthID"]), templateid);

            if (Common.IsValidDataSet(ds))
            {
                DownloadToExcel(ds, "BasicPrice" + DateTime.Now);
            }


        }
        private void DownloadToExcel(DataSet ds, string Worksheet)
        {
            if (Common.IsValidDataSet(ds))
            {
                // var fileInfo = new FileInfo(Path.GetTempPath() + "\\" + "BasicPrice" + "_" + ISO_Date() + ".xlsx");
                string strFilename = "SalesForeCast_" + DateTime.Now.ToString("dd-MM-yyyy_hh-mm-ss") + ".xls";
                var fileInfo = new FileInfo(HostingEnvironment.MapPath("~/userexports").ToString() + "\\" + strFilename);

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
                        //Add a new worksheet to workbook with the Datatable name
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

                //Response.Clear();
                ////  Response.ContentType = "application/vnd.ms-excel";
                //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                //Response.AddHeader("Content-Disposition", "attachment; filename=" + fileInfo.Name);
                //Response.WriteFile(fileInfo.FullName);
                //Response.Flush();


                string SalesOfficeName = "Department Name";
                string Path = Convert.ToString(fileInfo);
                string Mail = SendEmailUsingGmail(SalesOfficeName, Path);
                if (fileInfo.Exists)
                {
                    fileInfo.Delete();

                }


            }
            else
            {
                // ClientScript.RegisterStartupScript(this.GetType(), "script", "alert('No Data Found');", true);
            }
        }
        static String ISO_Date()
        {
            return DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff");
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("SalesForecastList.aspx");
        }
    }
}