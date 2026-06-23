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
    public class SEGMENT2Presenter : ISEGMENT2Presenter
    {
        ISEGMENT2BusinessComponent sEGMENT2BusinessComponent = (new Resolver()).ResolverSEGMENT2BusinessComponent();

        public bool INSERTSEGMENT2(SEGMENT2DTO sEGMENT2DTO)
        {
            return sEGMENT2BusinessComponent.INSERTSEGMENT2(sEGMENT2DTO);
        }
        public DataSet cpccus2()
        {
            return sEGMENT2BusinessComponent.cpccus2();
        }
       public bool ActivateDeactivate(SEGMENT2DTO sEGMENT2DTO)
        {
            return sEGMENT2BusinessComponent.ActivateDeactivate(sEGMENT2DTO);
        }
        public bool Update(SEGMENT2DTO sEGMENT2DTO)
        {
            return sEGMENT2BusinessComponent.Update(sEGMENT2DTO);
        }
    }
}