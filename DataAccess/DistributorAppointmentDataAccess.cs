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

namespace DataAccess
{
   public class DistributorAppointmentDataAccess
    {

        public bool InsertAppointment(DistributorAppointmentDTO  appointment)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "[proc_CEMS_Insert_Appointment]";
            SqlParameter[] parameter = new SqlParameter[64];
            parameter[0] = new SqlParameter("@ApplicantName", appointment.ApplicantName);
            parameter[1] = new SqlParameter("@OptionID", appointment.OptionID);
            parameter[2] = new SqlParameter("@Address", appointment.Address);
            parameter[3] = new SqlParameter("@DistrictID", appointment.DistrictID);
            parameter[4] = new SqlParameter("@StateID", appointment.StateID);
            parameter[5] = new SqlParameter("@Pincode", appointment.Pincode);
            parameter[6] = new SqlParameter("@Population", appointment.Population);
            parameter[7] = new SqlParameter("@CustomerUniverse", appointment.CustomerUniverse);
            parameter[8] = new SqlParameter("@TelephoneNo", appointment.TelephoneNo);
            parameter[9] = new SqlParameter("@MobileNo", appointment.MobileNo);
            parameter[10] = new SqlParameter("@Reagion", appointment.Reagion);
            parameter[11] = new SqlParameter("@Town", appointment.Town);
            parameter[12] = new SqlParameter("@CompanyDepo", appointment.CompanyDepo);
            parameter[13] = new SqlParameter("@CFALocation", appointment.CFALocation);
            parameter[14] = new SqlParameter("@DistanceFromDepo", appointment.DistanceFromDepo);
            parameter[15] = new SqlParameter("@AppointmentReasonID", appointment.AppointmentReasonID);
            parameter[16] = new SqlParameter("@IsResignationOfExistingDistributorEnclosed", appointment.IsResignationOfExistingDistributorEnclosed);
            parameter[17] = new SqlParameter("@IsNilClaimCertificateOfExistingDistributorEnclosed", appointment.IsNilClaimCertificateOfExistingDistributorEnclosed);
            parameter[18] = new SqlParameter("@AdvanceDraft", appointment.AdvanceDraft);
            parameter[19] = new SqlParameter("@RTGs", appointment.RTGs);
            parameter[20] = new SqlParameter("@AdvancePDCs", appointment.AdvancePDCs);
            parameter[21] = new SqlParameter("@RequiredAmount", appointment.RequiredAmount);
            parameter[22] = new SqlParameter("@AvaliableAmount", appointment.AvaliableAmount);
            parameter[23] = new SqlParameter("@AmountScource", appointment.AmountScource);
            parameter[24] = new SqlParameter("@PersonalAmount", appointment.PersonalAmount);
            parameter[25] = new SqlParameter("@BorrowedAmount", appointment.BorrowedAmount);
            parameter[26] = new SqlParameter("@OtherScourceOfAmount", appointment.OtherScourceOfAmount);
            parameter[27] = new SqlParameter("@Comment", appointment.Comment);
            parameter[28] = new SqlParameter("@BankName", appointment.BankName);
            parameter[29] = new SqlParameter("@BranchName", appointment.BranchName);
            parameter[30] = new SqlParameter("@AccountNo", appointment.AccountNo);
            parameter[31] = new SqlParameter("@AccountHolderName", appointment.AccountHolderName);
            parameter[32] = new SqlParameter("@CreditLimit", appointment.CreditLimit);
            parameter[33] = new SqlParameter("@BankTelephoneNo", appointment.BankTelephoneNo);
            parameter[34] = new SqlParameter("@IsShopOrOfficeAvaliable", appointment.IsShopOrOfficeAvaliable);
            parameter[35] = new SqlParameter("@ShopArea", appointment.ShopArea);
            parameter[36] = new SqlParameter("@GodDown", appointment.GodDown);
            parameter[37] = new SqlParameter("@GodDownArea", appointment.GodDownArea);
            parameter[38] = new SqlParameter("@IsVechicalAvaliable", appointment.IsVechicalAvaliable);
            parameter[39] = new SqlParameter("@TypeOfVechical", appointment.TypeOfVechical);
            parameter[40] = new SqlParameter("@VechicalNumber", appointment.VechicalNumber);
            parameter[41] = new SqlParameter("@DedicatedSalesman", appointment.DedicatedSalesman);
            parameter[42] = new SqlParameter("@ExpectedTurnOver", appointment.ExpectedTurnOver);
            parameter[43] = new SqlParameter("@Value", appointment.Value);
            parameter[44] = new SqlParameter("@Volume", appointment.Volume);
            parameter[45] = new SqlParameter("@CompanyName", appointment.CompanyName);
            parameter[46] = new SqlParameter("@WhenStarted", appointment.WhenStarted);
            parameter[47] = new SqlParameter("@TurnOver", appointment.Address);
            parameter[48] = new SqlParameter("@IsAnycriminalProsecution", appointment.IsAnycriminalProsecution);
            parameter[49] = new SqlParameter("@CriminalProsecutionDetails", appointment.CriminalProsecutionDetails);
            parameter[50] = new SqlParameter("@IsApplicationEncloased", appointment.IsApplicationEncloased);
            parameter[51] = new SqlParameter("@LicensesandRegistrationNumber", appointment.LicensesandRegistrationNumber);
            parameter[52] = new SqlParameter("@FSSAICertificateNumber", appointment.FSSAICertificateNumber);
            parameter[53] = new SqlParameter("@FirmRegistrationCertificateNumber", appointment.FirmRegistrationCertificateNumber);
            parameter[54] = new SqlParameter("@IncomeTaxNo", appointment.IncomeTaxNo);
            parameter[55] = new SqlParameter("@SalesTaxRegistration", appointment.SalesTaxRegistration);
            parameter[56] = new SqlParameter("@EstablishmentAct", appointment.EstablishmentAct);
            parameter[57] = new SqlParameter("@Territory", appointment.Territory);
            parameter[58] = new SqlParameter("@GeneralTown", appointment.GeneralTown);
            parameter[59] = new SqlParameter("@Status", appointment.Status);
            parameter[60] = new SqlParameter("@Proprietor", appointment.Proprietor);
            parameter[61] = new SqlParameter("@GeneralAddress", appointment.GeneralAddress);
            parameter[62] = new SqlParameter("@UserID", appointment.UserID);
            parameter[63] = new SqlParameter("@Operation", "InsertAppointment");
          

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

        public DataSet GetState()
        {
            DataSet ds = new DataSet();
             string st = "proc_Appointment_State";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, st);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetBussinessType()
        {
            DataSet ds = new DataSet();
            string sst = "pro_Appointment_BType";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sst);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }


        public DataSet GetDistrict(string RID)
        {
            DataSet ds = new DataSet();
            string st = "proc_Appointment_District";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@RID", RID);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(st, parameter);
            }
            catch(Exception)
            {
                throw;
            }
            return ds;
        }
        public DataSet GetReason()
        {
            DataSet ds = new DataSet();
            string st = "proc_Appointment_Reason";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, st);
            }
            catch(Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetStatus()
        {
            DataSet ds = new DataSet();
            string st = "proc_Appointment_Status";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, st);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        public DataSet GetSState()
        {
            DataSet ds = new DataSet();
            string st = "proc_Appointment_SState";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, st);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }


        public DataSet FillGrid(string Uid)
        {
            DataSet ds = new DataSet();
            string strQuery = "Fill_Appointment_grid";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@UID", Uid);
            param[1] = new SqlParameter("@Operation", "FillGrid");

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
