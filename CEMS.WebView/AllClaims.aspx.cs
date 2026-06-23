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
    public partial class AllClaims : System.Web.UI.Page
    {
        AllClaimsDTO allclaimsDTO = new AllClaimsDTO();
        AllClaimsDataAccess allclaimsDataAccess = new AllClaimsDataAccess();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
              //  FillGrid();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "All Claims";
                //  FillDropDown();
                Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                AutoCompleteExtenderDescription.ContextKey = Session["DealerID"].ToString();

                autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();

            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            FilterValues();
        }
        private void FilterValues()
        {
            string WhereText = "";
            DataSet dsDetails = new DataSet();
            WhereText = "where DealerMaster.DealerID='" + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString() + "'";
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
            if (Session["ItemId"] !=null)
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
                gvALLClaims.DataSource = dsDetails;
                gvALLClaims.DataBind();
                up1.Update();
            }
            else
            {
                gvALLClaims.DataSource = null;
                gvALLClaims.DataBind();
                uscMsgBox1.AddMessage("There is no record found!!!", uscMsgBox.enmMessageType.Attention);
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('There is no record found!!!')", true);
            }
            Session.Remove("ItemId");
        }

        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> GetDetails(string prefixText)
        //{
        //    DataSet dsDetails = new DataSet();

        //    dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "proc_CEMSRevamp_SearchCustomer_Web");
        //    List<string> parts = new List<string>();
        //    string cName;

        //    foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {

        //        cName = row["CustomerName"].ToString();

        //        parts.Add(cName);

        //    }

        //    return parts;
        //}

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_SearchCustomerForDealer_Web", parameter);
            //DataSet dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "proc_CEMSRevamp_SearchCustomerForDealer_Web");
            List<string> parts = new List<string>();
            string cName, Cid;

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                cName = row["CustomerName"].ToString();
                Cid = row["CustomerId"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());
                //CName = row["CustomerName"].ToString();
                parts.Add(item);
            }
            return parts;
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {
            // int DealerStateId=Convert.ToInt32();
            //DataSet dsDetails = new DataSet();
            //SqlParameter[] parameter = new SqlParameter[3];

            //parameter[0] = new SqlParameter("@prefixText", prefixText);
            //parameter[1] = new SqlParameter("@Product", null);
            //if (contextKey == "6")
            //{
            //    parameter[2] = new SqlParameter("@DealerState", contextKey);
            //}
            //else
            //{
            //    parameter[2] = new SqlParameter("@DealerState", "99");
            //}
            //dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
            //List<string> Desc = new List<string>();
            //string des;
            //foreach (DataRow row in dsDetails.Tables[0].Rows)
            //{
            //    des = row["Description"].ToString();
            //    Desc.Add(des);
            //}

            //return Desc;

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);

            parameter[2] = new SqlParameter("@DealerId", contextKey);

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetProductsForDealer", parameter);
            List<string> Desc = new List<string>();
            string des;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();
                Desc.Add(des);
            }

            return Desc;
        }

        //private void FillGrid()
        //{


        //    DataSet ds1 = new DataSet();
        //    try
        //    {
        //        string DealerID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
        //        allclaimsDTO.DealerID = DealerID;
        //        ds1 = allclaimsDataAccess.GetAllClaimsGrid(allclaimsDTO);
        //        if (ds1.Tables[0].Rows.Count > 0)
        //        {
        //            gvALLClaims.DataSource = ds1;
        //            gvALLClaims.DataBind();
        //            gvALLClaims.UseAccessibleHeader = true;
        //            gvALLClaims.HeaderRow.TableSection = TableRowSection.TableHeader;

        //        }
        //        else
        //        {
        //            gvALLClaims.DataSource = null;
        //            gvALLClaims.DataBind();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //}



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






        }

        //private void FillDropDown()
        //{
        //    DataSet ds1 = new DataSet();
        //    ds1 = allclaimsDataAccess.FillDropdown();


        //    ddlProductName.DataSource = ds1.Tables[0];
        //    ddlProductName.DataTextField = "Description";
        //    ddlProductName.DataValueField = "ItemID";
        //    ddlProductName.DataBind();

        //}

        protected void btnManualClaim_Click(object sender, EventArgs e)
        {
            Response.Redirect("Claims.aspx?id=0");
        }

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            string Cid = hfcustomerID.Value;
            //DataSet dsDetails = new DataSet();

            //dsDetails = AutoComplete.FetchAutoComplete(null, txtCustomerName.Text.Replace("'", "''"), "proc_CEMSRevamp_SearchCustomer_Web");
            //if (dsDetails.Tables[0].Rows.Count > 0)
            {
                Session["CustomerID"] = Cid;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            DDLStatus.SelectedIndex = 0;
            ddlProductName.Text = "";
            txtBillNO.Text = "";
            txtCustomerName.Text = "";
            txtToDate.Text = "";
            txtToDate.Text = "";

        }

        protected void btnok_Click(object sender, EventArgs e)
        {
            Response.Redirect("AllClaims.aspx");
        }


        //protected void btnSubmit_Click(object sender, EventArgs e)
        //{


        //    allclaimsDTO.SAPClaimNo = txtSAPClaimNo.Text;
        //    allclaimsDTO.SettlementNo = txtSettlementNo.Text;
        //    DataSet result = allclaimsDataAccess.InsertSAP(allclaimsDTO);
        //    if (result != null)
        //    {
        //        FillGrid();
        //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('SAP No Entered')", true);
        //        FillGrid();
        //    }
        //}
    }
}