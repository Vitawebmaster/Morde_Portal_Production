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
    public partial class CreateDistributorFeedBack : System.Web.UI.Page
    {
        public string headerid;
        DistributorTargetDataAccess distributorTargetDataAccess = new DistributorTargetDataAccess();
        CreateDistributorTargetDto createDistributorTargetDto = new CreateDistributorTargetDto();
        DistributorTargetMonthlyBreakupDataAccess dataaccess = new DistributorTargetMonthlyBreakupDataAccess();

        DistributorMonthlyBreakupDto distributorMonthlyBreakupDto = new DistributorMonthlyBreakupDto();
        DistributorFeedBackDataAccess distributorFeedBackDataAccess = new DistributorFeedBackDataAccess();

        CreateNationalTargetDto createNationalTargetDto = new CreateNationalTargetDto();
        CreateNationalTargetDataAccess createNationalTargetDataAccess = new CreateNationalTargetDataAccess();


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //Session.Remove("ASMTaregetId");
                FillLevel();
                FillMonth();
                FillMonth1();

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Create Distributor FeedBack";

                string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                string UserID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                FillDistributorName(DealerID);
                FillASMName(DealerID);
                Session["dealerid"] = DealerID;

                var id = Request.QueryString["idtarget"].ToString();

                var NTid = Request.QueryString["NationalTargetID"].ToString();



                Session["QueryString"] = id.ToString();

                //txtId.Text = Request.QueryString["idtarget"].ToString();

                FillTargetName(NTid);
                SetData(Convert.ToInt32(id));
                //DataSet ds = getASMTargetDetail(id);
                //Session["ASMTaregetId"] = ds.Tables[0].Rows[0]["ID"].ToString();
                hftarget.Value = id;
                SetData(Convert.ToInt32(id));

                FillYear2();
                FillYear1();
                DataSet dsDetails = new DataSet();
                SqlParameter[] parameter = new SqlParameter[2];
                parameter[0] = new SqlParameter("@operation", "GetData");
                parameter[1] = new SqlParameter("@ID", NTid);
                dsDetails = DBConnection.ExecuteDataSetSPDB("pro_cems_GetTargetName_CreateDistributor", parameter);

                ddlFromYear.SelectedValue = dsDetails.Tables[0].Rows[0]["YearID"].ToString();
                ddlToYear.SelectedValue = dsDetails.Tables[1].Rows[0]["YearID"].ToString();

                ddlFromMonth.SelectedValue = dsDetails.Tables[3].Rows[0]["ID"].ToString();
                ddlToMonth.SelectedValue = dsDetails.Tables[4].Rows[0]["ID"].ToString();
                //ddlToYear.SelectedValue = dsDetails.Tables[1].Rows[0]["YearID"].ToString();
                string Yearid = ddlFromYear.SelectedItem.Text.ToString();

                DataSet ds1 = distributorTargetDataAccess.Get_Year(Yearid);
                if (ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)

                {
                    string PreYear2id = ds1.Tables[0].Rows[1]["yearID"].ToString();
                    string PreYear1id = ds1.Tables[0].Rows[2]["yearID"].ToString();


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
            FillStatus();


            var Id1 = Convert.ToInt32(Request.QueryString["idtarget"]);
            txtId.Text = Request.QueryString["idtarget"].ToString();

            DataSet ds = distributorTargetDataAccess.GetDistributorHeaderDataById(id);



            txtId.Text = ds.Tables[0].Rows[0]["ID"].ToString();

            try
            {

                ddlTargetName.DataValueField = ds.Tables[0].Rows[0]["NationalTargetID"].ToString();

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
                ddlAsmName.DataValueField = ds.Tables[0].Rows[0]["SEID"].ToString();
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

        }

        private void FillDistributorName(string DealerID)
        {

            DataSet ds = distributorFeedBackDataAccess.GetDistributorName(DealerID);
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


        private void FillStatus()
        {

            DataSet ds = distributorFeedBackDataAccess.GetStatus();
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


        private void FillASMName(string dealerid)
        {

            DataSet ds = distributorFeedBackDataAccess.GetAsmName(dealerid);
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
                string PreYear1id = ds1.Tables[0].Rows[1]["YearID"].ToString();
                string PreYear2id = ds1.Tables[0].Rows[2]["YearID"].ToString();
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


            DataSet ds = distributorFeedBackDataAccess.GetDistributorDetails(ddlDistributorName.SelectedValue, (Session["ASMTaregetId"]).ToString());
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
                string FromMonthid = ddlFromMonth.SelectedValue.ToString();
                string FromYearid = ddlFromYear.SelectedValue.ToString();
                string ToMonthid = ddlToMonth.SelectedValue.ToString();
                string ToYearid = ddlToYear.SelectedValue.ToString();

                var id = Convert.ToInt32(Request.QueryString["idtarget"]);
                var NTID = Convert.ToInt32(Request.QueryString["NationalTargetID"]);

                Label lblItemID = e.Item.FindControl("lblItemID") as Label;
                TextBox txtTonns = e.Item.FindControl("txtTonns") as TextBox;
                TextBox txtRevenue = e.Item.FindControl("txtRevenue") as TextBox;
                //TextBox txtPercentage = e.Item.FindControl("txtPercentage") as TextBox;
                //TextBox txtBalancePercentage = e.Item.FindControl("txtBalancePercentage") as TextBox;

                Label lblPrevious2Tonns = e.Item.FindControl("lblPrevious2Tonns") as Label;
                Label lblPrevious2Revenue = e.Item.FindControl("lblPrevious2Revenue") as Label;
                Label lblPrevious1Tonns = e.Item.FindControl("lblPrevious1Tonns") as Label;
                Label lblPrevious1Revenue = e.Item.FindControl("lblPrevious1Revenue") as Label;
                Label lblCurrentYearTonns = e.Item.FindControl("lblCurrentYearTonns") as Label;
                Label lblCurrentYearRevenue = e.Item.FindControl("lblCurrentYearRevenue") as Label;
                //Label lblAsmPercentage = e.Item.FindControl("lblAsmPercentage") as Label;

                Label lblDistributorTonns = e.Item.FindControl("lblDistributorTonns") as Label;
                Label lblDistributorRevenue = e.Item.FindControl("lblDistributorRevenue") as Label;

                TextBox txtDistributorFeedBackTonn = e.Item.FindControl("txtDistributorFeedBackTonn") as TextBox;
                TextBox txtDistributorFeedBackRevenue = e.Item.FindControl("txtDistributorFeedBackRevenue") as TextBox;

               // DataSet dsdetaiil = distributorFeedBackDataAccess.GetDistributorDetailDataById(NTID, lblItemID.Text, Convert.ToInt32(Session["PreYear1Id"]), Convert.ToInt32(Session["PreYear2Id"]), Convert.ToInt32(Session["CurrentYearId"]), Convert.ToInt32(ddlDistributorName.SelectedValue));

               // if (dsdetaiil.Tables[0] != null && dsdetaiil.Tables[0].Rows.Count > 0)
               // {
                    //lblPrevious2Tonns.Text = dsdetaiil.Tables[0].Rows[0]["Tonns2"].ToString();
                    //lblPrevious2Revenue.Text = dsdetaiil.Tables[0].Rows[0]["Revenue2"].ToString();
                    //lblPrevious1Tonns.Text = dsdetaiil.Tables[0].Rows[0]["Tonns1"].ToString();
                    //lblPrevious1Revenue.Text = dsdetaiil.Tables[0].Rows[0]["Revenue1"].ToString();
                    //lblCurrentYearTonns.Text = dsdetaiil.Tables[0].Rows[0]["CurrentTonns"].ToString();
                    //lblCurrentYearRevenue.Text = dsdetaiil.Tables[0].Rows[0]["CurrentRevenue"].ToString();
                    //lblAsmPercentage.Text = dsdetaiil.Tables[0].Rows[0]["Percentage"].ToString();
                   // lblDistributorTonns.Text = dsdetaiil.Tables[0].Rows[0]["DistributorTonns"].ToString();
                    //lblDistributorRevenue.Text = dsdetaiil.Tables[0].Rows[0]["DistributorRevenue"].ToString();
               // }

                DataSet dsCurrent = distributorTargetDataAccess.GetCurrentYearData(NTID, lblItemID.Text, Convert.ToInt32(Session["CurrentYearId"]), Convert.ToInt32(ddlDistributorName.SelectedValue));

                if (dsCurrent.Tables[0].Rows.Count > 0)
                {
                    lblCurrentYearTonns.Text = dsCurrent.Tables[0].Rows[0]["CurrentTonns"].ToString();
                    lblCurrentYearRevenue.Text = dsCurrent.Tables[0].Rows[0]["CurrentRevenue"].ToString();
                }


                DataSet dsDTdata = distributorFeedBackDataAccess.GetDistributorPreviousData(lblItemID.Text, Convert.ToInt32(Session["PreYear1Id"]), Convert.ToInt32(ddlDistributorName.SelectedValue));

                if (dsDTdata.Tables[0].Rows.Count > 0)
                {
                    lblDistributorTonns.Text = dsDTdata.Tables[0].Rows[0]["DistributorTonns"].ToString();
                    lblDistributorRevenue.Text = dsDTdata.Tables[0].Rows[0]["DistributorRevenue"].ToString();
                }

                DataSet dsnew = distributorFeedBackDataAccess.GetPreviousDataNew(lblItemID.Text, FromMonthid, FromYearid, ToMonthid, ToYearid, ddlDistributorName.SelectedValue, (NTID).ToString());

                //if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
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
                //    DataSet dsd = distributorTargetDataAccess.GetData(NTID, lblItemID.Text, Convert.ToInt32(Session["PreYear1Id"]), Convert.ToInt32(Session["PreYear2Id"]), Convert.ToInt32(Session["CurrentYearId"]), Convert.ToInt32(ddlDistributorName.SelectedValue));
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

                DataSet d1 = distributorFeedBackDataAccess.CheackStatus_distributor(Convert.ToInt32(Session["ASMTaregetId"]));

                if (d1.Tables != null && d1.Tables[0].Rows.Count > 0)
                {
                    bool ID = Convert.ToBoolean(d1.Tables[0].Rows[0]["DistributorStatus"]);
                    if (ID != false)
                    {
                        DataSet ds = distributorTargetDataAccess.GetDistributorTonnsRevenue(id, lblItemID.Text);
                        if (ds.Tables != null && ds.Tables[0].Rows.Count > 0)

                        {
                            txtDistributorFeedBackTonn.Text = ds.Tables[0].Rows[0]["Tonns"].ToString();
                            txtDistributorFeedBackRevenue.Text = ds.Tables[0].Rows[0]["Revenue"].ToString();
                            //txtPercentage.Text = ds.Tables[0].Rows[0]["Percentage"].ToString();
                        }

                    }
                }

                //DataSet ds = distributorTargetDataAccess.GetDistributorTonnsRevenue(id, lblItemID.Text);
                //if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                //{
                //    txtDistributorFeedBackTonn.Text = ds.Tables[0].Rows[0]["Tonns"].ToString();
                //    txtDistributorFeedBackRevenue.Text = ds.Tables[0].Rows[0]["Revenue"].ToString();
                //    txtPercentage.Text = ds.Tables[0].Rows[0]["Percentage"].ToString();
                //}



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
            if (btnSubmit.Text == "Save")
            {
                var id = Request.QueryString["idtarget"].ToString();
                createDistributorTargetDto.ID = Convert.ToInt32(id);
                createDistributorTargetDto.StatusID = Convert.ToInt32(ddlStatus.SelectedValue);
                createDistributorTargetDto.DistributorID = Convert.ToInt32(ddlDistributorName.SelectedValue);
                DataSet ds = distributorFeedBackDataAccess.UpdateDistributorFeedBack(createDistributorTargetDto);

                foreach (RepeaterItem item in rptDistributortarget.Items)
                {
                    Label lblItemID = (Label)item.FindControl("lblItemID") as Label;
                    TextBox txtDistributorFeedBackTonn = (TextBox)item.FindControl(("txtDistributorFeedBackTonn")) as TextBox;
                    TextBox txtDistributorFeedBackRevenue = (TextBox)item.FindControl("txtDistributorFeedBackRevenue") as TextBox;
                    createDistributorTargetDto.DTHeaderID = Convert.ToInt32(id);

                    createDistributorTargetDto.Tonns = Convert.ToDecimal(txtDistributorFeedBackTonn.Text);
                    createDistributorTargetDto.Revenue = Convert.ToDecimal(txtDistributorFeedBackRevenue.Text);
                    createDistributorTargetDto.ProductID = Convert.ToInt32(lblItemID.Text);
                    DataSet ds1 = distributorFeedBackDataAccess.NewUpdateDistributorFeedBack(createDistributorTargetDto);
                }

                Response.Redirect("DistributorFeedBackList.aspx");
            }
        }

        //protected void txtPercentage_TextChanged(object sender, EventArgs e)
        //{
        //    TextBox tb1 = ((TextBox)(sender));
        //    RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
        //    TextBox txtBalanceQty = (TextBox)rp1.FindControl("txtBalancePercentage");
        //    TextBox txtPercentage = (TextBox)rp1.FindControl("txtPercentage");
        //    Label lblCurrentYearTonns = (Label)rp1.FindControl("lblCurrentYearTonns");
        //    Label lblCurrentYearRevenue = (Label)rp1.FindControl("lblCurrentYearRevenue");
        //    TextBox txtDistributorFeedBackTonn = (TextBox)rp1.FindControl("txtDistributorFeedBackTonn");
        //    TextBox txtDistributorFeedBackRevenue = (TextBox)rp1.FindControl("txtDistributorFeedBackRevenue");
        //    decimal currentyeartonns = Convert.ToDecimal(lblCurrentYearTonns.Text);
        //    decimal currentyearrevenue = Convert.ToDecimal(lblCurrentYearRevenue.Text);
        //    decimal percentage = Convert.ToDecimal(txtPercentage.Text) / 100;

        //    txtDistributorFeedBackTonn.Text = Convert.ToInt32(currentyeartonns * percentage).ToString();
        //    txtDistributorFeedBackRevenue.Text = Convert.ToInt32(currentyearrevenue * percentage).ToString();


        //}

        protected void btnShowData_Click(object sender, EventArgs e)
        {
            btnSubmit.Visible = true;
            FillGrid();
        }

        protected void txtDistributorFeedBackTonn_TextChanged(object sender, EventArgs e)
        {
            int MRP = 0;
            TextBox tb1 = ((TextBox)(sender));
            RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
            Label lblItemID = (Label)rp1.FindControl("lblItemID");
            TextBox txtDistributorFeedBackRevenue = (TextBox)rp1.FindControl("txtDistributorFeedBackRevenue");
            TextBox txtDistributorFeedBackTonn = (TextBox)rp1.FindControl("txtDistributorFeedBackTonn");


            createNationalTargetDto.ItemID = Convert.ToInt32(lblItemID.Text);
            DataSet ds = createNationalTargetDataAccess.GetMRP(createNationalTargetDto);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
            }
            decimal a = Convert.ToDecimal(txtDistributorFeedBackTonn.Text) * MRP;
            txtDistributorFeedBackRevenue.Text = a.ToString();

            Label lblDistributorTonns = (Label)rp1.FindControl("lblDistributorTonns");
            Label lblDistributorRevenue = (Label)rp1.FindControl("lblDistributorRevenue");
            Label lblGtonns = (Label)rp1.FindControl("lblGtonns");
            Label lblGRevenue = (Label)rp1.FindControl("lblGRevenue");

            if (lblDistributorTonns.Text == "")
            {

            }
            else
            {
                decimal GTonns;
                decimal GRevenue;
                decimal Ds_Feedbacktonns = Convert.ToDecimal(txtDistributorFeedBackTonn.Text);
                decimal Ds_FeedbacktonnsRevenue = Convert.ToDecimal(txtDistributorFeedBackRevenue.Text);

                decimal LYyeartonns = Convert.ToDecimal(lblDistributorTonns.Text);

                if (LYyeartonns != 0)
                {
                    GTonns = (Ds_Feedbacktonns - LYyeartonns) / LYyeartonns * 100;

                    lblGtonns.Text = decimal.Round(GTonns, 2).ToString();

                }

                decimal LYyearrevenue = Convert.ToDecimal(lblDistributorRevenue.Text);

                if (LYyearrevenue != 0)
                {
                    GRevenue = (Ds_FeedbacktonnsRevenue - LYyearrevenue) / LYyearrevenue * 100;

                    lblGRevenue.Text = decimal.Round(GRevenue, 2).ToString();
                }
            }
        }
    }
}
