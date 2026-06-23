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
    public class ExpMgmntAdminPresenter : IExpMgmntAdminPresenter
    {

        IExpMgmntAdminBusinessComponent expMgmntAdminBusinessComponent = (new Resolver()).ResolverExpMgmntAdminBusinessComponent();
        public DataSet FillDD()
        {
            return expMgmntAdminBusinessComponent.FillDD();
        }
        public DataSet FillDataInControls(ExpMgmntAdminDTO expMgmntAdminDTO)
        {
            return expMgmntAdminBusinessComponent.FillDataInControls(expMgmntAdminDTO);
        }

        public bool UpdateExpMgmnt(ExpMgmntAdminDTO expMgmntAdminDTO)
        {
            return expMgmntAdminBusinessComponent.UpdateExpMgmnt(expMgmntAdminDTO);
        }
        public bool DeleteExpMgmnt(ExpMgmntAdminDTO expMgmntAdminDTO)
        {
            return expMgmntAdminBusinessComponent.DeleteExpMgmnt(expMgmntAdminDTO);
        }

        public DataSet CheckRecords(ExpMgmntAdminDTO expMgmntAdminDTO)
        {
            return expMgmntAdminBusinessComponent.CheckRecords(expMgmntAdminDTO);
        }

        public bool AddExpMgmnt(ExpMgmntAdminDTO expMgmntAdminDTO)
        {
            return expMgmntAdminBusinessComponent.AddExpMgmnt(expMgmntAdminDTO);
        }
    }
}
