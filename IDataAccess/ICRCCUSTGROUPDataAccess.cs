using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;


namespace CEMS.IDataAccess
{
    public interface ICRCCUSTGROUPDataAccess
    {
        bool ActivateDeactivate(CRCCUSTGROUPDTO cRCCUSTGROUPDTO);
        bool InsertCRCCustomerGroup(CRCCUSTGROUPDTO cRCCUSTGROUPDTO);
        DataSet cpccus();
        bool Update(CRCCUSTGROUPDTO cRCCUSTGROUPDTO);
    }
}
