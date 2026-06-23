using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class ShipmentTracking : System.Web.UI.Page
    {
        DataTable dtPart = new DataTable();
        ShipmentTrackingDataAccess shipmentTrackingDataAccess = new ShipmentTrackingDataAccess();
        ShipmentTrackingDTO shipmentTrackingDTO = new ShipmentTrackingDTO();
        int ShipmentTrackingHeaderID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session.Remove("Packing");
                string dID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                Session["DealerID"] = dID.ToString();
                autoCustomerName.ContextKey = Session["DealerID"].ToString();

            }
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
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_GetCustomersForShipmentTracking", parameter);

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

        protected void BtnView_Click(object sender, EventArgs e)
        {
            ViewBillNumber();
        }

        private void ViewBillNumber()
        {
            try
            {
                if (txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    DateTime Fdate = DateTime.Parse(txtFromDate.Text);
                    string FromDate = Fdate.ToString("yyyyMMdd");

                    DateTime Tdate = DateTime.Parse(txtToDate.Text);
                    string ToDate = Tdate.ToString("yyyyMMdd");

                    DataSet ds = ShipmentTrackingDataAccess.FillGrid(Session["DealerID"].ToString(), hfCustomerId.Value, FromDate, ToDate);
                    if (Common.IsValidDataSet(ds))
                    {
                        gvPacking.DataSource = ds;
                        gvPacking.DataBind();
                        btnPack.Visible = true;
                        //btnUnpack.Visible = true;
                    }
                    else
                    {
                        gvPacking.DataSource = null;
                        gvPacking.DataBind();
                        btnPack.Visible = false;
                        btnUnpack.Visible = false;
                    }
                }
                else
                {
                    DataSet ds = ShipmentTrackingDataAccess.FillGrid(Session["DealerID"].ToString(), hfCustomerId.Value, "", "");
                    if (Common.IsValidDataSet(ds))
                    {
                        gvPacking.DataSource = ds;
                        gvPacking.DataBind();
                        btnPack.Visible = true;
                        //btnUnpack.Visible = true;
                    }
                    else
                    {
                        gvPacking.DataSource = null;
                        gvPacking.DataBind();
                        btnPack.Visible = false;
                        btnUnpack.Visible = false;
                    }

                }

            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void btnPack_Click(object sender, EventArgs e)
        {
            int count = 0;
            foreach (GridViewRow row in gvPacking.Rows)
            {
                CheckBox chboxGrid = (CheckBox)row.FindControl("chboxGrid");
                HiddenField hfBillItemId = (HiddenField)row.FindControl("hfBillItemId");
                Label lblSONumber = (Label)row.FindControl("lblSONumber");
                Label lblBillNumber = (Label)row.FindControl("lblBillNumber");
                HiddenField hfItemID = (HiddenField)row.FindControl("hfItemID");
                Label lblBilledQty = (Label)row.FindControl("lblBilledQty");
                HiddenField hfCustomerID = (HiddenField)row.FindControl("hfCustomerID");
                Session["CustID"] = hfCustomerID.Value;
                string FromDate = txtFromDate.Text;
                string Todate = txtToDate.Text;
                if (chboxGrid.Checked)
                {
                    count++;
                    //InsertItemsToTempTable(hfBillItemId.Value, lblBillNumber.Text, hfItemID.Value, lblBilledQty.Text, packingMaterial.ToString(), materialType.ToString(), packingMaterialID, materialTypeID);
                    InsertItemsToTempTable(hfBillItemId.Value, lblSONumber.Text, lblBillNumber.Text, hfItemID.Value, lblBilledQty.Text, hfCustomerID.Value, FromDate, Todate);
                    //clearPartsData();
                }
            }
            if (count == 0)
            {
                uscMsgBox1.AddMessage("Please Select One Record.", uscMsgBox.enmMessageType.Attention);
            }
        }

        //private void InsertItemsToTempTable(string BillItemId, string BillNumber, string ItemID, string BilledQty, string packingMaterial, string materialType, string packingMaterialID, string materialTypeID)
        private void InsertItemsToTempTable(string BillItemId, string SONumber, string BillNumber, string ItemID, string BilledQty, string CustomerID, string FromDate, string Todate)
        {
            Session["BillItemId"] = BillItemId + "|";
            Session["SONumber"] = SONumber + "|";
            Session["BillNumber"] = BillNumber + "|";
            Session["ItemID"] = ItemID + "|";
            Session["BilledQty"] = BilledQty + "|";
            Session["CustomerID"] = CustomerID + "|";
            Session["FromDate"] = FromDate + "|";
            Session["Todate"] = Todate + "|";
            CreateTablePart();
        }

        private void clearPartsData()
        {
            Session["BillItemId"] = null;
            Session["SONumber"] = null;
            Session["BillNumber"] = null;
            Session["ItemID"] = null;
            Session["BilledQty"] = null;
            Session["CustomerID"] = null;
            Session["FromDate"] = null;
            Session["Todate"] = null;
        }

        private void CreateTablePart()
        {
            int Count = 0;
            string[] sa = Session["BillItemId"].ToString().Split('|');
            string[] sb = Session["SONumber"].ToString().Split('|');
            string[] sc = Session["BillNumber"].ToString().Split('|');
            string[] sd = Session["ItemID"].ToString().Split('|');
            string[] se = Session["BilledQty"].ToString().Split('|');
            string[] sf = Session["CustomerID"].ToString().Split('|');
            string[] sg = Session["FromDate"].ToString().Split('|');
            string[] sh = Session["Todate"].ToString().Split('|');

            int recordnum = sa.Length;
            int count = 0;
            dtPart = (DataTable)Session["Packing"];
            if (dtPart != null)
            {
                count = dtPart.Rows.Count;
            }
            else
            {
                createTableForPart();
            }

            for (int j = 0; j < recordnum - 1; j++)
            {
                DataRow dr = dtPart.NewRow();
                dr["ID"] = (count + 1).ToString();
                dr["BillItemId"] = sa[j].ToString();
                dr["SONumber"] = sb[j].ToString();
                dr["BillNumber"] = sc[j].ToString();
                dr["ItemID"] = sd[j].ToString();
                dr["BilledQty"] = se[j].ToString();
                dr["CustomerID"] = sf[j].ToString();
                dr["FromDate"] = sg[j].ToString();
                dr["Todate"] = sh[j].ToString();
                dtPart.Rows.Add(dr);
                bool result = false;
                result = shipmentTrackingDataAccess.UpdatePackingStatus(sa[j].ToString());
                count++;
            }

            Session["Packing"] = dtPart;
            if (Session["Packing"] != null)
            {
                btnUnpack.Visible = true;
                btnsubmit.Visible = true;
                CtrlUCPacking.Bind(dtPart);
                ViewBillNumber();
            }
            else
            {
                btnUnpack.Visible = false;
                btnsubmit.Visible = false;
            }
        }

        public DataTable createTableForPart()
        {
            dtPart = new DataTable();
            dtPart.Columns.Add("ID");
            dtPart.Columns.Add("BillItemId");
            dtPart.Columns.Add("SONumber");
            dtPart.Columns.Add("BillNumber");
            dtPart.Columns.Add("ItemID");
            dtPart.Columns.Add("BilledQty");
            dtPart.Columns.Add("CustomerID");
            dtPart.Columns.Add("FromDate");
            dtPart.Columns.Add("Todate");
            //dtPart.Columns.Add("materialTypeID");
            return dtPart;
        }

        protected void btnUnpack_Click(object sender, EventArgs e)
        {
            DataTable dtPacking = (DataTable)Session["Packing"];
            if (dtPacking.Rows != null && dtPacking.Rows.Count > 0)
            {
                string[] array = new string[dtPacking.Rows.Count];
                string ids = null;
                for (int i = 0; i < dtPacking.Rows.Count; i++)
                {
                    array[i] = dtPacking.Rows[i]["BillItemId"].ToString();
                    //ids = ids + array[i] + ",";
                    //ids = "'"+ array[i] + "'";
                    ids = array[i];
                    if (ids != "")
                    {
                        bool result = shipmentTrackingDataAccess.UpdateUnPackingStatus(ids);
                        //ids = "";
                    }
                }
                //string Id = ids;
                //Id = Id.Substring(0, Id.Length -1);
            }
            Session.Remove("Packing");
            btnUnpack.Visible = false;
            btnsubmit.Visible = false;
            CtrlUCPacking.Bind(dtPart);
            ViewBillNumber();
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            string PackingFromDate;
            string PackingToDate;
            bool result = false;
            try
            {
                if (Session["Packing"] != null)
                {
                    if (txtFromDate.Text != "" && txtToDate.Text != "")
                    {
                        DateTime PackingFdate = DateTime.Parse(txtFromDate.Text);
                        PackingFromDate = PackingFdate.ToString("yyyy-MM-dd");

                        DateTime PackingTdate = DateTime.Parse(txtToDate.Text);
                        PackingToDate = PackingTdate.ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        PackingFromDate = null;
                        PackingToDate = null;
                    }
                    DataSet ds = shipmentTrackingDataAccess.InsertHeaderRecord(hfCustomerId.Value, PackingFromDate, PackingToDate);
                    if (ds != null)
                    {
                        ShipmentTrackingHeaderID = Convert.ToInt32(ds.Tables[0].Rows[0]["HeaderID"].ToString());
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Ooops!!! Some Issue Occured!!!!')", true);
                    }

                    if (Session["Packing"] != null)
                    {
                        DataTable dtSoPackingDetails = (DataTable)Session["Packing"];
                        for (int i = 0; i < dtSoPackingDetails.Rows.Count; i++)
                        {
                            shipmentTrackingDTO.ShipmentTrackingHeaderID = ShipmentTrackingHeaderID.ToString();
                            shipmentTrackingDTO.BillItemId = dtSoPackingDetails.Rows[i]["BillItemId"].ToString();
                            shipmentTrackingDTO.SONumber = dtSoPackingDetails.Rows[i]["SONumber"].ToString();
                            shipmentTrackingDTO.BillNumber = dtSoPackingDetails.Rows[i]["BillNumber"].ToString();
                            shipmentTrackingDTO.ItemID = dtSoPackingDetails.Rows[i]["ItemID"].ToString();
                            shipmentTrackingDTO.BilledQty = dtSoPackingDetails.Rows[i]["BilledQty"].ToString();
                            shipmentTrackingDTO.CustomerID = dtSoPackingDetails.Rows[i]["CustomerID"].ToString();
                            shipmentTrackingDTO.FromDate = dtSoPackingDetails.Rows[i]["FromDate"].ToString();
                            shipmentTrackingDTO.Todate = dtSoPackingDetails.Rows[i]["Todate"].ToString();
                            result = shipmentTrackingDataAccess.InsertSOPackingDetails(shipmentTrackingDTO);
                        }
                        if (result == true)
                        {
                            uscMsgBox1.AddMessage("Record submitted successfully and your Packing Id is : " + ShipmentTrackingHeaderID + "", uscMsgBox.enmMessageType.Success);
                            ClearFields();
                        }
                        else
                        {
                            uscMsgBox1.AddMessage("Oops some issue occured your record not submitted.", uscMsgBox.enmMessageType.Error);
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void ClearFields()
        {
            //txtCustName.Text = "";
            CtrlUCPacking.Bind(dtPart);
            btnUnpack.Visible = false;
            btnsubmit.Visible = false;
            Session.Remove("Packing");
            ViewBillNumber();
        }

        protected void txtCustName_TextChanged(object sender, EventArgs e)
        {
            if (txtCustName.Text != "")
            {
                DataSet dsDetails = new DataSet();
                string CustId = hfCustomerId.Value;
                string contextKey = Session["DealerID"].ToString();
                SqlParameter[] parameter = new SqlParameter[3];
                parameter[0] = new SqlParameter("@prefixText", null);
                parameter[1] = new SqlParameter("@selectDetails", CustId);
                parameter[2] = new SqlParameter("@DealerID", contextKey);
                dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_GetCustomersForShipmentTracking", parameter);
                if (dsDetails.Tables[0] != null && dsDetails.Tables[0].Rows.Count > 0)
                {
                    string CustomerID = dsDetails.Tables[0].Rows[0]["CustomerID"].ToString();
                    Session["CustomerID"] = CustomerID;
                }
            }
        }
    }
}