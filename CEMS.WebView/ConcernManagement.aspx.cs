using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.Presenter.Resolver;
using System.Configuration;
using CEMS.Utility.DataAccessUtility;
using System.Globalization;
using System.IO;
using CEMS.DataAccess;
using CEMS.WebView.UserControls;

using System.Web.UI.WebControls.WebParts;
using System.Web.Services;

namespace CEMS.WebView
{
    public partial class ConcernManagement : System.Web.UI.Page
    {
        ConcernManagementDTO concernManagementDTO = new ConcernManagementDTO();
        ConcernManagementDataAccess concernManagementDataAccess = new ConcernManagementDataAccess();
        DataSet ds = new DataSet();
        // internal static int EditIndex;

        //-----------------------------------------------------------PageLoad--------------------------------------------------------------------------//

        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            if (!IsPostBack)
            {
                string UName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                Session["UserName"] = UName.ToString();
                string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                AutoCompleteExtenderDescription.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                Session["UserID"] = UID.ToString();
                //int DealerID = Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]);
                //Session["DealerID"] = DealerID;
                //AutoCompleteExtender1.ContextKey = Session["DistributorId"].ToString();//Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"];
                txtHistory.Visible = false;
                txtComment.Visible = false;
                ddlStatus.Visible = false;
                ddlAssginedTo.Visible = false;
                lblHistory.Visible = false;
                lblComment.Visible = false;
                lblStatus.Visible = false;
                lblAssginedTo.Visible = false;

                SetPageName();
                GetFunctionalTeam(Session["UserID"].ToString());

                FillddlDistribution();
                FillddlCRName(Convert.ToInt32(Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"]));
                FillAssignedTo(Session["FunctionalTeamID"].ToString());
                //FillStatus();
                hfId.Value = Request.QueryString["id"];
                hfComplaintId.Value = Request.QueryString["Complaintid"];

                if (Request.QueryString["id"] != null)
                {
                    int Concern = Convert.ToInt32(Request.QueryString["id"]);
                    SetConcernData(Concern);
                    if (ddlAssginedTo.SelectedValue == "46")
                    {
                        ddlAssginedTo.Enabled = false;
                        ddlStatus.Enabled = false;
                    }
                    btnSubmit.Text = "Update";
                    txtCustomerName.Enabled = false;
                    txtDescriptionOfComplaint.Enabled = false;
                    ddlCRName.Enabled = false;
                    txtContactNo.Enabled = false;
                    txtEmail.Enabled = false;
                    txtproductName.Enabled = false;
                    ddlDistributorName.Enabled = false;
                    txtLotNo.Enabled = false;
                    txtShift.Enabled = false;
                    txtProductionDate.Enabled = false;
                    txtBBDate.Enabled = false;
                    txtInvoiceNo.Enabled = false;
                    txtInvoiceDate.Enabled = false;
                    txtReceiptDate.Enabled = false;
                    txtTotProdQty.Enabled = false;
                    txtAffProdQty.Enabled = false;
                    txtStAreaTemp.Enabled = false;
                    txtRelHumdity.Enabled = false;
                    txtHygiene.Enabled = false;
                    lblAttachment.Enabled = true;
                    FileUpload1.Enabled = false;
                    // btnAttachment.Enabled = false;
                    //lblVideoName.Enabled = true;
                   // FileUpload2.Enabled = false;
                    StatusLabel1.Enabled = false;
                    StatusLabel2.Enabled = false;
                    txtHistory.Visible = true;
                    txtComment.Visible = true;
                    ddlStatus.Visible = true;
                    ddlAssginedTo.Visible = true;
                    lblHistory.Visible = true;
                    lblComment.Visible = true;
                    lblStatus.Visible = true;
                    lblStatus1.Visible = true;
                    lblAssginedTo.Visible = true;
                    lblAssgninedTo1.Visible = true;
                    divCommnet.Visible = true;
                    divHistory.Visible = true;
                    ddlContactName.Enabled = false;
                    hfQueryStringId.Value = Request.QueryString["id"];
                }
                else if (Request.QueryString["Complaintid"] != null)
                {
                    int Concern = Convert.ToInt32(Request.QueryString["Complaintid"]);
                    SetConcernData(Concern);
                    btnSubmit.Text = "Assign";
                    txtCustomerName.Enabled = false;
                    txtDescriptionOfComplaint.Enabled = false;
                    ddlCRName.Enabled = false;
                    txtContactNo.Enabled = false;
                    txtEmail.Enabled = false;
                    txtproductName.Enabled = false;
                    ddlDistributorName.Enabled = false;
                    txtLotNo.Enabled = false;
                    txtShift.Enabled = false;
                    txtProductionDate.Enabled = false;
                    txtBBDate.Enabled = false;
                    txtInvoiceNo.Enabled = false;
                    txtInvoiceDate.Enabled = false;
                    txtReceiptDate.Enabled = false;
                    txtTotProdQty.Enabled = false;
                    txtAffProdQty.Enabled = false;
                    txtStAreaTemp.Enabled = false;
                    txtRelHumdity.Enabled = false;
                    txtHygiene.Enabled = false;
                    lblAttachment.Enabled = true;
                    FileUpload1.Enabled = false;
                    //btnAttachment.Enabled = false;
                   // lblVideoName.Enabled = true;
                   // FileUpload2.Enabled = false;                    
                    StatusLabel1.Enabled = false;
                    StatusLabel2.Enabled = false;
                    txtHistory.Visible = true;
                    txtComment.Visible = true;
                    ddlStatus.Visible = true;
                    ddlAssginedTo.Visible = true;
                    lblHistory.Visible = true;
                    lblComment.Visible = true;
                    lblStatus.Visible = true;
                    lblStatus1.Visible = true;
                    lblAssginedTo.Visible = true;
                    lblAssgninedTo1.Visible = true;
                    divCommnet.Visible = true;
                    divHistory.Visible = true;
                    ddlContactName.Enabled = false;
                    hfQueryStringId.Value = Request.QueryString["Complaintid"];
                }
                else
                {
                    FileUpload1.Visible = true;
                   // FileUpload2.Visible = true;
                    divCommnet.Visible = false;
                    divHistory.Visible = false;
                }
                

            }
        }

        private void GetFunctionalTeam(string UserID)
        {
            DataSet ds = concernManagementDataAccess.GetFunctionalTeam(UserID);
            string FunctionalTeamID = ds.Tables[0].Rows[0]["FunctionalTeamID"].ToString();
            Session["FunctionalTeamID"] = FunctionalTeamID.ToString();
        }
        
        //---------------------------------------------------------------------------End -------------------------------------------------------//


        //Message Display//

        private void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("ConcernManagementList.aspx");
            }
            else
            {

            }
        }


        //BindStatus//
        private void FillStatus()
        {
            DataSet ds = concernManagementDataAccess.FillStatus();
            if (Common.IsValidDataSet(ds))
            {
                ddlStatus.DataSource = ds;
                ddlStatus.DataTextField = "StatusName";
                ddlStatus.DataValueField = "StatusId";
                ddlStatus.DataBind();
            }
            else
            {
                ddlStatus.DataSource = null;
                ddlStatus.DataBind();
            }

        }
        //BindAssignedTo//
        private void FillAssignedTo(string Fnid)
        {
            DataSet ds = concernManagementDataAccess.FillAssignedTo(Fnid);
            if (Common.IsValidDataSet(ds))
            {
                ddlAssginedTo.DataSource = ds;
                ddlAssginedTo.DataTextField = "Name";
                ddlAssginedTo.DataValueField = "UserID";
                ddlAssginedTo.DataBind();
            }
            else
            {
                ddlAssginedTo.DataSource = null;
                ddlAssginedTo.DataBind();
            }
        }

        private void FillContactPersonTo(string Customerid)
        {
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

        //SetConcernData//
        public void SetConcernData(int id)
        {
            FillStatus();
            DataSet ds = new DataSet();
            concernManagementDTO.ID = id.ToString();
            ds = concernManagementDataAccess.SetconcernById(concernManagementDTO);
            txtCustomerName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
            hfcustomerID.Value = ds.Tables[0].Rows[0]["custid"].ToString();
            lblAdress.Text = ds.Tables[0].Rows[0]["Address1"].ToString();
            lbldis.Text = ds.Tables[0].Rows[0]["Street2"].ToString();

            txtDescriptionOfComplaint.Text = ds.Tables[0].Rows[0]["DescriptionOfComplaint"].ToString();

            lblAttachment.Text = ds.Tables[0].Rows[0]["Attchment"].ToString();
            //lblVideoName.Text = ds.Tables[0].Rows[0]["VideoName"].ToString();
            ddlCRName.Text = ds.Tables[0].Rows[0]["CRName"].ToString();
            txtContactNo.Text = ds.Tables[0].Rows[0]["ContactNo"].ToString();
            txtEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
            txtproductName.Text = ds.Tables[0].Rows[0]["ProductName"].ToString();
            ddlDistributorName.Text = ds.Tables[0].Rows[0]["DistributorName"].ToString();
            txtLotNo.Text = ds.Tables[0].Rows[0]["LotNo"].ToString();
            txtShift.Text = ds.Tables[0].Rows[0]["Shift"].ToString();
            txtProductionDate.Text = ds.Tables[0].Rows[0]["ProductionDate"].ToString();
            txtBBDate.Text = ds.Tables[0].Rows[0]["BBDate"].ToString();
            txtInvoiceNo.Text = ds.Tables[0].Rows[0]["InvoiceNo"].ToString();
            txtInvoiceDate.Text = ds.Tables[0].Rows[0]["InvoiceDate"].ToString();
            txtReceiptDate.Text = ds.Tables[0].Rows[0]["ReceiptDate"].ToString();
            txtTotProdQty.Text = ds.Tables[0].Rows[0]["TotProdQty"].ToString();
            txtAffProdQty.Text = ds.Tables[0].Rows[0]["AffProdQty"].ToString();
            txtStAreaTemp.Text = ds.Tables[0].Rows[0]["StAreaTemp"].ToString();
            txtRelHumdity.Text = ds.Tables[0].Rows[0]["RelHumdity"].ToString();
            txtHygiene.Text = ds.Tables[0].Rows[0]["Hygiene"].ToString();

            FillContactPersonTo(hfcustomerID.Value);

            ddlContactName.SelectedValue = ds.Tables[0].Rows[0]["ContactID"].ToString();

            string[] array = new string[ds.Tables[1].Rows.Count];
            string History = null;
            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            {
                array[i] = ds.Tables[1].Rows[i]["Comment"].ToString();
                History = History + array[i] + "\n";

            }
            txtHistory.Text = History;
            if (ds.Tables[0].Rows[0]["AssignedTo"].ToString() != "")
            {
                ddlAssginedTo.SelectedValue = ds.Tables[0].Rows[0]["AssignedTo"].ToString();
            }
            else
            {
                ddlAssginedTo.SelectedValue = Session["UserID"].ToString();
            }

            ddlStatus.SelectedItem.Text = ds.Tables[0].Rows[0]["StatusName"].ToString();
            if (ddlStatus.SelectedItem.Text == "Closed")
            {
                ds = concernManagementDataAccess.SetCloseConcern(id);
                txtRootCauseOfComplaint.Text = ds.Tables[0].Rows[0]["RootCauseConcern"].ToString();
                txtCorrectiveAction.Text = ds.Tables[0].Rows[0]["CorrectiveAction"].ToString();
                txtPreventiveAction.Text = ds.Tables[0].Rows[0]["PreventiveAction"].ToString();

                divRootCauseOfComplaint.Visible = true;
                divCorrectiveAction.Visible = true;
                divPreventiveAction.Visible = true;
                btnSubmit.Visible = false;
                UpdatePanel2.Update();
                UpdatePanel3.Update();
            }
            else
            {
                btnSubmit.Visible = true;
                divRootCauseOfComplaint.Visible = false;
                divCorrectiveAction.Visible = false;
                divPreventiveAction.Visible = false;
                UpdatePanel2.Update();
                UpdatePanel3.Update();
            }
            // btnSubmit.Text = "Update";
        }
        //BindFillddlDistribution//
        private void FillddlDistribution()
        {
            string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            string DID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"];

            if (DID == "1" || DID == "13")
            {
                concernManagementDTO.userid = "";
            }
            else
            {
                concernManagementDTO.userid = UID;
            }
            try
            {
                DataSet ds = concernManagementDataAccess.FillddlDistribution(concernManagementDTO);
                Session["DealerTempID"] = ds.Tables[0].Rows[1]["DealerID"];
                if (Common.IsValidDataSet(ds))
                {
                    try
                    {
                        ddlDistributorName.DataSource = ds;
                        ddlDistributorName.DataTextField = "DealerName";
                        ddlDistributorName.DataValueField = "DealerID";
                        ddlDistributorName.DataBind();
                    }
                    catch (Exception)
                    {
                    }
                }
                else
                {
                    try
                    {
                        ddlDistributorName.DataSource = null;
                        ddlDistributorName.DataBind();
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            catch (Exception)
            {
            }



        }
        //FillCRName//
        private void FillddlCRName(int DealerID)
        {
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

        protected void btnBACK_Click(object sender, EventArgs e)
        {
            Response.Redirect("ConcernManagementList.aspx");
        }

        private void SetPageName()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Product Feedback";
        }

        protected void txtCreationDate_Load1(object sender, EventArgs e)
        {
            txtCreationDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Submit")
            {
                if (FileUpload1.HasFile)
                {
                    try
                    {
                        hdnFileUp1.Value = FileUpload1.FileName;
                        string filename = Path.GetFileName(hdnFileUp1.Value);
                        FileUpload1.SaveAs(Server.MapPath("~/ConcernImages/") + filename);
                        StatusLabel1.Text = "Upload status: Image uploaded!";
                        //img1.src = "D:/Ketan Projects/CEMS_NewUI/CEMS.WebView/ConcernImages/Koala.jpg";
                        //img1.Attributes["src"] = "D:/Ketan Projects/CEMS_NewUI/CEMS.WebView/ConcernImages/Koala.jpg";
                        //Image1.ImageUrl = "D:/Ketan Projects/CEMS_NewUI/CEMS.WebView/ConcernImages/Koala.jpg";
                    }
                    catch (Exception ex)
                    {
                        StatusLabel1.Text = "Upload status: The Image file could not be uploaded. The following error occured: " + ex.Message;
                    }
                }

                //if (FileUpload2.HasFile)
                //{
                //    try
                //    {
                //        hdnFileUp2.Value = FileUpload2.FileName;
                //        string filename = Path.GetFileName(hdnFileUp2.Value);
                //        FileUpload2.SaveAs(Server.MapPath("~/ConcernVideos/") + filename);
                //        StatusLabel2.Text = "Upload status: Video uploaded!";

                //    }
                //    catch (Exception ex)
                //    {
                //        StatusLabel2.Text = "Upload status: The Video file could not be uploaded. The following error occured: " + ex.Message;
                //    }
                //}
                concernManagementDTO.CustomerName = Session["Customerid"].ToString();
                concernManagementDTO.CreationDate = txtCreationDate.Text;
                concernManagementDTO.DescriptionOfComplaint = txtDescriptionOfComplaint.Text;
                concernManagementDTO.Attchment = hdnFileUp1.Value;
                //concernManagementDTO.VideoName = hdnFileUp2.Value;
                concernManagementDTO.CRName = ddlCRName.Text;
                concernManagementDTO.ContactNo = txtContactNo.Text;
                concernManagementDTO.Email = txtEmail.Text;
                concernManagementDTO.ProductName = Session["itemid"].ToString();
                concernManagementDTO.DistributorName = Session["DealerTempID"].ToString();
                concernManagementDTO.userid = Session["UserID"].ToString();
                //ds = concernManagementDataAccess.GetSe_SSE(concernManagementDTO);
                //var assignto = ds;
                //concernManagementDTO.AssignedTo = ds.Tables[0].Rows[0]["SE_OR_SSE"].ToString();
                concernManagementDTO.AssignedTo = "46";
                if (txtLotNo.Text != "")
                {
                    concernManagementDTO.LotNo = txtLotNo.Text;
                }
                if (txtShift.Text != "")
                {
                    concernManagementDTO.Shift = txtShift.Text;
                }
                if (!string.IsNullOrEmpty(txtProductionDate.Text.Trim()))
                {
                    string Date = txtProductionDate.Text.ToString();
                    DateTime Dt = DateTime.Parse(Date);
                    string ProperDate = Dt.ToString("yyyy-MM-dd 00:00:00.000");
                    concernManagementDTO.ProductionDate = ProperDate;
                }
                else
                {
                    concernManagementDTO.ProductionDate = null;
                }

                if (!string.IsNullOrEmpty(txtBBDate.Text.Trim()))
                {
                    string BBDate = txtBBDate.Text;
                    DateTime BBD = DateTime.Parse(BBDate);
                    string ProperBBDate = BBD.ToString("yyyy-MM-dd 00:00:00.000");
                    concernManagementDTO.BBDate = ProperBBDate;
                }
                else
                {
                    concernManagementDTO.BBDate = null;
                }

                if (txtInvoiceNo.Text != "")
                {
                    concernManagementDTO.InvoiceNo = txtInvoiceNo.Text;
                }

                if (!string.IsNullOrEmpty(txtInvoiceDate.Text.Trim()))
                {
                    string InvDate = txtInvoiceDate.Text;
                    DateTime InvoiceDate = DateTime.Parse(InvDate);
                    string ProperinvoiceDate = InvoiceDate.ToString("yyyy-MM-dd 00:00:00.000");
                    concernManagementDTO.InvoiceDate = ProperinvoiceDate;
                }
                else
                {
                    concernManagementDTO.InvoiceDate = null;
                }
                if (!string.IsNullOrEmpty(txtReceiptDate.Text.Trim()))
                {
                    string ReceiptDate = txtReceiptDate.Text;
                    DateTime recptDate = DateTime.Parse(ReceiptDate).Date;
                    string ProperReceiptDate = recptDate.ToString("yyyy-MM-dd 00:00:00.000");
                    concernManagementDTO.ReceiptDate = ProperReceiptDate;
                }
                else
                {
                    concernManagementDTO.ReceiptDate = null;
                }
                if (txtTotProdQty.Text != "")
                {
                    concernManagementDTO.TotProdQty = txtTotProdQty.Text;
                }
                if (txtAffProdQty.Text != "")
                {
                    concernManagementDTO.AffProdQty = txtAffProdQty.Text;
                }
                if (txtStAreaTemp.Text != "")
                {
                    concernManagementDTO.StAreaTemp = txtStAreaTemp.Text;
                }
                if (txtRelHumdity.Text != "")
                {
                    concernManagementDTO.RelHumdity = txtRelHumdity.Text;
                }
                if (txtHygiene.Text != "")
                {
                    concernManagementDTO.Hygiene = txtHygiene.Text;
                }
                if (txtComment.Text != "")
                {
                    concernManagementDTO.Comment = txtComment.Text;
                }
                if (txtHistory.Text != "")
                {
                    concernManagementDTO.Histroy = txtHistory.Text;
                }
                concernManagementDTO.Createdby = (Session["UserID"]).ToString();
                concernManagementDTO.Histroy = txtHistory.Text;
                concernManagementDTO.Comment = txtComment.Text;
                if (ddlContactName.SelectedValue != "0")
                {
                    concernManagementDTO.Contactid = ddlContactName.SelectedValue.ToString();
                }
                else
                {
                    concernManagementDTO.Contactid = "0";
                }


                //concernManagementDTO.Status = ds.Tables[0].Rows[0]["StatusName"].ToString();

                bool result = concernManagementDataAccess.INSERTConcernManagement(concernManagementDTO);
                DataSet dsConcernManagementID = concernManagementDataAccess.GetConcernManagementID();
                string ConcernManagementID = dsConcernManagementID.Tables[0].Rows[0]["ID"].ToString();
                if (result == true)
                {
                    // uscMsgBox1.AddMessage1("Inserted Successfully", uscMsgBox.enmMessageType.Success, true, "");
                    uscMsgBox1.AddMessage1("Record Saved Successfully and your Concernid is: " + ConcernManagementID.ToString() + " ", uscMsgBox.enmMessageType.Success, true, "");

                }
                else
                {
                    uscMsgBox1.AddMessage1("Opps some issue occured!!!", uscMsgBox.enmMessageType.Success, true, "");
                }
            }
            else if (btnSubmit.Text == "Update")
            {
                if (Request.QueryString["id"] != null)
                {
                    concernManagementDTO.ID = hfId.Value;
                    concernManagementDTO.Comment = txtComment.Text;
                    concernManagementDTO.ddlStatus = ddlStatus.SelectedValue.ToString();
                    concernManagementDTO.AssignedTo = ddlAssginedTo.SelectedValue.ToString();
                    concernManagementDTO.Createdby = Session["UserID"].ToString();
                    bool result = concernManagementDataAccess.UpdateConcernManagement1(concernManagementDTO);
                    bool result1 = concernManagementDataAccess.InsertConcernhistory(concernManagementDTO);
                    if (Convert.ToInt32(ddlStatus.SelectedValue) == 5)
                    {
                        concernManagementDTO.RootCauseOfComplaint = txtRootCauseOfComplaint.Text;
                        concernManagementDTO.PreventiveAction = txtPreventiveAction.Text;
                        concernManagementDTO.CorrectiveAction = txtCorrectiveAction.Text;
                        bool result2 = concernManagementDataAccess.UpdateConcernManagementRCC_CA_PA(concernManagementDTO);
                    }
                    if (result == true)
                    {
                        uscMsgBox1.AddMessage1("Concernid: " + hfId.Value.ToString() + " updated successfully. ", uscMsgBox.enmMessageType.Success, true, "");
                    }
                    else
                    {
                        uscMsgBox1.AddMessage1("Ooops Some issue Occured!!! ", uscMsgBox.enmMessageType.Success, true, "");
                    }
                }
            }
            else if (btnSubmit.Text == "Assign")
            {
                concernManagementDTO.ID = hfComplaintId.Value;
                concernManagementDTO.Comment = txtComment.Text;
                concernManagementDTO.ddlStatus = ddlStatus.SelectedValue.ToString();
                concernManagementDTO.AssignedTo = ddlAssginedTo.SelectedValue.ToString();
                concernManagementDTO.Createdby = Session["UserID"].ToString();
                bool result = concernManagementDataAccess.UpdateConcernManagement(concernManagementDTO);
                bool result1 = concernManagementDataAccess.InsertConcernhistory(concernManagementDTO);
                if (Convert.ToInt32(ddlStatus.SelectedValue) == 5)
                {
                    concernManagementDTO.RootCauseOfComplaint = txtRootCauseOfComplaint.Text;
                    concernManagementDTO.PreventiveAction = txtPreventiveAction.Text;
                    concernManagementDTO.CorrectiveAction = txtCorrectiveAction.Text;
                    bool result2 = concernManagementDataAccess.UpdateConcernManagementRCC_CA_PA(concernManagementDTO);
                }
                if (result == true)
                {
                    uscMsgBox1.AddMessage1("Concernid: " + hfComplaintId.Value.ToString() + " successfully assigned to " + ddlAssginedTo.SelectedItem.Text + " ", uscMsgBox.enmMessageType.Success, true, "");
                }
                else
                {
                    uscMsgBox1.AddMessage1("Ooops Some issue Occured!!! ", uscMsgBox.enmMessageType.Success, true, "");
                }
            }

            //if (!string.IsNullOrEmpty(txtProductionDate.Text.Trim()))
            //{
            //    //concernManagementDTO.ReceiptDate = Convert.ToDateTime(txtReceiptDate.Text);
            //    string ReceiptDate = txtReceiptDate.Text;
            //    DateTime recptDate = DateTime.Parse(ReceiptDate);
            //    string ProperReceiptDate = recptDate.ToString("yyyy-MM-dd 00:00:00.000");
            //    concernManagementDTO.ReceiptDate = ProperReceiptDate;
            //}
            //else
            //{
            //    concernManagementDTO.ReceiptDate = null;
            //}

            //if (!string.IsNullOrEmpty(txtBBDate.Text.Trim()))
            //{
            //    //concernManagementDTO.BBDate = Convert.ToDateTime(txtBBDate.Text);
            //    string BBDate = txtBBDate.Text;
            //    DateTime BBD = DateTime.Parse(BBDate);
            //    string ProperBBDate = BBD.ToString("yyyy-MM-dd 00:00:00.000");
            //    concernManagementDTO.BBDate = ProperBBDate;
            //}
            //else
            //{
            //    concernManagementDTO.BBDate = null;
            //}
            //concernManagementDTO.InvoiceNo = txtInvoiceNo.Text;

            //if (!string.IsNullOrEmpty(txtInvoiceDate.Text.Trim()))
            //{
            //    //concernManagementDTO.InvoiceDate = Convert.ToDateTime(txtInvoiceDate.Text);
            //    string InvDate = txtInvoiceDate.Text;
            //    DateTime InvoiceDate = DateTime.Parse(InvDate);
            //    string ProperinvoiceDate = InvoiceDate.ToString("yyyy-MM-dd 00:00:00.000");
            //    concernManagementDTO.InvoiceDate = ProperinvoiceDate;
            //}
            //else
            //{
            //    concernManagementDTO.InvoiceDate = null;
            //}
            //if (!string.IsNullOrEmpty(txtProductionDate.Text.Trim()))
            //{
            //    //concernManagementDTO.ReceiptDate = Convert.ToDateTime(txtReceiptDate.Text);
            //    string ReceiptDate = txtReceiptDate.Text;
            //    DateTime recptDate = DateTime.Parse(ReceiptDate);
            //    string ProperReceiptDate = recptDate.ToString("yyyy-MM-dd 00:00:00.000");
            //    concernManagementDTO.ReceiptDate = ProperReceiptDate;
            //}
            //if (txtTotProdQty.Text != "")
            //{
            //    concernManagementDTO.TotProdQty = txtTotProdQty.Text;
            //}
            //if (txtAffProdQty.Text != "")
            //{
            //    concernManagementDTO.AffProdQty = txtAffProdQty.Text;
            //}
            //if (txtStAreaTemp.Text != "")
            //{
            //    concernManagementDTO.StAreaTemp = txtStAreaTemp.Text;
            //}
            //if (txtRelHumdity.Text != "")
            //{
            //    concernManagementDTO.RelHumdity = txtRelHumdity.Text;
            //}
            //if (txtHygiene.Text != "")
            //{
            //    concernManagementDTO.Hygiene = txtHygiene.Text;
            //}
            //concernManagementDTO.Histroy = txtHistory.Text;
            //concernManagementDTO.Comment = txtComment.Text;
            //concernManagementDTO.Status = ddlStatus.SelectedValue.ToString();
            //concernManagementDTO.AssignedTo = ddlAssginedTo.SelectedValue.ToString();
            //concernManagementDTO.UserId = Convert.ToInt32(Session["UserID"]);
            //concernManagementDTO.UserName = Session["UserName"].ToString();

            //if (Convert.ToInt32(ddlStatus.SelectedValue) != 5)
            //{
            //    ds = concernManagementDataAccess.INSERTConcernManagementHistory(concernManagementDTO);
            //    Response.Redirect("ConcernManagementList.aspx");
            //    return;
            //}
            //if (Convert.ToInt32(ddlStatus.SelectedValue) == 5)
            //{
            //    concernManagementDTO.RootCauseOfComplaint = txtRootCauseOfComplaint.Text;
            //    concernManagementDTO.CorrectiveAction = txtCorrectiveAction.Text;
            //    concernManagementDTO.PreventiveAction = txtPreventiveAction.Text;

            //    if (txtRootCauseOfComplaint.Text == "" || txtCorrectiveAction.Text == "" || txtPreventiveAction.Text == "")
            //    {
            //        uscMsgBox1.AddMessage1("Root Cause Of Complaint,CorrectiveAction and PreventiveAction can't accept null value!!! ", uscMsgBox.enmMessageType.Attention, true, "");
            //        return;
            //    }
            //    else
            //    {
            //        concernManagementDTO.ddlStatus = "Closed";
            //        ds = concernManagementDataAccess.INSERTConcernManagementHistory(concernManagementDTO);
            //        //ds = concernManagementDataAccess.UpdateConcernManagement(concernManagementDTO);
            //        Response.Redirect("ConcernManagementList.aspx");
            //    }
            //}
            //  ds = concernManagementDataAccess.INSERTConcernManagementHistory(concernManagementDTO);
        }



        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCustomers(string prefixText, int count, String contextKey)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@prefixText", prefixText);
            parameter[1] = new SqlParameter("@selectDetails", null);
            parameter[2] = new SqlParameter("@DealerID", contextKey);
            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetCustomers_UpdateConcernMangement", parameter);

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


        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]

        //public static List<string> GetProduct(string prefixText, int count, String contextKey)
        //{

        //    DataSet dsDetails = new DataSet();
        //    SqlParameter[] parameter = new SqlParameter[3];

        //    parameter[0] = new SqlParameter("@prefixText", prefixText);
        //    parameter[1] = new SqlParameter("@DealerID", contextKey);
        //    parameter[2] = new SqlParameter("@Operation", "Product");
        //    dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ConcernManagement_Web", parameter);

        //    if (dsDetails.Tables[0].Rows.Count > 0)
        //    {


        //    }
        //    List<string> ItemCodes = new List<string>();
        //    string items;
        //    foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {
        //        items = row["Description"].ToString();

        //        ItemCodes.Add(items);
        //    }
        //    return ItemCodes;
        //}


        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod(EnableSession = true)]
        public static List<string> GetProduct(string prefixText, int count, string contextKey)
        {
            // int DealerStateId=Convert.ToInt32();
            //DataSet dsDetails = new DataSet();
            //SqlParameter[] parameter = new SqlParameter[3];

            //parameter[0] = new SqlParameter("@prefixText", prefixText);
            //parameter[1] = new SqlParameter("@Product", null);
            //if (contextKey == "6")
            //{
            //    parameter[2] = new SqlParameter("@DealerState", contextKey);
            //}
            //else
            //{
            //    parameter[2] = new SqlParameter("@DealerState", "99");
            //}
            //dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_ModelDecsSearch_Web", parameter);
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
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@CustomerName", txtCustomerName.Text);

                param[1] = new SqlParameter("@Operation", "Address");
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ConcernManagement_Web", param);

                lblAdress.Text = ds.Tables[0].Rows[0]["Address1"].ToString();
                Session["Customerid"] = ds.Tables[0].Rows[0]["CustomerID"].ToString();
                // txtEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();

                FillContactPersonTo(Session["Customerid"].ToString());

                //////////////////////////////////////////////////Contact Details//////////////////////////////////////////////////////////////////




            }
            catch (Exception ex)
            {

            }
        }


        protected void ddlCRName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {


            }
            catch (Exception ex)
            {

            }
        }

        protected void txtproductName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DataSet ds = new DataSet();
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@ProductName", txtproductName.Text);

                param[1] = new SqlParameter("@Operation", "ProductId");
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ConcernManagement_Web", param);


                Session["itemid"] = ds.Tables[0].Rows[0]["ItemID"].ToString();

            }
            catch (Exception ex)
            {

            }
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(ddlStatus.SelectedValue) == 5)
            {
                divRootCauseOfComplaint.Visible = true;
                divCorrectiveAction.Visible = true;
                divPreventiveAction.Visible = true;
                UpdatePanel2.Update();
                UpdatePanel3.Update();
            }
            else
            {
                divRootCauseOfComplaint.Visible = false;
                divCorrectiveAction.Visible = false;
                divPreventiveAction.Visible = false;
                UpdatePanel2.Update();
                UpdatePanel3.Update();
            }
        }

        protected void ddlDistributorName_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtCustomerName.Enabled = true;





            // Session["Customerid"] = ds.Tables[0].Rows[0]["CustomerID"].ToString();
            if (Convert.ToInt32(ddlDistributorName.SelectedValue) != 0)
            {

                DataSet ds1 = new DataSet();
                SqlParameter[] param1 = new SqlParameter[2];
                param1[0] = new SqlParameter("@DealerName", ddlDistributorName.SelectedValue.ToString());

                param1[1] = new SqlParameter("@Operation", "Auto");
                ds1 = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ConcernManagement_Web", param1);

                txtContactNo.Text = ds1.Tables[0].Rows[0]["PhoneNo"].ToString();
                txtEmail.Text = ds1.Tables[0].Rows[0]["Email"].ToString();
                ddlCRName.SelectedValue = ds1.Tables[0].Rows[0]["Userid"].ToString();



                int DistributorId = Convert.ToInt32(ddlDistributorName.SelectedValue);
                Session["DistributorId"] = DistributorId;
                AutoCompleteExtenderDescription.ContextKey = Session["DistributorId"].ToString();
                autoCustomerName.ContextKey = Session["DistributorId"].ToString();
            }

            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@DealerName", ddlDistributorName.SelectedItem.Text);
            param[1] = new SqlParameter("@Operation", "Street2");
            ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ConcernManagement_Web", param);
            lbldis.Text = ds.Tables[0].Rows[0]["Street2"].ToString();

        }

        protected void ddlContactName_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataSet ds1 = new DataSet();
            SqlParameter[] param1 = new SqlParameter[2];
            param1[0] = new SqlParameter("@Contactid", ddlContactName.SelectedValue);

            param1[1] = new SqlParameter("@Operation", "GetContactDetail");
            ds1 = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ConcernManagement_Web", param1);
            if (ds1 != null && ds1.Tables[0].Rows.Count > 0)
            {
                txtContactEmail.Text = ds1.Tables[0].Rows[0]["Email"].ToString();
                txtContactMobNumber.Text = ds1.Tables[0].Rows[0]["MobileNo"].ToString();
            }
        }


        [WebMethod]
        public static string BindImage(string ComplaintID)
        {

            ConcernManagementDataAccess obj = new ConcernManagementDataAccess();
            DataSet ds = obj.BindImage(ComplaintID);
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {
                //status dropdown

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string Image = ds.Tables[0].Rows[i]["Attchment"].ToString();
                    //htmlPrint += @"<li class='liFlterUnCheck' data-id='" + ID + "' data-name = '" + Value + "' > " +
                    //               Value + "</li>";
                    htmlPrint = Image;
                }
                // ImageDiv.InnerHtml = htmlPrint;
            }
            return htmlPrint;

        }
        [WebMethod]
        public static string BindVideo(string ComplaintID)
        {

            ConcernManagementDataAccess obj = new ConcernManagementDataAccess();
            DataSet ds = obj.BindVideo(ComplaintID);
            string htmlPrint = "";
            if (Common.IsValidDataSet(ds))
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string Video = ds.Tables[0].Rows[i]["VideoName"].ToString();

                    htmlPrint = Video;
                }

            }
            return htmlPrint;

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtComment.Text = "";
        }
    }

}
