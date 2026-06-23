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
    public class DistributorAppointmentNewDataAccess
    {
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

        public DataSet GetState()
        {
            DataSet ds = new DataSet();
            string strstring = "proc_Appointment_State";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strstring);
            }
            catch (Exception)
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
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet FillGridBind(string userid)
        {
            DataSet ds = new DataSet();
            string strQuery = "Fill_Appointment_grid";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@USerID", userid);
            sp_para[1] = new SqlParameter("@Operation","FillGrid");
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

        public DataSet GetMStatus()
        {
            DataSet ds = new DataSet();

            string st = "proc_Appointment_MStatus";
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

        public DataSet GetRegion()
        {
            DataSet ds = new DataSet();
            string st = "proc_Appointment_Region";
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

        public DataSet SetdisById(DistributorAppointmentNewDTO distributorAppointmentNewDTO)
        {

            DataSet dsDetails = new DataSet();
            string sp_name = "proc_CEMS_Insert_Appointment";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@DistributionID", distributorAppointmentNewDTO.DistributionID);
            parameter[1] = new SqlParameter("@UserID", distributorAppointmentNewDTO.UserID);
            parameter[2] = new SqlParameter("@Operation", "showgridappo");

            try
            {
                
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;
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

        public DataSet GetDistrict(string RID)
        {
            DataSet ds = new DataSet();
            string st = "proc_Appointment_District";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@RID", RID);
            //parameter[1]=new SqlParameter("@citycode",d)                        
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(st, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public bool InsertAppointment(DistributorAppointmentNewDTO distributorAppointmentNewDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMS_Insert_Appointment";
            SqlParameter[] parameter = new SqlParameter[69];
            parameter[0] = new SqlParameter("@ApplicationName", distributorAppointmentNewDTO.ApplicationName);
            parameter[1] = new SqlParameter("@Address", distributorAppointmentNewDTO.Address);
            parameter[2] = new SqlParameter("@State", distributorAppointmentNewDTO.State);
            parameter[3] = new SqlParameter("@Distinct", distributorAppointmentNewDTO.Distinct);
            parameter[4] = new SqlParameter("@Pincode", distributorAppointmentNewDTO.Pincode);
            parameter[5] = new SqlParameter("@Population", distributorAppointmentNewDTO.Population);
            parameter[6] = new SqlParameter("@CustomerUniverse", distributorAppointmentNewDTO.CustomerUniverse);
            parameter[7] = new SqlParameter("@TelephoneNo", distributorAppointmentNewDTO.TelephoneNo);
            parameter[8] = new SqlParameter("@MoblieNo", distributorAppointmentNewDTO.MoblieNo);
            parameter[9] = new SqlParameter("@OptionId", distributorAppointmentNewDTO.OptionId);
            parameter[10] = new SqlParameter("@ResidentialAddress", distributorAppointmentNewDTO.ResidentialAddress);
            parameter[11] = new SqlParameter("@ShareInFirm", distributorAppointmentNewDTO.ShareInFirm);
            parameter[12] = new SqlParameter("@age", distributorAppointmentNewDTO.Age);
            parameter[13] = new SqlParameter("@Region", distributorAppointmentNewDTO.Region);
            parameter[14] = new SqlParameter("@AreaState", distributorAppointmentNewDTO.AreaState);
            parameter[15] = new SqlParameter("@Town", distributorAppointmentNewDTO.Town);
            parameter[16] = new SqlParameter("@CompanyDepot", distributorAppointmentNewDTO.CompanyDepot);
            parameter[17] = new SqlParameter("@CFALocation", distributorAppointmentNewDTO.CFALocation);
            parameter[18] = new SqlParameter("@DistanceFromDepot", distributorAppointmentNewDTO.DistanceFromDepot);
            parameter[19] = new SqlParameter("@ReasonOFAppointment", distributorAppointmentNewDTO.ReasonOFAppointment);
            parameter[20] = new SqlParameter("@RegiFromExistingDistrEnclosed", distributorAppointmentNewDTO.RegiFromExistingDistrEnclosed);
            parameter[21] = new SqlParameter("@NilClaimCertDistibutor", distributorAppointmentNewDTO.NilClaimCertDistibutor);
            parameter[22] = new SqlParameter("@AdvanceDraft", distributorAppointmentNewDTO.AdvanceDraft);
            parameter[23] = new SqlParameter("@RTGs", distributorAppointmentNewDTO.RTGs);
            parameter[24] = new SqlParameter("@AdvancePDCs", distributorAppointmentNewDTO.AdvancePDCs);
            parameter[25] = new SqlParameter("@RequriedAmount", distributorAppointmentNewDTO.RequriedAmount);
            parameter[26] = new SqlParameter("@AvaliableAmount", distributorAppointmentNewDTO.AvaliableAmount);
            parameter[27] = new SqlParameter("@Amountsource", distributorAppointmentNewDTO.Amountsource);
            parameter[28] = new SqlParameter("@PersonalAmount", distributorAppointmentNewDTO.PersonalAmount);
            parameter[29] = new SqlParameter("@Borrowed", distributorAppointmentNewDTO.Borrowed);
            parameter[30] = new SqlParameter("@OtherSource", distributorAppointmentNewDTO.OtherSource);
            parameter[31] = new SqlParameter("@Comment", distributorAppointmentNewDTO.Comment);
            parameter[32] = new SqlParameter("@NameofBank", distributorAppointmentNewDTO.NameofBank);
            parameter[33] = new SqlParameter("@NameOfAccountHolder", distributorAppointmentNewDTO.NameOfAccountHolder);
            parameter[34] = new SqlParameter("@BankBranch", distributorAppointmentNewDTO.BankBranch);
            parameter[35] = new SqlParameter("@BankAccountNo", distributorAppointmentNewDTO.BankAccountNo);
            parameter[36] = new SqlParameter("@BankTelNo", distributorAppointmentNewDTO.BankTelNo);
            parameter[37] = new SqlParameter("@CreditLimits", distributorAppointmentNewDTO.CreditLimits);
            parameter[38] = new SqlParameter("@ShopOffice", distributorAppointmentNewDTO.ShopOffice);
            parameter[39] = new SqlParameter("@ShopOfficeSqFt", distributorAppointmentNewDTO.ShopOfficeSqFt);
            parameter[40] = new SqlParameter("@Godown", distributorAppointmentNewDTO.Godown);
            parameter[41] = new SqlParameter("@GodownSqFt", distributorAppointmentNewDTO.GodownSqFt);
            parameter[42] = new SqlParameter("@Vehicle", distributorAppointmentNewDTO.Vehicle);
            parameter[43] = new SqlParameter("@Type", distributorAppointmentNewDTO.Type);
            parameter[44] = new SqlParameter("@Number", distributorAppointmentNewDTO.Number);
            parameter[45] = new SqlParameter("@DedicatedSalesman", distributorAppointmentNewDTO.DedicatedSalesman);
            parameter[46] = new SqlParameter("@ExpectedTurnOver", distributorAppointmentNewDTO.ExpectedTurnOver);
            parameter[47] = new SqlParameter("@Value", distributorAppointmentNewDTO.Value);
            parameter[48] = new SqlParameter("@Volume", distributorAppointmentNewDTO.Volume);
            parameter[49] = new SqlParameter("@NameOfCompany", distributorAppointmentNewDTO.NameOfCompany);
            parameter[50] = new SqlParameter("@WhenStarted", distributorAppointmentNewDTO.WhenStarted);
            parameter[51] = new SqlParameter("@TurnOver", distributorAppointmentNewDTO.TurnOver);
            parameter[52] = new SqlParameter("@IsAnyCriminalProsecution", distributorAppointmentNewDTO.IsAnyCriminalProsecution);
            parameter[53] = new SqlParameter("@CriminalProsecutionDetails", distributorAppointmentNewDTO.CriminalProsecutionDetails);
            parameter[54] = new SqlParameter("@LicensesRegistration", distributorAppointmentNewDTO.LicensesRegistration);
            parameter[55] = new SqlParameter("@FSSAICerificate", distributorAppointmentNewDTO.FSSAICerificate);
            parameter[56] = new SqlParameter("@FirmRegiCerificate", distributorAppointmentNewDTO.FirmRegiCerificate);
            parameter[57] = new SqlParameter("@IncomeTaxNo", distributorAppointmentNewDTO.IncomeTaxNo);
            parameter[58] = new SqlParameter("@SalesTaxRegiCerificate", distributorAppointmentNewDTO.SalesTaxRegiCerificate);
            parameter[59] = new SqlParameter("@ShopExtashimentCerificate", distributorAppointmentNewDTO.ShopExtashimentCerificate);
            parameter[60] = new SqlParameter("@Terriotory", distributorAppointmentNewDTO.Terriotory);
            parameter[61] = new SqlParameter("@TTown", distributorAppointmentNewDTO.TTown);
            parameter[62] = new SqlParameter("@Status", distributorAppointmentNewDTO.Status);
            parameter[63] = new SqlParameter("@Proprietor", distributorAppointmentNewDTO.Proprietor);
            parameter[64] = new SqlParameter("@MsName", distributorAppointmentNewDTO.MsName);
            parameter[65] = new SqlParameter("@GeneralAddress", distributorAppointmentNewDTO.GeneralAddress);     
            parameter[66] = new SqlParameter("@Operation", "Insert");
            parameter[67] = new SqlParameter("@UserID", distributorAppointmentNewDTO.UserID);
            parameter[68] = new SqlParameter("@ManagerID", distributorAppointmentNewDTO.ManagerID);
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

        public DataSet GetAppoHistoryById(int id)
        {
            DataSet dsDetails = new DataSet();
            string sp_name = "proc_CEMS_Insert_Appointment";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@DistributionID", id);
            parameter[1] = new SqlParameter("@Operation", "History");

            try
            {
                //dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);
                dsDetails = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }

            return dsDetails;
            // throw new NotImplementedException();
        }

        public bool UpdatedistributorAppointment(DistributorAppointmentNewDTO distributorAppointmentNewDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMS_Insert_Appointment";
            SqlParameter[] parameter = new SqlParameter[71];
            parameter[0] = new SqlParameter("@ApplicationName", distributorAppointmentNewDTO.ApplicationName);
            parameter[1] = new SqlParameter("@Address", distributorAppointmentNewDTO.Address);
            parameter[2] = new SqlParameter("@State", distributorAppointmentNewDTO.State);
            parameter[3] = new SqlParameter("@Distinct", distributorAppointmentNewDTO.Distinct);
            parameter[4] = new SqlParameter("@Pincode", distributorAppointmentNewDTO.Pincode);
            parameter[5] = new SqlParameter("@Population", distributorAppointmentNewDTO.Population);
            parameter[6] = new SqlParameter("@CustomerUniverse", distributorAppointmentNewDTO.CustomerUniverse);
            parameter[7] = new SqlParameter("@TelephoneNo", distributorAppointmentNewDTO.TelephoneNo);
            parameter[8] = new SqlParameter("@MoblieNo", distributorAppointmentNewDTO.MoblieNo);
            parameter[9] = new SqlParameter("@OptionId", distributorAppointmentNewDTO.OptionId);
            parameter[10] = new SqlParameter("@ResidentialAddress", distributorAppointmentNewDTO.ResidentialAddress);
            parameter[11] = new SqlParameter("@ShareInFirm", distributorAppointmentNewDTO.ShareInFirm);
            parameter[12] = new SqlParameter("@age", distributorAppointmentNewDTO.Age);
            parameter[13] = new SqlParameter("@Region", distributorAppointmentNewDTO.Region);
            parameter[14] = new SqlParameter("@AreaState", distributorAppointmentNewDTO.AreaState);
            parameter[15] = new SqlParameter("@Town", distributorAppointmentNewDTO.Town);
            parameter[16] = new SqlParameter("@CompanyDepot", distributorAppointmentNewDTO.CompanyDepot);
            parameter[17] = new SqlParameter("@CFALocation", distributorAppointmentNewDTO.CFALocation);
            parameter[18] = new SqlParameter("@DistanceFromDepot", distributorAppointmentNewDTO.DistanceFromDepot);
            parameter[19] = new SqlParameter("@ReasonOFAppointment", distributorAppointmentNewDTO.ReasonOFAppointment);
            parameter[20] = new SqlParameter("@RegiFromExistingDistrEnclosed", distributorAppointmentNewDTO.RegiFromExistingDistrEnclosed);
            parameter[21] = new SqlParameter("@NilClaimCertDistibutor", distributorAppointmentNewDTO.NilClaimCertDistibutor);
            parameter[22] = new SqlParameter("@AdvanceDraft", distributorAppointmentNewDTO.AdvanceDraft);
            parameter[23] = new SqlParameter("@RTGs", distributorAppointmentNewDTO.RTGs);
            parameter[24] = new SqlParameter("@AdvancePDCs", distributorAppointmentNewDTO.AdvancePDCs);
            parameter[25] = new SqlParameter("@RequriedAmount", distributorAppointmentNewDTO.RequriedAmount);
            parameter[26] = new SqlParameter("@AvaliableAmount", distributorAppointmentNewDTO.AvaliableAmount);
            parameter[27] = new SqlParameter("@Amountsource", distributorAppointmentNewDTO.Amountsource);
            parameter[28] = new SqlParameter("@PersonalAmount", distributorAppointmentNewDTO.PersonalAmount);
            parameter[29] = new SqlParameter("@Borrowed", distributorAppointmentNewDTO.Borrowed);
            parameter[30] = new SqlParameter("@OtherSource", distributorAppointmentNewDTO.OtherSource);
            parameter[31] = new SqlParameter("@Comment", distributorAppointmentNewDTO.Comment);
            parameter[32] = new SqlParameter("@NameofBank", distributorAppointmentNewDTO.NameofBank);
            parameter[33] = new SqlParameter("@NameOfAccountHolder", distributorAppointmentNewDTO.NameOfAccountHolder);
            parameter[34] = new SqlParameter("@BankBranch", distributorAppointmentNewDTO.BankBranch);
            parameter[35] = new SqlParameter("@BankAccountNo", distributorAppointmentNewDTO.BankAccountNo);
            parameter[36] = new SqlParameter("@BankTelNo", distributorAppointmentNewDTO.BankTelNo);
            parameter[37] = new SqlParameter("@CreditLimits", distributorAppointmentNewDTO.CreditLimits);
            parameter[38] = new SqlParameter("@ShopOffice", distributorAppointmentNewDTO.ShopOffice);
            parameter[39] = new SqlParameter("@ShopOfficeSqFt", distributorAppointmentNewDTO.ShopOfficeSqFt);
            parameter[40] = new SqlParameter("@Godown", distributorAppointmentNewDTO.Godown);
            parameter[41] = new SqlParameter("@GodownSqFt", distributorAppointmentNewDTO.GodownSqFt);
            parameter[42] = new SqlParameter("@Vehicle", distributorAppointmentNewDTO.Vehicle);
            parameter[43] = new SqlParameter("@Type", distributorAppointmentNewDTO.Type);
            parameter[44] = new SqlParameter("@Number", distributorAppointmentNewDTO.Number);
            parameter[45] = new SqlParameter("@DedicatedSalesman", distributorAppointmentNewDTO.DedicatedSalesman);
            parameter[46] = new SqlParameter("@ExpectedTurnOver", distributorAppointmentNewDTO.ExpectedTurnOver);
            parameter[47] = new SqlParameter("@Value", distributorAppointmentNewDTO.Value);
            parameter[48] = new SqlParameter("@Volume", distributorAppointmentNewDTO.Volume);
            parameter[49] = new SqlParameter("@NameOfCompany", distributorAppointmentNewDTO.NameOfCompany);
            parameter[50] = new SqlParameter("@WhenStarted", distributorAppointmentNewDTO.WhenStarted);
            parameter[51] = new SqlParameter("@TurnOver", distributorAppointmentNewDTO.TurnOver);
            parameter[52] = new SqlParameter("@IsAnyCriminalProsecution", distributorAppointmentNewDTO.IsAnyCriminalProsecution);
            parameter[53] = new SqlParameter("@CriminalProsecutionDetails", distributorAppointmentNewDTO.CriminalProsecutionDetails);
            parameter[54] = new SqlParameter("@LicensesRegistration", distributorAppointmentNewDTO.LicensesRegistration);
            parameter[55] = new SqlParameter("@FSSAICerificate", distributorAppointmentNewDTO.FSSAICerificate);
            parameter[56] = new SqlParameter("@FirmRegiCerificate", distributorAppointmentNewDTO.FirmRegiCerificate);
            parameter[57] = new SqlParameter("@IncomeTaxNo", distributorAppointmentNewDTO.IncomeTaxNo);
            parameter[58] = new SqlParameter("@SalesTaxRegiCerificate", distributorAppointmentNewDTO.SalesTaxRegiCerificate);
            parameter[59] = new SqlParameter("@ShopExtashimentCerificate", distributorAppointmentNewDTO.ShopExtashimentCerificate);
            parameter[60] = new SqlParameter("@Terriotory", distributorAppointmentNewDTO.Terriotory);
            parameter[61] = new SqlParameter("@TTown", distributorAppointmentNewDTO.TTown);
            parameter[62] = new SqlParameter("@Status", distributorAppointmentNewDTO.Status);
            parameter[63] = new SqlParameter("@Proprietor", distributorAppointmentNewDTO.Proprietor);
            parameter[64] = new SqlParameter("@MsName", distributorAppointmentNewDTO.MsName);
            parameter[65] = new SqlParameter("@GeneralAddress", distributorAppointmentNewDTO.GeneralAddress);
            parameter[66] = new SqlParameter("@Operation", "Update");
            parameter[67] = new SqlParameter("UserID", distributorAppointmentNewDTO.UserID);
            parameter[68] = new SqlParameter("@DistributionID", distributorAppointmentNewDTO.DistributionID);
            parameter[69] = new SqlParameter("@MComment", distributorAppointmentNewDTO.MComment);
            parameter[70] = new SqlParameter("@ManagerStatus", distributorAppointmentNewDTO.ManagerStatus);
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

        public DataSet GetManagerID(string UserID)
        {
            DataSet ds = new DataSet();
            string st = "proc_CEMS_Insert_Appointment";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@UserID", UserID);
            parameter[1] = new SqlParameter("@Operation", "GetManagerID");

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(st, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetDistributionID()
        {
            DataSet ds = new DataSet();
            string st = "proc_CEMS_Insert_Appointment";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@Operation", "GetDistributionID");
          
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(st, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public bool Managerupdate(DistributorAppointmentNewDTO distributorAppointmentNewDTO)
        {
            throw new NotImplementedException();
        }

        public bool InsertAppointmenthistory(DistributorAppointmentNewDTO distributorAppointmentNewDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            DataSet ds = new DataSet();
            string sp_name = "proc_CEMS_Insert_Appointment";
            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@DistributionID", distributorAppointmentNewDTO.DistributionID);
            parameter[1] = new SqlParameter("@MComment", distributorAppointmentNewDTO.MComment);
            parameter[2] = new SqlParameter("@ManagerStatus", distributorAppointmentNewDTO.ManagerStatus);
            parameter[3] = new SqlParameter("@UserID", distributorAppointmentNewDTO.UserID);
            parameter[4] = new SqlParameter("@ManagerID", distributorAppointmentNewDTO.ManagerID);
            parameter[5] = new SqlParameter("@Operation", "InsertAppointmenthistory");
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
    }
}
