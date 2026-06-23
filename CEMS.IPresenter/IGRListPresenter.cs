using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
    public interface IGRListPresenter
    {
        DataSet FillGV(GRListDTO grListDTO);
        DataSet GVListDetails(GRListDTO grListDTO);
        DataSet FillGVSearchALL(GRListDTO grListDTO);
    }
}
