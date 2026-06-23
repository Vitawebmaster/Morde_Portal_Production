using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IBusinessComponent
{
   public interface IAdvanceRequestBusinessComponent
    {
        DataSet FillDataGrid();

        DataSet FillDataInDropDown();

        DataSet FillDataInGrid();

        bool InsertAdvanceRequest(AdvanceRequestDTO advanceRequestDTO);

        DataSet FillTourType();

       

        DataSet fillGrid1();
    }
}
