using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.IDataAccess
{
   public interface IDiscountMatrixMasterDataAccess
    {
        int ActivateDeactivate(DiscountMatrixMasterDTO discountmatrixmasterdto);

        DataSet GetDiscountMatrixDetails();

        DataSet InsertDiscount(DiscountMatrixMasterDTO discountmatrixmasterdto);

        DataSet FillDropdown();

        int UpdateDetails(DiscountMatrixMasterDTO discountmatrixmasterdto);

        DataSet CheckData(DiscountMatrixMasterDTO discountmatrixmasterdto);

        DataSet CheckExistingEndDate(DiscountMatrixMasterDTO discountmatrixmasterdto);
    }
}
