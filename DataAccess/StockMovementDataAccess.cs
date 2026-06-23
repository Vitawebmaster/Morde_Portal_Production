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
    public class StockMovementDataAccess : IStockMovementDataAccess
    {
        public DataSet getWareHouse(StockMovementDTO stockMovementDTO)
        {
            DataSet DatasetName = new DataSet();
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@DealerID", stockMovementDTO.DealerID);
            string sp_name = "Proc_CEMSRevamp_getWareHouseForTempGrid";
            try
            {
                DatasetName = DBConnection.ExecuteDataSetSPDB(sp_name, sp);


            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }
     

        public DataSet GetStockMovementListGrid(StockMovementDTO stockMovementDTO)
        {
            DataSet DatasetName = new DataSet();
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@DealerID", stockMovementDTO.DealerID);
            string sp_name = "Proc_MFPL_FillStockMovementListGrid";
            try
            {
                DatasetName = DBConnection.ExecuteDataSetSPDB(sp_name, sp);


            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }

        public DataSet InsertStockMovement(StockMovementDTO stockMovementDTO)
        {
            DataSet DatasetName = new DataSet();
            string sp_name = "Proc_MFPL_WareHouseToWarehouseTran";
            SqlParameter[] param = new SqlParameter[6];
            param[0] = new SqlParameter("@FromWHID", stockMovementDTO.FromWHID);
            param[1] = new SqlParameter("@ToWHID", stockMovementDTO.ToWHID);
            param[2] = new SqlParameter("@ItemID", stockMovementDTO.ItemID);
            param[3] = new SqlParameter("@Qty", stockMovementDTO.Qty);
            param[4] = new SqlParameter("@dealerID", stockMovementDTO.DealerID);
            param[5] = new SqlParameter("@ObjectTypeNo", "106"); 
            try
            {
                DatasetName = DBConnection.ExecuteDataSetSPDB(sp_name,param);
            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }

    }
}
