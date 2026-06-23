using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;


namespace CEMS.IBusinessComponent
{
   public interface IExpMgmntAdminBusinessComponent
    {
        DataSet FillDD();

        DataSet FillDataInControls(ExpMgmntAdminDTO expMgmntAdminDTO);

        bool UpdateExpMgmnt(ExpMgmntAdminDTO expMgmntAdminDTO);

        bool DeleteExpMgmnt(ExpMgmntAdminDTO expMgmntAdminDTO);

        DataSet CheckRecords(ExpMgmntAdminDTO expMgmntAdminDTO);

        bool AddExpMgmnt(ExpMgmntAdminDTO expMgmntAdminDTO);
    }
}
