using CEMS.BusinessComponent.Resolver;
using CEMS.DTO;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.Presenter
{
    public class DiscountMatrixMasterPresenter : IDiscountMatrixMasterPresenter
    {
        IDiscountMatrixMasterBusinessComponent discountmatrixmasterBusinessComponent = (new Resolver()).ResolverDiscountMatrixMasterBusinessComponent();
        public int ActivateDeactivate(DiscountMatrixMasterDTO discountmatrixmasterdto)
        {
            return discountmatrixmasterBusinessComponent.ActivateDeactivate(discountmatrixmasterdto);
        }

        public DataSet GetDiscountMatrixDetails()
        {
            return discountmatrixmasterBusinessComponent.GetDiscountMatrixDetails();
        }
        public DataSet InsertDiscount(DiscountMatrixMasterDTO discountmatrixmasterdto)
        {
            return discountmatrixmasterBusinessComponent.InsertDiscount(discountmatrixmasterdto);
        }

        public DataSet FillDropdown()
        {
            return discountmatrixmasterBusinessComponent.FillDropdown();
        }
        public int UpdateDetails(DiscountMatrixMasterDTO discountmatrixmasterdto)
        {
            return discountmatrixmasterBusinessComponent.UpdateDetails(discountmatrixmasterdto);
        }

        public DataSet CheckData(DiscountMatrixMasterDTO discountmatrixmasterdto)
        {
            return discountmatrixmasterBusinessComponent.CheckData(discountmatrixmasterdto);
        }

        public DataSet CheckExistingEndDate(DiscountMatrixMasterDTO discountmatrixmasterdto)
        {
            return discountmatrixmasterBusinessComponent.CheckExistingEndDate(discountmatrixmasterdto);
        }
    }
}
