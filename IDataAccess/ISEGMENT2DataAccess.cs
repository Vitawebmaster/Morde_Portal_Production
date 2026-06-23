using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;



namespace CEMS.IDataAccess
{
    public interface ISEGMENT2DataAccess
    {
        bool INSERTSEGMENT2(SEGMENT2DTO sEGMENT2DTO);
        DataSet cpccus2();
        bool ActivateDeactivate(SEGMENT2DTO sEGMENT2DTO);
        bool Update(SEGMENT2DTO sEGMENT2DTO);
    }
}
