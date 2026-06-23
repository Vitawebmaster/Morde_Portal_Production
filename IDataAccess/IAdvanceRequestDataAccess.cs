using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
   public interface IAdvanceRequestDataAccess
    {
        System.Data.DataSet FillDataGrid();

        System.Data.DataSet FillDataInDropDown();

        System.Data.DataSet FillDataInGrid();

        bool InsertAdvanceRequest(AdvanceRequestDTO advanceRequestDTO);//string Name, string Date, string AdvanceAmmountRequest, string Status, string ReasonforAdvanced, string ddlStatusId

        System.Data.DataSet FillTourType();

      

        System.Data.DataSet fillGrid1();
    }
}
