using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;
using CEMS.DTO;


namespace CEMS.DataAccess
{
    public class PurchaseOrderListDataAccess : IPurchaseOrderListDataAccess
    {
        public DataSet GetPOlistDetails(PurchaseOrderListDTO purchaseOrderListDTO)
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[6];
            param[0] = new SqlParameter("@DealerId", purchaseOrderListDTO.DealerId);
            param[1] = new SqlParameter("@Searchval", purchaseOrderListDTO.searchval);
            param[2] = new SqlParameter("@Searchtearm", purchaseOrderListDTO.searchtearm);
            param[3] = new SqlParameter("@Searchtearm1", purchaseOrderListDTO.searchtearm1);

            param[4] = new SqlParameter("@Fromdate", purchaseOrderListDTO.Fromdate);
            param[5] = new SqlParameter("@Todate", purchaseOrderListDTO.Todate);

            string CommandString = "proc_CEM_FillGridPOList";

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(CommandString, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        public DataSet GetPoStatus()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMS_getPOStatus";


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

    }
}
