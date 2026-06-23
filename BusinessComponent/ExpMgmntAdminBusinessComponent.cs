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
    public class ExpMgmntAdminBusinessComponent : IExpMgmntAdminBusinessComponent
    {
        IExpMgmntAdminDataAccess expMgmntAdminDataAccess = (new Resolver()).ResolverExpMgmntAdminDataAccess();
        public DataSet FillDD()
        {
            return expMgmntAdminDataAccess.FillDD();
        }

        public DataSet FillDataInControls(ExpMgmntAdminDTO expMgmntAdminDTO)
        {
            return expMgmntAdminDataAccess.FillDataInControls(expMgmntAdminDTO);
        }

        public bool UpdateExpMgmnt(ExpMgmntAdminDTO expMgmntAdminDTO)
        {
            return expMgmntAdminDataAccess.UpdateExpMgmnt(expMgmntAdminDTO);
        }

        public bool DeleteExpMgmnt(ExpMgmntAdminDTO expMgmntAdminDTO)
        {
            return expMgmntAdminDataAccess.DeleteExpMgmnt(expMgmntAdminDTO);
        }
        public DataSet CheckRecords(ExpMgmntAdminDTO expMgmntAdminDTO)
        {
            return expMgmntAdminDataAccess.CheckRecords(expMgmntAdminDTO);
        }
        public bool AddExpMgmnt(ExpMgmntAdminDTO expMgmntAdminDTO)
        {
            return expMgmntAdminDataAccess.AddExpMgmnt(expMgmntAdminDTO);
        }
    }
}
