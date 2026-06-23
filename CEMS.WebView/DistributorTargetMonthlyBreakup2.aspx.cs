using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DataAccess;
using System.Configuration;
using CEMS.DTO;
using System.Data.SqlClient;

namespace CEMS.WebView
{
    public partial class DistributorTargetMonthlyBreakup2 : System.Web.UI.Page
    {

        DistributorTargetMonthlyBreakupDataAccess dataaccess = new DistributorTargetMonthlyBreakupDataAccess();
        DistributorTargetDataAccess distributorTargetDataAccess = new DistributorTargetDataAccess();
        DistributorMonthlyBreakupDto distributorMonthlyBreakupDto = new DistributorMonthlyBreakupDto();
        CreateNationalTargetDto createNationalTargetDto = new CreateNationalTargetDto();
        CreateNationalTargetDataAccess createNationalTargetDataAccess = new CreateNationalTargetDataAccess();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                SetData();
                string dealerid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                Session["dealerid"] = dealerid;


                var HeaderId = Convert.ToInt32(Request.QueryString["ID"]);
                Session["QueryString"] = HeaderId.ToString();

                txtId.Text = Request.QueryString["Id"].ToString();
                if (HeaderId > 0)
                {
                    FillTargetName();
                    SetData(HeaderId);

                }
            }
        }

        private void FillMonth()
        {

            DataSet ds = createNationalTargetDataAccess.GetMonth();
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

            ddlFromMonth.Items.Insert(0, new ListItem("Select", "0"));

        }


        private void FillMonth1()
        {

            DataSet ds = createNationalTargetDataAccess.GetMonth();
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

            ddlToMonth.Items.Insert(0, new ListItem("Select", "0"));

        }

        private void SetData(int id)
        {
            FillYear2();
            FillYear1();
            FillTargetName();
            FillMonth();
            FillMonth1();

            var Id1 = Convert.ToInt32(Request.QueryString["id"]);
            txtId.Text = Request.QueryString["id"].ToString();

            DataSet ds = dataaccess.SetData(id);



            txtId.Text = ds.Tables[0].Rows[0]["ID"].ToString();

            try
            {

                ddlTargetName.SelectedValue = ds.Tables[0].Rows[0]["TargetID"].ToString();

            }
            catch
            {

            }


            try
            {

                ddlFromYear.SelectedValue = ds.Tables[0].Rows[0]["FromYearID"].ToString();
            }
            catch (Exception)
            {

                throw;
            }


            try
            {
                ddlToYear.SelectedValue = ds.Tables[0].Rows[0]["ToYearID"].ToString();
            }
            catch (Exception)
            {

                throw;
            }



            try
            {
                ddlLevel.SelectedValue = ds.Tables[0].Rows[0]["LevelID"].ToString();
            }
            catch (Exception)
            {

                throw;
            }

            try
            {

                ddlFromMonth.SelectedValue = ds.Tables[0].Rows[0]["FromMonthID"].ToString();

            }
            catch
            {

            }

            try
            {

                ddlToMonth.SelectedValue = ds.Tables[0].Rows[0]["ToMonthID"].ToString();
            }
            catch
            {

            }
            FillGridNew();

        }



        private void SetData()
        {
            FillTargetName();
            FillLevel();
            FillMonth();
            FillMonth1();
            FillYear2();
            FillYear1();

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Distribute Target - Monthly BreakUp";
        }

        private void FillYear1()
        {

            DataSet ds = dataaccess.Get_Year1();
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


        private void FillYear2()
        {

            DataSet ds = dataaccess.Get_Year2();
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


        private void FillTargetName()
        {

            DataSet ds = dataaccess.Get_TargetName();
            if (Common.IsValidDataSet(ds))
            {
                ddlTargetName.DataSource = ds;
                ddlTargetName.DataTextField = "TargetName";
                ddlTargetName.DataValueField = "ID";
                // Session["ID"] = ds.Tables[0].Rows[0]["ID"].ToString();
                ddlTargetName.DataBind();
            }
            else
            {
                ddlTargetName.DataSource = null;
                ddlTargetName.DataBind();
            }


        }


        private void FillLevel()
        {

            DataSet ds = distributorTargetDataAccess.Get_Level();

            if (Common.IsValidDataSet(ds))
            {
                ddlLevel.DataSource = ds;
                ddlLevel.DataTextField = "Levelname";
                ddlLevel.DataValueField = "ID";
                ddlLevel.DataBind();
            }
            else
            {
                ddlLevel.DataSource = null;
                ddlLevel.DataBind();
            }
        }

        protected void ddlTargetName_SelectedIndexChanged(object sender, EventArgs e)
        {
            hfTarget.Value = ddlTargetName.SelectedValue.ToString();

            FillYear2();
            FillYear1();
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@operation", "GetData");
            parameter[1] = new SqlParameter("@ID", hfTarget.Value);
            dsDetails = DBConnection.ExecuteDataSetSPDB("pro_cems_GetTargetName_DistributorTargetMonthlyBreakup", parameter);

            ddlFromYear.SelectedValue = dsDetails.Tables[0].Rows[0]["YearID"].ToString();
            ddlToYear.SelectedValue = dsDetails.Tables[1].Rows[0]["YearID"].ToString();
            ddlFromMonth.SelectedValue = dsDetails.Tables[2].Rows[0]["ID"].ToString();
            ddlToMonth.SelectedValue = dsDetails.Tables[3].Rows[0]["ID"].ToString();

            string Yearid = ddlToYear.SelectedItem.Text.ToString();

            DataSet ds1 = dataaccess.GetPreviousTwoYearAndCurrentYear(Yearid);
            if (ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
            {
                string PreYear1id = ds1.Tables[0].Rows[2]["YearID"].ToString();
                string PreYear2id = ds1.Tables[0].Rows[1]["YearID"].ToString();
                string CurrentYearid = ds1.Tables[0].Rows[0]["YearID"].ToString();

                Session["PreYear1Id"] = PreYear1id;
                Session["PreYear2Id"] = PreYear2id;
                Session["CurrentYearId"] = CurrentYearid;

                string PreYearName1 = ds1.Tables[0].Rows[2]["Year"].ToString();
                string PreYearName2 = ds1.Tables[0].Rows[1]["Year"].ToString();
                string Currentyearname = ds1.Tables[0].Rows[0]["Year"].ToString();

                Session["PreYearName1"] = PreYearName1;
                Session["PreYearName2"] = PreYearName2;
                Session["CurrentYearName"] = Currentyearname;
            }

            //string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
            //hfCurrentyearid.Value = ddlToYear.SelectedValue.ToString();

            //hfDealerID.Value = DealerID;
            //Session["Currentyearid"] = hfCurrentyearid.Value;
        }


        private void FillGrid(string DealerID, string Currentyearid)
        {
            DataSet ds = dataaccess.GetGridData(DealerID, Currentyearid);
            if (Common.IsValidDataSet(ds))
            {
                rptDistributorTargetMonthlyBreakup.DataSource = ds;
                rptDistributorTargetMonthlyBreakup.DataBind();

            }
            else
            {
                rptDistributorTargetMonthlyBreakup.DataSource = null;
                rptDistributorTargetMonthlyBreakup.DataBind();
            }
        }


        private void FillGridNew()
        {
            hfTarget.Value = ddlTargetName.SelectedValue.ToString();

            FillYear2();
            FillYear1();
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@operation", "GetData");
            parameter[1] = new SqlParameter("@ID", hfTarget.Value);
            dsDetails = DBConnection.ExecuteDataSetSPDB("pro_cems_GetTargetName_DistributorTargetMonthlyBreakup", parameter);

            ddlFromYear.SelectedValue = dsDetails.Tables[0].Rows[0]["YearID"].ToString();
            ddlToYear.SelectedValue = dsDetails.Tables[1].Rows[0]["YearID"].ToString();
            string Yearid = ddlFromYear.SelectedItem.Text.ToString();

            DataSet ds1 = dataaccess.GetPreviousTwoYearAndCurrentYear(Yearid);
            if (ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
            {
                string PreYear1id = ds1.Tables[0].Rows[2]["YearID"].ToString();
                string PreYear2id = ds1.Tables[0].Rows[1]["YearID"].ToString();
                string CurrentYearid = ds1.Tables[0].Rows[0]["YearID"].ToString();

                Session["PreYear1Id"] = PreYear1id;
                Session["PreYear2Id"] = PreYear2id;
                Session["CurrentYearId"] = CurrentYearid;

                string PreYearName1 = ds1.Tables[0].Rows[2]["Year"].ToString();
                string PreYearName2 = ds1.Tables[0].Rows[1]["Year"].ToString();
                string Currentyearname = ds1.Tables[0].Rows[0]["Year"].ToString();

                Session["PreYearName1"] = PreYearName1;
                Session["PreYearName2"] = PreYearName2;
                Session["CurrentYearName"] = Currentyearname;


                // DataSet ds = dataaccess.GetGridData1(Session["dealerid"].ToString(), Session["PreYear1Id"].ToString(), Session["PreYear2Id"].ToString(), Session["CurrentYearId"].ToString(), ddlTargetName.SelectedValue.ToString());

                DataSet ds = dataaccess.Get_Fillgrid(ddlTargetName.SelectedValue);
                if (Common.IsValidDataSet(ds))
                {
                    rptDistributorTargetMonthlyBreakup.DataSource = ds;
                    rptDistributorTargetMonthlyBreakup.DataBind();
                    Session["Dataset"] = ds;
                }
                else
                {
                    rptDistributorTargetMonthlyBreakup.DataSource = null;
                    rptDistributorTargetMonthlyBreakup.DataBind();
                }
            }
        }
        protected void txtJanTonns_TextChanged(object sender, EventArgs e)
        {
            int MRP = 0;
            TextBox tb1 = ((TextBox)(sender));
            RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
            Label lblItemID = (Label)rp1.FindControl("lblItemID");
            Label lblJanRevenue = (Label)rp1.FindControl("lblJanRevenue");
            TextBox txtJanTonns = (TextBox)rp1.FindControl("txtJanTonns");

            int DealerStateID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"]);
            if (DealerStateID == 6)
            {
                distributorMonthlyBreakupDto.StateID = 6;
            }

            else
            {
                distributorMonthlyBreakupDto.StateID = 99;
            }
            distributorMonthlyBreakupDto.ItemID = Convert.ToInt32(lblItemID.Text);
            DataSet ds = dataaccess.GetMRP(distributorMonthlyBreakupDto);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
            }

            decimal a = Convert.ToInt32(txtJanTonns.Text) * MRP;
            lblJanRevenue.Text = a.ToString();

        }


        protected void txtFebTonns_TextChanged(object sender, EventArgs e)
        {

            int MRP = 0;
            TextBox tb1 = ((TextBox)(sender));
            RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
            Label lblItemID = (Label)rp1.FindControl("lblItemID");
            Label lblFebRevenue = (Label)rp1.FindControl("lblFebRevenue");
            TextBox txtFebTonns = (TextBox)rp1.FindControl("txtFebTonns");

            int DealerStateID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"]);
            if (DealerStateID == 6)
            {
                distributorMonthlyBreakupDto.StateID = 6;
            }

            else
            {
                distributorMonthlyBreakupDto.StateID = 99;
            }
            distributorMonthlyBreakupDto.ItemID = Convert.ToInt32(lblItemID.Text);
            DataSet ds = dataaccess.GetMRP(distributorMonthlyBreakupDto);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
            }

            decimal a = Convert.ToInt32(txtFebTonns.Text) * MRP;
            lblFebRevenue.Text = a.ToString();
            //up1.Update();
        }

        protected void txtMarTonns_TextChanged(object sender, EventArgs e)
        {
            int MRP = 0;
            TextBox tb1 = ((TextBox)(sender));
            RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
            Label lblItemID = (Label)rp1.FindControl("lblItemID");
            Label lblMarRevenue = (Label)rp1.FindControl("lblMarRevenue");
            TextBox txtMarTonns = (TextBox)rp1.FindControl("txtMarTonns");

            int DealerStateID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"]);
            if (DealerStateID == 6)
            {
                distributorMonthlyBreakupDto.StateID = 6;
            }

            else
            {
                distributorMonthlyBreakupDto.StateID = 99;
            }
            distributorMonthlyBreakupDto.ItemID = Convert.ToInt32(lblItemID.Text);
            DataSet ds = dataaccess.GetMRP(distributorMonthlyBreakupDto);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
            }

            decimal a = Convert.ToInt32(txtMarTonns.Text) * MRP;
            lblMarRevenue.Text = a.ToString();

        }

        protected void txtAprilTonns_TextChanged(object sender, EventArgs e)
        {
            int MRP = 0;
            TextBox tb1 = ((TextBox)(sender));
            RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
            Label lblItemID = (Label)rp1.FindControl("lblItemID");
            Label lblAprilRevenue = (Label)rp1.FindControl("lblAprilRevenue");
            TextBox txtAprilTonns = (TextBox)rp1.FindControl("txtAprilTonns");

            int DealerStateID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"]);
            if (DealerStateID == 6)
            {
                distributorMonthlyBreakupDto.StateID = 6;
            }

            else
            {
                distributorMonthlyBreakupDto.StateID = 99;
            }
            distributorMonthlyBreakupDto.ItemID = Convert.ToInt32(lblItemID.Text);
            DataSet ds = dataaccess.GetMRP(distributorMonthlyBreakupDto);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
            }

            decimal a = Convert.ToInt32(txtAprilTonns.Text) * MRP;
            lblAprilRevenue.Text = a.ToString();

        }

        protected void txtMayTonns_TextChanged(object sender, EventArgs e)
        {
            int MRP = 0;
            TextBox tb1 = ((TextBox)(sender));
            RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
            Label lblItemID = (Label)rp1.FindControl("lblItemID");
            Label lblMayRevenue = (Label)rp1.FindControl("lblMayRevenue");
            TextBox txtMayTonns = (TextBox)rp1.FindControl("txtMayTonns");

            int DealerStateID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"]);
            if (DealerStateID == 6)
            {
                distributorMonthlyBreakupDto.StateID = 6;
            }

            else
            {
                distributorMonthlyBreakupDto.StateID = 99;
            }
            distributorMonthlyBreakupDto.ItemID = Convert.ToInt32(lblItemID.Text);
            DataSet ds = dataaccess.GetMRP(distributorMonthlyBreakupDto);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
            }

            decimal a = Convert.ToInt32(txtMayTonns.Text) * MRP;
            lblMayRevenue.Text = a.ToString();

        }

        protected void txtJuneTonns_TextChanged(object sender, EventArgs e)
        {
            int MRP = 0;
            TextBox tb1 = ((TextBox)(sender));
            RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
            Label lblItemID = (Label)rp1.FindControl("lblItemID");
            Label lblJuneRevenue = (Label)rp1.FindControl("lblJuneRevenue");
            TextBox txtJuneTonns = (TextBox)rp1.FindControl("txtJuneTonns");

            int DealerStateID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"]);
            if (DealerStateID == 6)
            {
                distributorMonthlyBreakupDto.StateID = 6;
            }

            else
            {
                distributorMonthlyBreakupDto.StateID = 99;
            }
            distributorMonthlyBreakupDto.ItemID = Convert.ToInt32(lblItemID.Text);
            DataSet ds = dataaccess.GetMRP(distributorMonthlyBreakupDto);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
            }

            decimal a = Convert.ToInt32(txtJuneTonns.Text) * MRP;
            lblJuneRevenue.Text = a.ToString();

        }

        protected void txtJulyTonns_TextChanged(object sender, EventArgs e)
        {
            int MRP = 0;
            TextBox tb1 = ((TextBox)(sender));
            RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
            Label lblItemID = (Label)rp1.FindControl("lblItemID");
            Label lblJulyRevenue = (Label)rp1.FindControl("lblJulyRevenue");
            TextBox txtJulyTonns = (TextBox)rp1.FindControl("txtJulyTonns");

            int DealerStateID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"]);
            if (DealerStateID == 6)
            {
                distributorMonthlyBreakupDto.StateID = 6;
            }

            else
            {
                distributorMonthlyBreakupDto.StateID = 99;
            }
            distributorMonthlyBreakupDto.ItemID = Convert.ToInt32(lblItemID.Text);
            DataSet ds = dataaccess.GetMRP(distributorMonthlyBreakupDto);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
            }

            decimal a = Convert.ToInt32(txtJulyTonns.Text) * MRP;
            lblJulyRevenue.Text = a.ToString();
        }

        protected void txtAugTonns_TextChanged(object sender, EventArgs e)
        {
            int MRP = 0;
            TextBox tb1 = ((TextBox)(sender));
            RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
            Label lblItemID = (Label)rp1.FindControl("lblItemID");
            Label lblAugRevenue = (Label)rp1.FindControl("lblAugRevenue");
            TextBox txtAugTonns = (TextBox)rp1.FindControl("txtAugTonns");

            int DealerStateID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"]);
            if (DealerStateID == 6)
            {
                distributorMonthlyBreakupDto.StateID = 6;
            }

            else
            {
                distributorMonthlyBreakupDto.StateID = 99;
            }
            distributorMonthlyBreakupDto.ItemID = Convert.ToInt32(lblItemID.Text);
            DataSet ds = dataaccess.GetMRP(distributorMonthlyBreakupDto);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
            }

            decimal a = Convert.ToInt32(txtAugTonns.Text) * MRP;
            lblAugRevenue.Text = a.ToString();
        }

        protected void txtSepTonns_TextChanged(object sender, EventArgs e)
        {
            int MRP = 0;
            TextBox tb1 = ((TextBox)(sender));
            RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
            Label lblItemID = (Label)rp1.FindControl("lblItemID");
            Label lblSepRevenue = (Label)rp1.FindControl("lblSepRevenue");
            TextBox txtSepTonns = (TextBox)rp1.FindControl("txtSepTonns");

            int DealerStateID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"]);
            if (DealerStateID == 6)
            {
                distributorMonthlyBreakupDto.StateID = 6;
            }

            else
            {
                distributorMonthlyBreakupDto.StateID = 99;
            }
            distributorMonthlyBreakupDto.ItemID = Convert.ToInt32(lblItemID.Text);
            DataSet ds = dataaccess.GetMRP(distributorMonthlyBreakupDto);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
            }

            decimal a = Convert.ToInt32(txtSepTonns.Text) * MRP;
            lblSepRevenue.Text = a.ToString();
        }

        protected void txtOctTonns_TextChanged(object sender, EventArgs e)
        {
            int MRP = 0;
            TextBox tb1 = ((TextBox)(sender));
            RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
            Label lblItemID = (Label)rp1.FindControl("lblItemID");
            Label lblOctRevenue = (Label)rp1.FindControl("lblOctRevenue");
            TextBox txtOctTonns = (TextBox)rp1.FindControl("txtOctTonns");

            int DealerStateID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"]);
            if (DealerStateID == 6)
            {
                distributorMonthlyBreakupDto.StateID = 6;
            }

            else
            {
                distributorMonthlyBreakupDto.StateID = 99;
            }
            distributorMonthlyBreakupDto.ItemID = Convert.ToInt32(lblItemID.Text);
            DataSet ds = dataaccess.GetMRP(distributorMonthlyBreakupDto);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
            }

            decimal a = Convert.ToInt32(txtOctTonns.Text) * MRP;
            lblOctRevenue.Text = a.ToString();
        }

        protected void txtNovTonns_TextChanged(object sender, EventArgs e)
        {

            int MRP = 0;
            TextBox tb1 = ((TextBox)(sender));
            RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
            Label lblItemID = (Label)rp1.FindControl("lblItemID");
            Label lblNovRevenue = (Label)rp1.FindControl("lblNovRevenue");
            TextBox txtNovTonns = (TextBox)rp1.FindControl("txtNovTonns");

            int DealerStateID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"]);
            if (DealerStateID == 6)
            {
                distributorMonthlyBreakupDto.StateID = 6;
            }

            else
            {
                distributorMonthlyBreakupDto.StateID = 99;
            }
            distributorMonthlyBreakupDto.ItemID = Convert.ToInt32(lblItemID.Text);
            DataSet ds = dataaccess.GetMRP(distributorMonthlyBreakupDto);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
            }

            decimal a = Convert.ToInt32(txtNovTonns.Text) * MRP;
            lblNovRevenue.Text = a.ToString();
        }

        protected void txtDecTonns_TextChanged(object sender, EventArgs e)
        {
            int MRP = 0;
            TextBox tb1 = ((TextBox)(sender));
            RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
            Label lblItemID = (Label)rp1.FindControl("lblItemID");
            Label lblDecRevenue = (Label)rp1.FindControl("lblDecRevenue");
            TextBox txtDecTonns = (TextBox)rp1.FindControl("txtDecTonns");

            int DealerStateID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"]);
            if (DealerStateID == 6)
            {
                distributorMonthlyBreakupDto.StateID = 6;
            }

            else
            {
                distributorMonthlyBreakupDto.StateID = 99;
            }
            distributorMonthlyBreakupDto.ItemID = Convert.ToInt32(lblItemID.Text);
            DataSet ds = dataaccess.GetMRP(distributorMonthlyBreakupDto);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
            }

            decimal a = Convert.ToInt32(txtDecTonns.Text) * MRP;
            lblDecRevenue.Text = a.ToString();
        }


        protected void rptDistributorTargetMonthlyBreakup_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {

                var Id1 = Convert.ToInt32(Request.QueryString["id"]);
                txtId.Text = Request.QueryString["id"].ToString();

                Label lblItemID = e.Item.FindControl("lblItemID") as Label;


                Label lblCurrentYear = e.Item.FindControl("lblCurrentYear") as Label;

                Label lblTotalTonns = e.Item.FindControl("lblTotalTonns") as Label;
                Label lblTotalRevenue = e.Item.FindControl("lblTotalRevenue") as Label;

                TextBox txtJanTonns = e.Item.FindControl(("txtJanTonns")) as TextBox;
                Label lblJanRevenue = e.Item.FindControl(("lblJanRevenue")) as Label;

                TextBox txtFebTonns = e.Item.FindControl(("txtFebTonns")) as TextBox;
                Label lblFebRevenue = e.Item.FindControl(("lblFebRevenue")) as Label;

                TextBox txtMarTonns = e.Item.FindControl(("txtMarTonns")) as TextBox;
                Label lblMarRevenue = e.Item.FindControl(("lblMarRevenue")) as Label;


                TextBox txtAprilTonns = e.Item.FindControl(("txtAprilTonns")) as TextBox;
                Label lblAprilRevenue = e.Item.FindControl(("lblAprilRevenue")) as Label;

                TextBox txtMayTonns = e.Item.FindControl(("txtMayTonns")) as TextBox;
                Label lblMayRevenue = e.Item.FindControl(("lblMayRevenue")) as Label;

                TextBox txtJuneTonns = e.Item.FindControl(("txtJuneTonns")) as TextBox;
                Label lblJuneRevenue = e.Item.FindControl(("lblJuneRevenue")) as Label;


                TextBox txtJulyTonns = e.Item.FindControl(("txtJulyTonns")) as TextBox;
                Label lblJulyRevenue = e.Item.FindControl(("lblJulyRevenue")) as Label;

                TextBox txtAugTonns = e.Item.FindControl(("txtAugTonns")) as TextBox;
                Label lblAugRevenue = e.Item.FindControl(("lblAugRevenue")) as Label;


                TextBox txtSepTonns = e.Item.FindControl(("txtSepTonns")) as TextBox;
                Label lblSepRevenue = e.Item.FindControl(("lblSepRevenue")) as Label;

                TextBox txtOctTonns = e.Item.FindControl(("txtOctTonns")) as TextBox;
                Label lblOctRevenue = e.Item.FindControl(("lblOctRevenue")) as Label;

                TextBox txtNovTonns = e.Item.FindControl(("txtNovTonns")) as TextBox;
                Label lblNovRevenue = e.Item.FindControl(("lblNovRevenue")) as Label;

                TextBox txtDecTonns = e.Item.FindControl(("txtDecTonns")) as TextBox;
                Label lblDecRevenue = e.Item.FindControl(("lblDecRevenue")) as Label;





                Label lblPreviousYear = e.Item.FindControl("lblPreviousYear") as Label;
                Label lblPreviousYearTonns = e.Item.FindControl("lblPreviousYearTonns") as Label;
                Label lblPreviousYearRevenue = e.Item.FindControl("lblPreviousYearRevenue") as Label;
                Label lblJanTonn1 = e.Item.FindControl("lblJanTonn1") as Label;
                Label lblJanRevenue1 = e.Item.FindControl("lblJanRevenue1") as Label;
                Label lblFebTonn1 = e.Item.FindControl("lblFebTonn1") as Label;
                Label lblFebRevenue1 = e.Item.FindControl("lblFebRevenue1") as Label;
                Label lblMarTonn1 = e.Item.FindControl("lblMarTonn1") as Label;
                Label lblMarRevenue1 = e.Item.FindControl("lblMarRevenue1") as Label;
                Label lblAprilTonn1 = e.Item.FindControl("lblAprilTonn1") as Label;
                Label lblAprilRevenue1 = e.Item.FindControl("lblAprilRevenue1") as Label;
                Label lblMayTonn1 = e.Item.FindControl("lblMayTonn1") as Label;
                Label lblMayRevenue1 = e.Item.FindControl("lblJanRevenue1") as Label;
                Label lblJuneTonn1 = e.Item.FindControl("lblJuneTonn1") as Label;
                Label lblJuneRevenue1 = e.Item.FindControl("lblJuneRevenue1") as Label;
                Label lblJulyTonn1 = e.Item.FindControl("lblJulyTonn1") as Label;
                Label lblJulyRevenue1 = e.Item.FindControl("lblJulyRevenue1") as Label;
                Label lblAugTonn1 = e.Item.FindControl("lblAugTonn1") as Label;
                Label lblAugRevenue1 = e.Item.FindControl("lblAugRevenue1") as Label;
                Label lblSepTonn1 = e.Item.FindControl("lblSepTonn1") as Label;
                Label lblSepRevenue1 = e.Item.FindControl("lblSepRevenue1") as Label;
                Label lblOctTonn1 = e.Item.FindControl("lblOctTonn1") as Label;
                Label lblOctRevenue1 = e.Item.FindControl("lblOctRevenue1") as Label;
                Label lblNovTonn1 = e.Item.FindControl("lblNovTonn1") as Label;
                Label lblNovRevenue1 = e.Item.FindControl("lblNovRevenue1") as Label;
                Label lblDecTonn1 = e.Item.FindControl("lblDecTonn1") as Label;
                Label lblDecRevenue1 = e.Item.FindControl("lblDecRevenue1") as Label;



                Label lblLasttoPreviousYear = e.Item.FindControl("lblLasttoPreviousYear") as Label;
                Label lblLasttoPreviousYearTonns = e.Item.FindControl("lblLasttoPreviousYearTonns") as Label;
                Label lblLasttoPreviousYearRevenue = e.Item.FindControl("lblLasttoPreviousYearRevenue") as Label;
                Label lblJanTonn2 = e.Item.FindControl("lblJanTonn2") as Label;
                Label lblJanRevenue2 = e.Item.FindControl("lblJanRevenue2") as Label;
                Label lblFebTonn2 = e.Item.FindControl("lblFebTonn2") as Label;
                Label lblFebRevenue2 = e.Item.FindControl("lblFebRevenue2") as Label;
                Label lblMarTonn2 = e.Item.FindControl("lblMarTonn2") as Label;
                Label lblMarRevenue2 = e.Item.FindControl("lblMarRevenue2") as Label;
                Label lblAprilTonn2 = e.Item.FindControl("lblAprilTonn2") as Label;
                Label lblAprilRevenue2 = e.Item.FindControl("lblAprilRevenue2") as Label;
                Label lblMayTonn2 = e.Item.FindControl("lblMayTonn2") as Label;
                Label lblMayRevenue2 = e.Item.FindControl("lblJanRevenue2") as Label;
                Label lblJuneTonn2 = e.Item.FindControl("lblJuneTonn2") as Label;
                Label lblJuneRevenue2 = e.Item.FindControl("lblJuneRevenue2") as Label;
                Label lblJulyTonn2 = e.Item.FindControl("lblJulyTonn2") as Label;
                Label lblJulyRevenue2 = e.Item.FindControl("lblJulyRevenue2") as Label;
                Label lblAugTonn2 = e.Item.FindControl("lblAugTonn2") as Label;
                Label lblAugRevenue2 = e.Item.FindControl("lblAugRevenue2") as Label;
                Label lblSepTonn2 = e.Item.FindControl("lblSepTonn2") as Label;
                Label lblSepRevenue2 = e.Item.FindControl("lblSepRevenue2") as Label;
                Label lblOctTonn2 = e.Item.FindControl("lblOctTonn2") as Label;
                Label lblOctRevenue2 = e.Item.FindControl("lblOctRevenue2") as Label;
                Label lblNovTonn2 = e.Item.FindControl("lblNovTonn2") as Label;
                Label lblNovRevenue2 = e.Item.FindControl("lblNovRevenue2") as Label;
                Label lblDecTonn2 = e.Item.FindControl("lblDecTonn2") as Label;
                Label lblDecRevenue2 = e.Item.FindControl("lblDecRevenue2") as Label;




                DataSet ds = dataaccess.SetData1(Id1, Convert.ToInt32(lblItemID.Text), Convert.ToInt32(Session["dealerid"].ToString()), Convert.ToInt32(Session["CurrentYearId"].ToString()), Convert.ToInt32(Session["PreYear1Id"]), Convert.ToInt32(Session["PreYear2Id"]));
                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {

                    //txtJanTonns.Text = ds.Tables[0].Rows[0]["01T"].ToString();
                    //lblJanRevenue.Text = ds.Tables[0].Rows[0]["01R"].ToString();

                    //txtFebTonns.Text = ds.Tables[0].Rows[0]["02T"].ToString();
                    //lblFebRevenue.Text = ds.Tables[0].Rows[0]["02R"].ToString();

                    //txtMarTonns.Text = ds.Tables[0].Rows[0]["03T"].ToString();
                    //lblMarRevenue.Text = ds.Tables[0].Rows[0]["03R"].ToString();

                    //txtAprilTonns.Text = ds.Tables[0].Rows[0]["04T"].ToString();
                    //lblAprilRevenue.Text = ds.Tables[0].Rows[0]["04R"].ToString();

                    //txtMayTonns.Text = ds.Tables[0].Rows[0]["05T"].ToString();
                    //lblMayRevenue.Text = ds.Tables[0].Rows[0]["05R"].ToString();

                    //txtJuneTonns.Text = ds.Tables[0].Rows[0]["06T"].ToString();
                    //lblJuneRevenue.Text = ds.Tables[0].Rows[0]["06R"].ToString();

                    //txtJulyTonns.Text = ds.Tables[0].Rows[0]["07T"].ToString();
                    //lblJulyRevenue.Text = ds.Tables[0].Rows[0]["07R"].ToString();

                    //txtAugTonns.Text = ds.Tables[0].Rows[0]["08T"].ToString();
                    //lblAugRevenue.Text = ds.Tables[0].Rows[0]["08R"].ToString();

                    //txtSepTonns.Text = ds.Tables[0].Rows[0]["09T"].ToString();
                    //lblSepRevenue.Text = ds.Tables[0].Rows[0]["09R"].ToString();

                    //txtOctTonns.Text = ds.Tables[0].Rows[0]["010T"].ToString();
                    //lblOctRevenue.Text = ds.Tables[0].Rows[0]["010R"].ToString();

                    //txtNovTonns.Text = ds.Tables[0].Rows[0]["011T"].ToString();
                    //lblNovRevenue.Text = ds.Tables[0].Rows[0]["011R"].ToString();

                    //txtDecTonns.Text = ds.Tables[0].Rows[0]["012T"].ToString();
                    //lblDecRevenue.Text = ds.Tables[0].Rows[0]["012R"].ToString();





                    lblJanTonn1.Text = ds.Tables[0].Rows[0]["JanTonn1"].ToString();
                    lblJanRevenue1.Text = ds.Tables[0].Rows[0]["JanRevenue1"].ToString();

                    lblFebTonn1.Text = ds.Tables[0].Rows[0]["FebTonn1"].ToString();
                    lblFebRevenue1.Text = ds.Tables[0].Rows[0]["FebRevenue1"].ToString();

                    lblMarTonn1.Text = ds.Tables[0].Rows[0]["MarTonn1"].ToString();
                    lblMarRevenue1.Text = ds.Tables[0].Rows[0]["MarRevenue1"].ToString();

                    lblAprilTonn1.Text = ds.Tables[0].Rows[0]["AprilTonn1"].ToString();
                    lblAprilRevenue1.Text = ds.Tables[0].Rows[0]["AprilRevenue1"].ToString();

                    lblMayTonn1.Text = ds.Tables[0].Rows[0]["MayTonn1"].ToString();
                    lblMayRevenue1.Text = ds.Tables[0].Rows[0]["MayRevenue1"].ToString();

                    lblJuneTonn1.Text = ds.Tables[0].Rows[0]["JuneTonn1"].ToString();
                    lblJuneRevenue1.Text = ds.Tables[0].Rows[0]["JuneRevenue1"].ToString();

                    lblJulyTonn1.Text = ds.Tables[0].Rows[0]["JulyTonn1"].ToString();
                    lblJulyRevenue1.Text = ds.Tables[0].Rows[0]["JulyRevenue1"].ToString();

                    lblAugTonn1.Text = ds.Tables[0].Rows[0]["AugTonn1"].ToString();
                    lblAugRevenue2.Text = ds.Tables[0].Rows[0]["AugRevenue1"].ToString();

                    lblSepTonn1.Text = ds.Tables[0].Rows[0]["SepTonn1"].ToString();
                    lblSepRevenue1.Text = ds.Tables[0].Rows[0]["SepRevenue1"].ToString();

                    lblOctTonn1.Text = ds.Tables[0].Rows[0]["OctTonn1"].ToString();
                    lblOctRevenue1.Text = ds.Tables[0].Rows[0]["OctRevenue1"].ToString();

                    lblNovTonn1.Text = ds.Tables[0].Rows[0]["NovTonn1"].ToString();
                    lblNovRevenue1.Text = ds.Tables[0].Rows[0]["NovRevenue1"].ToString();

                    lblDecTonn1.Text = ds.Tables[0].Rows[0]["DecTonn1"].ToString();
                    lblDecRevenue1.Text = ds.Tables[0].Rows[0]["DecRevenue1"].ToString();







                    lblJanTonn2.Text = ds.Tables[0].Rows[0]["JanTonn2"].ToString();
                    lblJanRevenue2.Text = ds.Tables[0].Rows[0]["JanRevenue2"].ToString();

                    lblFebTonn2.Text = ds.Tables[0].Rows[0]["FebTonn2"].ToString();
                    lblFebRevenue2.Text = ds.Tables[0].Rows[0]["FebRevenue2"].ToString();

                    lblMarTonn2.Text = ds.Tables[0].Rows[0]["MarTonn2"].ToString();
                    lblMarRevenue2.Text = ds.Tables[0].Rows[0]["MarRevenue2"].ToString();

                    lblAprilTonn2.Text = ds.Tables[0].Rows[0]["AprilTonn2"].ToString();
                    lblAprilRevenue2.Text = ds.Tables[0].Rows[0]["AprilRevenue2"].ToString();

                    lblMayTonn2.Text = ds.Tables[0].Rows[0]["MayTonn2"].ToString();
                    lblMayRevenue2.Text = ds.Tables[0].Rows[0]["MayRevenue2"].ToString();

                    lblJuneTonn2.Text = ds.Tables[0].Rows[0]["JuneTonn2"].ToString();
                    lblJuneRevenue2.Text = ds.Tables[0].Rows[0]["JuneRevenue2"].ToString();

                    lblJulyTonn2.Text = ds.Tables[0].Rows[0]["JulyTonn2"].ToString();
                    lblJulyRevenue2.Text = ds.Tables[0].Rows[0]["JulyRevenue2"].ToString();

                    lblAugTonn2.Text = ds.Tables[0].Rows[0]["AugTonn2"].ToString();
                    lblAugRevenue2.Text = ds.Tables[0].Rows[0]["AugRevenue2"].ToString();

                    lblSepTonn2.Text = ds.Tables[0].Rows[0]["SepTonn2"].ToString();
                    lblSepRevenue2.Text = ds.Tables[0].Rows[0]["SepRevenue2"].ToString();

                    lblOctTonn2.Text = ds.Tables[0].Rows[0]["OctTonn2"].ToString();
                    lblOctRevenue2.Text = ds.Tables[0].Rows[0]["OctRevenue2"].ToString();

                    lblNovTonn2.Text = ds.Tables[0].Rows[0]["NovTonn2"].ToString();
                    lblNovRevenue2.Text = ds.Tables[0].Rows[0]["NovRevenue2"].ToString();

                    lblDecTonn2.Text = ds.Tables[0].Rows[0]["DecTonn2"].ToString();
                    lblDecRevenue2.Text = ds.Tables[0].Rows[0]["DecRevenue2"].ToString();

                }

                DataSet dsdetaiil = dataaccess.GetTonnsRevenue(Id1, Convert.ToInt32(lblItemID.Text));
                if (dsdetaiil.Tables != null && dsdetaiil.Tables[0].Rows.Count > 0)
                {

                    txtJanTonns.Text = dsdetaiil.Tables[0].Rows[0]["01T"].ToString();
                    lblJanRevenue.Text = dsdetaiil.Tables[0].Rows[0]["01R"].ToString();

                    txtFebTonns.Text = dsdetaiil.Tables[0].Rows[0]["02T"].ToString();
                    lblFebRevenue.Text = dsdetaiil.Tables[0].Rows[0]["02R"].ToString();

                    txtMarTonns.Text = dsdetaiil.Tables[0].Rows[0]["03T"].ToString();
                    lblMarRevenue.Text = dsdetaiil.Tables[0].Rows[0]["03R"].ToString();

                    txtAprilTonns.Text = dsdetaiil.Tables[0].Rows[0]["04T"].ToString();
                    lblAprilRevenue.Text = dsdetaiil.Tables[0].Rows[0]["04R"].ToString();

                    txtMayTonns.Text = dsdetaiil.Tables[0].Rows[0]["05T"].ToString();
                    lblMayRevenue.Text = dsdetaiil.Tables[0].Rows[0]["05R"].ToString();

                    txtJuneTonns.Text = dsdetaiil.Tables[0].Rows[0]["06T"].ToString();
                    lblJuneRevenue.Text = dsdetaiil.Tables[0].Rows[0]["06R"].ToString();

                    txtJulyTonns.Text = dsdetaiil.Tables[0].Rows[0]["07T"].ToString();
                    lblJulyRevenue.Text = dsdetaiil.Tables[0].Rows[0]["07R"].ToString();

                    txtAugTonns.Text = dsdetaiil.Tables[0].Rows[0]["08T"].ToString();
                    lblAugRevenue.Text = dsdetaiil.Tables[0].Rows[0]["08R"].ToString();

                    txtSepTonns.Text = dsdetaiil.Tables[0].Rows[0]["09T"].ToString();
                    lblSepRevenue.Text = dsdetaiil.Tables[0].Rows[0]["09R"].ToString();

                    txtOctTonns.Text = dsdetaiil.Tables[0].Rows[0]["010T"].ToString();
                    lblOctRevenue.Text = dsdetaiil.Tables[0].Rows[0]["010R"].ToString();

                    txtNovTonns.Text = dsdetaiil.Tables[0].Rows[0]["011T"].ToString();
                    lblNovRevenue.Text = dsdetaiil.Tables[0].Rows[0]["011R"].ToString();

                    txtDecTonns.Text = dsdetaiil.Tables[0].Rows[0]["012T"].ToString();
                    lblDecRevenue.Text = dsdetaiil.Tables[0].Rows[0]["012R"].ToString();

                }

                DataSet dsT = dataaccess.GetTotalTonnsRevenue(Convert.ToInt32(ddlTargetName.SelectedValue), Convert.ToInt32(lblItemID.Text));
                if (dsT.Tables != null && dsT.Tables[0].Rows.Count > 0)
                {
                    lblCurrentYear.Text = ddlFromYear.SelectedItem.Text;
                    lblTotalTonns.Text = dsT.Tables[0].Rows[0]["TotalTonns"].ToString();
                    lblTotalRevenue.Text = dsT.Tables[0].Rows[0]["TotalRevenue"].ToString();
                }
            }
        }

        protected void rptDistributorTargetMonthlyBreakup_ItemCommand(object source, RepeaterCommandEventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Save")
            {

                if (Convert.ToInt32(txtId.Text) > 0)
                {
                    savedata1();
                }

                else
                {
                    savedata();
                }

                Response.Redirect("DistributorTargetMonthlyBreakup2List.aspx");
            }
        }



        public void savedata()
        {

            distributorMonthlyBreakupDto.TargetID = Convert.ToInt32(ddlTargetName.SelectedValue.ToString());
            //distributorMonthlyBreakupDto.DistributorID = Session["dealerid"].ToString();
            //distributorMonthlyBreakupDto.FromYearID = Convert.ToInt32(ddlFromYear.SelectedValue.ToString());
            //distributorMonthlyBreakupDto.ToYearID = Convert.ToInt32(ddlToYear.SelectedValue.ToString());
            //distributorMonthlyBreakupDto.LevelID = Convert.ToInt32(ddlLevel.SelectedValue.ToString());


            foreach (RepeaterItem item in rptDistributorTargetMonthlyBreakup.Items)
            {

                Label lblItemID = (Label)item.FindControl("lblItemID") as Label;
                //Label lblCurrentYear = (Label)item.FindControl("lblCurrentYear") as Label;
                distributorMonthlyBreakupDto.ProductID = Convert.ToInt32(lblItemID.Text);


                //Label lblTotalTonns = (Label)item.FindControl("lblTotalTonns") as Label;
                //Label lblTotalRevenue = (Label)item.FindControl("lblTotalRevenue") as Label;

                TextBox txtJanTonns = (TextBox)item.FindControl(("txtJanTonns")) as TextBox;
                Label lblJanRevenue = (Label)item.FindControl(("lblJanRevenue")) as Label;

                TextBox txtFebTonns = (TextBox)item.FindControl(("txtFebTonns")) as TextBox;
                Label lblFebRevenue = (Label)item.FindControl(("lblFebRevenue")) as Label;

                TextBox txtMarTonns = (TextBox)item.FindControl(("txtMarTonns")) as TextBox;
                Label lblMarRevenue = (Label)item.FindControl(("lblMarRevenue")) as Label;


                TextBox txtAprilTonns = (TextBox)item.FindControl(("txtAprilTonns")) as TextBox;
                Label lblAprilRevenue = (Label)item.FindControl(("lblAprilRevenue")) as Label;

                TextBox txtMayTonns = (TextBox)item.FindControl(("txtMayTonns")) as TextBox;
                Label lblMayRevenue = (Label)item.FindControl(("lblMayRevenue")) as Label;

                TextBox txtJuneTonns = (TextBox)item.FindControl(("txtJuneTonns")) as TextBox;
                Label lblJuneRevenue = (Label)item.FindControl(("lblJuneRevenue")) as Label;


                TextBox txtJulyTonns = (TextBox)item.FindControl(("txtJulyTonns")) as TextBox;
                Label lblJulyRevenue = (Label)item.FindControl(("lblJulyRevenue")) as Label;

                TextBox txtAugTonns = (TextBox)item.FindControl(("txtAugTonns")) as TextBox;
                Label lblAugRevenue = (Label)item.FindControl(("lblAugRevenue")) as Label;


                TextBox txtSepTonns = (TextBox)item.FindControl(("txtSepTonns")) as TextBox;
                Label lblSepRevenue = (Label)item.FindControl(("lblSepRevenue")) as Label;

                TextBox txtOctTonns = (TextBox)item.FindControl(("txtOctTonns")) as TextBox;
                Label lblOctRevenue = (Label)item.FindControl(("lblOctRevenue")) as Label;

                TextBox txtNovTonns = (TextBox)item.FindControl(("txtNovTonns")) as TextBox;
                Label lblNovRevenue = (Label)item.FindControl(("lblNovRevenue")) as Label;

                TextBox txtDecTonns = (TextBox)item.FindControl(("txtDecTonns")) as TextBox;
                Label lblDecRevenue = (Label)item.FindControl(("lblDecRevenue")) as Label;



                distributorMonthlyBreakupDto.ProductID = Convert.ToInt32(lblItemID.Text);
                //distributorMonthlyBreakupDto.CurrentYearID = Session["Currentyearid"].ToString();
                //distributorMonthlyBreakupDto.TotalTonns = lblTotalTonns.Text;
                //distributorMonthlyBreakupDto.TotalRevene = lblTotalRevenue.Text;


                if (txtJanTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.janTonn = txtJanTonns.Text;
                    distributorMonthlyBreakupDto.janRevenue = lblJanRevenue.Text;
                }
                else
                {
                    txtJanTonns.Text = "0";
                }

                if (txtFebTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.febTonn = txtFebTonns.Text;
                    distributorMonthlyBreakupDto.febRevenue = lblFebRevenue.Text;
                }
                else
                {
                    txtFebTonns.Text = "0";
                }

                if (txtMarTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.marTonn = txtMarTonns.Text;
                    distributorMonthlyBreakupDto.marRevenue = lblMarRevenue.Text;
                }
                else
                {
                    txtMarTonns.Text = "0";
                }

                if (txtAprilTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.aprilTonn = txtAprilTonns.Text;
                    distributorMonthlyBreakupDto.aprilRevenue = lblAprilRevenue.Text;
                }
                else
                {
                    txtAprilTonns.Text = "0";
                }

                if (txtMayTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.mayTonn = txtMayTonns.Text;
                    distributorMonthlyBreakupDto.mayRevenue = lblMayRevenue.Text;
                }
                else
                {
                    txtMayTonns.Text = "0";
                }

                if (txtJuneTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.juneTonn = txtJuneTonns.Text;
                    distributorMonthlyBreakupDto.juneRevenue = lblJuneRevenue.Text;
                }

                else
                {
                    txtJuneTonns.Text = "0";
                }

                if (txtJulyTonns.Text != "")
                {

                    distributorMonthlyBreakupDto.julyTonn = txtJulyTonns.Text;
                    distributorMonthlyBreakupDto.julyRevenue = lblJulyRevenue.Text;
                }

                else
                {
                    txtJulyTonns.Text = "0";
                }

                if (txtAugTonns.Text != "")
                {

                    distributorMonthlyBreakupDto.augTonn = txtAugTonns.Text;
                    distributorMonthlyBreakupDto.augRevenue = lblAugRevenue.Text;
                }

                else
                {
                    txtAugTonns.Text = "0";
                }

                if (txtSepTonns.Text != "")
                {

                    distributorMonthlyBreakupDto.sepTonn = txtSepTonns.Text;
                    distributorMonthlyBreakupDto.sepRevenue = lblSepRevenue.Text;
                }
                else
                {
                    txtSepTonns.Text = "0";
                }


                if (txtOctTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.octTonn = txtOctTonns.Text;
                    distributorMonthlyBreakupDto.octRevenue = lblOctRevenue.Text;
                }
                else
                {
                    txtOctTonns.Text = "0";
                }

                if (txtNovTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.novTonn = txtNovTonns.Text;
                    distributorMonthlyBreakupDto.novRevenue = lblNovRevenue.Text;
                }
                else
                {
                    txtNovTonns.Text = "0";
                }


                if (txtDecTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.decTonn = txtDecTonns.Text;
                    distributorMonthlyBreakupDto.decRevenue = lblDecRevenue.Text;
                }
                else
                {
                    txtDecTonns.Text = "0";
                }

                //DataSet ds = dataaccess.InsertDistributorMonthlyBreakup(distributorMonthlyBreakupDto);
                DataSet ds = dataaccess.InsertNewDistributorMonthlyBreakup(distributorMonthlyBreakupDto);
                ClearData();
            }
        }


        public void savedata1()
        {
            distributorMonthlyBreakupDto.ID = Convert.ToInt32(txtId.Text);
            //distributorMonthlyBreakupDto.TargetID = Convert.ToInt32(ddlTargetName.SelectedValue.ToString());
            //distributorMonthlyBreakupDto.DistributorID = Session["dealerid"].ToString();
            //distributorMonthlyBreakupDto.FromYearID = Convert.ToInt32(ddlFromYear.SelectedValue.ToString());
            //distributorMonthlyBreakupDto.ToYearID = Convert.ToInt32(ddlToYear.SelectedValue.ToString());
            //distributorMonthlyBreakupDto.LevelID = Convert.ToInt32(ddlLevel.SelectedValue.ToString());


            foreach (RepeaterItem item in rptDistributorTargetMonthlyBreakup.Items)
            {

                Label lblItemID = (Label)item.FindControl("lblItemID") as Label;
                distributorMonthlyBreakupDto.ProductID = Convert.ToInt32(lblItemID.Text);
                //Label lblCurrentYear = (Label)item.FindControl("lblCurrentYear") as Label;
                //Label lblTotalTonns = (Label)item.FindControl("lblTotalTonns") as Label;
                //Label lblTotalRevenue = (Label)item.FindControl("lblTotalRevenue") as Label;

                TextBox txtJanTonns = (TextBox)item.FindControl(("txtJanTonns")) as TextBox;
                Label lblJanRevenue = (Label)item.FindControl(("lblJanRevenue")) as Label;

                TextBox txtFebTonns = (TextBox)item.FindControl(("txtFebTonns")) as TextBox;
                Label lblFebRevenue = (Label)item.FindControl(("lblFebRevenue")) as Label;

                TextBox txtMarTonns = (TextBox)item.FindControl(("txtMarTonns")) as TextBox;
                Label lblMarRevenue = (Label)item.FindControl(("lblMarRevenue")) as Label;


                TextBox txtAprilTonns = (TextBox)item.FindControl(("txtAprilTonns")) as TextBox;
                Label lblAprilRevenue = (Label)item.FindControl(("lblAprilRevenue")) as Label;

                TextBox txtMayTonns = (TextBox)item.FindControl(("txtMayTonns")) as TextBox;
                Label lblMayRevenue = (Label)item.FindControl(("lblMayRevenue")) as Label;

                TextBox txtJuneTonns = (TextBox)item.FindControl(("txtJuneTonns")) as TextBox;
                Label lblJuneRevenue = (Label)item.FindControl(("lblJuneRevenue")) as Label;


                TextBox txtJulyTonns = (TextBox)item.FindControl(("txtJulyTonns")) as TextBox;
                Label lblJulyRevenue = (Label)item.FindControl(("lblJulyRevenue")) as Label;

                TextBox txtAugTonns = (TextBox)item.FindControl(("txtAugTonns")) as TextBox;
                Label lblAugRevenue = (Label)item.FindControl(("lblAugRevenue")) as Label;


                TextBox txtSepTonns = (TextBox)item.FindControl(("txtSepTonns")) as TextBox;
                Label lblSepRevenue = (Label)item.FindControl(("lblSepRevenue")) as Label;

                TextBox txtOctTonns = (TextBox)item.FindControl(("txtOctTonns")) as TextBox;
                Label lblOctRevenue = (Label)item.FindControl(("lblOctRevenue")) as Label;

                TextBox txtNovTonns = (TextBox)item.FindControl(("txtNovTonns")) as TextBox;
                Label lblNovRevenue = (Label)item.FindControl(("lblNovRevenue")) as Label;

                TextBox txtDecTonns = (TextBox)item.FindControl(("txtDecTonns")) as TextBox;
                Label lblDecRevenue = (Label)item.FindControl(("lblDecRevenue")) as Label;



                // distributorMonthlyBreakupDto.ProductID = Convert.ToInt32(lblItemID.Text);
                //distributorMonthlyBreakupDto.CurrentYearID = Session["Currentyearid"].ToString();
                //distributorMonthlyBreakupDto.TotalTonns = lblTotalTonns.Text;
                //distributorMonthlyBreakupDto.TotalRevene = lblTotalRevenue.Text;


                if (txtJanTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.janTonn = txtJanTonns.Text;
                    distributorMonthlyBreakupDto.janRevenue = lblJanRevenue.Text;
                }
                else
                {
                    txtJanTonns.Text = "0";
                }

                if (txtFebTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.febTonn = txtFebTonns.Text;
                    distributorMonthlyBreakupDto.febRevenue = lblFebRevenue.Text;
                }
                else
                {
                    txtFebTonns.Text = "0";
                }

                if (txtMarTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.marTonn = txtMarTonns.Text;
                    distributorMonthlyBreakupDto.marRevenue = lblMarRevenue.Text;
                }
                else
                {
                    txtMarTonns.Text = "0";
                }

                if (txtAprilTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.aprilTonn = txtAprilTonns.Text;
                    distributorMonthlyBreakupDto.aprilRevenue = lblAprilRevenue.Text;
                }
                else
                {
                    txtAprilTonns.Text = "0";
                }

                if (txtMayTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.mayTonn = txtMayTonns.Text;
                    distributorMonthlyBreakupDto.mayRevenue = lblMayRevenue.Text;
                }
                else
                {
                    txtMayTonns.Text = "0";
                }

                if (txtJuneTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.juneTonn = txtJuneTonns.Text;
                    distributorMonthlyBreakupDto.juneRevenue = lblJuneRevenue.Text;
                }

                else
                {
                    txtJuneTonns.Text = "0";
                }

                if (txtJulyTonns.Text != "")
                {

                    distributorMonthlyBreakupDto.julyTonn = txtJulyTonns.Text;
                    distributorMonthlyBreakupDto.julyRevenue = lblJulyRevenue.Text;
                }

                else
                {
                    txtJulyTonns.Text = "0";
                }

                if (txtAugTonns.Text != "")
                {

                    distributorMonthlyBreakupDto.augTonn = txtAugTonns.Text;
                    distributorMonthlyBreakupDto.augRevenue = lblAugRevenue.Text;
                }

                else
                {
                    txtAugTonns.Text = "0";
                }

                if (txtSepTonns.Text != "")
                {

                    distributorMonthlyBreakupDto.sepTonn = txtSepTonns.Text;
                    distributorMonthlyBreakupDto.sepRevenue = lblSepRevenue.Text;
                }
                else
                {
                    txtSepTonns.Text = "0";
                }


                if (txtOctTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.octTonn = txtOctTonns.Text;
                    distributorMonthlyBreakupDto.octRevenue = lblOctRevenue.Text;
                }
                else
                {
                    txtOctTonns.Text = "0";
                }

                if (txtNovTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.novTonn = txtNovTonns.Text;
                    distributorMonthlyBreakupDto.novRevenue = lblNovRevenue.Text;
                }
                else
                {
                    txtNovTonns.Text = "0";
                }


                if (txtDecTonns.Text != "")
                {
                    distributorMonthlyBreakupDto.decTonn = txtDecTonns.Text;
                    distributorMonthlyBreakupDto.decRevenue = lblDecRevenue.Text;
                }
                else
                {
                    txtDecTonns.Text = "0";
                }

                DataSet ds = dataaccess.UpdateNewDistributorMonthlyBreakup(distributorMonthlyBreakupDto);
                ClearData();
            }
        }


        private void ClearData()
        {
            distributorMonthlyBreakupDto.janTonn = "";
            distributorMonthlyBreakupDto.janRevenue = "";

            distributorMonthlyBreakupDto.febTonn = "";
            distributorMonthlyBreakupDto.febRevenue = "";

            distributorMonthlyBreakupDto.marTonn = "";
            distributorMonthlyBreakupDto.marRevenue = "";

            distributorMonthlyBreakupDto.aprilTonn = "";
            distributorMonthlyBreakupDto.aprilRevenue = "";

            distributorMonthlyBreakupDto.mayTonn = "";
            distributorMonthlyBreakupDto.mayRevenue = "";

            distributorMonthlyBreakupDto.juneTonn = "";
            distributorMonthlyBreakupDto.juneRevenue = "";

            distributorMonthlyBreakupDto.julyTonn = "";
            distributorMonthlyBreakupDto.julyRevenue = "";

            distributorMonthlyBreakupDto.augTonn = "";
            distributorMonthlyBreakupDto.augRevenue = "";

            distributorMonthlyBreakupDto.sepTonn = "";
            distributorMonthlyBreakupDto.sepRevenue = "";

            distributorMonthlyBreakupDto.octTonn = "";
            distributorMonthlyBreakupDto.octRevenue = "";

            distributorMonthlyBreakupDto.novTonn = "";
            distributorMonthlyBreakupDto.novRevenue = "";

            distributorMonthlyBreakupDto.decTonn = "";
            distributorMonthlyBreakupDto.decRevenue = "";

        }

        protected void btnShowData_Click(object sender, EventArgs e)
        {
            FillGridNew();
        }
    }
}