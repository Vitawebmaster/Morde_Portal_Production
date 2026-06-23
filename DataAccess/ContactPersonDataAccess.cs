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
    public class ContactPersonDataAccess
    {

        public bool InsertContactPerson(ContactPersonDto contactPersonDto)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_ContactPersonData_Web";
            SqlParameter[] parameter = new SqlParameter[9];

            parameter[0] = new SqlParameter("@ContactPerson", contactPersonDto.ContactPerson);
            parameter[1] = new SqlParameter("@Email", contactPersonDto.Email);
            parameter[2] = new SqlParameter("@PhoneNo", contactPersonDto.PhoneNo);
            parameter[3] = new SqlParameter("@MobileNo", contactPersonDto.MobileNo);
            parameter[4] = new SqlParameter("@LandLineNo", contactPersonDto.LandLineNo);
            parameter[5] = new SqlParameter("@Designation", contactPersonDto.Designation);
            parameter[6] = new SqlParameter("@CustomerId", contactPersonDto.CustomerID);
            parameter[7] = new SqlParameter("@ContactPersonID", contactPersonDto.ContactPersonID);
            parameter[8] = new SqlParameter("@Mode", "Insert");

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


        public bool UpdateContactPerson(ContactPersonDto contactPersonDto)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_ContactPersonData_Web";
            SqlParameter[] parameter = new SqlParameter[9];
            parameter[0] = new SqlParameter("@ContactPersonID", contactPersonDto.ContactPersonID);
            parameter[1] = new SqlParameter("@ContactPerson", contactPersonDto.ContactPerson);
            parameter[2] = new SqlParameter("@Email", contactPersonDto.Email);
            parameter[3] = new SqlParameter("@PhoneNo", contactPersonDto.PhoneNo);
            parameter[4] = new SqlParameter("@MobileNo", contactPersonDto.MobileNo);
            parameter[5] = new SqlParameter("@LandLineNo", contactPersonDto.LandLineNo);
            parameter[6] = new SqlParameter("@Designation", contactPersonDto.Designation);
            parameter[7] = new SqlParameter("@CustomerId", contactPersonDto.CustomerID);
            parameter[8] = new SqlParameter("@Mode", "Update");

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


        public DataSet ContactPerson(ContactPersonDto contactPersonDto)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_FillCustomerGrid_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@customerid", contactPersonDto.CustomerID);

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

        public DataSet ContactPerson1()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_FillCustomerGrid1_Web";
   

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


        public bool Delete(ContactPersonDto contactPersonDto)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "DeleteRecord";

            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@ContactPersonID", contactPersonDto.ContactPersonID);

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

        public DataSet GetCustomerContact(int id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "proc_CEMSRevamp_FillCustomerGrid_Web1";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@CustomerId", id);

            try
            {
                //dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);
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
