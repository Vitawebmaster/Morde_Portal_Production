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
using DataAccess;

namespace CEMS.WebView
{
    public partial class ASMFeedBack : System.Web.UI.Page
    {
        public string headerid;
        CreateAsmTargetDataAccess createAsmTargetDataAccess = new CreateAsmTargetDataAccess();
        CreateAsmTargetDto createAsmTargetDto = new CreateAsmTargetDto();
        CreateNationalTargetDto cndto = new CreateNationalTargetDto();

        CreateNationalTargetDto createNationalTargetDto = new CreateNationalTargetDto();
        CreateNationalTargetDataAccess createNationalTargetDataAccess = new CreateNationalTargetDataAccess();
        ASMFeedBackDataAccess asmfeedbackdataaccess = new ASMFeedBackDataAccess();

        public int a;

        public object TextBox1 { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //btnCheckIn.Visible = false;
                //btnCheckOut.Visible = false;
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "ASM FeedBack";

                FillLevel();
                FillStatus();
                FillMonth();
                FillMonth1();

                string UserID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                FillAsmName(UserID);
                Session["userid"] = UserID;


                var id = Request.QueryString["idtarget"].ToString();

                var NTid = Request.QueryString["NationalTargetID"].ToString();


                FillTargetName(NTid);
                SetData(Convert.ToInt32(id));
                hftarget.Value = ddlTargetName.SelectedValue.ToString();
                FillYear2();
                FillYear1();
                DataSet dsDetails = new DataSet();
                SqlParameter[] parameter = new SqlParameter[2];
                parameter[0] = new SqlParameter("@operation", "GetData");
                parameter[1] = new SqlParameter("@ID", hftarget.Value);
                dsDetails = DBConnection.ExecuteDataSetSPDB("pro_cems_GetTargetName_CreateASMTarget", parameter);

                ddlFromYear.SelectedValue = dsDetails.Tables[0].Rows[0]["YearID"].ToString();
                ddlToYear.SelectedValue = dsDetails.Tables[1].Rows[0]["YearID"].ToString();
                ddlFromMonth.SelectedValue = dsDetails.Tables[3].Rows[0]["ID"].ToString();
                ddlToMonth.SelectedValue = dsDetails.Tables[4].Rows[0]["ID"].ToString();
                string Yearid = ddlToYear.SelectedItem.Text.ToString();

                DataSet ds1 = createAsmTargetDataAccess.GetYear(Yearid);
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
            FillMonth();
            FillMonth1();


            var Id1 = Convert.ToInt32(Request.QueryString["id"]);
            txtId.Text = Request.QueryString["id"];

            DataSet ds = createAsmTargetDataAccess.GetAsmHeaderDataById(id);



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
                ddlAsm.SelectedValue = ds.Tables[0].Rows[0]["ASMID"].ToString();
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
            catch (Exception)
            {

                throw;
            }

            try
            {
                ddlToMonth.SelectedValue = ds.Tables[0].Rows[0]["ToMonthID"].ToString();
            }
            catch (Exception)
            {

                throw;
            }

        }

        private void FillYear1()
        {

            DataSet ds = createAsmTargetDataAccess.GetYear1();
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

            DataSet ds = createAsmTargetDataAccess.GetYear2();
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


        private void FillTargetName(string id)
        {

            DataSet ds = createAsmTargetDataAccess.GetTargetName(id);
            if (Common.IsValidDataSet(ds))
            {
                ddlTargetName.DataSource = ds;
                ddlTargetName.DataTextField = "TargetName";
                ddlTargetName.DataValueField = "ID";
                ddlTargetName.DataBind();
            }
            else
            {
                ddlTargetName.DataSource = null;
                ddlTargetName.DataBind();
            }

        }


        private void FillStatus()
        {

            DataSet ds = createAsmTargetDataAccess.GetStatus();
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


        private void FillTargetNameNew(string id)
        {

            DataSet ds = asmfeedbackdataaccess.GetTargetNameForEdit(id);
            if (Common.IsValidDataSet(ds))
            {
                ddlTargetName.DataSource = ds;
                ddlTargetName.DataTextField = "TargetName";
                ddlTargetName.DataValueField = "ID";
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

            DataSet ds = createAsmTargetDataAccess.GetLevel();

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

        private void FillAsmName(string UserID)
        {

            DataSet ds = asmfeedbackdataaccess.GetASMName(UserID);
            if (Common.IsValidDataSet(ds))
            {
                ddlAsm.DataSource = ds;
                ddlAsm.DataTextField = "Name";
                ddlAsm.DataValueField = "UserID";
                ddlAsm.DataBind();
            }
            else
            {
                ddlAsm.DataSource = null;
                ddlAsm.DataBind();
            }



        }

        //protected void ddlTargetName_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    hftarget.Value = ddlTargetName.SelectedValue.ToString();
        //    FillYear2();
        //    FillYear1();
        //    DataSet dsDetails = new DataSet();
        //    SqlParameter[] parameter = new SqlParameter[2];
        //    parameter[0] = new SqlParameter("@operation", "GetData");
        //    parameter[1] = new SqlParameter("@ID", hftarget.Value);
        //    dsDetails = DBConnection.ExecuteDataSetSPDB("pro_cems_GetTargetName_CreateASMTarget", parameter);

        //    ddlFromYear.SelectedValue = dsDetails.Tables[0].Rows[0]["YearID"].ToString();
        //    ddlToYear.SelectedValue = dsDetails.Tables[1].Rows[0]["YearID"].ToString();
        //    string Yearid = ddlToYear.SelectedItem.Text.ToString();

        //    DataSet ds1 = createAsmTargetDataAccess.GetYear(Yearid);
        //    if (ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)

        //    {
        //        string PreYear1id = ds1.Tables[0].Rows[2]["YearID"].ToString();
        //        string PreYear2id = ds1.Tables[0].Rows[1]["YearID"].ToString();

        //        string CurrentYearid = ds1.Tables[0].Rows[0]["YearID"].ToString();

        //        Session["PreYear1Id"] = PreYear1id;
        //        Session["PreYear2Id"] = PreYear2id;
        //        Session["CurrentYearId"] = CurrentYearid;
        //        string PreYearName1 = ds1.Tables[0].Rows[2]["Year"].ToString();
        //        string PreYearName2 = ds1.Tables[0].Rows[1]["Year"].ToString();
        //        string Currentyearname = ds1.Tables[0].Rows[0]["Year"].ToString();
        //        Session["PreYearName1"] = PreYearName1;
        //        Session["PreYearName2"] = PreYearName2;
        //        Session["CurrentYearName"] = Currentyearname;


        //    }

        //}

        private void FillGrid()
        {
            hftarget.Value = ddlTargetName.SelectedValue.ToString();
            var NTid = Request.QueryString["NationalTargetID"].ToString();
            string FromMonthID = ddlFromMonth.SelectedValue;
            string ToMonthID = ddlToMonth.SelectedValue;
            string FromYearID = ddlFromYear.SelectedValue;
            string ToYearID = ddlToYear.SelectedValue;

            Session["FMI"] = FromMonthID.ToString();
            Session["TMI"] = ToMonthID.ToString();

            var id = Request.QueryString["idtarget"].ToString();
            FillYear2();
            FillYear1();
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@operation", "GetData");
            parameter[1] = new SqlParameter("@ID", hftarget.Value);
            dsDetails = DBConnection.ExecuteDataSetSPDB("pro_cems_GetTargetName_CreateASMTarget", parameter);

            ddlFromYear.SelectedValue = dsDetails.Tables[0].Rows[0]["YearID"].ToString();
            ddlToYear.SelectedValue = dsDetails.Tables[1].Rows[0]["YearID"].ToString();
            string Yearid = ddlFromYear.SelectedItem.Text.ToString();

            DataSet ds1 = createAsmTargetDataAccess.GetYear(Yearid);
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


            DataSet ds = asmfeedbackdataaccess.FillGrid(NTid);
            if (Common.IsValidDataSet(ds))
            {
                rptAsmtarget.DataSource = ds;
                rptAsmtarget.DataBind();
                Session["Dataset"] = ds;
            }
            else
            {
                rptAsmtarget.DataSource = null;
                rptAsmtarget.DataBind();
            }

        }


        protected void rptAsmtarget_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            string FromMonthid = ddlFromMonth.SelectedValue.ToString();
            string FromYearid = ddlFromYear.SelectedValue.ToString();
            string ToMonthid = ddlToMonth.SelectedValue.ToString();
            string ToYearid = ddlToYear.SelectedValue.ToString();

            int count = 0;
            if (e.Item.ItemType == ListItemType.Header)
            {

                hfasmname.Value = ddlAsm.SelectedItem.Text;
                Session["AsmName"] = hfasmname.Value;
                Label lblPrevious2 = rptAsmtarget.Controls[0].Controls[0].FindControl("lblPrevious2") as Label;
                lblPrevious2.Text = ddlFromMonth.SelectedItem.Text + "-" + ddlToMonth.SelectedItem.Text + "(" + Session["PreYearName2"].ToString() + ")";
                Label lblPrevious1 = rptAsmtarget.Controls[0].Controls[0].FindControl("lblPrevious1") as Label;
                lblPrevious1.Text = ddlFromMonth.SelectedItem.Text + "-" + ddlToMonth.SelectedItem.Text + "(" + Session["PreYearName1"].ToString() + ")";

                Label lblAsmname = rptAsmtarget.Controls[0].Controls[0].FindControl("lblAsmname") as Label;
                //lblAsmname.Text = Session["AsmName"].ToString();
                lblAsmname.Text = ddlAsm.SelectedItem.Text;

            }

            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var targetid = Convert.ToInt32(Request.QueryString["idtarget"]);
                var NTID = Convert.ToInt32(Request.QueryString["NationalTargetID"]);
                Label lblItemID = e.Item.FindControl("lblItemID") as Label;
                TextBox txtTonns = e.Item.FindControl("txtTonns") as TextBox;
                TextBox txtRevenue = e.Item.FindControl("txtRevenue") as TextBox;
                TextBox txtPercentage = e.Item.FindControl("txtPercentage") as TextBox;
                TextBox txtBalancePercentage = e.Item.FindControl("txtBalancePercentage") as TextBox;


                Label lblASMTonn = e.Item.FindControl("lblASMTonn") as Label;
                Label lblASMRevenue = e.Item.FindControl("lblASMRevenue") as Label;

                TextBox txtASMFeedBackTonn = e.Item.FindControl("txtASMFeedBackTonn") as TextBox;
                TextBox txtASMFeedBackRevenue = e.Item.FindControl("txtASMFeedBackRevenue") as TextBox;

                DataSet ds = asmfeedbackdataaccess.GetDetailOfPreviousYear(NTID, lblItemID.Text, Convert.ToInt32(Session["PreYear1Id"]), Convert.ToInt32(Session["PreYear2Id"]), Convert.ToInt32(Session["CurrentYearId"]), Convert.ToInt32(Session["userid"]), Convert.ToInt32(Session["FMI"]), Convert.ToInt32(Session["TMI"]));

                Label lblPrevious2Tonns = e.Item.FindControl("lblPrevious2Tonns") as Label;
                Label lblPrevious2Revenue = e.Item.FindControl("lblPrevious2Revenue") as Label;
                Label lblPrevious1Tonns = e.Item.FindControl("lblPrevious1Tonns") as Label;
                Label lblPrevious1Revenue = e.Item.FindControl("lblPrevious1Revenue") as Label;
                Label lblCurrentYearTonns = e.Item.FindControl("lblCurrentYearTonns") as Label;
                Label lblCurrentYearRevenue = e.Item.FindControl("lblCurrentYearRevenue") as Label;


                if (ds.Tables[0].Rows.Count > 0)
                {
                    //lblPrevious2Tonns.Text = ds.Tables[0].Rows[0]["Tonns2"].ToString();
                    //lblPrevious2Revenue.Text = ds.Tables[0].Rows[0]["Revenue2"].ToString();
                    //lblPrevious1Tonns.Text = ds.Tables[0].Rows[0]["Tonns1"].ToString();
                    //lblPrevious1Revenue.Text = ds.Tables[0].Rows[0]["Revenue1"].ToString();
                    lblCurrentYearTonns.Text = ds.Tables[0].Rows[0]["CurrentTonns"].ToString();
                    lblCurrentYearRevenue.Text = ds.Tables[0].Rows[0]["CurrentRevenue"].ToString();
                    lblASMTonn.Text = ds.Tables[0].Rows[0]["ASMTonns"].ToString();
                    lblASMRevenue.Text = ds.Tables[0].Rows[0]["ASMRevenue"].ToString();

                    //txtPercentage.Text = ds.Tables[0].Rows[0]["Percentage"].ToString();
                    //if (lblItemID.Text != "")
                    //{
                    //    //DataSet ds1 = createAsmTargetDataAccess.GetDetails(Session["PreYear1Id"].ToString(), Session["PreYear2Id"].ToString(), Convert.ToInt32(lblItemID.Text), Convert.ToInt32(Session["FMI"]), Convert.ToInt32(Session["TMI"]));
                    //    DataSet ds1= createAsmTargetDataAccess.GetDetails(Session["PreYear1Id"].ToString(), Session["PreYear2Id"].ToString(), Convert.ToInt32(lblItemID.Text), Convert.ToInt32(Session["FMI"]), Convert.ToInt32(Session["TMI"]));
                    //    lblPrevious1Tonns.Text = ds1.Tables[0].Rows[0]["Tonns1"].ToString();
                    //    lblPrevious1Revenue.Text = ds1.Tables[0].Rows[0]["Revenue1"].ToString();
                    //    lblPrevious2Tonns.Text = ds1.Tables[1].Rows[0]["Tonns2"].ToString();
                    //    lblPrevious2Revenue.Text = ds1.Tables[1].Rows[0]["Revenue2"].ToString();
                    //}
                }


                //if (lblItemID.Text != "")
                //{

                //    DataSet ds1 = createAsmTargetDataAccess.GetDetails(Session["PreYear1Id"].ToString(), Session["PreYear2Id"].ToString(), Convert.ToInt32(lblItemID.Text), Convert.ToInt32(Session["FMI"]), Convert.ToInt32(Session["TMI"]));
                //    if (ds1.Tables[0].Rows.Count > 0)
                //    {
                //        lblPrevious1Tonns.Text = ds1.Tables[0].Rows[0]["Tonns1"].ToString();
                //        lblPrevious1Revenue.Text = ds1.Tables[0].Rows[0]["Revenue1"].ToString();
                //    }

                //    if (ds1.Tables[1].Rows.Count > 0)
                //    {
                //        lblPrevious2Tonns.Text = ds1.Tables[1].Rows[0]["Tonns2"].ToString();
                //        lblPrevious2Revenue.Text = ds1.Tables[1].Rows[0]["Revenue2"].ToString();
                //    }

                //}

                DataSet dsnew = asmfeedbackdataaccess.GetPreviousDataNew(lblItemID.Text, FromMonthid, FromYearid, ToMonthid, ToYearid, Session["userid"].ToString());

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


                DataSet d1 = asmfeedbackdataaccess.CheackStatus(Convert.ToInt32(hftarget.Value));

                if (d1.Tables != null && d1.Tables[0].Rows.Count > 0)
                {
                    bool id = Convert.ToBoolean(d1.Tables[0].Rows[0]["ASMStatus"]);
                    if (id == true)
                    {
                        DataSet dsdetaiil = asmfeedbackdataaccess.GetAsmFeedBackTonnsRevenue(targetid, Convert.ToInt32(lblItemID.Text));
                        if (dsdetaiil.Tables != null && dsdetaiil.Tables[0].Rows.Count > 0)

                        {
                            txtASMFeedBackTonn.Text = dsdetaiil.Tables[0].Rows[0]["Tonns"].ToString();
                            txtASMFeedBackRevenue.Text = dsdetaiil.Tables[0].Rows[0]["Revenue"].ToString();

                        }

                    }
                }

                //hftarget.Value = ddlTargetName.SelectedValue;

                //DataSet ds1 = createAsmTargetDataAccess.GetBalancePercentage(Convert.ToInt32(lblItemID.Text), Convert.ToInt32(hftarget.Value));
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
                createAsmTargetDto.ID = Convert.ToInt32(id);
                createAsmTargetDto.StatusID = Convert.ToInt32(ddlStatus.SelectedValue);
                createAsmTargetDto.ASMID = Convert.ToInt32(ddlAsm.SelectedValue);
                DataSet ds = asmfeedbackdataaccess.UpdateASMFeedBack(createAsmTargetDto);

                foreach (RepeaterItem item in rptAsmtarget.Items)
                {
                    Label lblItemID = (Label)item.FindControl("lblItemID") as Label;
                    TextBox txtASMFeedBackTonn = (TextBox)item.FindControl(("txtASMFeedBackTonn")) as TextBox;
                    TextBox txtASMFeedBackRevenue = (TextBox)item.FindControl("txtASMFeedBackRevenue") as TextBox;
                    createAsmTargetDto.ID = Convert.ToInt32(id);
                    if (txtASMFeedBackTonn.Text != "")
                    {
                        createAsmTargetDto.Tonns = Convert.ToDecimal(txtASMFeedBackTonn.Text);
                        createAsmTargetDto.Revenue = Convert.ToDecimal(txtASMFeedBackRevenue.Text);

                    }

                    createAsmTargetDto.ProductID = Convert.ToInt32(lblItemID.Text);
                    DataSet ds1 = asmfeedbackdataaccess.NewUpdateASMFeedBack(createAsmTargetDto);
                }

                Response.Redirect("ASMFeedBackList1.aspx");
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
        //    TextBox txtTonns = (TextBox)rp1.FindControl("txtTonns");
        //    TextBox txtRevenue = (TextBox)rp1.FindControl("txtRevenue");

        //    decimal currentyeartonns = Convert.ToDecimal(lblCurrentYearTonns.Text);
        //    decimal currentyearrevenue = Convert.ToDecimal(lblCurrentYearRevenue.Text);
        //    decimal percentage = Convert.ToDecimal(txtPercentage.Text) / 100;

        //    txtTonns.Text = Convert.ToDecimal(currentyeartonns * percentage).ToString();
        //    txtRevenue.Text = Convert.ToDecimal(currentyearrevenue * percentage).ToString();

        //}

        //protected void txtTonns_TextChanged(object sender, EventArgs e)
        //{
        //    int MRP = 0;
        //    TextBox tb1 = ((TextBox)(sender));
        //    RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
        //    Label lblItemID = (Label)rp1.FindControl("lblItemID");
        //    TextBox txtRevenue = (TextBox)rp1.FindControl("txtRevenue");
        //    TextBox txtTonns = (TextBox)rp1.FindControl("txtTonns");

        //    createNationalTargetDto.ItemID = Convert.ToInt32(lblItemID.Text);
        //    DataSet ds = createNationalTargetDataAccess.GetMRP(createNationalTargetDto);
        //    if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
        //    {
        //        MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
        //    }
        //    decimal a = Convert.ToDecimal(txtTonns.Text) * MRP;
        //    txtRevenue.Text = a.ToString();
        //}

        protected void btnShowData_Click(object sender, EventArgs e)
        {
            btnSubmit.Visible = true;
            string UserID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            hftarget.Value = ddlTargetName.SelectedValue.ToString();
            createAsmTargetDto.targetid = Convert.ToInt32(hftarget.Value);

            FillGrid();
        }

        protected void btnCheckIn_Click(object sender, EventArgs e)
        {
            string lockstatus = "0";
            string a = ddlTargetName.SelectedItem.Text;
            string UserID = "0";
            DataSet dsdetaiil = createAsmTargetDataAccess.UpdateLockStatus(a, UserID, lockstatus);
            foreach (RepeaterItem ri in rptAsmtarget.Items)
            {
                TextBox txtBalancePercentage = (TextBox)ri.FindControl("txtBalancePercentage");
                TextBox txtPercentage = (TextBox)ri.FindControl("txtPercentage");
                TextBox txtTonns = (TextBox)ri.FindControl("txtTonns");
                TextBox txtRevenue = (TextBox)ri.FindControl("txtRevenue");
                txtBalancePercentage.Enabled = false;
                txtPercentage.Enabled = false;
                txtTonns.Enabled = false;
            }
        }

        protected void btnCheckOut_Click(object sender, EventArgs e)
        {
            string lockstatus = "1";
            string a = ddlTargetName.SelectedItem.Text;
            string UserID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            DataSet dsdetaiil = createAsmTargetDataAccess.UpdateLockStatus(a, UserID, lockstatus);
            foreach (RepeaterItem ri in rptAsmtarget.Items)
            {
                TextBox txtBalancePercentage = (TextBox)ri.FindControl("txtBalancePercentage");
                TextBox txtPercentage = (TextBox)ri.FindControl("txtPercentage");
                TextBox txtTonns = (TextBox)ri.FindControl("txtTonns");
                TextBox txtRevenue = (TextBox)ri.FindControl("txtRevenue");
                txtBalancePercentage.Enabled = true;
                txtPercentage.Enabled = true;
                txtTonns.Enabled = true;
            }
        }

        protected void txtASMFeedBackTonn_TextChanged(object sender, EventArgs e)
        {
            int MRP = 0;
            TextBox tb1 = ((TextBox)(sender));
            RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
            Label lblItemID = (Label)rp1.FindControl("lblItemID");
            TextBox txtASMFeedBackRevenue = (TextBox)rp1.FindControl("txtASMFeedBackRevenue");
            TextBox txtASMFeedBackTonn = (TextBox)rp1.FindControl("txtASMFeedBackTonn");

            createNationalTargetDto.ItemID = Convert.ToInt32(lblItemID.Text);
            DataSet ds = createNationalTargetDataAccess.GetMRP(createNationalTargetDto);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
            }
            decimal a = Convert.ToDecimal(txtASMFeedBackTonn.Text) * MRP;
            txtASMFeedBackRevenue.Text = a.ToString();



            //Calculation of Growth

            Label lblASMTonn = (Label)rp1.FindControl("lblASMTonn");
            Label lblASMRevenue = (Label)rp1.FindControl("lblASMRevenue");
            Label lblGtonns = (Label)rp1.FindControl("lblGtonns");
            Label lblGRevenue = (Label)rp1.FindControl("lblGRevenue");

            if (lblASMTonn.Text == "")
            {

            }
            else
            {
                decimal GTonns;
                decimal GRevenue;
                decimal asmCurrentyeartonns = Convert.ToDecimal(txtASMFeedBackTonn.Text);
                decimal asmCurrentyearRevenue = Convert.ToDecimal(txtASMFeedBackRevenue.Text);

                decimal LYyeartonns = Convert.ToDecimal(lblASMTonn.Text);

                if (LYyeartonns != 0)
                {
                    GTonns = (asmCurrentyeartonns - LYyeartonns) / LYyeartonns * 100;

                    lblGtonns.Text = decimal.Round(GTonns, 2).ToString();

                }

                decimal LYyearrevenue = Convert.ToDecimal(lblASMRevenue.Text);

                if (LYyearrevenue != 0)
                {
                    GRevenue = (asmCurrentyearRevenue - LYyearrevenue) / LYyearrevenue * 100;

                    lblGRevenue.Text = decimal.Round(GRevenue, 2).ToString();
                }
            }

        }
    }
}
