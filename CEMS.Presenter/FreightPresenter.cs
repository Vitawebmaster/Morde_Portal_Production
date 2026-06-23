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
    public class FreightPresenter : IFreightPresenter
    {
        IFreightBusinessComponent freightBusinessComponent = (new Resolver()).ResolverFreightBusinessComponent();
        public DataSet GetFreightDetails()
        {
            return freightBusinessComponent.GetFreightDetails();
        }
        public DataSet GetUnitOfMeasure()
        {
            return freightBusinessComponent.GetUnitOfMeasure();
        }
        public DataSet GetStates()
        {
            return freightBusinessComponent.GetStates();
        }
        public bool InsertFreight(FreightDTO freightdto)
        {
            return freightBusinessComponent.InsertFreight(freightdto);
        }
        public int ActivateDeactivate(FreightDTO freightdto)
        {
            return freightBusinessComponent.ActivateDeactivate(freightdto);
        }
        public DataSet GetDealerName()
        {
            return freightBusinessComponent.GetDealerName();
        }
        public DataSet CheckData(FreightDTO freightdto)
        {
            return freightBusinessComponent.CheckData(freightdto);
        }

        public DataSet FillCity(FreightDTO freightdto)
        {
            return freightBusinessComponent.FillCity(freightdto);
        }

        public DataSet ViewFreight(FreightDTO freightdto)
        {
            return freightBusinessComponent.ViewFreight(freightdto);
        }
    }
}
