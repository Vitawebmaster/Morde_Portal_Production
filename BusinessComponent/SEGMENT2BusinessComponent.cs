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
   public class SEGMENT2BusinessComponent:ISEGMENT2BusinessComponent
    {
        ISEGMENT2DataAccess sEGMENT2DataAccess = (new Resolver()).ResolverSEGMENT2DataAccess();
        public bool INSERTSEGMENT2(SEGMENT2DTO sEGMENT2DTO)
        {
            return sEGMENT2DataAccess.INSERTSEGMENT2(sEGMENT2DTO);
        }
        public DataSet cpccus2()
        {
            return sEGMENT2DataAccess.cpccus2();
        }
       public bool ActivateDeactivate(SEGMENT2DTO sEGMENT2DTO)
        {
            return sEGMENT2DataAccess.ActivateDeactivate(sEGMENT2DTO);
        }
        public bool Update(SEGMENT2DTO sEGMENT2DTO)
        {
            return sEGMENT2DataAccess.Update(sEGMENT2DTO);
        }
    }
}
