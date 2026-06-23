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
    public class DealerE1PriceDataAccess
    {
        public DataSet GetCustomerID(DealerE1PriceDTO dealerE1PriceDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_GetCustomerIDForDealerE1Price_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@CustomerName", dealerE1PriceDTO.CustomerName);
            param[1] = new SqlParameter("@Operation", "GetCustomerID");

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

        public DataSet GetItemID(DealerE1PriceDTO dealerE1PriceDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_GetItemIDForDealerE1Price_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Description", dealerE1PriceDTO.Description);
            param[1] = new SqlParameter("@Operation", "GetItemId");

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

        public DataSet DealerE1PriceDetails(String DealerID)
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@DealerId", DealerID);
            string CommandString = "proc_CEMSRevamp_DML_DealerE1PriceDetails";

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

        public DataSet GetDealerE1Price(DealerE1PriceDTO dealerE1PriceDTO)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_MFPL_DelaerE1PriceDetails";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@DealerId", dealerE1PriceDTO.DealerId);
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


        public DataSet GetDealerE1PriceEdit(DealerE1PriceDTO dealerE1PriceDTO)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_MFPL_DelaerE1PriceDetailsEDItprice";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CustomerID", dealerE1PriceDTO.CustomerID);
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



        public DataSet GetEditDealerE1Price(DealerE1PriceDTO dealerE1PriceDTO)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_MFPL_DelaerE1PriceDetailsEdit";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@CustomerID", dealerE1PriceDTO.CustomerID);
            param[1] = new SqlParameter("@ItemID", dealerE1PriceDTO.ItemID);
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

        public DataSet E1PriceDetail(DealerE1PriceDTO dealerE1PriceDTO)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_MFPL_DelaerE1Price";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@DealerId", dealerE1PriceDTO.DealerId);
            try
            {
                //ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
                ds = DBConnection.ExecuteDataSetSPDB(CommandString, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        public DataSet RemoveEntry(DealerE1PriceDTO dealerE1PriceDTO)
        {
            DataSet result = new DataSet();

            string sp_name = "proc_mfpl_removeE1PricePrice";
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@itemid", dealerE1PriceDTO.ItemID);
            parameter[1] = new SqlParameter("@DealerId", dealerE1PriceDTO.DealerId);
            parameter[2] = new SqlParameter("@customerid", dealerE1PriceDTO.CustomerID);



            try
            {
                result = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }


            return result;
        }
        public DataSet InsertDealerE1Price(DealerE1PriceDTO dealerE1PriceDTO)
        {
            DataSet result = new DataSet();
            // int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_InsertDealerE1PriceData_Web";
            SqlParameter[] parameter = new SqlParameter[7];

            parameter[0] = new SqlParameter("@CustomerID", dealerE1PriceDTO.CustomerID);
            parameter[1] = new SqlParameter("@ItemID", dealerE1PriceDTO.ItemID);
            parameter[2] = new SqlParameter("@E1Price", dealerE1PriceDTO.E1Price);
            parameter[3] = new SqlParameter("@Startdate", dealerE1PriceDTO.StartDate);
            parameter[4] = new SqlParameter("@EndDate", dealerE1PriceDTO.EndDate);
            parameter[5] = new SqlParameter("@CreatedBy", dealerE1PriceDTO.CreatedBy);
            parameter[6] = new SqlParameter("@Mode", "Insert");

            try
            {
                result = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            // if (RowsAffected > 0)
            // {
            //     result = true;
            // }
            return result;
        }

        public bool UpdateDealerE1Price(DealerE1PriceDTO dealerE1PriceDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_DealerE1PriceData_Web";

            SqlParameter[] parameter = new SqlParameter[7];

            parameter[0] = new SqlParameter("@ID", dealerE1PriceDTO.Id);
            parameter[1] = new SqlParameter("@CustomerID", dealerE1PriceDTO.CustomerID);
            parameter[2] = new SqlParameter("@ItemID", dealerE1PriceDTO.ItemID);
            parameter[3] = new SqlParameter("@E1Price", dealerE1PriceDTO.E1Price);
            parameter[4] = new SqlParameter("@Startdate", dealerE1PriceDTO.StartDate);
            parameter[5] = new SqlParameter("@EndDate", dealerE1PriceDTO.EndDate);
            parameter[6] = new SqlParameter("@Mode", "Update");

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

        public bool ActivateDeactivate(DealerE1PriceDTO dealerE1PriceDTO)
        {
            string sp_name = "proc_CEMSRevamp_DML_DealerE1PriceData_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@ID", dealerE1PriceDTO.Id);
            parameter[1] = new SqlParameter("@IsActive", dealerE1PriceDTO.Status);
            parameter[2] = new SqlParameter("@Mode", "Act_Deact");

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }
    }
}

