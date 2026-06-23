using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IDataAccess
{
   public interface IAdminAddHolidayDataAccess
    {
        DataSet FillDD();

        bool UpdateHoliday(AdminAddHolidayDTO adminAddHolidayDTO);

        bool DeleteHoliday(AdminAddHolidayDTO adminAddHolidayDTO);

        bool AddNewHoliday(AdminAddHolidayDTO adminAddHolidayDTO);

        DataSet HCalendar();

        bool ActivateDeactivate(AdminAddHolidayDTO adminAddHolidayDTO);
    }
}
