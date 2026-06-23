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
using System.Web;


namespace CEMS.DataAccess
{
    public class MFPLNewsViewDataAccess
    {


        public DataSet FillGrid(string id, MFPLNewsDto mdto)
        {
            DataSet ds = new DataSet();
            string CommandString = "CEMS_FillNewsGrid";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@AssignID", id);

            parameter[1] = new SqlParameter("@Mode", "FillGrid");
            parameter[2] = new SqlParameter("@UserID", mdto.userid);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;

        }


        public DataSet InsertStatus(string Nid, MFPLNewsDto mdto)
        {
            DataSet result = new DataSet();
          
         
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@Status", mdto.Status);
            parameter[1] = new SqlParameter("@UserID", mdto.userid);
            parameter[2] = new SqlParameter("@NewsID",Nid);
            parameter[3] = new SqlParameter("@Mode", "Delete");


            try
            {
                result = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "CEMS_FillNewsGrid", parameter);

            }
            catch (Exception)
            {
                throw;
            }
            
            return result;

        }



    }
}
