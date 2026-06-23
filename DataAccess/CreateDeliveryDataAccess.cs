using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

using CEMS.IDataAccess;
using CEMS.DTO;
using System.Data;
using System.Configuration;
using CEMS.Utility.DataAccessUtility;

namespace CEMS.DataAccess
{
    public class CreateDeliveryDataAccess : ICreateDeliveryDataAccess
    {
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        public DataSet FillGrid()
        {
            DataSet ds = new DataSet();
            try
            {
                SqlCommand cmdShowCreateDelivery = new SqlCommand("proc_CEMSRevamp_DML_DeliveryType_Web", Con);
                cmdShowCreateDelivery.CommandType = CommandType.StoredProcedure;
                cmdShowCreateDelivery.Parameters.AddWithValue("@Operation", "Show_CreateDelivery");
                ds = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter(cmdShowCreateDelivery);
                da.Fill(ds);
                
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                Con.Close();
            }

            return ds;
        }

        public DataSet FillGridCreateDelivery(CreateDeliveryDTO createDeliveryDTO)//SalesOrderID
        {
            DataSet ds = new DataSet();
            try
            {
                SqlCommand cmdSalesOrderID = new SqlCommand("proc_CEMSRevamp_DML_DeliveryType_Web", Con);
                cmdSalesOrderID.CommandType = CommandType.StoredProcedure;
                cmdSalesOrderID.Parameters.AddWithValue("@SalesOrderID1", createDeliveryDTO.SalesOrderNo);
                cmdSalesOrderID.Parameters.AddWithValue("@Operation", "Show_SalesOrderID");
                // DataSet ds = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter(cmdSalesOrderID);
                da.Fill(ds);
            }
            catch
            {
            }
            return ds;
        }


        public DataSet GetDeliveryItemDetails(CreateDeliveryDTO createDeliveryDTO)
        {
            DataSet dsBalQty = new DataSet();
            string SP_Text = "proc_CEMSRevamp_DML_DeliveryType_Web";
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@totItemID", createDeliveryDTO.ItemID);//ItemID.Text
            param[1] = new SqlParameter("@totSalesOrderItemID", createDeliveryDTO.SalesOrderItemID);//SalesOrderItemID.Text
            param[2] = new SqlParameter("@Operation", "Total");

            dsBalQty = DBConnection.ExecuteDataSetSPDB(SP_Text, param);

            return dsBalQty;
        }

        public DataSet InsertDeliveryHeader(CreateDeliveryDTO createDeliveryDTO)
        {
            DataSet ds = new DataSet();
            try
            {

                SqlParameter[] parameter = new SqlParameter[4];

                parameter[0] = new SqlParameter("@SalesOrderNo", createDeliveryDTO.SalesOrderNo);//txtSalesOderNo.Text
                parameter[1] = new SqlParameter("@DeliveryTypeID", "");
                parameter[2] = new SqlParameter("@DeliveryStatusID", "");
                parameter[3] = new SqlParameter("@Operation", "genDeliv");

                //parameter[8] = new SqlParameter("");
                 ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_DeliveryType_Web", parameter);
            }
            catch
            {

            }
            return ds;
            
            }

        public DataSet InsertDeliveryItems(CreateDeliveryDTO createDeliveryDTO)
        {
            DataSet result = new DataSet();
            // int RowsAffected = 0;

            string sp_name = "proc_CEMSRevamp_DML_DeliveryType_Web";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@DeliveryQuantity", createDeliveryDTO.DeliveryQuantity);
            parameter[1] = new SqlParameter("@itemcode", createDeliveryDTO.ItemCode);
            parameter[2] = new SqlParameter("@Status", "2");
            parameter[3] = new SqlParameter("@SalesOrderItemID2", createDeliveryDTO.SalesOrderItemID);
            parameter[4] = new SqlParameter("@Operation", "Insert_DeliveryQuantity");
            parameter[5] = new SqlParameter("@DeliveryNo", createDeliveryDTO.delId);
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
    }
}
