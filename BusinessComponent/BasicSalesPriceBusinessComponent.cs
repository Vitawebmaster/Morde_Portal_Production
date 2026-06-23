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
   public class BasicSalesPriceBusinessComponent:IBasicSalesPriceBusinessComponent
    {
        IBasicSalesPriceDataAccess basicSalesPriceDataAccess = (new Resolver()).ResolverBasicSalesPriceDataAccess();

        public DataSet FillDropDownCity()
        {
            return basicSalesPriceDataAccess.FillDropDownCity();
        }

        public DataSet FillDropDownState()
        {
            return basicSalesPriceDataAccess.FillDropDownState();
        }

        public bool InsertBasicSalesPrice(BasicSalesPriceDTO basicSalesPriceDTO)
        {
            return basicSalesPriceDataAccess.InsertBasicSalesPrice(basicSalesPriceDTO);
        }

        public bool UpdateBasicSalesPrice(BasicSalesPriceDTO basicSalesPriceDTO)
        {
            return basicSalesPriceDataAccess.UpdateBasicSalesPrice(basicSalesPriceDTO);
        }

        public DataSet BasicSalesPriceDetails()
        {
            return basicSalesPriceDataAccess.BasicSalesPriceDetails();
        }

        public DataSet FillDropDownPriceGroup()
        {
            return basicSalesPriceDataAccess.FillDropDownPriceGroup();
        }

        public bool ActivateDeactivate(BasicSalesPriceDTO basicSalesPriceDTO)
        {
            return basicSalesPriceDataAccess.ActivateDeactivate(basicSalesPriceDTO);
        }

        public DataSet FillDropDownBaseUOM()
        {
            return basicSalesPriceDataAccess.FillDropDownBaseUOM();
        }
    }
}
