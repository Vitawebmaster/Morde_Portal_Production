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
   public class BasicSalesPriceForCustomersDataAccess
    {
        public DataSet GetCustomerGroup(BasicSalesPriceForCustomersDTO BasicSalesPriceForCustomersDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_fillddl_CustomerGroup";
            SqlParameter[] sp_para = new SqlParameter[1];
          
            sp_para[0] = new SqlParameter("@DealerId", BasicSalesPriceForCustomersDTO.dealerid);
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
        public DataSet GetCustomerDetailsById(BasicSalesPriceForCustomersDTO BasicSalesPriceForCustomersDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_getprice_byid";
            SqlParameter[] sp_para = new SqlParameter[2];

           sp_para[0] = new SqlParameter("@DealerId", BasicSalesPriceForCustomersDTO.dealerid);
            sp_para[1] = new SqlParameter("@CustomerId", BasicSalesPriceForCustomersDTO.Id);
         //  sp_para[2] = new SqlParameter("@itemid", BasicSalesPriceForCustomersDTO.ItemId);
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
        public DataSet GetGrid(BasicSalesPriceForCustomersDTO BasicSalesPriceForCustomersDTO)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_MFPL_BasicSalesPriceForCustomer";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@DealerId", BasicSalesPriceForCustomersDTO.dealerid);
         
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(CommandString, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetGridList(BasicSalesPriceForCustomersDTO BasicSalesPriceForCustomersDTO)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_MFPL_BasicSalesPriceCustomerList";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@DealerId", BasicSalesPriceForCustomersDTO.dealerid);
         
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(CommandString, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet getCustomerNAme(BasicSalesPriceForCustomersDTO BasicSalesPriceForCustomersDTO)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_mfpl_getCustomerNAme";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@customergroupid", BasicSalesPriceForCustomersDTO.Customergroup);

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(CommandString, param);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet InsertBSPForCustomers(BasicSalesPriceForCustomersDTO BasicSalesPriceForCustomersDTO)
        {
            DataSet result = new DataSet();
          
            string sp_name = "proc_MFPL_insertBasicSalesPriceForCustomer";
            SqlParameter[] parameter = new SqlParameter[4];

            parameter[0] = new SqlParameter("@CustomerId", BasicSalesPriceForCustomersDTO.CustomerId);
            parameter[1] = new SqlParameter("@ItemId", BasicSalesPriceForCustomersDTO.ItemId);
            parameter[2] = new SqlParameter("@BasicSalesPrice", BasicSalesPriceForCustomersDTO.BasicPrice);
            parameter[3] = new SqlParameter("@DealerId", BasicSalesPriceForCustomersDTO.dealerid);
           // parameter[4] = new SqlParameter("@CustomerGroupId", BasicSalesPriceForCustomersDTO.Customergroup);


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

        public DataSet GetpriceByCustomer(BasicSalesPriceForCustomersDTO BasicSalesPriceForCustomersDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_getprice";
            SqlParameter[] sp_para = new SqlParameter[3];

            sp_para[0] = new SqlParameter("@DealerId", BasicSalesPriceForCustomersDTO.dealerid);
            sp_para[1] = new SqlParameter("@CustomerId", BasicSalesPriceForCustomersDTO.CustomerId);
            sp_para[2] = new SqlParameter("@itemid", BasicSalesPriceForCustomersDTO.ItemId);
       //     sp_para[3] = new SqlParameter("@customergroupid", BasicSalesPriceForCustomersDTO.Customergroup);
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

        public DataSet RemoveEntry(BasicSalesPriceForCustomersDTO BasicSalesPriceForCustomersDTO)
        {
            DataSet result = new DataSet();

            string sp_name = "proc_mfpl_removeBasicPricePrice";
            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@itemid", BasicSalesPriceForCustomersDTO.ItemId);
            parameter[1] = new SqlParameter("@DealerId", BasicSalesPriceForCustomersDTO.dealerid);
            parameter[2] = new SqlParameter("@customerid", BasicSalesPriceForCustomersDTO.CustomerId);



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
    }
}
