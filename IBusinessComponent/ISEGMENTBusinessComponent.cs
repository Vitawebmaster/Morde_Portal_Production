using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;


namespace CEMS.IBusinessComponent
{
    public interface ISEGMENTBusinessComponent
    {
        bool INSERTSEGMENT(SEGMENTDTO sEGMENTDTO);
        DataSet cpccus1();
        bool ActivateDeactivate(SEGMENTDTO sEGMENTDTO);
        bool Update(SEGMENTDTO sEGMENTDTO);

        DataSet FillDD();
    }
}
