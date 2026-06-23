using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Globalization;

namespace CEMS.DTO.CustomerMasterUpload
{
    public class CustomerMasterUploadDTO
    {
        public CustomerMasterUploadDTO()
        {

        }

        public CustomerMasterUploadDTO(DataRow row)
        {
            CustomerName = row["Customer Name"].ToString();
            Alias = row["Alias1"].ToString();
            Alias2 = row["Alias2"].ToString();
            Address1 = row["Address 1"].ToString();
            Address2 = row["Address2"].ToString();
            State = row["State"].ToString();
            District = row["District"].ToString();
            Pincode = row["Pin Code"].ToString();
            Location = row["Location"].ToString();
            Email = row["Email"].ToString();
            MobileNo = row["Mobile Number"].ToString();
            PhoneNo = row["Phone Number"].ToString();
            SalesEmployee = row["Sales Employee"].ToString();
            SubSegment = row["Sub-Segment Type"].ToString();
            Segment1 = row["Segment 2"].ToString();
            Segment2 = row["Segment 1"].ToString();
            PaymentTerms = row["Term Of Payment"].ToString();
            CustomerGroup = row["Customer Group"].ToString();
            CPCDetails = row["CPC Details"].ToString();
            CustomerType = row["Customer Type"].ToString();
            if (row["Customer Status"].ToString() == "Active")
            {
                CustomerStatus = "2";
            }
            else
            {
                CustomerStatus = "1";
            }
            EccNo = row["Ecc Number"].ToString();
            ExciseRegNo = row["Excise Reg Number"].ToString();
            Exciserange = row["Excise Range"].ToString();
            ExciseDivision = row["ExciseDivision"].ToString();
            ExciseCommissionrate = row["Excise Commissionerate"].ToString();
            ExciseIndicator = row["Excise Indicator"].ToString();
            CSTNumber = row["CST Number"].ToString();
            VATNumberorLST = row["VATNumber/LST"].ToString();
            PermanentAccNo = row["Permanent Account Number"].ToString();
            PANReferenceNo = row["PAN Reference No."].ToString();
            FSSAILicense = row["FSSAI License"].ToString();


            // ValidFrom = row["Valid from"].ToString();
            //ValidTo = row["Valid to"].ToString();

            if (!string.IsNullOrEmpty(row["Valid from"].ToString().Trim()))
            {
                if (row["Valid from"].ToString().Trim() == "00.00.0000" || row["Valid from"].ToString().Trim() == "")
                {
                    ValidFrom = null;
                }
                else
                {
                    var tempInvDate = row["Valid from"].ToString();
                    DateTime dateTime;
                    if (DateTime.TryParse(tempInvDate, out dateTime))
                    {
                        ValidFrom = dateTime;
                    }
                }
            }
            else
            {
                ValidFrom = null;
            }

            //---


            if (!string.IsNullOrEmpty(row["Valid to"].ToString().Trim()))
            {
                if (row["Valid to"].ToString().Trim() == "00.00.0000" || row["Valid to"].ToString().Trim() == "")
                {
                    ValidTo = null;
                }
                else
                {
                    var tempInvDate = row["Valid to"].ToString();
                    DateTime dateTime;
                    if (DateTime.TryParse(tempInvDate, out dateTime))
                    {
                        ValidTo = dateTime;
                    }
                }
            }
            else
            {
                ValidTo = null;
            }


            //----
            BankAccNo = row["Bank A/C  Number"].ToString();
            BankBranch = row["Branch name"].ToString();
            IFSC = row["IFSC"].ToString();
            MICR = row["MICR"].ToString();
            StreetName = row["Bank Address"].ToString();
            BankCity = row["City"].ToString();
            TIN = row["TIN"].ToString();
            CustomerSAPNo = row["Sap Code"].ToString();

            GSTIN = row["GSTIN"].ToString();
            GSTRegistered = ((row["Is GST Registered"].ToString()).ToLower()=="true") || ((row["Is GST Registered"].ToString()).ToLower() == "yes")|| ((row["Is GST Registered"].ToString()) == "1") ? 1:0;
            SEZCustomer = ((row["Is SEZ Customer"].ToString()).ToLower() == "true") || ((row["Is SEZ Customer"].ToString()).ToLower() == "yes")|| ((row["Is SEZ Customer"].ToString()) == "1") ? 1 : 0; 
        }
      
        public string CustomerID;
        public string CustomerName;
        public string Alias;
        public string Alias2;
        public string Address1;
        public string Address2;
        public string State;
        public string District;
        public string Pincode;
        public string Location;
        public string Email;
        public string MobileNo;
        public string PhoneNo;
        public string Distributor;
        public string SalesEmployee;
        public string SubSegment;
        public string Segment1;
        public string Segment2;
        public string PaymentTerms;
        public string CustomerGroup;
        public string CPCDetails;
        public string CustomerStatus;
        public string EccNo;
        public string ExciseRegNo;
        public string Exciserange;
        public string ExciseDivision;
        public string ExciseCommissionrate;
        public string ExciseIndicator;
        public string CSTNumber;
        public string VATNumberorLST;
        public string PermanentAccNo;
        public string PANReferenceNo;
        public string FSSAILicense;
        public DateTime? ValidFrom;
        public DateTime? ValidTo;
        public string BankAccNo;
        public string BankName;
        public string BankBranch;
        public string IFSC;
        public string MICR;
        public string StreetName;
        public string BankCity;
        public string TIN;
        public string CustomerSAPNo;
        public string StateId;
        public string DistrictID;

        //------------------------------//
        public string CustomerType;
        public string IndustryType1;
        public string IndustryType2;
        public string IndustryType3;
        public string IndustryType4;
        public string IndustryType5;
        public string PriceCondition;
        public string ContactPerson;
        public string LandLineNo;
        public string KeyDecisionInfluenceLevel;
        public string MobileNo2;
        public string LandLineNo2;
        public string KeyDecisionInflulevel;
        public string CountryID;
        public string BankKey;
        public string BatchAndExpiryPrint;
        public string ReceivingPoint;
        public string UnloadingPoint;
        public string DepartmentNo;
        public string Mode;
        public string DealerID;
        public string Status;
        public string AccountGroup;
        public string UserID;
        public string DealerStateID;
        public string p;
        public string designationID;
        public string UserName;
        public string DistributorName;
        public string PaymentTermID;


        public string ShiptoID;
        public string shiptoName;
        public string ShiptoPhoneNo;
        public string ShiptoMobileNo;
        public string ShiptoLandLineNo;
        public string ShiptoCustomerID;
        public string Shiptocustomername;
        public string ShiptoStateID;
        public string ShiptoDistrict;
        public string ShiptoAddress1;
        public string ShiptoAddress2;
        public string ShiptoLocation;
        public string Shiptop;
        public string ShiptoStatus;       
        
        public string GSTIN;
        public int GSTRegistered;
        public int SEZCustomer;
    }
}
