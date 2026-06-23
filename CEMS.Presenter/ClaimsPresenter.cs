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
   public class ClaimsPresenter:IClaimsPresenter
    {
       IClaimsBusinessComponent claimsBusinessComponent = (new Resolver()).ResolverclaimsBusinessComponent();

        public DataSet InsertClaim(ClaimsDTO claimsDTO)
        {
            return claimsBusinessComponent.InsertClaim(claimsDTO);
        }

        public DataSet GetClaimGrid(ClaimsDTO claimsDTO)
        {
            return claimsBusinessComponent.GetClaimGrid(claimsDTO);
        }
        public DataSet FillClaimType()
        {
            return claimsBusinessComponent.FillClaimType();
        }

    }
}
