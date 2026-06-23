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
    public class CSTBusinessComponent : ICSTBusinessComponent
    {
        ICSTDataAccess cstDataAcces = (new Resolver()).ResolverCSTDataAccess();
        public DataSet GetCSTDetails()
        {
            return cstDataAcces.GetCSTDetails();
        }
        public DataSet GetStates()
        {
            return cstDataAcces.GetStates();
        }

        public bool Insertcst(CSTDTO cstdto)
        {
            return cstDataAcces.Insertcst(cstdto);
        }
        public DataSet Searchdate(CSTDTO cstdto)
        {
            return cstDataAcces.Searchdate(cstdto);
        }

        public int ActivateDeactivate(CSTDTO csdto)
        {
            return cstDataAcces.ActivateDeactivate(csdto);
        }

        public DataSet CheckData(CSTDTO cstdto)
        {
            return cstDataAcces.CheckData(cstdto);
        }

        public bool Update(CSTDTO cstdto)
        {
            return cstDataAcces.Update(cstdto);
        }
    }
}
