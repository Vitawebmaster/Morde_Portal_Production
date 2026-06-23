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
   public class DesignationDataBusinessComponent : IDesignationDataBusinessComponent
    {
        IDesingationDataAccess designationData = (new Resolver()).ResovlerDesignationDataAccess();
        public bool InsertDesignationData(DesignationDataDTO designationDataDTO)
        {
            return designationData.InsertDesignationData(designationDataDTO);
        }


        public bool UpdateDesignationData(DesignationDataDTO designationDataDTO)
        {
            return designationData.UpdateDesignationData(designationDataDTO);
        }

        public DataSet DesignationData()
        {
            return designationData.DesignationData();
        }

        public bool ActivateDeactivate(DesignationDataDTO designationDataDTO)
        {
            return designationData.ActivateDeactivate(designationDataDTO);
        }
    }
}
