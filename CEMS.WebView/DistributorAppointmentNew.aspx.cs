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

namespace CEMS.WebView
{
    public partial class DistributorAppointmentNew : System.Web.UI.Page
    {
        int DistributerAppoID;
        DistributorAppointmentNewDTO distributorAppointmentNewDTO = new DistributorAppointmentNewDTO();
        DistributorAppointmentNewDataAccess distributorAppointmentNewDataAccess = new DistributorAppointmentNewDataAccess();
        DataSet ds = new DataSet();
        DataTable dtPart = new DataTable();

        protected void Page_Load(object sender, EventArgs e)
        {
            uscMsgBox1.MsgBoxAnswered += MessageAnswered;
            if (!IsPostBack == true)
            {
                Session.Remove("SelectedRecords2");
                Session.Remove("SelectedRecords1");
                string UName = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                Session["UserName"] = UName.ToString();
                txtContactedBy.Text = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                string UID = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                Session["UserID"] = UID.ToString();
                FillBussinessType();
                FillState();
                FillReason();
                fillStatus();
                FillSState();
                SetPageName();
                RegionName();
                Mangerstatus();
                if (Request.QueryString["id"] != null)
                {
                    int Distapp = Convert.ToInt32(Request.QueryString["id"]);
                    SetDisappoData(Distapp);
                    hfdisid.Value = Request.QueryString["id"];
                }


            }
        }

        private void Mangerstatus()
        {
            DataSet ds = distributorAppointmentNewDataAccess.GetMStatus();
            if (Common.IsValidDataSet(ds))
            {
                ddlmstatus.DataSource = ds;
                ddlmstatus.DataTextField = "StatusName";
                ddlmstatus.DataValueField = "StatusId";
                ddlmstatus.DataBind();
            }
            else
            {
                ddlmstatus.DataSource = null;
                ddlmstatus.DataBind();
            }
        }

        private void RegionName()
        {
            DataSet ds = distributorAppointmentNewDataAccess.GetRegion();

            if (Common.IsValidDataSet(ds))
            {

                ddlRegion.DataSource = ds;
                ddlRegion.DataTextField = "RegionName";
                ddlRegion.DataValueField = "RegionID";
                ddlRegion.DataBind();
            }
            else
            {
                ddlRegion.DataSource = null;
                ddlRegion.DataBind();
            }
            //ddlRegion.Items.Insert(0, "Select");
        }

        protected void btnBACK_Click(object sender, EventArgs e)
        {
            Response.Redirect("DistributorAppointmentNewList.aspx");
        }

        private void SetPageName()
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Distributor Appointment";
        }

        public void SetDisappoData(int id)
        {
            divRecommendationforappointment.Visible = true;
            DataSet ds = new DataSet();
            distributorAppointmentNewDTO.DistributionID = id.ToString();
            ds = distributorAppointmentNewDataAccess.SetdisById(distributorAppointmentNewDTO);
            txtNameOfApplication.Text = ds.Tables[0].Rows[0]["ApplicantName"].ToString();
            txtAddress.Text = ds.Tables[0].Rows[0]["Address"].ToString();
            ddlState.Text = ds.Tables[0].Rows[0]["State"].ToString();
            FillDistrict(ds.Tables[0].Rows[0]["State"].ToString());
            try
            {
                ddlDistrict.SelectedValue = ds.Tables[0].Rows[0]["District"].ToString();
            }
            catch
            {

            }

            txtPincode.Text = ds.Tables[0].Rows[0]["Pincode"].ToString();
            txtPopulation.Text = ds.Tables[0].Rows[0]["Population"].ToString();
            txtCustomerUniverse.Text = ds.Tables[0].Rows[0]["CustomerUniverse"].ToString();
            txtTelephoneNo.Text = ds.Tables[0].Rows[0]["TelephoneNo"].ToString();
            txtMobileNo.Text = ds.Tables[0].Rows[0]["MoblieNo"].ToString();


            //if (ds.Tables[0].Rows[0]["OptionId"].ToString() != "")
            //{
            //    ddlOptionId.Text = ds.Tables[0].Rows[0]["OptionId"].ToString();
            //}
            //else
            //{
            //    ddlOptionId.SelectedValue = Session["UserID"].ToString();
            //}

            try
            {
                ddlOptionId.SelectedValue = ds.Tables[0].Rows[0]["OptionId"].ToString();
            }
            catch
            {

            }
          
            txtResidentialAddress.Text = ds.Tables[0].Rows[0]["ResidentialAddress"].ToString();
            txtShareinFirm.Text = ds.Tables[0].Rows[0]["ShareInFirm"].ToString();
            txtAge.Text = ds.Tables[0].Rows[0]["Age"].ToString();
            try
            {
                ddlRegion.Text = ds.Tables[0].Rows[0]["Region"].ToString();
            }
            catch
            {

            }
            ddlAreaState.Text = ds.Tables[0].Rows[0]["AreaState"].ToString();
            txtTown.Text = ds.Tables[0].Rows[0]["Town"].ToString();
            ddlCompanyDepot.Text = ds.Tables[0].Rows[0]["CompanyDepot"].ToString();
            txtCFAlocation.Text = ds.Tables[0].Rows[0]["CFALocation"].ToString();
            txtDistanceFromDepot.Text = ds.Tables[0].Rows[0]["DistanceFromDepot"].ToString();
            ddlReasonforAppointment.Text = ds.Tables[0].Rows[0]["ReasonOFAppointment"].ToString();
            ddlResignationFromexdisEnc.Text = ds.Tables[0].Rows[0]["RegiFromExistingDistrEnclosed"].ToString();
            ddlnilClaim.Text = ds.Tables[0].Rows[0]["NilClaimCertDistibutor"].ToString();
            txtAdvanceDraft.Text = ds.Tables[0].Rows[0]["AdvanceDraft"].ToString();
            txtRTGs.Text = ds.Tables[0].Rows[0]["RTGs"].ToString();
            txtAdvancePDCs.Text = ds.Tables[0].Rows[0]["AdvancePDCs"].ToString();
            txtRequiredAmount.Text = ds.Tables[0].Rows[0]["RequriedAmount"].ToString();
            txtAvaliableAmount.Text = ds.Tables[0].Rows[0]["AvaliableAmount"].ToString();
            txtSourceAmount.Text = ds.Tables[0].Rows[0]["Amountsource"].ToString();
            txtPersonalAmount.Text = ds.Tables[0].Rows[0]["PersonalAmount"].ToString();
            txtBorrowed.Text = ds.Tables[0].Rows[0]["Borrowed"].ToString();
            txtOtherSource.Text = ds.Tables[0].Rows[0]["OtherSource"].ToString();
            txtComment.Text = ds.Tables[0].Rows[0]["Comment"].ToString();
            txtNameOfBank.Text = ds.Tables[0].Rows[0]["NameofBank"].ToString();
            txtNameofAccountHolder.Text = ds.Tables[0].Rows[0]["NameOfAccountHolder"].ToString();
            txtBankBranch.Text = ds.Tables[0].Rows[0]["BankBranch"].ToString();
            txtBankAcNo.Text = ds.Tables[0].Rows[0]["BankAccountNo"].ToString();
            txtBankTelephoneNo.Text = ds.Tables[0].Rows[0]["BankTelNo"].ToString();
            txtCreaditLimits.Text = ds.Tables[0].Rows[0]["CreditLimits"].ToString();
            ddlShopOffice.Text = ds.Tables[0].Rows[0]["ShopOffice"].ToString();
            txtShopSqFt.Text = ds.Tables[0].Rows[0]["ShopOfficeSqFt"].ToString();
            ddlGodown.Text = ds.Tables[0].Rows[0]["Godown"].ToString();
            txtGodtownSqft.Text = ds.Tables[0].Rows[0]["GodownSqFt"].ToString();
            ddlVehical.Text = ds.Tables[0].Rows[0]["Vehicle"].ToString();
            ddlVehicalType.Text = ds.Tables[0].Rows[0]["Type"].ToString();
            txtVehicalNumber.Text = ds.Tables[0].Rows[0]["Number"].ToString();
            ddlDedicatedSalesman.Text = ds.Tables[0].Rows[0]["DedicatedSalesman"].ToString();
            txtExpectedTurnover.Text = ds.Tables[0].Rows[0]["ExpectedTurnOver"].ToString();
            txtValue.Text = ds.Tables[0].Rows[0]["Value"].ToString();
            txtVolume.Text = ds.Tables[0].Rows[0]["Volume"].ToString();
            txtNameofCompany.Text = ds.Tables[0].Rows[0]["NameOfCompany"].ToString();
            txtWhenStarted.Text = ds.Tables[0].Rows[0]["WhenStarted"].ToString();
            txtTurnover.Text = ds.Tables[0].Rows[0]["TurnOver"].ToString();
            ddlCriminalprosecutionDetails.Text = ds.Tables[0].Rows[0]["IsAnyCriminalProsecution"].ToString();
            txtCriminalDetails.Text = ds.Tables[0].Rows[0]["CriminalProsecutionDetails"].ToString();
            txtLicence.Text = ds.Tables[0].Rows[0]["LicensesRegistration"].ToString();
            txtFSSAICertificate.Text = ds.Tables[0].Rows[0]["FSSAICerificate"].ToString();
            txtxFirmRegistrationCertificate.Text = ds.Tables[0].Rows[0]["FirmRegiCerificate"].ToString();
            txtIncomeTaxNo.Text = ds.Tables[0].Rows[0]["IncomeTaxNo"].ToString();
            txtSalestaxregCerti.Text = ds.Tables[0].Rows[0]["SalesTaxRegiCerificate"].ToString();
            txtShopsEstablish.Text = ds.Tables[0].Rows[0]["ShopExtashimentCerificate"].ToString();
            txtTerritory.Text = ds.Tables[0].Rows[0]["Terriotory"].ToString();
            txtGeneralTown.Text = ds.Tables[0].Rows[0]["TTown"].ToString();
            ddlStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();
            txtProprietor.Text = ds.Tables[0].Rows[0]["Proprietor"].ToString();
            txtMS.Text = ds.Tables[0].Rows[0]["MsName"].ToString();
            txtGeneralAddress.Text = ds.Tables[0].Rows[0]["GeneralAddress"].ToString();
            // txtRecommendationforappointmentComment.Text = ds.Tables[0].Rows[0]["MComment"].ToString();

            DataSet ds1 = distributorAppointmentNewDataAccess.GetAppoHistoryById(id);
            string[] array = new string[ds1.Tables[0].Rows.Count];
            string abc = null;
            //List<string> strDetailIDList = new List<string>();
            for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
            {
                array[i] = ds1.Tables[0].Rows[i]["History"].ToString();
                abc = abc + array[i] + "\n";
            }
            txtHistory.Text = abc;


            ddlmstatus.Text = ds.Tables[0].Rows[0]["ManagerStatus"].ToString();
            btnSubmit.Text = "Update";
        }


        private void MessageAnswered(object sender, uscMsgBox.MsgBoxEventArgs e)
        {
            if (e.Answer == uscMsgBox.enmAnswer.OK)
            {
                Response.Redirect("DistributorAppointmentNewList.aspx");
            }
            else
            {

            }
        }

        private void FillSState()
        {
            DataSet ds = distributorAppointmentNewDataAccess.GetSState();

            if (Common.IsValidDataSet(ds))
            {

                ddlAreaState.DataSource = ds;
                ddlAreaState.DataTextField = "State";
                ddlAreaState.DataValueField = "Region_Code";
                ddlAreaState.DataBind();
            }
            else
            {
                ddlAreaState.DataSource = null;
                ddlAreaState.DataBind();
            }
        }

        private void fillStatus()
        {
            DataSet ds = distributorAppointmentNewDataAccess.GetStatus();
            if (Common.IsValidDataSet(ds))
            {
                ddlStatus.DataSource = ds;
                ddlStatus.DataTextField = "StatusName";
                ddlStatus.DataValueField = "ID";
                ddlStatus.DataBind();
            }
            else
            {
                ddlStatus.DataSource = null;
                ddlStatus.DataBind();
            }
        }

        private void FillReason()
        {
            DataSet ds = distributorAppointmentNewDataAccess.GetReason();
            if (Common.IsValidDataSet(ds))
            {
                ddlReasonforAppointment.DataSource = ds;
                ddlReasonforAppointment.DataTextField = "Reason";
                ddlReasonforAppointment.DataValueField = "ID";
                ddlReasonforAppointment.DataBind();
            }
            else
            {
                ddlReasonforAppointment.DataSource = null;
                ddlReasonforAppointment.DataBind();
            }

        }

        private void FillState()
        {
            DataSet ds = distributorAppointmentNewDataAccess.GetState();

            if (Common.IsValidDataSet(ds))
            {

                ddlState.DataSource = ds;
                ddlState.DataTextField = "State";
                ddlState.DataValueField = "Region_Code";
                ddlState.DataBind();
            }
            else
            {
                ddlState.DataSource = null;
                ddlState.DataBind();
            }
        }

        private void FillBussinessType()
        {

            DataSet ds = distributorAppointmentNewDataAccess.GetBussinessType();
            if (Common.IsValidDataSet(ds))
            {

                ddlOptionId.DataSource = ds;
                ddlOptionId.DataTextField = "BussinessType";
                ddlOptionId.DataValueField = "ID";
                ddlOptionId.DataBind();
            }
            else
            {
                ddlOptionId.DataSource = null;
                ddlOptionId.DataBind();
            }
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillDistrict(ddlState.SelectedValue);
        }

        private void FillDistrict(string RID)
        {
            DataSet ds = distributorAppointmentNewDataAccess.GetDistrict(RID);


            if (Common.IsValidDataSet(ds))
            {
                ddlDistrict.DataSource = ds;
                ddlDistrict.DataTextField = "Name";
                ddlDistrict.DataValueField = "CityCode";
                ddlDistrict.DataBind();
            }
            else
            {
                ddlDistrict.DataSource = null;
                ddlDistrict.DataBind();
            }
            ddlDistrict.Items.Insert(0, "Select");
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            int resultPPR = 0, count = 0;

            DataSet dsGetManager = distributorAppointmentNewDataAccess.GetManagerID(Session["UserID"].ToString());
            distributorAppointmentNewDTO.ManagerID = dsGetManager.Tables[0].Rows[0]["ManagerID"].ToString();

            if (btnSubmit.Text == "Submit")
            {
                
                distributorAppointmentNewDTO.ApplicationName = txtNameOfApplication.Text;
                distributorAppointmentNewDTO.Address = txtAddress.Text;
                distributorAppointmentNewDTO.State = Convert.ToInt32(ddlState.SelectedValue.ToString());
                distributorAppointmentNewDTO.Distinct = Convert.ToInt32(ddlDistrict.SelectedValue.ToString());
                distributorAppointmentNewDTO.Pincode = txtPincode.Text;
                distributorAppointmentNewDTO.Population = txtPopulation.Text;
                distributorAppointmentNewDTO.CustomerUniverse = txtCustomerUniverse.Text;
                distributorAppointmentNewDTO.TelephoneNo = txtTelephoneNo.Text;
                distributorAppointmentNewDTO.MoblieNo = txtMobileNo.Text;
                distributorAppointmentNewDTO.OptionId = Convert.ToInt32(ddlOptionId.SelectedValue.ToString());
                distributorAppointmentNewDTO.ResidentialAddress = txtResidentialAddress.Text;
                distributorAppointmentNewDTO.ShareInFirm = txtShareinFirm.Text;
                distributorAppointmentNewDTO.Age = txtAge.Text;
                try
                {
                    distributorAppointmentNewDTO.Region = Convert.ToInt32(ddlRegion.SelectedValue.ToString());
                }
                catch
                {

                }
                distributorAppointmentNewDTO.AreaState = Convert.ToInt32(ddlAreaState.SelectedValue.ToString());
                distributorAppointmentNewDTO.Town = txtTown.Text;
                distributorAppointmentNewDTO.CompanyDepot = ddlCompanyDepot.SelectedValue.ToString();
                distributorAppointmentNewDTO.CFALocation = txtCFAlocation.Text;
                distributorAppointmentNewDTO.DistanceFromDepot = txtDistanceFromDepot.Text;
                distributorAppointmentNewDTO.ReasonOFAppointment = Convert.ToInt32(ddlReasonforAppointment.SelectedValue.ToString());
                distributorAppointmentNewDTO.RegiFromExistingDistrEnclosed = Convert.ToInt32(ddlResignationFromexdisEnc.SelectedValue.ToString());
                distributorAppointmentNewDTO.NilClaimCertDistibutor = Convert.ToInt32(ddlnilClaim.SelectedValue.ToString());
                distributorAppointmentNewDTO.AdvanceDraft = txtAdvanceDraft.Text;
                distributorAppointmentNewDTO.RTGs = txtRTGs.Text;
                distributorAppointmentNewDTO.AdvancePDCs = txtAdvancePDCs.Text;
                distributorAppointmentNewDTO.RequriedAmount = txtRequiredAmount.Text;
                distributorAppointmentNewDTO.AvaliableAmount = txtAvaliableAmount.Text;
                distributorAppointmentNewDTO.Amountsource = txtSourceAmount.Text;
                distributorAppointmentNewDTO.PersonalAmount = txtPersonalAmount.Text;
                distributorAppointmentNewDTO.Borrowed = txtBorrowed.Text;
                distributorAppointmentNewDTO.OtherSource = txtOtherSource.Text;
                distributorAppointmentNewDTO.Comment = txtComment.Text;
                distributorAppointmentNewDTO.NameofBank = txtNameOfBank.Text;
                distributorAppointmentNewDTO.NameOfAccountHolder = txtNameofAccountHolder.Text;
                distributorAppointmentNewDTO.BankBranch = txtBankBranch.Text;
                distributorAppointmentNewDTO.BankAccountNo = txtBankAcNo.Text;
                distributorAppointmentNewDTO.BankTelNo = txtBankTelephoneNo.Text;
                distributorAppointmentNewDTO.CreditLimits = txtCreaditLimits.Text;
                distributorAppointmentNewDTO.ShopOffice = Convert.ToInt32(ddlShopOffice.SelectedValue.ToString());
                distributorAppointmentNewDTO.ShopOfficeSqFt = txtShopSqFt.Text;
                distributorAppointmentNewDTO.Godown = Convert.ToInt32(ddlGodown.SelectedValue.ToString());
                distributorAppointmentNewDTO.GodownSqFt = txtGodtownSqft.Text;
                distributorAppointmentNewDTO.Vehicle = Convert.ToInt32(ddlVehical.SelectedValue.ToString());
                distributorAppointmentNewDTO.Type = Convert.ToInt32(ddlVehicalType.SelectedValue.ToString());
                distributorAppointmentNewDTO.Number = txtVehicalNumber.Text;
                distributorAppointmentNewDTO.DedicatedSalesman = Convert.ToInt32(ddlDedicatedSalesman.SelectedValue.ToString());
                distributorAppointmentNewDTO.ExpectedTurnOver = txtExpectedTurnover.Text;
                distributorAppointmentNewDTO.Value = txtValue.Text;
                distributorAppointmentNewDTO.Volume = txtVolume.Text;
                distributorAppointmentNewDTO.NameOfCompany = txtNameofCompany.Text;
                distributorAppointmentNewDTO.WhenStarted = txtWhenStarted.Text;
                distributorAppointmentNewDTO.TurnOver = txtTurnover.Text;
                distributorAppointmentNewDTO.IsAnyCriminalProsecution = Convert.ToInt32(ddlCriminalprosecutionDetails.SelectedValue.ToString());
                distributorAppointmentNewDTO.CriminalProsecutionDetails = txtCriminalDetails.Text;
                distributorAppointmentNewDTO.LicensesRegistration = txtLicence.Text;
                distributorAppointmentNewDTO.FSSAICerificate = txtFSSAICertificate.Text;
                distributorAppointmentNewDTO.FirmRegiCerificate = txtxFirmRegistrationCertificate.Text;
                distributorAppointmentNewDTO.IncomeTaxNo = txtIncomeTaxNo.Text;
                distributorAppointmentNewDTO.SalesTaxRegiCerificate = txtSalestaxregCerti.Text;
                distributorAppointmentNewDTO.ShopExtashimentCerificate = txtShopsEstablish.Text;
                distributorAppointmentNewDTO.Terriotory = txtTerritory.Text;
                distributorAppointmentNewDTO.TTown = txtGeneralTown.Text;
                distributorAppointmentNewDTO.Status = Convert.ToInt32(ddlStatus.SelectedValue.ToString());
                distributorAppointmentNewDTO.Proprietor = txtProprietor.Text;
                distributorAppointmentNewDTO.MsName = txtMS.Text;
                distributorAppointmentNewDTO.GeneralAddress = txtGeneralAddress.Text;
                distributorAppointmentNewDTO.UserID = Session["UserID"].ToString();
                distributorAppointmentNewDTO.MComment = txtRecommendationforappointmentComment.Text;

                bool result = distributorAppointmentNewDataAccess.InsertAppointment(distributorAppointmentNewDTO);
                //bool result1 = distributorAppointmentNewDataAccess.InsertManager(distributorAppointmentNewDTO);

                DataSet ds = distributorAppointmentNewDataAccess.GetDistributionID();
                distributorAppointmentNewDTO.DistributionID = ds.Tables[0].Rows[0]["DistributionID"].ToString();


                if (result == true)
                {
                    DistributerAppoID = Convert.ToInt32(ds.Tables[0].Rows[0]["DistributionID"].ToString());
                }
                else
                {
                    uscMsgBox1.AddMessage1("Opps some issue occured!!!", uscMsgBox.enmMessageType.Success, true, "");
                }


                if (Session["SelectedRecords2"] != null)
                {
                    DataTable dtSelectedRecords2 = (DataTable)Session["SelectedRecords2"];
                    for (int f = 0; f < dtSelectedRecords2.Rows.Count; f++)
                    {
                        SqlParameter[] parameterParts = new SqlParameter[6];
                        parameterParts[0] = new SqlParameter("@OptionId", dtSelectedRecords2.Rows[f]["OptionId"].ToString());
                        parameterParts[1] = new SqlParameter("@ResidentialAddress", dtSelectedRecords2.Rows[f]["ResidentialAddress"].ToString());
                        parameterParts[2] = new SqlParameter("@ShareInFirm", dtSelectedRecords2.Rows[f]["ShareInFirm"].ToString());
                        parameterParts[3] = new SqlParameter("@age", dtSelectedRecords2.Rows[f]["Age"].ToString());
                        parameterParts[4] = new SqlParameter("@DistributionID", DistributerAppoID);
                        parameterParts[5] = new SqlParameter("@Operation", "InsertPartner");
                        resultPPR = DBConnection.ExecuteNonQuery("proc_CEMS_Insert_Appointment", parameterParts);
                        if (resultPPR > 0)
                        {
                            count++;
                        }
                    }
                }


                if (Session["SelectedRecords1"] != null)
                {
                    DataTable dtSelectedRecords1 = (DataTable)Session["SelectedRecords1"];
                    for (int f = 0; f < dtSelectedRecords1.Rows.Count; f++)
                    {
                        SqlParameter[] parameterParts = new SqlParameter[5];
                        parameterParts[0] = new SqlParameter("@NameOfCompany", dtSelectedRecords1.Rows[f]["NameOfCompany"].ToString());
                        parameterParts[1] = new SqlParameter("@WhenStarted", dtSelectedRecords1.Rows[f]["WhenStarted"].ToString());
                        parameterParts[2] = new SqlParameter("@TurnOver", dtSelectedRecords1.Rows[f]["TurnOver"].ToString());
                        parameterParts[3] = new SqlParameter("@DistributionID", DistributerAppoID);
                        parameterParts[4] = new SqlParameter("@Operation", "InsertCompany");
                        resultPPR = DBConnection.ExecuteNonQuery("proc_CEMS_Insert_Appointment", parameterParts);
                        if (resultPPR > 0)
                        {
                            count++;
                        }
                    }
                }
                InsertAppointmenthistory(distributorAppointmentNewDTO);

                if (count > 0)
                {
                    Session.Remove("SelectedRecords1");
                    Session.Remove("SelectedRecords2");
                    uscMsgBox1.AddMessage1("Record Saved Successfully ", uscMsgBox.enmMessageType.Success, true, "");
                    count = 0;
                }

            }


            else
            {
                distributorAppointmentNewDTO.DistributionID = hfdisid.Value;
                distributorAppointmentNewDTO.ApplicationName = txtNameOfApplication.Text;
                distributorAppointmentNewDTO.Address = txtAddress.Text;
                distributorAppointmentNewDTO.State = Convert.ToInt32(ddlState.SelectedValue.ToString());
                distributorAppointmentNewDTO.Distinct = Convert.ToInt32(ddlDistrict.SelectedValue.ToString());
                distributorAppointmentNewDTO.Pincode = txtPincode.Text;
                distributorAppointmentNewDTO.Population = txtPopulation.Text;
                distributorAppointmentNewDTO.CustomerUniverse = txtCustomerUniverse.Text;
                distributorAppointmentNewDTO.TelephoneNo = txtTelephoneNo.Text;
                distributorAppointmentNewDTO.MoblieNo = txtMobileNo.Text;
                distributorAppointmentNewDTO.OptionId = Convert.ToInt32(ddlOptionId.SelectedValue.ToString());
                distributorAppointmentNewDTO.ResidentialAddress = txtResidentialAddress.Text;
                distributorAppointmentNewDTO.ShareInFirm = txtShareinFirm.Text;
                distributorAppointmentNewDTO.Age = txtAge.Text;
                try
                {
                    distributorAppointmentNewDTO.Region = Convert.ToInt32(ddlRegion.SelectedValue.ToString());
                }
                catch
                {

                }
                distributorAppointmentNewDTO.AreaState = Convert.ToInt32(ddlAreaState.SelectedValue.ToString());
                distributorAppointmentNewDTO.Town = txtTown.Text;
                distributorAppointmentNewDTO.CompanyDepot = ddlCompanyDepot.SelectedValue.ToString();
                distributorAppointmentNewDTO.CFALocation = txtCFAlocation.Text;
                distributorAppointmentNewDTO.DistanceFromDepot = txtDistanceFromDepot.Text;
                distributorAppointmentNewDTO.ReasonOFAppointment = Convert.ToInt32(ddlReasonforAppointment.SelectedValue.ToString());
                distributorAppointmentNewDTO.RegiFromExistingDistrEnclosed = Convert.ToInt32(ddlResignationFromexdisEnc.SelectedValue.ToString());
                distributorAppointmentNewDTO.NilClaimCertDistibutor = Convert.ToInt32(ddlnilClaim.SelectedValue.ToString());
                distributorAppointmentNewDTO.AdvanceDraft = txtAdvanceDraft.Text;
                distributorAppointmentNewDTO.RTGs = txtRTGs.Text;
                distributorAppointmentNewDTO.AdvancePDCs = txtAdvancePDCs.Text;
                distributorAppointmentNewDTO.RequriedAmount = txtRequiredAmount.Text;
                distributorAppointmentNewDTO.AvaliableAmount = txtAvaliableAmount.Text;
                distributorAppointmentNewDTO.Amountsource = txtSourceAmount.Text;
                distributorAppointmentNewDTO.PersonalAmount = txtPersonalAmount.Text;
                distributorAppointmentNewDTO.Borrowed = txtBorrowed.Text;
                distributorAppointmentNewDTO.OtherSource = txtOtherSource.Text;
                distributorAppointmentNewDTO.Comment = txtComment.Text;
                distributorAppointmentNewDTO.NameofBank = txtNameOfBank.Text;
                distributorAppointmentNewDTO.NameOfAccountHolder = txtNameofAccountHolder.Text;
                distributorAppointmentNewDTO.BankBranch = txtBankBranch.Text;
                distributorAppointmentNewDTO.BankAccountNo = txtBankAcNo.Text;
                distributorAppointmentNewDTO.BankTelNo = txtBankTelephoneNo.Text;
                distributorAppointmentNewDTO.CreditLimits = txtCreaditLimits.Text;
                distributorAppointmentNewDTO.ShopOffice = Convert.ToInt32(ddlShopOffice.SelectedValue.ToString());
                distributorAppointmentNewDTO.ShopOfficeSqFt = txtShopSqFt.Text;
                distributorAppointmentNewDTO.Godown = Convert.ToInt32(ddlGodown.SelectedValue.ToString());
                distributorAppointmentNewDTO.GodownSqFt = txtGodtownSqft.Text;
                distributorAppointmentNewDTO.Vehicle = Convert.ToInt32(ddlVehical.SelectedValue.ToString());
                distributorAppointmentNewDTO.Type = Convert.ToInt32(ddlVehicalType.SelectedValue.ToString());
                distributorAppointmentNewDTO.Number = txtVehicalNumber.Text;
                distributorAppointmentNewDTO.DedicatedSalesman = Convert.ToInt32(ddlDedicatedSalesman.SelectedValue.ToString());
                distributorAppointmentNewDTO.ExpectedTurnOver = txtExpectedTurnover.Text;
                distributorAppointmentNewDTO.Value = txtValue.Text;
                distributorAppointmentNewDTO.Volume = txtVolume.Text;
                distributorAppointmentNewDTO.NameOfCompany = txtNameofCompany.Text;
                distributorAppointmentNewDTO.WhenStarted = txtWhenStarted.Text;
                distributorAppointmentNewDTO.TurnOver = txtTurnover.Text;
                distributorAppointmentNewDTO.IsAnyCriminalProsecution = Convert.ToInt32(ddlCriminalprosecutionDetails.SelectedValue.ToString());
                distributorAppointmentNewDTO.CriminalProsecutionDetails = txtCriminalDetails.Text;
                distributorAppointmentNewDTO.LicensesRegistration = txtLicence.Text;
                distributorAppointmentNewDTO.FSSAICerificate = txtFSSAICertificate.Text;
                distributorAppointmentNewDTO.FirmRegiCerificate = txtxFirmRegistrationCertificate.Text;
                distributorAppointmentNewDTO.IncomeTaxNo = txtIncomeTaxNo.Text;
                distributorAppointmentNewDTO.SalesTaxRegiCerificate = txtSalestaxregCerti.Text;
                distributorAppointmentNewDTO.ShopExtashimentCerificate = txtShopsEstablish.Text;
                distributorAppointmentNewDTO.Terriotory = txtTerritory.Text;
                distributorAppointmentNewDTO.TTown = txtGeneralTown.Text;
                distributorAppointmentNewDTO.Status = Convert.ToInt32(ddlStatus.SelectedValue.ToString());
                distributorAppointmentNewDTO.Proprietor = txtProprietor.Text;
                distributorAppointmentNewDTO.MsName = txtMS.Text;
                distributorAppointmentNewDTO.GeneralAddress = txtGeneralAddress.Text;
                distributorAppointmentNewDTO.UserID = Session["UserID"].ToString();

                distributorAppointmentNewDTO.MComment = txtRecommendationforappointmentComment.Text;
                distributorAppointmentNewDTO.ManagerStatus = Convert.ToInt32(ddlmstatus.SelectedValue.ToString());

                bool result = distributorAppointmentNewDataAccess.UpdatedistributorAppointment(distributorAppointmentNewDTO);


                InsertAppointmenthistory(distributorAppointmentNewDTO);



                if (result == true)
                {

                    uscMsgBox1.AddMessage1("Record Updated Successfully", uscMsgBox.enmMessageType.Success, true, "");

                }
                else
                {
                    uscMsgBox1.AddMessage1("Opps some issue occured!!!", uscMsgBox.enmMessageType.Success, true, "");
                }
            }
        }

        private void InsertAppointmenthistory(DistributorAppointmentNewDTO distributorAppointmentNewDTO)
        {
            bool result1 = distributorAppointmentNewDataAccess.InsertAppointmenthistory(distributorAppointmentNewDTO);
        }

        protected void btnAddDetails_Click(object sender, EventArgs e)
        {
            insertEDItemsToTemp1();
        }

        private void insertEDItemsToTemp1()
        {
            ViewState["OptionId"] = ddlOptionId.SelectedValue + "|";
            ViewState["Option"] = ddlOptionId.SelectedItem.Text + "|";
            ViewState["ResidentialAddress"] = txtResidentialAddress.Text + "|";
            ViewState["ShareInFirm"] = txtShareinFirm.Text + "|";
            ViewState["age"] = txtAge.Text + "|";
            CreateTablePart1();
            clearPartsData1();
        }

        private void CreateTablePart1()
        {
            string[] sa = ViewState["OptionId"].ToString().Split('|');
         
            string[] sb = ViewState["ResidentialAddress"].ToString().Split('|');
            string[] sc = ViewState["ShareInFirm"].ToString().Split('|');
            string[] sd = ViewState["age"].ToString().Split('|');
            string[] se = ViewState["Option"].ToString().Split('|');
            int recordnum = sa.Length;
            int count = 0;
            dtPart = (DataTable)Session["SelectedRecords2"];
            if (dtPart != null)
            {
                count = dtPart.Rows.Count;
            }
            else
            {
                createTableForPart1();
            }
            for (int j = 0; j < recordnum - 1; j++)
            {
                DataRow dr = dtPart.NewRow();
                dr["ID"] = (count + 1).ToString();

                dr["OptionId"] = sa[j].ToString();
                dr["ResidentialAddress"] = sb[j].ToString();
                dr["ShareInFirm"] = sc[j].ToString();
                dr["age"] = sd[j].ToString();
                dr["Option"] = se[j].ToString();
                dtPart.Rows.Add(dr);
            }
            Session["SelectedRecords2"] = dtPart;
            gvTempAddGrid1.DataSource = dtPart;
            gvTempAddGrid1.DataBind();
            if (gvTempAddGrid1.Rows.Count <= 0)
            {
                dtPart = null;
                Session["SelectedRecords2"] = null;
                gvTempAddGrid1.DataSource = null;
                gvTempAddGrid1.DataBind();

            }
        }
        private DataTable createTableForPart1()
        {
            dtPart = new DataTable();
            dtPart.Columns.Add("ID");
            dtPart.Columns.Add("OptionId");
            dtPart.Columns.Add("ResidentialAddress");
            dtPart.Columns.Add("ShareInFirm");
            dtPart.Columns.Add("Age");
            dtPart.Columns.Add("Option");
            dtPart.AcceptChanges();
            return dtPart;
        }


        private void clearPartsData1()
        {
            ViewState["OptionId"] = null;
            ViewState["ResidentialAddress"] = null;
            ViewState["ShareInFirm"] = null;
            ViewState["Age"] = null;
        }

        protected void txtCreationDate_Load(object sender, EventArgs e)
        {
            txtCreationDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
        }

        protected void btnCompanyAdd_Click(object sender, EventArgs e)
        {
            insertEDItemsToTemp();
        }

        private void insertEDItemsToTemp()
        {
            ViewState["NameOfCompany"] = txtNameofCompany.Text + "|";
            ViewState["WhenStarted"] = txtWhenStarted.Text + "|";
            ViewState["TurnOver"] = txtTurnover.Text + "|";
            CreateTablePart();
            clearPartsData();

        }

        private void CreateTablePart()
        {
            string[] sa = ViewState["NameOfCompany"].ToString().Split('|');
            string[] sb = ViewState["WhenStarted"].ToString().Split('|');
            string[] sc = ViewState["TurnOver"].ToString().Split('|');
            int recordnum = sa.Length;
            int count = 0;
            dtPart = (DataTable)Session["SelectedRecords1"];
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

                dr["NameOfCompany"] = sa[j].ToString();
                dr["WhenStarted"] = sb[j].ToString();
                dr["TurnOver"] = sc[j].ToString();
                dtPart.Rows.Add(dr);
            }
            Session["SelectedRecords1"] = dtPart;
            gvTempAddGrid.DataSource = dtPart;
            gvTempAddGrid.DataBind();
            if (gvTempAddGrid.Rows.Count <= 0)
            {
                dtPart = null;
                Session["SelectedRecords1"] = null;
                gvTempAddGrid.DataSource = null;
                gvTempAddGrid.DataBind();

            }
        }

        private DataTable createTableForPart()
        {
            dtPart = new DataTable();
            dtPart.Columns.Add("ID");
            dtPart.Columns.Add("NameOfCompany");
            dtPart.Columns.Add("WhenStarted");
            dtPart.Columns.Add("TurnOver");
            dtPart.AcceptChanges();
            return dtPart;
        }


        private void clearPartsData()
        {
            ViewState["NameOfCompany"] = null;
            ViewState["WhenStarted"] = null;
            ViewState["TurnOver"] = null;
        }

        protected void lnkDelete_Click(object sender, EventArgs e)
        {
            LinkButton ctrl = (LinkButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            var id = gvTempAddGrid1.DataKeys[grdvw.RowIndex].Value;
            //two things
            //remove from session
            DataTable dt = (DataTable)Session["SelectedRecords2"];
            DataView dv = new DataView(dt);
            dv.RowFilter = "ID<>'" + id + "'";
            DataTable dtNew = dv.ToTable();
            Session["SelectedRecords2"] = dtNew;
            Bind(dtNew);
        }

        private void Bind(DataTable dt)
        {
            gvTempAddGrid1.DataSource = dt;
            gvTempAddGrid1.DataBind();
        }

        protected void lnkDelete_Click1(object sender, EventArgs e)
        {
            LinkButton ctrl = (LinkButton)sender;
            GridViewRow grdvw = (GridViewRow)ctrl.Parent.Parent;
            var id = gvTempAddGrid.DataKeys[grdvw.RowIndex].Value;
            //two things
            //remove from session
            DataTable dt = (DataTable)Session["SelectedRecords1"];
            DataView dv = new DataView(dt);
            dv.RowFilter = "ID<>'" + id + "'";
            DataTable dtNew = dv.ToTable();
            Session["SelectedRecords1"] = dtNew;
            Bind1(dtNew);
        }

        private void Bind1(DataTable dt)
        {
            gvTempAddGrid.DataSource = dt;
            gvTempAddGrid.DataBind();
        }

        protected void txtCreationDdate_Load(object sender, EventArgs e)
        {
            txtCreationDdate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
        }
    }
}



