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
    public class CustomerReturnDataAccess : ICustomerReturnDataAccess
    {
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["CEMSConnectionString"].ToString());
        public DataSet GetCustomerbillDetails(CustomerReturnDTO customerReturnDTO)
        {
            DataSet ds = new DataSet();
            //string spname = "Proc_MFPL_CustomerReturnDetails";
            SqlParameter[] spname = new SqlParameter[2];
            spname[0] = new SqlParameter("@BillID", customerReturnDTO.searchTearm);
            spname[1] = new SqlParameter("@DealerID", customerReturnDTO.DealerID);
            try
            {
                //ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
                ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPLBillDetailsGrid", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }


        public DataSet GetReasonName()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "select ReasonID,ReasonName from ReasonMaster where ReasonID not in(3,4) ";

            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds1;
        }
        public DataSet GetWareHouseName(string DealerID)
        {
            DataSet ds1 = new DataSet();
            string strQuery = " select WarehouseMaster.WHID,WarehouseMaster.WHName from WarehouseMaster " +
                              " where  WarehouseMaster.IsActive=1 and DealerID= '" + DealerID + "'" +
                              " group by WarehouseMaster.WHID,WarehouseMaster.WHName ";

            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds1;
        }

        public DataSet InsertCustomerReturnHDR(CustomerReturnDTO customerReturnDTO)
        {
            SqlParameter[] param = new SqlParameter[9];
            param[0] = new SqlParameter("@BillID", customerReturnDTO.BillID);
            param[1] = new SqlParameter("@CustReturnDate", customerReturnDTO.CustomerReturnDate);
            param[2] = new SqlParameter("@SOID", customerReturnDTO.SOID);
            param[3] = new SqlParameter("@WHID", customerReturnDTO.WHID);
            param[4] = new SqlParameter("@BillReturnDate", customerReturnDTO.BillDate);
            param[5] = new SqlParameter("@CustomerID", customerReturnDTO.CustomerID);
            param[6] = new SqlParameter("@DealerID", customerReturnDTO.DealerID);
            param[7] = new SqlParameter("@ObjectTypeNo", "202");
            param[8] = new SqlParameter("@Mode", "CustomerReturnHDR");
            DataSet ds2 = new DataSet();
            ds2 = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_InsertCustomerReturn", param);
            return ds2;

        }

        public DataSet GetDealerName(string uID)
        {
            DataSet ds = new DataSet();
            {
                try
                {
                    SqlCommand cmdSalesOrderID = new SqlCommand("Proc_GetDealerName", Con);
                    cmdSalesOrderID.CommandType = CommandType.StoredProcedure;
                    cmdSalesOrderID.Parameters.AddWithValue("@UID", uID);
                    SqlDataAdapter da = new SqlDataAdapter(cmdSalesOrderID);
                    da.Fill(ds);
                }
                catch
                {
                }
                return ds;
            }
        }

        public DataSet InsertCustomerReturnDTL(CustomerReturnDTO customerReturnDTO)
        {
            SqlParameter[] parameter1 = new SqlParameter[10];
            parameter1[0] = new SqlParameter("@CustomerReturnID", customerReturnDTO.CustomerReturnID);
            parameter1[1] = new SqlParameter("@BillID", customerReturnDTO.BillID);
            parameter1[2] = new SqlParameter("@ItemID", customerReturnDTO.ItemID);
            parameter1[3] = new SqlParameter("@SOQty", customerReturnDTO.SOQty);
            parameter1[4] = new SqlParameter("@DeliveredQty", customerReturnDTO.DiliveredQty);
            parameter1[5] = new SqlParameter("@ReturnQty", customerReturnDTO.ReturnQty);
            if (customerReturnDTO.DamagedQty != null)
            {
                parameter1[6] = new SqlParameter("@DamagedQty", customerReturnDTO.DamagedQty);
            }
            else
            {
                parameter1[6] = new SqlParameter("@DamagedQty", "0");
            }
            if (customerReturnDTO.ReasonID != null)
            {
                parameter1[7] = new SqlParameter("@ReasonID", customerReturnDTO.ReasonID);
            }
            else
            {
                parameter1[7] = new SqlParameter("@ReasonID", "0");
            }
            parameter1[8] = new SqlParameter("@UOMID", customerReturnDTO.UOM);
            parameter1[9] = new SqlParameter("@Mode", "CustomerReturnDTL");
            DataSet ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_InsertCustomerReturn", parameter1);
            return ds;
        }
        public bool UpdateStockItem(CustomerReturnDTO customerReturnDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_UpdateStockMaster";

            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@ReturnQty", customerReturnDTO.ReturnQty);
            parameter[1] = new SqlParameter("@UOM", customerReturnDTO.UOM);
            parameter[2] = new SqlParameter("@PartNumber", customerReturnDTO.PartNumber);
            parameter[3] = new SqlParameter("@Description", customerReturnDTO.Description);
            parameter[4] = new SqlParameter("@WarehouseNo", customerReturnDTO.WHID);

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
        public DataSet GETMAP(CustomerReturnDTO customerReturnDTO)
        {
            DataSet ds = new DataSet();

            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@PartNumber", customerReturnDTO.ItemID);
            parameter[1] = new SqlParameter("@WarehouseNo", customerReturnDTO.WHID);

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMSMFPL_MAPSDR", parameter);


            }



            catch (Exception)
            {

                throw;
            }
            return ds;


        }

        public DataSet getBalanceQtyDetails(CustomerReturnDTO customerReturnDTO)
        {
            DataSet dsBalQty = new DataSet();
            string SP_Text = "proc_CEMSRevamp_UpdateStockMaster";
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@InvoiceNo", customerReturnDTO.BillID);
            param[1] = new SqlParameter("@ItemID", customerReturnDTO.ItemID);
            param[2] = new SqlParameter("@PartDesc", customerReturnDTO.ItemDesc);

            dsBalQty = DBConnection.ExecuteDataSetSPDB(SP_Text, param);
            return dsBalQty;
        }

        public DataSet ViewCustomerReturnData(int ReturnID)
        {
            DataSet ds = new DataSet();
            string SP_Text = "Proc_ViewCustomerReturn";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CustomerReturnID", ReturnID);
            ds = DBConnection.ExecuteDataSetSPDB(SP_Text, param);
            return ds;
        }

    }
}
