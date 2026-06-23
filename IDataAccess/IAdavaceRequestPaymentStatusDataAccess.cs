using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IDataAccess
{
   public interface IAdavaceRequestPaymentStatusDataAccess
    {
        DataSet FillDataGrid();

        DataSet FillDataInDropDown();

        bool UpdateManagerPaymentStatus(AdavaceRequestPaymentStatusDTO adavaceRequestPaymentStatusDTO);
    }
}
