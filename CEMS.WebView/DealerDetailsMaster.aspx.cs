using CEMS.Utility.DataAccessUtility;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.IPresenter;
using CEMS.DTO;
using CEMS.Presenter.Resolver;
using CEMS.WebView.ViewModel;
using System.Web.Services;
using System.Configuration;
using CEMS.DataAccess;
using System.Data.SqlClient;
using System.Collections.Generic;
using CEMS.WebView.UserControls;
using System.Text;

namespace CEMS.WebView
{
    public partial class DealerDetailsMaster : System.Web.UI.Page
    {
        DealerDetailsMasterDataAccess dealerDetailsMasterDataAccess = new DealerDetailsMasterDataAccess();
        DealerMaster2DTO dealerMaster2DTO = new DealerMaster2DTO();
        //public static int DealerID;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {

                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Dealer Master";
                Session["DealerID"] = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();
                int DealerID = Convert.ToInt32(Session["DealerID"].ToString());
                if (Request.QueryString["id"] != null)
                {
                    SetData();
                    var customerId = Request.QueryString["id"];
                    byte[] data = Convert.FromBase64String(customerId);
                    string decodedString = Encoding.UTF8.GetString(data);
                    txtDealerId.Text = decodedString;

                    if (Convert.ToInt32(decodedString) > 0)

                        SetDealerData(Convert.ToInt32(decodedString));

                    ddlCurrency.SelectedValue = "36";
                }


                if (Request.QueryString["CommandType"] == "View")
                {

                    var customerId = Request.QueryString["id"];
                    byte[] data = Convert.FromBase64String(customerId);
                    string decodedString = Encoding.UTF8.GetString(data);

                    //var customerId = Convert.ToInt32(Request.QueryString["id"]);
                    txtDealerId.Text = decodedString;
                    btnSubmit.Visible = false;
                    txtDealerName.Enabled = false;
                    ddlSalesOrganisation.Enabled = false;
                    ddlDistributionChannel.Enabled = false;
                    //txtDivision.Enabled = false;
                    //txtAccountGroup.Enabled = false;
                    txtSearchTerm.Enabled = false;
                    txtStreet2.Enabled = false;
                    txtStreet3.Enabled = false;
                    txtStreet4.Enabled = false;
                    txtStreet5.Enabled = false;
                    txtPostalCode.Enabled = false;
                    ddlCity.Enabled = false;
                    ddlCountry.Enabled = false;
                    txtRegionStateCode.Enabled = false;
                    ddlStateName.Enabled = false;
                    ddlTermofPayment.Enabled = false;
                    txtSalesOffice.Enabled = false;
                    txtABCclass.Enabled = false;
                    ddlCurrency.Enabled = false;

                    ddlPriceGroup.Enabled = false;
                    //txtCuPrProc.Enabled = false;
                    ddlPriceGroup.Enabled = false;
                    ddlCustomerGroup.Enabled = false;
                    ddlIncoterms1.Enabled = false;
                    //ddlIncoterms2.Enabled = false;
                    // txtAcAssgnGrp.Enabled = false;
                    // txtTaxClass.Enabled = false;
                    ddlSE_SEE.Enabled = false;
                    ddlASM.Enabled = false;
                    ddlRSM.Enabled = false;
                    ddlZSM.Enabled = false;
                    ddlChef.Enabled = false;
                    ddlManiAM.Enabled = false;
                    ddlConsigneeCategory.Enabled = false;
                    //Commneted For GST
                    //txtECCNo.Enabled = false;
                    //txtExciseRegNo.Enabled = false;
                    //txtExciserange.Enabled = false;
                    //txtExcisedivision.Enabled = false;
                    //txtExciseCommissionerate.Enabled = false;
                    //txtExciseIndicator.Enabled = false;
                    //txtCSTNumber.Enabled = false;
                    //txtVATNumberLST.Enabled = false;
                    txtPermanentaccntNo.Enabled = false;
                    txtPANReferenceNo.Enabled = false;
                    ddlCountry1.Enabled = false;
                    txtBankkey.Enabled = false;
                    txtBankACNo.Enabled = false;
                    txtStreetName.Enabled = false;
                    txtCity1.Enabled = false;
                    txtBankBranch.Enabled = false;
                    txtMICR.Enabled = false;
                    txtIFSC.Enabled = false;
                    txtBatch_ExpiryPrint.Enabled = false;
                    txtPermanentAcNo.Enabled = false;
                    txtPanNo.Enabled = false;
                    txtFSSAILicense.Enabled = false;
                    txtValidfrom.Enabled = false;
                    txtValidto.Enabled = false;
                    txtServiceTaxRegnNo.Enabled = false;
                    txtDSAPCode.Enabled = false;
                    ddlCForm.Enabled = false;
                    txtEmail.Enabled = false;
                    txtCashLimit.Enabled = false;
                    //txtName.Enabled = false;
                    //txtDesignation.Enabled = false;
                    //txtContactNumberLandline.Enabled = false;
                    //txtContactNumberMobile.Enabled = false;

                }

            }


        }


        private void SetData()
        {
            FillCountryDD(ddlCountry);
            FillCountryDD(ddlCountry1);

            FillStateNameDD();
            FillIncoterms1();
            //FillIncoterms2();
            FillPriceGroup();
            FillTermsOfPayment();
            FillSalesOragnisation();
            FillDistributionChannel();
            FillCustomerGroup();
            FillCurrency();
            FillSEandSEE();
            FillASM();
            FillZSM();
            FillRSM();
            FillMainAccountManager();
            FillChef();

            fillConsignee();

        }
        private void fillConsignee()
        {
            DataSet ds = dealerDetailsMasterDataAccess.GetConsignee();
            if (Common.IsValidDataSet(ds))
            {
                ddlConsigneeCategory.DataSource = ds;
                ddlConsigneeCategory.DataValueField = "Id";
                ddlConsigneeCategory.DataTextField = "ConsigneeCategory";
                ddlConsigneeCategory.DataBind();
            }
            else
            {
                ddlConsigneeCategory.DataSource = null;
                ddlConsigneeCategory.DataBind();
            }

        }
        private void FillCountryDD(DropDownList ddl)
        {

            DataSet ds = dealerDetailsMasterDataAccess.GetCountries();

            if (Common.IsValidDataSet(ds))
            {
                ddl.DataSource = ds;
                ddl.DataValueField = "CountryID";
                ddl.DataTextField = "Country";
                ddl.DataBind();
            }
            else
            {
                ddl.DataSource = null;
                ddl.DataBind();
            }
            //ddl.SelectedValue = "0";
            // ddl.Items.Insert(0, "Select");

        }
        private void FillStateNameDD()
        {

            DataSet ds = dealerDetailsMasterDataAccess.GetStateName();
            if (Common.IsValidDataSet(ds))
            {
                ddlStateName.DataSource = ds;
                ddlStateName.DataTextField = "State";
                ddlStateName.DataValueField = "Region_Code";
                ddlStateName.DataBind();
            }
            else
            {
                ddlStateName.DataSource = null;
                ddlStateName.DataBind();
            }


        }
        private void FillTermsOfPayment()
        {

            DataSet ds = dealerDetailsMasterDataAccess.GetTermsOfPayment();
            if (Common.IsValidDataSet(ds))
            {
                ddlTermofPayment.DataSource = ds;
                ddlTermofPayment.DataTextField = "PaymentTerm";
                ddlTermofPayment.DataValueField = "PTID";
                ddlTermofPayment.DataBind();
            }
            else
            {
                ddlTermofPayment.DataSource = null;
                ddlTermofPayment.DataBind();
            }


        }
        private void FillIncoterms1()
        {

            DataSet dsvendor = dealerDetailsMasterDataAccess.GetIncoterms();
            if (Common.IsValidDataSet(dsvendor))
            {
                ddlIncoterms1.DataSource = dsvendor;
                ddlIncoterms1.DataTextField = "IncoTerm";
                ddlIncoterms1.DataValueField = "IncoID";
                ddlIncoterms1.DataBind();
            }
            else
            {
                ddlIncoterms1.DataSource = null;
                ddlIncoterms1.DataBind();
            }



        }
        private void FillPriceGroup()
        {

            DataSet dsvendor = dealerDetailsMasterDataAccess.GetPriceGroup();
            if (Common.IsValidDataSet(dsvendor))
            {
                ddlPriceGroup.DataSource = dsvendor;
                ddlPriceGroup.DataTextField = "Description";
                ddlPriceGroup.DataValueField = "PriceGroup";
                ddlPriceGroup.DataBind();
            }
            else
            {
                ddlPriceGroup.DataSource = null;
                ddlPriceGroup.DataBind();
            }


        }


        private void FillSalesOragnisation()
        {

            DataSet dsvendor = dealerDetailsMasterDataAccess.GetSalesOrganisation();
            if (Common.IsValidDataSet(dsvendor))
            {
                ddlSalesOrganisation.DataSource = dsvendor;
                ddlSalesOrganisation.DataTextField = "Description";
                ddlSalesOrganisation.DataValueField = "SalesOrganisationID";
                ddlSalesOrganisation.DataBind();
            }
            else
            {
                ddlSalesOrganisation.DataSource = null;
                ddlSalesOrganisation.DataBind();
            }



        }



        private void FillDistributionChannel()
        {

            DataSet dsvendor = dealerDetailsMasterDataAccess.GetDistributionChannel();
            if (Common.IsValidDataSet(dsvendor))
            {
                ddlDistributionChannel.DataSource = dsvendor;
                ddlDistributionChannel.DataTextField = "Description";
                ddlDistributionChannel.DataValueField = "DistributionChannelID";
                ddlDistributionChannel.DataBind();
            }
            else
            {
                ddlDistributionChannel.DataSource = null;
                ddlDistributionChannel.DataBind();
            }



        }


        private void FillCustomerGroup()
        {

            DataSet dsvendor = dealerDetailsMasterDataAccess.GetCustomerGroupName();
            if (Common.IsValidDataSet(dsvendor))
            {
                ddlCustomerGroup.DataSource = dsvendor;
                ddlCustomerGroup.DataTextField = "CustomerGroupName";
                ddlCustomerGroup.DataValueField = "CustomerGroupID";
                ddlCustomerGroup.DataBind();
            }
            else
            {
                ddlCustomerGroup.DataSource = null;
                ddlCustomerGroup.DataBind();
            }



        }


        private void FillCurrency()
        {

            DataSet dsvendor = dealerDetailsMasterDataAccess.GetCurrency();
            if (Common.IsValidDataSet(dsvendor))
            {
                ddlCurrency.DataSource = dsvendor;
                ddlCurrency.DataTextField = "Currency";
                ddlCurrency.DataValueField = "CurrencyID";
                ddlCurrency.DataBind();
            }
            else
            {
                ddlCurrency.DataSource = null;
                ddlCurrency.DataBind();
            }



        }

        private void FillSEandSEE()
        {

            DataSet dsvendor = dealerDetailsMasterDataAccess.GetSEandSEE();
            if (Common.IsValidDataSet(dsvendor))
            {
                ddlSE_SEE.DataSource = dsvendor;
                ddlSE_SEE.DataTextField = "Name";
                ddlSE_SEE.DataValueField = "UserID";
                ddlSE_SEE.DataBind();
            }
            else
            {
                ddlSE_SEE.DataSource = null;
                ddlSE_SEE.DataBind();
            }



        }

        private void FillASM()
        {

            DataSet dsvendor = dealerDetailsMasterDataAccess.GetASM();
            if (Common.IsValidDataSet(dsvendor))
            {
                ddlASM.DataSource = dsvendor;
                ddlASM.DataTextField = "Name";
                ddlASM.DataValueField = "UserID";
                ddlASM.DataBind();
            }
            else
            {
                ddlASM.DataSource = null;
                ddlASM.DataBind();
            }

        }

        private void FillZSM()
        {

            DataSet dsvendor = dealerDetailsMasterDataAccess.GetZSM();
            if (Common.IsValidDataSet(dsvendor))
            {
                ddlZSM.DataSource = dsvendor;
                ddlZSM.DataTextField = "Name";
                ddlZSM.DataValueField = "UserID";
                ddlZSM.DataBind();
            }
            else
            {
                ddlZSM.DataSource = null;
                ddlZSM.DataBind();
            }



        }

        private void FillRSM()
        {

            DataSet dsvendor = dealerDetailsMasterDataAccess.GetRSM();
            if (Common.IsValidDataSet(dsvendor))
            {
                ddlRSM.DataSource = dsvendor;
                ddlRSM.DataTextField = "Name";
                ddlRSM.DataValueField = "UserID";
                ddlRSM.DataBind();
            }
            else
            {
                ddlRSM.DataSource = null;
                ddlRSM.DataBind();
            }



        }


        private void FillMainAccountManager()
        {

            DataSet dsvendor = dealerDetailsMasterDataAccess.GetMainAccountManager();
            if (Common.IsValidDataSet(dsvendor))
            {
                ddlManiAM.DataSource = dsvendor;
                ddlManiAM.DataTextField = "Name";
                ddlManiAM.DataValueField = "UserID";
                ddlManiAM.DataBind();
            }
            else
            {
                ddlManiAM.DataSource = null;
                ddlManiAM.DataBind();
            }



        }


        private void FillChef()
        {

            DataSet dsvendor = dealerDetailsMasterDataAccess.GetChef();
            if (Common.IsValidDataSet(dsvendor))
            {
                ddlChef.DataSource = dsvendor;
                ddlChef.DataTextField = "Name";
                ddlChef.DataValueField = "UserID";
                ddlChef.DataBind();
            }
            else
            {
                ddlChef.DataSource = null;
                ddlChef.DataBind();
            }



        }


        //private void FillIncoterms2()
        //{

        //    DataSet dsvendor = dealerDetailsMasterDataAccess.GetIncoterms();
        //    if (Common.IsValidDataSet(dsvendor))
        //    {
        //        ddlIncoterms2.DataSource = dsvendor;
        //        ddlIncoterms2.DataTextField = "IncoTerm";
        //        ddlIncoterms2.DataValueField = "IncoID";
        //        ddlIncoterms2.DataBind();
        //    }
        //    else
        //    {
        //        ddlIncoterms2.DataSource = null;
        //        ddlIncoterms2.DataBind();
        //    }

        //    ddlIncoterms2.Items.Insert(0, new ListItem("Select Incoterms", "0"));

        //}
        private void ClearData()
        {
            txtDealerName.Text = "";
            ddlSalesOrganisation.SelectedIndex = -1;
            ddlDistributionChannel.SelectedIndex = -1;
            //txtDivision.Text = "";
            //txtAccountGroup.Text = "";
            txtSearchTerm.Text = "";
            txtStreet2.Text = "";
            txtStreet3.Text = "";
            txtStreet4.Text = "";
            txtStreet5.Text = "";
            txtPostalCode.Text = "";
            ddlCity.SelectedIndex = -1;
            ddlCountry.SelectedIndex = -1;
            txtRegionStateCode.Text = "";
            ddlStateName.SelectedIndex = -1;
            ddlTermofPayment.SelectedIndex = -1;
            txtSalesOffice.Text = "";
            txtABCclass.Text = "";
            // ddlCurrency.Text = "";
            ddlCurrency.SelectedIndex = -1;
            //txtPriceGroup.Text = "";
            ddlPriceGroup.SelectedIndex = -1;
            //txtCuPrProc.Text = "";
            ddlPriceGroup.SelectedIndex = -1;
            //txtMAXnoofparDelivery.Text = "";
            ddlCustomerGroup.SelectedIndex = -1;
            ddlIncoterms1.SelectedIndex = -1;
            //ddlIncoterms2.SelectedIndex = -1;
            //txtAcAssgnGrp.Text = "";
            //txtTaxClass.Text = "";
            ddlSE_SEE.SelectedIndex = -1;
            ddlASM.SelectedIndex = -1;
            ddlRSM.SelectedIndex = -1;
            ddlZSM.SelectedIndex = -1;
            ddlChef.SelectedIndex = -1;
            ddlManiAM.SelectedIndex = -1;
            ddlConsigneeCategory.SelectedIndex = -1;
            //Commneted For GST
            //txtECCNo.Text = "";
            //txtExciseRegNo.Text = "";
            //txtExciserange.Text = "";
            //txtExcisedivision.Text = "";
            //txtExciseCommissionerate.Text = "";
            //txtExciseIndicator.Text = "";
            //txtCSTNumber.Text = "";
           // txtVATNumberLST.Text = "";
            txtPermanentaccntNo.Text = "";
            txtPANReferenceNo.Text = "";
            ddlCountry1.SelectedIndex = -1;
            ddlCForm.SelectedIndex = -1;
            txtBankkey.Text = "";
            txtBankACNo.Text = "";
            txtStreetName.Text = "";
            txtCity1.Text = "";
            txtBankBranch.Text = "";
            txtMICR.Text = "";
            txtIFSC.Text = "";
            txtBatch_ExpiryPrint.Text = "";
            txtPermanentAcNo.Text = "";
            txtPanNo.Text = "";
            txtFSSAILicense.Text = "";
            txtValidfrom.Text = "";
            txtValidto.Text = "";
            txtServiceTaxRegnNo.Text = "";
            txtDSAPCode.Text = "";
            //txtName.Text = "";
            //txtDesignation.Text = "";
            // txtContactNumberLandline.Text = "";
            //txtContactNumberMobile.Text = "";
        }
        protected void ddlStateName_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillCity(ddlStateName.SelectedValue.ToString());
        }
        private void SaveDealer()
        {





            dealerMaster2DTO.DealerID = txtDealerId.Text;
            if (txtDealerName.Text == null)
            {
                rfvName.Text = "*";
            }
            else
            {
                dealerMaster2DTO.DealerName = txtDealerName.Text;
            }
            if (ddlSalesOrganisation.SelectedValue == null)
            {
                rfvSalesOrganization.Text = "*";
            }
            else
            {
                dealerMaster2DTO.SalesOrganization = ddlSalesOrganisation.SelectedValue;
            }

            if (ddlDistributionChannel.SelectedValue == null)
            {
                rfvDistributorChannel.Text = "*";
            }
            else
            {
                dealerMaster2DTO.DistributorChannel = ddlDistributionChannel.SelectedValue; ;
            }

            //dealerMaster2DTO.Division = txtDivision.Text;

            //if (txtAccountGroup.Text == null)
            //{
            //    rfvAccountGroup.Text = "*";
            //}
            //else
            //{
            //    dealerMaster2DTO.AccountGroup = txtAccountGroup.Text;
            //}

            if (txtSearchTerm.Text == null)
            {
                rfvSearchTerm.Text = "*";
            }
            else
            {
                dealerMaster2DTO.SearchTerm = txtSearchTerm.Text;
            }

            dealerMaster2DTO.Street2 = txtStreet2.Text;

            if (txtStreet3.Text == null)
            {
                rfvStreet3.Text = "*";
            }
            else
            {
                dealerMaster2DTO.Street3 = txtStreet3.Text;
            }

            if (txtStreet4.Text == null)
            {
                rfvStreet4.Text = "*";
            }
            else
            {
                dealerMaster2DTO.Street4 = txtStreet4.Text;
            }

            dealerMaster2DTO.Street5 = txtStreet5.Text;

            if (txtPostalCode.Text == null)
            {
                rfvPostalCode.Text = "*";
            }
            else
            {
                dealerMaster2DTO.PostalCode = txtPostalCode.Text;
            }

            if (ddlCity.SelectedValue != null && ddlCity.SelectedValue != "0")
            {
                dealerMaster2DTO.DealerCity = ddlCity.SelectedValue.ToString();
            }
            else
            {
                ddlCity.SelectedValue = "0";
            }
            if (ddlCountry.SelectedValue != null && ddlCountry.SelectedValue != "0")
            {
                dealerMaster2DTO.CountryID = Convert.ToInt32(ddlCountry.SelectedValue.ToString());
            }
            else
            {
                ddlCountry.SelectedValue = "0";
            }
            if (txtRegionStateCode.Text == null)
            {
                rfvRegionState.Text = "*";
            }
            else
            {
                dealerMaster2DTO.RegionStateCode = txtRegionStateCode.Text;
            }
            if (ddlStateName.SelectedValue != null && ddlStateName.SelectedValue != "0")
            {
                dealerMaster2DTO.RegionStateID = ddlStateName.SelectedValue.ToString();
            }
            else
            {
                ddlStateName.SelectedValue = "0";
            }


            if (ddlTermofPayment.SelectedValue != null && ddlTermofPayment.SelectedValue != "0")
            {
                dealerMaster2DTO.TermOfPayment = ddlTermofPayment.SelectedValue.ToString();
            }
            else
            {
                ddlTermofPayment.SelectedValue = "0";
            }
            //     dealerMaster2DTO.TermOfPayment = txtTermsofPayment.Text;
            dealerMaster2DTO.SalesOffice = txtSalesOffice.Text;
            dealerMaster2DTO.ABCclass = txtABCclass.Text;

            // dealerMaster2DTO.Currency = txtCurrency.Text;

            if (ddlCurrency.SelectedValue != null && ddlCurrency.SelectedValue != "0")
            {
                dealerMaster2DTO.Currency = ddlCurrency.SelectedValue.ToString();
            }
            else
            {
                ddlCurrency.SelectedValue = "0";
            }


            //dealermaster2DTO.PriceGroup = txtPriceGroup.Text;
            if (ddlPriceGroup.SelectedValue != null && ddlPriceGroup.SelectedValue != "0")
            {
                dealerMaster2DTO.PriceGroup = ddlPriceGroup.SelectedValue.ToString();
            }
            else
            {
                ddlPriceGroup.SelectedValue = "0";
            }
            // dealerMaster2DTO.CuPrProc = txtCuPrProc.Text;

            //  dealerMaster2DTO.PriceList = txtPriceListGroup.Text;

            if (ddlPriceGroup.SelectedValue != null && ddlPriceGroup.SelectedValue != "0")
            {
                dealerMaster2DTO.PriceList = ddlPriceGroup.SelectedValue.ToString();
            }
            else
            {
                ddlPriceGroup.SelectedValue = "0";
            }



            // dealerMaster2DTO.MaxNoOfParDelivery = txtMAXnoofparDelivery.Text;

            if (ddlCustomerGroup.SelectedValue != null && ddlCustomerGroup.SelectedValue != "0")
            {
                dealerMaster2DTO.MaxNoOfParDelivery = ddlCustomerGroup.SelectedValue.ToString();
            }
            else
            {
                ddlCustomerGroup.SelectedValue = "0";
            }

            if (ddlIncoterms1.SelectedValue != null && ddlIncoterms1.SelectedValue != "0")
            {
                dealerMaster2DTO.Incoterms1ID = Convert.ToInt32(ddlIncoterms1.SelectedValue.ToString());
            }
            else
            {
                ddlIncoterms1.SelectedValue = "0";
            }

            //if (ddlIncoterms2.SelectedValue != null && ddlIncoterms2.SelectedValue != "0")
            //{
            //    dealerMaster2DTO.Incoterms2ID = Convert.ToInt32(ddlIncoterms2.SelectedValue.ToString());
            //}
            //else
            //{
            //    ddlIncoterms2.SelectedValue = "0";
            //}


            // dealerMaster2DTO.AcAssgnGrp = txtAcAssgnGrp.Text;
            // dealerMaster2DTO.TaxClass = txtTaxClass.Text;

            //dealerMaster2DTO.SE_OR_SSE = hfUserID1.Value;
            //dealerMaster2DTO.ASM = hfUserID2.Value;
            //dealerMaster2DTO.RSM = hfUserID3.Value;
            //dealerMaster2DTO.ZSM = hfUserID4.Value;
            //dealerMaster2DTO.Chef = hfUserID5.Value;
            //dealerMaster2DTO.MainAmountManager = hfUserID6.Value;



            if (ddlSE_SEE.SelectedValue != null && ddlSE_SEE.SelectedValue != "0")
            {
                dealerMaster2DTO.SE_OR_SSE = ddlSE_SEE.SelectedValue.ToString();
            }
            else
            {
                ddlSE_SEE.SelectedValue = "0";
            }


            if (ddlASM.SelectedValue != null && ddlASM.SelectedValue != "0")
            {
                dealerMaster2DTO.ASM = ddlASM.SelectedValue.ToString();
            }
            else
            {
                ddlASM.SelectedValue = "0";
            }



            if (ddlRSM.SelectedValue != null && ddlRSM.SelectedValue != "0")
            {
                dealerMaster2DTO.RSM = ddlRSM.SelectedValue.ToString();
            }
            else
            {
                ddlRSM.SelectedValue = "0";
            }


            if (ddlZSM.SelectedValue != null && ddlZSM.SelectedValue != "0")
            {
                dealerMaster2DTO.ZSM = ddlZSM.SelectedValue.ToString();
            }
            else
            {
                ddlZSM.SelectedValue = "0";
            }


            if (ddlChef.SelectedValue != null && ddlChef.SelectedValue != "0")
            {
                dealerMaster2DTO.Chef = ddlChef.SelectedValue.ToString();
            }
            else
            {
                ddlChef.SelectedValue = "0";
            }


            if (ddlManiAM.SelectedValue != null && ddlManiAM.SelectedValue != "0")
            {
                dealerMaster2DTO.MainAmountManager = ddlManiAM.SelectedValue.ToString();
            }
            else
            {
                ddlManiAM.SelectedValue = "0";
            }
            //Commneted For GST

            //dealerMaster2DTO.ECC_No = txtECCNo.Text;
            //dealerMaster2DTO.ExciseRegNo = txtExciseRegNo.Text;
            //dealerMaster2DTO.ExciseRange = txtExciserange.Text;
            //dealerMaster2DTO.ExciseDivision = txtExcisedivision.Text;
            //dealerMaster2DTO.ExciseCommissionerate = txtExciseCommissionerate.Text;
            //dealerMaster2DTO.ExciseIndicator = txtExciseIndicator.Text;
            //if (txtCSTNumber.Text == null)
            //{
            //    rfvCstNumber.Text = "*";
            //}
            //else
            //{
            //    dealerMaster2DTO.CSTNumber = txtCSTNumber.Text;
            //}
            // dealerMaster2DTO.VATNumberORLST = txtVATNumberLST.Text;
            dealerMaster2DTO.IsSEZCustomer = ddlIsSEZ.SelectedValue == "0" ? false : true;
            dealerMaster2DTO.GSTRegistered = ddlIsGST.SelectedValue == "0" ? false : true;
            dealerMaster2DTO.GSTN = txtGSTIN.Text.ToString();

            if (ddlConsigneeCategory.SelectedIndex <= 0)
            {
                rfvConsigneeCategory.Text = "*";
            }
            else
            {
                dealerMaster2DTO.ConsigneeCategory = ddlConsigneeCategory.SelectedValue;
            }

          
            if (txtPermanentaccntNo.Text == null)
            {
                rfvPermanentAcno.Text = "*";
            }
            else
            {
                dealerMaster2DTO.PermanentAccntNo = txtPermanentaccntNo.Text;
            }

            dealerMaster2DTO.PANReferenceNo = txtPANReferenceNo.Text;

            if (ddlCountry1.SelectedValue != null && ddlCountry1.SelectedValue != "0")
            {
                dealerMaster2DTO.BankCountryID = Convert.ToInt32(ddlCountry1.SelectedValue.ToString());

            }
            else
            {
                ddlCountry1.SelectedValue = "0";
            }

            if (ddlCForm.SelectedValue != null && ddlCForm.SelectedValue != "0")
            {
                dealerMaster2DTO.CForm = ddlCForm.SelectedValue.ToString();

            }
            else
            {
                ddlCForm.SelectedValue = "0";
            }

            dealerMaster2DTO.BankKey = txtBankkey.Text;
            dealerMaster2DTO.BankAcNo = txtBankACNo.Text;
            dealerMaster2DTO.StreetName = txtStreetName.Text;
            dealerMaster2DTO.BankCity = txtCity1.Text;
            dealerMaster2DTO.BankBranch = txtBankBranch.Text;
            dealerMaster2DTO.MICR = txtMICR.Text;
            dealerMaster2DTO.IFSC = txtIFSC.Text;
            dealerMaster2DTO.BatchANDExpiryPrint = txtBatch_ExpiryPrint.Text;
            dealerMaster2DTO.PermanentAcNo = txtPermanentAcNo.Text;
            dealerMaster2DTO.BankPANReferencesNo = txtPanNo.Text;


            if (txtFSSAILicense.Text == null)
            {
                rfvFSSI.Text = "*";
            }
            else
            {
                dealerMaster2DTO.FSSAILicense = txtFSSAILicense.Text;
            }

            if (txtValidfrom.Text == null)
            {
                rfvValidfrom.Text = "*";
            }
            else
            {
                dealerMaster2DTO.ValidFrom = txtValidfrom.Text;
            }

            if (txtValidto.Text == null)
            {
                rfvValidto.Text = "*";
            }
            else
            {
                dealerMaster2DTO.ValidTo = txtValidto.Text;
            }

            dealerMaster2DTO.ServiceTaxRegNo = txtServiceTaxRegnNo.Text;
            dealerMaster2DTO.DSAPCode = txtDSAPCode.Text;
            dealerMaster2DTO.TinNumber = txtTinNumber.Text;
            dealerMaster2DTO.CashLimit = txtCashLimit.Text;
            dealerMaster2DTO.Email = txtEmail.Text;


         
            int result = 0;
            if (Convert.ToInt32(txtDealerId.Text) > 0)
            {
                //update
                dealerMaster2DTO.DealerID = txtDealerId.Text;
                result = dealerDetailsMasterDataAccess.UpdateDealer(dealerMaster2DTO);
                if (result == 1)
                {



                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Updated. Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Updated. Successfully!!!", uscMsgBox.enmMessageType.Success);
                }
                else
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                }

                Response.Redirect("DealerList.aspx");
            }
            else
            {
                //insert
                DataSet result1 = dealerDetailsMasterDataAccess.InsertDealer(dealerMaster2DTO);
                txtDealerId.Text = result1.Tables[0].Rows[0]["DealerID"].ToString();

                if (Convert.ToInt32(txtDealerId.Text) > 0)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                    uscMsgBox1.AddMessage("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success);


                }
                else
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                    uscMsgBox1.AddMessage("Oops some error occured!!!", uscMsgBox.enmMessageType.Error);
                }

                Response.Redirect("DealerList.aspx");
            }
            //Response.Redirect("DealerList.aspx");
        }


        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SaveDealer();
            ClearData();

        }


        private void FillData(int id)
        {
            DataSet ds = dealerDetailsMasterDataAccess.GetContactDetails(id);
            if (Common.IsValidDataSet(ds))
            {
                gvDealerCP.DataSource = ds;
                gvDealerCP.DataBind();

            }
            else
            {
                gvDealerCP.DataSource = null;
                gvDealerCP.DataBind();
            }
        }


        private void FillCity(string p)
        {

            DataSet ds1 = new DataSet();
            dealerMaster2DTO.p = Convert.ToInt32(p);
            ds1 = dealerDetailsMasterDataAccess.FillCity(dealerMaster2DTO);
            ddlCity.DataSource = ds1.Tables[0];

            txtRegionStateCode.Text = Convert.ToInt32(ds1.Tables[0].Rows[0]["CityCode"]).ToString();
            ddlCity.DataTextField = "Name";
            ddlCity.DataValueField = "CityCode";
            ddlCity.DataBind();

            //txtRegionStateCode.Text = ddlCity.SelectedValue;
        }

        private void SetDealerData(int id)
        {
            #region Step 1

            var customerId = Request.QueryString["id"];
            byte[] data = Convert.FromBase64String(customerId);
            string decodedString = Encoding.UTF8.GetString(data);

           
            txtDealerId.Text = decodedString;
            if (Convert.ToInt32(decodedString) > 0)
            {
                FillData(Convert.ToInt32(decodedString));
            }
            FillStateNameDD();
            DataSet ds = dealerDetailsMasterDataAccess.GetDealerDetailsById(id);
            txtDealerId.Text = ds.Tables[0].Rows[0]["DealerID"].ToString();
            txtDealerName.Text = ds.Tables[0].Rows[0]["DealerName"].ToString();
            ddlSalesOrganisation.SelectedValue = ds.Tables[0].Rows[0]["SalesOrganization"].ToString();
            ddlDistributionChannel.SelectedValue = ds.Tables[0].Rows[0]["DistributorChannel"].ToString();
            //txtDivision.Text = ds.Tables[0].Rows[0]["Division"].ToString();
            //txtAccountGroup.Text = ds.Tables[0].Rows[0]["AccountGroup"].ToString();
            txtSearchTerm.Text = ds.Tables[0].Rows[0]["SearchTerm"].ToString();
            txtStreet2.Text = ds.Tables[0].Rows[0]["Street2"].ToString();
            txtStreet3.Text = ds.Tables[0].Rows[0]["Street3"].ToString();
            txtStreet4.Text = ds.Tables[0].Rows[0]["Street4"].ToString();
            txtStreet5.Text = ds.Tables[0].Rows[0]["Street5"].ToString();
            txtPostalCode.Text = ds.Tables[0].Rows[0]["PostalCode"].ToString();
            txtEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();

            ddlCountry.SelectedValue = ds.Tables[0].Rows[0]["CountryID"].ToString();
            txtRegionStateCode.Text = ds.Tables[0].Rows[0]["RegionStateCode"].ToString();
            ddlStateName.SelectedValue = ds.Tables[0].Rows[0]["RegionStateID"].ToString();
            FillCity(ddlStateName.SelectedValue);
            try
            {
                ddlCity.SelectedValue = Convert.ToInt32(ds.Tables[0].Rows[0]["DealerCity"].ToString()).ToString();
            }
            catch (Exception)
            {

                //throw;
            }

            txtCashLimit.Text = ds.Tables[0].Rows[0]["CashLimit"].ToString();
            #endregion

            #region Step2
            ddlTermofPayment.SelectedValue = ds.Tables[0].Rows[0]["TermOfPayment"].ToString();
            txtSalesOffice.Text = ds.Tables[0].Rows[0]["SalesOffice"].ToString();
            txtABCclass.Text = ds.Tables[0].Rows[0]["ABCclass"].ToString();
            ddlCurrency.SelectedValue = ds.Tables[0].Rows[0]["Currency"].ToString();
            try
            {
                ddlPriceGroup.SelectedValue = Convert.ToInt32(ds.Tables[0].Rows[0]["PriceGroup"].ToString()).ToString();
            }
            catch
            {
            }
            //txtCuPrProc.Text = ds.Tables[0].Rows[0]["CuPrProc"].ToString();
            try
            {
                ddlPriceGroup.SelectedValue = Convert.ToInt32(ds.Tables[0].Rows[0]["PriceList"].ToString()).ToString();
            }
            catch
            {
            }
            //txtMAXnoofparDelivery.Text = ds.Tables[0].Rows[0]["MaxNoOfParDelivery"].ToString();
            ddlCustomerGroup.SelectedValue = ds.Tables[0].Rows[0]["MaxNoOfParDelivery"].ToString();

            ddlIncoterms1.SelectedValue = ds.Tables[0].Rows[0]["Incoterms1ID"].ToString();
            txtDSAPCode.Text = ds.Tables[0].Rows[0]["Dealer_SAP_ID"].ToString();
            //ddlIncoterms2.SelectedValue = ds.Tables[0].Rows[0]["Incoterms2ID"].ToString();
            //txtAcAssgnGrp.Text = ds.Tables[0].Rows[0]["AcAssgnGrp"].ToString();
            //txtTaxClass.Text = ds.Tables[0].Rows[0]["TaxClass"].ToString();
            ddlCForm.SelectedValue = ds.Tables[0].Rows[0]["CForm"].ToString();
            #endregion

            #region Step3
            ddlSE_SEE.SelectedValue = ds.Tables[0].Rows[0]["SE_OR_SSE"].ToString();
            ddlASM.SelectedValue = ds.Tables[0].Rows[0]["ASM"].ToString();
            ddlRSM.SelectedValue = ds.Tables[0].Rows[0]["RSM"].ToString();
            ddlZSM.SelectedValue = ds.Tables[0].Rows[0]["ZSM"].ToString();
            ddlChef.SelectedValue = ds.Tables[0].Rows[0]["Chef"].ToString();
            ddlManiAM.SelectedValue = ds.Tables[0].Rows[0]["MainAmountManager"].ToString();
            #endregion

            #region step4
            try
            {
                ddlConsigneeCategory.SelectedValue = ds.Tables[0].Rows[0]["ConsigneeCategory"].ToString();
            }
            catch
            {

            }
            //Commneted For GST
            //txtECCNo.Text = ds.Tables[0].Rows[0]["ECC_No"].ToString();
            //txtExciseRegNo.Text = ds.Tables[0].Rows[0]["ExciseRegNo"].ToString();
            //txtExciserange.Text = ds.Tables[0].Rows[0]["ExciseRange"].ToString();
            //txtExcisedivision.Text = ds.Tables[0].Rows[0]["ExciseDivision"].ToString();
            //txtExciseCommissionerate.Text = ds.Tables[0].Rows[0]["ExciseCommissionerate"].ToString();
            //txtExciseIndicator.Text = ds.Tables[0].Rows[0]["ExciseIndicator"].ToString();
            //txtCSTNumber.Text = ds.Tables[0].Rows[0]["CSTNumber"].ToString();
            //txtVATNumberLST.Text = ds.Tables[0].Rows[0]["VATNumberORLST"].ToString();
            txtGSTIN.Text = ds.Tables[0].Rows[0]["GSTIN"].ToString();
            ddlIsGST.SelectedValue = ds.Tables[0].Rows[0]["GSTRegistered"].ToString() == "False" ? "0" : "1";
            ddlIsSEZ.SelectedValue = ds.Tables[0].Rows[0]["SEZCustomer"].ToString() == "False" ? "0" : "1";

            txtPermanentaccntNo.Text = ds.Tables[0].Rows[0]["PermanentAccntNo"].ToString();
            txtPANReferenceNo.Text = ds.Tables[0].Rows[0]["PANReferenceNo"].ToString();
            txtTinNumber.Text = ds.Tables[0].Rows[0]["TinNumber"].ToString();
            #endregion

            #region step5
            ddlCountry1.SelectedValue = ds.Tables[0].Rows[0]["BankCountryID"].ToString();
            txtBankkey.Text = ds.Tables[0].Rows[0]["BankKey"].ToString();
            txtBankACNo.Text = ds.Tables[0].Rows[0]["BankAcNo"].ToString();
            txtStreetName.Text = ds.Tables[0].Rows[0]["StreetName"].ToString();
            txtCity1.Text = ds.Tables[0].Rows[0]["BankCity"].ToString();
            txtBankBranch.Text = ds.Tables[0].Rows[0]["BankBranch"].ToString();
            txtMICR.Text = ds.Tables[0].Rows[0]["MICR"].ToString();
            txtIFSC.Text = ds.Tables[0].Rows[0]["IFSC"].ToString();
            txtBatch_ExpiryPrint.Text = ds.Tables[0].Rows[0]["BatchANDExpiryPrint"].ToString();
            txtPermanentAcNo.Text = ds.Tables[0].Rows[0]["PermanentAcNo"].ToString();
            txtPanNo.Text = ds.Tables[0].Rows[0]["PANReferenceNo"].ToString();
            #endregion

            #region step6
            txtFSSAILicense.Text = ds.Tables[0].Rows[0]["FSSAILicense"].ToString();
            txtValidfrom.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["ValidFrom"].ToString()).ToString("dd MMM yyyy");
            txtValidto.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["ValidTo"].ToString()).ToString("dd MMM yyyy");
            txtServiceTaxRegnNo.Text = ds.Tables[0].Rows[0]["ServiceTaxRegNo"].ToString();
            #endregion


            #region step7
            //txtName.Text = ds.Tables[0].Rows[0]["ContactDataName"].ToString();
            // txtDesignation.Text = ds.Tables[0].Rows[0]["Designation"].ToString();
            //txtContactNumberLandline.Text = ds.Tables[0].Rows[0]["ContactNumber_Landline"].ToString();
            // txtContactNumberMobile.Text = ds.Tables[0].Rows[0]["ContactNumber_Mobile"].ToString();
            #endregion

        }

        protected void btnBACK_Click(object sender, EventArgs e)
        {
            Response.Redirect("DealerList.aspx");
        }


        // [System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> GetUserName(string prefixText, int count, string contextKey)
        //{

        //    DataSet dsDetails = new DataSet();
        //    SqlParameter[] parameter = new SqlParameter[3];

        //    parameter[0] = new SqlParameter("@prefixText", prefixText);
        //    parameter[1] = new SqlParameter("@selectDetails", null);
        //    parameter[2] = new SqlParameter("@DealerID", contextKey);
        //    dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetUserName", parameter);
        //    List<string> customername = new List<string>();
        //    string cName;
        //    foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {

        //        cName = row["Name"].ToString();
        //        customername.Add(cName);
        //    }

        //    return customername;
        //}

        //protected void txtSE_SSE_TextChanged(object sender, EventArgs e)
        //{
        //    string sb = "select UserID,Name from UserMaster where Name='"+txtSE_SSE.Text+"'";
        //    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, sb);
        //    DataTable dt = ds.Tables[0];
        //    if (dt.Rows.Count > 0)
        //    {
        //        hfUserID1.Value = dt.Rows[0]["UserID"].ToString();
        //    }
        //}

        //protected void txtASM_TextChanged(object sender, EventArgs e)
        //{
        //    string sqlquary = "select UserID,Name from UserMaster where Name='"+txtASM.Text + "'";
        //    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, sqlquary);
        //    DataTable dt = ds.Tables[0];
        //    if (dt.Rows.Count > 0)
        //    {
        //        hfUserID2.Value = dt.Rows[0]["UserID"].ToString();
        //    }
        //}

        //protected void txtRSM_TextChanged(object sender, EventArgs e)
        //{
        //    string sqlquary = "select UserID,Name from UserMaster where Name='"+txtRSM.Text + "'";
        //    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, sqlquary);
        //    DataTable dt = ds.Tables[0];
        //    if (dt.Rows.Count > 0)
        //    {
        //        hfUserID3.Value = dt.Rows[0]["UserID"].ToString();
        //    }
        //}

        //protected void txtZSM_TextChanged(object sender, EventArgs e)
        //{
        //    string sqlquary = "select UserID,Name from UserMaster where Name='"+txtZSM.Text + "'";
        //    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, sqlquary);
        //    DataTable dt = ds.Tables[0];
        //    if (dt.Rows.Count > 0)
        //    {
        //        hfUserID4.Value = dt.Rows[0]["UserID"].ToString();
        //    }
        //}



        //protected void txtMainAmountManager_TextChanged(object sender, EventArgs e)
        //{
        //    string sqlquary = "select UserID,Name from UserMaster where Name='"+txtMainAmountManager.Text + "'";
        //    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, sqlquary);
        //    DataTable dt = ds.Tables[0];
        //    if (dt.Rows.Count > 0)
        //    {
        //        hfUserID5.Value = dt.Rows[0]["UserID"].ToString();
        //    }
        //}

        //protected void txtchef_TextChanged(object sender, EventArgs e)
        //{
        //    string sqlquary = "select UserID,Name from UserMaster where Name='"+txtchef.Text + "'";
        //    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, sqlquary);
        //    DataTable dt = ds.Tables[0];
        //    if (dt.Rows.Count > 0)
        //    {
        //        hfUserID6.Value = dt.Rows[0]["UserID"].ToString();
        //    }
        //}
    }
}