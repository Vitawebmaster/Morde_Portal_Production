using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DTO;
using CEMS.DataAccess;
using System.Data;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;
using System.Configuration;
using CEMS.WebView.UserControls;


namespace CEMS.WebView
{
    public partial class ContactPerson : System.Web.UI.Page
    {
        public int CustomerID;
        public int Contextkey;
        ContactPersonDataAccess contactPersonDataAccess = new ContactPersonDataAccess();
        CustomerMaster1DataAccess customerMaster1DataAccess = new CustomerMaster1DataAccess();
        ContactPersonDto contactPersonDto = new ContactPersonDto();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack == true)
            {
                Setdata();
               

            }
        }
        private void Setdata()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Contact Person";


            if (Request.QueryString["FromOtherPage"] != null && Request.QueryString["FromOtherPage"] == "true")
            {
                hfchkEdit.Value = "1";
            }
            if (Request.QueryString["id"] != null)
            {
                var customerId = Convert.ToInt32(Request.QueryString["id"]);
                Session["CustomerID"] = customerId;
                txtCustomerName.Text = Request.QueryString["id"].ToString();

                if (customerId > 0)
                {
                    SetContactData(customerId);
                }
                
            }
            //else
            //{
            //    FillData1();
            //}

            if (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"]] != null && (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"] != null && (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"] != null)))
            {

                FillData();
                PasrtsAutoFill.ContextKey = "0";

            }
            else if (Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"]] != null && (Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"].ToString()]["CustomerID"] != null && (Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"].ToString()]["CustomerName"] != null)))
            {
                //if (Request.QueryString["FromOtherPage"] != null && Request.QueryString["FromOtherPage"] == "true")
                //{
                var customerId = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"].ToString()]["CustomerID"]);
                //Session["CustomerID"] = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"].ToString()]["CustomerID"]);
                PasrtsAutoFill.ContextKey = Session["CustomerID"].ToString();
                //txtCustomerName.Text = Request.QueryString["id"].ToString();
                if (customerId > 0)
                {
                    GetCustomerContact(customerId);
                }
                // }
            }
        }


        private void SetContactData(int id)
        {
            DataSet ds = customerMaster1DataAccess.GetCustomerDetailsById(id);
            txtCustomerName.Text = ds.Tables[0].Rows[0]["CustomerID"].ToString();
            txtCustomerName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
        }


        private void GetCustomerContact(int id)
        {
            DataSet ds = contactPersonDataAccess.GetCustomerContact(id);
            if (Common.IsValidDataSet(ds))
            {
                gvContactPerson.DataSource = ds;
                gvContactPerson.DataBind();
                gvContactPerson.UseAccessibleHeader = true;
                gvContactPerson.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            else
            {
                gvContactPerson.DataSource = null;
                gvContactPerson.DataBind();
            }
        }


        private void FillData()
        {
            contactPersonDto.CustomerID = Convert.ToInt32(Session["CustomerID"]);
            DataSet ds = contactPersonDataAccess.ContactPerson(contactPersonDto);
            if (Common.IsValidDataSet(ds))
            {
                gvContactPerson.DataSource = ds;
                gvContactPerson.DataBind();
                gvContactPerson.UseAccessibleHeader = true;
                gvContactPerson.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            else
            {
                gvContactPerson.DataSource = null;
                gvContactPerson.DataBind();
            }
           
        }

        private void FillData1()
        {
           
            DataSet ds = contactPersonDataAccess.ContactPerson1();
            if (Common.IsValidDataSet(ds))
            {
                gvContactPerson.DataSource = ds;
                gvContactPerson.DataBind();
                gvContactPerson.UseAccessibleHeader = true;
                gvContactPerson.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            else
            {
                gvContactPerson.DataSource = null;
                gvContactPerson.DataBind();
            }

        }


        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> GetCustomerName(string prefixText, int count, string contextKey)
        {
            if (contextKey != "0")
            {
                DataSet dsDetails = new DataSet();
                SqlParameter[] parameter = new SqlParameter[3];

                parameter[0] = new SqlParameter("@prefixText", prefixText);
                parameter[1] = new SqlParameter("@selectDetails", null);
                parameter[2] = new SqlParameter("@customerID", contextKey);
                dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_ContactnameByID", parameter);
                List<string> customername = new List<string>();
                string cName;
                foreach (DataRow row in dsDetails.Tables[0].Rows)
                {

                    cName = row["CustomerName"].ToString();
                    customername.Add(cName);
                }

                return customername;
            }
            else
            {
                DataSet dsDetails = new DataSet();
                SqlParameter[] parameter = new SqlParameter[2];

                parameter[0] = new SqlParameter("@prefixText", prefixText);
                parameter[1] = new SqlParameter("@selectDetails", null);
                dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetCustomerName", parameter);
                List<string> customername = new List<string>();
                string cName;
                foreach (DataRow row in dsDetails.Tables[0].Rows)
                {

                    cName = row["CustomerName"].ToString();
                    customername.Add(cName);
                }

                return customername;
            }

        }



        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                contactPersonDto.ContactPerson = txtContactPerson.Text;
                contactPersonDto.Email = txtEmail.Text;
                contactPersonDto.PhoneNo = txtPhoneNo.Text;
                contactPersonDto.MobileNo = txtMobileNo.Text;
                contactPersonDto.LandLineNo = txtLandLineNo.Text;
                contactPersonDto.Designation = txtDesignation.Text;
                contactPersonDto.CustomerID = Convert.ToInt32(Session["CustomerID"]);


                bool result = contactPersonDataAccess.InsertContactPerson(contactPersonDto);
                if (result == true)
                {
                    FillData();
                    uscMsgBox1.AddMessage("Record Inserted Successfully", uscMsgBox.enmMessageType.Success);
                //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    ClearData();
                    if (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"]] != null && (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"] != null && (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"] != null)))
                    {

                        FillData();
                        PasrtsAutoFill.ContextKey = "0";
                        hfchkEdit.Value = "0";

                    }
                    else if (Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"]] != null && (Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"].ToString()]["CustomerID"] != null && (Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"].ToString()]["CustomerName"] != null)))
                    {

                        var customerId = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"].ToString()]["CustomerID"]);
                        PasrtsAutoFill.ContextKey = Session["CustomerID"].ToString();
                        if (customerId > 0)
                        {
                            GetCustomerContact(customerId);
                        }
                    }

                    
                }
                else
                {
                    uscMsgBox1.AddMessage("Oops some error occured", uscMsgBox.enmMessageType.Error);
                   // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                }
            }

            else
            {
                contactPersonDto.ContactPersonID = Convert.ToInt32(hfContactId.Value);
                contactPersonDto.customername = txtCustomerName.Text;
                contactPersonDto.ContactPerson = txtContactPerson.Text;
                contactPersonDto.Email = txtEmail.Text;
                contactPersonDto.PhoneNo = txtPhoneNo.Text;
                contactPersonDto.MobileNo = txtMobileNo.Text;
                contactPersonDto.LandLineNo = txtLandLineNo.Text;
                contactPersonDto.Designation = txtDesignation.Text;
                contactPersonDto.CustomerID = Convert.ToInt32(Session["CustomerID"]);

                bool result = contactPersonDataAccess.UpdateContactPerson(contactPersonDto);
                if (result == true)
                {
                    uscMsgBox1.AddMessage("Record updated Successfully", uscMsgBox.enmMessageType.Success);
                   // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record updated Successfully!!!')", true);
                    ClearData();
                   // hfchkEdit.Value = "0";
                    if (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"]] != null && (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"] != null && (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"] != null)))
                    {

                        FillData();
                        PasrtsAutoFill.ContextKey = "0";
                        btnSubmit.Text = "Submit";
                        hfchkEdit.Value = "0";

                    }
                    else if (Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"]] != null && (Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"].ToString()]["CustomerID"] != null && (Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"].ToString()]["CustomerName"] != null)))
                    {

                        var customerId = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"].ToString()]["CustomerID"]);
                        PasrtsAutoFill.ContextKey = Session["CustomerID"].ToString();
                        if (customerId > 0)
                        {
                            GetCustomerContact(customerId);
                        }
                    }

                }
                else
                {
                    uscMsgBox1.AddMessage("Oops some error occured", uscMsgBox.enmMessageType.Error);

                  //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);

                    ClearData();

                }
            }
        }

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {

            // string sqlquary = "Pro_CEMS_GetCustomerName";
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@CustomerName", txtCustomerName.Text);
            DataSet ds = DBConnection.ExecuteDataSetSPDB("Pro_CEMS_GetCustomerName", sp);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                Session["CustomerID"] = dt.Rows[0]["CustomerID"].ToString();
            }
        }

        protected void gvTransportType_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            hfchkEdit.Value = "1";
            if (e.CommandName == "cmdEdit")
            {
                int RowIndex = Convert.ToInt32(e.CommandArgument);
                int pageSize = gvContactPerson.PageSize;
                int pageIndex = gvContactPerson.PageIndex;
                int pageAdder = pageSize * pageIndex;


                CheckBox chkbox = new CheckBox();
                int Rows = gvContactPerson.Rows.Count;

                for (int i = 0; i < Rows; i++)
                {
                    chkbox = (CheckBox)gvContactPerson.Rows[i].FindControl("chboxGrid");
                    if (chkbox.Checked)
                    {
                        RowIndex = i;
                    }
                }

                Label lblContactPersonID = (Label)gvContactPerson.Rows[RowIndex].FindControl("lblContactPersonID");
                Label lblCustomerName = (Label)gvContactPerson.Rows[RowIndex].FindControl("lblCustomerName");
                Label lblContactPerson = (Label)gvContactPerson.Rows[RowIndex].FindControl("lblContactPerson");
                Label lblEmail = (Label)gvContactPerson.Rows[RowIndex].FindControl("lblEmail");
                Label lblPhoneNo = (Label)gvContactPerson.Rows[RowIndex].FindControl("lblPhoneNo");
                Label lblMobileNo = (Label)gvContactPerson.Rows[RowIndex].FindControl("lblMobileNo");
                Label lblLandLineNo = (Label)gvContactPerson.Rows[RowIndex].FindControl("lblLandLineNo");
                Label lblDesignation = (Label)gvContactPerson.Rows[RowIndex].FindControl("lblDesignation");
                Label lblCustomerID = (Label)gvContactPerson.Rows[RowIndex].FindControl("lblCustomerID");
                Session["CustomerID"] = Convert.ToInt32(lblCustomerID.Text);
                hfContactId.Value = lblContactPersonID.Text;
                txtCustomerName.Text = lblCustomerName.Text;
                //txtCustomerName.Text = lblCustomerID.Text;
                txtContactPerson.Text = lblContactPerson.Text;
                txtEmail.Text = lblEmail.Text;
                txtPhoneNo.Text = lblPhoneNo.Text;
                txtMobileNo.Text = lblMobileNo.Text;
                txtLandLineNo.Text = lblLandLineNo.Text;
                txtDesignation.Text = lblDesignation.Text;
                btnSubmit.Text = "Update";
                //FillData();
            }
        }
        public void ClearData()
        {
            txtCustomerName.Text = "";
            txtContactPerson.Text = "";
            txtEmail.Text = "";
            txtPhoneNo.Text = "";
            txtMobileNo.Text = "";
            txtLandLineNo.Text = "";
            txtDesignation.Text = "";

        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
          
            CheckBox chkbox = new CheckBox();
            int Rows = gvContactPerson.Rows.Count;
            string ContactPersonIDS = "";
            Label LeaeTypeID = new Label();
            int RowIndex = 0;
            for (int i = 0; i < Rows; i++)
            {
                chkbox = (CheckBox)gvContactPerson.Rows[i].FindControl("chboxGrid");
                if (chkbox.Checked == true)
                {
                    RowIndex = i;
                    LeaeTypeID = (Label)gvContactPerson.Rows[i].FindControl("lblContactPersonID");
                    ContactPersonIDS = "" + LeaeTypeID.Text + " ";
                    if (ContactPersonIDS != "")
                    {
                        contactPersonDto.ContactPersonID = Convert.ToInt32(ContactPersonIDS);
                        bool result = contactPersonDataAccess.Delete(contactPersonDto);
                        LeaeTypeID.Text = "";
                        ContactPersonIDS = "";
                    }
                }

            }
            uscMsgBox1.AddMessage("Data has been deleted successfully", uscMsgBox.enmMessageType.Error);
        //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Message: Data has been deleted successfully!!!!')", true);

            FillData();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            //Response.Redirect("CustomerList.aspx");


            if (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"]] != null && (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"] != null && (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"] != null)))
            {
                Response.Redirect("CustomerList.aspx");
            }
            else if (Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"]] != null && (Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"].ToString()]["CustomerID"] != null && (Request.Cookies[ConfigurationManager.AppSettings["CustomerLoginCookieName"].ToString()]["CustomerName"] != null)))
            {
                Response.Redirect("CustomerMaster1.aspx?id=" + Request.QueryString["id"]);
            }
        }
    }
}