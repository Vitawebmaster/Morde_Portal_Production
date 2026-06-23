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
    public class NumberRangeDataAccess : INumberRangeDataAccess
    {
        public DataSet GetNumberRangeDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "Proc_MFPL_FillGridNumberRange";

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

        public bool InsertNumberRange(NumberRangeDTO numberrangedto)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_MFPL_InsertNumberRange";

            SqlParameter[] parameter = new SqlParameter[11];

            parameter[0] = new SqlParameter("@DistributorName", numberrangedto.DistributorName);
            parameter[1] = new SqlParameter("@DistributorSAPNo", numberrangedto.DistributorNo);
            parameter[2] = new SqlParameter("@ObjectID", numberrangedto.ObjectID);
            parameter[3] = new SqlParameter("@StartNo", numberrangedto.StartNo);
            parameter[4] = new SqlParameter("@EndNumber", numberrangedto.EndNumber);
            parameter[5] = new SqlParameter("@Prefix", numberrangedto.Prefix);
            parameter[6] = new SqlParameter("@Suffix", numberrangedto.Suffix);
            parameter[7] = new SqlParameter("@CurrentNumber", numberrangedto.CurrentNumber);
           // parameter[8] = new SqlParameter("@DisplayNo", numberrangedto.DisplayNumber);
            parameter[8] = new SqlParameter("@ObjectNo", numberrangedto.ObjectNo);
            parameter[9] = new SqlParameter("@Key", numberrangedto.Key);
            parameter[10] = new SqlParameter("@DistributorID", numberrangedto.DistributorID);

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

        public DataSet FillDropDownObjectType()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_GetObjectTypeDetails";
            SqlParameter[] param = new SqlParameter[0];
            //param[0] = new SqlParameter("@Operation", "FillWarehouseDD");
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
