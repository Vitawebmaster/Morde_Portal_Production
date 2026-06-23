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
   public  class DesignationDataPresenter : IDesignationDataPresenter
    {
        IDesignationDataBusinessComponent designationBusinessComponent = (new Resolver()).ResolverDesignationDataBusinessComponent();

       public  bool InsertDesignationData(DesignationDataDTO designationDataDTO)
        {
            return designationBusinessComponent.InsertDesignationData(designationDataDTO);
        }


       public bool UpdateDesignationData(DesignationDataDTO designationDataDTO)
        {
            return designationBusinessComponent.UpdateDesignationData(designationDataDTO);
        }

       public DataSet DesignationData()
        {
            return designationBusinessComponent.DesignationData();
        }

       public bool ActivateDeactivate(DesignationDataDTO designationDataDTO)
        {
            return designationBusinessComponent.ActivateDeactivate(designationDataDTO);
        }
    }
}
