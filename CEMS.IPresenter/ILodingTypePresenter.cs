using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;



namespace CEMS.IPresenter
{
    public interface ILodingTypePresenter
    {
        DataSet LodingType1();
        bool ActivateDeactivate(LodingTypeDTO lodingTypeDTO);
        bool InsertLodgingType(LodingTypeDTO lodingTypeDTO);
        bool UpdateLodgingType(LodingTypeDTO lodingTypeDTO);
    }
}
