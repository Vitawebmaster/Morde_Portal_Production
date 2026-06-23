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
    public class SOPaymentDataAccess : ISOPaymentDataAccess
    {
        public DataSet SOPaymentDetails(SOPaymentDTO sopaymentdto)
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@DealerID", sopaymentdto.dealerID);
            param[1] = new SqlParameter("@CustomerID", null);
            string CommandString = "pro_CEMS_Revamp_FillSoPaymentGrid";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, param);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        //public DataSet SOPaydetail()
        //{
        //    DataSet ds = new DataSet();
        //    string CommandString = "Proc_CEMSRevamp_Sopaymentdetails";

        //    try
        //    {
        //        ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //    return ds;
        //}

        public DataSet GetPaymentMode()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "proc_CEMSRevamp_ddlPaymentMode_Web";

            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);

            }
            catch (Exception ex)
            {

                throw ex;
            }

            return ds1;
        }


        //public DataSet GetSearch(SOPaymentDTO sopaymentdto)//string searchTearm, string searchType
        //{
        //    DataSet ds = new DataSet();
        //    string CommandString = "proc_CEMSRevamp_SearchPop";
        //    SqlParameter[] param = new SqlParameter[2];
        //    param[0] = new SqlParameter("@searchTearm", sopaymentdto.searchTearm);
        //    param[1] = new SqlParameter("@searchType", sopaymentdto.searchType);

        //    try
        //    {
        //        ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, param);
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //    return ds;
        //}
        public DataSet GetBalnceSOPayment(SOPaymentDTO sopaymentdto)
        {
            DataSet dsBasQty = new DataSet();
            string SP_Text = "Proc_CEMSRevamp_BalnceSOPayment";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@SONumber", sopaymentdto.sono);
            param[1] = new SqlParameter("@BillNo", sopaymentdto.billno);

            dsBasQty = DBConnection.ExecuteDataSetSPDB(SP_Text, param);
            return dsBasQty;
        }

        public bool GetDMLSOPayment(SOPaymentDTO sopaymentdto)
        {
            SqlParameter[] parameter = new SqlParameter[11];
            parameter[0] = new SqlParameter("@customerID", sopaymentdto.cutomerid);
            parameter[1] = new SqlParameter("@sonumber", sopaymentdto.sonumber);
            parameter[2] = new SqlParameter("@status", sopaymentdto.status);
            parameter[3] = new SqlParameter("@billno", sopaymentdto.billno);
            parameter[4] = new SqlParameter("@amount", sopaymentdto.amount);
            parameter[5] = new SqlParameter("@receiveamount", sopaymentdto.receiveamount);
            parameter[6] = new SqlParameter("@paymentmode", sopaymentdto.paymentmod);
            parameter[7] = new SqlParameter("@Instrumentno", sopaymentdto.Instrumentno);
            parameter[8] = new SqlParameter("@date", sopaymentdto.date);
            parameter[9] = new SqlParameter("@BalanceAmount", sopaymentdto.BalanceAmount);
            parameter[10] = new SqlParameter("@DealerID", sopaymentdto.dealerID);


           bool resultso =Convert.ToBoolean(DBConnection.ExecuteNonQuery("proc_CEMSRevamp_DMLSOPayment", parameter));
            return resultso;
        }
        public DataSet GetStatusddl()
        {
            DataSet ds1 = new DataSet();
            string strQuery = "proc_CEMSRevamp_ddlsostatus";

            try
            {

                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);

            }
            catch (Exception ex)
            {

                throw ex;
            }

            return ds1;
        }

        public DataSet GetCustomerPaymentHistory(SOPaymentDTO sopaymentdto)
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@DealerID", sopaymentdto.dealerID);
            param[1] = new SqlParameter("@CustomerID", sopaymentdto.cutomerid);
            string CommandString = "pro_CEMS_Revamp_FillSoPaymentGrid";

            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, CommandString, param);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

    }
}

