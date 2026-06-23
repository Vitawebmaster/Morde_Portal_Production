using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
   public interface ICreateExpenseReportPresenter
    {
        DataSet FillDD();

        DataSet InsertExpense(CreateExpenseReportDTO createExpenseReportDTO);

        DataSet FillDDSelectedIndexChanged(CreateExpenseReportDTO createExpenseReportDTO);
        DataSet FillTourType();
        DataSet FillTransportType();
        DataSet FillModeofTransport();
        DataSet FillLodgingType();
        DataSet SearchLocation(CreateExpenseReportDTO createExpenseReportDTO);
        DataSet SearchDesignation(CreateExpenseReportDTO createExpenseReportDTO);
    }
}
