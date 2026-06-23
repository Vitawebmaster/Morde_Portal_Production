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
    public class FreightDataAccess : IFreightDataAccess
    {
        public DataSet GetFreightDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "Proc_MFPL_FillGridFreight";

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
        public DataSet ViewFreight(FreightDTO freightdto)
        {
            DataSet dsDetails = new DataSet();
            string CommandString = "CEMS_MFPL_ViewFrightMaster";
            SqlParameter[] parameter = new SqlParameter[1];

            parameter[0] = new SqlParameter("@ID", freightdto.ID);

            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, parameter);
            }

            catch (Exception)
            {
                throw;
            }

            return dsDetails;
        }

        public DataSet GetPriceGroup()
        {
            DataSet ds1 = new DataSet();
            // string strQuery = "select PriceGroupID,PriceGroup from PriceGroupMaster";
            string strQuery = "select '00' as PriceGroup, 'Select' as Description from PriceGroupMaster union select PriceGroup,Description from PriceGroupMaster";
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

        public int ActivateDeactivate(FreightDTO freightdto)
        {
            string sp_name = "proc_CEMSMFPL_ActivateDeactivateFreightmaster";
            int result = 0;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@ID", freightdto.ID);
            parameter[1] = new SqlParameter("@IsActive", freightdto.status);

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
        public DataSet GetUnitOfMeasure()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_getDetails";


            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }
        public DataSet GetStates()
        {
            DataSet ds = new DataSet();

            string CommandString = "select Region_Code,State from StateMaster where IsActive=1";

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


        public DataSet FillCity(FreightDTO freightdto)
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select CityCode ,Name from CityMaster where RegionCode='" + freightdto.p + "' and IsActive=1 ";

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

        public bool InsertFreight(FreightDTO freightdto)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_MFPL_InsertFreightmaster";

            SqlParameter[] parameter = new SqlParameter[10];

            parameter[0] = new SqlParameter("@Region_StateID", freightdto.State);
            parameter[1] = new SqlParameter("@ItemID", freightdto.ItemID);
            parameter[2] = new SqlParameter("@DealerID", freightdto.DealerID);
            parameter[3] = new SqlParameter("@B_UOMID", freightdto.BaseUOM);
            parameter[4] = new SqlParameter("@City", freightdto.City);
            parameter[5] = new SqlParameter("@PriceGroup", freightdto.PriceGroup);
            parameter[6] = new SqlParameter("@Currency", freightdto.Currency);
            parameter[7] = new SqlParameter("@Freight", freightdto.Freight);
            parameter[8] = new SqlParameter("@start_date", freightdto.StartDate);
            parameter[9] = new SqlParameter("@end_date", freightdto.EndDate);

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

        public DataSet GetDealerName()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select DealerID,DealerName from DealerMaster where  IsActive=1";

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


        public DataSet CheckData(FreightDTO freightdto)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_CheckFreightMasterData";
            SqlParameter[] param = new SqlParameter[4];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            //param[0] = new SqlParameter("@MaterialCodeID", freightdto.MaterialCode);
            param[0] = new SqlParameter("@StartDate", freightdto.StartDate);
            param[1] = new SqlParameter("@EndDate", freightdto.EndDate);
            param[2] = new SqlParameter("@StateID", freightdto.State);
            param[3] = new SqlParameter("@Operation", "CheckRecord");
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

