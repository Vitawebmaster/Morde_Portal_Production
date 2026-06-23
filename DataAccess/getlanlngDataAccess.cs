using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using CEMS.IDataAccess;
using CEMS.Utility.DataAccessUtility;
using System.Data;
using System.Data.SqlClient;

namespace DataAccess
{
    public class getlanlngDataAccess
    {
       

      

        public DataSet Getlaglngdetails(double lat, double lng)
        {
            DataSet ds = new DataSet();
            string strQuery = "Getdisatnce";
            SqlParameter[] param = new SqlParameter[2];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@lat",lat);
            param[1] = new SqlParameter("@lng",lng);
           
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;

            //throw new NotImplementedException();
        }

        public DataSet showcustinfo(double lat, double lng)
        {
            DataSet ds = new DataSet();
            string strQuery = "Showcustinfo";
            SqlParameter[] param = new SqlParameter[2];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@lat", lat);
            param[1] = new SqlParameter("@lng", lng);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
            //throw new NotImplementedException();
        }
    }
}
