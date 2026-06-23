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
   public class SEGMENTBusinessComponent:ISEGMENTBusinessComponent
    {
        ISEGMENTDataAccess sEGMENTDataAccess = (new Resolver()).ResolverSEGMENTDataAccess();
        public bool INSERTSEGMENT(SEGMENTDTO sEGMENTDTO)
        {
            return sEGMENTDataAccess.INSERTSEGMENT(sEGMENTDTO);
        }
        public DataSet cpccus1()
        {
            return sEGMENTDataAccess.cpccus1();
        }
        public bool ActivateDeactivate(SEGMENTDTO sEGMENTDTO)
        {
            return sEGMENTDataAccess.ActivateDeactivate(sEGMENTDTO);
        }
        public bool Update(SEGMENTDTO sEGMENTDTO)
        {
            return sEGMENTDataAccess.Update(sEGMENTDTO);
        }
       public DataSet FillDD()
        {
            return sEGMENTDataAccess.FillDD();
        }
    }
}
