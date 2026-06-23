using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
   public interface IReasonMasterBusinessComponent
    {
        DataSet GetReasonMasterDetails();

        bool InsertReason(ReasonMasterDTO reasonmaster);

        int ActivateDeactivate(ReasonMasterDTO reasonmaster);
        bool UpdateReasonMaster(ReasonMasterDTO reasonmasterDTO);
    }
}
