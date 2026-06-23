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
  public  class AdvanceRequestDataAccess : IAdvanceRequestDataAccess
    {
        public DataSet FillDataInDropDown()
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDropDownForAdvanceRequest");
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

        public DataSet fillGrid1()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation","ShowGridAdvanceRequest");
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery,sp_para);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public bool InsertAdvanceRequest(AdvanceRequestDTO advanceRequestDTO)//string Name, string Date, string AdvanceAmmountRequest, string Status, string ReasonforAdvanced, string ddlStatusId
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] parameter = new SqlParameter[8];
            parameter[0] = new SqlParameter("@Name", advanceRequestDTO.Name);
            parameter[1] = new SqlParameter("@Advance_Request_Date", advanceRequestDTO.Date);
            parameter[2] = new SqlParameter("@AdvanceAmmountRequest", advanceRequestDTO.AdvanceAmmountRequest);
            parameter[3] = new SqlParameter("@Advance_Request_Status", advanceRequestDTO.Status);
            parameter[4] = new SqlParameter("@ReasonforAdvanced", advanceRequestDTO.ReasonforAdvanced);
            parameter[5] = new SqlParameter("@Advanced_Req_Status_ID", advanceRequestDTO.ddlStatusId);
            parameter[6] = new SqlParameter("@Tour_Name", advanceRequestDTO.TourName);
            parameter[7] = new SqlParameter("@Operation","InsertAdvanceRequest");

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

        public DataSet FillDataInGrid()
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillGridAdvanceRequestStatus");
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

        public DataSet FillDataGrid()
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillGridApproveReject");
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
        public DataSet FillTourType()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDataInDDLAdvanceTourType");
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
