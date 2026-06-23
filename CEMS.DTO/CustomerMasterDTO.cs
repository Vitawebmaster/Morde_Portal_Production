using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
    public class CustomerMasterDTO
    {
       
        public string CustomerID;
        public string CustomerName;
        public string Alias;
        public string Alias2;
        public string Segment1;
        public string Segment2;
        public string CPCDetails;
        public string CustomerType;
        public string IndustryType1;
        public string IndustryType2;
        public string IndustryType3;
        public string IndustryType4;
        public string IndustryType5;
        public string PriceCondition;
        public string CustomerStatus;
        public string Address1;
        public string Address2;
        public string Location;
        public int RegionID;
        public string Distributor;
        public string SalesEmployee;
        public string ContactPerson;
        public string Email;
        public string PhoneNo;
        public string MobileNo;
        public string LandLineNo;
        public string KeyDecisionInfluenceLevel;
        public string MobileNo2;
        public string LandLineNo2;
        public string KeyDecisionInflulevel;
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
        public int CountryID;
        public string BankKey;
        public string BankAccNo;
        public string StreetName;
        public string City;
        public string BankBranch;
        public string MICR;
        public string IFSC;
        public string BatchAndExpiryPrint;
        public string ReceivingPoint;
        public string UnloadingPoint;
        public string DepartmentNo;
        public string FSSAILicense;
        public string ValidFrom;
        public string ValidTo;
        public string Mode;
        public int DealerID;
        public bool Status;
        public string AccountGroup;
        public string UserID;
        public string DealerStateID;
        public int p;
        public int DistrictID;
        public string designationID;
        public string UserName;
        public string DistributorName;
        public string CustomerSAPNo;
        public string BankName;
        public string PaymentTermID;
        public string Pincode;


        public int ShiptoID;
        public string shiptoName;
        public string ShiptoPhoneNo;
        public string ShiptoMobileNo;
        public string ShiptoLandLineNo;
        public int ShiptoCustomerID;
        public string Shiptocustomername;
        public string ShiptoStateID;
        public string ShiptoDistrict;
        public string ShiptoAddress1;
        public string ShiptoAddress2;
        public string ShiptoLocation;
        public int Shiptop;
        public bool ShiptoStatus;
        public string lat;
        public string lng;
        public string GSTN { get; set; }
        public bool GSTRegistered { get; set; }
        public bool IsSEZCustomer { get; set; }
    }
}
