using CEMS.IDataAccess;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data.SqlClient;

namespace CEMS.DataAccess
{
    public class MRPDataAccess : IMRPDataAccess
    {
        public DataSet GetMRPDetails()
        {
            DataSet ds = new DataSet();
            string CommandString = "Proc_MFPL_FillGridMRP";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        public DataSet GetUnitOfMeasure()
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_getDetails";


            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }
        public int ActivateDeactivate(MRPDTO mrpdtp)
        {
            string sp_name = "proc_CEMSMFPL_ActivateDeactivateMRPmaster";
            int result = 0;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@ID", mrpdtp.ID);
            parameter[1] = new SqlParameter("@IsActive", mrpdtp.status);

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = 1;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public DataSet GetUOM()
        {
            DataSet DatasetName = new DataSet();
            string sp_name = "Proc_CEMSRevamp_UOMDetails";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name);

            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }
        public bool InsertMRP(MRPDTO mrpdtp)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_MFPL_InsertMRPMaster";

            SqlParameter[] parameter = new SqlParameter[7];

            parameter[0] = new SqlParameter("@StateID", mrpdtp.State);
            parameter[1] = new SqlParameter("@ItemID", mrpdtp.MaterialCode);
           // parameter[2] = new SqlParameter("@BaseUOMID", mrpdtp.Description);
            parameter[2] = new SqlParameter("@BaseUOMID", mrpdtp.BaseUOM);
            parameter[3] = new SqlParameter("@MRP", mrpdtp.MRP);
            parameter[4] = new SqlParameter("@Currency", mrpdtp.Currency);
            parameter[5] = new SqlParameter("@StartDate", mrpdtp.StartDate);
            parameter[6] = new SqlParameter("@EndDate", mrpdtp.EndDate);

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

        public DataSet GetStates()
        {
            DataSet ds = new DataSet();

            string CommandString = "select 0 as StateID, 'Select' as State from StateMaster union select StateID,State from StateMaster where IsActive = 1";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet CheckData(MRPDTO mrpdto)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_CheckMRPmasterData";
            SqlParameter[] param = new SqlParameter[3];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@MaterialCodeID", mrpdto.MaterialCode);
            param[1] = new SqlParameter("@StateID", mrpdto.State);
            param[2] = new SqlParameter("@Operation", "CheckRecord");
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

        public int UpdatePriceChangeStatus(string ItemNo, string UserID)
        {
            int result = 0;
            string Query = "Proc_MFPL_UpdateItemPriceChangeStatus";
            SqlParameter[] param = new SqlParameter[3];

            param[0] = new SqlParameter("@ItemNo", ItemNo);
            param[1] = new SqlParameter("@Mode", "MRPChange");
            param[2] = new SqlParameter("@UserId", UserID);
            result = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, Query, param);
            return result;
        }

        public DataSet getSelectedMRPPriceList(string iD)
        {
            DataSet ds = new DataSet();
            string CommandString = @"select MM.ID as [ID],SM.State as [State],IM.ItemNo as [Material],UM.UOMName as [Base UOM],MM.MRP as [MRP],MM.Currency as [Currency],
                                    Convert(varchar,MM.StartDate,106) as [Start Date],Convert(varchar,MM.EndDate,106) as [End Date],MM.IsActive,MM.PreviousMRP as [Previous MRP],Convert(varchar,MM.PreviousStartDate,106) as [P_Start Date],Convert(varchar,MM.PreviousEndDate,106) as [P_End Date] 
                                    from MRPMaster MM
                                    left join ItemMaster IM on IM.ItemID=MM.ItemID
                                    left join UOMMaster UM on UM.UOMId=MM.BaseUOMID
                                    left join StateMaster SM on SM.Region_Code=MM.StateID where MM.Id In(" + iD + ")";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
    }
}
