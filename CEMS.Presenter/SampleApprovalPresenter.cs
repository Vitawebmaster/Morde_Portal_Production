using CEMS.BusinessComponent.Resolver;
using CEMS.DTO;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.Presenter
{
    public class SampleApprovalPresenter : ISampleApprovalPresenter
    {
        ISampleApprovalBusinessComponent sampleApprovalPresenter = (new Resolver()).ResolveISampleApprovalBusinessComponent();
        public DataSet GetSampleGrid(SampleApprovalDTO sampleapprovalDataAccess)
        {
            return sampleApprovalPresenter.GetSampleGrid(sampleapprovalDataAccess);
        }
        public DataSet SampleApproveReject(SampleApprovalDTO sampleapprovalDataAccess)
        {
            return sampleApprovalPresenter.SampleApproveReject(sampleapprovalDataAccess);
        }

        public DataSet GetSampleDetailsById(int id)
        {
          return sampleApprovalPresenter.GetSampleDetailsById(id);
        }

    }
}
