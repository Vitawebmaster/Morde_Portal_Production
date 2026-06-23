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
    public class BasicPricePresenter : IBasicPricePresenter
    {
        IBasicPriceBusinessComponent basicpriceBusinessComponent = (new Resolver()).ResolverBasicPriceBusinessComponent();
        public DataSet GetBasicPriceDetails()
        {
            return basicpriceBusinessComponent.GetBasicPriceDetails();
        }
        public DataSet GetStates()
        {
            return basicpriceBusinessComponent.GetStates();
        }
        public bool InsertBasicPrice(BasicPriceDTO basicpricedto)
        {
            return basicpriceBusinessComponent.InsertBasicPrice(basicpricedto);

        }
        public DataSet GetUnitOfMeasure()
        {
            return basicpriceBusinessComponent.GetUnitOfMeasure();

        }
        public int ActivateDeactivate(BasicPriceDTO basicpricedto)
        {
            return basicpriceBusinessComponent.ActivateDeactivate(basicpricedto);
        }

        public DataSet CheckData(BasicPriceDTO basicpricedto)
        {
            return basicpriceBusinessComponent.CheckData(basicpricedto);
        }

        public DataSet FillCity(BasicPriceDTO basicpricedto)
        {
            return basicpriceBusinessComponent.FillCity(basicpricedto);
        }

        public DataSet ViewBasicPrice(BasicPriceDTO basicpricedto)
        {
            return basicpriceBusinessComponent.ViewBasicPrice(basicpricedto);
        }
    }
}
