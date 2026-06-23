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
    public class CreateExpenseReportDataAccess : ICreateExpenseReportDataAccess
    {
        public DataSet FillDD()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Operation", "FillDataInDropDown");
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


        public DataSet InsertExpense(CreateExpenseReportDTO createExpenseReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] param = new SqlParameter[26];

            param[0] = new SqlParameter("@Report_Name",createExpenseReportDTO.Report_Name);
            param[1] = new SqlParameter("@Emp_Name",createExpenseReportDTO.Emp_Name);
            param[2] = new SqlParameter("@Report_Date",createExpenseReportDTO.Report_Date);
            param[3] = new SqlParameter("@Location",createExpenseReportDTO.Location);
           param[4] = new SqlParameter("@Designation",createExpenseReportDTO.Designation);
            param[5] = new SqlParameter("@Status",createExpenseReportDTO.Status);
            param[6] = new SqlParameter("@Tour_Name",createExpenseReportDTO.Tour_Name);
            param[7] = new SqlParameter("@Tour_Type",createExpenseReportDTO.Tour_Type);
            param[8] = new SqlParameter("@Expense_Type",createExpenseReportDTO.Expense_Type);
            param[9] = new SqlParameter("@Transport_Type", createExpenseReportDTO.Transport_Type);
            param[10] = new SqlParameter("@Mode_Of_Transport", createExpenseReportDTO.Mode_Of_Transport);
            param[11] = new SqlParameter("@Transport_DailyLimit", createExpenseReportDTO.Mode_Of_Transport);
            param[12] = new SqlParameter("@Lodging_Type", createExpenseReportDTO.Lodging_Type);
            param[13] = new SqlParameter("@Lodging_DailyLimit", createExpenseReportDTO.Lodging_DailyLimit);
            param[14] = new SqlParameter("@Amount_Spend", createExpenseReportDTO.Amount_Spend);
            param[15] = new SqlParameter("@Vendor_Name", createExpenseReportDTO.Vendor_Name);
           // param[16] = new SqlParameter("@Reciept", createExpenseReportDTO.Reciept);
            param[16] = new SqlParameter("@Attach_Reciept", createExpenseReportDTO.Attach_Reciept);   
            param[17] = new SqlParameter("@Comment", createExpenseReportDTO.Expense_Comment);
            param[18] = new SqlParameter("@FoodLimit ", createExpenseReportDTO.FoodLimit);
            param[19] = new SqlParameter("@CityType", createExpenseReportDTO.CityType);
            param[20] = new SqlParameter("@UserID", createExpenseReportDTO.UserID);
            param[21] = new SqlParameter("@MonthlyEntitlement", createExpenseReportDTO.MonthlyEntitlement);
            param[22] = new SqlParameter("@MonthlyDaliyLimit", createExpenseReportDTO.MonthlyDaliyLimit);
            param[23] = new SqlParameter("@TotalAmount", createExpenseReportDTO.TotalAmount);
            param[24] = new SqlParameter("@Operation", "InsertData");

            param[25] = new SqlParameter("@UploadImage", createExpenseReportDTO.UploadImage);
            // ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_ExpenseManagement_Web", param);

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


        public DataSet FillDDSelectedIndexChanged(CreateExpenseReportDTO createExpenseReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@ExpenseType", createExpenseReportDTO.ExpnseType);
            param[1] = new SqlParameter("@Operation", "FillDataInDropDown");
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

        public DataSet FillTourType()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDataInDDLTourType");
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
        public DataSet FillTransportType()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDataInDDLTransportType");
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
        public DataSet FillModeofTransport()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDataInDDLModeType");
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


        public DataSet FillLodgingType()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDataInDDLLodgingType");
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
        public DataSet SearchLocation(CreateExpenseReportDTO createExpenseReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation","SearchLocation");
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
        public DataSet SearchDesignation(CreateExpenseReportDTO createExpenseReportDTO)
        {

            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@UserID", createExpenseReportDTO.UserID);
            sp_para[1] = new SqlParameter("@Operation", "SearchDesignationadvanceRequest");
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
