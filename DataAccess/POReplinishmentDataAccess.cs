using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

using CEMS.DTO;
using CEMS.IDataAccess;
using CEMS.Utility.BusinessComponentUtility;
using CEMS.Utility.DataAccessUtility;

namespace CEMS.DataAccess
{
  public class POReplinishmentDataAccess: IPOReplinishmentDataAccess
    {
      public DataSet FillProductGrid()
      {
          DataSet dsDetails = new DataSet();
          return dsDetails;
      }
      public List<POReplinishmentDTO> FillProductGrid1()
      {
          var list = new List<POReplinishmentDTO>();
            DataSet ds = new DataSet();
           //DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[0];
            ds = DBConnection.ExecuteDataSetSPDB("Proc_CEMSRevamp_POItems", parameter);
            for (int k = 0; k < ds.Tables[0].Rows.Count; k++)
            {
                POReplinishmentDTO obj = new POReplinishmentDTO();
                obj.index = k;
                obj.ItemId = ds.Tables[0].Rows[k]["ItemId"].ToString();
                obj.ItemCode = ds.Tables[0].Rows[k]["ItemNo"].ToString();
              //  obj.LeadPoint = ds.Tables[0].Rows[k]["LeadPoint"].ToString();
                obj.LeadTimeInWrk=ds.Tables[0].Rows[k]["LeadTimeInWrk"].ToString();
                obj.MinStock = ds.Tables[0].Rows[k]["MinStock"].ToString();
                obj.NetReq = ds.Tables[0].Rows[k]["NetReq"].ToString();
                obj.OpenPOQty = ds.Tables[0].Rows[k]["OpenPOQty"].ToString();
                obj.OpenSOQty = ds.Tables[0].Rows[k]["OpenSOQty"].ToString();
                obj.ReOrderPoint = ds.Tables[0].Rows[k]["ReOrderPoint"].ToString();
                obj.Stock = ds.Tables[0].Rows[k]["Stock"].ToString();
                obj.UOMID =Convert.ToInt32( ds.Tables[0].Rows[k]["UOMID"].ToString());
                obj.UOMName = ds.Tables[0].Rows[k]["UOMName"].ToString();
                obj.Description = ds.Tables[0].Rows[k]["Description"].ToString();
                list.Add(obj);

            }
            return list;

        }

        public DataSet GetVendorDetails()
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[0];

            dsDetails = DBConnection.ExecuteDataSetSPDB("Proc_VendorAuto", parameter);
            return dsDetails;
        }

        public DataSet FillPODetails()
        {
            DataSet dsDetails = new DataSet();

            SqlParameter[] parameter = new SqlParameter[2];

            dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, "proc_CEMSRevamp_POMaster");
            return dsDetails;
        }

        public DataSet GetReplinishmentCalculation(POReplinishmentDTO pOreplinishmentDTO)
        {
           

            DataSet ds = new DataSet();
            string SP_Text = "Proc_CEMSRevamp_POForMFPL";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@ItemID", pOreplinishmentDTO.ItemId);
            param[1] = new SqlParameter("@DealerID", pOreplinishmentDTO.DealerID);

            ds = DBConnection.ExecuteDataSetSPDB(SP_Text, param);
            return ds;
        }
    }
}
