using CEMS.DataAccessResolver;
using CEMS.DTO;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.BusinessComponent
{
    public class DiscountMatrixMasterBusinessComponent : IDiscountMatrixMasterBusinessComponent
    {
        IDiscountMatrixMasterDataAccess discountmatrixmasterDataAccess = (new Resolver()).ResolverDiscountMatrixMasterDataAccess();
        public int ActivateDeactivate(DiscountMatrixMasterDTO discountmatrixmasterdto)
        {
            return discountmatrixmasterDataAccess.ActivateDeactivate(discountmatrixmasterdto);
        }

        public DataSet GetDiscountMatrixDetails()
        {
            return discountmatrixmasterDataAccess.GetDiscountMatrixDetails();
        }

         public DataSet InsertDiscount(DiscountMatrixMasterDTO discountmatrixmasterdto)
        {
            return discountmatrixmasterDataAccess.InsertDiscount(discountmatrixmasterdto);
        }

         public DataSet FillDropdown()
         {
             return discountmatrixmasterDataAccess.FillDropdown();
         }
         public int UpdateDetails(DiscountMatrixMasterDTO discountmatrixmasterdto)
         {
             return discountmatrixmasterDataAccess.UpdateDetails(discountmatrixmasterdto);
         }

         public DataSet CheckData(DiscountMatrixMasterDTO discountmatrixmasterdto)
         {
             return discountmatrixmasterDataAccess.CheckData(discountmatrixmasterdto);
         }

        public DataSet CheckExistingEndDate(DiscountMatrixMasterDTO discountmatrixmasterdto)
         {
             return discountmatrixmasterDataAccess.CheckExistingEndDate(discountmatrixmasterdto);
         }
    }
}
