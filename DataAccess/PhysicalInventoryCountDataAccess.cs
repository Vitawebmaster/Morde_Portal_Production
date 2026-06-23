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
    public class PhysicalInventoryCountDataAccess : IPhysicalInventoryCountDataAccess
    {
        public DataSet GetPhysicalInventoryNo(PhysicalInventoryCountDTO physicalinventoryCountdto)
        {
            DataSet ds = new DataSet(); 
             SqlParameter[] spname = new SqlParameter[1];
            spname[0] = new SqlParameter("@dealerID", physicalinventoryCountdto.DealerID);
            //string CommandString = "Proc_MFPL_GetCreatedStatusPINO";

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetCreatedStatusPINO", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetSearchPIDetails(PhysicalInventoryCountDTO physicalinventoryCountdto)//string searchTearm
        {
            DataSet ds = new DataSet();
            string CommandString = "CEMS_Revamp_SearchPIDetails";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@PINO", physicalinventoryCountdto.searchTearm);
            param[1] = new SqlParameter("@DealerId", physicalinventoryCountdto.DealerID);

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
        public DataSet UPdatePIHDR(PhysicalInventoryCountDTO physicalinventoryCountdto)
        {
            SqlParameter[] parameter1 = new SqlParameter[3];
            parameter1[0] = new SqlParameter("@Piid", physicalinventoryCountdto.PINo);
            parameter1[1] = new SqlParameter("@Status", "2");
            parameter1[2] = new SqlParameter("@CountedBy", physicalinventoryCountdto.countedbty);


            DataSet ds1 = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_UPdatePIHDR", parameter1);
            return ds1;

        }
        public DataSet UPdatePIDetail(PhysicalInventoryCountDTO physicalinventoryCountdto)
        {
            SqlParameter[] parameter = new SqlParameter[7];
            parameter[0] = new SqlParameter("@Piid", physicalinventoryCountdto.PINo);
            parameter[1] = new SqlParameter("@CreatedBy", physicalinventoryCountdto.Createby);
            parameter[2] = new SqlParameter("@Status", "2");
            parameter[3] = new SqlParameter("@CountQty", physicalinventoryCountdto.Countqty);
            parameter[4] = new SqlParameter("@CountedBy", physicalinventoryCountdto.countedbty);
            parameter[5] = new SqlParameter("@ItemID", physicalinventoryCountdto.itemid);
            parameter[6] = new SqlParameter("@Stock", physicalinventoryCountdto.stock);

            DataSet ds = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_UPdatePIDetail", parameter);
            return ds;
        }
        public DataSet InsertStock(PhysicalInventoryCountDTO physicalinventoryCountdto)
        {
            DataSet dsTQty = new DataSet();
            string sp = "Proc_CEMSRevamp_InsertStock";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@warehouseId", physicalinventoryCountdto.whid);
            param[1] = new SqlParameter("@itemid", physicalinventoryCountdto.itemid);
            dsTQty = DBConnection.ExecuteDataSetSPDB(sp, param);
            return dsTQty;
        }

    }
}
