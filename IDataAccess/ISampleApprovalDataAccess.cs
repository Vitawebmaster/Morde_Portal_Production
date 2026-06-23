using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.IDataAccess
{
   public interface ISampleApprovalDataAccess
    {
       DataSet GetSampleGrid(SampleApprovalDTO sampleapprovalDataAccess);
        DataSet SampleApproveReject(SampleApprovalDTO sampleapprovalDataAccess);
        DataSet GetSampleDetailsById(int id);
    }
}
