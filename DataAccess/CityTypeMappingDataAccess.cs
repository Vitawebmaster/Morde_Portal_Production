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
    public class  CityTypeMappingDataAccess
    {
        public  DataSet FillState()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_CityTypeMapping";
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

        public  DataSet FillCityType()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_CityTypeMapping";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillCityType");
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
            string strQuery = "Proc_DML_CityTypeMapping";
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

        public DataSet FillCity(string StateRegionCode)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_CityTypeMapping";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@RegionCode", StateRegionCode);
            param[1] = new SqlParameter("@Operation", "GetCity");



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

        public bool Insert(CityTypeMappingDTO cityTypeMappingDTO)
        {
            string sp_name = "Proc_DML_CityTypeMapping";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@Operation", "Insert");
            parameter[1] = new SqlParameter("@StateId", cityTypeMappingDTO.StateId);
            parameter[2] = new SqlParameter("@CityCode", cityTypeMappingDTO.CityCode);
            parameter[3] = new SqlParameter("@CityTypeId", cityTypeMappingDTO.CityTypeId);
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
