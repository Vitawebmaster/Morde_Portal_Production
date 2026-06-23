using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;


namespace CEMS.Presenter
{
   public class LodingTypePresenter :ILodingTypePresenter
    {
        ILodingTypeBusinessComponent lodingTypeBusinessComponent = (new Resolver()).ResolveLodingTypeBusinessComponent();

        public DataSet LodingType1()
        {
            return lodingTypeBusinessComponent.LodingTypes1();
        }
        public bool InsertLodgingType(LodingTypeDTO lodingTypeDTO)
        {
             return lodingTypeBusinessComponent.InsertLodgingType(lodingTypeDTO);
        }
      public  bool UpdateLodgingType(LodingTypeDTO lodingTypeDTO)
        {
            return lodingTypeBusinessComponent.UpdateLodgingType(lodingTypeDTO);
        }

        public bool ActivateDeactivate(LodingTypeDTO lodingTypeDTO)
        {
            return lodingTypeBusinessComponent.ActivateDeactivate(lodingTypeDTO);
        }

    }


}
