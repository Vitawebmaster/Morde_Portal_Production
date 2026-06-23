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
using CEMS.WebView.ExtensionMethod;
using CEMS.DataAccess;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{

    public partial class SampleRequest : System.Web.UI.Page
    {

        SampleRequestDTO samplerequestdto = new SampleRequestDTO();
        ISampleRequestPresenter samplerequestPresenter = (new Resolver()).ResolverSampleRequestPresenter();
        SampleRequestDataAccess sampleRequestDataAccess = new SampleRequestDataAccess();
        DataTable dtPart = new DataTable();
        public static int SampleRequestID;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session.Remove("CreateTable1");
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Sample Request";
                int DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
                Session["DealerID"] = DealerID;
                fillWareHouseDropdown("");

                FillStatus();

                btnSubmit.Visible = false;


                autofillDesc.ContextKey = DealerID.ToString();
                DateTime Datetime = System.DateTime.Now;
                txtRequestDate.Text = System.DateTime.Now.ToString();

                string Dt = DateTime.Now.ToString("dd MMM yyyy");
                txtRequestDate.Text = Dt;

                if (Request.QueryString["SampleReqID"] != null && Request.QueryString["CommandType"] == "View")
                {
                    if (Convert.ToInt32(Request.QueryString["SampleReqID"].ToString()) > 0)
                    {
                        int SampleReqID = Convert.ToInt32(Request.QueryString["SampleReqID"].ToString());
                        Setdata(SampleReqID);

                    }
                }
            }
        }

        private void Setdata(int id)
        {
            SampleApprovalDataAccess SampleDataAccess = new SampleApprovalDataAccess();

            DataSet ds = SampleDataAccess.GetSampleDetailsById(id);
            txtRequestDate.Text = ds.Tables[0].Rows[0]["RequestDate"].ToString();
            txtCustomername.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
            txtdesc.Text = ds.Tables[0].Rows[0]["Description"].ToString();
            txtSamplesize.Text = ds.Tables[0].Rows[0]["Samplesize"].ToString();
            txtQty.Text = ds.Tables[0].Rows[0]["NoOfSample"].ToString();
            txtSampleQty.Text = ds.Tables[0].Rows[0]["SampleQty"].ToString();
            txtDistributoreComment.Text = ds.Tables[0].Rows[0]["DistributoreComment"].ToString();

            txtCustomername.Enabled = false;
            txtCustomername.Enabled = false;
            txtdesc.Enabled = false;
            txtSamplesize.Enabled = false;
            txtQty.Enabled = false;
            txtSampleQty.Enabled = false;
            txtDistributoreComment.Enabled = false;
            btnCreateRequest.Visible = false;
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
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        private void fillWareHouseDropdown(string DealerID)
        {
            Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
            samplerequestdto.DealerID = Session["DealerID"].ToString();
            DataSet ds1 = samplerequestPresenter.getWareHouse(samplerequestdto);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlWHName.DataSource = ds1;
                ddlWHName.DataTextField = "WHName";
                ddlWHName.DataValueField = "WHID";
                ddlWHName.DataBind();
                ddlWHName.Items.Insert(0, "Select");
            }

        }

        //private void fillUOM()
        //{
        //    DataSet ds = samplerequestPresenter.GetUOM();
        //    if (Common.IsValidDataSet(ds))
        //    {
        //        ddlUOM.DataSource = ds;
        //        ddlUOM.DataTextField = "UOMNAME";
        //        ddlUOM.DataValueField = "UOMID";
        //        ddlUOM.DataBind();
        //    }
        //    else
        //    {
        //        ddlUOM.DataSource = null;
        //        ddlUOM.DataBind();
        //    }
        //    ddlUOM.Items.Insert(0, "Select");
        //}


        //private void ShowSuccessToast(string Message)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm(); ShowSuccessToast('" + Message + "');", true);
        //}

        //private void ShowUnSuccessTost(string Message)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "", "HideForm();ShowUnSuccessToast('" + Message + "');", true);
        //}


        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> GetDescription(string prefixText, int count)
        //{

        //    DataSet dsDetails = new DataSet();

        //    dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "Proc_CEMSRevamp_StockDispose");
        //    List<string> ItemCodes = new List<string>();
        //    string items;
        //    foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {
        //        items = row["Description"].ToString();

        //        ItemCodes.Add(items);
        //    }

        //    return ItemCodes;
        //}


        protected void btnCreateRequest_Click(object sender, EventArgs e)
        {
            btnSubmit.Visible = true;
            insertTemp();
            //    tblSelectedItem.Visible = true;
            ddlWHName.SelectedIndex = -1;
            txtItemNo.Text = "";
            txtQty.Text = "";
            //txtUOM.Text = "";
            txtDistributoreComment.Text = "";
            txtdesc.Text = "";
            txtSamplesize.Text = "";
            txtSampleQty.Text = "";
            //   txtCustomername.Text = "";

        }

        private void insertTemp()
        {
            if (txtdesc.Text != null && txtQty.Text != null && txtRequestDate.Text != null)
            {
                ViewState["WareHouseName"] = ddlWHName.SelectedItem.Text + "|";
                ViewState["Status"] = ddlstatus.SelectedItem.Text + "|";
                ViewState["StatusID"] = ddlstatus.SelectedValue + "|";
                ViewState["ItemNo"] = txtItemNo.Text + "|";
                ViewState["Description"] = txtdesc.Text + "|";
                ViewState["RequestDate"] = txtRequestDate.Text + "|";
                ViewState["WHID"] = ddlWHName.SelectedValue + "|";
                ViewState["UOMID"] = Session["UOMID"] + "|";
                //ViewState["UOM"] = txtUOM.Text + "|";

                ViewState["DistributoreComment"] = txtDistributoreComment.Text + "|";
                ViewState["SampleSize"] = txtSamplesize.Text;
                ViewState["NoOfSample"] = txtQty.Text + "|";
                ViewState["SampleQty"] = txtSampleQty.Text;
                //ViewState["BaseUnit"] = ddlbaseuom.SelectedItem.Text;
                ViewState["CustomerName"] = txtCustomername.Text;
                CreateTablePart();
            }
            else
            {

            }
        }



        public void CreateTablePart()
        {
            string[] sb = ViewState["WareHouseName"].ToString().Split('|');
            string[] sc = ViewState["Status"].ToString().Split('|');
            string[] se = ViewState["ItemNo"].ToString().Split('|');
            string[] sf = ViewState["Description"].ToString().Split('|');
            string[] sg = ViewState["RequestDate"].ToString().Split('|');
            string[] sh = ViewState["WHID"].ToString().Split('|');
            //string[] si = ViewState["UOMID"].ToString().Split('|');
            //string[] sj = ViewState["UOM"].ToString().Split('|');
            string[] sm = ViewState["PartNumber"].ToString().Split('|');
            string[] so = ViewState["StatusID"].ToString().Split('|');
            string[] sp = ViewState["DistributoreComment"].ToString().Split('|');
            string[] sq = ViewState["SampleSize"].ToString().Split('|');
            //string[] sr = ViewState["BaseUnit"].ToString().Split('|');
            string[] sk = ViewState["NoOfSample"].ToString().Split('|');
            string[] sw = ViewState["SampleQty"].ToString().Split('|');
            string[] st = ViewState["CustomerName"].ToString().Split('|');

            int recordnum = sb.Length;
            int count = 0;
            dtPart = (DataTable)Session["CreateTable1"];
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
                dr["WareHouseName"] = sb[j].ToString();
                dr["Status"] = sc[j].ToString();
                dr["StatusID"] = so[j].ToString();
                dr["ItemNo"] = se[j].ToString();
                dr["Description"] = sf[j].ToString();
                dr["RequestDate"] = sg[j].ToString();
                dr["WHID"] = sh[j].ToString();
                //dr["UOMID"] = si[j].ToString();
                //dr["UOM"] = sj[j].ToString();
                dr["PartNumber"] = sm[j].ToString();
                dr["DistributoreComment"] = sp[j].ToString();
                dr["SampleSize"] = sq[j].ToString();
                //dr["BaseUnit"] = sr[j].ToString();
                dr["NoOfSample"] = sk[j].ToString();
                dr["SampleQty"] = sw[j].ToString();
                dr["CustomerName"] = st[j].ToString();
                dtPart.Rows.Add(dr);

            }
            Session["CreateTable1"] = dtPart;
            rptMyCart.DataSource = dtPart;
            rptMyCart.DataBind();


        }

        public DataTable createTableForPart()
        {
            dtPart = new DataTable();
            dtPart.Columns.Add("ID");
            dtPart.Columns.Add("WareHouseName");
            dtPart.Columns.Add("Status");
            dtPart.Columns.Add("StatusID");
            dtPart.Columns.Add("ItemNo");
            dtPart.Columns.Add("Description");
            dtPart.Columns.Add("RequestDate");
            dtPart.Columns.Add("WHID");
            dtPart.Columns.Add("UOMID");
            dtPart.Columns.Add("UOM");
            dtPart.Columns.Add("PartNumber");
            dtPart.Columns.Add("DistributoreComment");
            dtPart.Columns.Add("SampleSize");
            dtPart.Columns.Add("BaseUnit");
            dtPart.Columns.Add("NoOfSample");
            dtPart.Columns.Add("SampleQty");
            dtPart.Columns.Add("CustomerName");
            dtPart.AcceptChanges();
            return dtPart;
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            int resultppr = 0, count = 0;
            string DealerID, SampleRequestNo = "";
            DataSet ds = new DataSet();
            if (btnSubmit.Text == "Submit")
            {
                //samplerequestdto.status = ddlstatus.SelectedValue;
                //samplerequestdto.DealerID = Convert.ToInt32(DealerID);
                //ds = samplerequestPresenter.InsertSampleRequest(samplerequestdto);
                //if (ds != null)
                //{
                //    //SampleSDID = ds.Tables[0].Rows[0]["SampleSDID"].ToString();
                //    //samplerequestdto.SampleRequestNo = ds.Tables[0].Rows[0]["SampleRequestNo"].ToString();
                //}
                Session["DealerID"] = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
                DealerID = Session["DealerID"].ToString();

                if (rptMyCart.Items.Count > 0 && Session["CreateTable1"] != null)
                {
                    samplerequestdto.SampleRequestDate = txtRequestDate.Text;
                    samplerequestdto.DealerID = DealerID;
                    DataSet dsSampleRequest = sampleRequestDataAccess.InsertSampleRequestData(samplerequestdto);
                    if (dsSampleRequest != null)
                    {
                        SampleRequestID = Convert.ToInt32(dsSampleRequest.Tables[0].Rows[0]["ID"].ToString());
                        SampleRequestNo = dsSampleRequest.Tables[0].Rows[0]["SampleRequestNo"].ToString();

                    }
                    else
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Ooops!!! Some Issue Occured!!!!')", true);
                        uscMsgBox1.AddMessage("Ooops!!! Some Issue Occured!!!", uscMsgBox.enmMessageType.Error);
                    }
                }

                if (rptMyCart.Items.Count > 0 && Session["CreateTable1"] != null)
                {
                    DataTable dtpoparts = (DataTable)Session["CreateTable1"];
                    for (int i = 0; i < dtpoparts.Rows.Count; i++)
                    {
                        //samplerequestdto.WHID = dtpoparts.Rows[i]["WHID"].ToString();
                        samplerequestdto.StatusID = dtpoparts.Rows[i]["StatusID"].ToString();
                        samplerequestdto.PartNumber = dtpoparts.Rows[i]["PartNumber"].ToString();
                        samplerequestdto.UOMID = dtpoparts.Rows[i]["UOMID"].ToString();
                        samplerequestdto.RequestDate = dtpoparts.Rows[i]["RequestDate"].ToString();
                        samplerequestdto.DistributoreComment = dtpoparts.Rows[i]["DistributoreComment"].ToString();
                        samplerequestdto.SampleSize = dtpoparts.Rows[i]["SampleSize"].ToString();
                        samplerequestdto.BaseUnit = dtpoparts.Rows[i]["BaseUnit"].ToString();
                        samplerequestdto.NoOfSample = dtpoparts.Rows[i]["NoOfSample"].ToString();
                        samplerequestdto.SampleQty = dtpoparts.Rows[i]["SampleQty"].ToString();
                        samplerequestdto.CustomerName = dtpoparts.Rows[i]["CustomerName"].ToString();
                        samplerequestdto.SampleRequestID = SampleRequestID;
                        samplerequestdto.status = ddlstatus.SelectedValue;
                        samplerequestdto.DealerID = DealerID;
                        DataSet resultppr1 = samplerequestPresenter.InsertSampleRequest(samplerequestdto);
                    }
                    Session["CreateTable1"] = null;
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Request has been successfully sent and your Sample Request ID is " + SampleRequestID + "!!! ')", true);
                    uscMsgBox1.AddMessage("Request has been successfully sent and your Sample Request No is " + SampleRequestNo + "!!!", uscMsgBox.enmMessageType.Success);
                    rptMyCart.DataSource = null;
                    rptMyCart.DataBind();

                    //if (count > 0)
                    //{

                    //    if (resultppr != 0)
                    //    {
                    //        Session["CreateTable1"] = null;
                    //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Request has been successfully sent and your Sample Request ID is " + SampleRequestID + "!!! ')", true);
                    //        gvTempGrid.DataSource = null;
                    //        gvTempGrid.DataBind();
                    //    }
                    //}
                }
            }
        }


        //private void fillEditSample(string sampID)  /////////////////
        //{

        //    DataSet ds = new DataSet();
        //    //    SqlParameter[] sparam = new SqlParameter[1];
        //    //   sparam[0] = new SqlParameter("@SampleRequestMaster", sampID);

        //    try
        //    {
        //        //      ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "Proc_CEMS_FillGridEditSample", sparam);
        //        samplerequestdto.sampID = sampID;
        //        ds = samplerequestPresenter.FillGridEditSample(samplerequestdto);
        //        if (ds.Tables[0].Rows.Count > 0)
        //        {
        //            gvEditSample.DataSource = ds;
        //            gvEditSample.DataBind();

        //            //    upRegionData1.Update();


        //        }
        //        else
        //        {
        //            gvEditSample.DataSource = null;
        //            gvEditSample.DataBind();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //}
        protected void lblEdit_Click(object sender, EventArgs e)
        {


        }
        protected void gvSampleSD_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            //ScriptManager.RegisterStartupScript(this, this.GetType(), "", "ShowFormWarehouse() ;", true);  ////////
            //Control ctrl = e.CommandSource as Control;
            //if (ctrl != null)
            //{
            //    GridViewRow gvRow = ctrl.Parent.NamingContainer as GridViewRow;

            //    switch (e.CommandName)
            //    {
            //        case "SelectRow":

            //            string SID;
            //            Label lblSampleDisposeID = (Label)gvRow.FindControl("lblSampleDisposeID");


            //            SID = lblSampleDisposeID.Text;


            //            if (SID != null)
            //            {
            //                fillEditSample(SID);
            //                //     upRegionData1.Update();
            //                upRM.Update();
            //            }

            //            break;

            //    }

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
                    DataTable dt1 = (DataTable)Session["CreateTable1"];
                    List<DataRow> rows_to_remove = new List<DataRow>();
                    foreach (DataRow row in dt1.Rows)
                    {
                        if (row["PartNumber"].ToString() == index.ToString())
                        {
                            rows_to_remove.Add(row);
                        }
                    }

                    foreach (DataRow row in rows_to_remove)
                    {
                        dt1.Rows.Remove(row);
                        dt1.AcceptChanges();
                    }

                    Session["CreateTable1"] = dt1;
                    BindParts();
                    btnSubmit.Visible = false;
                    break;


            }
        }

        private void BindParts()
        {
            DataTable dt = (DataTable)Session["ItemsRecord"];
            rptMyCart.DataSource = dt;
            rptMyCart.DataBind();
        }

        protected void gvSampleSD_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    Label lblStatusName = (Label)e.Row.FindControl("lblStatusName");
            //    if (lblStatusName.Text == "Reject")
            //    {
            //        e.Row.BackColor = Color.Gainsboro;

            //    }
            //}
        }



        //protected void ddlDesc_TextChanged(object sender, EventArgs e)
        //{
        //    DataSet dsDetails = new DataSet();

        //    SqlParameter[] sp = new SqlParameter[1];
        //    sp[0] = new SqlParameter("@selectDetails", ddlDesc.SelectedValue);
        //    dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_SampleGetItemsDetails", sp);
        //    DataTable dt = dsDetails.Tables[0];
        //    if (dt.Rows.Count > 0)
        //    {
        //        try
        //        {
        //            txtItemNo.Text = dt.Rows[0]["ItemNo"].ToString();
        //            ViewState["PartNumber"] = dt.Rows[0]["ItemID"].ToString() + "|";
        //        }
        //        catch
        //        {

        //        }

        //    }
        //}

        //protected void ddlWHName_TextChanged(object sender, EventArgs e)
        //{
        //    string WHDealer;
        //    Session["DealerID"] = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
        //    WHDealer = Session["DealerID"].ToString();
        //    DataSet dsDetails = new DataSet();
        //    //dsDetails = AutoComplete.FetchAutoComplete(null, ddlWHName.SelectedValue.Replace("'", "''"), "Proc_CEMSRevamp_SampleDesc");
        //    SqlParameter[] sp = new SqlParameter[2];
        //    sp[0] = new SqlParameter("@selectDetails", ddlWHName.SelectedValue);
        //    sp[1] = new SqlParameter("@DealerID", WHDealer);
        //    dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_SampleDesc", sp);
        //    DataTable dt = dsDetails.Tables[0];
        //    if (dt.Rows.Count > 0)
        //    {
        //        try
        //        {

        //            ddlDesc.DataSource = dt;
        //            ddlDesc.DataTextField = "Description";
        //            ddlDesc.DataValueField = "ItemID";
        //            ddlDesc.DataBind();
        //            ddlDesc.Items.Insert(0, "Select");

        //        }
        //        catch
        //        {

        //        }
        //    }
        //}

        protected void txtdesc_TextChanged(object sender, EventArgs e)
        {

            hfchkEdit.Value = "1";
            DataSet ds = new DataSet();
            string contextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerStateID"].ToString();
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", null);
            parameter[1] = new SqlParameter("@selectDetails", txtdesc.Text.Replace("'", "''"));

            if (contextKey == "6")
            {
                parameter[2] = new SqlParameter("@DealerState", contextKey);
            }
            else
            {
                parameter[2] = new SqlParameter("@DealerState", "99");
            }

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_SampleGetItemsDetails", parameter);
            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0 && dt.Rows.Count <= 1)
            {
                txtItemNo.Text = dt.Rows[0]["ItemNo"].ToString();
                ViewState["PartNumber"] = dt.Rows[0]["ItemID"].ToString() + "|";
                Session["UOMID"] = dt.Rows[0]["UOMID"].ToString();
                //txtUOM.Text = dt.Rows[0]["UOMName"].ToString();
            }
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {
            //// int DealerStateId=Convert.ToInt32();
            //DataSet dsDetails = new DataSet();
            //SqlParameter[] parameter = new SqlParameter[3];

            //parameter[0] = new SqlParameter("@prefixText", contextKey);
            //parameter[1] = new SqlParameter("@Product", null);
            //if (prefixText == "6")
            //{
            //    parameter[2] = new SqlParameter("@DealerState", prefixText);
            //}
            //else
            //{
            //    parameter[2] = new SqlParameter("@DealerState", "99");
            //}
            //dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_SampleDesc", parameter);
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
        protected void ddlWHName_SelectedIndexChanged(object sender, EventArgs e)
        {
            //hfchkEdit.Value = "1";
            //if (ddlWHName.SelectedValue != "Select")
            //{
            //    autofillDesc.ContextKey = ddlWHName.SelectedValue;
            //    txtdesc.Enabled = true;
            //}
            //else
            //{
            //    txtdesc.Enabled = false;
            //}


        }

        protected void txtRequestDate_Load(object sender, EventArgs e)
        {
            //DateTime d = DateTime.Now;

            //txtRequestDate.Text = d.ToShortDateString();
            //txtRequestDate.Text = d.ToString("dd/MM/yyyy");
        }

        protected void txtNoofSamples_TextChanged(object sender, EventArgs e)
        {

            hfchkEdit.Value = "1";
            decimal sampleQty;
            sampleQty = (Convert.ToDecimal(txtSamplesize.Text) * Convert.ToDecimal(txtQty.Text) / 1000);

            txtSampleQty.Text = (sampleQty + " Kg".ToString());
        }

        protected void txtSamplesize_TextChanged(object sender, EventArgs e)
        {

            hfchkEdit.Value = "1";
            decimal sampleQty;
            if (txtQty.Text == "")
            {
                txtQty.Text = "0";
                sampleQty = (Convert.ToDecimal(txtSamplesize.Text) * Convert.ToDecimal(txtQty.Text) / 1000);
                txtSampleQty.Text = (sampleQty + " Kg".ToString());
            }
            else
            {
                sampleQty = (Convert.ToDecimal(txtSamplesize.Text) * Convert.ToDecimal(txtQty.Text) / 1000);
                txtSampleQty.Text = (sampleQty + " Kg".ToString());

            }

        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("SampleRequestList.aspx");
        }

        protected void rptMyCart_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string command = e.CommandName;

            string itemId = e.CommandArgument.ToString();
            if (command == "Delete")
            {
                var index = e.CommandArgument;
                DataTable dt1 = (DataTable)Session["CreateTable1"];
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

                Session["CreateTable1"] = dt1;
                BindParts();

            }
        }
    }
}