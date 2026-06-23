using CEMS.DTO;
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
    public class MFPLAccountStatementDataAccess
    {
        public DataSet FillAccountStatement(MFPLAccountStatementDTO asDTO)
        {

            DataSet ds = new DataSet();

            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@DealerID", asDTO.DealerID);

            string CommandString = "proc_CEMS_MFPLAccountStatementGrid";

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

        public DataSet GetDealerName()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select '0' as DealerID ,'Select' as DealerName from DealerMaster union select DealerID,DealerName from DealerMaster where  IsActive=1";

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
    }
}
