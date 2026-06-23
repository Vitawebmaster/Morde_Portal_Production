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
    public class GoodsIssueReversalDataAccess : IGoodsIssueReversalDataAccess
    {
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        public DataSet InsertDeliveryID(GoodsIssueReversalDTO goodsissuereversaldto)//string DeliveryID, string Part_ID, string Description, string UOM, string IssueQty, string ReverseQty, string SelectReverse
        {
            DataSet result = new DataSet();
            int RowsAffected = 0;

            string sp_name = "proc_CEMSRevamp_DML_GIReversal_Web";
            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@DeliveryID", goodsissuereversaldto.DeliveryID);
            parameter[1] = new SqlParameter("@Part_ID", goodsissuereversaldto.Part_ID);
            parameter[2] = new SqlParameter("@Description", goodsissuereversaldto.Description);
            parameter[3] = new SqlParameter("@UOM", goodsissuereversaldto.UOM);
            parameter[4] = new SqlParameter("@IssueQty", goodsissuereversaldto.IssueQty);
            parameter[5] = new SqlParameter("@ReverseQty", goodsissuereversaldto.ReverseQty);
            parameter[6] = new SqlParameter("@SelectReverse", goodsissuereversaldto.SelectReverse);
            parameter[7] = new SqlParameter("@Operation", "Insert_DeliveryIDInHistory");
            try
            {
                result = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            //if (result.Tables[].Rows.Count>0)
            //{
            //    return result;
            //}
            return result;
        }
        public DataSet GIReversal_Web(GoodsIssueReversalDTO goodsissuereversaldto)
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("proc_CEMSRevamp_DML_GIReversal_Web", Con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DeliveryID", goodsissuereversaldto.DeliveryID);
            cmd.Parameters.AddWithValue("@Operation", "Search_DeliveryId");
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            return ds;
        }
    }
}
