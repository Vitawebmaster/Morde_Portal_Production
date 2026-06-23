using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IBusinessComponent
{
    public interface ICompOffBusinessComponent
    {
        DataSet FillDD();

        DataSet CheckData(CompOffDTO compOffDTO);

        bool InsertCompOff(CompOffDTO compOffDTO);
    }
}
