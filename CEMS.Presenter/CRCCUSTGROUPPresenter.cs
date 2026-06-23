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
    public class CRCCUSTGROUPPresenter: ICRCCUSTGROUPPresenter
    {
        ICRCCUSTGROUPBusinessComponent cRCCUSTGROUPBusinessComponent = (new Resolver()).ResolverCRCCUSTGROUPBusinessComponent();
        public bool InsertCRCCustomerGroup(CRCCUSTGROUPDTO cRCCUSTGROUPDTO)
        {
            return cRCCUSTGROUPBusinessComponent.InsertCRCCustomerGroup(cRCCUSTGROUPDTO);
        }
        public DataSet cpccus()
        {
            return cRCCUSTGROUPBusinessComponent.cpccus();
        }
        public bool ActivateDeactivate(CRCCUSTGROUPDTO cRCCUSTGROUPDTO)
        {
            return cRCCUSTGROUPBusinessComponent.ActivateDeactivate(cRCCUSTGROUPDTO);
        }
        public bool Update(CRCCUSTGROUPDTO cRCCUSTGROUPDTO)
        {
            return cRCCUSTGROUPBusinessComponent.Update(cRCCUSTGROUPDTO);
        }

    }
}
