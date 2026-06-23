using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.Presenter
{
   public class BasicSalesPricePresenter:IBasicSalesPricePresenter
    {
        IBasicSalesPriceBusinessComponent basicSalesPriceBusinessComponent = (new Resolver()).ResolverBasicSalesPriceBusinessComponent();

        public DataSet FillDropDownCity()
        {
            return basicSalesPriceBusinessComponent.FillDropDownCity();
        }

        public DataSet FillDropDownState()
        {
            return basicSalesPriceBusinessComponent.FillDropDownState();
        }

        public bool InsertBasicSalesPrice(BasicSalesPriceDTO basicSalesPriceDTO)
        {
            return basicSalesPriceBusinessComponent.InsertBasicSalesPrice(basicSalesPriceDTO);
        }

        public bool UpdateBasicSalesPrice(BasicSalesPriceDTO basicSalesPriceDTO)
        {
            return basicSalesPriceBusinessComponent.UpdateBasicSalesPrice(basicSalesPriceDTO);
        }

        public DataSet BasicSalesPriceDetails()
        {
            return basicSalesPriceBusinessComponent.BasicSalesPriceDetails();
        }

        public DataSet FillDropDownPriceGroup()
        {
            return basicSalesPriceBusinessComponent.FillDropDownPriceGroup();
        }

        public bool ActivateDeactivate(BasicSalesPriceDTO basicSalesPriceDTO)
        {
            return basicSalesPriceBusinessComponent.ActivateDeactivate(basicSalesPriceDTO);
        }

        public DataSet FillDropDownBaseUOM()
        {
            return basicSalesPriceBusinessComponent.FillDropDownBaseUOM();
        }
    }
}
