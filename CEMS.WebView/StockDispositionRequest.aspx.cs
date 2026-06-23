using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Services;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using CEMS.WebView.UserControls;
using CEMS.DataAccess;

namespace CEMS.WebView
{
    public partial class StockDispositionRequest : System.Web.UI.Page
    {
        StockDispositionRequestDataAccess stockDispositionDataAccess = new StockDispositionRequestDataAccess();
        StockDispositionRequestDTO stockdispositionrequestdto = new StockDispositionRequestDTO();
        IStockDispositionRequestPresenter stockdispositionrequestPresenter = (new Resolver()).ResolverStockDispositionRequestPresenter();
        string strSearch = "";
        string SearchType = "";
        DataTable dtPart = new DataTable();
        int hfItemIDs, stockDisID;

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {
                Session.Remove("CreateTable");
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Stock Disposition Request";
                Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                fillWareHouseDropdown("");

                fillUOM1();
                fillReason();
                FillStatus();
                //tblSelectedItem.Visible = false;
                txtDesc.Enabled = false;

                if (Request.QueryString["SDReqID"] != null && Request.QueryString["CommandType"] == "View")
                {
                    if (Convert.ToInt32(Request.QueryString["SDReqID"].ToString()) > 0)
                    {
                        int SDReqID = Convert.ToInt32(Request.QueryString["SDReqID"].ToString());
                        GetDetails(SDReqID);
                    }
                }
            }
        }

        private void GetDetails(int StockDispositionID)
        {
            try
            {
                DataSet ds;
                ds = stockDispositionDataAccess.GetStockDispositionView(StockDispositionID);
                ddlWHName.SelectedItem.Text = ds.Tables[0].Rows[0]["WHName"].ToString();
                txtItemNo.Text = ds.Tables[0].Rows[0]["ItemNo"].ToString();
                txtDesc.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                txtQtyDespose.Text = ds.Tables[0].Rows[0]["QtyDispose"].ToString();
                txtUOM.Text = ds.Tables[0].Rows[0]["StockUOM"].ToString();
                ddlReason.SelectedValue = ds.Tables[0].Rows[0]["ReasonCodeID"].ToString();
                txtRequestDate.Text = ds.Tables[0].Rows[0]["RequestDate"].ToString();
                txtDistributoreComment.Text = ds.Tables[0].Rows[0]["DistributoreComment"].ToString();
                ddlWHName.Enabled = false;
                txtQtyDespose.Enabled = false;
                ddlReason.Enabled = false;
                txtDistributoreComment.Enabled = false;
                btnCreateRequest.Visible = false;
               

            }
            catch (Exception)
            {

                throw;
            }
        }
        private void FillStatus()
        {

            DataSet ds = new DataSet();

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, "select statusID,StatusName from StatusMaster");

                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlstatus.DataSource = ds;
                    ddlstatus.DataTextField = "StatusName";
                    ddlstatus.DataValueField = "statusID";
                    ddlstatus.DataBind();

                }
                else
                {
                    ddlstatus.DataSource = null;
                    ddlstatus.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        private void fillWareHouseDropdown(string DealerID)
        {

            Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            stockdispositionrequestdto.DealerID = Session["DealerID"].ToString();
            DataSet ds1 = stockdispositionrequestPresenter.getWareHouse(stockdispositionrequestdto);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlWHName.DataSource = ds1;
                ddlWHName.DataTextField = "WHName";
                ddlWHName.DataValueField = "WHID";
                ddlWHName.DataBind();

            }
            ddlWHName.Items.Insert(0, "Select");
        }




        void fillReason()
        {
            DataSet ds;

            try
            {

                ds = stockdispositionrequestPresenter.GetReasonCode();
                if (Common.IsValidDataSet(ds))
                {
                    ddlReason.DataSource = ds;
                    ddlReason.DataTextField = "ReasonName";
                    ddlReason.DataValueField = "ReasonID";
                    ddlReason.DataBind();
                }
                else
                {
                    ddlReason.DataSource = null;
                    ddlReason.DataBind();
                }
                ddlReason.Items.Insert(0, "Select");
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }
        private void fillUOM1()
        {
            DataSet ds = stockdispositionrequestPresenter.GetUOM();
            if (Common.IsValidDataSet(ds))
            {
                ddlUOM1.DataSource = ds;
                ddlUOM1.DataTextField = "UOMNAME";
                ddlUOM1.DataValueField = "UOMID";
                ddlUOM1.DataBind();
            }
            else
            {
                ddlUOM1.DataSource = null;
                ddlUOM1.DataBind();
            }
        }
        protected void btnCreateRequest_Click(object sender, EventArgs e)
        {
            insertTemp();

        }



        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetDescription(string prefixText, int count, string contextKey)
        {

            DataSet dsDetails = new DataSet();


            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@contextKey", contextKey);
            parameter[1] = new SqlParameter("@prefixText", prefixText);
            parameter[2] = new SqlParameter("@selectDetails", null);

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_StockDispose", parameter);
            List<string> ItemCodes = new List<string>();
            string items;
            //foreach (DataRow row in dsDetails.Tables[0].Rows)
            //{
            //     = row["Description"].ToString();

            //    ItemCodes.Add(items);
            //}

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                items = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["Description"].ToString(), row["PartNumber"].ToString());
                //CName = row["CustomerName"].ToString();
                ItemCodes.Add(items);
            }

            return ItemCodes;
        }



        private void insertTemp()
        {
            if (Convert.ToDecimal(txtCurrStock.Text) < Convert.ToDecimal(txtQtyDespose.Text))
            {
                uscMsgBox1.AddMessage("Sorry Quantity is Greter than Stock!", uscMsgBox.enmMessageType.Attention);
                return;
            }
            else
            {
                //if (txtDesc.Text != null && txtItemNo.Text != null && txtQtyDespose.Text != null && txtRequestDate.Text != null)
                //{
                ViewState["WareHouseName"] = ddlWHName.SelectedItem.Text + "|";
                ViewState["Status"] = ddlstatus.SelectedItem.Text + "|";
                ViewState["ItemNo"] = txtItemNo.Text + "|";
                ViewState["Description"] = txtDesc.Text + "|";//ddlDesc.SelectedValue
                ViewState["CurrentStock"] = txtCurrStock.Text + "|";
                ViewState["StockUOM"] = txtUOM.Text + "|";
                ViewState["DisposeQty"] = txtQtyDespose.Text + "|";
                ViewState["DisposeUOM"] = ddlUOM1.SelectedItem.Text + "|";

                ViewState["ReasonCode"] = ddlReason.SelectedItem.Text + "|";
                ViewState["RequestDate"] = txtRequestDate.Text + "|";
                ViewState["WHID"] = ddlWHName.SelectedValue + "|";
                ViewState["StockUOMID"] = Session["UOMID"] + "|";
                ViewState["DisposeUOM1"] = ddlUOM1.SelectedValue + "|";
                ViewState["PartNumber"] = Session["ItemID"] + "|";
                ViewState["ReasonCode1"] = ddlReason.SelectedValue + "|";
                ViewState["DistributoreComment"] = txtDistributoreComment.Text + "|";
                CreateTablePart();
            }
        }

        public void CreateTablePart()
        {

            string[] sa = ViewState["WareHouseName"].ToString().Split('|');
            string[] sb = ViewState["Status"].ToString().Split('|');
            string[] sc = ViewState["ItemNo"].ToString().Split('|');
            string[] sd = ViewState["Description"].ToString().Split('|');
            string[] se = ViewState["CurrentStock"].ToString().Split('|');
            string[] sf = ViewState["StockUOM"].ToString().Split('|');
            string[] sg = ViewState["DisposeQty"].ToString().Split('|');
            string[] sh = ViewState["DisposeUOM"].ToString().Split('|');
            string[] si = ViewState["ReasonCode"].ToString().Split('|');
            string[] sj = ViewState["RequestDate"].ToString().Split('|');
            string[] sk = ViewState["WHID"].ToString().Split('|');
            string[] sl = ViewState["StockUOMID"].ToString().Split('|');
            string[] sm = ViewState["PartNumber"].ToString().Split('|');
            string[] sn = ViewState["DisposeUOM1"].ToString().Split('|');
            string[] so = ViewState["ReasonCode1"].ToString().Split('|');

            string[] sp = ViewState["DistributoreComment"].ToString().Split('|');

            int recordnum = sa.Length;
            int count = 0;
            dtPart = (DataTable)Session["CreateTable"];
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
                dr["ID"] = Guid.NewGuid();
                dr["WareHouseName"] = sa[j].ToString();
                dr["Status"] = sb[j].ToString();
                dr["ItemNo"] = sc[j].ToString();
                dr["Description"] = sd[j].ToString();
                dr["CurrentStock"] = se[j].ToString();
                dr["StockUOM"] = sf[j].ToString();
                dr["DisposeQty"] = sg[j].ToString();
                dr["DisposeUOM"] = sh[j].ToString();
                dr["ReasonCode"] = si[j].ToString();
                dr["RequestDate"] = sj[j].ToString();
                dr["WHID"] = sk[j].ToString();
                dr["StockUOMID"] = sl[j].ToString();
                dr["PartNumber"] = sm[j].ToString();
                dr["DisposeUOM1"] = sn[j].ToString();
                dr["ReasonCode1"] = so[j].ToString();


                dr["DistributoreComment"] = sp[j].ToString();


                dtPart.Rows.Add(dr);

            }
            Session["CreateTable"] = dtPart;


            rptMyCart.DataSource = dtPart;
            rptMyCart.DataBind();
            //txtRequestDate.Text = "";
            txtItemNo.Text = "";

            ddlReason.SelectedIndex = 0;
            ddlstatus.SelectedIndex = 0;
            ddlUOM1.SelectedIndex = 0;
            ddlUOM1.SelectedIndex = 0;
            txtCurrStock.Text = "";
            txtQtyDespose.Text = "";
            btnSubmit.Visible = true;
            //tblSelectedItem.Visible = true;
            txtDesc.Text = "";
            txtDistributoreComment.Text = "";
            txtUOM.Text = "";


        }

        public DataTable createTableForPart()
        {
            dtPart = new DataTable();
            dtPart.Columns.Add("ID");
            dtPart.Columns.Add("WareHouseName");
            dtPart.Columns.Add("Status");
            dtPart.Columns.Add("ItemNo");
            dtPart.Columns.Add("Description");
            dtPart.Columns.Add("CurrentStock");
            dtPart.Columns.Add("StockUOM");
            dtPart.Columns.Add("DisposeQty");
            dtPart.Columns.Add("DisposeUOM");
            dtPart.Columns.Add("ReasonCode");
            dtPart.Columns.Add("RequestDate");
            dtPart.Columns.Add("WHID");
            dtPart.Columns.Add("StockUOMID");
            dtPart.Columns.Add("PartNumber");
            dtPart.Columns.Add("DisposeUOM1");
            dtPart.Columns.Add("ReasonCode1");

            dtPart.Columns.Add("DistributoreComment");


            dtPart.AcceptChanges();
            return dtPart;
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            int count = 0;
            DataSet ds = new DataSet();
            if (rptMyCart.Items.Count > 0 && Session["createtable"] != null)
            {
                DataTable dtpoparts = (DataTable)Session["createtable"];
                for (int i = 0; i < dtpoparts.Rows.Count; i++)
                {
                    stockdispositionrequestdto.WHID = dtpoparts.Rows[i]["WHID"].ToString();
                    stockdispositionrequestdto.Status = dtpoparts.Rows[i]["Status"].ToString();
                    stockdispositionrequestdto.PartNumber = dtpoparts.Rows[i]["PartNumber"].ToString();
                    stockdispositionrequestdto.CurrentStock = dtpoparts.Rows[i]["CurrentStock"].ToString();

                    stockdispositionrequestdto.StockUOMID = dtpoparts.Rows[i]["StockUOMID"].ToString();
                    stockdispositionrequestdto.DisposeQty = dtpoparts.Rows[i]["DisposeQty"].ToString();
                    stockdispositionrequestdto.DisposeUOM1 = dtpoparts.Rows[i]["DisposeUOM1"].ToString();
                    stockdispositionrequestdto.ReasonCode1 = dtpoparts.Rows[i]["ReasonCode1"].ToString();
                    stockdispositionrequestdto.RequestDate = dtpoparts.Rows[i]["RequestDate"].ToString();
                    stockdispositionrequestdto.DistributoreComment = dtpoparts.Rows[i]["DistributoreComment"].ToString();
                    stockdispositionrequestdto.DealerID = Session["DealerID"].ToString();

                    ds = stockdispositionrequestPresenter.InsertStockDispose(stockdispositionrequestdto);
                    if (ds != null)
                    {
                        count++;
                        stockDisID = Convert.ToInt32(ds.Tables[0].Rows[0]["StockDisposeID"].ToString());
                        stockdispositionrequestdto.StockDispositionNo = Convert.ToInt32(ds.Tables[0].Rows[0]["StockDispositionNo"].ToString());
                        //  
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Stock Disposition Request No:" + stockdispositionrequestdto.StockDispositionNo + " Successfully Sent')", true);
                        btnSubmit.Visible = false;
                        Session["createtable"] = null;
                        ddlWHName.SelectedIndex = -1;
                        btnSubmit.Visible = true;
                        //tblSelectedItem.Visible = false;

                        rptMyCart.DataSource = null;
                        rptMyCart.DataBind();
                    }
                }
            }

            if (count != 0)
            {
                uscMsgBox1.AddMessage("Stock Disposition Request No:" + stockdispositionrequestdto.StockDispositionNo + " Successfully Sent", uscMsgBox.enmMessageType.Success);
            }
            hfchkEdit.Value = "0";
        }


        protected void ddlWHName_SelectedIndexChanged(object sender, EventArgs e)
        {
            hfchkEdit.Value = "1";
            if (ddlWHName.SelectedValue != "Select")
            {
                AutoDescription.ContextKey = ddlWHName.SelectedValue;
                txtDesc.Enabled = true;
            }
            else
            {
                txtDesc.Enabled = false;
            }

        }


        protected void txtDesc_TextChanged(object sender, EventArgs e)
        {

            hfchkEdit.Value = "1";
            string ItemId = hfAutoItemId.Value;
            DataSet dsDetails = new DataSet();

            SqlParameter[] sp = new SqlParameter[2];
            sp[0] = new SqlParameter("@selectDetails", ddlWHName.SelectedValue.Replace("'", "''"));
            sp[1] = new SqlParameter("@description", ItemId);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_StockDispose", sp);
            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0)
            {
                try
                {
                    txtItemNo.Text = dt.Rows[0]["ItemNo"].ToString();
                    txtCurrStock.Text = dt.Rows[0]["Stock"].ToString();
                    Session["ItemID"] = dt.Rows[0]["PartNumber"].ToString();
                    txtUOM.Text = dt.Rows[0]["UOMName"].ToString();
                    Session["UOMID"] = dt.Rows[0]["UOM"].ToString();

                }
                catch
                {

                }
            }
        }

        protected void txtRequestDate_Load(object sender, EventArgs e)
        {
            //DateTime d = DateTime.Now;

            //txtRequestDate.Text = d.ToShortDateString();
            //txtRequestDate.Text = d.ToString("dd/MM/yyyy");

            txtRequestDate.Text = DateTime.Now.ToString("dd MMM yyyy");

        }

        protected void txtQtyDespose_TextChanged(object sender, EventArgs e)
        {
            //int stock = Convert.ToInt32(txtCurrStock.Text);
            //int Qty = Convert.ToInt32(txtQtyDespose.Text);
            //if (Qty >= stock)
            //{
            //    lblMassesge.Text = "Sorry Stock is Less than Qty";
            //}
        }

        protected void gvTempGrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = 0;
            GridView grid = sender as GridView;

            switch (e.CommandName)
            {

                case "Deleterow":
                    index = Convert.ToInt32(e.CommandArgument);
                    DataTable dt1 = (DataTable)Session["CreateTable"];
                    List<DataRow> rows_to_remove = new List<DataRow>();
                    foreach (DataRow row in dt1.Rows)
                    {
                        if (row["ID"].ToString() == index.ToString())
                        {
                            rows_to_remove.Add(row);
                        }
                    }

                    foreach (DataRow row in rows_to_remove)
                    {
                        dt1.Rows.Remove(row);
                        dt1.AcceptChanges();
                    }

                    Session["CreateTable"] = dt1;
                    BindParts();
                    break;

            }
        }

        private void BindParts()
        {
            DataTable dt = (DataTable)Session["CreateTable"];
            rptMyCart.DataSource = dt;
            rptMyCart.DataBind();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("StockDispositionRequestList.aspx");
        }

        protected void rptMyCart_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            // var index = 0;
            string command = e.CommandName;

            string itemId = e.CommandArgument.ToString();
            if (command == "Delete")
            {
                var index = e.CommandArgument;
                DataTable dt1 = (DataTable)Session["CreateTable"];
                List<DataRow> rows_to_remove = new List<DataRow>();
                foreach (DataRow row in dt1.Rows)
                {
                    if (row["ID"].ToString() == index.ToString())
                    {
                        rows_to_remove.Add(row);
                    }
                }

                foreach (DataRow row in rows_to_remove)
                {
                    dt1.Rows.Remove(row);
                    dt1.AcceptChanges();
                }

                Session["CreateTable"] = dt1;
                BindParts();

            }

            if (command == "Edit")
            {
                var index = e.CommandArgument;
                DataTable dt1 = (DataTable)Session["CreateTable"];
                List<DataRow> rows_to_remove = new List<DataRow>();
                foreach (DataRow row in dt1.Rows)
                {
                    if (row["ID"].ToString() == index.ToString())
                    {
                        txtDesc.Text = row["Description"].ToString();
                        Session["ItemID"] = row["PartNumber"].ToString();

                        txtCurrStock.Text = row["CurrentStock"].ToString();
                        txtQtyDespose.Text = row["DisposeQty"].ToString();
                        ddlReason.SelectedValue = row["ReasonCode1"].ToString();

                        txtDistributoreComment.Text = row["DistributoreComment"].ToString();


                    }

                }


                foreach (DataRow row in dt1.Rows)
                {
                    if (row["ID"].ToString() == index.ToString())
                    {
                        rows_to_remove.Add(row);
                    }
                }

                foreach (DataRow row in rows_to_remove)
                {
                    dt1.Rows.Remove(row);
                    dt1.AcceptChanges();
                }

                Session["CreateTable"] = dt1;
                BindParts();
            }
        }



        protected void imgHelp_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write(string.Format("<script>window.open('{0}','_blank');</script>", "StockDispositionHelp.aspx"));
        }
    }

}