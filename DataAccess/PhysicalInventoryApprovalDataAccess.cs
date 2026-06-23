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
    public class PhysicalInventoryApprovalDataAccess : IPhysicalInventoryApprovalDataAccess
    {
        public DataSet GetPIDetailsNo(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)
        {
            DataSet ds = new DataSet();

            // string CommandString = "select distinct PIDetails.PIID,PIHDR.PINo,PIDetails.Status from PIDetails inner join PIHDR on PIHDR.PIID=PIDetails.PIID";
            SqlParameter[] spname = new SqlParameter[1];
            spname[0] = new SqlParameter("@userid", physicalinventoryapprovaldto.UserID);
            try
            {
                // ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
                ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetCreatedStatusPINOApprove", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        public DataSet GETMAP(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)
        {
            DataSet ds = new DataSet();

            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@PartNumber", physicalinventoryapprovaldto.Itemid);
            parameter[1] = new SqlParameter("@WarehouseNo", physicalinventoryapprovaldto.WHID);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMSMFPL_MAPPI", parameter);
            }



            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public DataSet GetSearchPIApprove(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)//string searchTearm
        {
            DataSet ds = new DataSet();
            string CommandString = "CEMS_Revamp_SearchPIApprove";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@PINO", physicalinventoryapprovaldto.searchTearm);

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

        public DataSet ApprovePIHDR(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)
        {
            SqlParameter[] parameter1 = new SqlParameter[3];
            parameter1[0] = new SqlParameter("@Piid", physicalinventoryapprovaldto.Piid);
            parameter1[1] = new SqlParameter("@Status", "3");
            parameter1[2] = new SqlParameter("@Approveby", physicalinventoryapprovaldto.approveby);


            DataSet ds1 = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_ApprovePIHDR", parameter1);

            return ds1;
        }

        public DataSet ApprovePIDetails(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)
        {
            SqlParameter[] parameter = new SqlParameter[9];
            parameter[0] = new SqlParameter("@Piid", physicalinventoryapprovaldto.Piid);
            parameter[1] = new SqlParameter("@Approveby", physicalinventoryapprovaldto.approveby);
            parameter[2] = new SqlParameter("@Status", "3");
            parameter[3] = new SqlParameter("@Itemid", physicalinventoryapprovaldto.Itemid);
            parameter[4] = new SqlParameter("@Stock", physicalinventoryapprovaldto.stock);
            parameter[5] = new SqlParameter("@WHID", physicalinventoryapprovaldto.WHID);
            parameter[6] = new SqlParameter("@DealerID", physicalinventoryapprovaldto.DealerID);
            parameter[7] = new SqlParameter("@UOM", physicalinventoryapprovaldto.UOMID);
            parameter[8] = new SqlParameter("@description", physicalinventoryapprovaldto.Description);

            DataSet ds = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_ApprovePIDetails", parameter);
            return ds;
        }

        public int ActivateDeactivate(PhysicalInventoryApprovalDTO physicalinventoryapprovaldto)//string ProductID, bool status
        {
            string sp_name = "Proc_MFPL_Activate_DeactivateItem_PI";
            int result = 0;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@ItemID", physicalinventoryapprovaldto.ItemID);
            parameter[1] = new SqlParameter("@IsStockActivate", physicalinventoryapprovaldto.StatusItem);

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


        public DataSet ViewTransactionPIDocument(int ID)
        {
            DataSet ds = new DataSet();
            string CommandString = "Proc_ViewTransactionPIDocument";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@PIID", ID);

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
