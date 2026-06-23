using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DataAccess;
using System.Data.SqlClient;
using System.Data;
using CEMS.Utility.DataAccessUtility;
using CEMS.DTO;

namespace CEMS.WebView
{
    public partial class CreateDistributorTarget : System.Web.UI.Page
    {
        public string headerid;
        DistributorTargetDataAccess distributorTargetDataAccess = new DistributorTargetDataAccess();
        CreateDistributorTargetDto createDistributorTargetDto = new CreateDistributorTargetDto();
        DistributorTargetMonthlyBreakupDataAccess dataaccess = new DistributorTargetMonthlyBreakupDataAccess();

        DistributorMonthlyBreakupDto distributorMonthlyBreakupDto = new DistributorMonthlyBreakupDto();
        CreateNationalTargetDto createNationalTargetDto = new CreateNationalTargetDto();
        CreateNationalTargetDataAccess createNationalTargetDataAccess = new CreateNationalTargetDataAccess();


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //Session.Remove("ASMTaregetId");
                FillLevel();
                FillStatus();
                FillMonth();
                FillMonth1();

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Create Distributor Target";

                string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                string UserID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                FillDistributorName(UserID);
                FillASMName(UserID);
                Session["dealerid"] = DealerID;

                var HeaderId = Convert.ToInt32(Request.QueryString["ID"]);
                if (HeaderId > 0)
                {
                    Session["QueryString"] = HeaderId.ToString();

                    txtId.Text = Request.QueryString["Id"].ToString();
                    if (HeaderId > 0)
                    {

                        FillTargetNameNew(HeaderId.ToString());
                        SetData(HeaderId);
                    }
                }
                else
                {
                    var id = Request.QueryString["idtarget"].ToString();
                    FillTargetName(id);
                    DataSet ds = getASMTargetDetail(id);
                    Session["ASMTaregetId"] = ds.Tables[0].Rows[0]["ID"].ToString();
                    //  hftarget.Value = ddlTargetName.SelectedValue.ToString();
                    hftarget.Value = id;
                    FillYear2();
                    FillYear1();
                    FillMonth();
                    FillMonth1();
                    DataSet dsDetails = new DataSet();
                    SqlParameter[] parameter = new SqlParameter[2];
                    parameter[0] = new SqlParameter("@operation", "GetData");
                    parameter[1] = new SqlParameter("@ID", hftarget.Value);
                    dsDetails = DBConnection.ExecuteDataSetSPDB("pro_cems_GetTargetName_CreateDistributor", parameter);

                    ddlFromYear.SelectedValue = dsDetails.Tables[0].Rows[0]["YearID"].ToString();
                    ddlToYear.SelectedValue = dsDetails.Tables[1].Rows[0]["YearID"].ToString();
                    ddlStatus.SelectedValue = dsDetails.Tables[2].Rows[0]["ID"].ToString();
                    ddlFromMonth.SelectedValue = dsDetails.Tables[3].Rows[0]["ID"].ToString();
                    ddlToMonth.SelectedValue = dsDetails.Tables[4].Rows[0]["ID"].ToString();

                    string Yearid = ddlToYear.SelectedItem.Text.ToString();

                    DataSet ds1 = distributorTargetDataAccess.Get_Year(Yearid);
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
            FillMonth();
            FillMonth1();

            var Id1 = Convert.ToInt32(Request.QueryString["id"]);
            txtId.Text = Request.QueryString["id"].ToString();

            DataSet ds = distributorTargetDataAccess.GetDistributorHeaderDataById(id);



            txtId.Text = ds.Tables[0].Rows[0]["ID"].ToString();

            try
            {

                ddlTargetName.SelectedValue = ds.Tables[0].Rows[0]["NationalTargetID"].ToString();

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
                ddlAsmName.SelectedValue = ds.Tables[0].Rows[0]["SEID"].ToString();
            }
            catch (Exception)
            {

                throw;
            }


            try
            {
                ddlDistributorName.SelectedValue = ds.Tables[0].Rows[0]["DistributorID"].ToString();
            }
            catch (Exception)
            {

                throw;
            }

            try
            {
                ddlStatus.SelectedValue = ds.Tables[0].Rows[0]["StatusID"].ToString();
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

            FillGrid();

        }

        private void FillDistributorName(string UserID)
        {

            DataSet ds = distributorTargetDataAccess.Get_DistributorName(UserID);
            if (Common.IsValidDataSet(ds))
            {
                ddlDistributorName.DataSource = ds;
                ddlDistributorName.DataTextField = "DealerName";
                ddlDistributorName.DataValueField = "DealerID";
                ddlDistributorName.DataBind();
            }
            else
            {
                ddlDistributorName.DataSource = null;
                ddlDistributorName.DataBind();
            }

        }


        private void FillASMName(string userid)
        {

            DataSet ds = distributorTargetDataAccess.Get_AsmName(userid);
            if (Common.IsValidDataSet(ds))
            {
                ddlAsmName.DataSource = ds;
                ddlAsmName.DataTextField = "Name";
                ddlAsmName.DataValueField = "UserID";
                ddlAsmName.DataBind();
            }
            else
            {
                ddlAsmName.DataSource = null;
                ddlAsmName.DataBind();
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


        private void FillStatus()
        {

            DataSet ds = distributorTargetDataAccess.GetStatus();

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


        private void FillTargetName(string id)
        {

            DataSet ds = distributorTargetDataAccess.Get_TargetName(id);
            if (Common.IsValidDataSet(ds))
            {
                ddlTargetName.DataSource = ds;
                ddlTargetName.DataTextField = "TargetName";

                ddlTargetName.DataValueField = "NationalTargetID";

                ddlTargetName.DataBind();

                Session["ASMTaregetId"] = ds.Tables[0].Rows[0]["ID"].ToString();

            }
            else
            {
                ddlTargetName.DataSource = null;
                ddlTargetName.DataBind();
            }

        }

        private DataSet getASMTargetDetail(string id)
        {
            DataSet ds = distributorTargetDataAccess.Get_TargetName(id);
            return ds;
        }


        private void FillTargetNameNew(string id)
        {

            DataSet ds = distributorTargetDataAccess.NewGet_TargetName(id);
            if (Common.IsValidDataSet(ds))
            {
                ddlTargetName.DataSource = ds;
                ddlTargetName.DataTextField = "TargetName";
                ddlTargetName.DataValueField = "NationalTargetID";
                ddlTargetName.DataBind();
                Session["ASMTaregetId"] = ds.Tables[0].Rows[0]["ID"].ToString();
            }
            else
            {
                ddlTargetName.DataSource = null;
                ddlTargetName.DataBind();
            }
            ddlTargetName.Items.Insert(0, new ListItem("Select", "0"));

        }

        protected void ddlTargetName_SelectedIndexChanged(object sender, EventArgs e)
        {
            //hftarget.Value = ddlTargetName.SelectedValue.ToString();
            //FillYear2();
            //FillYear1();
            //DataSet dsDetails = new DataSet();
            //SqlParameter[] parameter = new SqlParameter[2];
            //parameter[0] = new SqlParameter("@operation", "GetData");
            //parameter[1] = new SqlParameter("@ID", hftarget.Value);
            //dsDetails = DBConnection.ExecuteDataSetSPDB("pro_cems_GetTargetName_CreateDistributor", parameter);

            //ddlFromYear.SelectedValue = dsDetails.Tables[0].Rows[0]["YearID"].ToString();
            //ddlToYear.SelectedValue = dsDetails.Tables[1].Rows[0]["YearID"].ToString();
            //string Yearid = ddlToYear.SelectedItem.Text.ToString();

            //DataSet ds1 = distributorTargetDataAccess.Get_Year(Yearid);
            //if (ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)

            //{
            //    string PreYear1id = ds1.Tables[0].Rows[2]["YearID"].ToString();
            //    string PreYear2id = ds1.Tables[0].Rows[1]["YearID"].ToString();

            //    string CurrentYearid = ds1.Tables[0].Rows[0]["YearID"].ToString();

            //    Session["PreYear1Id"] = PreYear1id;
            //    Session["PreYear2Id"] = PreYear2id;
            //    Session["CurrentYearId"] = CurrentYearid;
            //    string PreYearName1 = ds1.Tables[0].Rows[2]["Year"].ToString();
            //    string PreYearName2 = ds1.Tables[0].Rows[1]["Year"].ToString();
            //    string Currentyearname = ds1.Tables[0].Rows[0]["Year"].ToString();
            //    Session["PreYearName1"] = PreYearName1;
            //    Session["PreYearName2"] = PreYearName2;
            //    Session["CurrentYearName"] = Currentyearname;


            //}

        }



        private void FillGrid()
        {
            hftarget.Value = ddlTargetName.SelectedValue.ToString();

            FillYear2();
            FillYear1();
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@operation", "GetData");
            parameter[1] = new SqlParameter("@ID", hftarget.Value);
            dsDetails = DBConnection.ExecuteDataSetSPDB("pro_cems_GetTargetName_CreateDistributor", parameter);

            ddlFromYear.SelectedValue = dsDetails.Tables[0].Rows[0]["YearID"].ToString();
            ddlToYear.SelectedValue = dsDetails.Tables[1].Rows[0]["YearID"].ToString();
            string Yearid = ddlFromYear.SelectedItem.Text.ToString();

            DataSet ds1 = distributorTargetDataAccess.Get_Year(Yearid);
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


            DataSet ds = distributorTargetDataAccess.Get_ASMDetails(ddlDistributorName.SelectedValue, (Session["ASMTaregetId"]).ToString());
            if (Common.IsValidDataSet(ds))
            {
                rptDistributortarget.DataSource = ds;
                rptDistributortarget.DataBind();
                Session["Dataset"] = ds;
            }
            else
            {
                rptDistributortarget.DataSource = null;
                rptDistributortarget.DataBind();
            }


        }

        private void FillYear2()
        {
            DataSet ds = distributorTargetDataAccess.Get_Year2();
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


        private void FillYear1()
        {

            DataSet ds = distributorTargetDataAccess.Get_Year1();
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

        protected void rptDistributortarget_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {

            string FromMonthid = ddlFromMonth.SelectedValue.ToString();
            string FromYearid = ddlFromYear.SelectedValue.ToString();
            string ToMonthid = ddlToMonth.SelectedValue.ToString();
            string ToYearid = ddlToYear.SelectedValue.ToString();
            int count = 0;
            if (e.Item.ItemType == ListItemType.Header)
            {
                hfDistributor.Value = ddlDistributorName.SelectedItem.Text;
                Session["DistributorName"] = hfDistributor.Value;

                Label lblPrevious2 = rptDistributortarget.Controls[0].Controls[0].FindControl("lblPrevious2") as Label;
                lblPrevious2.Text = ddlFromMonth.SelectedItem.Text + "-" + ddlToMonth.SelectedItem.Text + "(" + Session["PreYearName2"].ToString() + ")";
                Label lblPrevious1 = rptDistributortarget.Controls[0].Controls[0].FindControl("lblPrevious1") as Label;
                lblPrevious1.Text = ddlFromMonth.SelectedItem.Text + "-" + ddlToMonth.SelectedItem.Text + "(" + Session["PreYearName1"].ToString() + ")";

                Label lblDistributorname = rptDistributortarget.Controls[0].Controls[0].FindControl("lblDistributorname") as Label;
                lblDistributorname.Text = Session["DistributorName"].ToString();

            }

            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var idtarget = Convert.ToInt32(Request.QueryString["idtarget"]);
                var Id1 = Convert.ToInt32(Request.QueryString["id"]);
                //txtId.Text = Request.QueryString["id"].ToString();
                Label lblItemID = e.Item.FindControl("lblItemID") as Label;
                TextBox txtTonns = e.Item.FindControl("txtTonns") as TextBox;
                TextBox txtRevenue = e.Item.FindControl("txtRevenue") as TextBox;
                TextBox txtPercentage = e.Item.FindControl("txtPercentage") as TextBox;
                TextBox txtBalancePercentage = e.Item.FindControl("txtBalancePercentage") as TextBox;

                Label lblPrevious2Tonns = e.Item.FindControl("lblPrevious2Tonns") as Label;
                Label lblPrevious2Revenue = e.Item.FindControl("lblPrevious2Revenue") as Label;
                Label lblPrevious1Tonns = e.Item.FindControl("lblPrevious1Tonns") as Label;
                Label lblPrevious1Revenue = e.Item.FindControl("lblPrevious1Revenue") as Label;
                Label lblCurrentYearTonns = e.Item.FindControl("lblCurrentYearTonns") as Label;
                Label lblCurrentYearRevenue = e.Item.FindControl("lblCurrentYearRevenue") as Label;
                //Label lblAsmPercentage = e.Item.FindControl("lblAsmPercentage") as Label;

                Label lblDistributorlytonns = e.Item.FindControl("lblDistributorlytonns") as Label;
                Label lblDistributorlyrevenue = e.Item.FindControl("lblDistributorlyrevenue") as Label;

                DataSet dsdetaiil = distributorTargetDataAccess.GetDistributorDetailDataById(idtarget, lblItemID.Text, Convert.ToInt32(Session["PreYear1Id"]), Convert.ToInt32(Session["PreYear2Id"]), Convert.ToInt32(Session["CurrentYearId"]), Convert.ToInt32(ddlDistributorName.SelectedValue));

                if (dsdetaiil.Tables[0] != null && dsdetaiil.Tables[0].Rows.Count > 0)
                {
                    //lblPrevious2Tonns.Text = dsdetaiil.Tables[0].Rows[0]["Tonns2"].ToString();
                    //lblPrevious2Revenue.Text = dsdetaiil.Tables[0].Rows[0]["Revenue2"].ToString();
                    //lblPrevious1Tonns.Text = dsdetaiil.Tables[0].Rows[0]["Tonns1"].ToString();
                    //lblPrevious1Revenue.Text = dsdetaiil.Tables[0].Rows[0]["Revenue1"].ToString();
                   // lblCurrentYearTonns.Text = dsdetaiil.Tables[0].Rows[0]["CurrentTonns"].ToString();
                    //lblCurrentYearRevenue.Text = dsdetaiil.Tables[0].Rows[0]["CurrentRevenue"].ToString();
                    //lblAsmPercentage.Text = dsdetaiil.Tables[0].Rows[0]["Percentage"].ToString();
                }

                DataSet dsCurrent = distributorTargetDataAccess.GetCurrentYearData(idtarget, lblItemID.Text, Convert.ToInt32(Session["CurrentYearId"]), Convert.ToInt32(ddlDistributorName.SelectedValue));

                if (dsCurrent.Tables[0].Rows.Count > 0)
                {
                    lblCurrentYearTonns.Text = dsCurrent.Tables[0].Rows[0]["CurrentTonns"].ToString();
                    lblCurrentYearRevenue.Text = dsCurrent.Tables[0].Rows[0]["CurrentRevenue"].ToString();
                }

                DataSet dsnew = distributorTargetDataAccess.GetPreviousDataNew(lblItemID.Text, FromMonthid, FromYearid, ToMonthid, ToYearid, ddlDistributorName.SelectedValue);

                //if (dsnew.Tables[0] != null && dsnew.Tables[0].Rows.Count > 0)
                if (dsnew.Tables[0].Rows.Count > 0)
                {
                    lblPrevious1Tonns.Text = dsnew.Tables[0].Rows[0]["Tonns"].ToString();
                    lblPrevious1Revenue.Text = dsnew.Tables[0].Rows[0]["Revenue"].ToString();

                }

                if (dsnew.Tables[1].Rows.Count > 0)
                {
                    lblPrevious2Tonns.Text = dsnew.Tables[1].Rows[0]["Tonns"].ToString();
                    lblPrevious2Revenue.Text = dsnew.Tables[1].Rows[0]["Revenue"].ToString();
                }


                //if (lblItemID.Text != "")
                //{
                //    DataSet dsd = distributorTargetDataAccess.GetData(idtarget, lblItemID.Text, Convert.ToInt32(Session["PreYear1Id"]), Convert.ToInt32(Session["PreYear2Id"]), Convert.ToInt32(Session["CurrentYearId"]), Convert.ToInt32(ddlDistributorName.SelectedValue));
                //    if (dsd.Tables[1].Rows.Count > 0)
                //    {
                //        lblPrevious2Tonns.Text = dsd.Tables[1].Rows[0]["Tonns2"].ToString();
                //        lblPrevious2Revenue.Text = dsd.Tables[1].Rows[0]["Revenue2"].ToString();
                //    }

                //    if (dsd.Tables[0].Rows.Count > 0)
                //    {
                //        lblPrevious1Tonns.Text = dsd.Tables[0].Rows[0]["Tonns1"].ToString();
                //        lblPrevious1Revenue.Text = dsd.Tables[0].Rows[0]["Revenue1"].ToString();
                //    }

                //}

                DataSet disds = distributorTargetDataAccess.GetDistributorLastYearTonnsRevenue(Convert.ToInt32(Session["PreYear2Id"]), Convert.ToInt32(ddlDistributorName.SelectedValue));

                if (disds.Tables[0] != null && disds.Tables[0].Rows.Count > 0)
                {
                    lblDistributorlytonns.Text = disds.Tables[0].Rows[0]["DistributorLastyearTonns"].ToString();
                    lblDistributorlyrevenue.Text = disds.Tables[0].Rows[0]["DistributorLastyearRevenue"].ToString();

                }


                DataSet ds = distributorTargetDataAccess.GetDistributorTonnsRevenue(Id1, lblItemID.Text);
                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    txtTonns.Text = ds.Tables[0].Rows[0]["Tonns"].ToString();
                    txtRevenue.Text = ds.Tables[0].Rows[0]["Revenue"].ToString();
                    //txtPercentage.Text = ds.Tables[0].Rows[0]["Percentage"].ToString();
                }



                //hftarget.Value = ddlTargetName.SelectedValue;

                //DataSet ds1 = distributorTargetDataAccess.Get_BalancePercentage(Convert.ToInt32(lblItemID.Text), Convert.ToInt32(hftarget.Value));
                //if (ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
                //{
                //    txtBalancePercentage.Text = ds1.Tables[0].Rows[0]["BalanceTargetPercentage"].ToString();
                //}

            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            {
                if (btnSubmit.Text == "Save")
                {

                    if (Convert.ToInt32(txtId.Text) > 0)
                    {
                        createDistributorTargetDto.ID = Convert.ToInt32(txtId.Text);
                        createDistributorTargetDto.ASMTargetID = Convert.ToInt32(Session["ASMTaregetId"].ToString());
                        createDistributorTargetDto.DistributorID = Convert.ToInt32(ddlDistributorName.SelectedValue.ToString());
                        createDistributorTargetDto.FromYearID = Convert.ToInt32(ddlFromYear.SelectedValue.ToString());
                        createDistributorTargetDto.ToYearID = Convert.ToInt32(ddlToYear.SelectedValue.ToString());
                        createDistributorTargetDto.LevelID = Convert.ToInt32(ddlLevel.SelectedValue.ToString());
                        createDistributorTargetDto.SEID = Convert.ToInt32(ddlAsmName.SelectedValue.ToString());
                        createDistributorTargetDto.StatusID = Convert.ToInt32(ddlStatus.SelectedValue.ToString());

                        createDistributorTargetDto.FromMonthID = Convert.ToInt32(ddlFromMonth.SelectedValue.ToString());
                        createDistributorTargetDto.ToMonthID = Convert.ToInt32(ddlToMonth.SelectedValue.ToString());

                        int ds = distributorTargetDataAccess.UpdateDistributorTargetHeader(createDistributorTargetDto);

                        if (ds > 0)
                        {

                            headerid = Session["QueryString"].ToString();

                            foreach (RepeaterItem item in rptDistributortarget.Items)
                            {
                                TextBox txtTonns = (TextBox)item.FindControl(("txtTonns")) as TextBox;
                                TextBox txtRevenue = (TextBox)item.FindControl("txtRevenue") as TextBox;
                                TextBox txtPercentage = (TextBox)item.FindControl("txtPercentage") as TextBox;
                                TextBox txtBalancePercentage = (TextBox)item.FindControl("txtBalancePercentage") as TextBox;
                                Label lblItemID = (Label)item.FindControl("lblItemID") as Label;

                                if ((txtTonns.Text != "") && (txtRevenue.Text == ""))
                                {
                                    txtRevenue.Text = "0";

                                    createDistributorTargetDto.DTHeaderID = Convert.ToInt32(headerid);
                                    createDistributorTargetDto.Tonns = Convert.ToDecimal(txtTonns.Text);
                                    createDistributorTargetDto.Revenue = Convert.ToDecimal(txtRevenue.Text);
                                    createDistributorTargetDto.OriginalTonns = Convert.ToDecimal(txtTonns.Text);
                                    createDistributorTargetDto.OrginalRevenue = Convert.ToDecimal(txtRevenue.Text);

                                    //createDistributorTargetDto.Percentage = Convert.ToDecimal(txtPercentage.Text);
                                    //createDistributorTargetDto.BalancePercentage = Convert.ToDecimal(txtBalancePercentage.Text);
                                    createDistributorTargetDto.ProductID = Convert.ToInt32(lblItemID.Text);

                                    createDistributorTargetDto.ASMTargetID = Convert.ToInt32(ddlTargetName.SelectedValue.ToString());
                                    createDistributorTargetDto.FromYearID = Convert.ToInt32(ddlFromYear.SelectedValue.ToString());
                                    createDistributorTargetDto.ToYearID = Convert.ToInt32(ddlToYear.SelectedValue.ToString());
                                    createDistributorTargetDto.LevelID = Convert.ToInt32(ddlLevel.SelectedValue.ToString());
                                    createDistributorTargetDto.DistributorID = Convert.ToInt32(ddlDistributorName.SelectedValue.ToString());

                                    DataSet ds1 = distributorTargetDataAccess.UpdateDistributorTargetDetail(createDistributorTargetDto);
                                    DataSet ds2 = distributorTargetDataAccess.UpdateInDistributorMonthlyBreakup(createDistributorTargetDto);


                                }
                                else if ((txtRevenue.Text != "") && (txtTonns.Text == ""))
                                {
                                    txtTonns.Text = "0";
                                    createDistributorTargetDto.DTHeaderID = Convert.ToInt32(headerid);
                                    createDistributorTargetDto.Tonns = Convert.ToDecimal(txtTonns.Text);
                                    createDistributorTargetDto.Revenue = Convert.ToDecimal(txtRevenue.Text);
                                    createDistributorTargetDto.OriginalTonns = Convert.ToDecimal(txtTonns.Text);
                                    createDistributorTargetDto.OrginalRevenue = Convert.ToDecimal(txtRevenue.Text);
                                    //createDistributorTargetDto.Percentage = Convert.ToDecimal(txtPercentage.Text);
                                    //createDistributorTargetDto.BalancePercentage = Convert.ToDecimal(txtBalancePercentage.Text);
                                    createDistributorTargetDto.ProductID = Convert.ToInt32(lblItemID.Text);

                                    createDistributorTargetDto.ASMTargetID = Convert.ToInt32(ddlTargetName.SelectedValue.ToString());
                                    createDistributorTargetDto.FromYearID = Convert.ToInt32(ddlFromYear.SelectedValue.ToString());
                                    createDistributorTargetDto.ToYearID = Convert.ToInt32(ddlToYear.SelectedValue.ToString());
                                    createDistributorTargetDto.LevelID = Convert.ToInt32(ddlLevel.SelectedValue.ToString());
                                    createDistributorTargetDto.DistributorID = Convert.ToInt32(ddlDistributorName.SelectedValue.ToString());

                                    DataSet ds1 = distributorTargetDataAccess.UpdateDistributorTargetDetail(createDistributorTargetDto);
                                    DataSet ds2 = distributorTargetDataAccess.UpdateInDistributorMonthlyBreakup(createDistributorTargetDto);

                                }

                                else if ((txtRevenue.Text != "") && (txtTonns.Text != ""))
                                {

                                    createDistributorTargetDto.Tonns = Convert.ToDecimal(txtTonns.Text);
                                    createDistributorTargetDto.Revenue = Convert.ToDecimal(txtRevenue.Text);
                                    createDistributorTargetDto.OriginalTonns = Convert.ToDecimal(txtTonns.Text);
                                    createDistributorTargetDto.OrginalRevenue = Convert.ToDecimal(txtRevenue.Text);
                                    createDistributorTargetDto.DTHeaderID = Convert.ToInt32(headerid);
                                    //createDistributorTargetDto.Percentage = Convert.ToDecimal(txtPercentage.Text);
                                    //createDistributorTargetDto.BalancePercentage = Convert.ToDecimal(txtBalancePercentage.Text);
                                    createDistributorTargetDto.ProductID = Convert.ToInt32(lblItemID.Text);
                                    createDistributorTargetDto.ASMTargetID = Convert.ToInt32(ddlTargetName.SelectedValue.ToString());

                                    createDistributorTargetDto.FromYearID = Convert.ToInt32(ddlFromYear.SelectedValue.ToString());
                                    createDistributorTargetDto.ToYearID = Convert.ToInt32(ddlToYear.SelectedValue.ToString());
                                    createDistributorTargetDto.LevelID = Convert.ToInt32(ddlLevel.SelectedValue.ToString());
                                    createDistributorTargetDto.DistributorID = Convert.ToInt32(ddlDistributorName.SelectedValue.ToString());

                                    DataSet ds1 = distributorTargetDataAccess.UpdateDistributorTargetDetail(createDistributorTargetDto);
                                    DataSet ds2 = distributorTargetDataAccess.UpdateInDistributorMonthlyBreakup(createDistributorTargetDto);

                                }
                                else
                                {

                                }


                            }


                        }



                    }

                    else
                    {
                        createDistributorTargetDto.ASMTargetID = Convert.ToInt32(Session["ASMTaregetId"].ToString());
                        createDistributorTargetDto.FromYearID = Convert.ToInt32(ddlFromYear.SelectedValue.ToString());
                        createDistributorTargetDto.ToYearID = Convert.ToInt32(ddlToYear.SelectedValue.ToString());
                        createDistributorTargetDto.LevelID = Convert.ToInt32(ddlLevel.SelectedValue.ToString());
                        createDistributorTargetDto.DistributorID = Convert.ToInt32(ddlDistributorName.SelectedValue.ToString());
                        createDistributorTargetDto.SEID = Convert.ToInt32(ddlAsmName.SelectedValue.ToString());
                        createDistributorTargetDto.StatusID = Convert.ToInt32(ddlStatus.SelectedValue.ToString());
                        createDistributorTargetDto.FromMonthID = Convert.ToInt32(ddlFromMonth.SelectedValue.ToString());
                        createDistributorTargetDto.ToMonthID = Convert.ToInt32(ddlToMonth.SelectedValue.ToString());


                        DataSet ds = distributorTargetDataAccess.InsertDistributorTargetHeader(createDistributorTargetDto);

                        if (ds != null)
                        {

                            headerid = ds.Tables[0].Rows[0]["ID"].ToString();

                            foreach (RepeaterItem item in rptDistributortarget.Items)
                            {
                                TextBox txtTonns = (TextBox)item.FindControl(("txtTonns")) as TextBox;
                                TextBox txtRevenue = (TextBox)item.FindControl("txtRevenue") as TextBox;

                                TextBox txtPercentage = (TextBox)item.FindControl("txtPercentage") as TextBox;
                                TextBox txtBalancePercentage = (TextBox)item.FindControl("txtBalancePercentage") as TextBox;
                                Label lblItemID = (Label)item.FindControl("lblItemID") as Label;

                                if ((txtTonns.Text != "") && (txtRevenue.Text == ""))
                                {
                                    txtRevenue.Text = "0";
                                    createDistributorTargetDto.Revenue = Convert.ToDecimal(txtRevenue.Text);
                                    createDistributorTargetDto.OriginalTonns = Convert.ToDecimal(txtTonns.Text);
                                    createDistributorTargetDto.OrginalRevenue = Convert.ToDecimal(txtRevenue.Text);
                                    createDistributorTargetDto.DTHeaderID = Convert.ToInt32(headerid);
                                    createDistributorTargetDto.Tonns = Convert.ToDecimal(txtTonns.Text);
                                    createDistributorTargetDto.ProductID = Convert.ToInt32(lblItemID.Text);
                                    //createDistributorTargetDto.Percentage = Convert.ToDecimal(txtPercentage.Text);

                                    createDistributorTargetDto.ASMTargetID = Convert.ToInt32(ddlTargetName.SelectedValue.ToString());
                                    createDistributorTargetDto.FromYearID = Convert.ToInt32(ddlFromYear.SelectedValue.ToString());
                                    createDistributorTargetDto.ToYearID = Convert.ToInt32(ddlToYear.SelectedValue.ToString());
                                    createDistributorTargetDto.LevelID = Convert.ToInt32(ddlLevel.SelectedValue.ToString());
                                    createDistributorTargetDto.DistributorID = Convert.ToInt32(ddlDistributorName.SelectedValue.ToString());

                                    DataSet ds1 = distributorTargetDataAccess.InsertDistributorTargetDetail(createDistributorTargetDto);
                                    DataSet ds2 = distributorTargetDataAccess.InsertInDistributorMonthlyBreakup(createDistributorTargetDto);
                                }
                                else if ((txtRevenue.Text != "") && (txtTonns.Text == ""))
                                {
                                    txtTonns.Text = "0";
                                    createDistributorTargetDto.Tonns = Convert.ToDecimal(txtTonns.Text);
                                    createDistributorTargetDto.OriginalTonns = Convert.ToDecimal(txtTonns.Text);
                                    createDistributorTargetDto.OrginalRevenue = Convert.ToDecimal(txtRevenue.Text);
                                    createDistributorTargetDto.DTHeaderID = Convert.ToInt32(headerid);
                                    createDistributorTargetDto.Revenue = Convert.ToDecimal(txtRevenue.Text);
                                    createDistributorTargetDto.ProductID = Convert.ToInt32(lblItemID.Text);
                                    createDistributorTargetDto.Percentage = Convert.ToDecimal(txtPercentage.Text);

                                    createDistributorTargetDto.ASMTargetID = Convert.ToInt32(ddlTargetName.SelectedValue.ToString());
                                    createDistributorTargetDto.FromYearID = Convert.ToInt32(ddlFromYear.SelectedValue.ToString());
                                    createDistributorTargetDto.ToYearID = Convert.ToInt32(ddlToYear.SelectedValue.ToString());
                                    createDistributorTargetDto.LevelID = Convert.ToInt32(ddlLevel.SelectedValue.ToString());
                                    createDistributorTargetDto.DistributorID = Convert.ToInt32(ddlDistributorName.SelectedValue.ToString());

                                    DataSet ds1 = distributorTargetDataAccess.InsertDistributorTargetDetail(createDistributorTargetDto);
                                    DataSet ds2 = distributorTargetDataAccess.InsertInDistributorMonthlyBreakup(createDistributorTargetDto);
                                }

                                else if ((txtRevenue.Text != "") && (txtTonns.Text != ""))
                                {

                                    createDistributorTargetDto.Tonns = Convert.ToDecimal(txtTonns.Text);
                                    createDistributorTargetDto.OriginalTonns = Convert.ToDecimal(txtTonns.Text);
                                    createDistributorTargetDto.OrginalRevenue = Convert.ToDecimal(txtRevenue.Text);
                                    createDistributorTargetDto.DTHeaderID = Convert.ToInt32(headerid);
                                    createDistributorTargetDto.Revenue = Convert.ToDecimal(txtRevenue.Text);
                                    createDistributorTargetDto.ProductID = Convert.ToInt32(lblItemID.Text);
                                    //createDistributorTargetDto.Percentage = Convert.ToDecimal(txtPercentage.Text);

                                    createDistributorTargetDto.ASMTargetID = Convert.ToInt32(ddlTargetName.SelectedValue.ToString());
                                    createDistributorTargetDto.FromYearID = Convert.ToInt32(ddlFromYear.SelectedValue.ToString());
                                    createDistributorTargetDto.ToYearID = Convert.ToInt32(ddlToYear.SelectedValue.ToString());
                                    createDistributorTargetDto.LevelID = Convert.ToInt32(ddlLevel.SelectedValue.ToString());
                                    createDistributorTargetDto.DistributorID = Convert.ToInt32(ddlDistributorName.SelectedValue.ToString());

                                    DataSet ds1 = distributorTargetDataAccess.InsertDistributorTargetDetail(createDistributorTargetDto);
                                    DataSet ds2 = distributorTargetDataAccess.InsertInDistributorMonthlyBreakup(createDistributorTargetDto);
                                }
                                else
                                {

                                }


                            }


                        }

                        ddlTargetName.SelectedIndex = 0;
                        ddlFromYear.SelectedIndex = 0;
                        ddlToYear.SelectedIndex = 0;
                        ddlLevel.SelectedIndex = 0;
                        ddlFromMonth.SelectedIndex = 0;
                        ddlToMonth.SelectedIndex = 0;
                        Session.Remove("ASMTaregetId");

                    }
                }
            }

            Response.Redirect("DistributorTargetList.aspx");
        }

        //protected void txtPercentage_TextChanged(object sender, EventArgs e)
        //{
        //    TextBox tb1 = ((TextBox)(sender));
        //    RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
        //    TextBox txtBalanceQty = (TextBox)rp1.FindControl("txtBalancePercentage");
        //    TextBox txtPercentage = (TextBox)rp1.FindControl("txtPercentage");


        //    Label lblCurrentYearTonns = (Label)rp1.FindControl("lblCurrentYearTonns");
        //    Label lblCurrentYearRevenue = (Label)rp1.FindControl("lblCurrentYearRevenue");
        //    TextBox txtTonns = (TextBox)rp1.FindControl("txtTonns");
        //    TextBox txtRevenue = (TextBox)rp1.FindControl("txtRevenue");
        //    decimal currentyeartonns = Convert.ToDecimal(lblCurrentYearTonns.Text);
        //    decimal currentyearrevenue = Convert.ToDecimal(lblCurrentYearRevenue.Text);
        //    decimal percentage = Convert.ToDecimal(txtPercentage.Text) / 100;

        //    txtTonns.Text = Convert.ToInt32(currentyeartonns * percentage).ToString();
        //    txtRevenue.Text = Convert.ToInt32(currentyearrevenue * percentage).ToString();


        //}

        protected void btnShowData_Click(object sender, EventArgs e)
        {
            btnSubmit.Visible = true;
            FillGrid();
        }

        protected void txtTonns_TextChanged(object sender, EventArgs e)
        {
            int MRP = 0;
            TextBox tb1 = ((TextBox)(sender));
            RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
            Label lblItemID = (Label)rp1.FindControl("lblItemID");
            TextBox txtTonns = (TextBox)rp1.FindControl("txtTonns");
            TextBox txtRevenue = (TextBox)rp1.FindControl("txtRevenue");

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

            decimal a = Convert.ToInt32(txtTonns.Text) * MRP;
            txtRevenue.Text = a.ToString();


            /* Start Growth calculation */

            var lblDistributorlytonns = (Label)rp1.FindControl("lblDistributorlytonns");
            var lblDistributorlyrevenue = (Label)rp1.FindControl("lblDistributorlyrevenue");
            var lblGtonns = (Label)rp1.FindControl("lblGtonns");
            var lblGRevenue = (Label)rp1.FindControl("lblGRevenue");

            if (lblDistributorlytonns.Text == "")
            {

            }
            else
            {
                decimal GTonns;
                decimal GRevenue;
                decimal DistributorCurrentyeartonns = Convert.ToDecimal(txtTonns.Text);
                decimal DistributorCurrentyearRevenue = Convert.ToDecimal(txtRevenue.Text);

                decimal LYyeartonns = Convert.ToDecimal(lblDistributorlytonns.Text);

                if (LYyeartonns != 0)
                {
                    GTonns = (DistributorCurrentyeartonns - LYyeartonns) / LYyeartonns * 100;

                    lblGtonns.Text = decimal.Round(GTonns, 2).ToString();

                }

                decimal LYyearrevenue = Convert.ToDecimal(lblDistributorlytonns.Text);

                if (LYyearrevenue != 0)
                {
                    GRevenue = (DistributorCurrentyearRevenue - LYyearrevenue) / LYyearrevenue * 100;

                    lblGRevenue.Text = decimal.Round(GRevenue, 2).ToString();
                }
            }

            /* end */

        }

        //protected void txtTonns_TextChanged(object sender, EventArgs e)
        //{
        //int MRP = 0;
        //TextBox tb1 = ((TextBox)(sender));
        //RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
        //Label lblItemID = (Label)rp1.FindControl("lblItemID");
        //TextBox txtTonns = (TextBox)rp1.FindControl("txtTonns");
        //TextBox txtRevenue = (TextBox)rp1.FindControl("txtRevenue");

        //int DealerStateID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"]);
        //if (DealerStateID == 6)
        //{
        //    distributorMonthlyBreakupDto.StateID = 6;
        //}

        //else
        //{
        //    distributorMonthlyBreakupDto.StateID = 99;
        //}
        //distributorMonthlyBreakupDto.ItemID = Convert.ToInt32(lblItemID.Text);
        //DataSet ds = dataaccess.GetMRP(distributorMonthlyBreakupDto);
        //if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
        //{
        //    MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
        //}

        //decimal a = Convert.ToInt32(txtTonns.Text) * MRP;
        //txtRevenue.Text = a.ToString();
        //}
    }
}
