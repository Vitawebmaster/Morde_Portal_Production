using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IBusinessComponent
{
   public interface IDealerMaster2BusinessComponent
    {
        DataSet GetData();

        DataSet GetIncoterms();

        DataSet InsertDealer(DealerMaster2DTO dealermaster2DTO);

        DataSet GetStateName();
        DataSet GetPriceGroup();
        DataSet FillCity(DealerMaster2DTO dealermaster2DTO);

        DataSet GetCountries();

        int UpdateDealer(DealerMaster2DTO dealermaster2DTO);
        int ActiDeacti(DealerMaster2DTO dealermaster2DTO);

        DataSet GetDealerDetailsById(int id);

    }
}
