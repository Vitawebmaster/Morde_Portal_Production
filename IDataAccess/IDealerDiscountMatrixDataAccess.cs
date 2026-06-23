using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
   public interface IDealerDiscountMatrixDataAccess
    {
        int ActivateDeactivate(DealerDiscountMatrixDTO dealerDiscountMatrixdto);

        DataSet GetDiscountMatrixDetails(DealerDiscountMatrixDTO dealerDiscountMatrixdto);

        DataSet InsertDiscount(DealerDiscountMatrixDTO dealerDiscountMatrixdto);

        DataSet FillDropdown();

        int UpdateDetails(DealerDiscountMatrixDTO dealerDiscountMatrixdto);

        DataSet CheckData(DealerDiscountMatrixDTO dealerDiscountMatrixDTO);

        DataSet CheckExistingEndDate(DealerDiscountMatrixDTO dealerDiscountMatrixDTO);
    }
}
