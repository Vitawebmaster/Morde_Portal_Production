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
     public class SEGMENTPresenter : ISEGMENTPresenter
    {
        ISEGMENTBusinessComponent sEGMENTBusinessComponent = (new Resolver()).ResolverSEGMENTBusinessComponent();
       
        public bool INSERTSEGMENT(SEGMENTDTO sEGMENTDTO)
        {
            return sEGMENTBusinessComponent.INSERTSEGMENT(sEGMENTDTO);
        }
        public DataSet cpccus1()
        {
            return sEGMENTBusinessComponent.cpccus1();
        }
        public bool ActivateDeactivate(SEGMENTDTO sEGMENTDTO)
        {
            return sEGMENTBusinessComponent.ActivateDeactivate(sEGMENTDTO);
        }
        public bool Update(SEGMENTDTO sEGMENTDTO)
        {
            return sEGMENTBusinessComponent.Update(sEGMENTDTO);
        }
         public DataSet FillDD()
        {
            return sEGMENTBusinessComponent.FillDD();
        }


    }
}
