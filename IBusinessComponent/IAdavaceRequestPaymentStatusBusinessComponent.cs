using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IBusinessComponent
{
   public interface IAdavaceRequestPaymentStatusBusinessComponent
    {
        DataSet FillDataGrid();

        DataSet FillDataInDropDown();

        bool UpdateManagerPaymentStatus(AdavaceRequestPaymentStatusDTO adavaceRequestPaymentStatusDTO);
    }
}
