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
    public class BasicPriceBusinessComponent : IBasicPriceBusinessComponent
    {
        IBasicPriceDataAccess basicpriceDataAcces = (new Resolver()).ResolverBasicPriceDataAccess();
       public DataSet GetBasicPriceDetails()
        {
            return basicpriceDataAcces.GetBasicPriceDetails();
        }
       public DataSet GetStates()
       {
           return basicpriceDataAcces.GetStates();
       }
       public bool InsertBasicPrice(BasicPriceDTO basicpricedto)
       {
           return basicpriceDataAcces.InsertBasicPrice(basicpricedto);
       }
       public DataSet GetUnitOfMeasure()
       {
           return basicpriceDataAcces.GetUnitOfMeasure();

       }
       public int ActivateDeactivate(BasicPriceDTO basicpricedto)
       {
           return basicpriceDataAcces.ActivateDeactivate(basicpricedto);
       }

       public DataSet CheckData(BasicPriceDTO basicpricedto)
       {
           return basicpriceDataAcces.CheckData(basicpricedto);
       }

        public DataSet FillCity(BasicPriceDTO basicpricedto)
        {
            return basicpriceDataAcces.FillCity(basicpricedto);
        }
        public DataSet ViewBasicPrice(BasicPriceDTO basicpricedto)
        {
            return basicpriceDataAcces.ViewBasicPrice(basicpricedto);
        }


    }
}
