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
    public class IncoTermsPresenter : IIncoTermsPresenter

    {
        IIncoTermsBusinessComponent incoTermsBusinessComponent = (new Resolver()).ResolveIncoTermsBusinessComponent();
        public bool Actideacti(IncoTermsDTO incotermsDTO)
        {
            return incoTermsBusinessComponent.Actideacti(incotermsDTO);
        }
        public DataSet GetSearchInco(IncoTermsDTO incotermsDTO)
        {
            return incoTermsBusinessComponent.GetSearchInco(incotermsDTO);
        }
        public DataSet IncoTermsDetails()
        {
            return incoTermsBusinessComponent.IncoTermsDetails();
        }
        public bool InsertInco(IncoTermsDTO incotermsDTO)
        {
            return incoTermsBusinessComponent.InsertInco(incotermsDTO);
        }
        public bool UpdateInco(IncoTermsDTO incotermsDTO)
        {
            return incoTermsBusinessComponent.UpdateInco(incotermsDTO);
        }
    }
}
