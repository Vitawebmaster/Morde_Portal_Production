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
//using CEMS.DTO;

namespace CEMS.DataAccess
{
    public class CFormTrackingDataAccess
    {
        //public DataSet CFormTrackingDetails(CFormTrackingDTO cFormTrackingDTO)
        //{
        //    DataSet ds = new DataSet();
        //    // string CommandString = "proc_CEMSRevamp_CFTrackingDetails_Web";
        //    SqlParameter[] sp = new SqlParameter[5];
        //    sp[0] = new SqlParameter("@PONumber", cFormTrackingDTO.PONo);
        //    sp[1] = new SqlParameter("@DealerName", cFormTrackingDTO.DealerName);
        //    sp[2] = new SqlParameter("@FromDate", cFormTrackingDTO.FromDate);
        //    sp[3] = new SqlParameter("@ToDate", cFormTrackingDTO.ToDate);
        //    sp[4] = new SqlParameter("@InvoiceNo", cFormTrackingDTO.InvoiceNumber);

        //    try
        //    {
        //        //ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, CommandString);
        //        ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_CFTrackingDetails_Web", sp);//proc_CEMSRevamp_CFTrackingAllDetails_Web
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    return ds;


        //}
        public DataSet CFormTrackingDetailsGrid(CFormTrackingDTO cFormTrackingDTO)
        {
            DataSet ds = new DataSet();
            string CommandString = "proc_CEMSRevamp_CFTrackingAllDetails_Web";
            SqlParameter[] sp = new SqlParameter[1];

            sp[0] = new SqlParameter("@DealerID", cFormTrackingDTO.DealerID);



            try
            {

                ds = DBConnection.ExecuteDataSetSPDB(CommandString, sp);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet InsertCFTracking(CFormTrackingDTO cFormTrackingDTO)
        {
            SqlParameter[] parameter1 = new SqlParameter[4];
            //  parameter1[0] = new SqlParameter("@PONo", cFormTrackingDTO.PONo);
            parameter1[0] = new SqlParameter("@InvoiceNo", cFormTrackingDTO.InvoiceNumber);
            parameter1[1] = new SqlParameter("@CFNo", cFormTrackingDTO.CFNo);
            parameter1[2] = new SqlParameter("@CFAmount", cFormTrackingDTO.CFAmount);
            parameter1[3] = new SqlParameter("@CFDate", cFormTrackingDTO.CFDate);


            DataSet ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_InsertCFTracking_Web", parameter1);
            return ds;
        }

        //public DataSet RecevieCFormDetails(CFormTrackingDTO cFormTrackingDTO)
        //{
        //    DataSet ds = new DataSet();
        //    // string CommandString = "proc_CEMSRevamp_CFTrackingDetails_Web";
        //    SqlParameter[] sp = new SqlParameter[2];
        //    sp[0] = new SqlParameter("@Status", cFormTrackingDTO.SearchTerm);
        //    //sp[1] = new SqlParameter("@Recieve", "Recieve");
        //    sp[1] = new SqlParameter("@Operation", "CFormStatus");

        //    try
        //    {
        //        ds = DBConnection.ExecuteDataSetSPDB("proc_MFPL_CFTrackingDetailsStatuswise_Web", sp);//proc_CEMSRevamp_CFTrackingAllDetails_Web
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    return ds;
        //}

        //public DataSet OpenCFormDetails(CFormTrackingDTO cFormTrackingDTO)
        //{
        //    DataSet ds = new DataSet();
        //    // string CommandString = "proc_CEMSRevamp_CFTrackingDetails_Web";
        //    SqlParameter[] sp = new SqlParameter[2];
        //    sp[0] = new SqlParameter("@Open", cFormTrackingDTO.SearchTerm);
        //    sp[1] = new SqlParameter("@Operation", "CFormStatus");

        //    try
        //    {
        //        ds = DBConnection.ExecuteDataSetSPDB("proc_MFPL_CFTrackingDetailsStatuswise_Web", sp);//proc_CEMSRevamp_CFTrackingAllDetails_Web
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    return ds;
        //}

        //public DataSet GetUserID(CFormTrackingDTO cFormTrackingDTO)
        //{

        //    DataSet ds = new DataSet();
        //    string strQuery = "[proc_MFPL_DML_GetDealerIDForCFTracking_Web]";
        //    SqlParameter[] param = new SqlParameter[2];
        //    param[0] = new SqlParameter("@DealerName", cFormTrackingDTO.DealerName);
        //    param[1] = new SqlParameter("@Operation", "GetDealerID");

        //    try
        //    {
        //        ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    return ds;
        //}
    }
}
