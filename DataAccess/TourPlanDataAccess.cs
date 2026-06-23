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
   public class TourPlanDataAccess
    {
        public int FillTourplanup(TourPlanDTO tpdto)
        {
            int ds = 0;

            string sp_name = "proc_mfpl_UpdateTourPlan_TourPlan";///////////////// 
            SqlParameter[] parameter = new SqlParameter[10];

            parameter[0] = new SqlParameter("@TourName", tpdto.TourName);
            parameter[1] = new SqlParameter("@Agenda", tpdto.Agenda);
            parameter[2] = new SqlParameter("@Location", tpdto.Location);
            parameter[3] = new SqlParameter("@StartDate", tpdto.StartDate);
            parameter[4] = new SqlParameter("@EndDate", tpdto.EndDate);
        //    parameter[5] = new SqlParameter("@Customerid", 0);
            parameter[5] = new SqlParameter("@UserID", tpdto.UserID);
            parameter[6] = new SqlParameter("@Status", tpdto.status);
            parameter[7] = new SqlParameter("@id", tpdto.HeaderId);
            parameter[8] = new SqlParameter("@state", tpdto.state);
            parameter[9] = new SqlParameter("@city", tpdto.city);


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

        public int FillTourplanDetailsup(TourPlanDTO tpdto)
        {
            int ds = 0;

            string sp_name = "proc_mfpl_UpdateTourPlanDetails_TourPlan";
            SqlParameter[] parameter = new SqlParameter[9];

            parameter[0] = new SqlParameter("@TourNameID", tpdto.HeaderId);
            parameter[1] = new SqlParameter("@Location", tpdto.Location);
            parameter[2] = new SqlParameter("@FromDate", tpdto.fromdate);
            parameter[3] = new SqlParameter("@Todate", tpdto.todate);
            parameter[4] = new SqlParameter("@Customerid", tpdto.Customerid);
            parameter[5] = new SqlParameter("@Agenda", tpdto.gvagenta);
            parameter[6] = new SqlParameter("@StartTime", tpdto.starttime);
            parameter[7] = new SqlParameter("@EndTime", tpdto.endtime);
            parameter[8] = new SqlParameter("@id", tpdto.id);
      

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
        public DataSet FillTourplan(TourPlanDTO tpdto)
        {
            DataSet ds = new DataSet();

            string sp_name = "proc_mfpl_PUTTourPlan_TourPlan";
            SqlParameter[] parameter = new SqlParameter[9];
            
            parameter[0] = new SqlParameter("@TourName", tpdto.TourName);
            parameter[1] = new SqlParameter("@Agenda", tpdto.Agenda);
            parameter[2] = new SqlParameter("@Location", tpdto.Location);
            parameter[3] = new SqlParameter("@StartDate", tpdto.StartDate);
            parameter[4] = new SqlParameter("@EndDate", tpdto.EndDate);
          //  parameter[5] = new SqlParameter("@Customerid", tpdto.Customerid);
            parameter[5] = new SqlParameter("@UserID", tpdto.UserID);
            parameter[6] = new SqlParameter("@Status", tpdto.status);
            parameter[7] = new SqlParameter("@state", tpdto.state);
            parameter[8] = new SqlParameter("@city", tpdto.city);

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

        public DataSet FillTourplanDetails(TourPlanDTO tpdto)
        {
            DataSet ds = new DataSet();

            string sp_name = "proc_mfpl_PUTTourPlanDetails_TourPlan";
            SqlParameter[] parameter = new SqlParameter[10];

            parameter[0] = new SqlParameter("@TourNameID", tpdto.HeaderId);
            parameter[1] = new SqlParameter("@Location", tpdto.Location);
            parameter[2] = new SqlParameter("@FromDate", tpdto.fromdate);
            parameter[3] = new SqlParameter("@Todate", tpdto.todate);
            parameter[4] = new SqlParameter("@Customerid", tpdto.Customerid);
            parameter[5] = new SqlParameter("@Agenda", tpdto.gvagenta);
            parameter[6] = new SqlParameter("@StartTime", tpdto.starttime);
            parameter[7] = new SqlParameter("@EndTime", tpdto.endtime);
            parameter[8] = new SqlParameter("@ChefRequired", tpdto.ChefRequired);
            parameter[9] = new SqlParameter("@ChefId", tpdto.ChefId);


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

        public DataSet FillGridList(TourPlanDTO tpdto)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_ShowGrid_TourNameList";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@userid", tpdto.UserID);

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

        public DataSet AllstateRegion()
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_GetDDlStateandCity_TourPlan";
          

                try
                {
                    ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(),CommandType.StoredProcedure,strQuery);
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

        public DataSet AllChef()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_mfpl_chefDemo";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@operation", "ChefList");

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

        public DataSet AllcityRegion(TourPlanDTO tpdto)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_GetDDlStateandCity_TourPlan";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@RegionCode", tpdto.state);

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
        public List<TourPlanDTO> GetDetailsById(TourPlanDTO tpdto)
        {
            var list = new List<TourPlanDTO>();

            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_EditAndView_TourPlanList";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@id", tpdto.HeaderId);

                try
                {
                    ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);

                    for (int k = 0; k < ds.Tables[0].Rows.Count; k++)
                    {
                        TourPlanDTO obj = new TourPlanDTO();
                      

                        obj.Index = k + 1;
                
                        obj.gvagenta = ds.Tables[0].Rows[k]["gvagenta"].ToString();
                        obj.fromdate = ds.Tables[0].Rows[k]["fromdate"].ToString();
                        obj.starttime = ds.Tables[0].Rows[k]["starttime"].ToString();
                        obj.endtime = ds.Tables[0].Rows[k]["endtime"].ToString();
                        obj.id = ds.Tables[0].Rows[k]["id"].ToString();
                        obj.TourName = ds.Tables[0].Rows[k]["TourName"].ToString();
                        obj.customername = ds.Tables[0].Rows[k]["CustomerName"].ToString();
                        obj.Customer = ds.Tables[0].Rows[k]["CustomerID"].ToString();
                        obj.Agenda = ds.Tables[0].Rows[k]["Agenda"].ToString();
                        obj.StartDate = ds.Tables[0].Rows[k]["StartDate"].ToString();
                        obj.EndDate = ds.Tables[0].Rows[k]["EndDate"].ToString();
                        obj.Location = ds.Tables[0].Rows[k]["Location"].ToString();
                        obj.iddetail = ds.Tables[0].Rows[k]["Index"].ToString();
                        obj.state = ds.Tables[0].Rows[k]["StateId"].ToString();
                        obj.city = ds.Tables[0].Rows[k]["CityCode"].ToString();
                        obj.chefreq_show= ds.Tables[0].Rows[k]["ChefRequiredvalue"].ToString();
                        obj.ChefId_show = ds.Tables[0].Rows[k]["name"].ToString();

                        obj.ChefId = ds.Tables[0].Rows[k]["ChefId"].ToString();
                        obj.ChefRequired = ds.Tables[0].Rows[k]["ChefRequired"].ToString();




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

        public int DeleteLine(TourPlanDTO tpdto)
        {
            int ds = 0;

            string sp_name = "Proc_mfpl_DeactivateApprovedLine_TourPlan";
            SqlParameter[] parameter = new SqlParameter[1];

            parameter[0] = new SqlParameter("@id", tpdto.HeaderId);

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


        public DataSet GetDetailsById1(TourPlanDTO tpdto)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_EditAndViewDetail_TourPlanList";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@id", tpdto.HeaderId);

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

        public DataSet FillChefHeader(TourPlanDTO tpdto)
        {
            DataSet ds = new DataSet();

            string sp_name = "MFPL_put_ChefDemoHeaderData";
            SqlParameter[] parameter = new SqlParameter[4];
            
            parameter[0] = new SqlParameter("@tourHdrId", tpdto.HeaderId);
            parameter[1] = new SqlParameter("@TourDetailId", tpdto.detailid);
            parameter[2] = new SqlParameter("@userid", tpdto.UserID);
            parameter[3] = new SqlParameter("@RequiredChefId", tpdto.ChefId);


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
    }
}
