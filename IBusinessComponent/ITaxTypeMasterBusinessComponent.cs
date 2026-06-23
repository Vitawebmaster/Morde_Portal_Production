using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IBusinessComponent
{
    public interface ITaxTypeMasterBusinessComponent
    {
        DataSet TaxTypeDetails();

        bool InsertTaxType(TaxTypeMasterDTO taxTypeMasterDTO);

        bool UpdateTaxType(TaxTypeMasterDTO taxTypeMasterDTO);

        bool ActivateDeactivate(TaxTypeMasterDTO taxTypeMasterDTO);

        DataSet GetSearchTaxTypeDetails(TaxTypeMasterDTO taxTypeMasterDTO);
    }
}
