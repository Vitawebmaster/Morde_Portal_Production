using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
   public interface ISampleApprovalBusinessComponent
    {
       DataSet GetSampleGrid(SampleApprovalDTO sampleapprovalDataAccess);

       DataSet SampleApproveReject(SampleApprovalDTO sampleapprovalDataAccess);

        DataSet GetSampleDetailsById(int id);
    }
}
