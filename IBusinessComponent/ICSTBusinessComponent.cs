using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
   public interface ICSTBusinessComponent
    {
        DataSet GetCSTDetails();

        DataSet GetStates();

        bool Insertcst(CSTDTO cstdto);

        DataSet Searchdate(CSTDTO cstdto);

        int ActivateDeactivate(CSTDTO csdto);

        DataSet CheckData(CSTDTO cstdto);

        bool Update(CSTDTO cstdto);
    }
}
