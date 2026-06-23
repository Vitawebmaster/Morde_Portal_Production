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
    public class PurchaseOrderItemListDataAccess
    {
        public DataSet GetPOlistDetails(PurchaseOrderItemListDTO purchaseOrderItemListDTO)
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[6];
            param[0] = new SqlParameter("@DealerId", purchaseOrderItemListDTO.DealerId);
            param[1] = new SqlParameter("@Searchval", purchaseOrderItemListDTO.searchval);
            param[2] = new SqlParameter("@Searchtearm", purchaseOrderItemListDTO.searchtearm);
            param[3] = new SqlParameter("@Searchtearm1", purchaseOrderItemListDTO.searchtearm1);

            param[4] = new SqlParameter("@Fromdate", purchaseOrderItemListDTO.Fromdate);
            param[5] = new SqlParameter("@Todate", purchaseOrderItemListDTO.Todate);

            string CommandString = "proc_CEM_FillGridPOItemList";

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

        public DataSet getitemdescription(string cid)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "Proc_MFPL_GetProducts_samplerequest";
                SqlParameter[] sp_para = new SqlParameter[1];

                sp_para[0] = new SqlParameter("@itemno", cid);

                try
                {
                    ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, sp_para);
                }
                catch (Exception)
                {
                    throw;
                }
                return ds;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public DataSet GetPoStatus()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMS_getPOStatus_PoList";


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

        public int PreClosePoItem(PurchaseOrderItemListDTO purchaseOrderItemListDTO)
        {
            int ds = 0;

            string sp_name = "proc_mfpl_PreClosePurcaseOrder";
            SqlParameter[] parameter = new SqlParameter[4];


            parameter[0] = new SqlParameter("@ItemStatusID", purchaseOrderItemListDTO.Status);
            parameter[1] = new SqlParameter("@POItemID", purchaseOrderItemListDTO.POItemID);
            parameter[2] = new SqlParameter("@operation", "PreClose");
            parameter[3] = new SqlParameter("@ReasonOfRejection", purchaseOrderItemListDTO.ReasonOfRejection);

            try
            {
                ds = DBConnection.ExecuteNonQuery(sp_name, parameter);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }

        public DataSet fillReasonforRejection()
        {
            DataSet DatasetName = new DataSet();
            string sp_name = "MFPL_Get_ReasonForPORejection";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);


            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }
    }
}
