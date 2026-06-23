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
using System.Configuration;

namespace CEMS.DataAccess
{
    public class PhysicalInventoryDataAccess : IPhysicalInventoryDataAccess
    {
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());

        public DataSet GetWareHouseName(PhysicalInventoryDTO physicalinventory)
        {
            DataSet ds = new DataSet();

            //string CommandString = "select WHID,WHName from WarehouseMaster where IsActive=1";
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@DealerID", physicalinventory.DealerID);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("Proce_MFPL_WareHouseBasedDealer", sp);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetPhyStatus()
        {
            DataSet ds = new DataSet();

            string CommandString = "select PhyStatusID,PhyStatus from PhysicalInventoryStatusMaster where PhyStatusID=1";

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


        public DataSet GetSearchWareHouseName(PhysicalInventoryDTO physicalinventorydto)
        {
            DataSet ds = new DataSet();
            string CommandString = "CEMS_Revamp_SearchWHName";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@WHName", physicalinventorydto.searchTearm);
            param[1] = new SqlParameter("@dealerid", physicalinventorydto.DealerID);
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


        public int ActivateDeactivate(PhysicalInventoryDTO physicalinventorydto)//string ProductID, bool status
        {
            string sp_name = "Proc_MFPL_Activate_DeactivateItem_PI";
            int result = 0;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@ItemID", physicalinventorydto.ProductID);
            parameter[1] = new SqlParameter("@IsStockActivate", physicalinventorydto.status);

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


        public DataSet GetDeactivateRecord(PhysicalInventoryDTO physicalinventorydto)
        {
            DataSet ds = new DataSet();
            string CommandString = "Proc_MFPL_GetDeactivateRecord";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@WHID", physicalinventorydto.WarehouseID);
            param[1] = new SqlParameter("@ItemID", physicalinventorydto.ItemId);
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


    }
}
