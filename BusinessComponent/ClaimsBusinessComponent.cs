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
   public class ClaimsBusinessComponent:IClaimsBusinessComponent
    {

       IClaimsDataAccess claimsDataAccess = (new Resolver()).ResolveClaimsDataAccess();
       public DataSet InsertClaim(ClaimsDTO claimsDTO)
        {
            return claimsDataAccess.InsertClaim(claimsDTO);
        }
       public DataSet GetClaimGrid(ClaimsDTO claimsDTO)
       {
           return claimsDataAccess.GetClaimGrid(claimsDTO);
       }

       public DataSet FillClaimType()
       {
           return claimsDataAccess.FillClaimType();
       }
    }
}
