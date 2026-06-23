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
    public partial class SampleUsed_SampleReqForSE : System.Web.UI.Page
    {
        SampleRequestForSalesEmployeeDataAccess srds = new SampleRequestForSalesEmployeeDataAccess();
        SampleRequestForSalesEmployeeDTO srdto = new SampleRequestForSalesEmployeeDTO();
        DataTable dtPart = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session.Remove("CreateTable1");
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Sample Request";

                var SR = Convert.ToInt32(Request.QueryString["id"]);

                Session["SR"] = SR;

                if (SR > 0)
                {
                    SetCustomerData(SR);
                }

                autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

            }
        }

        private void SetCustomerData(int id)
        {
            srdto.Headerid = id.ToString();

            DataSet ds = srds.GetSampleUSed(srdto);

            if (ds.Tables[2].Rows.Count > 0)
            {

                lblNoofSamples.Text = ds.Tables[2].Rows[0]["BalanceQty"].ToString();
                txtSamplesize.Text = ds.Tables[2].Rows[0]["SampleQty"].ToString();
                string HeaderId = ds.Tables[2].Rows[0]["SampleReqID"].ToString();
                string DetailId = ds.Tables[2].Rows[0]["SampleRequestID"].ToString();
                string ItemId = ds.Tables[2].Rows[0]["ItemID"].ToString();


                Session["HeaderId"] = HeaderId;
                Session["DetailId"] = DetailId;
                Session["ItemId"] = ItemId;

            }


        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {


            if (txtQty.Text != null)
            {
                if (Convert.ToInt32(txtQty.Text) > Convert.ToInt32(lblNoofSamples.Text))
                {
                    uscMsgBox1.AddMessage("Invalid Quantity", uscMsgBox.enmMessageType.Attention);
                }
                else
                {
                    insertTemp();
                    Decimal totalqty = Convert.ToDecimal(lblNoofSamples.Text) - Convert.ToDecimal(txtQty.Text);
                    lblNoofSamples.Text = totalqty.ToString();
                }

                Clear();

            }

        }

        private void Clear()
        {
            txtCustomername.Text = "";
            txtQty.Text = "";
        }

        private void insertTemp()
        {
            if (txtCustomername.Text != null && txtQty.Text != null)
            {


                ViewState["NoOfSample"] = txtQty.Text + "|";
                ViewState["CustomerName"] = txtCustomername.Text + "|";
                if (Session["CustomerID"] != null)
                {
                    ViewState["CustomerID"] = Session["CustomerID"].ToString() + "|";
                }
                else
                {
                    ViewState["CustomerID"] = "" + "|";
                }

                CreateTablePart();
            }
            else
            {

            }
        }

        public void CreateTablePart()
        {



            string[] sb = ViewState["NoOfSample"].ToString().Split('|');

            string[] sc = ViewState["CustomerName"].ToString().Split('|');
            string[] sd = ViewState["CustomerID"].ToString().Split('|');
          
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


                dr["NoOfSample"] = sb[j].ToString();
                dr["CustomerName"] = sc[j].ToString();
                dr["CustomerID"] = sd[j].ToString();
              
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

            dtPart.Columns.Add("NoOfSample");
            dtPart.Columns.Add("CustomerName");
            dtPart.Columns.Add("CustomerID");
            
            dtPart.AcceptChanges();
            return dtPart;
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            DataTable dtPart = (DataTable)Session["CreateTable1"];
            int ds = 0;
            for (int i = 0; i < dtPart.Rows.Count; i++)
            {

                srdto.Headerid = Session["HeaderId"].ToString();
                srdto.SampleRequestID = Convert.ToInt32(Session["DetailId"]);
                srdto.PartNumber = Session["ItemId"].ToString();
                srdto.SampleQty = dtPart.Rows[i]["NoOfSample"].ToString();
                srdto.CustomerID = dtPart.Rows[i]["CustomerID"].ToString();
                srdto.CustomerName = dtPart.Rows[i]["CustoMerName"].ToString();
                srdto.NoOfSample = lblNoofSamples.Text; // total remaining sample
                ds = srds.PutDistributedSample(srdto);


            }
            if (ds > 0)
            {
                Session.Remove("CreateTable1");
                Response.Redirect("SampleRequestListForSalesEmployee.aspx");

            }
        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@userid", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomersForSO_SalesEmployee", parameter);

            List<string> customers = new List<string>();

            string CName;
            String Cid;
            string Html = "";

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                CName = row["CustomerName"].ToString();
                Cid = row["CustomerId"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());

                customers.Add(item);
            }

            return customers;
        }

        protected void txtCustomername_TextChanged(object sender, EventArgs e)
        {
            SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
            DataSet ds = new DataSet();
            try
            {
                string Cid = hfCustomerId.Value;
                if (Cid != "")
                {
                    Session["CustomerID"] = Cid;


                    var str = " select customername from customermaster where customerid = " + Session["CustomerID"];

                    SqlCommand cmd = new SqlCommand(str, Con);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    txtCustomername.Text = ds.Tables[0].Rows[0]["customername"].ToString();
                }
            }
            catch
            {
                throw;
            }
        }
    }
}