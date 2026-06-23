using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
   public interface IClaimsBusinessComponent
    {
        DataSet InsertClaim(ClaimsDTO claimsDTO);

        DataSet GetClaimGrid(ClaimsDTO claimsDTO);

        DataSet FillClaimType();
    }
}
