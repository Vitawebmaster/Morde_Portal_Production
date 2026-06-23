using CEMS.DataAccess;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using CEMS.WebView.UserControls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CEMS.WebView
{
    public partial class SampleRequestForSalesEmployee : System.Web.UI.Page
    {
        SampleRequestForSalesEmployeeDataAccess srds = new SampleRequestForSalesEmployeeDataAccess();
        SampleRequestForSalesEmployeeDTO srdto = new SampleRequestForSalesEmployeeDTO();
        DataTable dtPart = new DataTable();
        public static int SampleRequestID;

        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered1;
            if (!Page.IsPostBack)
            {
                Session.Remove("CreateTable1");
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Sample Request";
                autofillDesc.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                fillWareHouseDropdown("");

                FillStatus();

                btnSubmit.Visible = false;



                DateTime Datetime = System.DateTime.Now;
                txtRequestDate.Text = System.DateTime.Now.ToString();

                string Dt = DateTime.Now.ToString("dd MMM yyyy");
                txtRequestDate.Text = Dt;

                GetDealerName();
            }
        }

        public void MessageAnswered1(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("SampleRequestListForSalesEmployee.aspx");
            }

        }

        private void GetDealerName()
        {
            Dealer_360DataAccess d360ds = new Dealer_360DataAccess();
            Dealer_360DTO d360DTO = new Dealer_360DTO();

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
            SampleRequestDTO samplerequestdto = new SampleRequestDTO();
            SampleRequestDataAccess sampleRequestDataAccess = new SampleRequestDataAccess();
            Session["DealerID"] = ddlDealerName.SelectedValue.ToString();
            samplerequestdto.DealerID = Session["DealerID"].ToString();
            DataSet ds1 = sampleRequestDataAccess.getWareHouse(samplerequestdto);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlWHName.DataSource = ds1;
                ddlWHName.DataTextField = "WHName";
                ddlWHName.DataValueField = "WHID";
                ddlWHName.DataBind();
                ddlWHName.Items.Insert(0, "Select");
            }

        }

        protected void btnCreateRequest_Click(object sender, EventArgs e)
        {
            btnSubmit.Visible = true;
            insertTemp();

            ddlWHName.SelectedIndex = -1;
            txtItemNo.Text = "";
            txtQty.Text = "";

            txtDistributoreComment.Text = "";
            txtdesc.Text = "";
            txtSamplesize.Text = "";
            txtSampleQty.Text = "";
          //  txtCustomername.Text = "";

        }

        private void insertTemp()
        {
            if (txtdesc.Text != null && txtQty.Text != null && txtRequestDate.Text != null)
            {
              
                ViewState["Status"] = ddlstatus.SelectedItem.Text + "|";
                ViewState["StatusID"] = ddlstatus.SelectedValue + "|";
                ViewState["ItemNo"] = txtItemNo.Text + "|";
                ViewState["Description"] = txtdesc.Text + "|";
                ViewState["RequestDate"] = txtRequestDate.Text + "|";
                ViewState["PartNumber"] = Session["PartNumber"].ToString();
                ViewState["DistributoreComment"] = txtDistributoreComment.Text + "|";
                ViewState["SampleSize"] = txtSamplesize.Text;
                ViewState["NoOfSample"] = txtQty.Text + "|";
                ViewState["SampleQty"] = txtSampleQty.Text;

                ViewState["CustomerName"] = txtCustomername.Text;
                CreateTablePart();
            }
            else
            {

            }
        }

        public void CreateTablePart()
        {       
            string[] sb = ViewState["Status"].ToString().Split('|');
            string[] sc = ViewState["ItemNo"].ToString().Split('|');
            string[] sd = ViewState["Description"].ToString().Split('|');
            string[] se = ViewState["RequestDate"].ToString().Split('|');    
            string[] sf = ViewState["PartNumber"].ToString().Split('|');
            string[] sg = ViewState["StatusID"].ToString().Split('|');
            string[] sh = ViewState["DistributoreComment"].ToString().Split('|');
            string[] si = ViewState["SampleSize"].ToString().Split('|');
            string[] sj = ViewState["NoOfSample"].ToString().Split('|');
            string[] sk = ViewState["SampleQty"].ToString().Split('|');
            string[] sl = ViewState["CustomerName"].ToString().Split('|');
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
         
                dr["Status"] = sb[j].ToString();
      
                dr["ItemNo"] = sc[j].ToString();
                dr["Description"] = sd[j].ToString();
                dr["RequestDate"] = se[j].ToString();            
                dr["PartNumber"] = sf[j].ToString();
                dr["StatusID"] = sg[j].ToString();
                dr["DistributoreComment"] = sh[j].ToString();
                dr["SampleSize"] = si[j].ToString();

                dr["NoOfSample"] = sj[j].ToString();
                dr["SampleQty"] = sk[j].ToString();
                dr["CustomerName"] = sl[j].ToString();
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
            string  SampleRequestNo = "";
            DataSet ds = new DataSet();
            if (btnSubmit.Text == "Submit")
            {

              string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
               

                if (rptMyCart.Items.Count > 0 && Session["CreateTable1"] != null)
                {
                    srdto.SampleRequestDate = txtRequestDate.Text;
                    srdto.DealerID = DID;
                    DataSet dsSampleRequest = srds.InsertSampleRequestData(srdto);
                    if (dsSampleRequest != null)
                    {
                        SampleRequestID = Convert.ToInt32(dsSampleRequest.Tables[0].Rows[0]["ID"].ToString());
                        SampleRequestNo = dsSampleRequest.Tables[0].Rows[0]["SampleRequestNo"].ToString();

                    }
                    else
                    {

                        uscMsgBox1.AddMessage("Ooops!!! Some Issue Occured!!!", uscMsgBox.enmMessageType.Error);
                    }
                }

                if (rptMyCart.Items.Count > 0 && Session["CreateTable1"] != null)
                {
                    DataSet resultppr1 = new DataSet();
                    DataTable dtpoparts = (DataTable)Session["CreateTable1"];
                    for (int i = 0; i < dtpoparts.Rows.Count; i++)
                    {
                      
                        srdto.StatusID = dtpoparts.Rows[i]["StatusID"].ToString();
                        srdto.PartNumber = dtpoparts.Rows[i]["PartNumber"].ToString();
                        srdto.UOMID = "1";
                        srdto.RequestDate = dtpoparts.Rows[i]["RequestDate"].ToString();
                        srdto.DistributoreComment = dtpoparts.Rows[i]["DistributoreComment"].ToString();
                        srdto.SampleSize = dtpoparts.Rows[i]["SampleSize"].ToString();
                        srdto.BaseUnit = dtpoparts.Rows[i]["BaseUnit"].ToString();
                        srdto.NoOfSample = dtpoparts.Rows[i]["NoOfSample"].ToString();
                        srdto.SampleQty = dtpoparts.Rows[i]["SampleQty"].ToString();
                        srdto.CustomerName = dtpoparts.Rows[i]["CustomerName"].ToString();
                        srdto.SampleRequestID = SampleRequestID;
                        srdto.status = ddlstatus.SelectedValue;
                        srdto.DealerID = ddlDealerName.SelectedValue.ToString();
                        srdto.userid= Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                        srdto.createdby = "1";  // (1 means created by sales rep and 0 means dealer)

                         resultppr1 = srds.InsertSampleRequest(srdto);
                    }
                    Session["CreateTable1"] = null;
                    if (resultppr1.Tables[0].Rows.Count > 0)
                    {
                        uscMsgBox1.AddMessage("Request has been successfully sent and your Sample Request No is " + SampleRequestNo + "!!!", uscMsgBox.enmMessageType.Success);
                    }
                    else
                    {
                        uscMsgBox1.AddMessage("Some Error occured!!!", uscMsgBox.enmMessageType.Error);
                    }
                 
                    rptMyCart.DataSource = null;
                    rptMyCart.DataBind();


                }
            }
        }

        protected void lblEdit_Click(object sender, EventArgs e)
        {


        }

        protected void gvSampleSD_RowCommand(object sender, GridViewCommandEventArgs e)
        {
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

        }

         protected void txtdesc_TextChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            string Cid = hfitemid.Value;
            Session["PartNumber"] = hfitemid.Value;
            //ds = srds.getitemdescription(Cid);
            //if (ds != null && ds.Tables[0].Rows.Count >0)
            //{
            //    Session["PartNumber"] = ds.Tables[0].Rows[0]["ItemID"].ToString();
            //    txtdesc.Text= ds.Tables[0].Rows[0]["Description"].ToString();
            //}

        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> Getdescription(string prefixText, int count, string contextKey)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Product", null);
            parameter[2] = new SqlParameter("@SE_SSE", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetProductsforSalesEmployee", parameter);
            List<string> Desc = new List<string>();
            string des, Cid;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                des = row["Description"].ToString();
                Cid = row["ItemID"].ToString();
                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["Description"].ToString(), row["ItemID"].ToString());
                Desc.Add(item);
            }
            return Desc;

        }

        protected void ddlWHName_SelectedIndexChanged(object sender, EventArgs e)
        {



        }

        protected void txtRequestDate_Load(object sender, EventArgs e)
        {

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
            Response.Redirect("SampleRequestListForSalesEmployee.aspx");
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

                rptMyCart.DataSource = dt1;
                rptMyCart.DataBind();
              //  BindParts();

            }
        }

        protected void ddlDealerName_SelectedIndexChanged(object sender, EventArgs e)
        {
            autofillDesc.ContextKey = ddlDealerName.SelectedValue.ToString();
        }
    }
}