using CEMS.DTO;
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
   public class ExpensePaymentDataAccess
    {
        public DataSet SearchDesignation(CreateExpenceRptDTO createExpenceRptDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@UserID", createExpenceRptDTO.UserID);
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

        public DataSet SearchLocation(CreateExpenceRptDTO createExpenceRptDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@UserID", createExpenceRptDTO.UserID);
            sp_para[1] = new SqlParameter("@Operation", "SearchLocation");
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

        public DataSet FillGrid_BackOffice()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_ExpenseApproval_BackOffice";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@operation", "FillGrid");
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

        public DataSet GetListofTeam(string userId)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_GetExpenseReport";
            SqlParameter[] sp_para = new SqlParameter[2];

            sp_para[0] = new SqlParameter("@UserId", userId);
            sp_para[1] = new SqlParameter("@mode", "SetExpenseType");
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
            // throw new NotImplementedException();
        }

        public DataSet GetMyExpense(string userId, string ExpenseType)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_GetExpenseReport";
            SqlParameter[] sp_para = new SqlParameter[3];

            sp_para[0] = new SqlParameter("@UserId", userId);
            sp_para[1] = new SqlParameter("@mode", "FillGrid");
            sp_para[2] = new SqlParameter("@ExpenseType", ExpenseType);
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

        public int BOApproval(CreateExpenceRptDTO cMRDTO)
        {
            int ds = 0;

            string sp_name = "proc_mfpl_ExpenseApproval_BackOffice";
            SqlParameter[] parameter = new SqlParameter[5];


            parameter[0] = new SqlParameter("@BackOfficeApprovedStatus", cMRDTO.BackOfficeApprovedStatus);
            parameter[1] = new SqlParameter("@BackOfficeApprovedAmount", cMRDTO.BackOfficeApprovedAmount);
            parameter[2] = new SqlParameter("@BackOfficeComment", cMRDTO.BackOfficeComment);
            parameter[3] = new SqlParameter("@Exp_Report_ID", cMRDTO.ExpRptID);
            parameter[4] = new SqlParameter("@operation", "Approve");
 

            try
            {
                ds = DBConnection.ExecuteNonQuery(sp_name, parameter);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }

        public DataSet GetMyExpense1(string ExpenseType)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_GetExpenseReport_payment";
            SqlParameter[] sp_para = new SqlParameter[2];

        
            sp_para[0] = new SqlParameter("@mode", "FillGrid");
            sp_para[1] = new SqlParameter("@ExpenseType", ExpenseType);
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

        public int BOReject(CreateExpenceRptDTO cMRDTO)
        {
            int ds = 0;

            string sp_name = "proc_mfpl_ExpenseApproval_BackOffice";
            SqlParameter[] parameter = new SqlParameter[4];


            parameter[0] = new SqlParameter("@BackOfficeApprovedStatus", cMRDTO.BackOfficeApprovedStatus);
            parameter[1] = new SqlParameter("@BackOfficeComment", cMRDTO.BackOfficeComment);
            parameter[2] = new SqlParameter("@Exp_Report_ID", cMRDTO.ExpRptID);
            parameter[3] = new SqlParameter("@operation", "Reject");


            try
            {
                ds = DBConnection.ExecuteNonQuery(sp_name, parameter);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }

        public DataSet GetDetailedExpense(string userId, string ExpenseType)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_GetExpenseReport";
            SqlParameter[] sp_para = new SqlParameter[3];

            sp_para[0] = new SqlParameter("@UserId", userId);
            sp_para[1] = new SqlParameter("mode", "DetailedExpense");
            sp_para[2] = new SqlParameter("@ExpenseType", ExpenseType);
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

        public DataSet MyExpenceGrid(string UId)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@User_Id", UId);
            sp_para[1] = new SqlParameter("@Operation", "MyGRidExpe");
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

        public int ExpensePayment(CreateExpenceRptDTO createExpenceRptDTO)
        {
            int ds = 0;

            string sp_name = "Proc_MFPL_GetExpenseReport_payment";
            SqlParameter[] parameter = new SqlParameter[4];


            parameter[0] = new SqlParameter("@PaidBy", createExpenceRptDTO.UserID);
            parameter[1] = new SqlParameter("@Exp_Report_ID", createExpenceRptDTO.ExpRptID);  
            parameter[2] = new SqlParameter("@paidstatus", createExpenceRptDTO.paidstatus);
          
            parameter[3] = new SqlParameter("@mode", "payment");



            try
            {
                ds = DBConnection.ExecuteNonQuery(sp_name, parameter);
            }

            catch (Exception)
            {

                throw;
            }

            return ds;
        }

        public DataSet AssignFoodLimit(string uID)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@UserID", uID);
            param[1] = new SqlParameter("@Operation", "AssignFoodLimit");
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

        public DataSet GetMyExpenseDetails(string expenseId)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_GetExpenseReport";
            SqlParameter[] sp_para = new SqlParameter[2];

            sp_para[0] = new SqlParameter("@ExpenseId", expenseId);
            sp_para[1] = new SqlParameter("mode", "ExpenseDetails");

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
            }
            catch (Exception)
            {
                throw;
            }

            return ds;
            //throw new NotImplementedException();
        }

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

        public DataSet InsertExpense(CreateExpenceRptDTO createExpenceRptDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] param = new SqlParameter[28];

            param[0] = new SqlParameter("@Report_Name", createExpenceRptDTO.Report_Name);
            param[1] = new SqlParameter("@Emp_Name", createExpenceRptDTO.Emp_Name);
            param[2] = new SqlParameter("@Report_Date", createExpenceRptDTO.Report_Date);
            param[3] = new SqlParameter("@Location", createExpenceRptDTO.Location);
            param[4] = new SqlParameter("@Designation", createExpenceRptDTO.Designation);
            param[5] = new SqlParameter("@Status", createExpenceRptDTO.Status);
            param[6] = new SqlParameter("@Tour_Name", createExpenceRptDTO.Tour_Name);
            param[7] = new SqlParameter("@Tour_Type", createExpenceRptDTO.Tour_Type);
            param[8] = new SqlParameter("@Transport_Type", createExpenceRptDTO.Transport_Type);
            param[9] = new SqlParameter("@Mode_Of_Transport", createExpenceRptDTO.Mode_Of_Transport);
            param[10] = new SqlParameter("@Transport_DailyLimit", createExpenceRptDTO.Mode_Of_Transport);
            param[11] = new SqlParameter("@Lodging_Type", createExpenceRptDTO.Lodging_Type);
            param[12] = new SqlParameter("@Lodging_DailyLimit", createExpenceRptDTO.Lodging_DailyLimit);
            param[13] = new SqlParameter("@Amount_Spend", createExpenceRptDTO.Amount_Spend);
            param[14] = new SqlParameter("@Vendor_Name", createExpenceRptDTO.Vendor_Name);
            param[15] = new SqlParameter("@Attach_Reciept", createExpenceRptDTO.Attach_Reciept);
            param[16] = new SqlParameter("@Comment", createExpenceRptDTO.Expense_Comment);
            param[17] = new SqlParameter("@FoodLimit ", createExpenceRptDTO.FoodLimit);
            param[18] = new SqlParameter("@CityType", createExpenceRptDTO.CityType);
            param[19] = new SqlParameter("@UserID", createExpenceRptDTO.UserID);
            param[20] = new SqlParameter("@MonthlyEntitlement", createExpenceRptDTO.MonthlyEntitlement);
            param[21] = new SqlParameter("@MonthlyDaliyLimit", createExpenceRptDTO.MonthlyDaliyLimit);
            param[22] = new SqlParameter("@TotalAmount", createExpenceRptDTO.TotalAmount);
            param[23] = new SqlParameter("@Operation", "InsertData");
            param[24] = new SqlParameter("@UploadImage", createExpenceRptDTO.UploadImage);
            param[25] = new SqlParameter("@UploadFoodImage", createExpenceRptDTO.UploadFoodImage);
            param[26] = new SqlParameter("@UploadLodgingImage", createExpenceRptDTO.UploadLodgingImage);
            param[27] = new SqlParameter("@UploadOtherImage", createExpenceRptDTO.UploadOtherImage);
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

        public DataSet FillDDModeOfTransport(string TransportTypeID)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@TransportTypeId", TransportTypeID);
            param[1] = new SqlParameter("@Operation", "FillDataInDropDownModeOfTransportID");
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

    }
}
