using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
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
    public partial class Dealer_360 : System.Web.UI.Page
    {
        Dealer_360DataAccess d360ds = new Dealer_360DataAccess();
        Dealer_360DTO d360DTO = new Dealer_360DTO();


        public string DID { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Dealer 360";
                SetData();
            }
        }

        private void SetData()
        {
            GetDealerName();
        }

        private void GetDealerName()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            if (DID == "1")
            {
                d360DTO.UserId = "";
            }
            else
            {
                d360DTO.UserId = UID;
            }
            DataSet ds = d360ds.FillDealerName(d360DTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddlDealerName.DataSource = ds;
                    ddlDealerName.DataTextField = "DealerName";
                    ddlDealerName.DataValueField = "DealerID";
                    ddlDealerName.DataBind();
                }
                else
                {
                    ddlDealerName.DataSource = null;
                    ddlDealerName.DataBind();
                }
            }
            catch
            {

            }


        }

        private void GetDealerPurchase()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            d360DTO.DealerId = ddlDealerName.SelectedValue.ToString();
            if (DID == "1")
            {
                d360DTO.UserId = "";
            }
            else
            {
                d360DTO.UserId = UID;
            }
            DataSet ds = d360ds.FillDealerPurchaseGrid(d360DTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvPurchase.DataSource = ds;
                    gvPurchase.DataBind();
                    gvPurchase.UseAccessibleHeader = true;
                    gvPurchase.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvPurchase.DataSource = null;
                    gvPurchase.DataBind();
                }
            }
            catch
            {

            }

        }

        private void GetpoPruducts()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            d360DTO.DealerId = ddlDealerName.SelectedValue.ToString();
            
            DataSet ds = d360ds.FillpoPruductGrid(d360DTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvpoPruducts.DataSource = ds;
                    gvpoPruducts.DataBind();
                    gvpoPruducts.UseAccessibleHeader = true;
                    gvpoPruducts.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvpoPruducts.DataSource = null;
                    gvpoPruducts.DataBind();
                }
            }
            catch
            {

            }

        }



        private void GetHistoricalPOTrends()
        {
            DataSet ds = new DataSet();
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            d360DTO.DealerId = ddlDealerName.SelectedValue.ToString();
            if (DID == "1")
            {
                ds = d360ds.FillHistoricalPOTrends(d360DTO);
            }
            else
            {
                d360DTO.UserId = UID;
                ds = d360ds.FillHistoricalPOTrends1(d360DTO);
            }



            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvHistoricalPOTrends.DataSource = ds;
                    gvHistoricalPOTrends.DataBind();
                    gvHistoricalPOTrends.UseAccessibleHeader = true;
                    gvHistoricalPOTrends.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvHistoricalPOTrends.DataSource = null;
                    gvHistoricalPOTrends.DataBind();
                }
            }
            catch
            {

            }
        }
        private void GetConsumption()
        {
           
            d360DTO.DealerId = ddlDealerName.SelectedValue.ToString();
           
            DataSet ds = d360ds.FillConsumptionGrid(d360DTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvConsumption.DataSource = ds;
                    gvConsumption.DataBind();
                    gvConsumption.UseAccessibleHeader = true;
                    gvConsumption.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvConsumption.DataSource = null;
                    gvConsumption.DataBind();
                }
            }
            catch
            {

            }

        }

        private void GetConcern()
        {

            d360DTO.DealerId = ddlDealerName.SelectedValue.ToString();

            DataSet ds = d360ds.FillConcernGrid(d360DTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvOpenConcerns.DataSource = ds;
                    gvOpenConcerns.DataBind();
                    gvOpenConcerns.UseAccessibleHeader = true;
                    gvOpenConcerns.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvOpenConcerns.DataSource = null;
                    gvOpenConcerns.DataBind();
                }
            }
            catch
            {

            }

        }

        private void GetRatio()
        {

            d360DTO.DealerId = ddlDealerName.SelectedValue.ToString();

            DataSet ds = d360ds.FillRatioGrid(d360DTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvRatio.DataSource = ds;
                    gvRatio.DataBind();
                    gvRatio.UseAccessibleHeader = true;
                    gvRatio.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvRatio.DataSource = null;
                    gvRatio.DataBind();
                }
            }
            catch
            {

            }

        }

        private void GetOutstandings()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            d360DTO.DealerId = ddlDealerName.SelectedValue.ToString();
            if (DID == "1")
            {
                d360DTO.UserId = "";
            }
            else
            {
                d360DTO.UserId = UID;
            }
            DataSet ds = d360ds.FillOutstandingsGrid(d360DTO);
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvOutstandings.DataSource = ds;
                    gvOutstandings.DataBind();
                    gvOutstandings.UseAccessibleHeader = true;
                    gvOutstandings.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvOutstandings.DataSource = null;
                    gvOutstandings.DataBind();
                }
            }
            catch
            {

            }

        }
        private void GetAvgPaymentDate()
        {
            object Object;
            decimal a;
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            d360DTO.DealerId = ddlDealerName.SelectedValue.ToString();
            if (DID == "1")
            {
                d360DTO.UserId = "";
            }
            else
            {
                d360DTO.UserId = UID;
            }
            DataSet ds = d360ds.FillAvgPaymentDate(d360DTO);
            try
            {
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    Object = ds.Tables[0].Rows[0]["avgdays"].ToString();
                    if(Object.ToString()=="")
                    {
                        lblAvgPaymentDays.Text = "NA";
                    }
                    else
                    {
                        a = Convert.ToDecimal(Object);
                        lblAvgPaymentDays.Text = a.ToString("#,##0.##");
                    }
                    
                }
                else
                {
                    lblAvgPaymentDays.Text = "NA";
                }
            }
            catch
            {
            }
        }

        private void GetCurrentBalance()
        {
            object Object;
            decimal a;
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            d360DTO.DealerId = ddlDealerName.SelectedValue.ToString();
            if (DID == "1")
            {
                d360DTO.UserId = "";
            }
            else
            {
                d360DTO.UserId = UID;
            }
            DataSet ds = d360ds.FillCurrentBalance(d360DTO);
            try
            {
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    Object = ds.Tables[0].Rows[0]["Balance"].ToString();
                    if(Object.ToString()=="")
                    {
                        lblCurrentBalance.Text = "0";
                    }
                    else
                    {
                        a = Convert.ToDecimal(Object);
                        lblCurrentBalance.Text = a.ToString("#,##0.##");
                    }
                    
                }
                else
                {
                    lblCurrentBalance.Text = "0";
                }
            }
            catch
            {
            }
        }


        protected void btnBackStep_Click(object sender, EventArgs e)
        {
            MulitView1.ActiveViewIndex = 0;

           

            Response.Redirect("Dealer_360.aspx");
            ddlDealerName.SelectedIndex = -1;
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            if(ddlDealerName.SelectedValue=="0")
            {
                MulitView1.ActiveViewIndex = 0;
                uscMsgBox1.AddMessage("Please select the Dealer Name", uscMsgBox.enmMessageType.Attention);
            }
            else
            {
                MulitView1.ActiveViewIndex = 1;

                lblAvgPaymentDays.Text = "";
                lblCurrentBalance.Text = "";
                GetDealerPurchase();
                GetOutstandings();
                GetCurrentBalance();
                GetHistoricalPOTrends();
                GetAvgPaymentDate();
                GetConsumption();
                GetRatio();
                GetConcern();
                GetpoPruducts();
            }
           

        }

        protected void gvPurchase_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Right;
                decimal d = Decimal.Parse(e.Row.Cells[3].Text);
                decimal rounded = Decimal.Round(d, 2);
                e.Row.Cells[3].Text = rounded.ToString("#,##0.##");

                e.Row.Cells[4].HorizontalAlign = HorizontalAlign.Right;
                decimal d1 = Decimal.Parse(e.Row.Cells[4].Text);
                decimal rounded1 = Decimal.Round(d1, 2);
                e.Row.Cells[4].Text = rounded1.ToString("#,##0.##");
            }
        }

        protected void gvOutstandings_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Right;
                decimal d = Decimal.Parse(e.Row.Cells[2].Text);
                decimal rounded = Decimal.Round(d, 2);
                e.Row.Cells[2].Text = rounded.ToString("#,##0.##");


            }
        }

        protected void gvHistoricalPOTrends_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            int indexOfColumn = 0;
            if (e.Row.Cells.Count > indexOfColumn)
            {
                e.Row.Cells[indexOfColumn].Visible = false;

            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Justify;
                decimal d1 = Decimal.Parse(e.Row.Cells[2].Text);
                decimal rounded1 = Decimal.Round(d1, 2);
                e.Row.Cells[2].Text = rounded1.ToString("#,##0.##");

                e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Justify;
                decimal d = Decimal.Parse(e.Row.Cells[3].Text);
                decimal rounded = Decimal.Round(d, 2);
                e.Row.Cells[3].Text = rounded.ToString("#,##0.##");
            }
        }

        protected void gvRatio_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Justify;
                decimal d1 = Decimal.Parse(e.Row.Cells[1].Text);
                decimal rounded1 = Decimal.Round(d1, 2);
                e.Row.Cells[1].Text = rounded1.ToString();

            }
        }
    }
}