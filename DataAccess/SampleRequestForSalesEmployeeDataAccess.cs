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
   public class SampleRequestForSalesEmployeeDataAccess
    {

        public DataSet InsertSampleRequestData(SampleRequestForSalesEmployeeDTO srtdto)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_MFPL_DML_SampleRequestDataforSalesRep_Web";
                SqlParameter[] param = new SqlParameter[3];
      
                param[0] = new SqlParameter("@Operation", "InsertData");
                param[1] = new SqlParameter("@ObjectTypeNo", "104");
                param[2] = new SqlParameter("@dealerID", srtdto.DealerID);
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

        public DataSet FillGridViewDistribution()
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_ShowGridSampleRequest_SalesRep";
                SqlParameter[] param = new SqlParameter[1];

                param[0] = new SqlParameter("@Operation", "ShowdistributedSamples");
             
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

        public DataSet FillGridHeader(SampleRequestForSalesEmployeeDTO srdto)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_ShowGridSampleRequest_SalesRep";
                SqlParameter[] param = new SqlParameter[2];

                param[0] = new SqlParameter("@Operation", "SalesRepGrid");
                param[1] = new SqlParameter("@UserId", srdto.userid);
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

        public DataSet GetApprovalOdRejectGrid(int id)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_ShowGridSampleRequest_SalesRep";
                SqlParameter[] param = new SqlParameter[2];

                param[0] = new SqlParameter("@Operation", "approveorrejectform");            
                param[1] = new SqlParameter("@SampleRequestNo", id);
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


        public DataSet GetApprovalOdRejectGrid1(string id)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_ShowGridSampleRequest_SalesRep";
                SqlParameter[] param = new SqlParameter[2];

                param[0] = new SqlParameter("@Operation", "bindapprovedhqqty");
                param[1] = new SqlParameter("@SampleRequestNo", id);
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

        public DataSet InsertSampleRequest(SampleRequestForSalesEmployeeDTO samplerequestdto)
        {
            DataSet resultppr = new DataSet();
            SqlParameter[] param1 = new SqlParameter[16];
            param1[0] = new SqlParameter("@StatusID", samplerequestdto.StatusID);
            param1[1] = new SqlParameter("@ItemID", samplerequestdto.PartNumber);
            param1[2] = new SqlParameter("@WHID", samplerequestdto.WHID);
            param1[3] = new SqlParameter("@NoOfSample", samplerequestdto.NoOfSample);
            param1[4] = new SqlParameter("@UOMID", samplerequestdto.UOMID);
            param1[5] = new SqlParameter("@RequestDate", samplerequestdto.RequestDate);
            param1[6] = new SqlParameter("@DistributoreComment", samplerequestdto.DistributoreComment);
            param1[7] = new SqlParameter("@dealerID", samplerequestdto.DealerID); //        
            param1[8] = new SqlParameter("@Samplesize", samplerequestdto.SampleSize);
            param1[9] = new SqlParameter("@SampleQty", samplerequestdto.SampleQty);
            param1[10] = new SqlParameter("@CustomerName", samplerequestdto.CustomerName);
            param1[11] = new SqlParameter("@BaseUnit", samplerequestdto.BaseUnit);
            param1[12] = new SqlParameter("@SampleReqID", samplerequestdto.SampleRequestID);
            param1[13] = new SqlParameter("@userid", samplerequestdto.userid);//
            param1[14] = new SqlParameter("@IsManufacturer", samplerequestdto.createdby);//            
            param1[15] = new SqlParameter("@Mode", "Created");
            try
            {
                 resultppr = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_InsertSampleRequest_SalesRep", param1);
            }
            catch
            {

            }
                
            return resultppr;
        }

        public int HQActionOnRequest1(SampleRequestForSalesEmployeeDTO samplerequestdto)
        {
            int ds = 0;

            string sp_name = "proc_mfpl_ShowGridSampleRequest_SalesRep";
            SqlParameter[] parameter = new SqlParameter[6];


            parameter[0] = new SqlParameter("@status", samplerequestdto.status);
            parameter[1] = new SqlParameter("@AssignedTo", samplerequestdto.Assignto);
            parameter[2] = new SqlParameter("@FactoryStatus", samplerequestdto.Assigntofactory);
            parameter[3] = new SqlParameter("@SampleRequestID", samplerequestdto.sampID);
            parameter[4] = new SqlParameter("@qtyApprovedByhq", samplerequestdto.QtyAssignedByHq);
            parameter[5] = new SqlParameter("@operation", "HQActionOnRequest");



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

        public DataSet GridToAssignToSelesRep(string commandArgs)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_ShowGridSampleRequest_SalesRep";
                SqlParameter[] param = new SqlParameter[2];

                param[0] = new SqlParameter("@Operation", "GridToAssignToSelesRep");
                param[1] = new SqlParameter("@SampleRequestNo", commandArgs);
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

        /// <summary>
        /// ///////////////////////////////////////////////////////// grid .. list page //////////////////////////////////////////////////////////////////////////////////
        /// </summary>

        public DataSet FillGrid(SampleRequestForSalesEmployeeDTO samplerequestdto,string id)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_ShowGridSampleRequest_SalesRep";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@userid", samplerequestdto.userid);
                sp_para[1] = new SqlParameter("@SampleRequestNo", id);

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

        public DataSet GetSampleUSed(SampleRequestForSalesEmployeeDTO samplerequestdto)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_ShowGridSampleRequest_SalesRep";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@SampleRequestID", samplerequestdto.Headerid);
                sp_para[1]= new SqlParameter("@operation", "GetSampleUSed");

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

        public DataSet GetCount(string text)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_ShowGridSampleRequest_SalesRep";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@operation", "getCount");
                sp_para[1] = new SqlParameter("@SampleReqID", text);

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

        public DataSet FillGrid_Factory(int id)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_ShowGridSampleRequest_SalesRep";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@operation", "Factory");
                sp_para[1] = new SqlParameter("@SampleRequestNo", id);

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

        public DataSet FillGrid_Factory1()
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_ShowGridSampleRequest_SalesRep";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@operation", "FactoryGrid");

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

        public DataSet FillGrid1()
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_ShowGridSampleRequest_SalesRep";

                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@operation", "ShowGrid_hqapproval");

                try
                {
                    ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, sp_para);                  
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

        public DataSet FillGridView(string id)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_ShowGridSampleRequest_SalesRep";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@operation", "view");
                sp_para[1] = new SqlParameter("@SampleRequestID", id);

                try
                {
                    ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, sp_para);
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

        public int HQActionOnRequest(string commandArgs1, SampleRequestForSalesEmployeeDTO samplerequestdto)
        {
            int ds = 0;

            string sp_name = "proc_mfpl_ShowGridSampleRequest_SalesRep";
            SqlParameter[] parameter = new SqlParameter[5];


            parameter[0] = new SqlParameter("@status", samplerequestdto.status);
            parameter[1] = new SqlParameter("@AssignedTo", samplerequestdto.Assignto);
            parameter[2] = new SqlParameter("@FactoryStatus", samplerequestdto.Assigntofactory);
            parameter[3] = new SqlParameter("@SampleRequestID", commandArgs1);           
            parameter[4] = new SqlParameter("@operation", "HQActionOnRequest");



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

        public int AssignBackToSalesTeam(SampleRequestForSalesEmployeeDTO samplerequestdto)
        {
            int ds = 0;

            string sp_name = "proc_mfpl_ShowGridSampleRequest_SalesRep";
            SqlParameter[] parameter = new SqlParameter[4];


            parameter[0] = new SqlParameter("@status", samplerequestdto.status);
            parameter[1] = new SqlParameter("@AssignedTo", samplerequestdto.Assignto);           
            parameter[2] = new SqlParameter("@SampleRequestID", samplerequestdto.sampID);
            parameter[3] = new SqlParameter("@operation", "AssignBackToSalesTeam");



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


        public int FactoryOnRequest(SampleRequestForSalesEmployeeDTO samplerequestdto)
        {
            int ds = 0;

            string sp_name = "proc_mfpl_ShowGridSampleRequest_SalesRep";
            SqlParameter[] parameter = new SqlParameter[6];


            parameter[0] = new SqlParameter("@status", samplerequestdto.status);
            parameter[1] = new SqlParameter("@AssignedTo", samplerequestdto.Assignto);
            parameter[2] = new SqlParameter("@FactoryStatus", samplerequestdto.Assigntofactory);
            parameter[3] = new SqlParameter("@SampleRequestID", samplerequestdto.sampID);
            parameter[4] = new SqlParameter("@operation", "FactoryActiononrequest");
            parameter[5] = new SqlParameter("@QtyApprovedByFactory", samplerequestdto.QtyAssignedByFactory);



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

        public int PutDistributedSample(SampleRequestForSalesEmployeeDTO srtdto)
        {
            try
            {
                int ds = 0;
                string strQuery = "proc_mfpl_ShowGridSampleRequest_SalesRep";
                SqlParameter[] param = new SqlParameter[8];

                param[0] = new SqlParameter("@Operation", "InsertSampleDistributionMaster");
                param[1] = new SqlParameter("@SampleHeaderId", srtdto.Headerid);
                param[2] = new SqlParameter("@SampleDetailId", srtdto.SampleRequestID);
                param[3] = new SqlParameter("@Itemid", srtdto.PartNumber);
                param[4] = new SqlParameter("@CustomerName", srtdto.CustomerName);
                param[5] = new SqlParameter("@SampleQty", srtdto.SampleQty);
                param[6] = new SqlParameter("@BalanceQty", srtdto.NoOfSample);// total remaining sample
                param[7] = new SqlParameter("@CustomerID", srtdto.CustomerID);


                try
                {
                    ds = DBConnection.ExecuteNonQuery(strQuery, param);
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

        public DataSet getitemdescription(string cid)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "Proc_MFPL_GetProducts_samplerequest";
                SqlParameter[] sp_para = new SqlParameter[1];
              
                sp_para[0] = new SqlParameter("@itemno", cid);

                try
                {
                    ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, sp_para);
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
