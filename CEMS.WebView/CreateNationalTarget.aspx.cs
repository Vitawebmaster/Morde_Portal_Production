using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DTO;
using CEMS.DataAccess;
using System.Data;
using System.Configuration;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;
using System.Collections;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class CreateNationalTarget : System.Web.UI.Page
    {
        public string Total;
        public string headerid;
        CreateNationalTargetDto createNationalTargetDto = new CreateNationalTargetDto();
        CreateNationalTargetDataAccess createNationalTargetDataAccess = new CreateNationalTargetDataAccess();


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SetData();
                FillMethod();
                FillYear();
                FillYear1();
                FillLevel();
                FillMonth();
                FillMonth1();
                var HeaderId = Convert.ToInt32(Request.QueryString["ID"]);
                Session["QueryString"] = HeaderId.ToString();

                txtId.Text = Request.QueryString["Id"].ToString();
                if (HeaderId > 0)
                {
                    SetData(HeaderId);
                }
            }
        }

        private void SetData()
        {

            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Create National Target";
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

        private void FillMethod()
        {

            DataSet ds = createNationalTargetDataAccess.GetMethod();
            if (Common.IsValidDataSet(ds))
            {
                ddlMethod.DataSource = ds;
                ddlMethod.DataTextField = "Title";
                ddlMethod.DataValueField = "ID";
                ddlMethod.DataBind();
            }
            else
            {
                ddlMethod.DataSource = null;
                ddlMethod.DataBind();
            }

            ddlMethod.Items.Insert(0, new ListItem("Select", "0"));

        }

        private void FillYear()
        {

            DataSet ds = createNationalTargetDataAccess.GetYear();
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

            ddlFromYear.Items.Insert(0, new ListItem("Select", "0"));

        }


        private void FillYear1()
        {

            DataSet ds = createNationalTargetDataAccess.GetYear();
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

            ddlToYear.Items.Insert(0, new ListItem("Select", "0"));

        }

        private void FillLevel()
        {

            DataSet ds = createNationalTargetDataAccess.GetLevel();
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



        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            if (btnSubmit.Text == "Save")
            {

                if (Convert.ToInt32(txtId.Text) > 0)
                {
                    createNationalTargetDto.ID = Convert.ToInt32(txtId.Text);
                    createNationalTargetDto.TargetName = txtTargetName.Text;
                    //createNationalTargetDto.MethodID = Convert.ToInt32(ddlMethod.SelectedValue.ToString());
                    createNationalTargetDto.FromYearID = Convert.ToInt32(ddlFromYear.SelectedValue.ToString());
                    createNationalTargetDto.ToYearID = Convert.ToInt32(ddlToYear.SelectedValue.ToString());
                    createNationalTargetDto.LevelID = Convert.ToInt32(ddlLevel.SelectedValue.ToString());
                    createNationalTargetDto.StatusID = Convert.ToInt32(ddlMethod.SelectedValue.ToString());
                    createNationalTargetDto.FromMonthID = Convert.ToInt32(ddlFromMonth.SelectedValue.ToString());
                    createNationalTargetDto.ToMonthID = Convert.ToInt32(ddlToMonth.SelectedValue.ToString());
                    if (txtModifyTonn.Text != "")
                    {
                        createNationalTargetDto.CurrentyearTonns = Convert.ToDecimal(txtModifyTonn.Text);
                    }
                    else
                    {
                        createNationalTargetDto.CurrentyearTonns = 0;
                    }


                    int ds = createNationalTargetDataAccess.UpdateNationalTarget(createNationalTargetDto);
                    if (ds > 0)
                    {

                        headerid = Session["QueryString"].ToString();

                        foreach (RepeaterItem item in rptMyCart.Items)
                        {
                            TextBox txtTonns = (TextBox)item.FindControl(("txtTonns")) as TextBox;
                            TextBox txtRevenue = (TextBox)item.FindControl("txtRevenue") as TextBox;
                            Label lblItemID = (Label)item.FindControl("lblItemID") as Label;
                            Label lblLastYear = (Label)item.FindControl("lblLastYear") as Label;

                            if ((txtTonns.Text != "") && (txtRevenue.Text == ""))
                            {
                                txtRevenue.Text = "0";
                                createNationalTargetDto.Revenue = Convert.ToDecimal(txtRevenue.Text);
                                createNationalTargetDto.NationalTargetID = Convert.ToInt32(headerid);
                                createNationalTargetDto.Tonns = Convert.ToDecimal(txtTonns.Text);
                                createNationalTargetDto.ProductID = Convert.ToInt32(lblItemID.Text);
                                //createNationalTargetDto.LastyearPercentage = Convert.ToDecimal(lblLastYear.Text);
                                if (lblLastYear.Text != "")
                                {
                                    createNationalTargetDto.LastyearPercentage = Convert.ToDecimal(lblLastYear.Text);
                                }
                                else
                                {
                                    createNationalTargetDto.LastyearPercentage = 0;
                                }
                                DataSet ds1 = createNationalTargetDataAccess.UpdateNationalTargetDetail(createNationalTargetDto);

                            }
                            else if ((txtRevenue.Text != "") && (txtTonns.Text == ""))
                            {
                                txtTonns.Text = "0";
                                createNationalTargetDto.Tonns = Convert.ToDecimal(txtTonns.Text);
                                createNationalTargetDto.NationalTargetID = Convert.ToInt32(headerid);
                                createNationalTargetDto.Revenue = Convert.ToDecimal(txtRevenue.Text);
                                createNationalTargetDto.ProductID = Convert.ToInt32(lblItemID.Text);
                                //createNationalTargetDto.LastyearPercentage = Convert.ToDecimal(lblLastYear.Text);
                                if (lblLastYear.Text != "")
                                {
                                    createNationalTargetDto.LastyearPercentage = Convert.ToDecimal(lblLastYear.Text);
                                }
                                else
                                {
                                    createNationalTargetDto.LastyearPercentage = 0;
                                }
                                DataSet ds1 = createNationalTargetDataAccess.UpdateNationalTargetDetail(createNationalTargetDto);
                            }

                            else if ((txtRevenue.Text != "") && (txtTonns.Text != ""))
                            {

                                createNationalTargetDto.Tonns = Convert.ToDecimal(txtTonns.Text);
                                createNationalTargetDto.NationalTargetID = Convert.ToInt32(headerid);
                                createNationalTargetDto.Revenue = Convert.ToDecimal(txtRevenue.Text);
                                createNationalTargetDto.ProductID = Convert.ToInt32(lblItemID.Text);
                                if (lblLastYear.Text != "")
                                {
                                    createNationalTargetDto.LastyearPercentage = Convert.ToDecimal(lblLastYear.Text);
                                }
                                else
                                {
                                    createNationalTargetDto.LastyearPercentage = 0;
                                }
                                //createNationalTargetDto.LastyearPercentage = Convert.ToDecimal(lblLastYear.Text);
                                DataSet ds1 = createNationalTargetDataAccess.UpdateNationalTargetDetail(createNationalTargetDto);
                            }
                            else
                            {

                            }


                        }


                    }
                    txtTargetName.Text = "";
                    ddlMethod.SelectedIndex = 0;
                    ddlFromYear.SelectedIndex = 0;
                    ddlToYear.SelectedIndex = 0;
                    ddlLevel.SelectedIndex = 0;

                }

                else
                {
                    createNationalTargetDto.TargetName = txtTargetName.Text;
                    //createNationalTargetDto.MethodID = Convert.ToInt32(ddlMethod.SelectedValue.ToString());
                    createNationalTargetDto.FromYearID = Convert.ToInt32(ddlFromYear.SelectedValue.ToString());
                    createNationalTargetDto.ToYearID = Convert.ToInt32(ddlToYear.SelectedValue.ToString());
                    createNationalTargetDto.LevelID = Convert.ToInt32(ddlLevel.SelectedValue.ToString());
                    createNationalTargetDto.StatusID = Convert.ToInt32(ddlMethod.SelectedValue.ToString());
                    createNationalTargetDto.AssignToLevelID = 2;
                    createNationalTargetDto.FromMonthID = Convert.ToInt32(ddlFromMonth.SelectedValue.ToString());
                    createNationalTargetDto.ToMonthID = Convert.ToInt32(ddlToMonth.SelectedValue.ToString());
                    //createNationalTargetDto.CurrentyearTonns = Convert.ToDecimal(txtCurrentYearTonn.Text);

                    if (txtModifyTonn.Text != "")
                    {
                        createNationalTargetDto.CurrentyearTonns = Convert.ToDecimal(txtModifyTonn.Text);
                    }
                    else
                    {
                        createNationalTargetDto.CurrentyearTonns = 0;
                    }

                    DataSet ds = createNationalTargetDataAccess.InsertNationalTarget(createNationalTargetDto);
                    if (ds != null)
                    {

                        headerid = ds.Tables[0].Rows[0]["ID"].ToString();

                        foreach (RepeaterItem item in rptMyCart.Items)
                        {
                            TextBox txtTonns = (TextBox)item.FindControl(("txtTonns")) as TextBox;
                            TextBox txtRevenue = (TextBox)item.FindControl("txtRevenue") as TextBox;
                            Label lblItemID = (Label)item.FindControl("lblItemID") as Label;
                            Label lblLastYear = (Label)item.FindControl("lblLastYear") as Label;

                            if ((txtTonns.Text != "") && (txtRevenue.Text == ""))
                            {
                                txtRevenue.Text = "0";
                                createNationalTargetDto.Revenue = Convert.ToDecimal(txtRevenue.Text);
                                if (lblLastYear.Text != "")
                                {
                                    createNationalTargetDto.LastyearPercentage = Convert.ToDecimal(lblLastYear.Text);
                                }

                                createNationalTargetDto.NationalTargetID = Convert.ToInt32(headerid);
                                createNationalTargetDto.Tonns = Convert.ToDecimal(txtTonns.Text);
                                createNationalTargetDto.ProductID = Convert.ToInt32(lblItemID.Text);
                                DataSet ds1 = createNationalTargetDataAccess.InsertNationalTargetDetail(createNationalTargetDto);

                            }
                            else if ((txtRevenue.Text != "") && (txtTonns.Text == ""))
                            {
                                txtTonns.Text = "0";
                                createNationalTargetDto.Tonns = Convert.ToDecimal(txtTonns.Text);
                                createNationalTargetDto.NationalTargetID = Convert.ToInt32(headerid);
                                createNationalTargetDto.Revenue = Convert.ToDecimal(txtRevenue.Text);
                                createNationalTargetDto.ProductID = Convert.ToInt32(lblItemID.Text);
                                if (lblLastYear.Text != "")
                                {
                                    createNationalTargetDto.LastyearPercentage = Convert.ToDecimal(lblLastYear.Text);
                                }

                                DataSet ds1 = createNationalTargetDataAccess.InsertNationalTargetDetail(createNationalTargetDto);
                            }

                            else if ((txtRevenue.Text != "") && (txtTonns.Text != ""))
                            {

                                createNationalTargetDto.Tonns = Convert.ToDecimal(txtTonns.Text);
                                createNationalTargetDto.NationalTargetID = Convert.ToInt32(headerid);
                                createNationalTargetDto.Revenue = Convert.ToDecimal(txtRevenue.Text);
                                createNationalTargetDto.ProductID = Convert.ToInt32(lblItemID.Text);
                                if (lblLastYear.Text != "")
                                {
                                    createNationalTargetDto.LastyearPercentage = Convert.ToDecimal(lblLastYear.Text);
                                }

                                DataSet ds1 = createNationalTargetDataAccess.InsertNationalTargetDetail(createNationalTargetDto);
                            }
                            else
                            {

                            }
                        }
                    }

                    txtTargetName.Text = "";
                    txtCurrentYearTonn.Text = "";
                    txtLastYearTonn.Text = "";
                    ddlMethod.SelectedIndex = 0;
                    ddlFromYear.SelectedIndex = 0;
                    ddlToYear.SelectedIndex = 0;
                    ddlLevel.SelectedIndex = 0;
                    ddlFromMonth.SelectedIndex = 0;
                    ddlToMonth.SelectedIndex = 0;
                }
            }

            Response.Redirect("NationalTargetList.aspx");

        }

        private void SetData(int id)
        {
            btnSubmit.Visible = true;
            var Id1 = Convert.ToInt32(Request.QueryString["id"]);
            txtId.Text = Request.QueryString["id"].ToString();

            DataSet ds = createNationalTargetDataAccess.GetHeaderDataById(id);
            txtId.Text = ds.Tables[0].Rows[0]["ID"].ToString();
            txtTargetName.Text = ds.Tables[0].Rows[0]["TargetName"].ToString();
            //try
            //{

            //    ddlMethod.SelectedValue = ds.Tables[0].Rows[0]["MethodID"].ToString();

            //}
            //catch
            //{

            //}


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

            try
            {
                ddlMethod.SelectedValue = ds.Tables[0].Rows[0]["StatusID"].ToString();
            }
            catch (Exception)
            {

                throw;
            }

            txtCurrentYearTonn.Text = ds.Tables[0].Rows[0]["CurrentyearTargetTonn"].ToString();

            FillGrid();
            calculateDistribortTonn();
        }



        protected void rptMyCart_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            string FromMonthid = ddlFromMonth.SelectedValue.ToString();
            string FromYearid = ddlFromYear.SelectedValue.ToString();
            string ToMonthid = ddlToMonth.SelectedValue.ToString();
            string ToYearid = ddlToYear.SelectedValue.ToString();

            if (e.Item.ItemType == ListItemType.Header)
            {
                Label lblPrevious2 = rptMyCart.Controls[0].Controls[0].FindControl("lblPrevious2") as Label;
                lblPrevious2.Text = ddlFromMonth.SelectedItem.Text + "-" + ddlToMonth.SelectedItem.Text + "(" + Session["PreYearName2"].ToString() + ")"; //Session["PreYearName2"].ToString()
                Label lblPrevious1 = rptMyCart.Controls[0].Controls[0].FindControl("lblPrevious1") as Label;
                lblPrevious1.Text = ddlFromMonth.SelectedItem.Text + "-" + ddlToMonth.SelectedItem.Text + "(" + Session["PreYearName1"].ToString() + ")";//Session["PreYearName1"].ToString()
            }
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                string Total = "";
                var Id1 = Convert.ToInt32(Request.QueryString["id"]);
                txtId.Text = Request.QueryString["id"].ToString();
                Label lblItemID = e.Item.FindControl("lblItemID") as Label;
                TextBox txtTonns = e.Item.FindControl("txtTonns") as TextBox;
                TextBox txtRevenue = e.Item.FindControl("txtRevenue") as TextBox;
                scriptManager1.RegisterAsyncPostBackControl(txtTonns);

                //DataSet ds = createNationalTargetDataAccess.GetDetailDataById(Id1, lblItemID.Text, Convert.ToInt32(Session["PreYear1"]), Convert.ToInt32(Session["PreYear2"]), Convert.ToInt32(Session["FMI"]), Convert.ToInt32(Session["TMI"]));

                DataSet ds = createNationalTargetDataAccess.GetPreviousDataNew(lblItemID.Text, FromMonthid, FromYearid, ToMonthid, ToYearid);

                Label lblPrevious2Tonns = e.Item.FindControl("lblPrevious2Tonns") as Label;
                Label lblPrevious2Revenue = e.Item.FindControl("lblPrevious2Revenue") as Label;
                Label lblPrevious1Tonns = e.Item.FindControl("lblPrevious1Tonns") as Label;
                Label lblPrevious1Revenue = e.Item.FindControl("lblPrevious1Revenue") as Label;
                Label lblLastYear = e.Item.FindControl("lblLastYear") as Label;

                //if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblPrevious1Tonns.Text = ds.Tables[0].Rows[0]["Tonns"].ToString();
                    lblPrevious1Revenue.Text = ds.Tables[0].Rows[0]["Revenue"].ToString();
                }

                if (ds.Tables[1].Rows.Count > 0)
                {
                    lblPrevious2Tonns.Text = ds.Tables[1].Rows[0]["Tonns"].ToString();
                    lblPrevious2Revenue.Text = ds.Tables[1].Rows[0]["Revenue"].ToString();
                }

                //--------------------------------------------------------------------------------------------------------------

                //if (ds.Tables[0].Rows.Count > 0)
                //{
                //    lblPrevious1Tonns.Text = ds.Tables[0].Rows[0]["Tonns1"].ToString();
                //    lblPrevious1Revenue.Text = ds.Tables[0].Rows[0]["Revenue1"].ToString();
                //    lblPrevious2Tonns.Text = ds.Tables[0].Rows[0]["Tonns2"].ToString();
                //    lblPrevious2Revenue.Text = ds.Tables[0].Rows[0]["Revenue2"].ToString();

                //    if (lblItemID.Text != "")
                //    {
                //        DataSet ds1 = createNationalTargetDataAccess.GetDetails(Session["PreYear1"].ToString(), Session["PreYear2"].ToString(), Convert.ToInt32(lblItemID.Text), Convert.ToInt32(Session["FMI"]), Convert.ToInt32(Session["TMI"]));

                //        if (ds1.Tables[0].Rows.Count > 0)
                //        {
                //            lblPrevious1Tonns.Text = ds1.Tables[0].Rows[0]["Tonns1"].ToString();
                //            lblPrevious1Revenue.Text = ds1.Tables[0].Rows[0]["Revenue1"].ToString();
                //            lblPrevious2Tonns.Text = ds1.Tables[1].Rows[0]["Tonns2"].ToString();
                //            lblPrevious2Revenue.Text = ds1.Tables[1].Rows[0]["Revenue2"].ToString();
                //        }
                //    }
                //}


                //--------------------------------------------------------------------------------------------------------------

                DataSet dsdetaiil = createNationalTargetDataAccess.GetNationalTonnsRevenue(Id1, Convert.ToInt32(lblItemID.Text));
                if (dsdetaiil.Tables != null && dsdetaiil.Tables[0].Rows.Count > 0)
                {
                    txtTonns.Text = dsdetaiil.Tables[0].Rows[0]["Tonns"].ToString();
                    txtRevenue.Text = dsdetaiil.Tables[0].Rows[0]["Revenue"].ToString();
                    lblLastYear.Text = dsdetaiil.Tables[0].Rows[0]["LastyearPercentage"].ToString();
                }

                if (txtLastYearTonn.Text == "")
                {
                    txtLastYearTonn.Text = "0.00";

                }

                if (lblPrevious1Tonns.Text == "" && lblPrevious1Tonns != null)
                {
                    lblPrevious1Tonns.Text = "0.00";
                    lblPrevious1Revenue.Text = "0.00";
                }

                decimal a;
                decimal b;
                decimal c;
                a = Convert.ToDecimal(txtLastYearTonn.Text);
                b = Convert.ToDecimal(lblPrevious1Tonns.Text);

                c = a + b;
                txtLastYearTonn.Text = c.ToString();

            }

            upNationalTarget.Update();
        }

        private void FillGrid()
        {
            string PreYear1 = "";
            string PreYear2 = "";
            string PreYearName1 = "";
            string PreYearName2 = "";
            string Yearid = ddlFromYear.SelectedItem.Text.ToString();    /* fromyearid */
            string toyearid = ddlToYear.SelectedItem.Text.ToString();    /* toyearid */

            string FromMonthID = ddlFromMonth.SelectedValue;
            string ToMonthID = ddlToMonth.SelectedValue;

            Session["FMI"] = FromMonthID.ToString();
            Session["TMI"] = ToMonthID.ToString();
            DataSet dsyr = createNationalTargetDataAccess.GetPrevious1Year(toyearid);
            if (dsyr.Tables[0] != null && dsyr.Tables[0].Rows.Count > 0)
            {
                string Previous1year = dsyr.Tables[0].Rows[0]["YearID"].ToString();
            }

            DataSet ds1 = createNationalTargetDataAccess.GetYear(Yearid.ToString());
            if (ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
            {
                //if (ds1.Tables[0].Rows[1] == null || ds1.Tables[0].Rows[0] == null)
                //{
                //    uscMsgBox1.AddMessage("Your To year and from year is not valid ", uscMsgBox.enmMessageType.Attention);
                //}
                //else
                {
                    try
                    {
                        PreYear1 = ds1.Tables[0].Rows[0]["YearID"].ToString();
                    }
                    catch
                    {

                    }

                    try
                    {
                        PreYear2 = ds1.Tables[0].Rows[1]["YearID"].ToString();
                    }
                    catch
                    {

                    }
                    try
                    {
                        Session["PreYear1"] = PreYear1;
                    }
                    catch
                    {

                    }
                    try
                    {
                        Session["PreYear2"] = PreYear2;
                    }
                    catch
                    {

                    }
                    try
                    {
                        PreYearName1 = ds1.Tables[0].Rows[0]["Year"].ToString();
                    }
                    catch
                    {

                    }
                    try
                    {
                        PreYearName2 = ds1.Tables[0].Rows[1]["Year"].ToString();
                    }
                    catch
                    {

                    }
                    try
                    {
                        Session["PreYearName1"] = PreYearName1;
                    }
                    catch
                    {

                    }
                    try
                    {
                        Session["PreYearName2"] = PreYearName2;
                    }
                    catch
                    {

                    }


                    DataSet ds = createNationalTargetDataAccess.Get_Details();

                    if (Common.IsValidDataSet(ds))
                    {
                        rptMyCart.DataSource = ds;
                        rptMyCart.DataBind();
                        Session["Dataset"] = ds;
                    }

                    else
                    {
                        rptMyCart.DataSource = null;
                        rptMyCart.DataBind();
                    }
                }





            }
        }



        protected void txtTonns_TextChanged(object sender, EventArgs e)
        {
          
            /////////////////////////////////////////////
            int MRP = 0;
            TextBox tb1 = ((TextBox)(sender));
            RepeaterItem rp1 = ((RepeaterItem)(tb1.NamingContainer));
            Label lblItemID = (Label)rp1.FindControl("lblItemID");
            TextBox txtRevenue = (TextBox)rp1.FindControl("txtRevenue");
            TextBox txtTonns = (TextBox)rp1.FindControl("txtTonns");

            createNationalTargetDto.ItemID = Convert.ToInt32(lblItemID.Text);
            DataSet ds = createNationalTargetDataAccess.GetMRP(createNationalTargetDto);
            if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
            {
                MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
            }
            decimal a = Convert.ToDecimal(txtTonns.Text) * MRP;
            txtRevenue.Text = a.ToString();

            if (txtTonns.Text == "")
            {
                txtTonns.Text = "0.00";

            }

            if (txtModifyTonn.Text == "")
            {
                txtModifyTonn.Text = "0.00";

            }
            //foreach (RepeaterItem item in rptMyCart.Items)
            //{
            //decimal lytonn;
            //decimal modifytonn;
            //decimal f;
            //lytonn = Convert.ToDecimal(txtTonns.Text);
            //modifytonn = Convert.ToDecimal(txtModifyTonn.Text);

            //f = lytonn + modifytonn;
            //txtModifyTonn.Text = f.ToString();

            calculateDistribortTonn();
            //}
        }
        private void calculateDistribortTonn()
        {
            decimal sum = 0;
            foreach (RepeaterItem item in rptMyCart.Items)
            {
                TextBox Tonns = (TextBox)item.FindControl("txtTonns");
                if (Tonns.Text == "")
                {
                    Tonns.Text = "0";
                }

                sum = sum + Convert.ToDecimal(Tonns.Text);
                txtModifyTonn.Text = sum.ToString();
            }
        }
        protected void ShowData_Click(object sender, EventArgs e)
        {
            string Toyear = ddlToYear.SelectedValue.ToString();
            string FromYear = ddlFromYear.SelectedValue.ToString();

            //DateTime oldDate = new DateTime(Convert.ToInt32(ddlFromYear.SelectedItem.Text), Convert.ToInt32(ddlFromMonth.SelectedValue.ToString()), 1);
            //DateTime newDate = new DateTime(Convert.ToInt32(ddlToYear.SelectedItem.Text), Convert.ToInt32(ddlToMonth.SelectedValue.ToString()), 1);

            //// Difference in days, hours, and minutes.
            //TimeSpan ts = newDate - oldDate;
            //// Difference in days.
            //int differenceInDays = ts.Days;
            //int years = (int)(ts.Days / 365);
            //int months = ts.Days / 31;


            string fromDate = "1/" + ddlFromMonth.SelectedValue.ToString() + "/" + ddlFromYear.SelectedItem.Text;
            string ToDate = "1/" + ddlToMonth.SelectedValue.ToString() + "/" + ddlToYear.SelectedItem.Text;

            //      string diffrence = date1.Subtract(date2).Days / (365.25 / 12);

            int diffrence = ((Convert.ToInt32(ddlToYear.SelectedItem.Text) - Convert.ToInt32(ddlFromYear.SelectedItem.Text)) * 12) + Convert.ToInt32(ddlToMonth.SelectedValue.ToString()) - Convert.ToInt32(ddlFromMonth.SelectedValue.ToString());

            if (diffrence < 12)
            {
                btnSubmit.Visible = true;
                FillGrid();
                calculate_LY();
            }
            else
            {
                uscMsgBox1.AddMessage("The value of to year is not valid", uscMsgBox.enmMessageType.Attention);
            }
          
        }

        protected void btnLYPer_Click(object sender, EventArgs e)
        {
            calculate_LY();
        }

        private void calculate_LY()
        {
            foreach (RepeaterItem item in rptMyCart.Items)
            {
                decimal lastyeartotal = Convert.ToDecimal(txtLastYearTonn.Text);
                if (lastyeartotal == 0)
                {
                    lastyeartotal = 1;
                }
                Label lblPrevious1Tonns = (Label)item.FindControl("lblPrevious1Tonns");
                Label lblLastYear = (Label)item.FindControl("lblLastYear");

                //var previousyear1tonns = (Label)item.FindControl("lblPrevious1Tonns");
                //var lastlastyear = (Label)item.FindControl("lblLastYear");

                decimal LastYearPercentage;


                LastYearPercentage = Convert.ToDecimal(lblPrevious1Tonns.Text) / Convert.ToDecimal(lastyeartotal) * 100;
                lblLastYear.Text = Decimal.Round(LastYearPercentage, 3).ToString();
            }
        }

        protected void txtCurrentYearTonn_TextChanged(object sender, EventArgs e)
        {
       
            foreach (RepeaterItem item in rptMyCart.Items)
            {
             
                //////////////////////////////////////
                var LastyearPercentage = (Label)item.FindControl("lblLastYear");
                var Tonns = (TextBox)item.FindControl("txtTonns");

                decimal currentyeartonn;
                decimal LYpercentage;

                currentyeartonn = Convert.ToDecimal(txtCurrentYearTonn.Text);
                LYpercentage = Convert.ToDecimal(LastyearPercentage.Text);

                Tonns.Text = decimal.Round((LYpercentage / 100 * currentyeartonn), 2).ToString();


                //for Revenue Calculation

                int MRP = 0;
                var lblItemID = (Label)item.FindControl("lblItemID");
                var txtRevenue = (TextBox)item.FindControl("txtRevenue");
                var txtTonns = (TextBox)item.FindControl("txtTonns");

                createNationalTargetDto.ItemID = Convert.ToInt32(lblItemID.Text);
                DataSet ds = createNationalTargetDataAccess.GetMRP(createNationalTargetDto);
                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    MRP = Convert.ToInt32(ds.Tables[0].Rows[0]["MRP"]);
                }
                decimal a = Convert.ToDecimal(txtTonns.Text) * MRP;
                txtRevenue.Text = a.ToString();


                //for calculating Growth of Tonns and Revenue


            var lblPrevious1Tonns = (Label)item.FindControl("lblPrevious1Tonns");
                var lblPrevious1Revenue = (Label)item.FindControl("lblPrevious1Revenue");
                var lblGtonns = (Label)item.FindControl("lblGtonns");
                var lblGRevenue = (Label)item.FindControl("lblGRevenue");


                decimal GTonns;
                decimal GRevenue;
                decimal Currentyeartonns = Convert.ToDecimal(txtTonns.Text);
                decimal CurrentyearRevenue = Convert.ToDecimal(txtRevenue.Text);
                decimal LYyeartonns = Convert.ToDecimal(lblPrevious1Tonns.Text);

                if (LYyeartonns != 0)
                {
                    GTonns = (Currentyeartonns - LYyeartonns) / LYyeartonns * 100;

                    lblGtonns.Text = decimal.Round(GTonns, 2).ToString();

                }

                decimal LYyearrevenue = Convert.ToDecimal(lblPrevious1Revenue.Text);

                if (LYyearrevenue != 0)
                {
                    GRevenue = (CurrentyearRevenue - LYyearrevenue) / LYyearrevenue * 100;

                    lblGRevenue.Text = decimal.Round(GRevenue, 2).ToString();
                }
            }
            calculateDistribortTonn();
        }
    }
}
