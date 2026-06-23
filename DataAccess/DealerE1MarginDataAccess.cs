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
   public class DealerE1MarginDataAccess:IDealerE1MarginDataAccess
    {
        public DataSet FillDropCustomerName(DealerE1MarginDTO dealerE1MarginDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_DealerE1MarginCustomerName_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@DealerID", dealerE1MarginDTO.DealerID);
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

        public bool InsertDealerE1Margin(DealerE1MarginDTO dealerE1MarginDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_DealerE1MarginMasterData_Web";
            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@DealerID", dealerE1MarginDTO.DealerID);
            parameter[1] = new SqlParameter("@DealerName", dealerE1MarginDTO.DealerName);
            parameter[2] = new SqlParameter("@CustomerID", dealerE1MarginDTO.CustomerId);
            parameter[3] = new SqlParameter("@CustomerName", dealerE1MarginDTO.CustomerName);
            parameter[4] = new SqlParameter("@E1Margin", dealerE1MarginDTO.E1Margin);
            parameter[5] = new SqlParameter("@Startdate", dealerE1MarginDTO.StartDate);
            parameter[6] = new SqlParameter("@EndDate", dealerE1MarginDTO.EndDate);
            parameter[7] = new SqlParameter("@Mode", "Insert");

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

        public bool UpdateDealerE1Margin(DealerE1MarginDTO dealerE1MarginDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_DealerE1MarginMasterData_Web";

            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@Id", dealerE1MarginDTO.Id);
            //parameter[1] = new SqlParameter("@DealerID", dealerE1MarginDTO.DealerID);
            //parameter[2] = new SqlParameter("@DealerName", dealerE1MarginDTO.DealerName);
            //parameter[3] = new SqlParameter("@CustomerID", dealerE1MarginDTO.CustomerId);
            //parameter[4] = new SqlParameter("@CustomerName", dealerE1MarginDTO.CustomerName);
            //parameter[5] = new SqlParameter("@E1Margin", dealerE1MarginDTO.E1Margin);
            //parameter[6] = new SqlParameter("@Startdate", dealerE1MarginDTO.StartDate);
            parameter[1] = new SqlParameter("@EndDate", dealerE1MarginDTO.EndDate);
            parameter[2] = new SqlParameter("@Mode", "Update");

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

        public DataSet DealerE1MarginDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_DML_DisplayDealerE1MarginDetails";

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

        public bool ActivateDeactivate(DealerE1MarginDTO dealerE1MarginDTO)
        {
            string sp_name = "proc_CEMSRevamp_DML_DealerE1MarginMasterData_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@Id", dealerE1MarginDTO.Id);
            parameter[1] = new SqlParameter("@IsActive", dealerE1MarginDTO.status);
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
