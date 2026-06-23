using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IDataAccess
{
    public interface ILodingTypeDataAccess
    {
        DataSet LodingTypes1();
        bool InsertLodgingType(LodingTypeDTO lodingTypeDTO);
        bool UpdateLodgingType(LodingTypeDTO lodingTypeDTO);
        bool ActivateDeactivate(LodingTypeDTO lodingTypeDTO);
    }
}
