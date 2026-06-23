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
   public class CMRDataAccess
    {

        public DataSet FillCustomeretails(CMRDTO cmrdTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_GetCustomerDetails_CMR";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@customerid", cmrdTO.customerid);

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

        public DataSet BindLast6Month(CMRDTO cmrdTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_GetLast6Months_Active_CMR";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@customerid", cmrdTO.customerid);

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

        public DataSet FillContactName(CMRDTO cmrdTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_GetContactPerson_CMR";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@customerid", cmrdTO.customerid);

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


        public DataSet FillRegion()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_mfpl_GETState_cmr_customer";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }
            catch
            {

            }
           
            return dsDetails;
        }

        public DataSet FillSupplierName()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "proc_mfpl_GetSupplierNames_CMR";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }
            catch
            {

            }

            return dsDetails;
        }


        public DataSet FillIngridients()
        {
            DataSet dsDetails = new DataSet();

            string strQuery = "PROC_MFPL_FillDropdownIngridients_cmr";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
            }
            catch
            {

            }

            return dsDetails;
        }

        public DataSet FillCMRDetails(CMRDTO cMRDTO)
        {
            DataSet ds = new DataSet();
           
            string sp_name = "proc_MFPL_FillCustomerMeetingReportDetails_CMR";
            SqlParameter[] parameter = new SqlParameter[8];

        
            parameter[0] = new SqlParameter("@CustomerID", cMRDTO.customerid);
            parameter[1] = new SqlParameter("@VisitDate", cMRDTO.VisitDate);
            parameter[2] = new SqlParameter("@MeetingLocation", cMRDTO.MeetingLocation);
            parameter[3] = new SqlParameter("@VisitDetails", cMRDTO.VisitDetails);
            parameter[4] = new SqlParameter("@OtherPoints", cMRDTO.OtherPoints);
            parameter[5] = new SqlParameter("@UserID", cMRDTO.UserID);
            parameter[6] = new SqlParameter("@ContactPerson", cMRDTO.ContactPerson);
            parameter[7] = new SqlParameter("@status", cMRDTO.Status);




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


        public DataSet FillNextMeeting(CMRDTO cMRDTO)
        {
            DataSet ds = new DataSet();

            string sp_name = "proc_MFPL_FillNextNMeeting_CMR";
            SqlParameter[] parameter = new SqlParameter[5];


            parameter[0] = new SqlParameter("@CMRID", cMRDTO.Id);
            parameter[1] = new SqlParameter("@StartDate", cMRDTO.startdate);
            parameter[2] = new SqlParameter("@EndDate", cMRDTO.enddate);
            parameter[3] = new SqlParameter("@CustomerID", cMRDTO.customerid);
            parameter[4] = new SqlParameter("@UserID", cMRDTO.UserID);
           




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


        public DataSet PutContactPerson(CMRDTO cMRDTO)
        {
            DataSet ds = new DataSet();

            string sp_name = "proc_mfpl_Put_ContactPerson_CMR";
            SqlParameter[] parameter = new SqlParameter[4];


            parameter[0] = new SqlParameter("@CustomerID", cMRDTO.customerid);
            parameter[1] = new SqlParameter("@ContactPerson", cMRDTO.ContactPerson);
            parameter[2] = new SqlParameter("@Email", cMRDTO.Email);
            parameter[3] = new SqlParameter("@MobileNo", cMRDTO.MobileNo);
           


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

        public DataSet FillMonthlyConsumption(CMRDTO cMRDTO)
        {
            DataSet ds = new DataSet();

            string sp_name = "proc_MFPL_FillMonthlyConsumptionDATA_CMR";
            SqlParameter[] parameter = new SqlParameter[6];


            parameter[0] = new SqlParameter("@CustomerID", cMRDTO.customerid);
            parameter[1] = new SqlParameter("@Ingrediant", cMRDTO.Ingridiant);
            parameter[2] = new SqlParameter("@Volume", cMRDTO.Volume);
            parameter[3] = new SqlParameter("@Supplier", cMRDTO.Supplier);
            parameter[4] = new SqlParameter("@UserID", cMRDTO.UserID);
            parameter[5] = new SqlParameter("@DealerID", cMRDTO.DealerID);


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

        public int UpdateCMRDetails(CMRDTO cMRDTO)
        {
            int ds = 0;

            string sp_name = "proc_MFPL_UpdateCustomerMeetingReportDetails_CMR";
            SqlParameter[] parameter = new SqlParameter[9];


            //parameter[0] = new SqlParameter("@CustomerID", cMRDTO.customerid);
            //parameter[1] = new SqlParameter("@VisitDate", cMRDTO.Ingridiant);
            //parameter[2] = new SqlParameter("@MeetingLocation", cMRDTO.Volume);
            //parameter[3] = new SqlParameter("@VisitDetails", cMRDTO.Supplier);
            //parameter[4] = new SqlParameter("@OtherPoints", cMRDTO.UserID);
            //parameter[5] = new SqlParameter("@UserID", cMRDTO.DealerID);
            //parameter[6] = new SqlParameter("@ContactPerson", cMRDTO.Id);
            //parameter[7] = new SqlParameter("@status", cMRDTO.Id);
            parameter[0] = new SqlParameter("@CustomerID", cMRDTO.customerid);
            parameter[1] = new SqlParameter("@VisitDate", cMRDTO.VisitDate);
            parameter[2] = new SqlParameter("@MeetingLocation", cMRDTO.MeetingLocation);
            parameter[3] = new SqlParameter("@VisitDetails", cMRDTO.VisitDetails);
            parameter[4] = new SqlParameter("@OtherPoints", cMRDTO.OtherPoints);
            parameter[5] = new SqlParameter("@UserID", cMRDTO.UserID);
            parameter[6] = new SqlParameter("@ContactPerson", cMRDTO.ContactPerson);
            parameter[7] = new SqlParameter("@status", cMRDTO.Status);
            parameter[8] = new SqlParameter("@id", cMRDTO.Id);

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

        public DataSet FillLastmeetings(CMRDTO cmrdTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_PreviousVisits_CMR";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@CustomerID", cmrdTO.customerid);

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

        public DataSet GetDealerid(CMRDTO cmrdTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_MFPL_GetDealerid_CRM";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@customerid", cmrdTO.customerid);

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


        public DataSet FillCustomerPurchaseGrid(CMRDTO cmrdTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_FillGridCMRList_CMR";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@userid", cmrdTO.UserID);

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

        public DataSet GetCMRDetailsById(CMRDTO cmrdTO)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_EditAndView_CMR";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@id", cmrdTO.Id);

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

        public static DataSet BindDetails_PreviousMeetings(int id)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "proc_mfpl_BindPreviousVistiDetails";
                SqlParameter[] sp_para = new SqlParameter[1];
             //   sp_para[0] = new SqlParameter("@customerid", customerid);
                sp_para[0] = new SqlParameter("@id", id);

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
