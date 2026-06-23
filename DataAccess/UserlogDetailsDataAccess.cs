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
    public class UserlogDetailsDataAccess
    {
        public DataSet FillUserLog()
        {
           
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_UserLogDetails_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
          //  sp_para[0] = new SqlParameter("@USERID", userid);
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
    }
    }

