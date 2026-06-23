using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
    public interface IExpMgmntAdminPresenter
    {
        DataSet FillDD();

        DataSet FillDataInControls(ExpMgmntAdminDTO expMgmntAdminDTO);

        bool UpdateExpMgmnt(ExpMgmntAdminDTO expMgmntAdminDTO);

        bool DeleteExpMgmnt(ExpMgmntAdminDTO expMgmntAdminDTO);

        DataSet CheckRecords(ExpMgmntAdminDTO expMgmntAdminDTO);

        bool AddExpMgmnt(ExpMgmntAdminDTO expMgmntAdminDTO);
    }
}
