using CEMS.Utility.DataAccessUtility;
using CEMS.DataAccess;
using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class Customer_360 : System.Web.UI.Page
    {
        Customer_360DataAccess c360dataaccess = new Customer_360DataAccess();
        Customer_360DTO c360DTO = new Customer_360DTO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Customer 360";
                SetData();
            }
        }
        private void SetData()
        {
            autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

            Session.Remove("CustomerID");
            hfcustomerID.Value = "";

        }

        //protected void btnSubmit_Click(object sender, EventArgs e)
        //{
        //    lblAvgPaymentDays.Text = "";
        //    lblCurrentBalance.Text = "";
        //    GetCustomerPurchase();
        //    GetOutstanding();
        //    GetCurrentBalance();
        //    GetAvgPaymentDate();
        //    GetHistoricalPOTrends();
        //    GetConsumption();
        //    GetConsumptionRatio();
        //}

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@userid ", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetCustomers_Customer360", parameter);

            List<string> parts = new List<string>();
            string cName, Cid;

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                cName = row["CustomerName"].ToString();
                Cid = row["CustomerId"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());

                parts.Add(item);
            }
            return parts;
        }

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string Cid = hfcustomerID.Value;
                if (Cid != "")
                {
                    Session["CustomerID"] = Cid;
                }
            }
            catch
            {
            }
        }

        private void GetCustomerPurchase()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                c360DTO.userid = "";
            }
            else
            {
                c360DTO.userid = UID;
            }
            DataSet ds = c360dataaccess.FillCustomerPurchaseGrid(c360DTO);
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

        private void GetOpenConcerns()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                c360DTO.userid = "";
            }
            else
            {
                c360DTO.userid = UID;
            }
            DataSet ds = c360dataaccess.FillOpenConcernsGrid(c360DTO);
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

        private void GetConsumptionRatio()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                c360DTO.userid = "";
            }
            else
            {
                c360DTO.userid = UID;
            }

            DataSet ds = c360dataaccess.FillConsumptionRatioGrid(c360DTO);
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

        private void GetConsumption()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                c360DTO.userid = "";
            }
            else
            {
                c360DTO.userid = UID;
            }

            DataSet ds = c360dataaccess.FillConsumptionGrid(c360DTO);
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

        private void GetHistoricalPOTrends()
        {
            DataSet ds = new DataSet();
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                ds = c360dataaccess.FillHistoricalPOTrends(c360DTO);
            }
            else
            {
                c360DTO.userid = UID;
                ds = c360dataaccess.FillHistoricalPOTrends1(c360DTO);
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


        private void GetProductspo()
        {
            DataSet ds = new DataSet();
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                ds = c360dataaccess.FillProductspo(c360DTO);
            }
            else
            {
                c360DTO.userid = UID;
                ds = c360dataaccess.FillProductspo1(c360DTO);
            }



            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    gvProductspo.DataSource = ds;
                    gvProductspo.DataBind();
                    gvProductspo.UseAccessibleHeader = true;
                    gvProductspo.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                else
                {
                    gvProductspo.DataSource = null;
                    gvProductspo.DataBind();
                }
            }
            catch
            {

            }
        }


        private void GetOutstanding()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                c360DTO.userid = "";
            }
            else
            {
                c360DTO.userid = UID;
            }
            DataSet ds = c360dataaccess.FillOutstanding(c360DTO);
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
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                c360DTO.userid = "";
            }
            else
            {
                c360DTO.userid = UID;
            }
            DataSet ds = c360dataaccess.FillAvgPaymentDate(c360DTO);
            try
            {
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    Object = ds.Tables[0].Rows[0]["avgdays"].ToString();
                    if (Object.ToString() == "")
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
            c360DTO.customerid = Session["CustomerID"].ToString();
            if (DID == "1")
            {
                c360DTO.userid = "";
            }
            else
            {
                c360DTO.userid = UID;
            }
            DataSet ds = c360dataaccess.FillCurrentBalance(c360DTO);
            try
            {
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    Object = ds.Tables[0].Rows[0]["Balance"].ToString();
                    if (Object.ToString() == "")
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


        protected void gvPurchase_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Right;
                decimal d = Decimal.Parse(e.Row.Cells[1].Text);
                decimal rounded = Decimal.Round(d, 2);
                e.Row.Cells[1].Text = rounded.ToString("#,##0.##");

                e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Right;
                decimal d1 = Decimal.Parse(e.Row.Cells[2].Text);
                decimal rounded1 = Decimal.Round(d1, 2);
                e.Row.Cells[2].Text = rounded1.ToString("#,##0.##");
            }
        }

        protected void gvOutstandings_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Right;
                decimal d1 = Decimal.Parse(e.Row.Cells[2].Text);
                decimal rounded1 = Decimal.Round(d1, 2);
                e.Row.Cells[2].Text = rounded1.ToString("#,##0.##");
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

        protected void btnBackStep_Click(object sender, EventArgs e)
        {
            MulitView1.ActiveViewIndex = 0;
            txtCutomerName.Text = "";
            Session.Remove("CustomerID");
            hfcustomerID.Value = "";

            Response.Redirect("Customer_360.aspx");
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
           
            if(txtCutomerName.Text=="")
            {
                MulitView1.ActiveViewIndex = 0;
                uscMsgBox1.AddMessage("Please select the Customer Name", uscMsgBox.enmMessageType.Attention);
                Session.Remove("CustomerID");
                hfcustomerID.Value = "";
            }
            else if(hfcustomerID.Value == "")
            {
                uscMsgBox1.AddMessage("Invalid Customer", uscMsgBox.enmMessageType.Info);
                Session.Remove("CustomerID");
                hfcustomerID.Value = "";
                txtCutomerName.Text = "";
            }
            else
            {
                MulitView1.ActiveViewIndex = 1;
                c360DTO.customerid= Session["CustomerID"].ToString();
                DataSet ds = c360dataaccess.FillCustomerDetails(c360DTO);
                try
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblAddress.Text = ds.Tables[0].Rows[0]["Address"].ToString();
                        lblCustomerName.Text = txtCutomerName.Text;
                        lblDealerName.Text = ds.Tables[0].Rows[0]["DealerName"].ToString();
                    }

                    lblAvgPaymentDays.Text = "";
                    lblCurrentBalance.Text = "";
                    GetCustomerPurchase();
                    GetOutstanding();
                    GetCurrentBalance();
                    GetAvgPaymentDate();
                    GetHistoricalPOTrends();
                    GetConsumption();
                    GetConsumptionRatio();
                    GetProductspo();
                    GetOpenConcerns();
                }
                catch
                {

                }
               
            }
            Session.Remove("CustomerID");
            hfcustomerID.Value = "";
        }

        protected void gvProductspo_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Right;
                decimal d1 = Decimal.Parse(e.Row.Cells[1].Text);
                decimal rounded1 = Decimal.Round(d1, 2);
                e.Row.Cells[1].Text = rounded1.ToString("#,##0.##");

                e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Right;
                decimal d2 = Decimal.Parse(e.Row.Cells[2].Text);
                decimal rounded2 = Decimal.Round(d2, 2);
                e.Row.Cells[2].Text = rounded2.ToString("#,##0.##");

                e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Right;
                decimal d3 = Decimal.Parse(e.Row.Cells[3].Text);
                decimal rounded3 = Decimal.Round(d3, 2);
                e.Row.Cells[3].Text = rounded3.ToString("#,##0.##");

                e.Row.Cells[4].HorizontalAlign = HorizontalAlign.Right;
                decimal d4 = Decimal.Parse(e.Row.Cells[4].Text);
                decimal rounded4 = Decimal.Round(d4, 2);
                e.Row.Cells[4].Text = rounded4.ToString("#,##0.##");

                e.Row.Cells[5].HorizontalAlign = HorizontalAlign.Right;
                decimal d5 = Decimal.Parse(e.Row.Cells[5].Text);
                decimal rounded5 = Decimal.Round(d5, 2);
                e.Row.Cells[5].Text = rounded5.ToString("#,##0.##");

                e.Row.Cells[6].HorizontalAlign = HorizontalAlign.Right;
                decimal d6 = Decimal.Parse(e.Row.Cells[6].Text);
                decimal rounded6 = Decimal.Round(d6, 2);
                e.Row.Cells[6].Text = rounded6.ToString("#,##0.##");

            }
        }
    }
}