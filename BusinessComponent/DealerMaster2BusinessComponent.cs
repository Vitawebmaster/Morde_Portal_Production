using CEMS.DataAccessResolver;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.BusinessComponent
{
    public class DealerMaster2BusinessComponent : IDealerMaster2BusinessComponent
    {
        IDealerMaster2DataAccess DealerMaster2DataAcces = (new Resolver()).ResolverDealerMaster2DataAccess();
        public DataSet GetData()
        {
            return DealerMaster2DataAcces.GetData();
        }

        public DataSet GetIncoterms()
        {
            return DealerMaster2DataAcces.GetIncoterms();
        }
        public DataSet InsertDealer(DealerMaster2DTO dealermaster2DTO)
        {
            return DealerMaster2DataAcces.InsertDealer(dealermaster2DTO);
        }
        public DataSet GetStateName()
        {
            return DealerMaster2DataAcces.GetStateName();
        }

        public DataSet FillCity(DealerMaster2DTO dealermaster2DTO)
        {
            return DealerMaster2DataAcces.FillCity(dealermaster2DTO);
        }


        public DataSet GetCountries()
        {
            return DealerMaster2DataAcces.GetCountries();
        }

        public int UpdateDealer(DealerMaster2DTO dealermaster2DTO)
        {
            return DealerMaster2DataAcces.UpdateDealer(dealermaster2DTO);
        }

        public int ActiDeacti(DealerMaster2DTO dealermaster2DTO)
        {
            return DealerMaster2DataAcces.ActiDeacti(dealermaster2DTO);
        }

        public DataSet GetDealerDetailsById(int id)
        {
            return DealerMaster2DataAcces.GetDealerDetailsById(id);
        }

        public DataSet GetPriceGroup()
        {
            return DealerMaster2DataAcces.GetPriceGroup();
        }

    }
}
