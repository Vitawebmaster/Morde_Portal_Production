using CEMS.DataAccess;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class TargetCountReport : System.Web.UI.Page
    {
        PrimaryDeliveryPerformanceReportDataAccess PDRDA = new PrimaryDeliveryPerformanceReportDataAccess();
        TargetCountReportDataAccess targetdataaccess = new TargetCountReportDataAccess();
        ForecastCountDataAccess forecastdataaccess = new ForecastCountDataAccess();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Target Count Report";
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

                Label1.Visible = false;
                Label2.Visible = false;
                Label3.Visible = false;
                lblASMTitle.Visible = false;
                lblTitle.Visible = false;
                lblDistributorTitle.Visible = false;



                FillASM();
                GetDealerName();
                FillTargetTemplate();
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

        private void FillTargetTemplate()
        {
            DataSet ds = targetdataaccess.GetTargetTemplateName();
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
            //  ddlTargetName.Items.Insert(0, new ListItem("Select", "0"));
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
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

        protected void btnClear_Click(object sender, EventArgs e)
        {
            gvTarget.DataSource = null;
            gvTarget.DataBind();
            ddlTargetName.SelectedIndex = 0;
            ddlASMName.SelectedIndex = 0;
            ddlDistributor.SelectedIndex = 0;
            lblTitle.Text = null;
            lblASMTitle.Text = null;
            lblDistributorTitle.Text = null;
        }

        protected void FilterValues()
        {
            string WhereText = "";

            DataSet dsDetails = new DataSet();


            //if (ddlTargetName.SelectedIndex > 0)
            //{

            //    if (WhereText != "")
            //    {
            //        WhereText += " and NationalTargetHeader.ID= '" + ddlTargetName.SelectedValue + "'";
            //    }
            //    else
            //    {
            //        WhereText = " where NationalTargetHeader.ID= '" + ddlTargetName.SelectedValue + "'";
            //    }
            //}

            int a = Convert.ToInt32(ddlTargetName.SelectedValue.ToString());
            int b = Convert.ToInt32(ddlASMName.SelectedValue.ToString());
            int c = Convert.ToInt32(ddlDistributor.SelectedValue.ToString());

            if (a > 0)
            {
                WhereText += " and NationalTargetHeader.ID = '" + ddlTargetName.SelectedValue.ToString() + "'";
            }

            if (b > 0)
            {
                WhereText += " and UserMaster.UserID = '" + ddlASMName.SelectedValue.ToString() + "'";
            }

            if (c > 0)
            {

                WhereText += " and dmb.DistributorID = '" + ddlDistributor.SelectedValue.ToString() + "'";
            }




            string str = " select Distinct NationalTargetHeader.ID,NationalTargetHeader.TargetName, " +
                                    " ItemMaster.Description as ProductName,dm.DealerName,UserMaster.Name as ASMName, " +
                                    " dmb.[01T] as JanQty,dmb.[02T] as FebQty,dmb.[03T] as MarchQty, " +
                                    " dmb.[04T] as AprilQty,dmb.[05T] as MayQty,dmb.[06T] as JuneQty, " +
                                    " dmb.[07T] as JulyQty,dmb.[08T] as AugQty,dmb.[09T] as SepQty, " +
                                    " dmb.[010T] as OctQty,dmb.[011T] as NovQty,dmb.[012T] as DecQty " +
                                    " from DistributorMonthlyBreakup dmb " +
                                    " inner join NationalTargetHeader on NationalTargetHeader.ID=dmb.TargetID " +
                                    " inner join ItemMaster on ItemMaster.ItemID=dmb.ProductID " +
                                    " inner join DealerMaster dm on dm.DealerID=dmb.DistributorID " +
                                    " inner join UserMaster on dm.ASM=UserMaster.UserID " + WhereText;


            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);
            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                DataTable table;
                table = dsDetails.Tables[0];

                gvTarget.DataSource = dsDetails;
                gvTarget.DataBind();
                gvTarget.UseAccessibleHeader = true;
                gvTarget.HeaderRow.TableSection = TableRowSection.TableHeader;

                lblTitle.Text = ddlTargetName.SelectedItem.Text;
                lblASMTitle.Text = ddlASMName.SelectedItem.Text;
                lblDistributorTitle.Text = ddlDistributor.SelectedItem.Text;
            }


            else
            {
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);

            }
        }

        protected void gvTarget_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTarget.PageIndex = e.NewPageIndex;
            this.FilterValues();
        }

        protected void gvTarget_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            foreach (GridViewRow row in gvTarget.Rows)
            {
                Label lblJanQty = (Label)row.FindControl("lblJanQty");
                Label lblFebQty = (Label)row.FindControl("lblFebQty");

                Label lblMarchQty = (Label)row.FindControl("lblMarchQty");
                Label lblAprilQty = (Label)row.FindControl("lblAprilQty");

                Label lblJuneQty = (Label)row.FindControl("lblJuneQty");
                Label lblJulyQty = (Label)row.FindControl("lblJulyQty");

                Label lblAugQty = (Label)row.FindControl("lblAugQty");
                Label lblSepQty = (Label)row.FindControl("lblSepQty");


                Label lblOctQty = (Label)row.FindControl("lblOctQty");
                Label lblNovQty = (Label)row.FindControl("lblNovQty");


                Label lblDecQty = (Label)row.FindControl("lblDecQty");

                Label lblTotal = (Label)row.FindControl("lblTotal");

                decimal a = Convert.ToDecimal(lblJanQty.Text);
                decimal b = Convert.ToDecimal(lblFebQty.Text);
                decimal c = Convert.ToDecimal(lblMarchQty.Text);
                decimal d = Convert.ToDecimal(lblAprilQty.Text);
                decimal f = Convert.ToDecimal(lblJuneQty.Text);
                decimal g = Convert.ToDecimal(lblJulyQty.Text);
                decimal h = Convert.ToDecimal(lblAugQty.Text);
                decimal i = Convert.ToDecimal(lblSepQty.Text);
                decimal j = Convert.ToDecimal(lblOctQty.Text);
                decimal k = Convert.ToDecimal(lblNovQty.Text);
                decimal l = Convert.ToDecimal(lblDecQty.Text);

                lblTotal.Text = (a + b + c + d + f + g + h + i + j + k + l).ToString();

            }
        }
    }
}