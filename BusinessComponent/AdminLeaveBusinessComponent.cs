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
    public class AdminLeaveBusinessComponent : IAdminLeaveBusinessComponent
    {
        IAdminLeaveDataAccess adminLeaveDataAccess = (new Resolver()).ResolverAdminLeaveDataAccess();
        public DataSet FillDataInGrid()
        {
            return adminLeaveDataAccess.FillDataInGrid();
        }

        public DataSet CheckData(AdminLeaveDTO adminLeaveDTO)
        {
            return adminLeaveDataAccess.CheckData(adminLeaveDTO);
        }

        public bool AddAdminLeave(AdminLeaveDTO adminLeaveDTO)
        {
            return adminLeaveDataAccess.AddAdminLeave(adminLeaveDTO);
        }


       public bool Update(AdminLeaveDTO adminLeaveDTO)
        {
            return adminLeaveDataAccess.Update(adminLeaveDTO);
        }


        public bool Delete(AdminLeaveDTO adminLeaveDTO)
        {
            return adminLeaveDataAccess.Delete(adminLeaveDTO);
        }

        public bool ActivateDeactivate(AdminLeaveDTO adminLeaveDTO)
        {
            return adminLeaveDataAccess.ActivateDeactivate(adminLeaveDTO);
        }
    }
}
