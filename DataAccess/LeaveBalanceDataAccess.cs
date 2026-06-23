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
   public class LeaveBalanceDataAccess : ILeaveBalanceDataAccess
    {
      public DataSet FillDD(LeaveBalanceDTO leaveBalanceDTO)
       {
           try
           {
               DataSet ds = new DataSet();
               string strQuery = "proc_CEMSRevamp_DML_LeaveBalance_Web";
               SqlParameter[] param = new SqlParameter[2];
               param[0] = new SqlParameter("@Name1", leaveBalanceDTO.UserName);
               param[1] = new SqlParameter("@Operation", "FillGridCurrentLeaveBalance");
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
           catch (Exception)
           {
               throw;
           }
       }


      public DataSet ShowLeaveWithAssign(LeaveBalanceDTO leaveBalanceDTO)
      {
          try
          {
              DataSet ds = new DataSet();
              string strQuery = "proc_CEMSRevamp_DML_LeaveBalance_Web";
              SqlParameter[] param = new SqlParameter[2];
              param[0] = new SqlParameter("@txtName", leaveBalanceDTO.UserName);
              param[1] = new SqlParameter("@Operation", "FillGridShowLeaveWithAssign");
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
          catch (Exception)
          {
              throw;
          }
      }

      public DataSet FillDataInGrid(LeaveBalanceDTO leaveBalanceDTO)
      {
          try
          {
              DataSet ds = new DataSet();
              string strQuery = "proc_CEMSRevamp_DML_LeaveBalance_Web";
              SqlParameter[] param = new SqlParameter[2];
              param[0] = new SqlParameter("@User_Id", leaveBalanceDTO.UserID);
              param[1] = new SqlParameter("@Operation", "FillDataInGrid");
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
          catch (Exception)
          {
              throw;
          }
      }

    }
}
