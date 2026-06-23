using CEMS.DataAccessResolver;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.BusinessComponent
{
   public class ReasonMasterBusinessComponent:IReasonMasterBusinessComponent
    {
        IReasonMasterDataAccess reasonmasterdataaccess = (new Resolver()).ResolverReasonMasterDataAccess();
       public  DataSet GetReasonMasterDetails()
        {
            return reasonmasterdataaccess.GetReasonMasterDetails();
        }
      public bool InsertReason(ReasonMasterDTO reasonmaster)
        {
            return reasonmasterdataaccess.InsertReason(reasonmaster);
        }
      public int ActivateDeactivate(ReasonMasterDTO reasonmaster)
      {
          return reasonmasterdataaccess.ActivateDeactivate(reasonmaster);
      }
        public bool UpdateReasonMaster(ReasonMasterDTO reasonmasterDTO)
        {
            return reasonmasterdataaccess.UpdateReasonMaster(reasonmasterDTO);
        }
    }
}
