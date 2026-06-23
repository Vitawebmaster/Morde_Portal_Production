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
    public class AdminAddHolidayBusinessComponent : IAdminAddHolidayBusinessComponent
    {
        IAdminAddHolidayDataAccess adminAddHolidayDataAccess = (new Resolver()).ResolverAdminAddHolidayDataAccess();
        public DataSet FillDD()
        {
            return adminAddHolidayDataAccess.FillDD();
        }

        public bool UpdateHoliday(AdminAddHolidayDTO adminAddHolidayDTO)
        {
            return adminAddHolidayDataAccess.UpdateHoliday(adminAddHolidayDTO);
        }

        public bool DeleteHoliday(AdminAddHolidayDTO adminAddHolidayDTO)
        {
            return adminAddHolidayDataAccess.DeleteHoliday(adminAddHolidayDTO);
        }

        public bool AddNewHoliday(AdminAddHolidayDTO adminAddHolidayDTO)
        {
            return adminAddHolidayDataAccess.AddNewHoliday(adminAddHolidayDTO);
        }

        public DataSet HCalendar()
        {
            return adminAddHolidayDataAccess.HCalendar();
        }

        public bool ActivateDeactivate(AdminAddHolidayDTO adminAddHolidayDTO)
        {
            return adminAddHolidayDataAccess.ActivateDeactivate(adminAddHolidayDTO);
        }
    }
}
