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
    public class SchemesDataAccess
    {
        public DataSet FillDropdown()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "Proc_CEMSRevamp_DropBoxDiscount";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }

        public DataSet FillSegment1Dropdown(SchemesDTO schemesDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_FillDDSegment1";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Segment2ID", schemesDTO.Segment2ID);
            param[1] = new SqlParameter("@Operation", "FillDDSegment1");
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }


      

        public DataSet FillDealersCustomerDropdown(SchemesDTO schemesDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_GetDealersCustomer";
            SqlParameter[] param = new SqlParameter[1];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@DealersID", schemesDTO.DealersID);
            //param[1] = new SqlParameter("@Operation", "CheckRecord");
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetMFPLDiscountMatrixDetailsByID(SchemesDTO schemesDTO)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_FillSchemDiscountDetailsById_WEB";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ID", schemesDTO.DiscountID);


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

        public DataSet dropdownstateName()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_MFPLStateName";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDataInStateNameDropdown");
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public int ActivateDeactivate(SchemesDTO schemesDTO)
        {
            string sp_name = "proc_CEMSMFPL_ActivateDeactivateDiscountMatrixMaster";
            int result = 0;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@DiscountID", schemesDTO.DiscountID);
            parameter[1] = new SqlParameter("@IsActive", schemesDTO.status);

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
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

        public DataSet GetDiscountMatrixDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "Proc_MFPL_FillGridDiscountMatrixMaster";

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



       

        public DataSet CheckData(SchemesDTO schemesDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_CheckDiscountMatrixMasterData";
            SqlParameter[] param = new SqlParameter[6];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@ItemID", schemesDTO.ItemID);
            param[1] = new SqlParameter("@ProperStartDate", schemesDTO.ProperStartDate);
            param[2] = new SqlParameter("@ProperEndDate", schemesDTO.ProperEndDate);
            param[3] = new SqlParameter("@DiscountBy", schemesDTO.DiscountBy);
            param[4] = new SqlParameter("@DiscountCategory", schemesDTO.DiscountCategory);//discountmatrixmasterdto.DiscountCategory
            param[5] = new SqlParameter("@Operation", "CheckRecord");
            //param[6] = new SqlParameter("@DealerID", discountmatrixmasterdto.DealersID);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet MFPLDiscountMatrixDetails(int id1)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_GetDiscountDetails_WEB";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@DiscountID", id1);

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

        public DataSet CheckExistingEndDate(SchemesDTO schemesDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_CheckCheckExistingEndDateData";
            SqlParameter[] param = new SqlParameter[3];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@ItemID", schemesDTO.ItemID);
            param[1] = new SqlParameter("@DiscountCategory", schemesDTO.DiscountCategory);
            param[2] = new SqlParameter("@Operation", "CheckRecord");
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet InsertDiscount(SchemesDTO schemesDTO)
        {
            DataSet ds1 = new DataSet();
            int result = 0;
            //int RowsAffected = 0;
            string sp_name = "Proc_MFPL_InsertDiscountMatrixMaster";
            SqlParameter[] parameter = new SqlParameter[22];

            parameter[0] = new SqlParameter("@DiscountBy", schemesDTO.DiscountBy);
            parameter[1] = new SqlParameter("@DiscountCategory", schemesDTO.DiscountCategory);
            parameter[2] = new SqlParameter("@ItemID", schemesDTO.ItemID);
            parameter[3] = new SqlParameter("@ProductDescription", schemesDTO.ProductDescription);
            parameter[4] = new SqlParameter("@DiscountType", schemesDTO.DiscountType);
            parameter[5] = new SqlParameter("@DiscountValue", schemesDTO.DiscountValue);
            parameter[6] = new SqlParameter("@AssignTo", schemesDTO.AssignTo);
            parameter[7] = new SqlParameter("@CustomerName", schemesDTO.CustomerName);
            parameter[8] = new SqlParameter("@Segment1", schemesDTO.Segment1);
            parameter[9] = new SqlParameter("@Segment2", schemesDTO.Segment2);
            parameter[10] = new SqlParameter("@CPCCustomerGroup", schemesDTO.CPCGroup);
            parameter[11] = new SqlParameter("@ClaimGeneration", schemesDTO.ClaimGeneration);
            parameter[12] = new SqlParameter("@Startdate", schemesDTO.Startdate);
            parameter[13] = new SqlParameter("@EndDate", schemesDTO.EndDate);
            parameter[14] = new SqlParameter("@DiscountName", schemesDTO.DiscountName);
            parameter[15] = new SqlParameter("@DealersCustomerID", schemesDTO.DealersCustomerID);
            parameter[16] = new SqlParameter("@Mode", "Insert");
            parameter[17] = new SqlParameter("@DealerID", schemesDTO.DealersID);
            parameter[18] = new SqlParameter("@schemes", schemesDTO.schemes);
            parameter[19] = new SqlParameter("@Schemedescription", schemesDTO.SchemeDescription);
            parameter[20] = new SqlParameter("@DistributorID", schemesDTO.Distributor);
            parameter[21] = new SqlParameter("@StateID", schemesDTO.StateID);

            try
            {
                ds1 = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }

            return ds1;
        }

        public int UpdateDetails(SchemesDTO schemesDTO)
        {
            int result = 0;

            DataSet ds = new DataSet();
            //int RowsAffected = 0;
            string sp_name = "Proc_MFPL_InsertDiscountMatrixMaster";

            SqlParameter[] parameter = new SqlParameter[17];
            parameter[0] = new SqlParameter("@DiscountID", schemesDTO.DiscountID);
            parameter[1] = new SqlParameter("@DiscountBy", schemesDTO.DiscountBy);
            parameter[2] = new SqlParameter("@DiscountCategory", schemesDTO.DiscountCategory);
            parameter[3] = new SqlParameter("@ItemID", schemesDTO.ItemID);
            parameter[4] = new SqlParameter("@ProductDescription", schemesDTO.ProductDescription);
            parameter[5] = new SqlParameter("@DiscountType", schemesDTO.DiscountType);
            parameter[6] = new SqlParameter("@DiscountValue", schemesDTO.DiscountValue);
            parameter[7] = new SqlParameter("@AssignTo", schemesDTO.AssignTo);
            parameter[8] = new SqlParameter("@CustomerName", schemesDTO.CustomerName);
            parameter[9] = new SqlParameter("@Segment1", schemesDTO.Segment1);
            parameter[10] = new SqlParameter("@Segment2", schemesDTO.Segment2);
            parameter[11] = new SqlParameter("@CPCCustomerGroup", schemesDTO.CPCGroup);
            parameter[12] = new SqlParameter("@ClaimGeneration", schemesDTO.ClaimGeneration);
            parameter[13] = new SqlParameter("@Startdate", schemesDTO.Startdate);
            parameter[14] = new SqlParameter("@EndDate", schemesDTO.EndDate);
            parameter[15] = new SqlParameter("@DiscountName", schemesDTO.DiscountName);
            //parameter[16] = new SqlParameter("@DiscountID", discountmatrixmasterdto.DiscountID);
            parameter[16] = new SqlParameter("@Mode", "Update");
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

        public DataSet GetDiscountschemeDetails()
        {

            // throw new NotImplementedException();

            DataSet ds = new DataSet();
            string CommandString = "[Proc_MFPL_FillGridDiscountschemeMaster]";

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

        public DataSet InsertDiscountSchemes(SchemesDTO schemesDTO)
        {
            DataSet ds2 = new DataSet();
            int result = 0;
            //int RowsAffected = 0;
            string sp_name = "Proc_MFPL_InsertDiscountSchemeMatrixMaster";
            SqlParameter[] parameter = new SqlParameter[21];

            parameter[0] = new SqlParameter("@DiscountBy", schemesDTO.DiscountBy);
            parameter[1] = new SqlParameter("@DiscountCategory", schemesDTO.DiscountCategory);
            parameter[2] = new SqlParameter("@ItemID", schemesDTO.ItemID);
            parameter[3] = new SqlParameter("@ProductDescription", schemesDTO.ProductDescription);
            parameter[4] = new SqlParameter("@DiscountType", schemesDTO.DiscountType);
            parameter[5] = new SqlParameter("@DiscountValue", schemesDTO.DiscountValue);
            parameter[6] = new SqlParameter("@AssignTo", schemesDTO.AssignTo);
            parameter[7] = new SqlParameter("@CustomerName", schemesDTO.CustomerName);
            parameter[8] = new SqlParameter("@Segment1", schemesDTO.Segment1);
            parameter[9] = new SqlParameter("@Segment2", schemesDTO.Segment2);
            parameter[10] = new SqlParameter("@CPCCustomerGroup", schemesDTO.CPCGroup);
            parameter[11] = new SqlParameter("@ClaimGeneration", schemesDTO.ClaimGeneration);
            parameter[12] = new SqlParameter("@Startdate", schemesDTO.Startdate);
            parameter[13] = new SqlParameter("@EndDate", schemesDTO.EndDate);
            parameter[14] = new SqlParameter("@DiscountName", schemesDTO.DiscountName);
            parameter[15] = new SqlParameter("@DealersCustomerID", schemesDTO.DealersCustomerID);
            parameter[16] = new SqlParameter("@Mode", "Insert");
            parameter[17] = new SqlParameter("@DealerID", schemesDTO.DealersID);
            parameter[18] = new SqlParameter("@schemes", schemesDTO.schemes);
            parameter[19] = new SqlParameter("@producttype", schemesDTO.producttype);
            parameter[20] = new SqlParameter("@DiscountID", schemesDTO.DiscountID);
            try
            {
                ds2 = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }

            return ds2;
            //throw new NotImplementedException();
        }


        public DataSet InsertSchemesProducts(SchemesDTO schemesDTO)
        {
            DataSet ds2 = new DataSet();
            int result = 0;
            //int RowsAffected = 0;
            string sp_name = "Proc_MFPL_InsertScheme";
            SqlParameter[] parameter = new SqlParameter[23];

            parameter[0] = new SqlParameter("@DiscountBy", schemesDTO.DiscountBy);
            parameter[1] = new SqlParameter("@DiscountCategory", schemesDTO.DiscountCategory);
            parameter[2] = new SqlParameter("@ItemID", schemesDTO.ItemID);
            parameter[3] = new SqlParameter("@ProductDescription", schemesDTO.ProductDescription);
            parameter[4] = new SqlParameter("@DiscountType", schemesDTO.DiscountType);
            parameter[5] = new SqlParameter("@DiscountValue", schemesDTO.DiscountValue);
            parameter[6] = new SqlParameter("@AssignTo", schemesDTO.AssignTo);
            parameter[7] = new SqlParameter("@CustomerName", schemesDTO.CustomerName);
            parameter[8] = new SqlParameter("@Segment1", schemesDTO.Segment1);
            parameter[9] = new SqlParameter("@Segment2", schemesDTO.Segment2);
            parameter[10] = new SqlParameter("@CPCCustomerGroup", schemesDTO.CPCGroup);
            parameter[11] = new SqlParameter("@ClaimGeneration", schemesDTO.ClaimGeneration);
            parameter[12] = new SqlParameter("@Startdate", schemesDTO.Startdate);
            parameter[13] = new SqlParameter("@EndDate", schemesDTO.EndDate);
            parameter[14] = new SqlParameter("@DiscountName", schemesDTO.DiscountName);
            parameter[15] = new SqlParameter("@DealersCustomerID", schemesDTO.DealersCustomerID);
            parameter[16] = new SqlParameter("@Mode", "Insert");
            parameter[17] = new SqlParameter("@DealerID", schemesDTO.DealersID);
            parameter[18] = new SqlParameter("@schemes", schemesDTO.schemes);
            parameter[19] = new SqlParameter("@producttype", schemesDTO.producttype);
            parameter[20] = new SqlParameter("@DiscountID", schemesDTO.DiscountID);
            parameter[21] = new SqlParameter("@Baseproducttype", schemesDTO.BaseDiscountType);
            parameter[22] = new SqlParameter("@BaseDiscountValue", schemesDTO.BaseDiscountValue);
            try
            {
                ds2 = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }

            return ds2;
         
        }
    }
}
