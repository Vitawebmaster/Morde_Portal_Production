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
    public class ChefDemoRequestDataAccess
    {
        public int UpdateDetailsHeader(string demotypeid, string demoTypename,string id)
        {
            int ds = 0;
            string sp_name = "MFPL_FillChefDemoHeader";
            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@DemoTypeId", demotypeid);
            parameter[1] = new SqlParameter("@DemoTypeName", demoTypename);
            parameter[2] = new SqlParameter("@ChefDemoHdrId", id);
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

        //public DataSet bindDetails(int id)
        //{
        //    DataSet ds = new DataSet();
        //    string sp_name = "mfpl_bind_cheddetails_view";
        //    SqlParameter[] parameter = new SqlParameter[1];
        //    parameter[0] = new SqlParameter("@ChefDemoHdrId", id);
        //    try
        //    {
        //        ds = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    return ds;
        //}

        public List<ChefDemoRequestDTO> bindDetails(int id)
        {
            var list = new List<ChefDemoRequestDTO>();

            try
            {
                DataSet ds = new DataSet();
                string strQuery = "mfpl_bind_cheddetails_view";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@ChefDemoHdrId", id);

                try
                {
                    ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);

                    for (int k = 0; k < ds.Tables[0].Rows.Count; k++)
                    {
                        ChefDemoRequestDTO obj = new ChefDemoRequestDTO();


                        obj.Index = k + 1;

                        obj.CustomerName = ds.Tables[0].Rows[k]["CustomerName"].ToString();
                        obj.Date = ds.Tables[0].Rows[k]["DateOfDemo"].ToString();
                        obj.Product = ds.Tables[0].Rows[k]["Description"].ToString();
                        obj.Attendees = ds.Tables[0].Rows[k]["Attendees"].ToString();
                        obj.Applications = ds.Tables[0].Rows[k]["Applications"].ToString();
                        obj.Queries = ds.Tables[0].Rows[k]["CustomerQuery"].ToString();
                        obj.iddetail = ds.Tables[0].Rows[k]["ChefDemoDetailId"].ToString();
                        obj.headerid = ds.Tables[0].Rows[k]["id"].ToString();
                        obj.tourname = ds.Tables[0].Rows[k]["TourName"].ToString();
                        obj.chefname = ds.Tables[0].Rows[k]["name"].ToString();
                        obj.demoname = ds.Tables[0].Rows[k]["DemoTypeName"].ToString();
                        list.Add(obj);

                    }

                }
                catch (Exception)
                {
                    throw;
                }
                return list;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public int UpdateChefApprovalStatus(string approveid, string approvedvalue, string date, string reason, string headerid)
        {
            int ds = 0;
            string sp_name = "mfpl_updatechefapprovalstatus_ChefDemoHeader";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@ChefAprovalStatusid", approveid);
            parameter[1] = new SqlParameter("@ChefApprovalStatus", approvedvalue);
            parameter[2] = new SqlParameter("@RescheduledDate", date);
            parameter[3] = new SqlParameter("@ReasonForReschedule", reason);
            parameter[4] = new SqlParameter("@ChefDemoHdrId", headerid);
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

        public DataSet FillGridList_VIEW(string uID)
        {
            DataSet ds = new DataSet();
            string sp_name = "MFPL_getdataforchef_view";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@userid", uID);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet FillGridListApproval()
        {
            DataSet ds = new DataSet();
            string sp_name = "MFPL_getdataforchefmanager_approval";
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(),CommandType.StoredProcedure,sp_name);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public static DataSet BindDetails(string id)
        {
            DataSet ds = new DataSet();
            string sp_name = "mfpl_getdetails_chefdemoapproval";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ChefDemoHdrId", id);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet FillGridList(string uID)
        {
            DataSet ds = new DataSet();
            string sp_name = "MFPL_ShowGriDChefDemoHeader";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@userid", uID);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetDataItem(int id)
        {
            DataSet ds = new DataSet();
            string sp_name = "MFP_getdata_ChefDemoHeader";
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ChefDemoHdrId", id);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet insertchefdetail(string customername, string date, string product, string attndees, string application, string query,string ChefDemoHdrId)
        {
            DataSet ds = new DataSet();
            string sp_name = "MFPL_InsertDeilal_ChefDemoDetail";
            SqlParameter[] parameter = new SqlParameter[7];
            parameter[0] = new SqlParameter("@CustomerId", customername);
            parameter[1] = new SqlParameter("@DateOfDemo", date);
            parameter[2] = new SqlParameter("@ItemId", product);
            parameter[3] = new SqlParameter("@AttendeesId", attndees);
            parameter[4] = new SqlParameter("@Applications", application);
            parameter[5] = new SqlParameter("@CustomerQuery", query);
            parameter[6] = new SqlParameter("@ChefDemoHdrId", ChefDemoHdrId);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public int rejectrequest(string HeaderId,string Userid)
        {
            int ds = 0;
            string sp_name = "mfpl_RejectChefRequest";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@ChefDemoHdrId", HeaderId );
            parameter[1] = new SqlParameter("@userid", Userid);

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

        public int approverequest(string HeaderId, string Userid)
        {
            int ds = 0;
            string sp_name = "mfpl_approveChefRequest";
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@ChefDemoHdrId", HeaderId);
            parameter[1] = new SqlParameter("@userid", Userid);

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
