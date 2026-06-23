using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.Presenter
{
    public class TaxTypeMasterPresenter : ITaxTypeMasterPresenter
    {
        ITaxTypeMasterBusinessComponent taxTypeMasterBusinessComponent = (new Resolver()).ResolveTaxTypeMasterBusinessComponent();
        public DataSet TaxTypeDetails()
        {
            return taxTypeMasterBusinessComponent.TaxTypeDetails();
        }

        public bool InsertTaxType(TaxTypeMasterDTO taxTypeMasterDTO)
        {
            return taxTypeMasterBusinessComponent.InsertTaxType(taxTypeMasterDTO);
        }

        public bool UpdateTaxType(TaxTypeMasterDTO taxTypeMasterDTO)
        {
            return taxTypeMasterBusinessComponent.UpdateTaxType(taxTypeMasterDTO);
        }

        public bool ActivateDeactivate(TaxTypeMasterDTO taxTypeMasterDTO)
        {
            return taxTypeMasterBusinessComponent.ActivateDeactivate(taxTypeMasterDTO);
        }

        public DataSet GetSearchTaxTypeDetails(TaxTypeMasterDTO taxTypeMasterDTO)
        {
            return taxTypeMasterBusinessComponent.GetSearchTaxTypeDetails(taxTypeMasterDTO);
        }
    }
}
