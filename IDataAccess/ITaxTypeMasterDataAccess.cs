using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
    public interface ITaxTypeMasterDataAccess
    {
        System.Data.DataSet TaxTypeDetails();

        bool InsertTaxType(TaxTypeMasterDTO taxTypeMasterDTO);

        bool UpdateTaxType(TaxTypeMasterDTO taxTypeMasterDTO);

        bool ActivateDeactivate(TaxTypeMasterDTO taxTypeMasterDTO);

        System.Data.DataSet GetSearchTaxTypeDetails(TaxTypeMasterDTO taxTypeMasterDTO);
    }
}
