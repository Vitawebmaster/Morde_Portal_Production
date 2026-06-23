using CEMS.DTO;
using CEMS.IDataAccess;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DataAccess
{
    public class DealerDetailsMasterDataAccess
    {
        public DataSet GetCountries()
        {
            DataSet ds = new DataSet();

            string CommandString = "select 0 as CountryID, 'Select' as Country from CountryMaster union select CountryID,Country from CountryMaster where IsActive=1";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        public DataSet GetIncoterms()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select 0 as IncoID, 'Select' as IncoTerm from IncoTerms union select  IncoID,IncoTerm From IncoTerms";
            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }
        public DataSet GetStateName()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select 0 as Region_Code, 'Select' as State from StateMaster union select Region_Code,State from StateMaster where  IsActive=1 and Region_Code !=99"; //// order by Region_Code ace";
            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }
        public DataSet GetTermsOfPayment()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select 0 as PTID, 'Select' as PaymentTerm from PaymentTerms union Select pt.PTID,pt.PaymentTerm from PaymentTerms pt";
            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }
        public DataSet GetPriceGroup()
        {
            DataSet ds1 = new DataSet();
            // string strQuery = "select PriceGroupID,PriceGroup from PriceGroupMaster";
            string strQuery = "select 0 as PriceGroup, 'Select' as Description from PriceGroupMaster union select PriceGroup,Description from PriceGroupMaster";
            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }


        public DataSet GetSalesOrganisation()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select 0 as SalesOrganisationID, 'Select' as Description from SalesOrganisation union select SalesOrganisationID,Description from SalesOrganisation";

            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }


        public DataSet GetDistributionChannel()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select 0 as DistributionChannelID, 'Select' as Description from DistributionChannel union select DistributionChannelID,Description from DistributionChannel";

            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }



        public DataSet GetCustomerGroupName()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select 0 as CustomerGroupID, 'Select' as CustomerGroupName from CustomerGroupMaster union  select CustomerGroupID,CustomerGroupName from CustomerGroupMaster";

            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }


        public DataSet GetCurrency()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select 0 as CurrencyID, 'Select' as Currency from CurrencyMaster union  select CurrencyID,Currency from CurrencyMaster";

            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }

        public DataSet GetSEandSEE()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select 0 as UserID, 'Select' as Name from UserMaster union  select UserID,Name from UserMaster join DealerMaster on UserMaster.DealerID=DealerMaster.DealerID  where DealerMaster.IsManufacturer=1 and DealerMaster.DealerID=1 and usermaster.DesignationID in(7,9) ";

            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }


        public DataSet GetASM()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select 0 as UserID, 'Select' as Name from UserMaster union  select UserID,Name from UserMaster join DealerMaster on UserMaster.DealerID=DealerMaster.DealerID where DealerMaster.IsManufacturer=1 and DealerMaster.DealerID=1 and DesignationID=5";

            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }

        public DataSet GetConsignee()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select 0 as Id, 'Select' as ConsigneeCategory from ConsigneeCategory union  select ID,ConsigneeCategory from ConsigneeCategory";

            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
            // throw new NotImplementedException();
        }

        public DataSet GetZSM()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select 0 as UserID, 'Select' as Name from UserMaster union  select UserID,Name from UserMaster join DealerMaster on UserMaster.DealerID=DealerMaster.DealerID  where DealerMaster.IsManufacturer=1 and DealerMaster.DealerID=1 and DesignationID=2";

            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }


        public DataSet GetRSM()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select 0 as UserID, 'Select' as Name from UserMaster union  select UserID,Name from UserMaster join DealerMaster on UserMaster.DealerID=DealerMaster.DealerID  where DealerMaster.IsManufacturer=1 and DealerMaster.DealerID=1 and DesignationID=14";

            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }


        public DataSet GetMainAccountManager()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select 0 as UserID, 'Select' as Name from UserMaster union  select UserID,Name from UserMaster join DealerMaster on UserMaster.DealerID=DealerMaster.DealerID where DealerMaster.IsManufacturer=1 and DealerMaster.DealerID=1 and DesignationID=20";

            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }


        public DataSet GetChef()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select 0 as UserID, 'Select' as Name from UserMaster union  select UserID,Name from UserMaster join DealerMaster on UserMaster.DealerID=DealerMaster.DealerID  where DealerMaster.IsManufacturer=1 and DealerMaster.DealerID=1 and DesignationID=22";

            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }
        public DataSet FillCity(DealerMaster2DTO dealerMaster2DTO)
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select 0 as CityCode, 'Select' as Name from CityMaster union  select CityCode ,Name from CityMaster where RegionCode='" + dealerMaster2DTO.p + "' and IsActive=1 ";

            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }
        public DataSet GetContactDetails(int id)
        {

            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_Revamp_FillDealerContactGrid";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@DealerID", id);

            try
            {

                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;
        }


        public DataSet InsertDealer(DealerMaster2DTO dealermaster2DTO)//string DealerName, string SalesOrganization, string DistributorChannel, string Division, string AccountGroup, string SearchTerm, string Street2, string Street3, string Street4, string Street5, string PostalCode, string DealerCity, string CountryID, string RegionStateCode, string RegionStateID, string TermOfPayment, string SalesOffice, string ABCclass, string Currency, string PriceGroup, string CuPrProc, string PriceList, string MaxNoOfParDelivery, string Incoterms1ID, string Incoterms2ID, string AcAssgnGrp, string TaxClass, string @SE_OR_SSE, string @ASM, string @RSM, string @ZSM, string @ConsigneeCategory, string @ECC_No, string @ExciseRegNo, string @ExciseRange, string @ExciseDivision, string @ExciseCommissionerate, string @ExciseIndicator, string @CSTNumber, string @VATNumberORLST, string @PermanentAccntNo, string @PANReferenceNo, string @BankCountryID, string @BankKey, string @BankAcNo, string @StreetName, string @BankCity, string @BankBranch, string @MICR, string @IFSC, string @BatchANDExpiryPrint, string @PermanentAcNo, string BankPANReferencesNo, string FSSAILicense, string ValidFrom, string ValidTo, string ServiceTaxRegNo, string ContactDataName, string Designation, string ContactNumber_Landline, string ContactNumber_Mobile
        {
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMSRevamp_DML_DealerMaster_Web";

            SqlParameter[] parameter = new SqlParameter[72];

            parameter[0] = new SqlParameter("@DealerName", dealermaster2DTO.DealerName);
            parameter[1] = new SqlParameter("@SalesOrganization", dealermaster2DTO.SalesOrganization);
            parameter[2] = new SqlParameter("@DistributorChannel", dealermaster2DTO.DistributorChannel);
            parameter[3] = new SqlParameter("@Division", dealermaster2DTO.Division);
            parameter[4] = new SqlParameter("@AccountGroup", dealermaster2DTO.AccountGroup);
            parameter[5] = new SqlParameter("@SearchTerm", dealermaster2DTO.SearchTerm);
            parameter[6] = new SqlParameter("@Street2", dealermaster2DTO.Street2);
            parameter[7] = new SqlParameter("@Street3", dealermaster2DTO.Street3);
            parameter[8] = new SqlParameter("@Street4", dealermaster2DTO.Street4);
            parameter[9] = new SqlParameter("@Street5", dealermaster2DTO.Street5);
            parameter[10] = new SqlParameter("@PostalCode", dealermaster2DTO.PostalCode);
            parameter[11] = new SqlParameter("@DealerCity", dealermaster2DTO.DealerCity);
            parameter[12] = new SqlParameter("@CountryID", dealermaster2DTO.CountryID);
            parameter[13] = new SqlParameter("@RegionStateCode", dealermaster2DTO.RegionStateCode);
            parameter[14] = new SqlParameter("@RegionStateID", dealermaster2DTO.RegionStateID);
            parameter[15] = new SqlParameter("@TermOfPayment", dealermaster2DTO.TermOfPayment);

            parameter[16] = new SqlParameter("@SalesOffice", dealermaster2DTO.SalesOffice);
            parameter[17] = new SqlParameter("@ABCclass", dealermaster2DTO.ABCclass);
            parameter[18] = new SqlParameter("@Currency", dealermaster2DTO.Currency);
            parameter[19] = new SqlParameter("@PriceGroup", dealermaster2DTO.PriceGroup);
            parameter[20] = new SqlParameter("@CuPrProc", dealermaster2DTO.CuPrProc);
            parameter[21] = new SqlParameter("@PriceList", dealermaster2DTO.PriceList);
            parameter[22] = new SqlParameter("@MaxNoOfParDelivery", dealermaster2DTO.MaxNoOfParDelivery);
            parameter[23] = new SqlParameter("@Incoterms1ID", dealermaster2DTO.Incoterms1ID);
            parameter[24] = new SqlParameter("@Incoterms2ID", dealermaster2DTO.Incoterms2ID);
            parameter[25] = new SqlParameter("@AcAssgnGrp", dealermaster2DTO.AcAssgnGrp);

            parameter[26] = new SqlParameter("@TaxClass", dealermaster2DTO.TaxClass);
            parameter[27] = new SqlParameter("@SE_OR_SSE", dealermaster2DTO.SE_OR_SSE);
            parameter[28] = new SqlParameter("@ASM", dealermaster2DTO.ASM);
            parameter[29] = new SqlParameter("@RSM", dealermaster2DTO.RSM);
            parameter[30] = new SqlParameter("@ZSM", dealermaster2DTO.ZSM);
            parameter[31] = new SqlParameter("@Chef", dealermaster2DTO.Chef);
            parameter[32] = new SqlParameter("@MainAmountManager", dealermaster2DTO.MainAmountManager);
            parameter[33] = new SqlParameter("@ConsigneeCategory", dealermaster2DTO.ConsigneeCategory);
            parameter[34] = new SqlParameter("@ECC_No", dealermaster2DTO.ECC_No);
            parameter[35] = new SqlParameter("@ExciseRegNo", dealermaster2DTO.ExciseRegNo);
            parameter[36] = new SqlParameter("@ExciseRange", dealermaster2DTO.ExciseRange);
            parameter[37] = new SqlParameter("@ExciseDivision", dealermaster2DTO.ExciseDivision);
            parameter[38] = new SqlParameter("@ExciseCommissionerate", dealermaster2DTO.ExciseCommissionerate);
            parameter[39] = new SqlParameter("@ExciseIndicator", dealermaster2DTO.ExciseIndicator);
            parameter[40] = new SqlParameter("@CSTNumber", dealermaster2DTO.CSTNumber);
            parameter[41] = new SqlParameter("@VATNumberORLST", dealermaster2DTO.VATNumberORLST);
            parameter[42] = new SqlParameter("@PermanentAccntNo", dealermaster2DTO.PermanentAccntNo);
            parameter[43] = new SqlParameter("@PANReferenceNo", dealermaster2DTO.PANReferenceNo);
            parameter[44] = new SqlParameter("@BankCountryID", dealermaster2DTO.BankCountryID);
            parameter[45] = new SqlParameter("@BankKey", dealermaster2DTO.BankKey);
            parameter[46] = new SqlParameter("@BankAcNo", dealermaster2DTO.BankAcNo);
            parameter[47] = new SqlParameter("@StreetName", dealermaster2DTO.StreetName);
            parameter[48] = new SqlParameter("@BankCity", dealermaster2DTO.BankCity);
            parameter[49] = new SqlParameter("@BankBranch", dealermaster2DTO.BankBranch);
            parameter[50] = new SqlParameter("@MICR", dealermaster2DTO.MICR);
            parameter[51] = new SqlParameter("@IFSC", dealermaster2DTO.IFSC);
            parameter[52] = new SqlParameter("@BatchANDExpiryPrint", dealermaster2DTO.BatchANDExpiryPrint);
            parameter[53] = new SqlParameter("@PermanentAcNo", dealermaster2DTO.PermanentAcNo);
            parameter[54] = new SqlParameter("@BankPANReferencesNo", dealermaster2DTO.BankPANReferencesNo);

            parameter[55] = new SqlParameter("@FSSAILicense", dealermaster2DTO.FSSAILicense);
            parameter[56] = new SqlParameter("@ValidFrom", dealermaster2DTO.ValidFrom);
            parameter[57] = new SqlParameter("@ValidTo", dealermaster2DTO.ValidTo);
            parameter[58] = new SqlParameter("@ServiceTaxRegNo", dealermaster2DTO.ServiceTaxRegNo);
            parameter[59] = new SqlParameter("@ContactDataName", dealermaster2DTO.ContactDataName);
            parameter[60] = new SqlParameter("@Designation", dealermaster2DTO.Designation);
            parameter[61] = new SqlParameter("@ContactNumber_Landline", dealermaster2DTO.ContactNumber_Landline);
            parameter[62] = new SqlParameter("@ContactNumber_Mobile", dealermaster2DTO.ContactNumber_Mobile);



            parameter[63] = new SqlParameter("@Mode", "Insert");
            parameter[64] = new SqlParameter("@DSAPCode", dealermaster2DTO.DSAPCode);
            parameter[65] = new SqlParameter("@CForm", dealermaster2DTO.CForm);
            parameter[66] = new SqlParameter("@TinNumber", dealermaster2DTO.TinNumber);
            parameter[67] = new SqlParameter("@CashLimit", dealermaster2DTO.CashLimit);
            parameter[68] = new SqlParameter("@Email", dealermaster2DTO.Email);

            parameter[69] = new SqlParameter("@GSTIN", dealermaster2DTO.GSTN);
            parameter[70] = new SqlParameter("@IsGST", dealermaster2DTO.GSTRegistered);
            parameter[71] = new SqlParameter("@IsSEZ", dealermaster2DTO.IsSEZCustomer);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }

            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        public DataSet GetDealerDetailsById(int id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_FillDealerDetailsById_WEB";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@DealerId", id);

            try
            {

                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;
        }


        public int UpdateDealer(DealerMaster2DTO dealermaster2DTO)
        {
            int result = 0;
            string sp_name = "proc_CEMSRevamp_DML_DealerMaster_Web";

            SqlParameter[] parameter = new SqlParameter[73];

            parameter[0] = new SqlParameter("@DealerName", dealermaster2DTO.DealerName);
            parameter[1] = new SqlParameter("@SalesOrganization", dealermaster2DTO.SalesOrganization);
            parameter[2] = new SqlParameter("@DistributorChannel", dealermaster2DTO.DistributorChannel);
            parameter[3] = new SqlParameter("@Division", dealermaster2DTO.Division);
            parameter[4] = new SqlParameter("@AccountGroup", dealermaster2DTO.AccountGroup);
            parameter[5] = new SqlParameter("@SearchTerm", dealermaster2DTO.SearchTerm);
            parameter[6] = new SqlParameter("@Street2", dealermaster2DTO.Street2);
            parameter[7] = new SqlParameter("@Street3", dealermaster2DTO.Street3);
            parameter[8] = new SqlParameter("@Street4", dealermaster2DTO.Street4);
            parameter[9] = new SqlParameter("@Street5", dealermaster2DTO.Street5);
            parameter[10] = new SqlParameter("@PostalCode", dealermaster2DTO.PostalCode);
            parameter[11] = new SqlParameter("@DealerCity", dealermaster2DTO.DealerCity);
            parameter[12] = new SqlParameter("@CountryID", dealermaster2DTO.CountryID);
            parameter[13] = new SqlParameter("@RegionStateCode", dealermaster2DTO.RegionStateCode);
            parameter[14] = new SqlParameter("@RegionStateID", dealermaster2DTO.RegionStateID);
            parameter[15] = new SqlParameter("@TermOfPayment", dealermaster2DTO.TermOfPayment);

            parameter[16] = new SqlParameter("@SalesOffice", dealermaster2DTO.SalesOffice);
            parameter[17] = new SqlParameter("@ABCclass", dealermaster2DTO.ABCclass);
            parameter[18] = new SqlParameter("@Currency", dealermaster2DTO.Currency);
            parameter[19] = new SqlParameter("@PriceGroup", dealermaster2DTO.PriceGroup);
            parameter[20] = new SqlParameter("@CuPrProc", dealermaster2DTO.CuPrProc);
            parameter[21] = new SqlParameter("@PriceList", dealermaster2DTO.PriceList);
            parameter[22] = new SqlParameter("@MaxNoOfParDelivery", dealermaster2DTO.MaxNoOfParDelivery);
            parameter[23] = new SqlParameter("@Incoterms1ID", dealermaster2DTO.Incoterms1ID);
            parameter[24] = new SqlParameter("@Incoterms2ID", dealermaster2DTO.Incoterms2ID);
            parameter[25] = new SqlParameter("@AcAssgnGrp", dealermaster2DTO.AcAssgnGrp);

            parameter[26] = new SqlParameter("@TaxClass", dealermaster2DTO.TaxClass);
            parameter[27] = new SqlParameter("@SE_OR_SSE", dealermaster2DTO.SE_OR_SSE);
            parameter[28] = new SqlParameter("@ASM", dealermaster2DTO.ASM);
            parameter[29] = new SqlParameter("@RSM", dealermaster2DTO.RSM);
            parameter[30] = new SqlParameter("@ZSM", dealermaster2DTO.ZSM);
            parameter[31] = new SqlParameter("@Chef", dealermaster2DTO.Chef);
            parameter[32] = new SqlParameter("@MainAmountManager", dealermaster2DTO.MainAmountManager);
            parameter[33] = new SqlParameter("@ConsigneeCategory", dealermaster2DTO.ConsigneeCategory);
            parameter[34] = new SqlParameter("@ECC_No", dealermaster2DTO.ECC_No);
            parameter[35] = new SqlParameter("@ExciseRegNo", dealermaster2DTO.ExciseRegNo);
            parameter[36] = new SqlParameter("@ExciseRange", dealermaster2DTO.ExciseRange);
            parameter[37] = new SqlParameter("@ExciseDivision", dealermaster2DTO.ExciseDivision);
            parameter[38] = new SqlParameter("@ExciseCommissionerate", dealermaster2DTO.ExciseCommissionerate);
            parameter[39] = new SqlParameter("@ExciseIndicator", dealermaster2DTO.ExciseIndicator);
            parameter[40] = new SqlParameter("@CSTNumber", dealermaster2DTO.CSTNumber);
            parameter[41] = new SqlParameter("@VATNumberORLST", dealermaster2DTO.VATNumberORLST);
            parameter[42] = new SqlParameter("@PermanentAccntNo", dealermaster2DTO.PermanentAccntNo);
            parameter[43] = new SqlParameter("@PANReferenceNo", dealermaster2DTO.PANReferenceNo);
            parameter[44] = new SqlParameter("@BankCountryID", dealermaster2DTO.BankCountryID);
            parameter[45] = new SqlParameter("@BankKey", dealermaster2DTO.BankKey);
            parameter[46] = new SqlParameter("@BankAcNo", dealermaster2DTO.BankAcNo);
            parameter[47] = new SqlParameter("@StreetName", dealermaster2DTO.StreetName);
            parameter[48] = new SqlParameter("@BankCity", dealermaster2DTO.BankCity);
            parameter[49] = new SqlParameter("@BankBranch", dealermaster2DTO.BankBranch);
            parameter[50] = new SqlParameter("@MICR", dealermaster2DTO.MICR);
            parameter[51] = new SqlParameter("@IFSC", dealermaster2DTO.IFSC);
            parameter[52] = new SqlParameter("@BatchANDExpiryPrint", dealermaster2DTO.BatchANDExpiryPrint);
            parameter[53] = new SqlParameter("@PermanentAcNo", dealermaster2DTO.PermanentAcNo);
            parameter[54] = new SqlParameter("@BankPANReferencesNo", dealermaster2DTO.BankPANReferencesNo);

            parameter[55] = new SqlParameter("@FSSAILicense", dealermaster2DTO.FSSAILicense);
            parameter[56] = new SqlParameter("@ValidFrom", dealermaster2DTO.ValidFrom);
            parameter[57] = new SqlParameter("@ValidTo", dealermaster2DTO.ValidTo);
            parameter[58] = new SqlParameter("@ServiceTaxRegNo", dealermaster2DTO.ServiceTaxRegNo);
            parameter[59] = new SqlParameter("@ContactDataName", dealermaster2DTO.ContactDataName);
            parameter[60] = new SqlParameter("@Designation", dealermaster2DTO.Designation);
            parameter[61] = new SqlParameter("@ContactNumber_Landline", dealermaster2DTO.ContactNumber_Landline);
            parameter[62] = new SqlParameter("@ContactNumber_Mobile", dealermaster2DTO.ContactNumber_Mobile);
            parameter[63] = new SqlParameter("@DealerID", Convert.ToInt32(dealermaster2DTO.DealerID));
            parameter[64] = new SqlParameter("@Mode", "UPDATE");
            parameter[65] = new SqlParameter("@DSAPCode", dealermaster2DTO.DSAPCode);
            parameter[66] = new SqlParameter("@CForm", dealermaster2DTO.CForm);
            parameter[67] = new SqlParameter("@TinNumber", dealermaster2DTO.TinNumber);
            parameter[68] = new SqlParameter("@CashLimit", dealermaster2DTO.CashLimit);
            parameter[69] = new SqlParameter("@Email", dealermaster2DTO.Email);

            parameter[70] = new SqlParameter("@GSTIN", dealermaster2DTO.GSTN);
            parameter[71] = new SqlParameter("@IsGST", dealermaster2DTO.GSTRegistered);
            parameter[72] = new SqlParameter("@IsSEZ", dealermaster2DTO.IsSEZCustomer);

            try
            {
                result = DBConnection.ExecuteNonQuery(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return result;
        }

    }
}
