using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;
using CEMS.IPresenter;
using CEMS.IBusinessComponent;
using CEMS.BusinessComponent.Resolver;

namespace CEMS.Presenter
{
    public class DealerDiscountMatrixPresenter : IDealerDiscountMatrixPresenter
    {
        IDealerDiscountMatrixBusinessComponent dealerDiscountMatrixBusinessComponent = (new Resolver()).ResolverDealerDiscountMatrixBusinessComponent();

        public int ActivateDeactivate(DealerDiscountMatrixDTO dealerDiscountMatrixdto)
        {
            return dealerDiscountMatrixBusinessComponent.ActivateDeactivate(dealerDiscountMatrixdto);
        }

        public DataSet GetDiscountMatrixDetails(DealerDiscountMatrixDTO dealerDiscountMatrixdto)
        {
            return dealerDiscountMatrixBusinessComponent.GetDiscountMatrixDetails(dealerDiscountMatrixdto);
        }
        public DataSet InsertDiscount(DealerDiscountMatrixDTO dealerDiscountMatrixdto)
        {
            return dealerDiscountMatrixBusinessComponent.InsertDiscount(dealerDiscountMatrixdto);
        }

        public DataSet FillDropdown()
        {
            return dealerDiscountMatrixBusinessComponent.FillDropdown();
        }
        public int UpdateDetails(DealerDiscountMatrixDTO dealerDiscountMatrixdto)
        {
            return dealerDiscountMatrixBusinessComponent.UpdateDetails(dealerDiscountMatrixdto);
        }

        public DataSet CheckData(DealerDiscountMatrixDTO dealerDiscountMatrixDTO)
        {
            return dealerDiscountMatrixBusinessComponent.CheckData(dealerDiscountMatrixDTO);
        }
        public DataSet CheckExistingEndDate(DealerDiscountMatrixDTO dealerDiscountMatrixDTO)
        {
            return dealerDiscountMatrixBusinessComponent.CheckExistingEndDate(dealerDiscountMatrixDTO);
        }
    }
}
