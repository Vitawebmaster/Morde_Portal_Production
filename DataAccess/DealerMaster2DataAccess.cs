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
    public class DealerMaster2DataAccess : IDealerMaster2DataAccess
    {
        public DataSet GetIncoterms()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select  IncoID,IncoTerm From IncoTerms";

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
        public DataSet GetCountries()
        {
            DataSet ds = new DataSet();

            string CommandString = "select CountryID,Country from CountryMaster where IsActive=1";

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

        public DataSet GetStateName()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select Region_Code,State from StateMaster where  IsActive=1 order by WhenEntered desc";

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
            string strQuery = "select PriceGroupID,PriceGroup from PriceGroupMaster";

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


        public DataSet FillCity(DealerMaster2DTO dealermaster2DTO)
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select CityCode ,Name from CityMaster where RegionCode='" + dealermaster2DTO.p + "' and IsActive=1 ";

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


        public DataSet InsertDealer(DealerMaster2DTO dealermaster2DTO)//string DealerName, string SalesOrganization, string DistributorChannel, string Division, string AccountGroup, string SearchTerm, string Street2, string Street3, string Street4, string Street5, string PostalCode, string DealerCity, string CountryID, string RegionStateCode, string RegionStateID, string TermOfPayment, string SalesOffice, string ABCclass, string Currency, string PriceGroup, string CuPrProc, string PriceList, string MaxNoOfParDelivery, string Incoterms1ID, string Incoterms2ID, string AcAssgnGrp, string TaxClass, string @SE_OR_SSE, string @ASM, string @RSM, string @ZSM, string @ConsigneeCategory, string @ECC_No, string @ExciseRegNo, string @ExciseRange, string @ExciseDivision, string @ExciseCommissionerate, string @ExciseIndicator, string @CSTNumber, string @VATNumberORLST, string @PermanentAccntNo, string @PANReferenceNo, string @BankCountryID, string @BankKey, string @BankAcNo, string @StreetName, string @BankCity, string @BankBranch, string @MICR, string @IFSC, string @BatchANDExpiryPrint, string @PermanentAcNo, string BankPANReferencesNo, string FSSAILicense, string ValidFrom, string ValidTo, string ServiceTaxRegNo, string ContactDataName, string Designation, string ContactNumber_Landline, string ContactNumber_Mobile
        {
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMSRevamp_DML_DealerMaster_Web";

            SqlParameter[] parameter = new SqlParameter[62];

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
            parameter[31] = new SqlParameter("@ConsigneeCategory", dealermaster2DTO.ConsigneeCategory);
            parameter[32] = new SqlParameter("@ECC_No", dealermaster2DTO.ECC_No);
            parameter[33] = new SqlParameter("@ExciseRegNo", dealermaster2DTO.ExciseRegNo);
            parameter[34] = new SqlParameter("@ExciseRange", dealermaster2DTO.ExciseRange);
            parameter[35] = new SqlParameter("@ExciseDivision", dealermaster2DTO.ExciseDivision);
            parameter[36] = new SqlParameter("@ExciseCommissionerate", dealermaster2DTO.ExciseCommissionerate);
            parameter[37] = new SqlParameter("@ExciseIndicator", dealermaster2DTO.ExciseIndicator);
            parameter[38] = new SqlParameter("@CSTNumber", dealermaster2DTO.CSTNumber);
            parameter[39] = new SqlParameter("@VATNumberORLST", dealermaster2DTO.VATNumberORLST);
            parameter[40] = new SqlParameter("@PermanentAccntNo", dealermaster2DTO.PermanentAccntNo);
            parameter[41] = new SqlParameter("@PANReferenceNo", dealermaster2DTO.PANReferenceNo);
            parameter[42] = new SqlParameter("@BankCountryID", dealermaster2DTO.BankCountryID);
            parameter[43] = new SqlParameter("@BankKey", dealermaster2DTO.BankKey);
            parameter[44] = new SqlParameter("@BankAcNo", dealermaster2DTO.BankAcNo);
            parameter[45] = new SqlParameter("@StreetName", dealermaster2DTO.StreetName);
            parameter[46] = new SqlParameter("@BankCity", dealermaster2DTO.BankCity);
            parameter[47] = new SqlParameter("@BankBranch", dealermaster2DTO.BankBranch);
            parameter[48] = new SqlParameter("@MICR", dealermaster2DTO.MICR);
            parameter[49] = new SqlParameter("@IFSC", dealermaster2DTO.IFSC);
            parameter[50] = new SqlParameter("@BatchANDExpiryPrint", dealermaster2DTO.BatchANDExpiryPrint);
            parameter[51] = new SqlParameter("@PermanentAcNo", dealermaster2DTO.PermanentAcNo);
            parameter[52] = new SqlParameter("@BankPANReferencesNo", dealermaster2DTO.BankPANReferencesNo);



            parameter[53] = new SqlParameter("@FSSAILicense", dealermaster2DTO.FSSAILicense);
            parameter[54] = new SqlParameter("@ValidFrom", dealermaster2DTO.ValidFrom);
            parameter[55] = new SqlParameter("@ValidTo", dealermaster2DTO.ValidTo);
            parameter[56] = new SqlParameter("@ServiceTaxRegNo", dealermaster2DTO.ServiceTaxRegNo);
            parameter[57] = new SqlParameter("@ContactDataName", dealermaster2DTO.ContactDataName);
            parameter[58] = new SqlParameter("@Designation", dealermaster2DTO.Designation);
            parameter[59] = new SqlParameter("@ContactNumber_Landline", dealermaster2DTO.ContactNumber_Landline);
            parameter[60] = new SqlParameter("@ContactNumber_Mobile", dealermaster2DTO.ContactNumber_Mobile);

            parameter[61] = new SqlParameter("@Mode", "Insert");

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

        public DataSet GetData()
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "Proc_CEMSRevamp_FillDealerGrid_Web";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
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

            SqlParameter[] parameter = new SqlParameter[62];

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
            parameter[31] = new SqlParameter("@ConsigneeCategory", dealermaster2DTO.ConsigneeCategory);
            parameter[32] = new SqlParameter("@ECC_No", dealermaster2DTO.ECC_No);
            parameter[33] = new SqlParameter("@ExciseRegNo", dealermaster2DTO.ExciseRegNo);
            parameter[34] = new SqlParameter("@ExciseRange", dealermaster2DTO.ExciseRange);
            parameter[35] = new SqlParameter("@ExciseDivision", dealermaster2DTO.ExciseDivision);
            parameter[36] = new SqlParameter("@ExciseCommissionerate", dealermaster2DTO.ExciseCommissionerate);
            parameter[37] = new SqlParameter("@ExciseIndicator", dealermaster2DTO.ExciseIndicator);
            parameter[38] = new SqlParameter("@CSTNumber", dealermaster2DTO.CSTNumber);
            parameter[39] = new SqlParameter("@VATNumberORLST", dealermaster2DTO.VATNumberORLST);
            parameter[40] = new SqlParameter("@PermanentAccntNo", dealermaster2DTO.PermanentAccntNo);
            parameter[41] = new SqlParameter("@PANReferenceNo", dealermaster2DTO.PANReferenceNo);
            parameter[42] = new SqlParameter("@BankCountryID", dealermaster2DTO.BankCountryID);
            parameter[43] = new SqlParameter("@BankKey", dealermaster2DTO.BankKey);
            parameter[44] = new SqlParameter("@BankAcNo", dealermaster2DTO.BankAcNo);
            parameter[45] = new SqlParameter("@StreetName", dealermaster2DTO.StreetName);
            parameter[46] = new SqlParameter("@BankCity", dealermaster2DTO.BankCity);
            parameter[47] = new SqlParameter("@BankBranch", dealermaster2DTO.BankBranch);
            parameter[48] = new SqlParameter("@MICR", dealermaster2DTO.MICR);
            parameter[49] = new SqlParameter("@IFSC", dealermaster2DTO.IFSC);
            parameter[50] = new SqlParameter("@BatchANDExpiryPrint", dealermaster2DTO.BatchANDExpiryPrint);
            parameter[51] = new SqlParameter("@PermanentAcNo", dealermaster2DTO.PermanentAcNo);
            parameter[52] = new SqlParameter("@BankPANReferencesNo", dealermaster2DTO.BankPANReferencesNo);



            parameter[53] = new SqlParameter("@FSSAILicense", dealermaster2DTO.FSSAILicense);
            parameter[54] = new SqlParameter("@ValidFrom", dealermaster2DTO.ValidFrom);
            parameter[55] = new SqlParameter("@ValidTo", dealermaster2DTO.ValidTo);
            parameter[56] = new SqlParameter("@ServiceTaxRegNo", dealermaster2DTO.ServiceTaxRegNo);
            parameter[57] = new SqlParameter("@ContactDataName", dealermaster2DTO.ContactDataName);
            parameter[58] = new SqlParameter("@Designation", dealermaster2DTO.Designation);
            parameter[59] = new SqlParameter("@ContactNumber_Landline", dealermaster2DTO.ContactNumber_Landline);
            parameter[60] = new SqlParameter("@ContactNumber_Mobile", dealermaster2DTO.ContactNumber_Mobile);
            parameter[60] = new SqlParameter("@DealerID", Convert.ToInt32(dealermaster2DTO.DealerID));
            parameter[61] = new SqlParameter("@Mode", "UPDATE");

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



        public int ActiDeacti(DealerMaster2DTO dealermaster2DTO)
        {
            int result = 0;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_DealerMaster_Web";

            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@DealerID", dealermaster2DTO.DealerID);
            parameter[1] = new SqlParameter("@IsActive", dealermaster2DTO.Status);
            parameter[2] = new SqlParameter("@Mode", "Act_Deact");

            try
            {
                RowsAffected = DBConnection.ExecuteNonQuery(sp_name, parameter);

                if (RowsAffected > 0)
                {
                    result = 1;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

    }
}
