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
    public class AdvanceRequestBusinessComponent : IAdvanceRequestBusinessComponent
    {

        IAdvanceRequestDataAccess advanceRequestDataAccessComponent = (new Resolver()).resolveAdvanceRequestDataAccess(); 
        public DataSet FillDataGrid()
        {
            return advanceRequestDataAccessComponent.FillDataGrid();
        }

        public DataSet FillDataInDropDown()
        {
            return advanceRequestDataAccessComponent.FillDataInDropDown();
        }

        public DataSet FillDataInGrid()
        {
            return advanceRequestDataAccessComponent.FillDataInGrid();
        }

        public bool InsertAdvanceRequest(AdvanceRequestDTO advanceRequestDTO)
        {
            return advanceRequestDataAccessComponent.InsertAdvanceRequest(advanceRequestDTO);
        }
        public DataSet FillTourType()
        {
            return advanceRequestDataAccessComponent.FillTourType();
        }

       public DataSet fillGrid1()
        {
            return advanceRequestDataAccessComponent.fillGrid1();
        }
    }
}
