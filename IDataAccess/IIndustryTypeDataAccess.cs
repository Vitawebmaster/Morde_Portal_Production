using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
    public interface IIndustryTypeDataAccess
    {
        DataSet IndustryTypeDetails();
        bool InsertIndustryType(IndustryTypeDTO industryTypeDTO);
        bool UpdateIndustryType(IndustryTypeDTO industryTypeDTO);
        bool ActivateDeactivate(IndustryTypeDTO industryTypeDTO);
    }
}
