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
    public class AdminLeavePresenter : IAdminLeavePresenter
    {
        IAdminLeaveBusinessComponent adminLeaveBusinessComponent = (new Resolver()).ResolverAdminLeaveBusinessComponent();

        public DataSet FillDataInGrid()
        {
            return adminLeaveBusinessComponent.FillDataInGrid();
        }
        public DataSet CheckData(AdminLeaveDTO adminLeaveDTO)
        {
            return adminLeaveBusinessComponent.CheckData(adminLeaveDTO);
        }
        public bool AddAdminLeave(AdminLeaveDTO adminLeaveDTO)
        {
            return adminLeaveBusinessComponent.AddAdminLeave(adminLeaveDTO);
        }


        public bool Update(AdminLeaveDTO adminLeaveDTO)
        {
            return adminLeaveBusinessComponent.Update(adminLeaveDTO);
        }


        public bool Delete(AdminLeaveDTO adminLeaveDTO)
        {
            return adminLeaveBusinessComponent.Delete(adminLeaveDTO);
        }

        public bool ActivateDeactivate(AdminLeaveDTO adminLeaveDTO)
        {
            return adminLeaveBusinessComponent.ActivateDeactivate(adminLeaveDTO);
        }
    }
}
