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
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace CEMS.DataAccess
{
    public class CreateMyHolidayDataAccess
    {
        public DataSet FillState()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_Createmyholiday";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillState");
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

        public DataSet FillGrid()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_Createmyholiday";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "ShowGrid");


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

        public bool Insert(CreateMyHolidayDTO createMyHolidayDTO)
        {
            string sp_name = "Proc_DML_Createmyholiday";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@Operation", "Insert");
            parameter[1] = new SqlParameter("@StateId", createMyHolidayDTO.StateId);
            parameter[2] = new SqlParameter("@MyHolidayName", createMyHolidayDTO.MyHolidayName);
            parameter[3] = new SqlParameter("@Date", createMyHolidayDTO.Date);
            parameter[4] = new SqlParameter("@Comment", createMyHolidayDTO.Comment);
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
