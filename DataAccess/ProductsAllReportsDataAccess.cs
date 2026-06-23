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
   public class ProductsAllReportsDataAccess
    {
        public DataSet GetPoStatus()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_AllReportProgucts";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "Status");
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
        public DataSet FillDDUser(string UserID)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_AllReportusername";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@ManagerID", UserID);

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
        public DataSet Filldistrubutor()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_AllReport";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "Distrubutor");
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

        public DataSet FillDesignation(ProductsAllReportsDTO allReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_designation_allreports";//proc_MFPL_DML_AllReport
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@designationid", allReportDTO.desinationId);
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

        public DataSet FillDropdown()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_MFPLAllReportusernameProducts";

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);

            return dsDetails;
        }

        public DataSet FillCity(string StateRegionCode)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_AllReportProgucts";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@RegionCode", StateRegionCode);
            param[1] = new SqlParameter("@Operation", "FillCity");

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

        public DataSet GetStateName()

        {
            DataSet ds1 = new DataSet();
            string strQuery = "select 0 as Region_Code, 'Select' as State from StateMaster union select Region_Code,State from StateMaster where  IsActive=1 and Region_Code !=99"; //// order by Region_Code ace";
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


        public DataSet FillName(ProductsAllReportsDTO allReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_AllReportProgucts";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Operation", "EmployeeName");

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
        public  DataSet DesignationBind(ProductsAllReportsDTO allReportDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_designation_allreports";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@designationid", allReportDTO.desinationId);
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

        public DataSet sostatusbind()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_AllReportProgucts";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "SoStatus");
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
     
        public DataSet FillDDEmployee(string DesignationID)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_MFPL_DML_AllReport";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@DesignationID", DesignationID);
            sp_para[1] = new SqlParameter("@Operation", "Employee");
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
