using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
   public interface IBasicPriceDataAccess
    {
        DataSet GetBasicPriceDetails();

        DataSet GetStates();

        bool InsertBasicPrice(BasicPriceDTO basicpricedto);

        DataSet GetUnitOfMeasure();

        int ActivateDeactivate(BasicPriceDTO basicpricedto);

        DataSet CheckData(BasicPriceDTO basicpricedto);
        DataSet FillCity(BasicPriceDTO basicpricedto);
        DataSet ViewBasicPrice(BasicPriceDTO basicpricedto);
    }
}
