using CEMS.Utility.DataAccessUtility;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.IPresenter;
using CEMS.DTO;
using CEMS.Presenter.Resolver;
using CEMS.WebView;
using System.Web.Services;
using System.Configuration;
using CEMS.WebView.ViewModel;
using CEMS.WebView.ExtensionMethod;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace CEMS.WebView
{
    public partial class CustomerMaster : System.Web.UI.Page  //BaseUI
    {

        CustomerMasterDTO customermasterDTO = new CustomerMasterDTO();
        ICustomerMasterPresenter customermasterPresenter = (new Resolver()).ResolverCustomerMasterPresenter();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                //base.OnCustomInit();
                //hfUserID.Value = CookieInformationExtesionMethod.GetCookieInfo().UserId.ToString();// Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
                hfUserID.Value = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
                txtDistributor.Text = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];
                
                if (Request.QueryString["id"] != null)
                {

                    SetData();
                    GetDistributorName();
                    var customerId = Convert.ToInt32(Request.QueryString["id"]);
                    txtCustomerId.Text = Request.QueryString["id"].ToString();

                    if (customerId > 0)
                    {
                        SetCustomerData(customerId);
                       
                    }
                    else

                    {
                        //ddlContact.Visible = false;
                        txtContactPerson.Visible = true;
                    }
                }

                if (Request.QueryString["CommandType"] == "View")
                {

                    var customerId = Convert.ToInt32(Request.QueryString["id"]);
                    txtCustomerId.Text = Request.QueryString["id"].ToString();
                    btnSave1.Visible = false;
                    btnSave2.Visible = false;
                    btnSave3.Visible = false;
                    //btnSave4.Visible = false;
                    btnSave5.Visible = false;
                    //btnSave6.Visible = false;
                    btnSubmit.Visible = false;
                    //if (customerId > 0)
                    //SetCustomerData(customerId);
                }
            }
        }

       

        private void GetDistributorName()
        {
            customermasterDTO.UserID = hfUserID.Value;
            DataSet ds = customermasterPresenter.GetDistributrName(customermasterDTO);
            txtDistributorName.Text = ds.Tables[0].Rows[0]["DealerName"].ToString();
        }


        //public void fillDealerStateID()
        //{

        //    DataSet ds1 = new DataSet();
        //    string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
        //    customermasterDTO.DealerID =Convert.ToInt32( DealerId);
        //    try
        //    {
        //        ds1 = customermasterPresenter.GetDealerStateID(customermasterDTO);
        //        DealerStateID = ds1.Tables[0].Rows[0]["RegionStateID"].ToString();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;

        //    }

        //}


      

       private void SetCustomerData(int id)
        {
            #region Step 1
            DataSet ds = customermasterPresenter.GetCustomerDetailsById(id);

            txtCustomerId.Text = ds.Tables[0].Rows[0]["CustomerID"].ToString();
            txtCustomerName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
            txtAlias.Text = ds.Tables[0].Rows[0]["Alias"].ToString();
            ddlSegment1.SelectedValue = ds.Tables[0].Rows[0]["segment1"].ToString();
            ddlSegment2.SelectedValue = ds.Tables[0].Rows[0]["segment2"].ToString();
            ddlCustomerGroup.SelectedValue = ds.Tables[0].Rows[0]["AccountGroup"].ToString();

            ddlCPC.SelectedValue = ds.Tables[0].Rows[0]["CPCDetails"].ToString();

            ddlCustomerType.SelectedValue = ds.Tables[0].Rows[0]["CustomerType"].ToString();

            ddlIndustry1.SelectedValue = ds.Tables[0].Rows[0]["IndustryType1"].ToString();
            ddlIndustry2.SelectedValue = ds.Tables[0].Rows[0]["IndustryType2"].ToString();
            ddlIndustry3.SelectedValue = ds.Tables[0].Rows[0]["IndustryType3"].ToString();
            ddlIndustry4.SelectedValue = ds.Tables[0].Rows[0]["IndustryType4"].ToString();
            ddlIndustry5.SelectedValue = ds.Tables[0].Rows[0]["IndustryType5"].ToString();
            txtPriceCondition.Text = ds.Tables[0].Rows[0]["PriceCondition"].ToString();
            #endregion

            #region Step2
            txtAddress1.Text = ds.Tables[0].Rows[0]["Address1"].ToString();
            txtAddress2.Text = ds.Tables[0].Rows[0]["Address2"].ToString();
            txtLocation.Text = ds.Tables[0].Rows[0]["Location"].ToString();
            ddlRegion.SelectedValue = ds.Tables[0].Rows[0]["Region"].ToString();
            ddlDistrict.SelectedValue = ds.Tables[0].Rows[0]["DistrictID"].ToString();
            txtDistributor.Text = ds.Tables[0].Rows[0]["Distributor"].ToString();
            txtSalesEmployee.Text = ds.Tables[0].Rows[0]["SalesEmployee"].ToString();
            #endregion

            #region Step3
            txtContactPerson.Text = ds.Tables[0].Rows[0]["ContactPerson"].ToString();
          
            txtEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
            txtPhoneno.Text = ds.Tables[0].Rows[0]["PhoneNo"].ToString();
            txtMobileno.Text = ds.Tables[0].Rows[0]["MobileNo"].ToString();
            txtLandLineNo.Text = ds.Tables[0].Rows[0]["LandLineNo"].ToString();
            txtkey.Text = ds.Tables[0].Rows[0]["KeyDecisionInfluenceLevel"].ToString();
            txtDesignation.Text = ds.Tables[0].Rows[0]["DesignationID"].ToString();
            #endregion

            #region step4
            //txtMobileNo2.Text = ds.Tables[0].Rows[0]["MobileNo2"].ToString();
            //txtLandLine2.Text = ds.Tables[0].Rows[0]["LandLineNo2"].ToString();
            //txtKey2.Text = ds.Tables[0].Rows[0]["KeyDecisionInflulevel"].ToString();
            #endregion

            #region step5
            txtEccNo.Text = ds.Tables[0].Rows[0]["EccNo"].ToString();
            txtExciseRegNo.Text = ds.Tables[0].Rows[0]["ExciseRegNo"].ToString();
            txtExciserange.Text = ds.Tables[0].Rows[0]["Exciserange"].ToString();
            txtExcisedivision.Text = ds.Tables[0].Rows[0]["ExciseDivision"].ToString();
            txtExciseCommissionerate.Text = ds.Tables[0].Rows[0]["ExciseCommissionrate"].ToString();
            txtExciseIndicator.Text = ds.Tables[0].Rows[0]["ExciseIndicator"].ToString();
            txtCSTNumber.Text = ds.Tables[0].Rows[0]["CSTNumber"].ToString();
            txtVATNumberOrLST.Text = ds.Tables[0].Rows[0]["VATNumberorLST"].ToString();
            txtPermanentAcNo.Text = ds.Tables[0].Rows[0]["PermanentAccNo"].ToString();
            txtPanReferenceNo.Text = ds.Tables[0].Rows[0]["PANReferenceNo"].ToString();
            #endregion

            #region step6
            ddlCountry.SelectedValue = ds.Tables[0].Rows[0]["Country"].ToString();
            txtBankkey.Text = ds.Tables[0].Rows[0]["BankKey"].ToString();
            txtBankAcNo.Text = ds.Tables[0].Rows[0]["BankAccNo"].ToString();
            txtStreetName.Text = ds.Tables[0].Rows[0]["StreetName"].ToString();
            txtCity.Text = ds.Tables[0].Rows[0]["City"].ToString();
            txtBankBranch.Text = ds.Tables[0].Rows[0]["BankBranch"].ToString();
            txtMICR.Text = ds.Tables[0].Rows[0]["MICR"].ToString();
            txtIFSC.Text = ds.Tables[0].Rows[0]["IFSC"].ToString();
            txtBatchExpiryPrint.Text = ds.Tables[0].Rows[0]["BatchAndExpiryPrint"].ToString();
            txtReceivingPoint.Text = ds.Tables[0].Rows[0]["ReceivingPoint"].ToString();
            txtUnloadingPoint.Text = ds.Tables[0].Rows[0]["UnloadingPoint"].ToString();
            txtDepartmentNo.Text = ds.Tables[0].Rows[0]["DepartmentNo"].ToString();
            #endregion


            #region step7
            txtFSSAILicense.Text = ds.Tables[0].Rows[0]["FSSAILicense"].ToString();
            txtValidfrom.Text = ds.Tables[0].Rows[0]["ValidFrom"].ToString();
            txtValidto.Text = ds.Tables[0].Rows[0]["ValidTo"].ToString();
            #endregion


        }

        private void SetData()
        {
            FillCountry(ddlCountry);
            FillRegion();
            FillSegment1();
            FillSegment2();
            FillCPC();
            FillCustomerType();
            FillCustomerGroup();
            //FillDesignation();
            FillIndustryDD(ddlIndustry1);
            FillIndustryDD(ddlIndustry2);
            FillIndustryDD(ddlIndustry3);
            FillIndustryDD(ddlIndustry4);
            FillIndustryDD(ddlIndustry5);
            //FillDistrict("");
            // fillDealerStateID();
        }


        private void FillCountry(DropDownList ddl)
        {
            DataSet ds1 = new DataSet();
            ds1 = customermasterPresenter.FillCountry();
            ddlCountry.DataSource = ds1.Tables[0];
            ddlCountry.DataTextField = "Country";
            ddlCountry.DataValueField = "CountryID";
            ddlCountry.DataBind();
            ddlCountry.Items.Insert(0, new ListItem("--Select Country--", "0"));
        }




        //private void FillContact()
        //{

        //    DataSet ds1 = new DataSet();
        //    ds1 = customermasterPresenter.GetContact();
        //    ddlContact.DataSource = ds1.Tables[0];


        //    ddlContact.DataTextField = "ContactPerson";
        //    ddlContact.DataValueField = "ContactPersonID";
        //    ddlContact.DataBind();
        //    ddlContact.Items.Insert(0, new ListItem("--Select Contact--", "0"));
        //}


        //private void FillIndustry(DropDownList ddl)
        //{
        //    DataSet ds1 = new DataSet();
        //    ds1 = customermasterPresenter.FillIndustry();
        //    ddlIndustry1.DataSource = ds1.Tables[0];

        //    ddlIndustry1.DataTextField = "IndustryType";
        //    ddlIndustry1.DataValueField = "IndustryTypeID";
        //    ddlIndustry1.DataBind();
        //    ddlIndustry1.Items.Insert(0, new ListItem("--Select IndustryGroup--", "0"));
        //}


        private void FillIndustryDD(DropDownList ddl)
        {

            DataSet ds = customermasterPresenter.FillIndustry();

            if (Common.IsValidDataSet(ds))
            {
                ddl.DataSource = ds;
                ddl.DataValueField = "IndustryTypeID";
                ddl.DataTextField = "IndustryType";
                ddl.DataBind();
            }
            else
            {
                ddl.DataSource = null;
                ddl.DataBind();
            }

            ddl.Items.Insert(0, new ListItem("--Select Industry--", "0"));
        }


        private void FillRegion()
        {

            DataSet ds1 = new DataSet();
            ds1 = customermasterPresenter.FillRegion();
            ddlRegion.DataSource = ds1.Tables[0];


            ddlRegion.DataTextField = "State";
            ddlRegion.DataValueField = "StateID";
            ddlRegion.DataBind();
            ddlRegion.Items.Insert(0, new ListItem("--Select State--", "0"));
        }


        private void FillSegment1()
        {

            DataSet ds1 = new DataSet();
            ds1 = customermasterPresenter.FillSegment1();
            ddlSegment1.DataSource = ds1.Tables[0];


            ddlSegment1.DataTextField = "Segment";
            ddlSegment1.DataValueField = "ID";
            ddlSegment1.DataBind();
            ddlSegment1.Items.Insert(0, new ListItem("--Select Segment1--", "0"));
        }


        private void FillSegment2()
        {

            DataSet ds1 = new DataSet();
            ds1 = customermasterPresenter.FillSegment2();
            ddlSegment2.DataSource = ds1.Tables[0];


            ddlSegment2.DataTextField = "Segment";
            ddlSegment2.DataValueField = "ID";
            ddlSegment2.DataBind();
            ddlSegment2.Items.Insert(0, new ListItem("--Select Segment2--", "0"));
        }

        private void FillCPC()
        {

            DataSet ds1 = new DataSet();
            ds1 = customermasterPresenter.FillCPC();
            ddlCPC.DataSource = ds1.Tables[0];


            ddlCPC.DataTextField = "GroupName";
            ddlCPC.DataValueField = "ID";
            ddlCPC.DataBind();
            ddlCPC.Items.Insert(0, new ListItem("--Select CPC--", "0"));
        }




        private void FillCustomerType()
        {
            DataSet ds1 = new DataSet();
            ds1 = customermasterPresenter.FillCustomerType();
            ddlCustomerType.DataSource = ds1.Tables[0];


            ddlCustomerType.DataTextField = "SapKey";
            ddlCustomerType.DataValueField = "SapKeyID";
            ddlCustomerType.DataBind();
            ddlCustomerType.Items.Insert(0, new ListItem("--Select CustomerType--", "0"));
        }



        private void FillCustomerGroup()
        {
            DataSet ds1 = new DataSet();
            ds1 = customermasterPresenter.FillCustomerGroup();
            ddlCustomerGroup.DataSource = ds1.Tables[0];

            ddlCustomerGroup.DataTextField = "CustomerGroupName";
            ddlCustomerGroup.DataValueField = "CustomerGroupID";
            ddlCustomerGroup.DataBind();
            ddlCustomerGroup.Items.Insert(0, new ListItem("--Select CustomerGroup--", "0"));
        }


        //private void FillDesignation()
        //{

        //    DataSet ds1 = new DataSet();
        //    ds1 = customermasterPresenter.FillDesignation();
        //    ddlDesignation.DataSource = ds1.Tables[0];


        //    ddlDesignation.DataTextField = "Designations";
        //    ddlDesignation.DataValueField = "DesignationID";
        //    ddlDesignation.DataBind();
        //    ddlDesignation.Items.Insert(0, new ListItem("--Select Designation--", "0"));
        //}


        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            SaveCustomer();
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

        protected void btnNextStep5_Click(object sender, EventArgs e)
        {
            MulitView1.ActiveViewIndex = 4;

        }


        protected void btnBackStep2_Click(object sender, EventArgs e)
        {
            MulitView1.ActiveViewIndex = 0;
        }
        protected void btnBackStep3_Click(object sender, EventArgs e)
        {
            MulitView1.ActiveViewIndex = 1;
        }

        protected void btnBackStep5_Click(object sender, EventArgs e)
        {

            MulitView1.ActiveViewIndex = 2;
        }


        protected void btnBackStep7_Click(object sender, EventArgs e)
        {
            MulitView1.ActiveViewIndex = 3;

        }
        #endregion



        private void SaveCustomer()
        {
            string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            customermasterDTO.DealerID = Convert.ToInt32(DealerId);
            customermasterDTO.CustomerID = txtCustomerId.Text;
            customermasterDTO.CustomerName = txtCustomerName.Text;
            customermasterDTO.Alias = txtAlias.Text;

            if (ddlSegment1.SelectedValue != null && ddlSegment1.SelectedValue != "0")
            {
                customermasterDTO.Segment1 = ddlSegment1.SelectedValue.ToString();
            }
            else
            {
                ddlSegment1.SelectedValue = "0";
            }


            if (ddlSegment2.SelectedValue != null && ddlSegment2.SelectedValue != "0")
            {
                customermasterDTO.Segment2 = ddlSegment2.SelectedValue.ToString();
            }
            else
            {
                ddlSegment2.SelectedValue = "0";
            }

            //customermasterDTO.Segment1 = txtSegment1.Text;
            // customermasterDTO.Segment2 = txtSegment2.Text;

            if (ddlCustomerGroup.SelectedValue != null && ddlCustomerGroup.SelectedValue != "0")
            {
                customermasterDTO.AccountGroup = ddlCustomerGroup.SelectedValue.ToString();
            }
            else
            {
                ddlCustomerGroup.SelectedValue = "0";
            }


            if (ddlCPC.SelectedValue != null && ddlCPC.SelectedValue != "0")
            {
                customermasterDTO.CPCDetails = ddlCPC.SelectedValue.ToString();
            }
            else
            {
                ddlCPC.SelectedValue = "0";
            }

            //customermasterDTO.CPCDetails = txtCPCDetails.Text;


            if (ddlCustomerType.SelectedValue != null && ddlCustomerType.SelectedValue != "0")
            {
                customermasterDTO.CustomerType = ddlCustomerType.SelectedValue.ToString();
            }
            else
            {
                ddlCustomerType.SelectedValue = "0";
            }


            // customermasterDTO.CustomerType = txtCustomerType.Text;


            if (ddlIndustry1.SelectedValue != null && ddlIndustry1.SelectedValue != "0")
            {
                customermasterDTO.IndustryType1 = ddlIndustry1.SelectedValue.ToString();
            }
            else
            {
                ddlIndustry1.SelectedValue = "0";
            }

            //customermasterDTO.IndustryType1 = txtIndustryType1.Text;

            if (ddlIndustry2.SelectedValue != null && ddlIndustry2.SelectedValue != "0")
            {
                customermasterDTO.IndustryType2 = ddlIndustry2.SelectedValue.ToString();
            }
            else
            {
                ddlIndustry2.SelectedValue = "0";
            }


            //customermasterDTO.IndustryType2 = txtIndustryType2.Text;

            if (ddlIndustry3.SelectedValue != null && ddlIndustry3.SelectedValue != "0")
            {
                customermasterDTO.IndustryType3 = ddlIndustry3.SelectedValue.ToString();
            }
            else
            {
                ddlIndustry3.SelectedValue = "0";
            }

            //customermasterDTO.IndustryType3 = txtIndustryType3.Text;

            if (ddlIndustry4.SelectedValue != null && ddlIndustry4.SelectedValue != "0")
            {
                customermasterDTO.IndustryType4 = ddlIndustry4.SelectedValue.ToString();
            }
            else
            {
                ddlIndustry4.SelectedValue = "0";
            }


            //customermasterDTO.IndustryType4 = txtIndustryType4.Text;

            if (ddlIndustry5.SelectedValue != null && ddlIndustry5.SelectedValue != "0")
            {
                customermasterDTO.IndustryType5 = ddlIndustry5.SelectedValue.ToString();
            }
            else
            {
                ddlIndustry5.SelectedValue = "0";
            }
            // customermasterDTO.IndustryType5 = txtIndustryType4.Text;

            customermasterDTO.PriceCondition = txtPriceCondition.Text;
            customermasterDTO.Address1 = txtAddress1.Text;
            customermasterDTO.Address2 = txtAddress2.Text;
            customermasterDTO.Location = txtLocation.Text;
            customermasterDTO.DistributorName = txtDistributorName.Text;
            customermasterDTO.CustomerSAPNo = txtCustomerSAPNo.Text;

            if (ddlRegion.SelectedValue != null && ddlRegion.SelectedValue != "0")
            {
                customermasterDTO.RegionID = Convert.ToInt32(ddlRegion.SelectedValue.ToString());
            }
            else
            {
                ddlRegion.SelectedValue = "0";
            }

            if (ddlDistrict.SelectedValue != null && ddlDistrict.SelectedValue != "")
            {
                customermasterDTO.DistrictID = Convert.ToInt32(ddlDistrict.SelectedValue.ToString());
            }
            else
            {
                ddlDistrict.SelectedValue = "0";
            }

            customermasterDTO.Distributor = txtDistributor.Text;
            customermasterDTO.SalesEmployee = txtSalesEmployee.Text;
            customermasterDTO.ContactPerson = txtContactPerson.Text;

        

            customermasterDTO.Email = txtEmail.Text;
            customermasterDTO.PhoneNo = txtPhoneno.Text;
            customermasterDTO.MobileNo = txtMobileno.Text;
            customermasterDTO.LandLineNo = txtLandLineNo.Text;
            customermasterDTO.KeyDecisionInfluenceLevel = txtkey.Text;
            customermasterDTO.designationID = txtDesignation.Text;

            //if (ddlDesignation.SelectedValue != null && ddlDesignation.SelectedValue != "")
            //{
            //    customermasterDTO.designationID = Convert.ToInt32(ddlDesignation.SelectedValue.ToString());
            //}
            //else
            //{
            //    ddlDesignation.SelectedValue = "0";
            //}

            //customermasterDTO.MobileNo2 = txtMobileNo2.Text;
            //customermasterDTO.LandLineNo2 = txtLandLine2.Text;
            //customermasterDTO.KeyDecisionInflulevel = txtKey2.Text;
            customermasterDTO.EccNo = txtEccNo.Text;
            customermasterDTO.ExciseRegNo = txtExciseRegNo.Text;
            customermasterDTO.Exciserange = txtExciserange.Text;
            customermasterDTO.ExciseDivision = txtExcisedivision.Text;
            customermasterDTO.ExciseCommissionrate = txtExciseCommissionerate.Text;
            customermasterDTO.ExciseIndicator = txtExciseIndicator.Text;
            customermasterDTO.CSTNumber = txtCSTNumber.Text;
            customermasterDTO.VATNumberorLST = txtVATNumberOrLST.Text;
            customermasterDTO.PermanentAccNo = txtPermanentAcNo.Text;
            customermasterDTO.PANReferenceNo = txtPanReferenceNo.Text;


            if (ddlCountry.SelectedValue != null && ddlCountry.SelectedValue != "0")
            {
                customermasterDTO.CountryID = Convert.ToInt32(ddlCountry.SelectedValue.ToString());
            }
            else
            {
                ddlCountry.SelectedValue = "0";
            }

            customermasterDTO.BankKey = txtBankkey.Text;
            customermasterDTO.BankAccNo = txtBankAcNo.Text;
            customermasterDTO.StreetName = txtStreetName.Text;
            customermasterDTO.City = txtCity.Text;
            customermasterDTO.BankBranch = txtBankBranch.Text;
            customermasterDTO.MICR = txtMICR.Text;
            customermasterDTO.IFSC = txtIFSC.Text;
            customermasterDTO.BatchAndExpiryPrint = txtBatchExpiryPrint.Text;
            customermasterDTO.ReceivingPoint = txtReceivingPoint.Text;
            customermasterDTO.UnloadingPoint = txtUnloadingPoint.Text;
            customermasterDTO.DepartmentNo = txtDepartmentNo.Text;
            customermasterDTO.FSSAILicense = txtFSSAILicense.Text;
            customermasterDTO.ValidFrom = txtValidfrom.Text;
            customermasterDTO.ValidTo = txtValidto.Text;
            int result = 0;
            if (Convert.ToInt32(txtCustomerId.Text) > 0)
            {
                //update
                result = customermasterPresenter.UpdateCustomer(customermasterDTO);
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
                DataSet result1 = customermasterPresenter.InsertCustomer(customermasterDTO);
                txtCustomerId.Text = result1.Tables[0].Rows[0]["CustomerID"].ToString();

                if (Convert.ToInt32(txtCustomerId.Text) > 0)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Record Inserted Successfully!!!')", true);
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Oops some error occured!!!')", true);
                }
            }
        }
        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("CustomerList.aspx");
        }
        protected void btnSave1_Click(object sender, EventArgs e)
        {
            SaveCustomer();
        }

        protected void btnSave2_Click(object sender, EventArgs e)
        {
            SaveCustomer();
        }

        protected void btnSave3_Click(object sender, EventArgs e)
        {
            SaveCustomer();
        }

        //protected void btnSave4_Click(object sender, EventArgs e)
        //{
        //    SaveCustomer();
        //}

        protected void btnSave5_Click(object sender, EventArgs e)
        {
            SaveCustomer();
        }

        protected void ddlRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillDistrict(ddlRegion.SelectedValue.ToString());
        }

        private void FillDistrict(string p)
        {

            DataSet ds1 = new DataSet();
            customermasterDTO.p = Convert.ToInt32(p.ToString());
            ds1 = customermasterPresenter.FillDistrict(customermasterDTO);
            ddlDistrict.DataSource = ds1.Tables[0];

            ddlDistrict.DataTextField = "DistrictName";
            ddlDistrict.DataValueField = "DistrictID";
            ddlDistrict.DataBind();
            ddlDistrict.Items.Insert(0, new ListItem("--Select District--", "0"));

        }

     


        protected void lnkButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("ContactPerson.aspx?FromOtherPage="+"true");
        }

        //[System.Web.Script.Services.ScriptMethod()]
        //[System.Web.Services.WebMethod]
        //public static List<string> GetContactName(string prefixText, int count)
        //{

        //    DataSet dsDetails = new DataSet();
        //    SqlParameter[] parameter = new SqlParameter[2];

        //    parameter[0] = new SqlParameter("@prefixText", prefixText);
        //    parameter[1] = new SqlParameter("@selectDetails", null);
        //    dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_GetContactName", parameter);
        //    List<string> customername = new List<string>();
        //    string cName;
        //    foreach (DataRow row in dsDetails.Tables[0].Rows)
        //    {

        //        cName = row["ContactPerson"].ToString();
        //        customername.Add(cName);
        //    }

        //    return customername;
        //}

        //protected void txtContactPerson_TextChanged(object sender, EventArgs e)
        //{
        //    DataSet ds = new DataSet();
        //    string sp_name = "Proc_CEMSMFPL_ContactData";  
        //    SqlParameter[] param = new SqlParameter[1];
        //    param[0] = new SqlParameter("@ContactPerson", txtContactPerson.Text);

        //    try
        //    {
        //        ds = DBConnection.ExecuteDataSetSPDB(sp_name, param);

        //        if (ds.Tables[0].Rows.Count > 0)
        //        {
        //            txtEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
        //            txtPhoneno.Text = ds.Tables[0].Rows[0]["PhoneNo"].ToString();
        //            txtMobileno.Text = ds.Tables[0].Rows[0]["MobileNo"].ToString();
        //            txtLandLineNo.Text = ds.Tables[0].Rows[0]["LandLineNo"].ToString();
        //            txtDesignation.Text = ds.Tables[0].Rows[0]["Designation"].ToString();
             
        //        }
        //    }

        //    catch
        //    {
        //        throw;
        //    }

        //}
    }
}



