using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CEMS.DataAccess;
using CEMS.DTO;
using System.Data;
using System.Data.SqlClient;
using CEMS.Utility.DataAccessUtility;
using System.Configuration;
using CEMS.WebView.UserControls;
using System.IO;
using System.Net;
using System.Xml;
using System.Text;

namespace CEMS.WebView
{
    public partial class CustomerMaster1 : System.Web.UI.Page
    {
        CustomerMaster1DataAccess customerMaster1DataAccess = new CustomerMaster1DataAccess();
        CustomerMasterDTO customermasterDTO = new CustomerMasterDTO();
        protected void Page_Load(object sender, EventArgs e)

        {
            if (!IsPostBack)
            {
                Label lblPagetitle = (Label)Master.FindControl("lblPagetitle");
                lblPagetitle.Text = "Customer Master";
                SetData();

                hfUserID.Value = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
                txtDistributor.Text = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Name"];



                FillCustomerType();
                FillDDShiptoData();


                var customerId = Request.QueryString["id"];
                byte[] data = Convert.FromBase64String(customerId);
                string decodedString = Encoding.UTF8.GetString(data);


                txtCustomerId.Text = decodedString;
                if (Convert.ToInt32(decodedString) > 0)
                {
                    SetCustomerData(Convert.ToInt32(decodedString));

                }

                else
                {
                    GetDistributorName();
                    FillSalesEmployee();
                }
                if (Request.QueryString["CommandType"] == "View")
                {

                    var customerid = Convert.ToInt32(decodedString);
                    txtCustomerId.Text = decodedString;

                    btnSubmit.Visible = false;
                    txtCustomerName.Enabled = false;
                    txtAlias.Enabled = false;
                    txtAlias2.Enabled = false;
                    ddlSegment1.Enabled = false;
                    ddlSegment2.Enabled = false;
                    ddlCustomerGroup.Enabled = false;
                    ddlCPC.Enabled = false;
                    ddlCustomerType.Enabled = false;
                    ddlIndustry1.Enabled = false;
                    ddlIndustry2.Enabled = false;
                    ddlIndustry3.Enabled = false;
                    ddlIndustry4.Enabled = false;
                  
                    txtPriceCondition.Enabled = false;
                    ddlCustomerStatus.Enabled = false;
                    txtAddress1.Enabled = false;
                    txtAddress2.Enabled = false;
                    txtLocation.Enabled = false;
                    ddlRegion.Enabled = false;
                    ddlDistrict.Enabled = false;
                    txtDistributor.Enabled = false;
                  
                    ddlSalesEmployee.Enabled = false;
                    txtCustomerSAPNo.Enabled = false;
            
                    txtEmail.Enabled = false;
                    txtPhone.Enabled = false;
                    txtMobile.Enabled = false;


                    //Commented For GST 12/06/2017
                    //txtEccNo.Enabled = false;
                    //txtExciseRegNo.Enabled = false;
                    //txtExciserange.Enabled = false;
                    //txtExcisedivision.Enabled = false;
                    //txtExciseCommissionerate.Enabled = false;
                    //txtExciseIndicator.Enabled = false;
                    //txtCSTNumber.Enabled = false;
                    //txtVATNumberOrLST.Enabled = false;

                    txtPermanentAcNo.Enabled = false;
                    txtPanReferenceNo.Enabled = false;
                    txtTermsofPayment.Enabled = false;
                    txtBankName.Enabled = false;
                    ddlCountry.Enabled = false;
                    txtBankkey.Enabled = false;
                    txtBankAcNo.Enabled = false;
                    txtStreetName.Enabled = false;
                    txtCity.Enabled = false;
                    txtBankBranch.Enabled = false;
                    txtMICR.Enabled = false;
                    txtIFSC.Enabled = false;
                    txtBatchExpiryPrint.Enabled = false;
                    txtReceivingPoint.Enabled = false;
                    txtUnloadingPoint.Enabled = false;
                    txtDepartmentNo.Enabled = false;

                    txtFSSAILicense.Enabled = false;
                    txtValidfrom.Enabled = false;
                    txtValidto.Enabled = false;

                
                }

               


            }



        }

       

        private void FillData(int id)
        {
            DataSet ds = customerMaster1DataAccess.GetContactDetails(id);
            if (Common.IsValidDataSet(ds))
            {
                gvContactCustomer.DataSource = ds;
                gvContactCustomer.DataBind();

            }
            else
            {
                gvContactCustomer.DataSource = null;
                gvContactCustomer.DataBind();
            }
        }



        private void SetCustomerData(int id)
        {
            #region Step 1
           

            //var customerId1 = Convert.ToInt32(decodedString);
            txtCustomerId.Text = Convert.ToString(id);
            if (id > 0)
            {
                FillData(id);
            }
            DataSet ds = customerMaster1DataAccess.GetCustomerDetailsById(id);

            txtCustomerId.Text = ds.Tables[0].Rows[0]["CustomerID"].ToString();
            txtCustomerName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
            txtAlias.Text = ds.Tables[0].Rows[0]["Alias"].ToString();
            txtAlias2.Text = ds.Tables[0].Rows[0]["Alias2"].ToString();
            txtpincode.Text = ds.Tables[0].Rows[0]["pincode"].ToString();
            txtCustomerSAPNo.Text = ds.Tables[0].Rows[0]["CustomerSAPNo"].ToString();
            try
            {

                ddlSegment1.SelectedValue = ds.Tables[0].Rows[0]["segment1"].ToString();

            }
            catch
            {

            }
            try
            {

                ddlSegment2.SelectedValue = ds.Tables[0].Rows[0]["segment2"].ToString();
                FillSegment1(Convert.ToInt32(ddlSegment2.SelectedValue));
            }
            catch
            {

            }
            try
            {
                ddlCustomerGroup.SelectedValue = ds.Tables[0].Rows[0]["AccountGroup"].ToString();
            }
            catch
            {

            }
            try
            {
                ddlCPC.SelectedValue = ds.Tables[0].Rows[0]["CPCDetails"].ToString();
            }
            catch
            {

            }
            try
            {
                ddlCustomerType.SelectedValue = ds.Tables[0].Rows[0]["CustomerType"].ToString();
            }
            catch
            {

            }
            try
            {
                FillSubSegment(Convert.ToInt32(ddlSegment1.SelectedValue.ToString()));
                ddlIndustry1.SelectedValue = ds.Tables[0].Rows[0]["IndustryType1"].ToString();

            }
            catch
            {

            }
            try
            {
                ddlIndustry2.SelectedValue = ds.Tables[0].Rows[0]["IndustryType2"].ToString();
            }
            catch
            {

            }
            try
            {
                ddlIndustry3.SelectedValue = ds.Tables[0].Rows[0]["IndustryType3"].ToString();
            }
            catch
            {

            }
            try
            {
                ddlIndustry4.SelectedValue = ds.Tables[0].Rows[0]["IndustryType4"].ToString();
            }
            catch
            {

            }
            //    ddlIndustry5.SelectedValue = ds.Tables[0].Rows[0]["IndustryType5"].ToString();
            txtPriceCondition.Text = ds.Tables[0].Rows[0]["PriceCondition"].ToString();
            try
            {
                ddlCustomerStatus.SelectedValue = ds.Tables[0].Rows[0]["CustomerStatus"].ToString();

            }
            catch
            {

            }
            #endregion

            #region Step2
            txtAddress1.Text = ds.Tables[0].Rows[0]["Address1"].ToString();
            txtAddress2.Text = ds.Tables[0].Rows[0]["Address2"].ToString();
            txtLocation.Text = ds.Tables[0].Rows[0]["Location"].ToString();
            try
            {
                ddlRegion.SelectedValue = ds.Tables[0].Rows[0]["Region"].ToString();
            }
            catch
            {

            }
            FillDistrict(ddlRegion.SelectedValue);
            try
            {
                ddlDistrict.SelectedValue = ds.Tables[0].Rows[0]["DistrictID"].ToString();
            }
            catch
            {

            }
            txtDistributor.Text = ds.Tables[0].Rows[0]["DealerID"].ToString();
            FillDistributorName();
            try
            {
                ddlDistributorName.SelectedValue = ds.Tables[0].Rows[0]["DealerID"].ToString();

                if (ds.Tables[0].Rows[0]["DealerID"].ToString() != "1")
                {
                    ddlDistributorName.Enabled = false;
                }
                else
                {
                    ddlDistributorName.Enabled = true;
                }
            }
            catch
            {

            }
            FillSalesEmployee();
            try
            {
                ddlSalesEmployee.SelectedValue = ds.Tables[0].Rows[0]["SalesEmployee"].ToString();
            }
            catch (Exception)
            {

                throw;
            }

            #endregion

            #region Step3
            //txtContactPerson.Text = ds.Tables[0].Rows[0]["ContactPerson"].ToString();

            txtEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
            txtPhone.Text = ds.Tables[0].Rows[0]["PhoneNo"].ToString();
            txtMobile.Text = ds.Tables[0].Rows[0]["MobileNo"].ToString();

            #endregion


            #region step5

            //Commented For GST 12/06/2017
            //txtEccNo.Text = ds.Tables[0].Rows[0]["EccNo"].ToString();
            //txtExciseRegNo.Text = ds.Tables[0].Rows[0]["ExciseRegNo"].ToString();
            //txtExciserange.Text = ds.Tables[0].Rows[0]["Exciserange"].ToString();
            //txtExcisedivision.Text = ds.Tables[0].Rows[0]["ExciseDivision"].ToString();
            //txtExciseCommissionerate.Text = ds.Tables[0].Rows[0]["ExciseCommissionrate"].ToString();
            //txtExciseIndicator.Text = ds.Tables[0].Rows[0]["ExciseIndicator"].ToString();
            //txtCSTNumber.Text = ds.Tables[0].Rows[0]["CSTNumber"].ToString();
            //txtVATNumberOrLST.Text = ds.Tables[0].Rows[0]["VATNumberorLST"].ToString();
            txtPermanentAcNo.Text = ds.Tables[0].Rows[0]["PermanentAccNo"].ToString();
            txtPanReferenceNo.Text = ds.Tables[0].Rows[0]["PANReferenceNo"].ToString();
            txtGSTIN.Text = ds.Tables[0].Rows[0]["GSTIN"].ToString();
            ddlIsGST.SelectedValue = ds.Tables[0].Rows[0]["GSTRegistered"].ToString() == "False" ? "0" : "1";
            ddlIsSEZ.SelectedValue = ds.Tables[0].Rows[0]["SEZCustomer"].ToString() == "False" ? "0" : "1";
            try
            {
               
                txtTermsofPayment.Text = ds.Tables[0].Rows[0]["PaymentTermID"].ToString();
            }
            catch
            {

            }
            #endregion

            #region step6
            try
            {
                ddlCountry.SelectedValue = ds.Tables[0].Rows[0]["Country"].ToString();
            }
            catch
            {

            }
            txtBankName.Text = ds.Tables[0].Rows[0]["BankName"].ToString();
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
            try
            {
                txtValidfrom.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["ValidFrom"].ToString()).ToString("dd MMM yyyy");
            }
            catch
            {
            }
            try
            {
                txtValidto.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["ValidTo"].ToString()).ToString("dd MMM yyyy");
            }
            catch
            {
            }

            #endregion


        }

        private void SetData()
        {
            FillCountry(ddlCountry);
            FillRegion();
            // FillSegment1();
            FillSegment2();
            FillCPC();
            FillCustomerType();
            FillCustomerGroup();

            // FillIndustryDD(ddlIndustry1);
            FillIndustryDD(ddlIndustry2);
            FillIndustryDD(ddlIndustry3);
            FillIndustryDD(ddlIndustry4);
            //   FillIndustryDD(ddlIndustry5);
            FillStatus();
            FillDistributorName();
            FillShipState();
            ddlShiptoname.Visible = true;
            txtShipttoName.Visible = false;
            autoCustomerName.ContextKey = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerID"].ToString();

        }



        private void FillCountry(DropDownList ddl)
        {
            DataSet ds1 = new DataSet();
            ds1 = customerMaster1DataAccess.FillCountry();
            try
            {
                if (Common.IsValidDataSet(ds1))
                {
                    ddlCountry.DataSource = ds1.Tables[0];
                    ddlCountry.DataTextField = "Country";
                    ddlCountry.DataValueField = "CountryID";
                    ddlCountry.DataBind();
                }
                else
                {
                    ddlCountry.DataSource = null;
                    ddlCountry.DataBind();
                }
                ddlCountry.Items.Insert(0, new ListItem("Select Country", "0"));
            }
            catch
            {

            }

        }

        private void GetDistributorName()
        {
            customermasterDTO.UserID = hfUserID.Value;
            DataSet ds = customerMaster1DataAccess.GetDistributrName(customermasterDTO);
            try
            {


                ddlDistributorName.SelectedValue = ds.Tables[0].Rows[0]["DealerID"].ToString();
                if (ds.Tables[0].Rows[0]["DealerID"].ToString() == "1" && ds.Tables[0].Rows[0]["IsManufacturer"].ToString() == "True")
                {
                    ddlDistributorName.Enabled = true;
                }
                else
                {
                    ddlDistributorName.Enabled = false;


                }
            }
            catch
            {
            }

        }


        private void FillIndustryDD(DropDownList ddl)
        {

            DataSet ds = customerMaster1DataAccess.FillIndustry();
            try
            {
                if (Common.IsValidDataSet(ds))
                {
                    ddl.DataSource = ds;
                    ddl.DataValueField = "IndustryTypeId";
                    ddl.DataTextField = "IndustryType";
                    ddl.DataBind();
                }
                else
                {
                    ddl.DataSource = null;
                    ddl.DataBind();
                }

            }
            catch
            {

            }

            // ddl.Items.Insert(0, new ListItem("Select Industry", "0"));
        }


        private void FillRegion()
        {

            DataSet ds1 = new DataSet();
            ds1 = customerMaster1DataAccess.FillRegion();
            try
            {
                if (Common.IsValidDataSet(ds1))
                {
                    ddlRegion.DataSource = ds1.Tables[0];


                    ddlRegion.DataTextField = "State";
                    ddlRegion.DataValueField = "Region_Code";
                    ddlRegion.DataBind();
                }
                else
                {
                    ddlRegion.DataSource = null;
                    ddlRegion.DataBind();
                }
            }
            catch
            {

            }

        }


        private void FillDistrict(string p)
        {

            DataSet ds1 = new DataSet();
            customermasterDTO.p = Convert.ToInt32(p.ToString());
            ds1 = customerMaster1DataAccess.FillDistrict(customermasterDTO);
            try
            {
                if (Common.IsValidDataSet(ds1))
                {
                    ddlDistrict.DataSource = ds1.Tables[0];

                    ddlDistrict.DataTextField = "Name";
                    ddlDistrict.DataValueField = "CityCode";
                    ddlDistrict.DataBind();
                }
                else
                {
                    ddlDistrict.DataSource = null;
                    ddlDistrict.DataBind();
                }
            }
            catch
            {

            }
   

        }


        private void FillSegment1(int Segent2ID)
        {

            DataSet ds1 = new DataSet();

            ds1 = customerMaster1DataAccess.FillSegment1(Segent2ID);
            try
            {
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    ddlSegment1.DataSource = ds1.Tables[0];


                    ddlSegment1.DataTextField = "Segment";
                    ddlSegment1.DataValueField = "ID";
                    ddlSegment1.DataBind();
                }
                else
                {
                    ddlSegment1.DataSource = null;
                    ddlSegment1.DataBind();
                }
            }
            catch
            {

            }

            // ddlSegment1.Items.Insert(0, new ListItem("Select Segment1", "0"));
        }


        private void FillSegment2()
        {

            DataSet ds1 = new DataSet();
            ds1 = customerMaster1DataAccess.FillSegment2();
            try
            {
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    ddlSegment2.DataSource = ds1.Tables[0];


                    ddlSegment2.DataTextField = "Segment";
                    ddlSegment2.DataValueField = "ID";
                    ddlSegment2.DataBind();
                }
                else
                {
                    ddlSegment2.DataSource = null;
                    ddlSegment2.DataBind();
                }
            }
            catch
            {

            }

          
        }

        private void FillCPC()
        {

            DataSet ds1 = new DataSet();
            ds1 = customerMaster1DataAccess.FillCPC();
            try
            {
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    ddlCPC.DataSource = ds1.Tables[0];


                    ddlCPC.DataTextField = "GroupName";
                    ddlCPC.DataValueField = "ID";
                    ddlCPC.DataBind();
                }
                else
                {
                    ddlCPC.DataSource = null;
                    ddlCPC.DataBind();
                }
            }
            catch
            {

            }

            /// ddlCPC.Items.Insert(0, new ListItem("Select CPC", "0"));
        }




        private void FillCustomerType()
        {
            DataSet ds1 = new DataSet();
            ds1 = customerMaster1DataAccess.FillCustomerType();
            try
            {
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    ddlCustomerType.DataSource = ds1.Tables[0];


                    ddlCustomerType.DataTextField = "SapKey";
                    ddlCustomerType.DataValueField = "SapKeyID";
                    ddlCustomerType.DataBind();
                }
                else
                {
                    ddlCustomerGroup.DataSource = null;
                    ddlCustomerGroup.DataBind();
                }
            }
            catch
            {

            }


            //  ddlCustomerType.Items.Insert(0, new ListItem("Select CustomerType", "0"));
        }

        private void FillDistributorName()
        {
            string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            string did = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["Designation"].ToString();
            if (DealerId == "1")
            {
                if (did != "1")
                {
                    DataSet ds1 = new DataSet();
                    try
                    {
                        string uid = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"].ToString();
                        customermasterDTO.UserID = uid;
                        ds1 = customerMaster1DataAccess.FillDistributorName(customermasterDTO);
                        if (ds1.Tables[0].Rows.Count > 0)
                        {
                            ddlDistributorName.DataSource = ds1.Tables[0];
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
                    catch
                    {

                    }


                }
                else
                {

                    DataSet ds1 = new DataSet();

                    try
                    {
                        ds1 = customerMaster1DataAccess.FillDistributorName1();
                        if (ds1.Tables[0].Rows.Count > 0)
                        {
                            ddlDistributorName.DataSource = ds1.Tables[0];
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
                    catch
                    {

                    }

                }
            }
            else
            {
                DataSet ds1 = new DataSet();
                try
                {
                    ds1 = customerMaster1DataAccess.FillDistributorName1();
                    if (ds1.Tables[0].Rows.Count > 0)
                    {
                        ddlDistributorName.DataSource = ds1.Tables[0];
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
                catch
                {

                }


            }

        }



        private void FillCustomerGroup()
        {
            string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            DataSet ds1 = new DataSet();
            customermasterDTO.DealerID = Convert.ToInt32(DealerId);
            ds1 = customerMaster1DataAccess.FillCustomerGroup(customermasterDTO);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlCustomerGroup.DataSource = ds1.Tables[0];

                ddlCustomerGroup.DataTextField = "CustomerGroupName";
                ddlCustomerGroup.DataValueField = "CustomerGroupID";
                ddlCustomerGroup.DataBind();
            }
            //  ddlCustomerGroup.Items.Insert(0, new ListItem("Select CustomerGroup", "0"));
        }


        private void FillStatus()
        {

            DataSet ds1 = new DataSet();
            ds1 = customerMaster1DataAccess.FillStatusddl();
            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlCustomerStatus.DataSource = ds1.Tables[0];


                ddlCustomerStatus.DataTextField = "CustomerStatus";
                ddlCustomerStatus.DataValueField = "CustomerStatusID";
                ddlCustomerStatus.DataBind();
            }
            // ddlCustomerStatus.Items.Insert(0, new ListItem("Select Status", "0"));
        }

        protected void ddlRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillDistrict(ddlRegion.SelectedValue.ToString());
        }

        private void ClearData()
        {

            txtCustomerName.Text = "";
            txtAlias.Text = "";
            txtAlias2.Text = "";
            ddlSegment1.SelectedIndex = -1;
            ddlSegment2.SelectedIndex = -1;
            ddlCustomerGroup.SelectedIndex = -1;

            ddlCPC.SelectedIndex = -1;
            //ddlTermofPayment.SelectedIndex = -1;
            txtTermsofPayment.Text = "";

            ddlCustomerType.SelectedIndex = -1;

            ddlIndustry1.SelectedIndex = -1;
            ddlIndustry2.SelectedIndex = -1;
            ddlIndustry3.SelectedIndex = -1;
            ddlIndustry4.SelectedIndex = -1;
            //    ddlIndustry5.SelectedIndex = 0;
            txtPriceCondition.Text = "";
            ddlCustomerStatus.SelectedIndex = -1;



            txtAddress1.Text = "";
            txtAddress2.Text = "";
            txtLocation.Text = "";
            ddlRegion.SelectedIndex = -1;
            ddlDistrict.SelectedIndex = -1;
            txtDistributor.Text = "";
            ddlSalesEmployee.SelectedIndex = 0;
            txtCustomerSAPNo.Text = "";


            txtEmail.Text = "";
            txtPhone.Text = "";
            txtMobile.Text = "";




            //Commented For GST 12/06/2017
            // txtEccNo.Text = "";
            //txtExciseRegNo.Text = "";
            //txtExciserange.Text = "";
            //txtExcisedivision.Text = "";
            //txtExciseCommissionerate.Text = "";
            //txtExciseIndicator.Text = "";
            //txtCSTNumber.Text = "";
            //txtVATNumberOrLST.Text = "";
            txtPermanentAcNo.Text = "";
            txtPanReferenceNo.Text = "";

            ddlCountry.SelectedIndex = -1;
            txtBankName.Text = "";
            txtBankkey.Text = "";
            txtBankAcNo.Text = "";
            txtStreetName.Text = "";
            txtCity.Text = "";
            txtBankBranch.Text = "";
            txtMICR.Text = "";
            txtIFSC.Text = "";
            txtBatchExpiryPrint.Text = "";
            txtReceivingPoint.Text = "";
            txtUnloadingPoint.Text = "";
            txtDepartmentNo.Text = "";

            txtFSSAILicense.Text = "";
            txtValidfrom.Text = "";
            txtValidto.Text = "";
            txtpincode.Text = "";

        }

        private void SaveCustomer()
        {
            Adress adrs = new Adress();
            adrs.Address = txtAddress1.Text + txtAddress2.Text;
            adrs.GeoCode();
            //string lat = adrs.Latitude;
            //string lng = adrs.Longitude;
            customermasterDTO.lat = adrs.Latitude;
            customermasterDTO.lng = adrs.Longitude;

            string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
            customermasterDTO.UserID= Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            customermasterDTO.DealerID = Convert.ToInt32(ddlDistributorName.SelectedValue.ToString());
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
                customermasterDTO.Segment1 = "0";
            }


            if (ddlSegment2.SelectedValue != null && ddlSegment2.SelectedValue != "0")
            {
                customermasterDTO.Segment2 = ddlSegment2.SelectedValue.ToString();
            }
            else
            {
                customermasterDTO.Segment2 = "0";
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
                customermasterDTO.AccountGroup = "0";
                ddlCustomerGroup.SelectedValue = "0";
            }


            if (ddlCPC.SelectedValue != null && ddlCPC.SelectedValue != "0")
            {
                customermasterDTO.CPCDetails = ddlCPC.SelectedValue.ToString();
            }
            else
            {
                ddlCPC.SelectedValue = "0";
                customermasterDTO.CPCDetails = "0";
            }

            //customermasterDTO.CPCDetails = txtCPCDetails.Text;


            if (ddlCustomerType.SelectedValue != null && ddlCustomerType.SelectedValue != "0")
            {
                customermasterDTO.CustomerType = ddlCustomerType.SelectedValue.ToString();
            }
            else
            {
                ddlCustomerType.SelectedValue = "0";
                customermasterDTO.CustomerType = "0";
            }


            // customermasterDTO.CustomerType = txtCustomerType.Text;


            if (ddlIndustry1.SelectedValue != null && ddlIndustry1.SelectedValue != "0")
            {
                customermasterDTO.IndustryType1 = ddlIndustry1.SelectedValue.ToString();
            }
            else
            {
                ddlIndustry1.SelectedValue = "0";
                customermasterDTO.IndustryType1 = "0";

            }

            //customermasterDTO.IndustryType1 = txtIndustryType1.Text;

            if (ddlIndustry2.SelectedValue != null && ddlIndustry2.SelectedValue != "0")
            {
                customermasterDTO.IndustryType2 = ddlIndustry2.SelectedValue.ToString();
            }
            else
            {
                ddlIndustry2.SelectedValue = "0";
                customermasterDTO.IndustryType2 = "0";
            }


            //customermasterDTO.IndustryType2 = txtIndustryType2.Text;

            if (ddlIndustry3.SelectedValue != null && ddlIndustry3.SelectedValue != "0")
            {
                customermasterDTO.IndustryType3 = ddlIndustry3.SelectedValue.ToString();
            }
            else
            {
                ddlIndustry3.SelectedValue = "0";
                customermasterDTO.IndustryType3 = "0";
            }

            //customermasterDTO.IndustryType3 = txtIndustryType3.Text;

            if (ddlIndustry4.SelectedValue != null && ddlIndustry4.SelectedValue != "0")
            {
                customermasterDTO.IndustryType4 = ddlIndustry4.SelectedValue.ToString();
            }
            else
            {
                ddlIndustry4.SelectedValue = "0";
                customermasterDTO.IndustryType4 = "0";
            }


            //customermasterDTO.IndustryType4 = txtIndustryType4.Text;

            //if (ddlIndustry5.SelectedValue != null && ddlIndustry5.SelectedValue != "0")
            //{
            //    customermasterDTO.IndustryType5 = ddlIndustry5.SelectedValue.ToString();
            //}
            //else
            //{
            //    ddlIndustry5.SelectedValue = "0";
            //}
            // customermasterDTO.IndustryType5 = txtIndustryType4.Text;

            customermasterDTO.PriceCondition = txtPriceCondition.Text;

            if (ddlCustomerStatus.SelectedValue != null && ddlCustomerStatus.SelectedValue != "0")
            {
                customermasterDTO.CustomerStatus = ddlCustomerStatus.SelectedValue.ToString();
            }
            else
            {
                ddlCustomerStatus.SelectedValue = "0";
                customermasterDTO.CustomerStatus = "0";
            }
            customermasterDTO.Address1 = txtAddress1.Text;
            customermasterDTO.Address2 = txtAddress2.Text;
            customermasterDTO.Location = txtLocation.Text;
            //  customermasterDTO.DistributorName = txtDistributorName.Text;

            if (ddlDistributorName.SelectedValue != null && ddlDistributorName.SelectedValue != "0")
            {
                customermasterDTO.DistributorName = ddlDistributorName.SelectedValue.ToString();
            }
            else
            {
                ddlDistributorName.SelectedValue = "0";
                customermasterDTO.DistributorName = "0";

            }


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

            if (ddlSalesEmployee.SelectedValue != "")
            {
                customermasterDTO.SalesEmployee = ddlSalesEmployee.SelectedValue;
            }
            else
            {
                customermasterDTO.SalesEmployee = "0";
            }
            //customermasterDTO.ContactPerson = txtContactPerson.Text;
            customermasterDTO.Email = txtEmail.Text;
            customermasterDTO.MobileNo = txtMobile.Text;
            customermasterDTO.PhoneNo = txtPhone.Text;




            //Commented For GST 12/06/2017
            //customermasterDTO.EccNo = txtEccNo.Text;
            //customermasterDTO.ExciseRegNo = txtExciseRegNo.Text;
            //customermasterDTO.Exciserange = txtExciserange.Text;
            //customermasterDTO.ExciseDivision = txtExcisedivision.Text;
            //customermasterDTO.ExciseCommissionrate = txtExciseCommissionerate.Text;
            //customermasterDTO.ExciseIndicator = txtExciseIndicator.Text;
            //customermasterDTO.CSTNumber = txtCSTNumber.Text;
            //customermasterDTO.VATNumberorLST = txtVATNumberOrLST.Text;
            customermasterDTO.PermanentAccNo = txtPermanentAcNo.Text;
            customermasterDTO.PANReferenceNo = txtPanReferenceNo.Text;
            
            customermasterDTO.IsSEZCustomer =ddlIsSEZ.SelectedValue=="0"?false:true;
            customermasterDTO.GSTRegistered = ddlIsGST.SelectedValue == "0" ? false : true;
            customermasterDTO.GSTN = txtGSTIN.Text.ToString();


            if (ddlCountry.SelectedValue != null && ddlCountry.SelectedValue != "0")
            {
                customermasterDTO.CountryID = Convert.ToInt32(ddlCountry.SelectedValue.ToString());
            }
            else
            {
                ddlCountry.SelectedValue = "0";
            }

            //if (ddlTermofPayment.SelectedValue != null && ddlTermofPayment.SelectedValue != "0")
            if (txtTermsofPayment.Text != "")
            {
                customermasterDTO.PaymentTermID = txtTermsofPayment.Text;
            }
            else
            {
                customermasterDTO.PaymentTermID = "0";
            }

            customermasterDTO.BankName = txtBankName.Text;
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
            if (txtValidfrom.Text != "")
            {
                customermasterDTO.ValidFrom = txtValidfrom.Text;
            }
            else
            {
                customermasterDTO.ValidFrom = "";
            }

            if (txtValidto.Text != "")
            {
                customermasterDTO.ValidTo = txtValidto.Text;
            }
            else
            {
                customermasterDTO.ValidTo = "";
            }

            customermasterDTO.Pincode = txtpincode.Text;
            customermasterDTO.Alias2 = txtAlias2.Text;
            int result = 0;
           
            if (Convert.ToInt32(txtCustomerId.Text) > 0)
            {

                //update
                result = customerMaster1DataAccess.UpdateCustomer(customermasterDTO);
                if (result == 1)
                {
                    InsertShipToDetail();

                    uscMsgBox1.AddMessage1("Record Updated Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");
                }
                else
                {

                    uscMsgBox1.AddMessage("Please check the data you are entering ,Somthing Went wrong", uscMsgBox.enmMessageType.Error);
                }
            }
            else
            {


                DataSet result1 = customerMaster1DataAccess.InsertCustomer(customermasterDTO);

                txtCustomerId.Text = result1.Tables[0].Rows[0]["CustomerID"].ToString();

                if (Convert.ToInt32(txtCustomerId.Text) > 0)
                {
                    InsertShipToDetail();

                    uscMsgBox1.AddMessage1("Record Inserted Successfully!!!", uscMsgBox.enmMessageType.Success, true, "");
                }
                else
                {

                    uscMsgBox1.AddMessage("Please check the data you are entering ,Somthing Went wrong", uscMsgBox.enmMessageType.Error);
                }
            }
        }
        private void InsertShipToDetail()
        {
            if (ddlShiptoname.SelectedValue != "")
            {

                customermasterDTO.ShiptoID = Convert.ToInt32(ddlShiptoname.SelectedValue);
                customermasterDTO.shiptoName = ddlShiptoname.SelectedItem.Text;
                customermasterDTO.ShiptoMobileNo = txtToMobilNo.Text;
                customermasterDTO.ShiptoStateID = ddlShipToState.SelectedValue;
                customermasterDTO.ShiptoDistrict = ddlshipToDstrict.SelectedValue;
                customermasterDTO.ShiptoLocation = ShipToLocation.Text;
                customermasterDTO.ShiptoAddress1 = ShipToAddress1.Text;
                customermasterDTO.ShiptoAddress2 = ShipToAddress2.Text;
                customermasterDTO.CustomerID = txtCustomerId.Text;
                customermasterDTO.ShiptoPhoneNo = txtShipPhoneNo.Text;
                bool result = customerMaster1DataAccess.UpdateShipToDetails(customermasterDTO);
            }
            else if (txtShipttoName.Text != "")
            {
                customermasterDTO.ShiptoID = Convert.ToInt32(txtShiptToID.Text);

                customermasterDTO.shiptoName = txtShipttoName.Text;
                customermasterDTO.ShiptoMobileNo = txtToMobilNo.Text;
                customermasterDTO.ShiptoStateID = ddlShipToState.SelectedValue;
                customermasterDTO.ShiptoDistrict = ddlshipToDstrict.SelectedValue;
                customermasterDTO.ShiptoLocation = ShipToLocation.Text;
                customermasterDTO.ShiptoAddress1 = ShipToAddress1.Text;
                customermasterDTO.ShiptoAddress2 = ShipToAddress2.Text;
                customermasterDTO.CustomerID = txtCustomerId.Text;
                customermasterDTO.ShiptoPhoneNo = txtShipPhoneNo.Text;
                DataSet resultShipto = customerMaster1DataAccess.InsertShiptoDetails(customermasterDTO);
            }
            else
            {

            }

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SaveCustomer();
            FindCoordinates(ddlRegion.SelectedItem.Text, ddlDistrict.SelectedItem.Text, txtCustomerId.Text, txtpincode.Text);
            ClearData();
            Response.Redirect("CustomerList.aspx");
        }

        private void FindCoordinates(string region, string district, string CustomerId, string pincode)
        {
            //string Address = "" + region + "," + district + "," + pincode + "";
            string Address = "" + region + "," + pincode + "";
            string lattitute = "";
            string longitude = "";
            string url = "http://maps.google.com/maps/api/geocode/xml?address=" + Address + "&sensor=false";
            WebRequest request = WebRequest.Create(url);
            using (WebResponse response = (HttpWebResponse)request.GetResponse())
            {
                using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    DataSet dsResult = new DataSet();
                    dsResult.ReadXml(reader);
                    DataTable dtCoordinates = new DataTable();
                    dtCoordinates.Columns.AddRange(new DataColumn[4] { new DataColumn("Id", typeof(int)),
                        new DataColumn("Address", typeof(string)),
                        new DataColumn("Latitude",typeof(string)),
                        new DataColumn("Longitude",typeof(string)) });
                    foreach (DataRow row in dsResult.Tables["result"].Rows)
                    {
                        string geometry_id = dsResult.Tables["geometry"].Select("result_id = " + row["result_id"].ToString())[0]["geometry_id"].ToString();
                        DataRow location = dsResult.Tables["location"].Select("geometry_id = " + geometry_id)[0];
                        dtCoordinates.Rows.Add(row["result_id"], row["formatted_address"], location["lat"], location["lng"]);
                        lattitute = location["lat"].ToString();
                        longitude = location["lng"].ToString();
                    }

                    if (dtCoordinates.Rows.Count > 0 && dtCoordinates != null)
                    {
                        if (CustomerId != "")
                        {
                            bool result = customerMaster1DataAccess.UpdateLatLong(CustomerId, lattitute, longitude);
                            if (result == false)
                            {
                                return;
                            }
                        }
                    }
                }
            }
        }

        protected void btnBACK_Click(object sender, EventArgs e)
        {
            Response.Redirect("CustomerList.aspx");
        }

        protected void ddlSegment2_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillSegment1(Convert.ToInt32(ddlSegment2.SelectedValue));
        }

        protected void ddlSegment1_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillSubSegment(Convert.ToInt32(ddlSegment1.SelectedValue.ToString()));
        }

        public void FillSubSegment(int Segment1ID)
        {
            DataSet ds1 = new DataSet();

            ds1 = customerMaster1DataAccess.FillSubSegment(Segment1ID);
            if (Common.IsValidDataSet(ds1))
            {
                ddlIndustry1.DataSource = ds1.Tables[0];


                ddlIndustry1.DataTextField = "SubSegment";
                ddlIndustry1.DataValueField = "ID";
                ddlIndustry1.DataBind();
            }
        }

        protected void ddlShiptoname_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlShiptoname.SelectedIndex > 0)
            {
                GetShipToData(ddlShiptoname.SelectedValue);
            }
            else
            {
                ClearShiptoDetails();
            }
        }
        private void GetShipToData(string ShiptoID)
        {
            CustomerMaster1DataAccess obj = new CustomerMaster1DataAccess();
            DataSet ds = obj.GetShiptoData(ShiptoID);

            if (Common.IsValidDataSet(ds))
            {
                Session["CustomerID"] = ds.Tables[0].Rows[0]["customerid"].ToString();
                ShipToAddress1.Text = ds.Tables[0].Rows[0]["address1"].ToString();
                ShipToAddress2.Text = ds.Tables[0].Rows[0]["address2"].ToString();
                ShipToLocation.Text = ds.Tables[0].Rows[0]["location"].ToString();
                FillShipState();
                ddlShipToState.SelectedValue = ds.Tables[0].Rows[0]["stateid"].ToString();
                FillShipToDistrict(ddlShipToState.SelectedValue.ToString());
                ddlshipToDstrict.SelectedValue = ds.Tables[0].Rows[0]["districtid"].ToString();
                txtToMobilNo.Text = ds.Tables[0].Rows[0]["MobilNo"].ToString();
                txtShipPhoneNo.Text = ds.Tables[0].Rows[0]["PhonNo"].ToString();
            }
            else
            {
                //ClearContactDetails();
            }
        }
        protected void lnkNew_Click(object sender, EventArgs e)
        {
            if (lnkNew.Text == "New")
            {
                lnkNew.Text = "Existing";

                txtShipttoName.Visible = true;
                ddlShiptoname.Visible = false;
            }
            else
            {
                lnkNew.Text = "New";

                txtShipttoName.Visible = false;
                ddlShiptoname.Visible = true;

            }
            ClearShiptoDetails();
        }

        private void ClearShiptoDetails()
        {
            txtShipttoName.Text = "";
            ShipToAddress1.Text = "";
            ShipToAddress2.Text = "";
            ShipToLocation.Text = "";
            txtToMobilNo.Text = "";
        }


        private void FillDDShiptoData()
        {
            var customerId = Request.QueryString["id"];
            byte[] data = Convert.FromBase64String(customerId);
            string decodedString = Encoding.UTF8.GetString(data);

            if (decodedString != "0")
            {
                txtCustomerId.Text = decodedString;
                DataSet ds1 = new DataSet();
                ds1 = customerMaster1DataAccess.GetOwnShiptoData(Convert.ToInt32(txtCustomerId.Text));
                ddlShiptoname.DataSource = ds1.Tables[0];
                ddlShiptoname.DataTextField = "shiptoname";
                ddlShiptoname.DataValueField = "shiptoid";
                ddlShiptoname.DataBind();
                ddlShiptoname.Items.Insert(0, new ListItem("Select Ship To", "0"));

            }
            else
            {
                //DataSet ds1 = new DataSet();
                //ds1 = customerMaster1DataAccess.GetShiptoDatauser();
                //ddlShiptoname.DataSource = ds1.Tables[0];
                //ddlShiptoname.DataTextField = "shiptoname";
                //ddlShiptoname.DataValueField = "shiptoid";
                //ddlShiptoname.DataBind();
                //ddlShiptoname.Items.Insert(0, new ListItem("Select Ship To", "0"));

            }
        }

        protected void ddlShipToState_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillShipToDistrict(ddlShipToState.SelectedValue.ToString());

        }
        private void FillShipToDistrict(string p)
        {

            DataSet ds1 = new DataSet();
            customermasterDTO.p = Convert.ToInt32(p.ToString());
            ds1 = customerMaster1DataAccess.FillDistrict(customermasterDTO);
            ddlshipToDstrict.DataSource = ds1.Tables[0];
            ddlshipToDstrict.DataTextField = "Name";
            ddlshipToDstrict.DataValueField = "CityCode";
            ddlshipToDstrict.DataBind();
            ddlshipToDstrict.Items.Insert(0, new ListItem("Select District", "0"));

        }
        private void FillShipState()
        {

            DataSet ds1 = new DataSet();
            ds1 = customerMaster1DataAccess.FillRegion();
            ddlShipToState.DataSource = ds1.Tables[0];
            ddlShipToState.DataTextField = "State";
            ddlShipToState.DataValueField = "Region_Code";
            ddlShipToState.DataBind();
            ddlShipToState.Items.Insert(0, new ListItem("Select State", "0"));
        }

        protected void chkShipto_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShipto.Checked == true)
            {

                ShipToAddress1.Text = txtAddress1.Text;
                ShipToAddress2.Text = txtAddress2.Text;
                try
                {
                    FillShipState();
                    ddlShipToState.SelectedValue = ddlRegion.SelectedValue;
                    FillShipToDistrict(ddlShipToState.SelectedValue.ToString());
                    ddlshipToDstrict.SelectedValue = ddlDistrict.SelectedValue;
                }
                catch
                {

                }

                ShipToLocation.Text = txtLocation.Text;
                txtToMobilNo.Text = txtMobile.Text;
                txtShipttoName.Text = txtCustomerName.Text;
                txtShipPhoneNo.Text = txtPhone.Text;
                ddlShiptoname.Visible = false;
                txtShipttoName.Visible = true;
            }
            else
            {
                ShipToAddress1.Text = "";
                ShipToAddress2.Text = "";

                ddlShipToState.SelectedIndex = 0;
                ddlshipToDstrict.SelectedIndex = 0;
                ShipToLocation.Text = "";
                txtToMobilNo.Text = "";
                txtShipttoName.Text = "";
                txtShipPhoneNo.Text = "";
                ddlShiptoname.Visible = true;
                txtShipttoName.Visible = false;
            }

        }

        protected void ddlDistributorName_TextChanged(object sender, EventArgs e)
        {
            FillSalesEmployee();
        }

        public void FillSalesEmployee()
        {
            ddlSalesEmployee.Items.Clear();
            DataSet ds1 = new DataSet();
            customermasterDTO.DealerID = Convert.ToInt32(ddlDistributorName.SelectedValue);
            ds1 = customerMaster1DataAccess.FillSalesEmployee(customermasterDTO);
            ddlSalesEmployee.DataSource = ds1.Tables[0];
            ddlSalesEmployee.DataTextField = "Name";
            ddlSalesEmployee.DataValueField = "UserID";
            ddlSalesEmployee.DataBind();
            ddlSalesEmployee.Items.Insert(0, new ListItem("Select Sales Employee", "0"));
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
            dsDetails = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_SearchCustomerForDealer_Web", parameter);
            //DataSet dsDetails = AutoComplete.FetchAutoComplete(prefixText, null, "proc_CEMSRevamp_SearchCustomerForDealer_Web");
            List<string> parts = new List<string>();
            string cName, Cid;

            foreach (DataRow row in dsDetails.Tables[0].Rows)
            {
                cName = row["CustomerName"].ToString();
                Cid = row["CustomerId"].ToString();

                string item = AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(row["CustomerName"].ToString(), row["CustomerId"].ToString());
                //CName = row["CustomerName"].ToString();
                parts.Add(item);
            }
            return parts;
        }

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string Cid = hfCustomerID.Value;

                if (Cid != "")
                {
                    Session["CustomerID"] = Cid;
                    SetCustomerData(Convert.ToInt16(Cid));
                }

            }
            catch
            {

            }
        }

        protected void txtMobile_TextChanged(object sender, EventArgs e)
        {
            if (ddlDistributorName.SelectedIndex > 0)
            {
                string DealerId = Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["DealerId"];
                customermasterDTO.MobileNo = txtMobile.Text;
                customermasterDTO.DealerID = Convert.ToInt32(ddlDistributorName.SelectedValue);
                DataSet ds = customerMaster1DataAccess.CheckMobileNumber(customermasterDTO);
                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    uscMsgBox1.AddMessage("This Mobile Number already exists", uscMsgBox.enmMessageType.Attention);
                    txtMobile.Text = "";
                }
                else
                {
                    txtMobile.Text = txtMobile.Text;
                }
            }
            else
            {
                uscMsgBox1.AddMessage("please select Distributor First", uscMsgBox.enmMessageType.Attention);
                txtMobile.Text = "";
            }
        }
    }
    public class Adress
    {
        public Adress()
        {
        }
        //Properties
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string Address { get; set; }

        //The Geocoding here i.e getting the latt/long of address
        public void GeoCode()
        {
            //to Read the Stream
            StreamReader sr = null;

            //The Google Maps API Either return JSON or XML. We are using XML Here
            //Saving the url of the Google API 
            string url = String.Format("http://maps.googleapis.com/maps/api/geocode/xml?address=" +
            this.Address + "&sensor=false");

            //to Send the request to Web Client 
            WebClient wc = new WebClient();
            try
            {
                sr = new StreamReader(wc.OpenRead(url));
            }
            catch (Exception ex)
            {
                throw new Exception("The Error Occured" + ex.Message);
            }

            try
            {
                XmlTextReader xmlReader = new XmlTextReader(sr);
                bool latread = false;
                bool longread = false;

                while (xmlReader.Read())
                {
                    xmlReader.MoveToElement();
                    switch (xmlReader.Name)
                    {
                        case "lat":

                            if (!latread)
                            {
                                xmlReader.Read();
                                this.Latitude = xmlReader.Value.ToString();
                                latread = true;

                            }
                            break;
                        case "lng":
                            if (!longread)
                            {
                                xmlReader.Read();
                                this.Longitude = xmlReader.Value.ToString();
                                longread = true;
                            }

                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An Error Occured" + ex.Message);
            }
        }
    }
}
