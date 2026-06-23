using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
   public interface IGRListBusinessComponent
    {
       DataSet FillGV(GRListDTO grListDTO);
       DataSet GVListDetails(GRListDTO grListDTO);
       DataSet FillGVSearchALL(GRListDTO grListDTO);
    }
}
