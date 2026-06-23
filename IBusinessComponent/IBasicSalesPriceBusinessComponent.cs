using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
    public interface IBasicSalesPriceBusinessComponent
    {
        DataSet FillDropDownCity();
        DataSet FillDropDownState();
        bool InsertBasicSalesPrice(BasicSalesPriceDTO basicSalesPriceDTO);
        bool UpdateBasicSalesPrice(BasicSalesPriceDTO basicSalesPriceDTO);
        DataSet BasicSalesPriceDetails();
        DataSet FillDropDownPriceGroup();
        bool ActivateDeactivate(BasicSalesPriceDTO basicSalesPriceDTO);
        DataSet FillDropDownBaseUOM();
    }
}
