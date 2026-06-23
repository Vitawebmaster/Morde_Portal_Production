using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;


namespace CEMS.DataAccess
{
    public class DealerDiscountMatrixDataAccess : IDealerDiscountMatrixDataAccess
    {

        public DataSet GetDiscountMatrixDetails(DealerDiscountMatrixDTO dealerDiscountMatrixdto)
        {
            DataSet ds = new DataSet();

            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@DealerID", dealerDiscountMatrixdto.dealerID);

            string CommandString = "Proc_MFPL_FillGridDealer_DiscountMatrixMaster";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, param);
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


        public int ActivateDeactivate(DealerDiscountMatrixDTO dealerDiscountMatrixdto)
        {
            string sp_name = "proc_CEMSMFPL_ActivateDeactivateDiscountMatrixMaster";
            int result = 0;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@DiscountID", dealerDiscountMatrixdto.DiscountID);
            parameter[1] = new SqlParameter("@IsActive", dealerDiscountMatrixdto.status);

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

      

        public int UpdateDetails(DealerDiscountMatrixDTO dealerDiscountMatrixdto)
        {
            int result = 0;

            DataSet ds = new DataSet();
            int RowsAffected = 0;
            string sp_name = "Proc_MFPL_InsertDealer_DiscountMatrixMaster";

            SqlParameter[] parameter = new SqlParameter[18];
            parameter[0] = new SqlParameter("@DiscountID", dealerDiscountMatrixdto.DiscountID);
            parameter[1] = new SqlParameter("@DiscountBy", dealerDiscountMatrixdto.DiscountBy);
            parameter[2] = new SqlParameter("@DiscountCategory", dealerDiscountMatrixdto.DiscountCategory);
            parameter[3] = new SqlParameter("@ItemID", dealerDiscountMatrixdto.ProductCode);
            parameter[4] = new SqlParameter("@ProductDescription", dealerDiscountMatrixdto.ProductDescription);
            parameter[5] = new SqlParameter("@DiscountType", dealerDiscountMatrixdto.DiscountType);
            parameter[6] = new SqlParameter("@DiscountValue", dealerDiscountMatrixdto.DiscountValue);
            parameter[7] = new SqlParameter("@AssignTo", dealerDiscountMatrixdto.AssignTo);
            parameter[8] = new SqlParameter("@CustomerName", dealerDiscountMatrixdto.CustomerName);
            parameter[9] = new SqlParameter("@Segment1", dealerDiscountMatrixdto.Segment1);
            parameter[10] = new SqlParameter("@Segment2", dealerDiscountMatrixdto.Segment2);
            parameter[11] = new SqlParameter("@CPCCustomerGroup", dealerDiscountMatrixdto.CPCGroup);
            parameter[12] = new SqlParameter("@ClaimGeneration", dealerDiscountMatrixdto.ClaimGeneration);
            parameter[13] = new SqlParameter("@Startdate", dealerDiscountMatrixdto.Startdate);
            parameter[14] = new SqlParameter("@EndDate", dealerDiscountMatrixdto.EndDate);
            parameter[15] = new SqlParameter("@DiscountName", dealerDiscountMatrixdto.DiscountName);
            parameter[16] = new SqlParameter("@DealerID", dealerDiscountMatrixdto.dealerID);
            parameter[17] = new SqlParameter("@Mode", "Update");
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

      

        public DataSet DiscountMatrixDetails(int id1)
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

        public DataSet GetDiscountMatrixDetailsByID(int id)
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

        public DataSet InsertDiscount(DealerDiscountMatrixDTO dealerDiscountMatrixdto)
        {
            DataSet ds1 = new DataSet();
            int result = 0;
            string sp_name = "Proc_MFPL_InsertDealer_DiscountMatrixMaster";
            SqlParameter[] parameter = new SqlParameter[17];

            parameter[0] = new SqlParameter("@DiscountBy", dealerDiscountMatrixdto.DiscountBy);
            parameter[1] = new SqlParameter("@DiscountCategory", dealerDiscountMatrixdto.DiscountCategory);
            parameter[2] = new SqlParameter("@ItemID", dealerDiscountMatrixdto.ProductCode);
            parameter[3] = new SqlParameter("@ProductDescription", dealerDiscountMatrixdto.ProductDescription);
            parameter[4] = new SqlParameter("@DiscountType", dealerDiscountMatrixdto.DiscountType);
            parameter[5] = new SqlParameter("@DiscountValue", dealerDiscountMatrixdto.DiscountValue);
            parameter[6] = new SqlParameter("@AssignTo", dealerDiscountMatrixdto.AssignTo);
            parameter[7] = new SqlParameter("@CustomerName", dealerDiscountMatrixdto.CustomerName);
            parameter[8] = new SqlParameter("@Segment1", dealerDiscountMatrixdto.Segment1);
            parameter[9] = new SqlParameter("@Segment2", dealerDiscountMatrixdto.Segment2);
            parameter[10] = new SqlParameter("@CPCCustomerGroup", dealerDiscountMatrixdto.CPCGroup);
            parameter[11] = new SqlParameter("@ClaimGeneration", dealerDiscountMatrixdto.ClaimGeneration);
            parameter[12] = new SqlParameter("@Startdate", dealerDiscountMatrixdto.Startdate);
            parameter[13] = new SqlParameter("@EndDate", dealerDiscountMatrixdto.EndDate);
            parameter[14] = new SqlParameter("@DiscountName", dealerDiscountMatrixdto.DiscountName);
            parameter[15] = new SqlParameter("@DealerID", dealerDiscountMatrixdto.dealerID);
            parameter[16] = new SqlParameter("@Mode", "Insert");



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

       

        public DataSet CheckData(DealerDiscountMatrixDTO dealerDiscountMatrixDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_CheckDealerDiscountMatrixData";
            SqlParameter[] param = new SqlParameter[9];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@ItemID", dealerDiscountMatrixDTO.ItemID);
            param[1] = new SqlParameter("@DealerID", dealerDiscountMatrixDTO.dealerID);
            param[2] = new SqlParameter("@ProperStartDate", dealerDiscountMatrixDTO.ProperStartDate);
            param[3] = new SqlParameter("@ProperEndDate", dealerDiscountMatrixDTO.ProperEndDate);
            param[4] = new SqlParameter("@Operation", "CheckRecord");
            param[5] = new SqlParameter("@CustomerID", dealerDiscountMatrixDTO.CustomerName);
            param[6] = new SqlParameter("@Segment1", dealerDiscountMatrixDTO.Segment1);
            param[7] = new SqlParameter("@Segment2", dealerDiscountMatrixDTO.Segment2);
            param[8] = new SqlParameter("@CPCCustomerGroup", dealerDiscountMatrixDTO.CPCGroup);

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

        public DataSet CheckExistingEndDate(DealerDiscountMatrixDTO dealerDiscountMatrixDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_CheckDealerExistingEndDateData";
            SqlParameter[] param = new SqlParameter[7];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@ItemID", dealerDiscountMatrixDTO.ItemID);
            param[1] = new SqlParameter("@DealerID", dealerDiscountMatrixDTO.dealerID);
            param[2] = new SqlParameter("@Operation", "CheckRecord");
            param[3] = new SqlParameter("@CustomerID", dealerDiscountMatrixDTO.CustomerName);
            param[4] = new SqlParameter("@Segment1", dealerDiscountMatrixDTO.Segment1);
            param[5] = new SqlParameter("@Segment2", dealerDiscountMatrixDTO.Segment2);
            param[6] = new SqlParameter("@CPCCustomerGroup", dealerDiscountMatrixDTO.CPCGroup);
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


        ///////////////////////// insert only customers //////////////// 

        public DataSet InsertDiscountToCustomersOnly(DealerDiscountMatrixDTO dealerDiscountMatrixdto)
        {
            DataSet ds1 = new DataSet();
           
            string sp_name = "proc_mfpl_InsertDiscountToCustomersOnly";
            SqlParameter[] parameter = new SqlParameter[13];

            parameter[0] = new SqlParameter("@DiscountBy", dealerDiscountMatrixdto.DiscountBy);
            parameter[1] = new SqlParameter("@DiscountCategory", dealerDiscountMatrixdto.DiscountCategory);
            parameter[2] = new SqlParameter("@DiscountName", dealerDiscountMatrixdto.DiscountName);
            parameter[3] = new SqlParameter("@DiscountType", dealerDiscountMatrixdto.DiscountType);
            parameter[4] = new SqlParameter("@DiscountValue", dealerDiscountMatrixdto.DiscountValue);
            parameter[5] = new SqlParameter("@AssignTo", dealerDiscountMatrixdto.AssignTo);
            parameter[6] = new SqlParameter("@CustomerName", dealerDiscountMatrixdto.CustomerName);
            parameter[7] = new SqlParameter("@ClaimGeneration", dealerDiscountMatrixdto.ClaimGeneration);
            parameter[8] = new SqlParameter("@DealerID", dealerDiscountMatrixdto.dealerID);
            parameter[9] = new SqlParameter("@CalculateDiscountFrom", dealerDiscountMatrixdto.CalculateDiscountFrom);
            parameter[10] = new SqlParameter("@operation", "Insert");
            parameter[11] = new SqlParameter("@Startdate", dealerDiscountMatrixdto.Startdate);
            parameter[12] = new SqlParameter("@EndDate", dealerDiscountMatrixdto.EndDate);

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

        public DataSet GetData_EditDiscount(DealerDiscountMatrixDTO dealerDiscountMatrixdto)
        {
            DataSet ds = new DataSet();

            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@dealerID", dealerDiscountMatrixdto.dealerID);
            param[1] = new SqlParameter("@DiscountID", dealerDiscountMatrixdto.DiscountID);
            param[2] = new SqlParameter("@operation", "edit");

            string CommandString = "proc_mfpl_InsertDiscountToCustomersOnly";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet CheckData1(DealerDiscountMatrixDTO dealerDiscountMatrixdto)
        {
            DataSet ds = new DataSet();

            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@ProperEndDate", dealerDiscountMatrixdto.EndDate);
            param[1] = new SqlParameter("@ProperStartDate", dealerDiscountMatrixdto.Startdate);
            param[2] = new SqlParameter("@CustomerID", dealerDiscountMatrixdto.CustomerName);
            param[3] = new SqlParameter("@DealerID", dealerDiscountMatrixdto.dealerID);
            param[4] = new SqlParameter("@operation", "Check");

            string CommandString = "proc_mfpl_InsertDiscountToCustomersOnly";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public int updateDiscount_customer(DealerDiscountMatrixDTO dealerDiscountMatrixDTO)
        {
            int result = 0;

            DataSet ds = new DataSet();
         
            string sp_name = "proc_mfpl_InsertDiscountToCustomersOnly";

            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@DiscountID", dealerDiscountMatrixDTO.DiscountID);
            parameter[1] = new SqlParameter("@EndDate", dealerDiscountMatrixDTO.EndDate);     
            parameter[2] = new SqlParameter("@operation", "Update");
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
