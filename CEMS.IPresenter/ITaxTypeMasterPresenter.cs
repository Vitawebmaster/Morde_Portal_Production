using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
    public interface ITaxTypeMasterPresenter
    {
        bool ActivateDeactivate(TaxTypeMasterDTO taxTypeMasterDTO);
        DataSet GetSearchTaxTypeDetails(TaxTypeMasterDTO taxTypeMasterDTO);
        bool InsertTaxType(TaxTypeMasterDTO taxTypeMasterDTO);
        DataSet TaxTypeDetails();
        bool UpdateTaxType(TaxTypeMasterDTO taxTypeMasterDTO);
    }
}
