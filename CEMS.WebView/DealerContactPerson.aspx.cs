using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DTO;
using CEMS.DataAccess;
using System.Data;
using System.Configuration;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;

namespace CEMS.WebView
{
    public partial class DealerContactPerson : System.Web.UI.Page
    {
      //  public static int DealersID;
        DealerContactPersonDataAccess dealerContactPersonDataAccess = new DealerContactPersonDataAccess();
        DealerContactPersonDTO dealerContactPersonDTO = new DealerContactPersonDTO();
        DealerMaster2DataAccess dealerMaster2DataAcess = new DealerMaster2DataAccess();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Dealers Contact";
                //Session["DealerID"] = DealersID;
                fillgrid();
                if (Request.QueryString["FromOtherPage"] != null && Request.QueryString["FromOtherPage"] == "true")
                {
                    hfchkEdit.Value = "1";
                }
                if (Request.QueryString["id"] != null)
                {
                    var DealersID = Convert.ToInt32(Request.QueryString["id"]);
                    //object DealerID = null;
                    Session["DealerID"] = DealersID;
                    txtDealerName.Text = Request.QueryString["id"].ToString();
                    if (DealersID > 0)
                    {
                        SetData(DealersID);
                    }

                }
            }
        }
        private void SetData(int id)
        {
            DataSet ds = dealerContactPersonDataAccess.GetDealerDetailsById(id);
            txtDealerName.Text = ds.Tables[0].Rows[0]["DealerID"].ToString();
            txtDealerName.Text = ds.Tables[0].Rows[0]["DealerName"].ToString();


        }
        public void fillgrid()
        {

            DataSet ds = dealerContactPersonDataAccess.DealerContactPerson();
            if (Common.IsValidDataSet(ds))
            {
                gvDealerCP.DataSource = ds;
                gvDealerCP.DataBind();
                gvDealerCP.UseAccessibleHeader = true;
                gvDealerCP.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                gvDealerCP.DataSource = null;
                gvDealerCP.DataBind();
            }
        }
        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetDealerName(string prefixText, int count)
        {

            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetDealerName", parameter);
            List<string> dealername = new List<string>();
            string dName;
            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {

                dName = row["DealerName"].ToString();
                dealername.Add(dName);
            }

            return dealername;
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                
                dealerContactPersonDTO.DealerName = txtDealerName.Text;
                dealerContactPersonDTO.PhoneNo = txtPhoneNo.Text;
                dealerContactPersonDTO.MobileNo = txtMobileNo.Text;
                dealerContactPersonDTO.Designation = txtDesignation.Text;
                dealerContactPersonDTO.ContactPerson = txtContactPerson.Text;
                dealerContactPersonDTO.LandLineNo = txtLandLineNo.Text;
                dealerContactPersonDTO.DealerID = Convert.ToInt32(Session["DealerID"]);

                bool result = dealerContactPersonDataAccess.InsertContactPerson(dealerContactPersonDTO);
                if (result == true)
                {

                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    fillgrid();
                }
                else
                {

                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    fillgrid();
                }
            }
            else
            {

                dealerContactPersonDTO.ContactPersonID = Convert.ToInt32(hfContactId.Value);
                dealerContactPersonDTO.DealerName = txtDealerName.Text;
                dealerContactPersonDTO.ContactPerson = txtContactPerson.Text;
                dealerContactPersonDTO.PhoneNo = txtPhoneNo.Text;
                dealerContactPersonDTO.MobileNo = txtMobileNo.Text;
                dealerContactPersonDTO.LandLineNo = txtLandLineNo.Text;
                dealerContactPersonDTO.Designation = txtDesignation.Text;
                dealerContactPersonDTO.DealerID =Convert.ToInt32( Session["DealerID"].ToString());

                bool result = dealerContactPersonDataAccess.UpdateContactPerson(dealerContactPersonDTO);
                if (result == true)
                {

                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    fillgrid();

                }
                else
                {

                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    fillgrid();
                }
            }
        }

        public void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("DealerList.aspx");
        }
        protected void txtDealerName_TextChanged(object sender, EventArgs e)
        {

            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@DealerName", txtDealerName.Text);
            DataSet ds = DBConnection.ExecuteDataSetSPDB("Pro_CEMS_GetDealerName", sp);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                Session["DealerID"] = dt.Rows[0]["DealerID"].ToString();
                //DealersID = Convert.ToInt32(Session["DealerID"].ToString());
            }
        }

        protected void gvDealerCP_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);
                int pageSize = gvDealerCP.PageSize;
                int pageIndex = gvDealerCP.PageIndex;
                int pageAdder = pageSize * pageIndex;


                CheckBox chkbox = new CheckBox();
                int Rows = gvDealerCP.Rows.Count;

                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvDealerCP.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblContactPersonID = (Label)gvDealerCP.Rows[RowIndex].FindControl("lblContactPersonID");
                Label lblDealerName = (Label)gvDealerCP.Rows[RowIndex].FindControl("lblDealerName");
                Label lblContactPerson = (Label)gvDealerCP.Rows[RowIndex].FindControl("lblContactPerson");
                Label lblPhoneNo = (Label)gvDealerCP.Rows[RowIndex].FindControl("lblPhoneNo");
                Label lblMobileNo = (Label)gvDealerCP.Rows[RowIndex].FindControl("lblMobileNo");
                Label lblLandLineNo = (Label)gvDealerCP.Rows[RowIndex].FindControl("lblLandLineNo");
                Label lblDesignation = (Label)gvDealerCP.Rows[RowIndex].FindControl("lblDesignation");
                Label lblDealerID = (Label)gvDealerCP.Rows[RowIndex].FindControl("lblDealerID");
                Session["DealerID"] = Convert.ToInt32(lblDealerID.Text);

                hfContactId.Value = lblContactPersonID.Text;
                txtDealerName.Text = lblDealerName.Text;
                txtContactPerson.Text = lblContactPerson.Text;
                txtPhoneNo.Text = lblPhoneNo.Text;
                txtMobileNo.Text = lblMobileNo.Text;
                txtLandLineNo.Text = lblLandLineNo.Text;
                txtDesignation.Text = lblDesignation.Text;

                btnSubmit.Text = "Update";
            }


        }


    }
}












