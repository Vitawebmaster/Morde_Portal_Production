using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.Presenter
{
   public class ReasonMasterPresenter:IReasonMasterPresenter
    {
       IReasonMasterBusinessComponent reasonmasterBusinessComponent = (new Resolver()).ResolverReasonMasterBusinessComponent();
      public  DataSet GetReasonMasterDetails()
       {
           return reasonmasterBusinessComponent.GetReasonMasterDetails();
       }
      public bool InsertReason(ReasonMasterDTO reasonmaster)
       {
           return reasonmasterBusinessComponent.InsertReason(reasonmaster);
       }
      public int ActivateDeactivate(ReasonMasterDTO reasonmaster)
      {
          return reasonmasterBusinessComponent.ActivateDeactivate(reasonmaster);
      }

        public bool UpdateReasonMaster(ReasonMasterDTO reasonmasterDTO)
        {
            return reasonmasterBusinessComponent.UpdateReasonMaster(reasonmasterDTO);
        }
    }
}
