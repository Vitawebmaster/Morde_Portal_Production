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
   public class IndustryTypeBusinessComponent:IIndustryTypeBusinessComponent
    {
        IIndustryTypeDataAccess industryTypeDataAccess = (new Resolver()).ResolverIndustryTypeDataAccess();

        public DataSet IndustryTypeDetails()
        {
            return industryTypeDataAccess.IndustryTypeDetails();
        }

        public bool InsertIndustryType(IndustryTypeDTO industryTypeDTO)
        {
            return industryTypeDataAccess.InsertIndustryType(industryTypeDTO);
        }

        public bool UpdateIndustryType(IndustryTypeDTO industryTypeDTO)
        {
            return industryTypeDataAccess.UpdateIndustryType(industryTypeDTO);
        }

        public bool ActivateDeactivate(IndustryTypeDTO industryTypeDTO)
        {
            return industryTypeDataAccess.ActivateDeactivate(industryTypeDTO);
        }

    }
}
