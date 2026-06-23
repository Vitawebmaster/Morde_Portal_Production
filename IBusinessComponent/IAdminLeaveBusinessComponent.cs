using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IBusinessComponent
{
    public interface IAdminLeaveBusinessComponent
    {
        DataSet FillDataInGrid();

        DataSet CheckData(AdminLeaveDTO adminLeaveDTO);

        bool AddAdminLeave(AdminLeaveDTO adminLeaveDTO);

        bool Update(AdminLeaveDTO adminLeaveDTO);

        bool Delete(AdminLeaveDTO adminLeaveDTO);

        bool ActivateDeactivate(AdminLeaveDTO adminLeaveDTO);
    }
}
