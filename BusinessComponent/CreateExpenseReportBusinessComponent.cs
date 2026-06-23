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
    public class CreateExpenseReportBusinessComponent : ICreateExpenseReportBusinessComponent
    {
        ICreateExpenseReportDataAccess createExpenseReportDataAccess = (new Resolver()).ResolverCreateExpenseReportDataAccess();
        public DataSet FillDD()
        {
            return createExpenseReportDataAccess.FillDD();
        }

        public DataSet InsertExpense(CreateExpenseReportDTO createExpenseReportDTO)
        {
            return createExpenseReportDataAccess.InsertExpense(createExpenseReportDTO);
        }

        public DataSet FillDDSelectedIndexChanged(CreateExpenseReportDTO createExpenseReportDTO)
        {
            return createExpenseReportDataAccess.FillDDSelectedIndexChanged(createExpenseReportDTO);
        }
        public DataSet FillTourType()
        {
            return createExpenseReportDataAccess.FillTourType();
        }
        public DataSet FillTransportType()
        {
            return createExpenseReportDataAccess.FillTransportType();
        }
        public DataSet FillModeofTransport()
        {
            return createExpenseReportDataAccess.FillModeofTransport();
        }
        public DataSet FillLodgingType()
        {
            return createExpenseReportDataAccess.FillLodgingType();
        }
        public DataSet SearchLocation(CreateExpenseReportDTO createExpenseReportDTO)
        {
            return createExpenseReportDataAccess.SearchLocation(createExpenseReportDTO);
        }
        public DataSet SearchDesignation(CreateExpenseReportDTO createExpenseReportDTO)
        {
            return createExpenseReportDataAccess.SearchDesignation(createExpenseReportDTO);
        }
    }
}
