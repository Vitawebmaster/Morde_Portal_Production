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
    public class CRCCUSTGROUPBusinessComponent : ICRCCUSTGROUPBusinessComponent
    {
        ICRCCUSTGROUPDataAccess cRCCUSTGROUPDataAccess = (new Resolver()).ResolverCRCCUSTGROUPDataAccess();
        public bool InsertCRCCustomerGroup(CRCCUSTGROUPDTO cRCCUSTGROUPDTO)
        {
            return cRCCUSTGROUPDataAccess.InsertCRCCustomerGroup(cRCCUSTGROUPDTO);
        }
        public DataSet cpccus()
        {
            return cRCCUSTGROUPDataAccess.cpccus();
        }
        public bool ActivateDeactivate(CRCCUSTGROUPDTO cRCCUSTGROUPDTO)
        {
            return cRCCUSTGROUPDataAccess.ActivateDeactivate(cRCCUSTGROUPDTO);
        }
        public bool Update(CRCCUSTGROUPDTO cRCCUSTGROUPDTO)
        {
            return cRCCUSTGROUPDataAccess.Update(cRCCUSTGROUPDTO);
        }
    }
}
