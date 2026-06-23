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

public partial class DealerMaster2 : System.Web.UI.Page
{

    DealerMaster2DTO dealermaster2DTO = new DealerMaster2DTO();
    IDealerMaster2Presenter dealerMaster2Presenter = (new Resolver()).ResolverDealerMaster2Presenter();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
            lblPagetitle.Text = "Dealer Master";

            if (Request.QueryString["id"] != null)
            {
                SetData();
                var dealerId = Convert.ToInt32(Request.QueryString["id"]);
                txtDealerId.Text = Request.QueryString["id"].ToString();

                if (dealerId > 0)
                    SetDealerData(dealerId);
            }


            if (Request.QueryString["CommandType"] == "View")
            {

                var customerId = Convert.ToInt32(Request.QueryString["id"]);
                txtDealerId.Text = Request.QueryString["id"].ToString();
                btnSave1.Visible = false;
                btnSave2.Visible = false;
                btnSave3.Visible = false;
                btnSave4.Visible = false;
                btnSave5.Visible = false;
                btnSave6.Visible = false;
                btnSubmit.Visible = false;

            }

        }
    }

    private void SetData()
    {
        FillCountryDD(ddlCountry);
        FillCountryDD(ddlCountry1);
       // ddlCountry.SelectedValue = "95";
        FillStateNameDD();
        FillIncoterms1();
        FillIncoterms2();
        FillPriceGroup();
       

    }

    #region Manage Visibility of Wizard
    protected void btnNextStep1_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 1;
    }
    protected void btnNextStep2_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 2;
    }
    protected void btnNextStep3_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 3;
    }
    protected void btnNextStep4_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 4;
    }
    protected void btnNextStep5_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 5;
    }
    protected void btnNextStep6_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 6;
    }

    protected void btnBackStep2_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 0;
    }
    protected void btnBackStep3_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 1;
    }
    protected void btnBackStep4_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 2;
    }
    protected void btnBackStep5_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 3;
    }
    protected void btnBackStep6_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 4;
    }
    protected void btnBackStep7_Click(object sender, EventArgs e)
    {
        MulitView1.ActiveViewIndex = 5;
    }
    #endregion

    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("DealerList.aspx");
    }

    private void FillCountryDD(DropDownList ddl)
    {

        DataSet ds = dealerMaster2Presenter.GetCountries();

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
       ddl.Items.Insert(0, new ListItem("--Select Country--", "0"));
    }




    private void FillStateNameDD()
    {

        DataSet ds = dealerMaster2Presenter.GetStateName();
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

        ddlStateName.Items.Insert(0, new ListItem("--Select State--", "0"));
    }


    //private void fillDistrictDD(string StateId)
    //{
    //    VendorManager obj = new VendorManager();
    //    DataSet ds = obj.GetDistrictName(StateId);
    //    if (Common.IsValidDataSet(ds))
    //    {
    //        ddlSalesDistrict.DataSource = ds;
    //        ddlSalesDistrict.DataTextField = "DistrictName";
    //        ddlSalesDistrict.DataValueField = "DistrictID";
    //        ddlSalesDistrict.DataBind();
    //    }
    //    else
    //    {
    //        ddlSalesDistrict.DataSource = null;
    //        ddlSalesDistrict.DataBind();
    //    }
    //    ddlSalesDistrict.Items.Insert(0, "Select");
    //}

    //protected void ddlStateName_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    fillDistrictDD(ddlStateName.SelectedValue.ToString());
    //}


    private void FillIncoterms1()
    {

        DataSet dsvendor = dealerMaster2Presenter.GetIncoterms();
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

        ddlIncoterms1.Items.Insert(0, new ListItem("--Select Incoterms--", "0"));

    }


    private void FillPriceGroup()
    {

        DataSet dsvendor = dealerMaster2Presenter.GetPriceGroup();
        if (Common.IsValidDataSet(dsvendor))
        {
            ddlPriceGroup.DataSource = dsvendor;
            ddlPriceGroup.DataTextField = "PriceGroup";
            ddlPriceGroup.DataValueField = "PriceGroupID";
            ddlPriceGroup.DataBind();
        }
        else
        {
            ddlPriceGroup.DataSource = null;
            ddlPriceGroup.DataBind();
        }

        ddlPriceGroup.Items.Insert(0, new ListItem("--Select PriceGroup--", "0"));

    }

    private void FillIncoterms2()
    {

        DataSet dsvendor = dealerMaster2Presenter.GetIncoterms();
        if (Common.IsValidDataSet(dsvendor))
        {
            ddlIncoterms2.DataSource = dsvendor;
            ddlIncoterms2.DataTextField = "IncoTerm";
            ddlIncoterms2.DataValueField = "IncoID";
            ddlIncoterms2.DataBind();
        }
        else
        {
            ddlIncoterms2.DataSource = null;
            ddlIncoterms2.DataBind();
        }

        ddlIncoterms2.Items.Insert(0, new ListItem("--Select Incoterms--", "0"));

    }


    private void SetDealerData(int id)
    {
        #region Step 1
        FillStateNameDD();
        DataSet ds = dealerMaster2Presenter.GetDealerDetailsById(id);
        txtDealerId.Text = ds.Tables[0].Rows[0]["DealerID"].ToString();
        txtDealerName.Text = ds.Tables[0].Rows[0]["DealerName"].ToString();
        txtSalesOrganization.Text = ds.Tables[0].Rows[0]["SalesOrganization"].ToString();
        txtDistributorChannel.Text = ds.Tables[0].Rows[0]["DistributorChannel"].ToString();
        txtDivision.Text = ds.Tables[0].Rows[0]["Division"].ToString();
        txtAccountGroup.Text = ds.Tables[0].Rows[0]["AccountGroup"].ToString();
        txtSearchTerm.Text = ds.Tables[0].Rows[0]["SearchTerm"].ToString();
        txtStreet2.Text = ds.Tables[0].Rows[0]["Street2"].ToString();
        txtStreet3.Text = ds.Tables[0].Rows[0]["Street3"].ToString();
        txtStreet4.Text = ds.Tables[0].Rows[0]["Street4"].ToString();
        txtStreet5.Text = ds.Tables[0].Rows[0]["Street5"].ToString();
        txtPostalCode.Text = ds.Tables[0].Rows[0]["PostalCode"].ToString();
        
        ddlCountry.SelectedValue = ds.Tables[0].Rows[0]["CountryID"].ToString();
        txtRegionStateCode.Text = ds.Tables[0].Rows[0]["RegionStateCode"].ToString();
        ddlStateName.SelectedValue = ds.Tables[0].Rows[0]["RegionStateID"].ToString();
        FillCity(ddlStateName.SelectedValue);
        try
        {
            ddlCity.SelectedValue = ds.Tables[0].Rows[0]["DealerCity"].ToString();
        }
        catch (Exception)
        {

            throw;
        }
        #endregion

        #region Step2
        txtTermsofPayment.Text = ds.Tables[0].Rows[0]["TermOfPayment"].ToString();
        txtSalesOffice.Text = ds.Tables[0].Rows[0]["SalesOffice"].ToString();
        txtABCclass.Text = ds.Tables[0].Rows[0]["ABCclass"].ToString();
        txtCurrency.Text = ds.Tables[0].Rows[0]["Currency"].ToString();
        ddlPriceGroup.SelectedValue = ds.Tables[0].Rows[0]["PriceGroup"].ToString();
        txtCuPrProc.Text = ds.Tables[0].Rows[0]["CuPrProc"].ToString();
        txtPriceListGroup.Text = ds.Tables[0].Rows[0]["PriceList"].ToString();
        txtMAXnoofparDelivery.Text = ds.Tables[0].Rows[0]["MaxNoOfParDelivery"].ToString();
        ddlIncoterms1.SelectedValue = ds.Tables[0].Rows[0]["Incoterms1ID"].ToString();
        ddlIncoterms2.SelectedValue = ds.Tables[0].Rows[0]["Incoterms2ID"].ToString();
        txtAcAssgnGrp.Text = ds.Tables[0].Rows[0]["AcAssgnGrp"].ToString();
        txtTaxClass.Text = ds.Tables[0].Rows[0]["TaxClass"].ToString();
        #endregion

        #region Step3
        txtSE_SSE.Text = ds.Tables[0].Rows[0]["SE_OR_SSE"].ToString();
        txtASM.Text = ds.Tables[0].Rows[0]["ASM"].ToString();
        txtRSM.Text = ds.Tables[0].Rows[0]["RSM"].ToString();
        txtZSM.Text = ds.Tables[0].Rows[0]["ZSM"].ToString();
        #endregion

        #region step4
        txtConsigneeCategory.Text = ds.Tables[0].Rows[0]["ConsigneeCategory"].ToString();
        txtECCNo.Text = ds.Tables[0].Rows[0]["ECC_No"].ToString();
        txtExciseRegNo.Text = ds.Tables[0].Rows[0]["ExciseRegNo"].ToString();
        txtExciserange.Text = ds.Tables[0].Rows[0]["ExciseRange"].ToString();
        txtExcisedivision.Text = ds.Tables[0].Rows[0]["ExciseDivision"].ToString();
        txtExciseCommissionerate.Text = ds.Tables[0].Rows[0]["ExciseCommissionerate"].ToString();
        txtExciseIndicator.Text = ds.Tables[0].Rows[0]["ExciseIndicator"].ToString();
        txtCSTNumber.Text = ds.Tables[0].Rows[0]["CSTNumber"].ToString();
        txtVATNumberLST.Text = ds.Tables[0].Rows[0]["VATNumberORLST"].ToString();
        txtPermanentaccntNo.Text = ds.Tables[0].Rows[0]["PermanentAccntNo"].ToString();
        txtPANReferenceNo.Text = ds.Tables[0].Rows[0]["PANReferenceNo"].ToString();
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
        txtValidfrom.Text = ds.Tables[0].Rows[0]["ValidFrom"].ToString();
        txtValidto.Text = ds.Tables[0].Rows[0]["ValidTo"].ToString();
        txtServiceTaxRegnNo.Text = ds.Tables[0].Rows[0]["ServiceTaxRegNo"].ToString();
        #endregion


        #region step7
        txtName.Text = ds.Tables[0].Rows[0]["ContactDataName"].ToString();
        txtDesignation.Text = ds.Tables[0].Rows[0]["Designation"].ToString();
        txtContactNumberLandline.Text = ds.Tables[0].Rows[0]["ContactNumber_Landline"].ToString();
        txtContactNumberMobile.Text = ds.Tables[0].Rows[0]["ContactNumber_Mobile"].ToString();
        #endregion

    }



    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        SaveDealer();
        ClearData();

    }




    private void ClearData()
    {
        txtDealerName.Text = "";
        txtSalesOrganization.Text = "";
        txtDistributorChannel.Text = "";
        txtDivision.Text = "";
        txtAccountGroup.Text = "";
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
        txtTermsofPayment.Text = "";
        txtSalesOffice.Text = "";
        txtABCclass.Text = "";
        txtCurrency.Text = "";
        //txtPriceGroup.Text = "";
        ddlPriceGroup.SelectedIndex = -1;
        txtCuPrProc.Text = "";
        txtPriceListGroup.Text = "";
        txtMAXnoofparDelivery.Text = "";
        ddlIncoterms1.SelectedIndex = -1;
        ddlIncoterms2.SelectedIndex = -1;
        txtAcAssgnGrp.Text = "";
        txtTaxClass.Text = "";
        txtSE_SSE.Text = "";
        txtASM.Text = "";
        txtRSM.Text = "";
        txtZSM.Text = "";
        txtConsigneeCategory.Text = "";
        txtECCNo.Text = "";
        txtExciseRegNo.Text = "";
        txtExciserange.Text = "";
        txtExcisedivision.Text = "";
        txtExciseCommissionerate.Text = "";
        txtExciseIndicator.Text = "";
        txtCSTNumber.Text = "";
        txtVATNumberLST.Text = "";
        txtPermanentaccntNo.Text = "";
        txtPANReferenceNo.Text = "";
        ddlCountry1.SelectedIndex = -1;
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
        txtName.Text = "";
        txtDesignation.Text = "";
        txtContactNumberLandline.Text = "";
        txtContactNumberMobile.Text = "";
    }


    private void SaveDealer()
    {
        dealermaster2DTO.DealerID = txtDealerId.Text;
        if (txtDealerName.Text == null)
        {
            rfvName.Text = "*";
        }

        else
        {
            dealermaster2DTO.DealerName = txtDealerName.Text;
        }

        if (txtSalesOrganization.Text == null)
        {
            rfvSalesOrganization.Text = "*";
        }
        else
        {
            dealermaster2DTO.SalesOrganization = txtSalesOrganization.Text;
        }

        if (txtDistributorChannel.Text == null)
        {
            rfvDistributorChannel.Text = "*";
        }
        else
        {
            dealermaster2DTO.DistributorChannel = txtDistributorChannel.Text; ;
        }

        dealermaster2DTO.Division = txtDivision.Text;

        if (txtAccountGroup.Text == null)
        {
            rfvAccountGroup.Text = "*";
        }
        else
        {
            dealermaster2DTO.AccountGroup = txtAccountGroup.Text;
        }

        if (txtSearchTerm.Text == null)
        {
            rfvSearchTerm.Text = "*";
        }
        else
        {
            dealermaster2DTO.SearchTerm = txtSearchTerm.Text;
        }

        dealermaster2DTO.Street2 = txtStreet2.Text;

        if (txtStreet3.Text == null)
        {
            rfvStreet3.Text = "*";
        }
        else
        {
            dealermaster2DTO.Street3 = txtStreet3.Text;
        }

        if (txtStreet4.Text == null)
        {
            rfvStreet4.Text = "*";
        }
        else
        {
            dealermaster2DTO.Street4 = txtStreet4.Text;
        }

        dealermaster2DTO.Street5 = txtStreet5.Text;

        if (txtPostalCode.Text == null)
        {
            rfvPostalCode.Text = "*";
        }
        else
        {
            dealermaster2DTO.PostalCode = txtPostalCode.Text;
        }

        if (ddlCity.SelectedValue != null && ddlCity.SelectedValue != "0")
        {
            dealermaster2DTO.DealerCity = ddlCity.SelectedValue.ToString(); 
        }
        else
        {
            ddlCity.SelectedValue = "0";
        }



        if (ddlCountry.SelectedValue != null && ddlCountry.SelectedValue != "0")
        {
            dealermaster2DTO.CountryID = Convert.ToInt32(ddlCountry.SelectedValue.ToString());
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
            dealermaster2DTO.RegionStateCode = txtRegionStateCode.Text;
        }


        if (ddlStateName.SelectedValue != null && ddlStateName.SelectedValue != "0")
        {
            dealermaster2DTO.RegionStateID = ddlStateName.SelectedValue.ToString();
        }
        else
        {
            ddlStateName.SelectedValue = "0";
        }


        dealermaster2DTO.TermOfPayment = txtTermsofPayment.Text;
        dealermaster2DTO.SalesOffice = txtSalesOffice.Text;
        dealermaster2DTO.ABCclass = txtABCclass.Text;
        dealermaster2DTO.Currency = txtCurrency.Text;

        //dealermaster2DTO.PriceGroup = txtPriceGroup.Text;
        if (ddlPriceGroup.SelectedValue != null && ddlPriceGroup.SelectedValue != "0")
        {
            dealermaster2DTO.PriceGroup = ddlPriceGroup.SelectedValue.ToString();
        }
        else
        {
            ddlPriceGroup.SelectedValue = "0";
        }


        dealermaster2DTO.CuPrProc = txtCuPrProc.Text;
        dealermaster2DTO.PriceList = txtPriceListGroup.Text;
        dealermaster2DTO.MaxNoOfParDelivery = txtMAXnoofparDelivery.Text;

        if (ddlIncoterms1.SelectedValue != null && ddlIncoterms1.SelectedValue != "0")
        {
            dealermaster2DTO.Incoterms1ID = Convert.ToInt32(ddlIncoterms1.SelectedValue.ToString());
        }
        else
        {
            ddlIncoterms1.SelectedValue = "0";
        }

        if (ddlIncoterms2.SelectedValue != null && ddlIncoterms2.SelectedValue != "0")
        {
            dealermaster2DTO.Incoterms2ID = Convert.ToInt32(ddlIncoterms2.SelectedValue.ToString());
        }
        else
        {
            ddlIncoterms2.SelectedValue = "0";
        }


        dealermaster2DTO.AcAssgnGrp = txtAcAssgnGrp.Text;
        dealermaster2DTO.TaxClass = txtTaxClass.Text;
        dealermaster2DTO.SE_OR_SSE = txtSE_SSE.Text;
        dealermaster2DTO.ASM = txtASM.Text;
        dealermaster2DTO.RSM = txtRSM.Text;
        dealermaster2DTO.ZSM = txtZSM.Text;
        if (txtConsigneeCategory.Text==null)
        {
            rfvConsigneeCategory.Text = "*";
        }
        else
        {
            dealermaster2DTO.ConsigneeCategory = txtConsigneeCategory.Text;
        }
        
        dealermaster2DTO.ECC_No = txtECCNo.Text;
        dealermaster2DTO.ExciseRegNo = txtExciseRegNo.Text;
        dealermaster2DTO.ExciseRange = txtExciserange.Text;
        dealermaster2DTO.ExciseDivision = txtExcisedivision.Text;
        dealermaster2DTO.ExciseCommissionerate = txtExciseCommissionerate.Text;
        dealermaster2DTO.ExciseIndicator = txtExciseIndicator.Text;
        if (txtCSTNumber.Text==null)
        {
            rfvCstNumber.Text = "*";
        }
        else
        {
            dealermaster2DTO.CSTNumber = txtCSTNumber.Text;
        }
       
        dealermaster2DTO.VATNumberORLST = txtVATNumberLST.Text;
        if (txtPermanentaccntNo.Text==null)
        {
            rfvPermanentAcno.Text = "*";
        }
        else
        {
            dealermaster2DTO.PermanentAccntNo = txtPermanentaccntNo.Text;
        }
        
        dealermaster2DTO.PANReferenceNo = txtPANReferenceNo.Text;

        if (ddlCountry1.SelectedValue != null && ddlCountry1.SelectedValue != "0")
        {
            dealermaster2DTO.BankCountryID = Convert.ToInt32(ddlCountry1.SelectedValue.ToString());
        }
        else
        {
            ddlCountry1.SelectedValue = "0";
        }

        dealermaster2DTO.BankKey = txtBankkey.Text;
        dealermaster2DTO.BankAcNo = txtBankACNo.Text;
        dealermaster2DTO.StreetName = txtStreetName.Text;

        dealermaster2DTO.BankCity = txtCity1.Text; 


        dealermaster2DTO.BankBranch = txtBankBranch.Text;
        dealermaster2DTO.MICR = txtMICR.Text;
        dealermaster2DTO.IFSC = txtIFSC.Text;
        dealermaster2DTO.BatchANDExpiryPrint = txtBatch_ExpiryPrint.Text;
        dealermaster2DTO.PermanentAcNo = txtPermanentAcNo.Text;
        dealermaster2DTO.BankPANReferencesNo = txtPanNo.Text;
        if (txtFSSAILicense.Text==null)
        {
            rfvFSSI.Text = "*";
        }
        else
        {
            dealermaster2DTO.FSSAILicense = txtFSSAILicense.Text;
        }

        if (txtValidfrom.Text == null)
        {
            rfvValidfrom.Text = "*";
        }
        else
        {
            dealermaster2DTO.ValidFrom = txtValidfrom.Text;
        }

        if (txtValidto.Text == null)
        {
            rfvValidto.Text = "*";
        }
        else
        {
            dealermaster2DTO.ValidTo = txtValidto.Text;
        }
       
        dealermaster2DTO.ServiceTaxRegNo = txtServiceTaxRegnNo.Text;
        dealermaster2DTO.ContactDataName = txtName.Text;
        dealermaster2DTO.Designation = txtDesignation.Text;
        dealermaster2DTO.ContactNumber_Landline = txtContactNumberLandline.Text;
        dealermaster2DTO.ContactNumber_Mobile = txtContactNumberMobile.Text;
        int result = 0;
        if (Convert.ToInt32(txtDealerId.Text) > 0)
        {
            //update
            //dealermaster2DTO.DealerID = txtDealerId.Text;
            result = dealerMaster2Presenter.UpdateDealer(dealermaster2DTO);
            if (result == 1)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Updated Successfully!!!')", true);
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
            }
        }
        else
        {
            //insert
            DataSet result1 = dealerMaster2Presenter.InsertDealer(dealermaster2DTO);
            txtDealerId.Text = result1.Tables[0].Rows[0]["DealerID"].ToString();

            if (Convert.ToInt32(txtDealerId.Text) > 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
            }
        }
    }


    protected void btnSave1_Click(object sender, EventArgs e)
    {
        SaveDealer();
       // ClearData();
    }

    protected void btnSave2_Click(object sender, EventArgs e)
    {
        SaveDealer();
        //ClearData();
    }

    protected void btnSave3_Click(object sender, EventArgs e)
    {
        SaveDealer();
       // ClearData();
    }

    protected void btnSave4_Click(object sender, EventArgs e)
    {
        SaveDealer();
       // ClearData();
    }

    protected void btnSave5_Click(object sender, EventArgs e)
    {
        SaveDealer();
       // ClearData();
    }

    protected void btnSave6_Click(object sender, EventArgs e)
    {
        SaveDealer();
       // ClearData();
    }


    private void FillCity(string p)
    {

        DataSet ds1 = new DataSet();
        dealermaster2DTO.p =Convert.ToInt32(p);
        ds1 = dealerMaster2Presenter.FillCity(dealermaster2DTO);
        ddlCity.DataSource = ds1.Tables[0];

        txtRegionStateCode.Text = Convert.ToInt32(ds1.Tables[0].Rows[0]["CityCode"]).ToString();
        ddlCity.DataTextField = "Name";
        ddlCity.DataValueField = "CityCode";
        ddlCity.DataBind();
        ddlCity.Items.Insert(0, new ListItem("--Select City--", "0"));
       //txtRegionStateCode.Text = ddlCity.SelectedValue;
    }

    protected void ddlStateName_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillCity(ddlStateName.SelectedValue.ToString());
    }
}