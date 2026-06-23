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
    public class IncoTermsBusinessComponent : IIncoTermsBusinessComponent
    {
        IIncoTermsDataAccess incoTermsDataAccessComponent = (new Resolver()).ResolveIncoTermsDataAccess();

        public bool Actideacti(IncoTermsDTO incotermsDTO)
        {
            return incoTermsDataAccessComponent.Actideacti(incotermsDTO);
        }
        public DataSet GetSearchInco(IncoTermsDTO incotermsDTO)
        {
            return incoTermsDataAccessComponent.GetSearchInco(incotermsDTO);
        }
        public DataSet IncoTermsDetails()
        {
            return incoTermsDataAccessComponent.IncoTermsDetails();
        }
        public bool InsertInco(IncoTermsDTO incotermsDTO)
        {
            return incoTermsDataAccessComponent.InsertInco(incotermsDTO);
        }
        public bool UpdateInco(IncoTermsDTO incotermsDTO)
        {
            return incoTermsDataAccessComponent.UpdateInco(incotermsDTO);
                
        }
    }

}
