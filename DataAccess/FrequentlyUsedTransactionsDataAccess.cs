using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using CEMS.Utility.DataAccessUtility;
using CEMS.DTO;

namespace CEMS.DataAccess
{
    public class FrequentlyUsedTransactionsDataAccess
    {
        public DataSet getUserData(FrequentlyUsedTransactionsDTO ftdto)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_changepassword_FrequentlyUsedTransactions";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@operation", "ChangePassword");
                sp_para[1] = new SqlParameter("@userid", ftdto.Userid);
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
            catch (Exception)
            {

                throw;
            }
        }

        public DataSet FillFavGrid(FrequentlyUsedTransactionsDTO fTDTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_changepassword_FrequentlyUsedTransactions";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@operation", "FillMenu");
                sp_para[1] = new SqlParameter("@RoleID", fTDTO.Roleid);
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
            catch (Exception)
            {

                throw;
            }
        }

        public DataSet InsertfrequentlyUsedTransaction(FrequentlyUsedTransactionsDTO fTDTO)
        {
            DataSet result = new DataSet();

            string sp_name = "proc_mfpl_changepassword_FrequentlyUsedTransactions";
            SqlParameter[] parameter = new SqlParameter[6];

            parameter[0] = new SqlParameter("@operation", "Insert");
            parameter[1] = new SqlParameter("@RoleAccessRelationid", fTDTO.RoleAccessRelationid);
            parameter[2] = new SqlParameter("@AccessModuleID", fTDTO.AccessModuleID);
            parameter[3] = new SqlParameter("@userid", fTDTO.Userid);
            parameter[4] = new SqlParameter("@RoleID", fTDTO.Roleid);
            parameter[5] = new SqlParameter("@colorcode", fTDTO.colorcode);

            try
            {
                result = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }


            return result;
        }

        public int UpdatePassword(FrequentlyUsedTransactionsDTO fTDTO)
        {
            int result = 0;

            string sp_name = "proc_mfpl_changepassword_FrequentlyUsedTransactions";
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@operation", "Update");
            parameter[1] = new SqlParameter("@password", fTDTO.password);
            parameter[2] = new SqlParameter("@userid", fTDTO.Userid);
          

            try
            {
                result = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }


            return result;
        }

        public DataSet GetFav(FrequentlyUsedTransactionsDTO fTDTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_changepassword_FrequentlyUsedTransactions";
                SqlParameter[] sp_para = new SqlParameter[3];
                sp_para[0] = new SqlParameter("@operation", "Isfav");
                sp_para[1] = new SqlParameter("@userid", fTDTO.Userid);
                sp_para[2] = new SqlParameter("@RoleAccessRelationid", fTDTO.RoleAccessRelationid);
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
            catch (Exception)
            {

                throw;
            }
        }

        public DataSet DeleteFav(FrequentlyUsedTransactionsDTO fTDTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_changepassword_FrequentlyUsedTransactions";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@operation", "Delete");
                sp_para[1] = new SqlParameter("@userid", fTDTO.Userid);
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
            catch (Exception)
            {

                throw;
            }
        }
    }
}
