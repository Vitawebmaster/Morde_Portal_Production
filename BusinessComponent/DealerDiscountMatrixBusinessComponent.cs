using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;
using CEMS.IBusinessComponent;
using CEMS.DataAccessResolver;
using CEMS.IDataAccess;

namespace CEMS.BusinessComponent
{
    public class DealerDiscountMatrixBusinessComponent:IDealerDiscountMatrixBusinessComponent
    {

        IDealerDiscountMatrixDataAccess dealerDiscountMatrixDataAccess = (new Resolver()).ResolverDealerDiscountMatrixDataAccess();

        public int ActivateDeactivate(DealerDiscountMatrixDTO dealerDiscountMatrixdto)
        {
            return dealerDiscountMatrixDataAccess.ActivateDeactivate(dealerDiscountMatrixdto);
        }

        public DataSet GetDiscountMatrixDetails(DealerDiscountMatrixDTO dealerDiscountMatrixdto)
        {
            return dealerDiscountMatrixDataAccess.GetDiscountMatrixDetails(dealerDiscountMatrixdto);
        }
        public DataSet InsertDiscount(DealerDiscountMatrixDTO dealerDiscountMatrixdto)
        {
            return dealerDiscountMatrixDataAccess.InsertDiscount(dealerDiscountMatrixdto);
        }

        public DataSet FillDropdown()
        {
            return dealerDiscountMatrixDataAccess.FillDropdown();
        }
        public int UpdateDetails(DealerDiscountMatrixDTO dealerDiscountMatrixdto)
        {
            return dealerDiscountMatrixDataAccess.UpdateDetails(dealerDiscountMatrixdto);
        }
        public DataSet CheckData(DealerDiscountMatrixDTO dealerDiscountMatrixDTO)
        {
            return dealerDiscountMatrixDataAccess.CheckData(dealerDiscountMatrixDTO);
        }

        public DataSet CheckExistingEndDate(DealerDiscountMatrixDTO dealerDiscountMatrixDTO)
        {
            return dealerDiscountMatrixDataAccess.CheckExistingEndDate(dealerDiscountMatrixDTO);
        }

    }
}
