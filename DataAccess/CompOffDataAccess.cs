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
    public class CompOffDataAccess : ICompOffDataAccess
    {
        public DataSet FillDD()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_CompOff_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Operation", "FillDropDown");
            //ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_LeaveApplication_Web", param);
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

        public DataSet CheckData(CompOffDTO compOffDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_CompOff_Web";
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@WorkedFrom", compOffDTO.WorkedFrom);
            param[1] = new SqlParameter("@WorkedTo", compOffDTO.WorkedTo);
            param[2] = new SqlParameter("@Name", compOffDTO.Name);
            param[3] = new SqlParameter("@Operation", "CheckRecord");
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

        public bool InsertCompOff(CompOffDTO compOffDTO)
        {
            //DataSet result = new DataSet();
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_CompOff_Web";
            SqlParameter[] parameter = new SqlParameter[10];
            parameter[0] = new SqlParameter("@Name", compOffDTO.Name);
            parameter[1] = new SqlParameter("@UserId", compOffDTO.UserId);
            parameter[2] = new SqlParameter("@AppliedDate", compOffDTO.AppliedDate);
            parameter[3] = new SqlParameter("@Status", compOffDTO.Status);
            parameter[4] = new SqlParameter("@WorkedFrom", compOffDTO.WorkedFrom);
            parameter[5] = new SqlParameter("@WorkedTo", compOffDTO.WorkedTo);
            parameter[6] = new SqlParameter("@NoOfDays", compOffDTO.NoOfDays);
            parameter[7] = new SqlParameter("@LeaveType", compOffDTO.LeaveType);
            parameter[8] = new SqlParameter("@Comment", compOffDTO.Comment);
            parameter[9] = new SqlParameter("@Operation", "InsertCompOff");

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


    }
}
