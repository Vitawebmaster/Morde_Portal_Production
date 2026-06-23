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
   public class ReasonMasterDataAccess:IReasonMasterDataAccess
    {
       public DataSet GetReasonMasterDetails()
       {
           DataSet ds = new DataSet();
           string CommandString = "Proc_MFPL_FillGridReasonMaster";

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

       public int ActivateDeactivate(ReasonMasterDTO reasonmaster)
       {
           string sp_name = "proc_CEMSMFPL_ActivateDeactivateReasonMaster";
           int result = 0;
           int RowsAffected = 0;
           SqlParameter[] parameter = new SqlParameter[2];
           parameter[0] = new SqlParameter("@ReasonID", reasonmaster.ReasonID);
           parameter[1] = new SqlParameter("@IsActive", reasonmaster.status);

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

       public bool InsertReason(ReasonMasterDTO reasonmaster)
       {
           bool result = false;
           int RowsAffected = 0;
           string sp_name = "Proc_MFPL_InsertReasonMaster";

           SqlParameter[] parameter = new SqlParameter[2];

           parameter[0] = new SqlParameter("@ReasonCode", reasonmaster.ReasonCode);
           parameter[1] = new SqlParameter("@ReasonName", reasonmaster.ReasonName);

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

        public bool UpdateReasonMaster(ReasonMasterDTO reasonmasterDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_UpdateReasonMaster";

            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@ReasonID", reasonmasterDTO.ReasonID);
            parameter[1] = new SqlParameter("@ReasonCode", reasonmasterDTO.ReasonCode);
            parameter[2] = new SqlParameter("@ReasonName", reasonmasterDTO.ReasonName);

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
