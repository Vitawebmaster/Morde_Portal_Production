using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class WeekWiseSplit : System.Web.UI.Page
    {
        public decimal sum;
        CreateDistributorForecastDataAccess dataaccess = new CreateDistributorForecastDataAccess();
        CreateForecastDTO createForecastDTO = new CreateForecastDTO();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Week Wise Split";

                string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                Session["DealerID"] = DealerID;

                string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                Session["UserID"] = UID;

                var a = Convert.ToInt32(Request.QueryString["id"]);
                Session["forecastid"] = a;

                var p = Convert.ToInt32(Request.QueryString["productid"]);
                Session["productid"] = p;

                var m = Convert.ToInt32(Request.QueryString["monthid"]);
                FillTemplatenameName(a);
                FillProductName(p);
                FillMonthName(m);
                FillQunatity(p, a, Convert.ToInt32(DealerID));
                FillGrid();

                Session["weekone"] = null;
                Session["weekoneid"] = null;

                Session["weektwo"] = null;
                Session["weektwoid"] = null;

                Session["weekthree"] = null;
                Session["weekthreeid"] = null;

                Session["weekfour"] = null;
                Session["weekfourid"] = null;

                Session["weekfive"] = null;
                Session["weekfiveid"] = null;

            }
        }


        private void FillTemplatenameName(int id)
        {
            DataSet ds = dataaccess.GetTemplateName_WeekWise(id);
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


        private void FillQunatity(int itemid, int forecasttemplateid,int dealerid)
        {
            DataSet ds = dataaccess.GetQuantiy(itemid, forecasttemplateid, dealerid);
            if (Common.IsValidDataSet(ds))
            {
                ddlQuantity.DataSource = ds;
                ddlQuantity.DataTextField = "Quantity";
                ddlQuantity.DataValueField = "ID";
                ddlQuantity.DataBind();
            }
            else
            {
                ddlQuantity.DataSource = null;
                ddlQuantity.DataBind();
            }
        }


        private void FillProductName(int id)
        {
            DataSet ds = dataaccess.GetProductName_WeekWise(id);
            if (Common.IsValidDataSet(ds))
            {
                ddlProductName.DataSource = ds;
                ddlProductName.DataTextField = "Description";
                ddlProductName.DataValueField = "ItemID";
                ddlProductName.DataBind();
            }
            else
            {
                ddlProductName.DataSource = null;
                ddlProductName.DataBind();
            }
        }


        private void FillMonthName(int id)
        {
            DataSet ds = dataaccess.GetMonthName_WeekWise(id);
            if (Common.IsValidDataSet(ds))
            {
                ddlMonthName.DataSource = ds;
                ddlMonthName.DataTextField = "MonthName";
                ddlMonthName.DataValueField = "ID";
                ddlMonthName.DataBind();
            }
            else
            {
                ddlMonthName.DataSource = null;
                ddlMonthName.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            foreach (RepeaterItem item in rptWeekwise.Items)
            {
                if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                {
                    //var tbSelected = (TextBox)item.FindControl("tbSelected");
                    //var lblDescription = (Literal)item.FindControl("ltrDescription");
                    //var lblName = (Literal)item.FindControl("ltrName");

                    TextBox txtWeekonequantity = (TextBox)item.FindControl("txtWeekonequantity");
                    TextBox txtWeektwoquantity = (TextBox)item.FindControl("txtWeektwoquantity");
                    TextBox txtWeekthreequantity = (TextBox)item.FindControl("txtWeekthreequantity");
                    TextBox txtWeekfourquantity = (TextBox)item.FindControl("txtWeekfourquantity");
                    TextBox txtWeekfivequnatity = (TextBox)item.FindControl("txtWeekfivequnatity");

                    decimal weekone;
                    if (txtWeekonequantity.Text!="")
                    {
                        weekone = Convert.ToDecimal(txtWeekonequantity.Text);
                    }
                    else
                    {
                        weekone = (decimal)0.00;
                    }

                    decimal weektwo ;
                    decimal weekthree;
                    decimal weekfour;
                    decimal weekfive;

                    if (txtWeektwoquantity.Text != "")
                    {
                        weektwo = Convert.ToDecimal(txtWeektwoquantity.Text);
                    }
                    else
                    {
                        weektwo = (decimal)0.00;
                    }


                    if (txtWeekthreequantity.Text != "")
                    {
                        weekthree = Convert.ToDecimal(txtWeekthreequantity.Text);
                    }
                    else
                    {
                        weekthree = (decimal)0.00;
                    }


                    if (txtWeekfourquantity.Text != "")
                    {
                        weekfour = Convert.ToDecimal(txtWeekfourquantity.Text);
                    }
                    else
                    {
                        weekfour = (decimal)0.00;
                    }


                    if (txtWeekfivequnatity.Text != "")
                    {
                        weekfive = Convert.ToDecimal(txtWeekfivequnatity.Text);
                    }
                    else
                    {
                        weekfive = (decimal)0.00;
                    }

                    sum = weekone + weektwo + weekthree + weekfour + weekfive;
                }
            }

            if (Convert.ToDecimal(ddlQuantity.SelectedItem.Text) > sum)
            {
                uscMsgBox1.AddMessage("Quantity is greater than WeekWise Split", uscMsgBox.enmMessageType.Success);
            }

            if (Convert.ToDecimal(ddlQuantity.SelectedItem.Text) < sum)
            {
                uscMsgBox1.AddMessage("Quantity is Less than WeekWise Split", uscMsgBox.enmMessageType.Success);
            }

            if (Convert.ToDecimal(ddlQuantity.SelectedItem.Text) == sum)
            {
                save();
            }

        }



        private void save()
        {
            createForecastDTO.ItemID = Convert.ToInt32(ddlProductName.SelectedValue);
            createForecastDTO.ForeCastTemplateID = Convert.ToInt32(ddlTemplateName.SelectedValue);
            createForecastDTO.MonthNumberID = Convert.ToInt32(ddlMonthName.SelectedValue);
            createForecastDTO.UserID = Convert.ToInt32(Session["UserID"]);
            createForecastDTO.DistributorID = Convert.ToInt32(Session["DealerID"]);

            foreach (RepeaterItem item in rptWeekwise.Items)
            {
                TextBox txtWeekonequantity = (TextBox)item.FindControl(("txtWeekonequantity")) as TextBox;
                TextBox txtWeektwoquantity = (TextBox)item.FindControl(("txtWeektwoquantity")) as TextBox;
                TextBox txtWeekthreequantity = (TextBox)item.FindControl(("txtWeekthreequantity")) as TextBox;
                TextBox txtWeekfourquantity = (TextBox)item.FindControl(("txtWeekfourquantity")) as TextBox;
                TextBox txtWeekfivequnatity = (TextBox)item.FindControl(("txtWeekfivequnatity")) as TextBox;

                if (txtWeekonequantity.Text == "")
                {
                    txtWeekonequantity.Text = "0";
                }

                if (txtWeektwoquantity.Text == "")
                {
                    txtWeektwoquantity.Text = "0";
                }

                if (txtWeekthreequantity.Text == "")
                {
                    txtWeekthreequantity.Text = "0";
                }

                if (txtWeekfourquantity.Text == "")
                {
                    txtWeekfourquantity.Text = "0";
                }

                if (txtWeekfivequnatity.Text == "")
                {
                    txtWeekfivequnatity.Text = "0";
                }
                //if ((txtWeekonequantity.Text != "") && (txtWeektwoquantity.Text != ""))
                //{
                //    createForecastDTO.WeekOneQty = Convert.ToDecimal(txtWeekonequantity.Text);
                //    createForecastDTO.WeekTwoQty = Convert.ToDecimal(txtWeektwoquantity.Text);
                //    createForecastDTO.WeekThreeQty = Convert.ToInt32(txtWeekthreequantity.Text);
                //    createForecastDTO.WeekFourQty = Convert.ToInt32(txtWeekfourquantity.Text);
                //    createForecastDTO.WeekFiveQty = Convert.ToInt32(txtWeekfivequnatity.Text);
                //    DataSet ds1 = dataaccess.InsertForecastWeekwise(createForecastDTO);
                //}

                //else
                //{
                //createForecastDTO.WeekOneQty = Convert.ToDecimal(txtWeekonequantity.Text);
                //createForecastDTO.WeekTwoQty = Convert.ToDecimal(txtWeektwoquantity.Text);
                //createForecastDTO.WeekThreeQty = Convert.ToDecimal(txtWeekthreequantity.Text);
                //createForecastDTO.WeekFourQty = Convert.ToDecimal(txtWeekfourquantity.Text);
                //createForecastDTO.WeekFiveQty = Convert.ToDecimal(txtWeekfivequnatity.Text);


                createForecastDTO.WeekOneQty = txtWeekonequantity.Text;
                createForecastDTO.WeekTwoQty = txtWeektwoquantity.Text;
                createForecastDTO.WeekThreeQty = txtWeekthreequantity.Text;
                createForecastDTO.WeekFourQty = txtWeekfourquantity.Text;
                createForecastDTO.WeekFiveQty = txtWeekfivequnatity.Text;
                if (btnSave.Text == "Save")
                {
                    DataSet ds1 = dataaccess.InsertForecastWeekwise(createForecastDTO);
                    uscMsgBox1.AddMessage("Recored Inserted Successfully", uscMsgBox.enmMessageType.Success);
                }
                else
                {
                    DataSet ds1 = dataaccess.UpdateForecastWeekwise(createForecastDTO);
                    if (ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
                    {
                        string ForCastID = ds1.Tables[0].Rows[0]["ForecastID"].ToString();
                        uscMsgBox1.AddMessage("Record Updated Successfully your forcastid is " + ForCastID + "", uscMsgBox.enmMessageType.Success);
                        Response.Redirect("CreateDistributorForecast.aspx?TemplateID=" + Session["forecastid"].ToString());
                    }
                    else
                    {

                    }
                }
            }

            Response.Redirect("DistributorForecastList.aspx");
        }

        private void FillGrid()
        {
            string weekone, weekoneid, weektwo, weektwoid, weekthree, weekthreeid, weekfour, weekfourid, weekfive, weekfiveid;

            int templateid = Convert.ToInt32(ddlTemplateName.SelectedValue.ToString());
            DataSet ds = dataaccess.BindRepeater(templateid);

            // DataSet ds1= dataaccess.BindRepeater1(templateid);

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                weekone = ds.Tables[0].Rows[0]["1"].ToString();
                //weekoneid = ds.Tables[0].Rows[0]["ID"].ToString();

                weektwo = ds.Tables[0].Rows[0]["2"].ToString();
                //weektwoid = ds.Tables[0].Rows[1]["ID"].ToString();

                weekthree = ds.Tables[0].Rows[0]["3"].ToString();
                //weekthreeid = ds.Tables[0].Rows[2]["ID"].ToString();

                weekfour = ds.Tables[0].Rows[0]["4"].ToString();
                //weekfourid = ds.Tables[0].Rows[3]["ID"].ToString();

                //if (ds.Tables[0].Rows.Count > 4)
                //{
                weekfive = ds.Tables[0].Rows[0]["5"].ToString();
                //weekfiveid = ds.Tables[0].Rows[4]["ID"].ToString();

                Session["weekfive"] = weekfive;
                //Session["weekfiveid"] = weekfiveid;
                //}


                Session["weekone"] = weekone;
                //Session["weekoneid"] = weekoneid;

                Session["weektwo"] = weektwo;
                //Session["weektwoid"] = weektwoid;

                Session["weekthree"] = weekthree;
                //Session["weekthreeid"] = weekthreeid;

                Session["weekfour"] = weekfour;
                //Session["weekfourid"] = weekfourid;

            }

            if (Common.IsValidDataSet(ds))
            {
                rptWeekwise.DataSource = ds;
                rptWeekwise.DataBind();
                Session["Dataset"] = ds;
            }
            else
            {
                rptWeekwise.DataSource = null;
                rptWeekwise.DataBind();
            }
        }

        protected void rptWeekwise_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            int count = 0;
            if (e.Item.ItemType == ListItemType.Header)
            {
                Label lblW1 = rptWeekwise.Controls[0].Controls[0].FindControl("lblW1") as Label;
                lblW1.Text = Session["weekone"].ToString();

                Label lblW2 = rptWeekwise.Controls[0].Controls[0].FindControl("lblW2") as Label;
                lblW2.Text = Session["weektwo"].ToString();

                Label lblW3 = rptWeekwise.Controls[0].Controls[0].FindControl("lblW3") as Label;
                lblW3.Text = Session["weekthree"].ToString();


                Label lblW4 = rptWeekwise.Controls[0].Controls[0].FindControl("lblW4") as Label;
                lblW4.Text = Session["weekfour"].ToString();

                TextBox txtWeekonequantity = rptWeekwise.Controls[0].Controls[0].FindControl("txtWeekonequantity") as TextBox;

                TextBox txtWeektwoquantity = rptWeekwise.Controls[0].Controls[0].FindControl("txtWeektwoquantity") as TextBox;

                TextBox txtWeekthreequantity = rptWeekwise.Controls[0].Controls[0].FindControl("txtWeekthreequantity") as TextBox;

                TextBox txtWeekfourquantity = rptWeekwise.Controls[0].Controls[0].FindControl("txtWeekfourquantity") as TextBox;

                TextBox txtWeekfivequnatity = rptWeekwise.Controls[0].Controls[0].FindControl("txtWeekfivequnatity") as TextBox;

                Label lblW5 = rptWeekwise.Controls[0].Controls[0].FindControl("lblW5") as Label;

                if (Session["weekfive"] == null)
                {
                    lblW5.Text = "0";

                }
                else
                {
                    lblW5.Text = Session["weekfive"].ToString();
                }

                //if (lblW1.Text == "")
                //{
                //    txtWeekonequantity.Visible = false;
                //}


                //if (lblW2.Text == "")
                //{
                //    txtWeektwoquantity.Visible = false;
                //}

                //if (lblW3.Text == null)
                //{
                //    txtWeekthreequantity.Visible = false;
                //}

                //if (lblW4.Text == "")
                //{
                //    txtWeekfourquantity.Visible = false;
                //}


                //if (lblW5.Text == "")
                //{
                //    txtWeekfivequnatity.Visible = false;
                //}
            }

            //if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            //{

            //    TextBox txtWeekonequantity = e.Item.FindControl("txtWeekonequantity") as TextBox;
            //    TextBox txtWeektwoquantity = e.Item.FindControl("txtWeektwoquantity") as TextBox;
            //    TextBox txtWeekthreequantity = e.Item.FindControl("txtWeekthreequantity") as TextBox;
            //    TextBox txtWeekfourquantity = e.Item.FindControl("txtWeekfourquantity") as TextBox;
            //    TextBox txtWeekfivequnatity = e.Item.FindControl("txtWeekfivequnatity") as TextBox;

            //    string a = txtWeekonequantity.Text.ToString();
            //    string b = txtWeektwoquantity.Text.ToString();
            //    string c = txtWeekthreequantity.Text.ToString();
            //    string d = txtWeekfourquantity.Text.ToString();
            //    string f = txtWeekfivequnatity.Text.ToString();

            //    var sum = a + b + c + d + f;
            //}
        }

        protected void rptWeekwise_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            TextBox txtWeekonequantity = e.Item.FindControl("txtWeekonequantity") as TextBox;
            TextBox txtWeektwoquantity = e.Item.FindControl("txtWeektwoquantity") as TextBox;
            TextBox txtWeekthreequantity = e.Item.FindControl("txtWeekthreequantity") as TextBox;
            TextBox txtWeekfourquantity = e.Item.FindControl("txtWeekfourquantity") as TextBox;
            TextBox txtWeekfivequnatity = e.Item.FindControl("txtWeekfivequnatity") as TextBox;
            TextBox txtid = e.Item.FindControl("txtid") as TextBox;

            switch (e.CommandName)
            {
                case "Edit":

                    DataSet ds = dataaccess.WeekWiseDetail(Convert.ToInt32(Session["forecastid"]), Convert.ToInt32(Session["productid"]));
                    if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                    {
                        txtWeekonequantity.Text = ds.Tables[0].Rows[0]["WeekOneQty"].ToString();
                        txtWeektwoquantity.Text = ds.Tables[0].Rows[0]["WeekTwoQty"].ToString();
                        txtWeekthreequantity.Text = ds.Tables[0].Rows[0]["WeekThreeQty"].ToString();
                        txtWeekfourquantity.Text = ds.Tables[0].Rows[0]["WeekFourQty"].ToString();
                        txtWeekfivequnatity.Text = ds.Tables[0].Rows[0]["WeekFiveQty"].ToString();


                    }
                    btnSave.Text = "Update";

                    break;
            }
        }
    }
}