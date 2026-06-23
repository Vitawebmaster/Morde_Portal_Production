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
    public class UploadSODataAccess : IUploadSODataAccess
    {
        public DataSet UploadSODataToPO(UploadSODTO debitnotedto)
        {

            //SqlParameter[] param1 = new SqlParameter[9];

            //param1[0] = new SqlParameter("@WHID", debitnotedto.WHID);
            //param1[1] = new SqlParameter("@StatusID", debitnotedto.StatusID);
            //param1[2] = new SqlParameter("@ItemID", debitnotedto.PartNumber);
            //param1[3] = new SqlParameter("@SDQty", debitnotedto.Qty);
            //param1[4] = new SqlParameter("@UOMID", debitnotedto.UOMID);
            //param1[5] = new SqlParameter("@RequestDate", debitnotedto.RequestDate);
            //param1[6] = new SqlParameter("@Image", null);
            //param1[7] = new SqlParameter("@DistributoreComment", debitnotedto.DistributoreComment);
            //param1[7] = new SqlParameter("@SampleID", debitnotedto.SampleSDID);
            //param1[8] = new SqlParameter("@Mode", "ItemDTL");


           // DataSet resultppr = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_InsertSampleRequest", param1);
            DataSet resultppr=new DataSet();
            return resultppr;
        }


    }
}
