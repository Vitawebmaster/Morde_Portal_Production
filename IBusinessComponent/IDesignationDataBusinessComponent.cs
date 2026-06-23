using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
    public interface IDesignationDataBusinessComponent
    {
        bool InsertDesignationData(DesignationDataDTO designationDataDTO);
        bool UpdateDesignationData(DesignationDataDTO designationDataDTO);
        DataSet DesignationData();
        bool ActivateDeactivate(DesignationDataDTO designationDataDTO);
       
    }
}
