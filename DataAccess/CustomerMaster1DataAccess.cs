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
    public class CustomerMaster1DataAccess
    {
        CustomerMasterDTO customerMasterDTO = new CustomerMasterDTO();

        public DataSet FillRegion()
        {

            //string strQuery = "proc_CEMSRevamp_FillRegion_Web";

            DataSet ds1 = new DataSet();
            string strQuery = "Select 0 as Region_Code,'Select' as State from StateMaster union select Region_Code,State from StateMaster where  IsActive=1 and Region_Code<>99 order by Region_Code asc";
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


        public DataSet FillDistrict(CustomerMasterDTO customermasterDTO)
        {
            //DataSet dsDetails = new DataSet();

            //string strQuery = "select DistrictID ,DistrictName from DistrictMaster where StateID='" + customermasterDTO.p + "' and IsActive=1 ";

            //dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);

            //return dsDetails;

            DataSet ds1 = new DataSet();
            string strQuery = "select 0 as CityCode,'Select' as Name from CityMaster union select CityCode ,Name from CityMaster where RegionCode='" + customermasterDTO.p + "' and IsActive=1 ";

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


        public DataSet FillSegment1(int Segtemet2Id)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Segment2Id", Segtemet2Id);

            string strQuery = "proc_CEMSRevamp_FillSegment1_Web";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, param);
            }
            catch
            {

            }



            return dsDetails;
        }

        public DataSet FillSalesEmployee(CustomerMasterDTO customermasterDTO)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@DealerID", customermasterDTO.DealerID);

            string strQuery = "Proc_MFPL_GetSalesEmployeename";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, param);
            }
            catch
            {

            }


            return dsDetails;
        }

        public DataSet FillSegment2()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FillSegment2_Web";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }
            catch
            {

            }


            return dsDetails;
        }


        public DataSet FillCountry()
        {

            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FillCountry_Web";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }
            catch
            {

            }


            return dsDetails;
        }


        public DataSet FillCPC()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FillCPC_Web";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            }
            catch
            {

            }


            return dsDetails;
        }

        public DataSet FillCustomerType()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FillCustomerType_Web";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }
            catch
            {

            }


            return dsDetails;
        }


        public DataSet FillCustomerGroup(CustomerMasterDTO customermasterDTO)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@DealerID", customermasterDTO.DealerID);
            string strQuery = "proc_CEMSRevamp_FillCustomerGroup_Web";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, param);

            }
            catch
            {

            }


            return dsDetails;
        }

        public DataSet FillDesignation()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FillDesignation_Web";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }
            catch
            {

            }


            return dsDetails;
        }


        public DataSet FillIndustry()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FillddlIndusty_Web";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }
            catch
            {

            }


            return dsDetails;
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

        public DataSet FillStatusddl()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "FillCustomerStatus";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }
            catch
            {

            }


            return dsDetails;
        }



        public DataSet GetCustomerDetails(CustomerMasterDTO customermasterDTO)
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "CEMS_FillCustomerGrid_WEB";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }
            catch
            {
            }

            return dsDetails;


        }


        public DataSet GetContactDetails(int id)
        {

            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_Revamp_FillContactGrid";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@CustomerId", id);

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


        public DataSet GetContact()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FillddlContactPerson_Web";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }
            catch
            {

            }


            return dsDetails;
        }

        public DataSet GetCustomerDetailsById(int id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_FillCustomerDetailsById_WEB";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@CustomerId", id);

            try
            {
                //dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;

        }


        public DataSet InsertCustomer(CustomerMasterDTO customermasterDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "proc_CEMSRevamp_DML_CustomerMaster_Web";
            SqlParameter[] parameter = new SqlParameter[66];

            parameter[0] = new SqlParameter("@Mode", "Insert");
            parameter[1] = new SqlParameter("@DealerID", customermasterDTO.DealerID);
            parameter[2] = new SqlParameter("@CustomerName", customermasterDTO.CustomerName);
            parameter[3] = new SqlParameter("@Alias", customermasterDTO.Alias);
            parameter[4] = new SqlParameter("@Segment1", customermasterDTO.Segment1);
            parameter[5] = new SqlParameter("@Segment2", customermasterDTO.Segment2);
            parameter[6] = new SqlParameter("@CPCDetails", customermasterDTO.CPCDetails);
            parameter[7] = new SqlParameter("@CustomerType", customermasterDTO.CustomerType);
            parameter[8] = new SqlParameter("@IndustryType1", customermasterDTO.IndustryType1);
            parameter[9] = new SqlParameter("@IndustryType2", customermasterDTO.IndustryType2);
            parameter[10] = new SqlParameter("@IndustryType3", customermasterDTO.IndustryType3);
            parameter[11] = new SqlParameter("@IndustryType4", customermasterDTO.IndustryType4);
            parameter[12] = new SqlParameter("@IndustryType5", customermasterDTO.IndustryType5);
            parameter[13] = new SqlParameter("@PriceCondition", customermasterDTO.PriceCondition);

            parameter[14] = new SqlParameter("@Address1", customermasterDTO.Address1);
            parameter[15] = new SqlParameter("@Address2", customermasterDTO.Address2);
            parameter[16] = new SqlParameter("@Location", customermasterDTO.Location);
            parameter[17] = new SqlParameter("@Region", customermasterDTO.RegionID);
            parameter[18] = new SqlParameter("@Distributor", customermasterDTO.DistributorName);
            parameter[19] = new SqlParameter("@SalesEmployee", customermasterDTO.SalesEmployee);

            parameter[20] = new SqlParameter("@Email", customermasterDTO.Email);
            parameter[21] = new SqlParameter("@PhoneNo", customermasterDTO.PhoneNo);
            parameter[22] = new SqlParameter("@MobileNo", customermasterDTO.MobileNo);

            parameter[23] = new SqlParameter("@MobileNo2", customermasterDTO.MobileNo2);
            parameter[24] = new SqlParameter("@LandLineNo2", customermasterDTO.LandLineNo2);
            parameter[25] = new SqlParameter("@KeyDecisionInflulevel", customermasterDTO.KeyDecisionInflulevel);
            parameter[26] = new SqlParameter("@EccNo", customermasterDTO.EccNo);
            parameter[27] = new SqlParameter("@ExciseRegNo", customermasterDTO.ExciseRegNo);
            parameter[28] = new SqlParameter("@Exciserange", customermasterDTO.Exciserange);
            parameter[29] = new SqlParameter("@ExciseDivision", customermasterDTO.ExciseDivision);
            parameter[30] = new SqlParameter("@ExciseCommissionrate", customermasterDTO.ExciseCommissionrate);
            parameter[31] = new SqlParameter("@ExciseIndicator", customermasterDTO.ExciseIndicator);
            parameter[32] = new SqlParameter("@CSTNumber", customermasterDTO.CSTNumber);
            parameter[33] = new SqlParameter("@VATNumberorLST", customermasterDTO.VATNumberorLST);
            parameter[34] = new SqlParameter("@PermanentAccNo", customermasterDTO.PermanentAccNo);
            parameter[35] = new SqlParameter("@PANReferenceNo", customermasterDTO.PANReferenceNo);
            parameter[36] = new SqlParameter("@Country", customermasterDTO.CountryID);
            parameter[37] = new SqlParameter("@BankKey", customermasterDTO.BankKey);
            parameter[38] = new SqlParameter("@BankAccNo", customermasterDTO.BankAccNo);
            parameter[39] = new SqlParameter("@StreetName", customermasterDTO.StreetName);
            parameter[40] = new SqlParameter("@City", customermasterDTO.City);

            parameter[41] = new SqlParameter("@BankBranch", customermasterDTO.BankBranch);
            parameter[42] = new SqlParameter("@MICR", customermasterDTO.MICR);
            parameter[43] = new SqlParameter("@IFSC", customermasterDTO.IFSC);
            parameter[44] = new SqlParameter("@BatchAndExpiryPrint", customermasterDTO.BatchAndExpiryPrint);
            parameter[45] = new SqlParameter("@ReceivingPoint", customermasterDTO.ReceivingPoint);
            parameter[46] = new SqlParameter("@UnloadingPoint", customermasterDTO.UnloadingPoint);
            parameter[47] = new SqlParameter("@DepartmentNo", customermasterDTO.DepartmentNo);
            parameter[48] = new SqlParameter("@FSSAILicense", customermasterDTO.FSSAILicense);
            parameter[49] = new SqlParameter("@ValidFrom", customermasterDTO.ValidFrom);
            parameter[50] = new SqlParameter("@ValidTo", customermasterDTO.ValidTo);
            parameter[51] = new SqlParameter("@AccountGroup", customermasterDTO.AccountGroup);
            parameter[52] = new SqlParameter("@DistrictID", customermasterDTO.DistrictID);

            parameter[53] = new SqlParameter("@DistributorName", customermasterDTO.DistributorName);
            parameter[54] = new SqlParameter("@CustomerSAPNo", customermasterDTO.CustomerSAPNo);
            parameter[55] = new SqlParameter("@CustomerStatus", customermasterDTO.CustomerStatus);
            parameter[56] = new SqlParameter("@Alias2", customermasterDTO.Alias2);
            parameter[57] = new SqlParameter("@BankName", customermasterDTO.BankName);
            parameter[58] = new SqlParameter("@PaymentTermID", customermasterDTO.PaymentTermID);
            parameter[59] = new SqlParameter("@PinCode", customermasterDTO.Pincode);
            parameter[60] = new SqlParameter("@lat", customermasterDTO.lat);
            parameter[61] = new SqlParameter("@lng", customermasterDTO.lng);
            parameter[62] = new SqlParameter("@UserID", customermasterDTO.UserID);

            parameter[63] = new SqlParameter("@GSTIN", customermasterDTO.GSTN);
            parameter[64] = new SqlParameter("@IsGST", customermasterDTO.GSTRegistered);
            parameter[65] = new SqlParameter("@IsSEZ", customermasterDTO.IsSEZCustomer);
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


        public int UpdateCustomer(CustomerMasterDTO customermasterDTO)
        {
            int result = 0;
            string sp_name = "proc_CEMSRevamp_DML_CustomerMaster_Web";

            SqlParameter[] parameter = new SqlParameter[65];
            parameter[0] = new SqlParameter("@Mode", "UPDATE");
            parameter[1] = new SqlParameter("@DealerID", customermasterDTO.DealerID);
            parameter[2] = new SqlParameter("@CustomerName", customermasterDTO.CustomerName);
            parameter[3] = new SqlParameter("@Alias", customermasterDTO.Alias);
            parameter[4] = new SqlParameter("@Segment1", customermasterDTO.Segment1);
            parameter[5] = new SqlParameter("@Segment2", customermasterDTO.Segment2);
            parameter[6] = new SqlParameter("@CPCDetails", customermasterDTO.CPCDetails);
            parameter[7] = new SqlParameter("@CustomerType", customermasterDTO.CustomerType);
            parameter[8] = new SqlParameter("@IndustryType1", customermasterDTO.IndustryType1);
            parameter[9] = new SqlParameter("@IndustryType2", customermasterDTO.IndustryType2);
            parameter[10] = new SqlParameter("@IndustryType3", customermasterDTO.IndustryType3);
            parameter[11] = new SqlParameter("@IndustryType4", customermasterDTO.IndustryType4);
            parameter[12] = new SqlParameter("@IndustryType5", customermasterDTO.IndustryType5);
            parameter[13] = new SqlParameter("@PriceCondition", customermasterDTO.PriceCondition);
            parameter[14] = new SqlParameter("@Address1", customermasterDTO.Address1);
            parameter[15] = new SqlParameter("@Address2", customermasterDTO.Address2);
            parameter[16] = new SqlParameter("@Location", customermasterDTO.Location);
            parameter[17] = new SqlParameter("@Region", customermasterDTO.RegionID);
            parameter[18] = new SqlParameter("@Distributor", customermasterDTO.DistributorName);
            parameter[19] = new SqlParameter("@SalesEmployee", customermasterDTO.SalesEmployee);

            parameter[20] = new SqlParameter("@Email", customermasterDTO.Email);
            parameter[21] = new SqlParameter("@PhoneNo", customermasterDTO.PhoneNo);
            parameter[22] = new SqlParameter("@MobileNo", customermasterDTO.MobileNo);

            parameter[23] = new SqlParameter("@MobileNo2", customermasterDTO.MobileNo2);
            parameter[24] = new SqlParameter("@LandLineNo2", customermasterDTO.LandLineNo2);
            parameter[25] = new SqlParameter("@KeyDecisionInflulevel", customermasterDTO.KeyDecisionInflulevel);
            parameter[26] = new SqlParameter("@EccNo", customermasterDTO.EccNo);
            parameter[27] = new SqlParameter("@ExciseRegNo", customermasterDTO.ExciseRegNo);
            parameter[28] = new SqlParameter("@Exciserange", customermasterDTO.Exciserange);
            parameter[29] = new SqlParameter("@ExciseDivision", customermasterDTO.ExciseDivision);
            parameter[30] = new SqlParameter("@ExciseCommissionrate", customermasterDTO.ExciseCommissionrate);
            parameter[31] = new SqlParameter("@ExciseIndicator", customermasterDTO.ExciseIndicator);
            parameter[32] = new SqlParameter("@CSTNumber", customermasterDTO.CSTNumber);
            parameter[33] = new SqlParameter("@VATNumberorLST", customermasterDTO.VATNumberorLST);
            parameter[34] = new SqlParameter("@PermanentAccNo", customermasterDTO.PermanentAccNo);
            parameter[35] = new SqlParameter("@PANReferenceNo", customermasterDTO.PANReferenceNo);
            parameter[36] = new SqlParameter("@Country", customermasterDTO.CountryID);
            parameter[37] = new SqlParameter("@BankKey", customermasterDTO.BankKey);
            parameter[38] = new SqlParameter("@BankAccNo", customermasterDTO.BankAccNo);
            parameter[39] = new SqlParameter("@StreetName", customermasterDTO.StreetName);
            parameter[40] = new SqlParameter("@City", customermasterDTO.City);

            parameter[41] = new SqlParameter("@BankBranch", customermasterDTO.BankBranch);
            parameter[42] = new SqlParameter("@MICR", customermasterDTO.MICR);
            parameter[43] = new SqlParameter("@IFSC", customermasterDTO.IFSC);
            parameter[44] = new SqlParameter("@BatchAndExpiryPrint", customermasterDTO.BatchAndExpiryPrint);
            parameter[45] = new SqlParameter("@ReceivingPoint", customermasterDTO.ReceivingPoint);
            parameter[46] = new SqlParameter("@UnloadingPoint", customermasterDTO.UnloadingPoint);

            parameter[47] = new SqlParameter("@DepartmentNo", customermasterDTO.DepartmentNo);
            parameter[48] = new SqlParameter("@FSSAILicense", customermasterDTO.FSSAILicense);
            parameter[49] = new SqlParameter("@ValidFrom", customermasterDTO.ValidFrom);
            parameter[50] = new SqlParameter("@ValidTo", customermasterDTO.ValidTo);
            parameter[51] = new SqlParameter("@AccountGroup", customermasterDTO.AccountGroup);
            parameter[52] = new SqlParameter("@customerId", Convert.ToInt32(customermasterDTO.CustomerID));
            parameter[53] = new SqlParameter("@DistrictID", customermasterDTO.DistrictID);

            parameter[54] = new SqlParameter("@DistributorName", customermasterDTO.DistributorName);
            parameter[55] = new SqlParameter("@CustomerSAPNo", customermasterDTO.CustomerSAPNo);
            parameter[56] = new SqlParameter("@CustomerStatus", customermasterDTO.CustomerStatus);
            parameter[57] = new SqlParameter("@Alias2", customermasterDTO.Alias2);
            parameter[58] = new SqlParameter("@BankName", customermasterDTO.BankName);
            parameter[59] = new SqlParameter("@PaymentTermID", customermasterDTO.PaymentTermID);
            parameter[60] = new SqlParameter("@PinCode", customermasterDTO.Pincode);
            parameter[61] = new SqlParameter("@UserID", customermasterDTO.UserID);

            parameter[62] = new SqlParameter("@GSTIN", customermasterDTO.GSTN);
            parameter[63] = new SqlParameter("@IsGST", customermasterDTO.GSTRegistered);
            parameter[64] = new SqlParameter("@IsSEZ", customermasterDTO.IsSEZCustomer);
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

        public DataSet FillDistributorName(CustomerMasterDTO customermasterDTO)
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FilldistributorName";

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@userid", customermasterDTO.UserID);
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, parameter);
            }
            catch
            {

            }


            return dsDetails;
        }

        public DataSet FillDistributorName1()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_CEMSRevamp_FilldistributorName1";

            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }

            catch
            {

            }

            return dsDetails;
        }

        public int ActiDeacti(CustomerMasterDTO customermasterDTO)
        {
            int result = 0;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_CustomerMaster_Web";

            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("customerId", customermasterDTO.CustomerID);
            parameter[1] = new SqlParameter("@IsActive", customermasterDTO.Status);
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


        public DataSet GetDealerStateID(CustomerMasterDTO customermasterDTO)
        {
            DataSet ds = new DataSet();
            string sp_name = "Proc_MFPL_DealerStateID";
            SqlParameter[] sparam = new SqlParameter[1];
            sparam[0] = new SqlParameter("@UserID", customermasterDTO.UserID);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, sparam);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }



        public DataSet GetDistributrName(CustomerMasterDTO customermasterDTO)
        {
            DataSet ds = new DataSet();
            string sp_name = "Proc_MFPL_GetDistributorName";
            SqlParameter[] sparam = new SqlParameter[2];
            sparam[0] = new SqlParameter("@UserID", customermasterDTO.UserID);
            sparam[1] = new SqlParameter("@Operation", "GetDistributorName");
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, sparam);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public DataSet FillSubSegment(int segment1ID)
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Segment1Id", segment1ID);

            string strQuery = "proc_CEMSRevamp_FillSubSegment_Web";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, param);
            }
            catch
            {

            }


            return dsDetails;
            // throw new NotImplementedException();
        }

        public DataSet GetShiptoDatauser()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select shiptoid,customerid,shiptoname from CustomerShipToMaster";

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


        public DataSet GetOwnShiptoData(int customerID)
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select shiptoid,customerid,shiptoname from CustomerShipToMaster where customerid=" + customerID + "";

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
        public DataSet GetShiptoData(string ShiptoID)
        {

            DataSet ds = new DataSet();
            string sp_name = "Proc_MFPL_GetShiptoDetails";
            SqlParameter[] sparam = new SqlParameter[2];
            sparam[0] = new SqlParameter("@ShiptoID", ShiptoID);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, sparam);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;

        }

        public bool UpdateShipToDetails(CustomerMasterDTO customermasterDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_MFPL_UpdateShipToDetail";
            SqlParameter[] parameter = new SqlParameter[10];

            parameter[0] = new SqlParameter("@CustomerID", customermasterDTO.CustomerID);
            parameter[1] = new SqlParameter("@Address1", customermasterDTO.ShiptoAddress1);
            parameter[2] = new SqlParameter("@Address2", customermasterDTO.ShiptoAddress2);
            parameter[3] = new SqlParameter("@Location", customermasterDTO.ShiptoLocation);
            parameter[4] = new SqlParameter("@StateID", customermasterDTO.ShiptoStateID);
            parameter[5] = new SqlParameter("@DistrictID", customermasterDTO.ShiptoDistrict);
            parameter[6] = new SqlParameter("@MobilNo", customermasterDTO.ShiptoMobileNo);
            parameter[7] = new SqlParameter("@PhonNo", customermasterDTO.ShiptoPhoneNo);
            parameter[8] = new SqlParameter("@ShipToName", customermasterDTO.shiptoName);
            parameter[9] = new SqlParameter("@ShiptoID", customermasterDTO.ShiptoID);

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            if (RowsAffected > 0)
            {
                result = true;
            }
            return result;
        }

        public DataSet InsertShiptoDetails(CustomerMasterDTO customermasterDTO)
        {
            DataSet ds = new DataSet();
            int result = 0;
            string sp_name = "Proc_MFPL_InsertCustomerShipToDetails";

            SqlParameter[] parameter = new SqlParameter[9];

            parameter[0] = new SqlParameter("@CustomerID", customermasterDTO.CustomerID);
            parameter[1] = new SqlParameter("@Address1", customermasterDTO.ShiptoAddress1);
            parameter[2] = new SqlParameter("@Address2", customermasterDTO.ShiptoAddress2);
            parameter[3] = new SqlParameter("@Location", customermasterDTO.ShiptoLocation);
            parameter[4] = new SqlParameter("@StateID", customermasterDTO.ShiptoStateID);
            parameter[5] = new SqlParameter("@DistrictID", customermasterDTO.ShiptoDistrict);
            parameter[6] = new SqlParameter("@MobilNo", customermasterDTO.ShiptoMobileNo);
            parameter[7] = new SqlParameter("@PhonNo", customermasterDTO.ShiptoPhoneNo);
            parameter[8] = new SqlParameter("@ShipToName", customermasterDTO.shiptoName);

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

        public DataSet CheckMobileNumber(CustomerMasterDTO customermasterDTO)
        {
            DataSet ds = new DataSet();
            string sp_name = "proc_mfpl_CheckMobileNumber_CustomerMaster";
            SqlParameter[] sparam = new SqlParameter[2];
            sparam[0] = new SqlParameter("@mobileNo", customermasterDTO.MobileNo);
            sparam[1] = new SqlParameter("@DealerID", customermasterDTO.DealerID);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, sparam);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public bool UpdateLatLong(string customerId, string lattitute, string longitude)
        {
            bool result = false;
            int RowsAffected = 0;
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMSRevamp_DML_UpdateLatLong";
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@customerId", customerId);
            parameter[1] = new SqlParameter("@lattitute", lattitute);
            parameter[2] = new SqlParameter("@longitude", longitude);
            parameter[3] = new SqlParameter("@Mode", "UpdateLatLong");

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            if (RowsAffected > 0)
            {
                result = true;
            }
            return result;
        }
    }
}

