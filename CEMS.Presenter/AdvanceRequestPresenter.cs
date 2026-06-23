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
   public class AdvanceRequestPresenter : IAdvanceRequestPresenter
    {
       IAdvanceRequestBusinessComponent advanceRequestBusinessComponent = (new Resolver()).ResolveAdvanceRequestBusinessComponent();
        public DataSet FillDataGrid()
        {
            return advanceRequestBusinessComponent.FillDataGrid();
        }

        public DataSet FillDataInDropDown()
        {
            return advanceRequestBusinessComponent.FillDataInDropDown();
        }

        public DataSet FillDataInGrid()
        {
            return advanceRequestBusinessComponent.FillDataInGrid();
        }

        public bool InsertAdvanceRequest(AdvanceRequestDTO advanceRequestDTO)
        {
            return advanceRequestBusinessComponent.InsertAdvanceRequest(advanceRequestDTO);
        }
      public  DataSet FillTourType()
        {
          return advanceRequestBusinessComponent.FillTourType();
        }

      public DataSet fillGrid1()
      {
          return advanceRequestBusinessComponent.fillGrid1();
      }
    }
}
