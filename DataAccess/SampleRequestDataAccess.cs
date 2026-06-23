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
    public class SampleRequestDataAccess : ISampleRequestDataAccess
    {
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

        public DataSet getWareHouse(SampleRequestDTO samplerequestdto)
        {
            // throw new NotImplementedException();
            DataSet DatasetName = new DataSet();
            string sp_name = "Proc_CEMSRevamp_getWareHouseForBasedOnDealer";
            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@DealerID", samplerequestdto.DealerID);
            try
            {
                DatasetName = DBConnection.ExecuteDataSetSPDB(sp_name, sp);


            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }
        //public DataSet InsertSampleRequest(SampleRequestDTO samplerequestdto)
        //{
        //    SqlParameter[] param = new SqlParameter[4];
        //    param[0] = new SqlParameter("@StatusID", samplerequestdto.status);
        //    param[1] = new SqlParameter("@ObjectTypeNo", "104");
        //    param[2] = new SqlParameter("@dealerID", samplerequestdto.DealerID);
        //    param[3] = new SqlParameter("@Mode", "Created");
        //    DataSet ds = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_InsertSampleRequest", param);
        //    return ds;
        //}
        public DataSet InsertSampleRequest(SampleRequestDTO samplerequestdto)
        {

            SqlParameter[] param1 = new SqlParameter[13];
            param1[0] = new SqlParameter("@StatusID", samplerequestdto.StatusID);
            param1[1] = new SqlParameter("@ItemID", samplerequestdto.PartNumber);
            param1[2] = new SqlParameter("@WHID", samplerequestdto.WHID);
            param1[3] = new SqlParameter("@NoOfSample", samplerequestdto.NoOfSample);
            param1[4] = new SqlParameter("@UOMID", samplerequestdto.UOMID);
            param1[5] = new SqlParameter("@RequestDate", samplerequestdto.RequestDate);
            param1[6] = new SqlParameter("@DistributoreComment", samplerequestdto.DistributoreComment);
            param1[7] = new SqlParameter("@dealerID", samplerequestdto.DealerID);
            //    param1[8] = new SqlParameter("@ObjectTypeNo", "104");
            param1[8] = new SqlParameter("@Samplesize", samplerequestdto.SampleSize);
            param1[9] = new SqlParameter("@SampleQty", samplerequestdto.SampleQty);
            param1[10] = new SqlParameter("@CustomerName", samplerequestdto.CustomerName);
            param1[11] = new SqlParameter("@BaseUnit", samplerequestdto.BaseUnit);
            param1[12] = new SqlParameter("@Mode", "Created");


            DataSet resultppr = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_InsertSampleRequest", param1);

            return resultppr;
        }
        public DataSet getSampleStockDisposeDispay(SampleRequestDTO samplerequestdto)
        {
            DataSet resultppr = new DataSet();
            string WhereText = "";
            if (samplerequestdto.Designation == "2" || samplerequestdto.Designation == "4" || samplerequestdto.Designation == "7" || samplerequestdto.Designation == "5" || samplerequestdto.Designation == "9" || samplerequestdto.Designation == "14")
            {
                if (WhereText != "")
                {
                    WhereText += " and SampleRequestMaster.DealerId in(" + "select DealerId from dealermaster where SE_OR_SSE=" + samplerequestdto.UserID + " or ASM =" + samplerequestdto.UserID + " or ZSM=" + samplerequestdto.UserID + " or RSM=" + samplerequestdto.UserID + " " + ")";
                }
                else
                {
                    WhereText = " where SampleRequestMaster.DealerId in(" + "select DealerId from dealermaster where SE_OR_SSE=" + samplerequestdto.UserID + " or ASM =" + samplerequestdto.UserID + " or ZSM=" + samplerequestdto.UserID + " or RSM=" + samplerequestdto.UserID + " " + ")";
                }
            }
            //string CommandString = @"select SampleRequestMaster.SampleRequestID,SampleRequestMaster.SampleRequestNo,ItemMaster.Description, SampleRequestMaster.itemID,ItemMaster.ItemNo,ItemMaster.ItemID,
            //                    WarehouseMaster.WHName,SampleRequestMaster.WHID,SampleRequestMaster.SampleQty,UOMMaster.UOMName,
            //                    SampleRequestMaster.UOMID,StatusMaster.StatusName,SampleRequestMaster.NoOfSample,SampleRequestMaster.Samplesize,SampleRequestMaster.BaseUnit,
            //                    CONVERT(varchar,SampleRequestMaster.RequestDate,103) as [RequestDate] , SampleRequestMaster.CustomerName from SampleRequestMaster
            //                    left join ItemMaster on ItemMaster.ItemID=SampleRequestMaster.ItemID
            //                    left join UOMMaster on UOMMaster.UOMID=SampleRequestMaster.UOMID
            //                    left join WarehouseMaster on WarehouseMaster.WHID=SampleRequestMaster.WHID
            //                    left join StatusMaster on StatusMaster.StatusID=SampleRequestMaster.StatusID " +WhereText;

            string CommandString = @"select SampleRequest.SampleRequestNo,ItemMaster.Description,SampleDistributionMaster.CustomerName,SampleDistributionMaster.SampleQty,SampleRequestMaster.BalanceQty 
                                    from SampleDistributionMaster
                                    left join SampleRequest on SampleDistributionMaster.SampleHeaderId = SampleRequest.ID
                                    left join SampleRequestMaster on SampleDistributionMaster.SampleDetailId = SampleRequestMaster.SampleRequestID
                                    left join ItemMaster on ItemMaster.ItemID = SampleDistributionMaster.Itemid";
            //SqlParameter[] param1 = new SqlParameter[1];
            //param1[0] = new SqlParameter("@dealerId", samplerequestdto.DealerID);
            //resultppr = DBConnection.ExecuteDataSetSPDB("CEMS_Revamp_SampleStockDisposeDispay", param1);
            resultppr = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(),CommandType.Text,CommandString);

            return resultppr;
        }

        public DataSet FillGridEditSample(SampleRequestDTO samplerequestdto)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sparam = new SqlParameter[1];
            sparam[0] = new SqlParameter("@SampleRequestMaster", samplerequestdto.sampID);


            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "Proc_CEMS_FillGridEditSample", sparam);

            }
            catch
            { }
            return ds;
        }
        public DataSet getSampleStockDisposeDispayEdit(SampleRequestDTO samplerequestdto)
        {
            DataSet ds = new DataSet();
            SqlParameter[] sp = new SqlParameter[0];
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "CEMS_Revamp_SampleStockDisposeDispay", sp);
            }
            catch { }
            return ds;
        }


        public DataSet InsertSampleRequestData(SampleRequestDTO samplerequestdto)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_MFPL_DML_SampleRequestData_Web";
                SqlParameter[] param = new SqlParameter[3];
                //param[0] = new SqlParameter("@Report_Name", samplerequestdto.SampleRequestDate);
                param[0] = new SqlParameter("@Operation", "InsertData");
                param[1] = new SqlParameter("@ObjectTypeNo", "104");
                param[2] = new SqlParameter("@dealerID", samplerequestdto.DealerID);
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
            catch (Exception)
            {

                throw;
            }
        }

    }
}
