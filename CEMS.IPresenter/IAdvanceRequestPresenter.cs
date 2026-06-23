using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
   public interface IAdvanceRequestPresenter
    {
        System.Data.DataSet FillDataGrid();

        System.Data.DataSet FillDataInDropDown();

        System.Data.DataSet FillDataInGrid();

        bool InsertAdvanceRequest(AdvanceRequestDTO advanceRequestDTO);

        DataSet FillTourType();

       

        DataSet fillGrid1();
    }
}
