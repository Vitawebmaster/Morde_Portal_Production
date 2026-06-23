using CEMS.DataAccessResolver;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.BusinessComponent
{
   public class LodingTypeBusinessComponent:ILodingTypeBusinessComponent
    {
        ILodingTypeDataAccess lodingTypeDataAccess = (new Resolver()).ResolveLodingTypeDataAccess();

        public DataSet LodingTypes1()
        {
            return lodingTypeDataAccess.LodingTypes1();
        }
        public bool InsertLodgingType(LodingTypeDTO lodingTypeDTO)
        {
            return lodingTypeDataAccess.InsertLodgingType(lodingTypeDTO);
        }
        public bool UpdateLodgingType(LodingTypeDTO lodingTypeDTO)
        {
            return lodingTypeDataAccess.UpdateLodgingType(lodingTypeDTO);
        }
       public bool ActivateDeactivate(LodingTypeDTO lodingTypeDTO)
        {
            return lodingTypeDataAccess.ActivateDeactivate(lodingTypeDTO);
        }


    }
}
