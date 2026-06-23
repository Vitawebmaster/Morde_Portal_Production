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
    public class AdminAddHolidayDataAccess : IAdminAddHolidayDataAccess
    {
        public DataSet FillDD()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_AdminLeave_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Operation", "FillStateDropDown");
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

        public bool UpdateHoliday(AdminAddHolidayDTO adminAddHolidayDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_AdminLeave_Web";

            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@lblHolidayID", adminAddHolidayDTO.HolidayID);
            param[1] = new SqlParameter("@HolidayName", adminAddHolidayDTO.HolidayName);
            param[2] = new SqlParameter("@HolidayDate", adminAddHolidayDTO.HolidayDate);
            //param[3] = new SqlParameter("@HolidayDay", ddlHday.SelectedItem.Text);
            param[3] = new SqlParameter("@State", adminAddHolidayDTO.HolidayStates);
            param[4] = new SqlParameter("@Operation", "UpdateHoliday");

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

        public bool DeleteHoliday(AdminAddHolidayDTO adminAddHolidayDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_AdminLeave_Web";

            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@lblHolidayID", adminAddHolidayDTO.HolidayID);
            param[1] = new SqlParameter("@Operation", "DeleteHoliday");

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

        public bool AddNewHoliday(AdminAddHolidayDTO adminAddHolidayDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_AdminLeave_Web";

            SqlParameter[] param = new SqlParameter[6];
            param[0] = new SqlParameter("@txtAddHolidayName", adminAddHolidayDTO.HolidayName);
            param[1] = new SqlParameter("@txtAddHolidayDate", adminAddHolidayDTO.HolidayDate);
            //param[2] = new SqlParameter("@ddlAddHolidayDay", ddlHday.Text);
            param[2] = new SqlParameter("@txtAddHolidayStates", adminAddHolidayDTO.HolidayStates);
            param[3] = new SqlParameter("@FromDate", adminAddHolidayDTO.FromDate);
            param[4] = new SqlParameter("@ToDate", adminAddHolidayDTO.ToDate);
            param[5] = new SqlParameter("@Operation", "AddHoliday");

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

        public DataSet HCalendar()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_AdminLeave_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Operation", "HolidayCalendar");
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

        public bool ActivateDeactivate(AdminAddHolidayDTO adminAddHolidayDTO)//string VendorID, bool status
        {
            string sp_name = "proc_CEMSRevamp_DML_AdminAddHoliday_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@HolidayID", adminAddHolidayDTO.HolidayID);
            parameter[1] = new SqlParameter("@IsActive", adminAddHolidayDTO.status);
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
