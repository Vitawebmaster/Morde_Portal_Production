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
    public class PhyInventoryListDataAccess
    {
        public DataSet FillDropDownWarehouse(PhyInventoryListDTO PhyInventoryListDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_PhysicalInventoryList_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Operation", "FillWarehouseDD");
            param[1] = new SqlParameter("@dealerid", PhyInventoryListDTO.DealerId);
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

        public DataSet FillDropDownStatus()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_PhysicalInventoryListStatus_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Operation", "FillPIStatusDD");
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
