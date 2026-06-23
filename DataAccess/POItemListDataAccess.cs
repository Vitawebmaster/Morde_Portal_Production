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
    public class POItemListDataAccess
    {
        public DataSet GetPoStatus()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMS_PoItemList";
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

        public DataSet GetPoItemList(string FromDate, string ToDate, string status, string ItemID, string DealerID)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_MFPL_GetPoItemList";
            SqlParameter[] parm = new SqlParameter[6];
            parm[0] = new SqlParameter("@FromDate", FromDate);
            parm[1] = new SqlParameter("@ToDate", ToDate);
            parm[2] = new SqlParameter("@status", status);
            parm[3] = new SqlParameter("@ItemID", ItemID);
            parm[4] = new SqlParameter("@DealerID", DealerID);
            parm[5] = new SqlParameter("@Operation", "GetPoItemList");

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(CommandString, parm);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }
    }
}
