using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.Utility.DataAccessUtility;
using CEMS.DTO;
using System.Data.SqlClient;

namespace CEMS.DataAccess
{
    public class CSTDataAccess : ICSTDataAccess
    {
        public DataSet GetCSTDetails()
        {
            {
                DataSet ds = new DataSet();
                string CommandString = "Proc_MFPL_FillGridCST";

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

        public DataSet GetStates()
        {
            DataSet ds = new DataSet();

            string CommandString = "select Region_Code as [StateID],State from StateMaster where IsActive=1";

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

        public int ActivateDeactivate(CSTDTO csdto)//string ProductID, bool status
        {
            string sp_name = "[proc_CEMSMFPL_ActivateDeactivateCST]";
            int result = 0;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@StateID", csdto.StateID);
            parameter[1] = new SqlParameter("@IsActive", csdto.status);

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

        public DataSet Searchdate(CSTDTO cstdto)
        {
            DataSet dsBalQty = new DataSet();

            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@StateID", cstdto.State);
            param[1] = new SqlParameter("@StartDate", cstdto.StartDate);
            param[2] = new SqlParameter("@EndDate", cstdto.EndDate);
            string SP_Text = "Proc_CEMSMFPL_GetCSTDetails";

            dsBalQty = DBConnection.ExecuteDataSetSPDB(SP_Text, param);

            //StringBuilder sbStr = new StringBuilder();
            //DataSet ds = new DataSet();

            //sbStr.Append("select StockItem.StockID,StockItem.Stock,Convert (varchar,StockItem.PartNumber) as PartNumber,StockItem.Description,StockItem.WareHouseNo,ItemMaster.ItemNo,ItemMaster.ItemPrice,WarehouseMaster.WHName,StockItem.ReceiptQty,UOMMaster.UOMName from StockItem " +
            //             " inner join ItemMaster on StockItem.PartNumber=ItemMaster.ItemID " +
            //             " inner join WarehouseMaster on WarehouseMaster.WHID=StockItem.WareHouseNo " +
            //             " inner join UOMMaster on UOMMaster.UOMID=StockItem.UOM " +
            //             " where");


            //if (StartDate != null && StartDate.Trim() != "")
            //{
            //    sbStr.Append(" ItemMaster.ItemNo= '" + StartDate + "' and");
            //}

            //if (EndDate != null && EndDate.Trim() != "")
            //{
            //    sbStr.Append(" StockItem.Description= '" + EndDate + "' and");
            //}

            //if (sbStr.ToString().EndsWith("where"))
            //{
            //    sbStr = sbStr.Replace("where", "");
            //}
            //string finalStr;
            //if (sbStr.ToString().EndsWith("and"))
            //{
            //    finalStr = RemoveFromEnd(sbStr.ToString(), "and");
            //}
            //else
            //{
            //    finalStr = sbStr.ToString();
            //}
            //try
            //{
            //    ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, finalStr);
            //}

            //catch (Exception)
            //{

            //    throw;
            //}

            return dsBalQty;
        }

        public bool Insertcst(CSTDTO cstdto)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_MFPL_InsertCSTmaster";

            SqlParameter[] parameter = new SqlParameter[6];

            parameter[0] = new SqlParameter("@StateID", cstdto.State);
            parameter[1] = new SqlParameter("@CST", cstdto.CST);
            parameter[2] = new SqlParameter("@CSTWithCForm", cstdto.CSTWithCForm);

            parameter[3] = new SqlParameter("@StartDate", cstdto.StartDate);
            parameter[4] = new SqlParameter("@EndDate", cstdto.EndDate);
            parameter[5] = new SqlParameter("@CSTID", cstdto.CSTID);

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

        public DataSet CheckData(CSTDTO cstdto)
        {
            DataSet ds = new DataSet();
            string strQuery = "Proc_MFPL_CheckCSTmasterData";
            SqlParameter[] param = new SqlParameter[2];
            //param[0] = new SqlParameter("@StartDate", cstdto.StartDate);
            //param[1] = new SqlParameter("@EndDate", cstdto.EndDate);
            param[0] = new SqlParameter("@StateID", cstdto.StateID);
            param[1] = new SqlParameter("@Operation", "CheckRecord");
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

        public bool Update(CSTDTO cstdto)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "Proc_MFPL_CheckCSTmaster";

            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@StateID", cstdto.StateID);
            param[1] = new SqlParameter("@CSTID", cstdto.CSTID);
            param[2] = new SqlParameter("@PreviousDate", cstdto.PreviousDate);
            param[3] = new SqlParameter("@Operation", "UpdatePreviousDate");

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, param);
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
