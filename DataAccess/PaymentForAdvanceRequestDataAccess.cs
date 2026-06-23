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
    public class PaymentForAdvanceRequestDataAccess
    {
        public DataSet GetMyAdvance()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_PaymentForAdvanceRequest_Finance";
            SqlParameter[] sp_para = new SqlParameter[1];

            sp_para[0] = new SqlParameter("@operation", "ShowGrid");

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

        public int AdvancePayment(PaymentForAdvanceRequestDTO pARDTO)
        {
            int ds = 0;

            string sp_name = "proc_mfpl_PaymentForAdvanceRequest_Finance";
            SqlParameter[] parameter = new SqlParameter[5];


            parameter[0] = new SqlParameter("@paidby", pARDTO.UserId);
            parameter[1] = new SqlParameter("@Adv_Req_Id", pARDTO.RptID);
            parameter[2] = new SqlParameter("@Financial_Status", pARDTO.paidstatus);
            parameter[3] = new SqlParameter("@Financial_Amount", pARDTO.ammountpaid);
            parameter[4] = new SqlParameter("@operation", "payment");
            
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
    }
}
