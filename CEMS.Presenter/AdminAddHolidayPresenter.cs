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
    public class AdminAddHolidayPresenter : IAdminAddHolidayPresenter
    {
        IAdminAddHolidayBusinessComponent adminAddHolidayBusinessComponent = (new Resolver()).ResolverAdminAddHolidayBusinessComponent();

        public DataSet FillDD()
        {
            return adminAddHolidayBusinessComponent.FillDD();
        }

        public bool UpdateHoliday(AdminAddHolidayDTO adminAddHolidayDTO)
        {
            return adminAddHolidayBusinessComponent.UpdateHoliday(adminAddHolidayDTO);
        }

        public bool DeleteHoliday(AdminAddHolidayDTO adminAddHolidayDTO)
        {
            return adminAddHolidayBusinessComponent.DeleteHoliday(adminAddHolidayDTO);
        }

        public bool AddNewHoliday(AdminAddHolidayDTO adminAddHolidayDTO)
        {
            return adminAddHolidayBusinessComponent.AddNewHoliday(adminAddHolidayDTO);
        }

        public DataSet HCalendar()
        {
            return adminAddHolidayBusinessComponent.HCalendar();
        }

        public bool ActivateDeactivate(AdminAddHolidayDTO adminAddHolidayDTO)
        {
            return adminAddHolidayBusinessComponent.ActivateDeactivate(adminAddHolidayDTO);
        }


    }
}
