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
   public class MyLeaveRequestDataAccess : IMyLeaveRequestDataAccess
    {
       public DataSet ShowMyLeaveRequestStaus(MyLeaveRequestDTO myLeaveRequestDTO)//string UserName
       {
           DataSet DatasetName = new DataSet();
           string strQuery = "proc_CEMSRevamp_DML_MyLeaveRequest_Web";
           SqlParameter[] sp_para = new SqlParameter[2];
           sp_para[0] = new SqlParameter("@Name", myLeaveRequestDTO.UserName);
           sp_para[1] = new SqlParameter("@Operation", "MyLeaveRequest");
           try
           {
               DatasetName = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
           }
           catch (Exception)
           {
               throw;
           }
           return DatasetName;
       }
    }
}
