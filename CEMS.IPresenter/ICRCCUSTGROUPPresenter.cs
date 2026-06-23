using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
    public interface ICRCCUSTGROUPPresenter
    {
        bool ActivateDeactivate(CRCCUSTGROUPDTO cRCCUSTGROUPDTO);//string UOMID, bool status
        bool InsertCRCCustomerGroup(CRCCUSTGROUPDTO cRCCUSTGROUPDTO);
        DataSet cpccus();
        bool Update(CRCCUSTGROUPDTO cRCCUSTGROUPDTO);
    }
}
