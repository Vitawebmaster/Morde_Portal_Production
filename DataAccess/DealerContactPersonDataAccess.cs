using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;


namespace CEMS.DataAccess
{
    public class DealerContactPersonDataAccess
    {
        public bool InsertContactPerson(DealerContactPersonDTO dealerContactPersonDTO)
        {
            
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_DealerContactPersonData_Web";
            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@ContactPerson", dealerContactPersonDTO.ContactPerson);
            parameter[1] = new SqlParameter("@PhoneNo", dealerContactPersonDTO.PhoneNo);
            parameter[2] = new SqlParameter("@MobileNo", dealerContactPersonDTO.MobileNo);
            parameter[3] = new SqlParameter("@LandLineNo", dealerContactPersonDTO.LandLineNo);
            parameter[4] = new SqlParameter("@Designation", dealerContactPersonDTO.Designation);
            parameter[5] = new SqlParameter("@DealerID", dealerContactPersonDTO.DealerID);
            parameter[6] = new SqlParameter("@ContactPersonID", dealerContactPersonDTO.ContactPersonID);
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
        public bool UpdateContactPerson(DealerContactPersonDTO dealerContactPersonDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_DealerContactPersonData_Web ";
            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@ContactPersonID", dealerContactPersonDTO.ContactPersonID);
            parameter[1] = new SqlParameter("@PhoneNo", dealerContactPersonDTO.PhoneNo);
            parameter[2] = new SqlParameter("@MobileNo", dealerContactPersonDTO.MobileNo);
            parameter[3] = new SqlParameter("@LandLineNo", dealerContactPersonDTO.LandLineNo);
            parameter[4] = new SqlParameter("@Designation", dealerContactPersonDTO.Designation);
            parameter[5] = new SqlParameter("@DealerId", dealerContactPersonDTO.DealerID);
            parameter[6] = new SqlParameter("@ContactPerson", dealerContactPersonDTO.ContactPerson);
            parameter[7] = new SqlParameter("@Mode", "Update");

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

        public DataSet DealerContactPerson()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_FillGrid";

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
        public bool DeleteContact(DealerContactPersonDTO dealerContactPersonDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "DeleteRecord";

            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@ContactPersonID", dealerContactPersonDTO.ContactPersonID);

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, param);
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


        public DataSet GetDealerDetailsById(int id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "CEMS_FillDealerDetailsById_WEB";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@DealerId", id);

            try
            {

                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;
        }
    }
}