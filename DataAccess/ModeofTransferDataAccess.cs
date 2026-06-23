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
   public class ModeofTransferDataAccess: IModeofTransferDataAccess
    {
       public bool Insert(ModeofTransferDTO modeofTransferDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_DML_Mode";
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@ModeofTransport",modeofTransferDTO.ModeofTransport);
            parameter[1] = new SqlParameter("@TransportType", modeofTransferDTO.TransportType);
            parameter[2] = new SqlParameter("@TransportTypeID", modeofTransferDTO.TransportTypeID);
            parameter[3] = new SqlParameter("@Operation","Insert");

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
        public bool Update(ModeofTransferDTO modeofTransferDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_DML_Mode";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@ModeofTransportID", modeofTransferDTO.ModeofTransportID);
            parameter[1] = new SqlParameter("@ModeofTransport", modeofTransferDTO.ModeofTransport);
            parameter[2] = new SqlParameter("@TransportType", modeofTransferDTO.TransportType);
            parameter[3] = new SqlParameter("@TransportTypeID", modeofTransferDTO.TransportTypeID);
            parameter[4] = new SqlParameter("@Operation","Update");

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
       
        public bool ActivateDeactivate(ModeofTransferDTO modeofTransferDTO)
        {
            string sp_name = "Proc_DML_Mode";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@ModeofTransportID", modeofTransferDTO.ModeofTransportID);
            parameter[1] = new SqlParameter("@IsActive", modeofTransferDTO.status);
            parameter[2] = new SqlParameter("@Operation", "Act_Deact");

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
        public DataSet ModeofTrans()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_Mode";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "ShowMode");
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        

        public DataSet Transportype()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_DML_Mode";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDataInDDLTransportType");
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
    }
}
