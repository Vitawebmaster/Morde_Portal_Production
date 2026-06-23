using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
   public interface IAdminAddHolidayPresenter
    {
        DataSet FillDD();

        bool UpdateHoliday(AdminAddHolidayDTO adminAddHolidayDTO);

        bool DeleteHoliday(AdminAddHolidayDTO adminAddHolidayDTO);

        bool AddNewHoliday(AdminAddHolidayDTO adminAddHolidayDTO);

        DataSet HCalendar();

        bool ActivateDeactivate(AdminAddHolidayDTO adminAddHolidayDTO);
    }
}
