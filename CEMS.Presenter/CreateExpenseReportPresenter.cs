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
    public class CreateExpenseReportPresenter : ICreateExpenseReportPresenter
    {
        ICreateExpenseReportBusinessComponent createExpenseReportBusinessComponent = (new Resolver()).ResolverCreateExpenseReportBusinessComponent();

        public DataSet FillDD()
        {
            return createExpenseReportBusinessComponent.FillDD();
        }

        public DataSet InsertExpense(CreateExpenseReportDTO createExpenseReportDTO)
        {
            return createExpenseReportBusinessComponent.InsertExpense(createExpenseReportDTO);
        }

        public DataSet FillDDSelectedIndexChanged(CreateExpenseReportDTO createExpenseReportDTO)
        {
            return createExpenseReportBusinessComponent.FillDDSelectedIndexChanged(createExpenseReportDTO);
        }
        public DataSet FillTourType()
        {
            return createExpenseReportBusinessComponent.FillTourType();
        }
        public DataSet FillTransportType()
        {
            return createExpenseReportBusinessComponent.FillTransportType();
        }
        public DataSet FillModeofTransport()
        {
            return createExpenseReportBusinessComponent.FillModeofTransport();
        }
        public DataSet FillLodgingType()
        {
            return createExpenseReportBusinessComponent.FillLodgingType();
        }
        public DataSet SearchLocation(CreateExpenseReportDTO createExpenseReportDTO)
        {
            return createExpenseReportBusinessComponent.SearchLocation(createExpenseReportDTO);
        }
      public  DataSet SearchDesignation(CreateExpenseReportDTO createExpenseReportDTO)
        {
            return createExpenseReportBusinessComponent.SearchDesignation(createExpenseReportDTO);
        }

    }
}
