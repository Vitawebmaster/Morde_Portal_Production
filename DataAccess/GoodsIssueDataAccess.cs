using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.Utility.DataAccessUtility;
using System.Data.SqlClient;
using CEMS.IDataAccess;
using System.Configuration;

namespace CEMS.DataAccess
{
   public class GoodsIssueDataAccess:IGoodsIssueDataAccess
    {
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        public bool InsertGoodsIssue(DTO.GoodsIssueDTO giDTO)//string IssueQty, string Partno1, string ItemID, string delvitmid, string delvNo
        {
         
            bool result = false;
            int RowsAffected = 0;

            string sp_name = "proc_CEMSRevamp_DML_GoodsIssue_Web";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@IssueQuantity", giDTO.IssueQty);
            parameter[1] = new SqlParameter("@Partno1", giDTO.Partno1);
            parameter[2] = new SqlParameter("@ItemID", giDTO.ItemID);
            parameter[3] = new SqlParameter("@Operation", "ItemSalesOrderIssue");
            parameter[4] = new SqlParameter("@DeliveryItemId", giDTO.delvitmid);
            parameter[5] = new SqlParameter("@DeliveryNo", giDTO.delvNo);

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception)
            {

                throw;
            }
            if (RowsAffected > 0)
            {
                result = true;
            }
            return result;
        }

        public DataSet FillGridCreateDelivery(DTO.GoodsIssueDTO giDTO)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlCommand cmdSalesOrderID = new SqlCommand("proc_CEMSRevamp_DML_GoodsIssue_Web", Con);
                cmdSalesOrderID.CommandType = CommandType.StoredProcedure;
                cmdSalesOrderID.Parameters.AddWithValue("@SalesOrderID1", giDTO.SalsOrdNo);
                cmdSalesOrderID.Parameters.AddWithValue("@DeliveryNo", giDTO.delvNo);
                cmdSalesOrderID.Parameters.AddWithValue("@Operation", "Show_SalesOrderNo");
               
                SqlDataAdapter da = new SqlDataAdapter(cmdSalesOrderID);
                da.Fill(ds);
              
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }
    }
}
