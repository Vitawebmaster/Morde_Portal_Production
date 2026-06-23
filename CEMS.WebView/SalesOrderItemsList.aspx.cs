using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;
using System.Configuration;

namespace CEMS.WebView
{
    public partial class SalesOrderItemsList : System.Web.UI.Page
    {
        SalesOrderItemListDataAccess SOIL = new SalesOrderItemListDataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            if (!IsPostBack)
            {
                SetData();
            }
        }

        private void SetData()
        {
            BindSalesOrderStatusData();
            autofillDesc.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            //  GetDealerName();

        }

        public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {

                FilterValues();
            }

        }

        private void BindSalesOrderStatusData()
        {
            DataSet ds = new DataSet();
            ds = SOIL.GetSalesOrderStatus();
            try
            {
                if (ds.Tables[0].Rows.Count > 0 && ds != null)
                {
                    ddlSOStatus.DataSource = ds.Tables[0];
                    ddlSOStatus.DataValueField = "SalesOrderStatusID";
                    ddlSOStatus.DataTextField = "Status";
                    ddlSOStatus.DataBind();
                }
                else
                {
                    ddlSOStatus.DataSource = null;
                    ddlSOStatus.DataBind();
                }
            }
            catch
            {
                throw;
            }

        }

        //private void GetDealerName()
        //{
        //    Dealer_360DataAccess d360ds = new Dealer_360DataAccess();
        //    Dealer_360DTO d360DTO = new Dealer_360DTO();

        //    d360DTO.UserId = "";

        //    DataSet ds = d360ds.FillDealerName(d360DTO);
        //    try
        //    {
        //        if (Common.IsValidDataSet(ds))
        //        {
        //            ddlDistributorName.DataSource = ds;
        //            ddlDistributorName.DataTextField = "DealerName";
        //            ddlDistributorName.DataValueField = "DealerID";
        //            ddlDistributorName.DataBind();
        //        }
        //        else
        //        {
        //            ddlDistributorName.DataSource = null;
        //            ddlDistributorName.DataBind();
        //        }
        //    }
        //    catch
        //    {

        //    }


        //}

        protected void txtdesc_TextChanged(object sender, EventArgs e)
        {
            if (txtdesc.Text != "")
            {
                DataSet ds = new DataSet();
                string Cid = hfitemid.Value;

                ds = SOIL.getitemdescription(Cid);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    Session["PartNumber"] = ds.Tables[0].Rows[0]["ItemID"].ToString();
                    txtdesc.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                }
            }
            else
            {
                Session.Remove("PartNumber");
            }

        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {


            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);

            parameter[2] = new SqlParameter("@DealerID", contextKey);

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetProducts_SO", parameter);
            List<string> Desc = new List<string>();
            string des, Cid;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                //des = row["Description"].ToString();

                //Cid = row["ItemID"].ToString();

                //string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem( row["ItemID"].ToString(),row["Description"].ToString());

                des = row["Description"].ToString();
                Cid = row["ItemID"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["Description"].ToString(), row["ItemID"].ToString());
                Desc.Add(item);


            }

            return Desc;

        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {

            //DataSet dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "Proc_CEMSRevamp_GetCustomersForSO");
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);

            List<string> customers = new List<string>();

            string CName;
            String Cid;
            string Html = "";

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                CName = row["CustomerName"].ToString();
                Cid = row["CustomerId"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());
                //CName = row["CustomerName"].ToString();
                customers.Add(item);
            }

            return customers;
        }

        protected void txtCustName_TextChanged(object sender, EventArgs e)
        {

            if (txtCustName.Text != "")
            {
                DataSet dsDetails = new DataSet();
                string CustId = hfCustomerId.Value;
                string contextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();


                SqlParameter[] parameter = new SqlParameter[3];

                parameter[0] = new SqlParameter("@prefixText", null);
                parameter[1] = new SqlParameter("@selectDetails", CustId);
                parameter[2] = new SqlParameter("@DealerID", contextKey);
                dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO", parameter);
                if (dsDetails.Tables[0] != null)
                {
                    DataTable dt = dsDetails.Tables[0];
                    if (dt.Rows.Count > 0)
                    {

                        txtCustName.Text = dt.Rows[0]["CustomerName"].ToString();
                        Session["CustomerID"] = dt.Rows[0]["CustomerID"].ToString();

                    }

                    else
                    {
                        Session.Remove("CustomerState");
                        Session.Remove("CustomerID");

                    }
                }
            }
            else
            {
                hfCustomerId.Value = "0";

                Session.Remove("CustomerState");
                Session.Remove("CustomerID");


            }


        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            FilterValues();
        }

        private void FilterValues()
        {
            string WhereText = "";
            DataSet dsDetails = new DataSet();

            if (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"]] != null && (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"] != ""))
            {
                WhereText += " and DM.DealerID = " + Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            }
            else
            {
                Response.Redirect("NewLogIn.aspx");
            }

            if (ddlSOStatus.SelectedIndex > 0)
            {

                WhereText += " and SOI.SalesOrderItemStatus = '" + ddlSOStatus.SelectedValue.ToString() + "'";



            }

            if (txtPoNo.Text != "")
            {

                WhereText += " and SO.SalesOrderNo ='" + txtPoNo.Text + "'";



            }

            if (txtCustName.Text != "" && Session["CustomerID"]!=null)
            {

                WhereText += " and SO.CustomerID ='" + Session["CustomerID"].ToString() + "'";



            }

            if (txtdesc.Text != "")
            {

                WhereText += " and IM.itemid ='" + Session["PartNumber"].ToString() + "'";


            }



            string str = " select SOI.SalesOrderItemID,SO.SalesOrderNo,DM.DealerName,CustomerMaster.CustomerName," +
                        " IM.Description,SOI.Quantity,Isnull(SOBI.BilledQty,0) as BilledQty,SOPLI.MRP," +
                        " SOPLI.BasicPrice,SOI.SubTotal,SOI.NetAmountPerUnit," +
                        " (select case when SOI.SalesOrderItemStatus is null then 'Created' when  SOI.SalesOrderItemStatus =1 then 'Created' " +
                        " when SOI.SalesOrderItemStatus =2 then 'Partially Billed'  end ) as SalesOrderItemStatus  " +
                        " from SalesOrder SO " +
                        " join SalesOrderItems SOI on SOI.SalesOrderID=SO.SalesOrderID " +
                        " left join DealerMaster DM on DM.DealerID=SO.DealerID " +
                        " left Join ItemMaster IM on IM.ItemId=SOI.ModelID " +
                        " left join SOPriceListMaster SOPLI on  SOPLI.SOItemId=SOI.SalesOrderItemId " +
                        " left join SalesOrderBillItems  SOBI on SOBI.SalesOrderItemId=SOI.SalesOrderItemID " +
                        " left join CustomerMaster on CustomerMaster.CustomerID=SO.CustomerID " +
                        " left join SalesOrderStatus on SOI.SalesOrderItemStatus=SalesOrderStatus.SalesOrderStatusID " +
                        " where ((SOI.SalesOrderItemStatus is null) or  SOI.SalesOrderItemStatus in (1)) " + WhereText +
                        " order by salesOrderNo desc";


            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, str);

            if (dsDetails.Tables != null && dsDetails.Tables[0].Rows.Count > 0)
            {
                gvSOItemList.DataSource = dsDetails;
                gvSOItemList.DataBind();
            }
            else
            {
                gvSOItemList.DataSource = null;
                gvSOItemList.DataBind();


            }

        }

        protected void btnPreClose_Click(object sender, EventArgs e)
        {
            int counter = 0;
            int count = 0;
            int Rows = gvSOItemList.Rows.Count;
            CheckBox chkbox = new CheckBox();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvSOItemList.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked)
                {
                    RowIndex = i;
                    counter++;
                }
            }
            if (counter == 0)
            {
                uscMsgBox1.AddMessage1("Please Select the Checkbox", uscMsgBox.enmMessageType.Attention, true, "");
            }
            else
            {
                foreach (GridViewRow gv in gvSOItemList.Rows)
                {
                    CheckBox ck = (CheckBox)gv.FindControl("chboxGrid");
                    if (ck.Checked == true)
                    {
                        Label lblSOItemID = (Label)gv.FindControl("lblSOItemID");

                        String Status = "4";//4 means preclosed
                        string ItemID = lblSOItemID.Text;
                        int ds = SOIL.PreCloseSoItem(Status, ItemID);
                        if (ds > 0)
                        {
                            count++;
                        }

                    }
                }
                if (count != 0)
                {
                    uscMsgBox1.AddMessage1("Selected Item are Closed", uscMsgBox.enmMessageType.Attention, true, "");
                }
            }
        }
    }
}