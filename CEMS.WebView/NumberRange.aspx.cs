using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using CEMS.WebView.UserControls;

namespace CEMS.WebView
{
    public partial class NumberRange : System.Web.UI.Page
    {
        NumberRangeDTO numberreangedto = new NumberRangeDTO();
        INumberRangePresenter numberreangepresenter = (new Resolver()).ResolverNumberRangePresenter();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Number Ranges";
                //string DistributorID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                //Session["DistributorID"] = DistributorID.ToString();
                //txtDistributorNo.Text = Session["DistributorID"].ToString();
                FillGrid();
                FillObjectTypeDD();
            }
        }

        private void FillObjectTypeDD()
        {
            DataSet ds = numberreangepresenter.FillDropDownObjectType();
            if (Common.IsValidDataSet(ds))
            {
                ddlDocument.DataSource = ds;
                ddlDocument.DataTextField = "ObjectType";
                ddlDocument.DataValueField = "ObjectID";
                ddlDocument.DataBind();
            }
            else
            {
                ddlDocument.DataSource = null;
                ddlDocument.DataBind();
            }
            //ddlDocument.Items.Insert(0, "Select");
        }

        private void FillGrid()
        {

            //string ProdNo = txtSearchProd.Text;
            DataSet ds1 = new DataSet();
            try
            {
                //purchaseorderDTO.ProdNo = ProdNo;
                ds1 = numberreangepresenter.GetNumberRangeDetails();//ProdNo
                gvnorange.DataSource = ds1;
                gvnorange.DataBind();
                //gvBasicPrice.UseAccessibleHeader = true;
                //gvBasicPrice.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetName(string prefixText, int count)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@Operation", "GetDistributorName");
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


        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //DealerMaster2Manager obj = new DealerMaster2Manager();
            if (btnSubmit.Text == "Submit")
            {
                numberreangedto.ObjectNo = Convert.ToInt32(Session["ObjectNo"]);
                numberreangedto.DistributorName = txtDistributorName.Text;
                numberreangedto.DistributorID = Session["DistributorID"].ToString();
                numberreangedto.DistributorNo = txtDistributorNo.Text;
                numberreangedto.ObjectID = ddlDocument.SelectedValue.ToString();
                numberreangedto.StartNo = txtStartNo.Text;
                numberreangedto.EndNumber = txtEndNumber.Text;
                numberreangedto.Prefix = txtPrefix.Text;
                numberreangedto.Suffix = txtSuffix.Text;

                numberreangedto.CurrentNumber = txtCurrentNumber.Text;
                numberreangedto.Key = txtKey.Text;

                bool result = numberreangepresenter.InsertNumberRange(numberreangedto);

                if (result == true)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!'", uscMsgBox.enmMessageType.Success);
                    FillGrid();

                    ClearData();


                }
                else
                {
                    uscMsgBox1.AddMessage("Oops some error occured!!!'", uscMsgBox.enmMessageType.Error);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    FillGrid();
                    ClearData();
                }
            }
        }
        private void ClearData()
        {
            txtDistributorName.Text = ""; ;
            txtDistributorNo.Text = "";
            ddlDocument.SelectedIndex = 0;
            txtStartNo.Text = "";
            txtEndNumber.Text = "";
            txtPrefix.Text = "";
            txtSuffix.Text = "";
            txtCurrentNumber.Text = "";
            txtKey.Text = "";

        }

        protected void txtDistributorName_TextChanged(object sender, EventArgs e)
        {
            txtDistributorNo.Text = "";
            DataSet dsDetails = AutoComplete.FetchAutoComplete(null, txtDistributorName.Text.Replace("'", "''"), "Proc_CEMSRevamp_GetDistributorDetails");
            DataTable dt = dsDetails.Tables[0];
            if (dt.Rows.Count > 0)
            {
                string DistributorID = dt.Rows[0]["DealerID"].ToString();
                Session["DistributorID"] = DistributorID.ToString();
                txtDistributorNo.Text = dt.Rows[0]["Dealer_SAP_ID"].ToString();
                //txtBaseUOM.Text = dt.Rows[0]["UOMName"].ToString();


            }
        }

        protected void ddldocument_textchanged(object sender, EventArgs e)
        {
            //  dataset dsdetails = autocomplete.fetchautocomplete(null, txtdistributorname.text.replace("'", "''"), "proc_mfpl_getobjecttypedetails");
            string sp_name = "proc_mfpl_getobjectno";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@selectdetails", ddlDocument.SelectedValue);
            DataSet dsdetails = DBConnection.ExecuteDataSetSPDB(sp_name, param);
            DataTable dt = dsdetails.Tables[0];
            if (dt.Rows.Count > 0)
            {

                Session["objectno"] = dt.Rows[0]["objectno"].ToString();
                //txtbaseuom.text = dt.rows[0]["uomname"].tostring();


            }

        }
    }
}