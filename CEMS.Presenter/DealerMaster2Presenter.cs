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
    public class DealerMaster2Presenter : IDealerMaster2Presenter
    {
        IDealerMaster2BusinessComponent DealerMaster2BusinessComponent = (new Resolver()).ResolverDealerMaster2BusinessComponent();
        public DataSet GetData()
        {
            return DealerMaster2BusinessComponent.GetData();
        }

        public DataSet GetIncoterms()
        {
            return DealerMaster2BusinessComponent.GetIncoterms();
        }

        public DataSet InsertDealer(DealerMaster2DTO dealermaster2DTO)
        {
            return DealerMaster2BusinessComponent.InsertDealer(dealermaster2DTO);
        }
        public DataSet GetStateName()
        {
            return DealerMaster2BusinessComponent.GetStateName();
        }


       public DataSet FillCity(DealerMaster2DTO dealermaster2DTO)
        {
            return DealerMaster2BusinessComponent.FillCity(dealermaster2DTO);
        }


        public DataSet GetCountries()
        {
            return DealerMaster2BusinessComponent.GetCountries();
        }

       public int UpdateDealer(DealerMaster2DTO dealermaster2DTO)
        {
            return DealerMaster2BusinessComponent.UpdateDealer(dealermaster2DTO);
        }

        public int ActiDeacti(DealerMaster2DTO dealermaster2DTO)
        {
            return DealerMaster2BusinessComponent.ActiDeacti(dealermaster2DTO);
        }

        public DataSet GetDealerDetailsById(int id)
        {
            return DealerMaster2BusinessComponent.GetDealerDetailsById(id);
        }

        public DataSet GetPriceGroup()
        {
            return DealerMaster2BusinessComponent.GetPriceGroup();
        }
    }
}
