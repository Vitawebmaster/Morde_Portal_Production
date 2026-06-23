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
    public class SalesOrderItemListDataAccess
    {
        public DataSet GetSalesOrderStatus()
        {
            DataSet ds = new DataSet();
            string Query = "Proc_MFPL_getSalesOrderStatus";
            ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, Query);
            return ds;
            //throw new NotImplementedException();
        }

        public DataSet getitemdescription(string cid)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "Proc_MFPL_GetProducts_SO";
                SqlParameter[] sp_para = new SqlParameter[1];

                sp_para[0] = new SqlParameter("@Product", cid);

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

        public int PreCloseSoItem(string status, string itemID)
        {
            int ds = 0;

            string sp_name = "proc_mfpl_PreCloseSalesOrder";
            SqlParameter[] parameter = new SqlParameter[3];


            parameter[0] = new SqlParameter("@SalesOrderItemStatus", status);
            parameter[1] = new SqlParameter("@SalesOrderItemID", itemID);
            parameter[2] = new SqlParameter("@operation", "PreClose");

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
    }


}
