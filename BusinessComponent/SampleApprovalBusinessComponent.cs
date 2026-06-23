using CEMS.DataAccessResolver;
using CEMS.DTO;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.BusinessComponent
{
    public class SampleApprovalBusinessComponent : ISampleApprovalBusinessComponent
    {
        ISampleApprovalDataAccess sampleApprovalDataAccess = (new Resolver()).ResolversampleApprovalDataAccess();
        public DataSet GetSampleGrid(SampleApprovalDTO sampleapprovalDataAccess)
        {
            return sampleApprovalDataAccess.GetSampleGrid(sampleapprovalDataAccess);
        }
        public DataSet SampleApproveReject(SampleApprovalDTO sampleapprovalDataAccess)
        {
            return sampleApprovalDataAccess.SampleApproveReject(sampleapprovalDataAccess);
        }

        public DataSet GetSampleDetailsById(int id)
        {
            return sampleApprovalDataAccess.GetSampleDetailsById(id);
        }
    }
}
