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
    public class TaxTypeMasterBusinessComponent : ITaxTypeMasterBusinessComponent
    {
        ITaxTypeMasterDataAccess taxTypeMasterDataAccessComponent = (new Resolver()).ResolverTaxTypeMasterDataAccess(); 
        public DataSet TaxTypeDetails()
        {
            return taxTypeMasterDataAccessComponent.TaxTypeDetails();
        }   

        public bool InsertTaxType(TaxTypeMasterDTO taxTypeMasterDTO)
        {
            return taxTypeMasterDataAccessComponent.InsertTaxType(taxTypeMasterDTO);
        }

        public bool UpdateTaxType(TaxTypeMasterDTO taxTypeMasterDTO)
        {
            return taxTypeMasterDataAccessComponent.UpdateTaxType(taxTypeMasterDTO);
        }

        public bool ActivateDeactivate(TaxTypeMasterDTO taxTypeMasterDTO)
        {
            return taxTypeMasterDataAccessComponent.ActivateDeactivate(taxTypeMasterDTO);
        }

        public DataSet GetSearchTaxTypeDetails(TaxTypeMasterDTO taxTypeMasterDTO)
        {
            return taxTypeMasterDataAccessComponent.GetSearchTaxTypeDetails(taxTypeMasterDTO);
        }

    }
}
