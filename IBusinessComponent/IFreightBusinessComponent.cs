using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
   public interface IFreightBusinessComponent
    {
        DataSet GetFreightDetails();

        DataSet GetUnitOfMeasure();

        DataSet GetStates();

        bool InsertFreight(FreightDTO freightdto);

        int ActivateDeactivate(FreightDTO freightdto);

        DataSet GetDealerName();

        DataSet CheckData(FreightDTO freightdto);
        DataSet FillCity(FreightDTO freightdto);
        DataSet ViewFreight(FreightDTO freightdto);
    }
}
