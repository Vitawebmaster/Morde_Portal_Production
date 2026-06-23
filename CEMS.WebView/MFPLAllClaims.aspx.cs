using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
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
    public partial class MFPLAllClaims : System.Web.UI.Page
    {

        MFPLAllClaimsDTO mfplAllClaimsDTO = new MFPLAllClaimsDTO();
        MFPLAllClaimsDataAccess mfplAllClaimsDataAccess = new MFPLAllClaimsDataAccess();

        private string FilterDealerName;
        private string FilterCustomerName;
        private string FilterStatus;
        //   private string FilterSalesOrderNo;
        private string FilterDate;
        private string FilterBillNo;
        public static int DistributorID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                FillGrid();
                //     FillDropDown();

                AutoCompleteExtenderDescription.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString();

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "All Claims";

            }
        }
        protected void btnAllClaims_Click(object sender, EventArgs e)
        {
            Response.Redirect("UpdateSettlement.aspx?id=0");
        }


        private void FillDropDown()
        {
            //    DataSet ds1 = new DataSet();
            //    ds1 = mfplAllClaimsDataAccess.FillDropdown();


            //    ddlProductName.DataSource = ds1.Tables[0];
            //    ddlProductName.DataTextField = "Description";
            //    ddlProductName.DataValueField = "ItemID";
            //    ddlProductName.DataBind();

        }
        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {
            //int DealerStateId = Convert.ToInt32();
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);
            if (contextKey == "6")
            {
                parameter[2] = new SqlParameter("@DealerState", contextKey);
            }
            else
            {
                parameter[2] = new SqlParameter("@DealerState", "99");
            }
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
            List<string> Desc = new List<string>();
            string des;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();
                Desc.Add(des);
            }

            return Desc;

            //DataSet dsDetails = new DataSet();
            //SqlParameter[] parameter = new SqlParameter[3];

            //parameter[0] = new SqlParameter("@prefixText", prefixText);
            //parameter[1] = new SqlParameter("@Product", null);

            //parameter[2] = new SqlParameter("@DealerId", contextKey);

            //dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetProductsForDealer", parameter);
            //List<string> Desc = new List<string>();
            //string des;
            //foreach (DataRow row in dsDetails.Tables[0].Rows)
            //{
            //    des = row["Description"].ToString();
            //    Desc.Add(des);
            //}

            //return Desc;
        }
        protected void txtDiscription_TextChanged(object sender, EventArgs e)
        {
            ItemPriceDTO itemPriceDTO = new ItemPriceDTO();
            DataSet ds = new DataSet();
            string contextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString();
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@Product", ddlProductName.Text.Replace("'", "''"));

            if (contextKey == "6")
            {
                parameter[2] = new SqlParameter("@DealerState", contextKey);
            }
            else
            {
                parameter[2] = new SqlParameter("@DealerState", "99");
            }
            //  parameter[2] = new SqlParameter("@DealerState", Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString());
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0 && dt.Rows.Count <= 1)
            {
                Session["ItemId"] = dt.Rows[0]["ItemId"].ToString();

            }
            else
            {
                Session.Remove("ItemId");
            }
        }
        private void FillGrid()
        {
            DataSet ds1 = new DataSet();
            try
            {

                ds1 = mfplAllClaimsDataAccess.GetAllClaimsGrid();
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    gvMFPLALLClaims.DataSource = ds1;
                    gvMFPLALLClaims.DataBind();
                    gvMFPLALLClaims.UseAccessibleHeader = true;
                    gvMFPLALLClaims.HeaderRow.TableSection = TableRowSection.TableHeader;

                }
                else
                {
                    gvMFPLALLClaims.DataSource = null;
                    gvMFPLALLClaims.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetDetails(string prefixText)
        {
            DataSet dsDetails = new DataSet();

            dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "proc_CEMSRevamp_SearchCustomer_Web");
            List<string> parts = new List<string>();
            string cName;

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {

                cName = row["CustomerName"].ToString();

                parts.Add(cName);

            }

            return parts;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {

            FilterValues();
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetName(string prefixText, int count)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[1];
            //parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[0] = new SqlParameter("@Operation", "GetDistributorName");
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_DistributorName_Web", parameter);
            List<string> Vendor = new List<string>();
            string Name;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                Name = row["DealerName"].ToString();
                Vendor.Add(Name);
            }

            return Vendor;
        }

        private void FilterValues()
        {
            string WhereText = "";
            DataSet dsDetails = new DataSet();
            if (txtCustomerName.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and CustomerMaster.CustomerName='" + txtCustomerName.Text + "'";
                }
                else
                {
                    WhereText = "where CustomerMaster.CustomerName='" + txtCustomerName.Text + "'";
                }
            }
            if (Session["ItemId"] != null && ddlProductName.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and Claims.ItemId='" + Session["ItemId"].ToString() + "'";
                }
                else
                {
                    WhereText = "where Claims.ItemId='" + Session["ItemId"].ToString() + "'";
                }
            }
            if (DDLStatus.SelectedIndex > 0)
            {
                if (WhereText != "")
                {
                    WhereText += "and Claims.Status='" + DDLStatus.SelectedItem.Text + "'";
                }
                else
                {
                    WhereText = "where Claims.Status='" + DDLStatus.SelectedItem.Text + "'";
                }
            }


            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                if (WhereText != "")


                {
                    WhereText = "and Claims.ClaimDate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
                else
                {
                    WhereText = "where Claims.ClaimDate between '" + txtFromDate.Text + "' and '" + txtToDate.Text + "'";
                }
            }


            if (txtDealerName.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and DealerMaster.DealerName= '" + txtDealerName.Text + "'";
                }
                else
                {
                    WhereText = "where DealerMaster.DealerName= '" + txtDealerName.Text + "'";
                }
            }

            if (txtBillNO.Text != "")
            {
                if (WhereText != "")
                {
                    WhereText += "and Claims.BillNo= '" + txtBillNO.Text + "'";
                }
                else
                {
                    WhereText = "where Claims.BillNo= '" + txtBillNO.Text + "'";
                }
            }


            //     string AllFilters = "" + FilterDealerName + " " + FilterCustomerName + " " + FilterStatus + " " + FilterBillNo + " ";


            string str = " select Claims.ClaimsID,Claims.DealerID, " +
                         " Claims.ClaimNo, DealerMaster.DealerName,ClaimType.ClaimTypeName, " +
                         " Claims.ClaimDate,Claims.DiscountID,Claims.BillNo,Claims.SONo, " +
                         " Claims.InvoiceDate,CustomerMaster.CustomerName,Claims.SODate,Claims.InvoiceAmt, " +
                         " ItemMaster.Description,Claims.ClaimAmount,Claims.Comments,Claims.Status, " +
                         " Claims.DiscountAmount,Claims.ClaimSettlementID,SAPClaimNo.SAPClaimNo " +
                         " from Claims " +
                         " left join SAPClaimNo on SAPClaimNo.SettlementNo=Claims.ClaimSettlementID " +
                         " left join CustomerMaster on CustomerMaster.CustomerID=claims.CustomerID " +
                         " left join ItemMaster on ItemMaster.ItemID=Claims.ItemID " +
                         " left join DealerMaster on DealerMaster.DealerID=Claims.DealerID " +
                         " left join ClaimType on ClaimType.ID=Claims.ClaimType " + WhereText;


            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);

            //    return dsDetails;
            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvMFPLALLClaims.DataSource = dsDetails;
                gvMFPLALLClaims.DataBind();
            }
            else
            {
                //Mp1.Show();
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
            }

        }

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            DataSet dsDetails = new DataSet();

            dsDetails = AutoComplete.FetchAutoComplete(null, txtCustomerName.Text.Replace("'", "''"), "proc_CEMSRevamp_SearchCustomer_Web");
            if (dsDetails.Tables[0].Rows.Count > 0)
            {
                Session["CustomerID"] = dsDetails.Tables[0].Rows[0]["CustomerID"].ToString();
            }
        }

        protected void txtDealerName_TextChanged(object sender, EventArgs e)
        {
            txtDealerName.Text = "";
            DataSet dsDetails = AutoComplete.FetchAutoComplete(null, txtDealerName.Text.Replace("'", "''"), "Proc_CEMSRevamp_GetDistributorDetails");
            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0)
            {
                txtDealerName.Text = dt.Rows[0]["Dealer_SAP_ID"].ToString();
                DistributorID = Convert.ToInt32(dt.Rows[0]["DealerID"].ToString());
            }
        }

        protected void btnok_Click(object sender, EventArgs e)
        {
            Response.Redirect("MFPLAllClaims.aspx");
        }
    }
}