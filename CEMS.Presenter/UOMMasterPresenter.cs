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
   public class UOMMasterPresenter : IUOMMasterPresenter
    {
        IUOMMasterBusinessComponent uOMMasterBusinessComponent = (new Resolver()).ResolverUOMMasterBusinessComponent();
                                                                                  
       public bool ActivateDeactivate(UOMMasterDTO uOMMasterDTO)
        {
            return uOMMasterBusinessComponent.ActivateDeactivate(uOMMasterDTO);
        }
        public DataSet GetSearchUOMDetails(UOMMasterDTO uOMMasterDTO)
        {
            return uOMMasterBusinessComponent.GetSearchUOMDetails(uOMMasterDTO);
        }
        public bool InsertUOM(UOMMasterDTO uOMMasterDTO)
        {
            return uOMMasterBusinessComponent.InsertUOM(uOMMasterDTO);
        }
        public DataSet UOMDetails()
        {
            return uOMMasterBusinessComponent.UOMDetails();
        }
        public bool UpdateUOM(UOMMasterDTO uOMMasterDTO)
        {
            return uOMMasterBusinessComponent.UpdateUOM(uOMMasterDTO);
        }

    }
}
