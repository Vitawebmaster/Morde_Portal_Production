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
    public class MyHolidayReportDataAccess
    {

        public DataSet FillState()
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_myholiday ";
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

        public DataSet FillGrid(MyHolidayReportDTO myHoliday)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_DML_myholiday";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@stateId", myHoliday.stateid);        
            sp_para[1] = new SqlParameter("@Operation", "ShowGrid");
            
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
