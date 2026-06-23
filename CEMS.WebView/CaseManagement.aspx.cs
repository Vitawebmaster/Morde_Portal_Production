using CEMS.Utility.DataAccessUtility;
using CEMS.DataAccess;
using CEMS.DTO;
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
using System.IO;
using System.Web.Services;

namespace CEMS.WebView
{
    public partial class CaseManagement : System.Web.UI.Page
    {

        DataSet ds = new DataSet();
        CaseManagementDataAccess caseManagementDataAccess = new CaseManagementDataAccess();
        CaseManagementDTO caseManagementDTO = new CaseManagementDTO();

        protected void Page_Load(object sender, EventArgs e)

        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            //string UName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
            //Session["UName"] = UName.ToString();
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            Session["UID"] = UID.ToString();
            int DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString());
            if (!IsPostBack)
            {


                GetFunctionalTeam(Session["UID"].ToString());
                FillDealerDD();
                FillCaseTypeDD();
                FillAssignedToDD(Session["FunctionalTeamID"].ToString());
                txtCreatedBy.Text = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                
              
                // FillGrid();
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Case Management";
                SetData();
                ddlStatus.Visible = false;
                lblstatus.Visible = false;
                ddlAssignTo.Visible = false;
                lblassignto.Visible = false;
                txtActionTaken.Visible = false;
                lblactiontaken.Visible = false;
                txtComment.Visible = false;
                lblcomment.Visible = false;
                txtHistory.Visible = false;
                lblhistory.Visible = false;
             

                if (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"] != "1")
                {
                    var id = 1;
                    FillddlCRName(id);
                    ddlCRName.Enabled = false;
                    ddlDistributorName.SelectedValue = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];

                    ddlDistributorName.Enabled = false;
                    DataSet ds = new DataSet();
                    SqlParameter[] param = new SqlParameter[1];
                    param[0] = new SqlParameter("@DealerName", ddlDistributorName.SelectedValue);
                    ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetDealerAddress", param);
                    lblDistributorAdress.Text = ds.Tables[0].Rows[0]["Street2"].ToString();


                    autoCustomerName.ContextKey = ddlDistributorName.SelectedValue.ToString();

                    if (Convert.ToInt32(ddlDistributorName.SelectedValue) != 0)
                    {


                        DataSet ds1 = new DataSet();
                        SqlParameter[] param1 = new SqlParameter[1];
                        param1[0] = new SqlParameter("@DealerName", ddlDistributorName.SelectedValue.ToString());


                        ds1 = DBConnection.ExecuteDataSetSPDB("proc_CEMS_DML_CaseManagement_Web", param1);

                        txtContactNo.Text = ds1.Tables[0].Rows[0]["PhoneNo"].ToString();
                        txtEmail.Text = ds1.Tables[0].Rows[0]["Email"].ToString();
                        ddlCRName.SelectedValue = ds1.Tables[0].Rows[0]["Userid"].ToString();
                        txtCustomerName.Enabled = true;
                        UpdatePanel1.Update();
                        UpdatePanel3.Update();
                    }
                }

                else
                {
                    FillddlCRName(Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]));
                }


                if (Request.QueryString["id"] != null)
                {
                    var caseid = Convert.ToInt32(Request.QueryString["id"]);
                    if (caseid > 0)
                    {

                        FillCaseStatusDD();
                        txtcaseid.Text = Request.QueryString["id"].ToString();
                        SetCaseData(caseid);
                        if(ddlAssignTo.SelectedValue == "46")
                        {
                            ddlStatus.Enabled = false;
                            ddlAssignTo.Enabled = false;
                        }
                        ddlStatus.Visible = true;
                        lblstatus.Visible = true;
                        ddlAssignTo.Visible = true;
                        lblassignto.Visible = true;
                        txtActionTaken.Visible = false;
                        lblactiontaken.Visible = false;
                        txtHistory.Visible = true;
                        lblhistory.Visible = true;
                        txtComment.Visible = true;
                        lblcomment.Visible = true;
                        hfQueryStringId.Value = Request.QueryString["id"];
                        FileUpload1.Visible = false;
                        btnSubmit.Text = "Update";

                    }
                    else
                    {
                        ddlStatus.Visible = false;
                        lblstatus.Visible = false;
                        ddlAssignTo.Visible = false;
                        lblassignto.Visible = false;
                        txtActionTaken.Visible = false;
                        lblactiontaken.Visible = false;
                        txtComment.Visible = false;
                        lblcomment.Visible = false;
                        txtHistory.Visible = false;
                        lblhistory.Visible = false;
                    }
                }
                if (Request.QueryString["Caseid"] != null)
                {
                    var caseid = Convert.ToInt32(Request.QueryString["Caseid"]);
                    if (caseid > 0)
                    {
                        FillCaseStatusDD();
                        txtcaseid.Text = Request.QueryString["Caseid"].ToString();
                        SetCaseData(caseid);
                        ddlStatus.Visible = true;
                        lblstatus.Visible = true;
                        ddlAssignTo.Visible = true;
                        lblassignto.Visible = true;
                        txtActionTaken.Visible = false;
                        lblactiontaken.Visible = false;
                        txtHistory.Visible = true;
                        lblhistory.Visible = true;
                        txtComment.Visible = true;
                        lblcomment.Visible = true;
                        hfQueryStringId.Value = Request.QueryString["Caseid"];
                        FileUpload1.Visible = false;
                        btnSubmit.Text = "Assign";
                    }
                    else
                    {
                        ddlStatus.Visible = false;
                        lblstatus.Visible = false;
                        ddlAssignTo.Visible = false;
                        lblassignto.Visible = false;
                        txtActionTaken.Visible = false;
                        lblactiontaken.Visible = false;
                        txtComment.Visible = false;
                        lblcomment.Visible = false;
                        txtHistory.Visible = false;
                        lblhistory.Visible = false;
                    }
                }
                //FillAssignedToDD();
                //FillCaseStatusDD();
                //FillDealerDD();
                //FillCaseTypeDD();
                //txtCreatedBy.Text= Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];

                //// FillGrid();
                //Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                //lblPagetitle.Text = "Case Management";
                //SetData();

                // ddlStatus.Visible = true;
                // autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            }

        }



        private void GetFunctionalTeam(string UserID)
        {
            DataSet ds = caseManagementDataAccess.GetFunctionalTeam(UserID);
            string FunctionalTeamID = ds.Tables[0].Rows[0]["FunctionalTeamID"].ToString();
            Session["FunctionalTeamID"] = FunctionalTeamID.ToString();
        }

        private void FillddlCRName(int DealerID)
        {
            ConcernManagementDTO concernManagementDTO = new ConcernManagementDTO();
            ConcernManagementDataAccess concernManagementDataAccess = new ConcernManagementDataAccess();

            DataSet ds = concernManagementDataAccess.FillddlCRName(DealerID);
            if (Common.IsValidDataSet(ds))
            {
                ddlCRName.DataSource = ds;
                ddlCRName.DataTextField = "Name";
                ddlCRName.DataValueField = "UserID";
                ddlCRName.DataBind();
            }
            else
            {
                ddlCRName.DataSource = null;
                ddlCRName.DataBind();
            }
            ddlCRName.Items.Insert(0, "Select");
        }

        private void FillContactPersonTo(string Customerid)
        {
            ConcernManagementDTO concernManagementDTO = new ConcernManagementDTO();
            ConcernManagementDataAccess concernManagementDataAccess = new ConcernManagementDataAccess();


            DataSet ds = concernManagementDataAccess.FillContact(Customerid);
            if (Common.IsValidDataSet(ds))
            {
                ddlContactName.DataSource = ds;
                ddlContactName.DataTextField = "ContactPerson";
                ddlContactName.DataValueField = "ContactPersonID";
                ddlContactName.DataBind();
            }
            else
            {
                ddlContactName.DataSource = null;
                ddlContactName.DataBind();
            }
        }
        private void SetCaseData(int id)
        {

            if (id != 0)
            {
                FillCaseStatusDD();
                EnabledFalseControl();
                //btnSubmit.Text = "Update";
                //txtcaseid.Text = Request.QueryString["id"].ToString();
                caseManagementDTO.CaseId = id;
                caseManagementDTO.userid = Session["UID"].ToString();
                DataSet ds = caseManagementDataAccess.GetCaseDetailsById(caseManagementDTO);
                if (Common.IsValidDataSet(ds))
                {
                    txtCustomerName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
                    hfcustomerID.Value = ds.Tables[0].Rows[0]["CustomerID"].ToString();
                    try
                    {
                        ddlDistributorName.SelectedValue = ds.Tables[0].Rows[0]["DealerID"].ToString();
                        ddlCaseType.SelectedValue = ds.Tables[0].Rows[0]["CaseTypeID"].ToString();
                        txtDetails.Text = ds.Tables[0].Rows[0]["CaseDetails"].ToString();
                        ddlAssignTo.SelectedValue = ds.Tables[0].Rows[0]["AssignedTo"].ToString();
                        lblUploadImage.Text = ds.Tables[0].Rows[0]["Attchment"].ToString();
                        lblDistributorAdress.Text = ds.Tables[0].Rows[0]["Street2"].ToString();
                        lblCustomerAddress.Text = ds.Tables[0].Rows[0]["Address1"].ToString();

                        FillContactPersonTo(hfcustomerID.Value);
                        UpdatePanel3.Update();


                        ddlContactName.SelectedValue = ds.Tables[0].Rows[0]["contactid"].ToString();
                        ddlCRName.SelectedValue = ds.Tables[0].Rows[0]["CRname"].ToString();
                    }
                    catch
                    {

                    }

                }
                DataSet ds1 = caseManagementDataAccess.GetCaseHistoryById(id);
                string[] array = new string[ds1.Tables[0].Rows.Count];
                string abc = null;
                //List<string> strDetailIDList = new List<string>();
                for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
                {
                    array[i] = ds1.Tables[0].Rows[i]["History"].ToString();
                    abc = abc + array[i] + "\n";
                }
                txtHistory.Text = abc;
                ddlStatus.SelectedItem.Text = ds.Tables[0].Rows[0]["CaseStatus"].ToString();
                if (ddlStatus.SelectedItem.Text == "Closed")
                {
                    ds = caseManagementDataAccess.GetCaseDetailsById(caseManagementDTO);
                    txtActionTaken.Text = ds.Tables[0].Rows[0]["ActionTaken"].ToString();
                    lblactiontaken.Visible = true;
                    txtActionTaken.Visible = true;
                    btnSubmit.Visible = false;
                }
                else
                {
                    btnSubmit.Visible = true;
                    lblactiontaken.Visible = false;
                    txtActionTaken.Visible = false;
                }
            }
        }

        private void EnabledFalseControl()
        {
            ddlDistributorName.Enabled = false;
            txtCustomerName.Enabled = false;
            ddlCaseType.Enabled = false;
            txtDetails.Enabled = false;
            lblUploadImage.Enabled = false;
            ddlCRName.Enabled = false;
            ddlContactName.Enabled = false;
        }

        private void FillAssignedToDD(string Fnid)
        {
            DataSet ds = caseManagementDataAccess.FillDropDownAssignedTo(Fnid);
            if (Common.IsValidDataSet(ds))
            {
                ddlAssignTo.SelectedValue = "0";
                ddlAssignTo.DataSource = ds;
                ddlAssignTo.DataTextField = "Name";
                ddlAssignTo.DataValueField = "UserID";
                ddlAssignTo.DataBind();
            }
            else
            {
                ddlAssignTo.DataSource = null;
                ddlAssignTo.DataBind();
            }
        }

        private void FillCaseStatusDD()
        {
            DataSet ds = caseManagementDataAccess.FillDropDownCaseStatus();
            if (Common.IsValidDataSet(ds))
            {
                //ddlCaseType.Items.Clear();
                //ddlCaseType.SelectedValue = "1";
                ddlStatus.DataSource = ds;
                ddlStatus.DataTextField = "CaseStatus";
                ddlStatus.DataValueField = "CaseStatusID";
                ddlStatus.DataBind();
            }
            else
            {
                ddlStatus.DataSource = null;
                ddlStatus.DataBind();
            }
        }

        private void SetData()
        {
         //   autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];

            Session.Remove("CustomerID");
            hfcustomerID.Value = "";

        }

        protected void txtDate_Load(object sender, EventArgs e)
        {
            txtDate.Text = DateTime.Now.ToString("dd MMM yyyy");
        }

        private void FillCaseTypeDD()
        {
            DataSet ds = caseManagementDataAccess.FillDropDownCaseType();
            // Session["CaseTempID"] = ds.Tables[0].Rows[1]["ID"];
            if (Common.IsValidDataSet(ds))
            {
                ddlCaseType.Items.Clear();
                ddlCaseType.SelectedValue = "0";
                ddlCaseType.DataSource = ds;
                ddlCaseType.DataTextField = "CaseType1";
                ddlCaseType.DataValueField = "CaseTypeID";
                ddlCaseType.DataBind();
            }
            else
            {
                ddlCaseType.DataSource = null;
                ddlCaseType.DataBind();
            }
        }


        private void FillDealerDD()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
            if (Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Dealerid"] == "1")
            {
                
                if (DID == "1")
                {
                    caseManagementDTO.userid = "";
                }
                else
                {
                    caseManagementDTO.userid = UID;
                }

            }
            else
            {
                caseManagementDTO.userid = "";
            }


            try
            {
                DataSet ds = caseManagementDataAccess.FillDealerDropDown(caseManagementDTO);
                Session["DealerTempID"] = ds.Tables[0].Rows[1]["DealerID"];
                if (Common.IsValidDataSet(ds))
                {
                    ddlDistributorName.DataSource = ds;
                    ddlDistributorName.DataTextField = "DealerName";
                    ddlDistributorName.DataValueField = "DealerID";
                    ddlDistributorName.DataBind();
                }
                else
                {
                    ddlDistributorName.DataSource = null;
                    ddlDistributorName.DataBind();
                }
            }
            catch (Exception)
            {
            }
        }

        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        //{

        //    DataSet dsDetails = new DataSet();
        //    SqlParameter[] parameter = new SqlParameter[3];
        //    parameter[0] = new SqlParameter("@prefixText", prefixText);
        //    parameter[1] = new SqlParameter("@selectDetails", null);
        //    parameter[2] = new SqlParameter("@userid ", contextKey);

        //    dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetCustomers_CaseManagement", parameter);

        //    List<string> parts = new List<string>();
        //    string cName, Cid;

        //    foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {
        //        cName = row["CustomerName"].ToString();
        //        Cid = row["CustomerId"].ToString();

        //        string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());

        //        parts.Add(item);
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
            parameter[2] = new SqlParameter("@DealerID ", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetCustomers_Customer360", parameter);

            List<string> parts = new List<string>();
            string cName, Cid;

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                cName = row["CustomerName"].ToString();
                Cid = row["CustomerId"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());

                parts.Add(item);
            }
            return parts;
        }

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {

            try
            {
                string Cid = hfcustomerID.Value;
                if (Cid != "")
                {
                    Session["CustomerID"] = Cid;
                }
                DataSet ds = new DataSet();
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CustomerName", txtCustomerName.Text);

                //param[1] = new SqlParameter("@Operation", "Address");
                ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetCustomerAddress", param);

                lblCustomerAddress.Text = ds.Tables[0].Rows[0]["Address1"].ToString();
                Session["Customerid"] = ds.Tables[0].Rows[0]["CustomerID"].ToString();

                FillContactPersonTo(Session["CustomerID"].ToString());
                UpdatePanel3.Update();
            }
            catch
            {
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {

                if (FileUpload1.HasFile)
                {
                    try
                    {
                        hdnfield1.Value = FileUpload1.FileName;
                        string filename = Path.GetFileName(hdnfield1.Value);
                        FileUpload1.SaveAs(Server.MapPath("~/CaseImage/") + filename);
                        StatusLabel.Text = "Upload status: File uploaded!";                       
                        //Response.Write("file Upload Sucessfully");
                        //Response.Write("<script>alert('Image Uploaded successfully')</script>");
                        // uscMsgBox1.AddMessage1("File Uploaded Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");

                    }
                    catch (Exception ex)
                    {
                        StatusLabel.Text = "Upload status: The file could not be uploaded. The following error occured: " + ex.Message;

                    }
                }
                hfchkEdit.Value = "0";
                //RegionManager objRegionManager = new RegionManager();
                if (btnSubmit.Text == "Submit")
                {
                    string UserIDForcreatedBy = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                    caseManagementDTO.CreatedBy = UserIDForcreatedBy;
                    if (Session["CustomerID"] != null)
                    {
                        caseManagementDTO.customerid = Session["CustomerID"].ToString();
                    }

                    // string dealertempID= Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];
                    caseManagementDTO.DistributorName = ddlDistributorName.SelectedValue.ToString();
                    caseManagementDTO.CaseType = ddlCaseType.SelectedValue.ToString();
                    //caseManagementDTO.CaseType = Session["CaseTempID"].ToString();
                    caseManagementDTO.Details = txtDetails.Text;
                    caseManagementDTO.Attachement = hdnfield1.Value;


                    //caseManagementDTO.AssignedTo = ddlAssignTo.SelectedValue.ToString();

                    //ds = caseManagementDataAccess.GetSe_SSE(caseManagementDTO);
                    //var assignto = ds;
                    //caseManagementDTO.AssignedTo = ds.Tables[0].Rows[0]["SE_OR_SSE"].ToString();
                    caseManagementDTO.AssignedTo = "46";


                    if (ddlContactName.SelectedValue != "0")
                    {
                        caseManagementDTO.Contactid = ddlContactName.SelectedValue.ToString();
                    }
                    else
                    {
                        caseManagementDTO.Contactid = "0";
                    }

                    if (ddlCRName.SelectedValue != "0")
                    {
                        caseManagementDTO.CRName = ddlCRName.SelectedValue.ToString();
                    }
                    else
                    {
                        caseManagementDTO.CRName = "0";
                    }


                    bool result = caseManagementDataAccess.InsertCaseManagementDetails(caseManagementDTO);
                    DataSet dsCaseID = caseManagementDataAccess.GetCaseManagementId();
                    string CaseManagementID = dsCaseID.Tables[0].Rows[0]["ID"].ToString();
                    if (result == true)
                    {
                        uscMsgBox1.AddMessage1("Record Inserted Successfully and your CaseID is " + CaseManagementID.ToString() + "", uscMsgBox.enmMessageType.Success, true, "");
                    }
                    else
                    {
                        uscMsgBox1.AddMessage1("Oopps some issue occured!!!", uscMsgBox.enmMessageType.Success, true, "");
                    }
                }
            }
            else if (btnSubmit.Text == "Update")
            {
                if (Request.QueryString["id"] != null)
                {
                    caseManagementDTO.CaseId = Convert.ToInt32(txtcaseid.Text);
                    caseManagementDTO.Status = ddlStatus.SelectedValue.ToString();
                    caseManagementDTO.Comment = txtComment.Text;
                    caseManagementDTO.AssignedTo = ddlAssignTo.SelectedValue.ToString();

                    bool resultUpdateCaseManagement = caseManagementDataAccess.UpdateCaseManagement(caseManagementDTO);

                    if (ddlStatus.SelectedItem.Text == "Closed")
                    {
                        caseManagementDTO.ActionTaken = txtActionTaken.Text;
                        bool resultUpdateCaseManagementActionTaken = caseManagementDataAccess.UpdateCaseManagementActionTaken(caseManagementDTO);
                    }


                    //if (Convert.ToInt32(ddlAssignTo.SelectedValue) == 0)
                    //{
                    //    caseManagementDTO.AssignedTo = Session["UID"].ToString();
                    //}
                    //else
                    //{
                    //    caseManagementDTO.AssignedTo = ddlAssignTo.SelectedValue.ToString();
                    //}
                    //caseManagementDTO.UserName = ddlAssignTo.SelectedItem.Text;
                    //caseManagementDTO.ActionTaken = txtActionTaken.Text;
                    //caseManagementDTO.History = txtComment.Text;
                    //caseManagementDTO.Comment = txtComment.Text;
                    //caseManagementDTO.Attachement=hdnfield1.Value;

                    //bool result = obj.UpdateUOM(hfUOMId.Value, txtUOMName.Text, txtUOMDescription.Text);
                    bool result1 = caseManagementDataAccess.InsertCaseHistory(caseManagementDTO);
                    caseManagementDTO.UpdatedBy = Convert.ToInt32(Session["UID"].ToString());
                    bool result = caseManagementDataAccess.InsertUpdateCase(caseManagementDTO);
                    if (result == true)
                    {
                        uscMsgBox1.AddMessage1("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");
                        ClearData();
                        //Response.Redirect("CaseManagementList.aspx");
                    }
                    else
                    {
                        uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    }
                }
            }
            else if (btnSubmit.Text == "Assign")
            {
                if (Request.QueryString["Caseid"] != null)
                {
                    caseManagementDTO.CaseId = Convert.ToInt32(txtcaseid.Text);
                    caseManagementDTO.Status = ddlStatus.SelectedValue.ToString();
                    caseManagementDTO.Comment = txtComment.Text;
                    caseManagementDTO.AssignedTo = ddlAssignTo.SelectedValue.ToString();

                    bool resultUpdateCaseManagement = caseManagementDataAccess.UpdateCaseManagement(caseManagementDTO);

                    if (ddlStatus.SelectedItem.Text == "Closed")
                    {
                        caseManagementDTO.ActionTaken = txtActionTaken.Text;
                        bool resultUpdateCaseManagementActionTaken = caseManagementDataAccess.UpdateCaseManagementActionTaken(caseManagementDTO);
                    }                   
                    bool result1 = caseManagementDataAccess.InsertCaseHistory(caseManagementDTO);
                    caseManagementDTO.UpdatedBy = Convert.ToInt32(Session["UID"].ToString());
                    bool result = caseManagementDataAccess.InsertUpdateCase(caseManagementDTO);
                    if (result == true)
                    {
                        uscMsgBox1.AddMessage1("Record updated Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");
                        ClearData();
                        //Response.Redirect("CaseManagementList.aspx");
                    }
                    else
                    {
                        uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                    }
                }
            }
        }

        private void ClearData()
        {
            ddlDistributorName.SelectedIndex = -1;
            txtCustomerName.Text = "";
            ddlCaseType.SelectedIndex = -1;
            txtDetails.Text = "";
            lblUploadImage.Text = "";
            ddlStatus.SelectedIndex = -1;
            ddlAssignTo.SelectedIndex = -1;
            txtActionTaken.Text = "";
            txtComment.Text = "";
            txtHistory.Text = "";
            lblCustomerAddress.Text = "";
            lblDistributorAdress.Text = "";
            //Session["UserID"] = null;
            //Uid = 0;
        }

        public void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("CaseManagementList.aspx");
            }
            else
            {

            }
        }

        protected void btnCaseManagementUpload_Click(object sender, EventArgs e)
        {

        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlStatus.SelectedItem.Text != "Closed")
            {
                txtActionTaken.Visible = false;
                lblactiontaken.Visible = false;
                upAt.Update();
            }
            else
            {
                txtActionTaken.Visible = true;
                lblactiontaken.Visible = true;
                upAt.Update();
            }
        }



        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearData();
            Response.Redirect("CaseManagementList.aspx");
        }

        protected void ddlContactName_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataSet ds1 = new DataSet();
            SqlParameter[] param1 = new SqlParameter[1];
            param1[0] = new SqlParameter("@Contactid", ddlContactName.SelectedValue);


            ds1 = DBConnection.ExecuteDataSetSPDB("proc_CEMS_DML_CaseManagement_Web", param1);

            if (ds1 != null && ds1.Tables[0].Rows.Count > 0)
            {
                txtContactEmail.Text = ds1.Tables[0].Rows[0]["Email"].ToString();
                txtContactMobNumber.Text = ds1.Tables[0].Rows[0]["MobileNo"].ToString();
            }


            UpdatePanel3.Update();
        }

        protected void ddlDistributorName_SelectedIndexChanged(object sender, EventArgs e)
        {

            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@DealerName", ddlDistributorName.SelectedValue);
            ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetDealerAddress", param);
            lblDistributorAdress.Text = ds.Tables[0].Rows[0]["Street2"].ToString();


            autoCustomerName.ContextKey = ddlDistributorName.SelectedValue.ToString();

            if (Convert.ToInt32(ddlDistributorName.SelectedValue) != 0)
            {

                DataSet ds1 = new DataSet();
                SqlParameter[] param1 = new SqlParameter[1];
                param1[0] = new SqlParameter("@DealerName", ddlDistributorName.SelectedValue.ToString());


                ds1 = DBConnection.ExecuteDataSetSPDB("proc_CEMS_DML_CaseManagement_Web", param1);

                txtContactNo.Text = ds1.Tables[0].Rows[0]["PhoneNo"].ToString();
                txtEmail.Text = ds1.Tables[0].Rows[0]["Email"].ToString();
                ddlCRName.SelectedValue = ds1.Tables[0].Rows[0]["Userid"].ToString();
                txtCustomerName.Enabled = true;
                UpdatePanel1.Update();
                UpdatePanel3.Update();
            }
        }

        [WebMethod]
        public static string BindCaseImage(string ID)
        {
            CaseManagementDataAccess obj = new CaseManagementDataAccess();
            DataSet ds = obj.BindCaseImage(ID);
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {     

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string Image = ds.Tables[0].Rows[i]["Attchment"].ToString();
                   
                    htmlPrint = Image;
                }
               
            }
            return htmlPrint;

        }
    }
}