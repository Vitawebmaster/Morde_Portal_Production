using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
    public interface ILodingTypeBusinessComponent
    {
        DataSet LodingTypes1();
        bool InsertLodgingType(LodingTypeDTO lodingTypeDTO);
        bool UpdateLodgingType(LodingTypeDTO lodingTypeDTO);
        bool ActivateDeactivate(LodingTypeDTO lodingTypeDTO);
    }
}
