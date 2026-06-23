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
    public class DiscountMatrixMasterDataAccess : IDiscountMatrixMasterDataAccess
    {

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


        public DataSet FillDropdown()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "Proc_CEMSRevamp_DropBoxDiscount";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }


        public int ActivateDeactivate(DiscountMatrixMasterDTO discountmatrixmasterdto)
        {
            string sp_name = "proc_CEMSMFPL_ActivateDeactivateDiscountMatrixMaster";
            int result = 0;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@DiscountID", discountmatrixmasterdto.DiscountID);
            parameter[1] = new SqlParameter("@IsActive", discountmatrixmasterdto.status);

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

        public int UpdateDetails(DiscountMatrixMasterDTO discountmatrixmasterdto)
        {
            int result = 0;

            DataSet ds = new DataSet();
            //int RowsAffected = 0;
            string sp_name = "Proc_MFPL_InsertDiscountMatrixMaster";

            SqlParameter[] parameter = new SqlParameter[17];
            parameter[0] = new SqlParameter("@DiscountID", discountmatrixmasterdto.DiscountID);
            parameter[1] = new SqlParameter("@DiscountBy", discountmatrixmasterdto.DiscountBy);
            parameter[2] = new SqlParameter("@DiscountCategory", discountmatrixmasterdto.DiscountCategory);
            parameter[3] = new SqlParameter("@ItemID", discountmatrixmasterdto.ProductCode);
            parameter[4] = new SqlParameter("@ProductDescription", discountmatrixmasterdto.ProductDescription);
            parameter[5] = new SqlParameter("@DiscountType", discountmatrixmasterdto.DiscountType);
            parameter[6] = new SqlParameter("@DiscountValue", discountmatrixmasterdto.DiscountValue);
            parameter[7] = new SqlParameter("@AssignTo", discountmatrixmasterdto.AssignTo);
            parameter[8] = new SqlParameter("@CustomerName", discountmatrixmasterdto.CustomerName);
            parameter[9] = new SqlParameter("@Segment1", discountmatrixmasterdto.Segment1);
            parameter[10] = new SqlParameter("@Segment2", discountmatrixmasterdto.Segment2);
            parameter[11] = new SqlParameter("@CPCCustomerGroup", discountmatrixmasterdto.CPCGroup);
            parameter[12] = new SqlParameter("@ClaimGeneration", discountmatrixmasterdto.ClaimGeneration);
            parameter[13] = new SqlParameter("@Startdate", discountmatrixmasterdto.Startdate);
            parameter[14] = new SqlParameter("@EndDate", discountmatrixmasterdto.EndDate);
            parameter[15] = new SqlParameter("@DiscountName", discountmatrixmasterdto.DiscountName);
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
            //try
            //{
            //    RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            //}
            //catch (Exception)
            //{
            //    throw;
            //}
            //if (RowsAffected > 0)
            //{
            //    result = true;
            //}
            //return result;
        }

        public DataSet CompleteDiscountRequest_secondary(int dRID)
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_mfpl_discountRequest_MFPLDiscount";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@id", dRID);
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, parameter);
            }

            catch
            {

            }
            return dsDetails;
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

        public DataSet GetMFPLDiscountMatrixDetailsByID(int id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_FillDiscountDetailsById_WEB";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@DiscountID", id);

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

        public DataSet InsertDiscount(DiscountMatrixMasterDTO discountmatrixmasterdto)
        {
            DataSet ds1 = new DataSet();
            int result = 0;
            //int RowsAffected = 0;
            string sp_name = "Proc_MFPL_InsertDiscountMatrixMaster";
            SqlParameter[] parameter = new SqlParameter[18];

            parameter[0] = new SqlParameter("@DiscountBy", discountmatrixmasterdto.DiscountBy);
            parameter[1] = new SqlParameter("@DiscountCategory", discountmatrixmasterdto.DiscountCategory);
            parameter[2] = new SqlParameter("@ItemID", discountmatrixmasterdto.ItemID);
            parameter[3] = new SqlParameter("@ProductDescription", discountmatrixmasterdto.ProductDescription);
            parameter[4] = new SqlParameter("@DiscountType", discountmatrixmasterdto.DiscountType);
            parameter[5] = new SqlParameter("@DiscountValue", discountmatrixmasterdto.DiscountValue);
            parameter[6] = new SqlParameter("@AssignTo", discountmatrixmasterdto.AssignTo);
            parameter[7] = new SqlParameter("@CustomerName", discountmatrixmasterdto.CustomerName);
            parameter[8] = new SqlParameter("@Segment1", discountmatrixmasterdto.Segment1);
            parameter[9] = new SqlParameter("@Segment2", discountmatrixmasterdto.Segment2);
            parameter[10] = new SqlParameter("@CPCCustomerGroup", discountmatrixmasterdto.CPCGroup);
            parameter[11] = new SqlParameter("@ClaimGeneration", discountmatrixmasterdto.ClaimGeneration);
            parameter[12] = new SqlParameter("@Startdate", discountmatrixmasterdto.Startdate);
            parameter[13] = new SqlParameter("@EndDate", discountmatrixmasterdto.EndDate);
            parameter[14] = new SqlParameter("@DiscountName", discountmatrixmasterdto.DiscountName);
            parameter[15] = new SqlParameter("@DealersCustomerID", discountmatrixmasterdto.DealersCustomerID);
            parameter[16] = new SqlParameter("@Mode", "Insert");
            parameter[17] = new SqlParameter("@DealerID", discountmatrixmasterdto.DealersID);


            try
            {
                ds1 = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }

            return ds1;
            //try
            //{
            //    RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            //}
            //catch (Exception)
            //{
            //    throw;
            //}
            //if (RowsAffected > 0)
            //{
            //    result = true;
            //}
            //return result;
        }


        public DataSet CheckData(DiscountMatrixMasterDTO discountmatrixmasterdto)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_CheckDiscountMatrixMasterData";
            SqlParameter[] param = new SqlParameter[11];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@ItemID", discountmatrixmasterdto.ItemID);
            param[1] = new SqlParameter("@ProperStartDate", discountmatrixmasterdto.ProperStartDate);
            param[2] = new SqlParameter("@ProperEndDate", discountmatrixmasterdto.ProperEndDate);
            param[3] = new SqlParameter("@DiscountBy", discountmatrixmasterdto.DiscountBy);
            param[4] = new SqlParameter("@DiscountCategory", discountmatrixmasterdto.DiscountCategory);//discountmatrixmasterdto.DiscountCategory
            param[5] = new SqlParameter("@Operation", "CheckRecord");
            param[6] = new SqlParameter("@DealerID", discountmatrixmasterdto.DealersID);
            param[7] = new SqlParameter("@CustomerID", discountmatrixmasterdto.CustomerName);
            param[8] = new SqlParameter("@Segment1", discountmatrixmasterdto.Segment1);
            param[9] = new SqlParameter("@Segment2", discountmatrixmasterdto.Segment2);
            param[10] = new SqlParameter("@CPCCustomerGroup", discountmatrixmasterdto.CPCGroup);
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

        public DataSet CheckExistingEndDate(DiscountMatrixMasterDTO discountmatrixmasterdto)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_CheckCheckExistingEndDateData";
            SqlParameter[] param = new SqlParameter[9];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@ItemID", discountmatrixmasterdto.ItemID);
            param[1] = new SqlParameter("@DiscountCategory", discountmatrixmasterdto.DiscountCategory);
            param[2] = new SqlParameter("@Operation", "CheckRecord");
            param[3] = new SqlParameter("@DealerID", discountmatrixmasterdto.DealersID);
            param[4] = new SqlParameter("@CustomerID", discountmatrixmasterdto.CustomerName);
            param[5] = new SqlParameter("@Segment1", discountmatrixmasterdto.Segment1);
            param[6] = new SqlParameter("@Segment2", discountmatrixmasterdto.Segment2);
            param[7] = new SqlParameter("@CPCCustomerGroup", discountmatrixmasterdto.CPCGroup);
            param[8] = new SqlParameter("@DiscountBy", discountmatrixmasterdto.DiscountBy);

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

        public DataSet FillDealersCustomerDropdown(DiscountMatrixMasterDTO discountmatrixmasterdto)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_GetDealersCustomer";
            SqlParameter[] param = new SqlParameter[1];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@DealersID", discountmatrixmasterdto.DealersID);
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

        public DataSet FillSegment2Dropdown(DiscountMatrixMasterDTO discountmatrixmasterdto)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_FillDDSegment2";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Segment1ID", discountmatrixmasterdto.Segment1ID);
            param[1] = new SqlParameter("@Operation", "FillDDSegment2");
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

        public DataSet FillSegment1Dropdown(DiscountMatrixMasterDTO discountmatrixmasterdto)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_FillDDSegment1";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Segment2ID", discountmatrixmasterdto.Segment2ID);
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
    }
}
