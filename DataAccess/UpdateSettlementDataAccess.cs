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
   public class UpdateSettlementDataAccess
    {

        public DataSet GetAllClaimsGrid()
        {

            DataSet ds = new DataSet();
            string CommandString = "Proc_MFPL_GridUpdateAllClaims";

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

        public DataSet InsertSAP(DTO.UpdateSettlementDTO updateSettlementDTO)
        {
            DataSet ds = new DataSet();
            int RowsAffected = 0;
            SqlParameter[] sparam = new SqlParameter[3];
            sparam[0] = new SqlParameter("@SAPClaimNo", updateSettlementDTO.SAPClaimNo);
            sparam[1] = new SqlParameter("@SettlementNo", updateSettlementDTO.SettlementNo);
            sparam[2] = new SqlParameter("@Status", updateSettlementDTO.status);
            string sp_name = "[Proc_MFPL_InsertSAPClaimNo]";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, sparam);

            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }

        public DataSet GetDropdown()
        {

            DataSet dsDetails = new DataSet();

            string strQuery = "Proc_CEMS_DropDownSettlementNo";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }
    }
}
