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
   public class IndustryTypePresenter:IIndustryTypePresenter
    {
        IIndustryTypeBusinessComponent industryTypeBusinessComponent = (new Resolver()).ResolverIndustryTypeBusinessComponent();

        public DataSet IndustryTypeDetails()
        {
            return industryTypeBusinessComponent.IndustryTypeDetails();
        }

        public bool InsertIndustryType(IndustryTypeDTO industryTypeDTO)
        {
            return industryTypeBusinessComponent.InsertIndustryType(industryTypeDTO);
        }

        public bool UpdateIndustryType(IndustryTypeDTO industryTypeDTO)
        {
            return industryTypeBusinessComponent.UpdateIndustryType(industryTypeDTO);
        }

        public bool ActivateDeactivate(IndustryTypeDTO industryTypeDTO)
        {
            return industryTypeBusinessComponent.ActivateDeactivate(industryTypeDTO);
        }
    }
}
