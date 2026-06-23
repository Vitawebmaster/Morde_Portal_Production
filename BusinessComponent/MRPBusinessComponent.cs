using CEMS.DataAccessResolver;
using CEMS.DTO;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.BusinessComponent
{
    public class MRPBusinessComponent : IMRPBusinessComponent
    {
        IMRPDataAccess mrpDataAccess = (new Resolver()).ResolverMRPDataAccess();
        public DataSet GetMRPDetails()
        {
            return mrpDataAccess.GetMRPDetails();
        }
        public bool InsertMRP(MRPDTO mrpdtp)
        {
            return mrpDataAccess.InsertMRP(mrpdtp);
        }
        public DataSet GetStates()
        {
            return mrpDataAccess.GetStates();
        }
        public DataSet GetUnitOfMeasure()
        {
            return mrpDataAccess.GetUnitOfMeasure();
        }

      public  int ActivateDeactivate(MRPDTO mrpdtp)
        {
            return mrpDataAccess.ActivateDeactivate(mrpdtp);
        }
      public DataSet GetUOM()
      {
          return mrpDataAccess.GetUOM();
      }

      public DataSet CheckData(MRPDTO mrpdto)
      {
          return mrpDataAccess.CheckData(mrpdto);
      }
    }
}
