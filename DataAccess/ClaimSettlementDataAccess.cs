using CEMS.IDataAccess;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DataAccess
{
    public class ClaimSettlementDataAccess : IClaimSettlementDataAccess
    {

        public DataSet GetClaimSettlementGrid()
        {

            DataSet ds = new DataSet();
            string CommandString = "Proc_MFPL_GridClaimSettlement";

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
    }
}
