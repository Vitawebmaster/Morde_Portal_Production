using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
    public interface IIndustryTypeBusinessComponent
    {
        DataSet IndustryTypeDetails();
        bool InsertIndustryType(IndustryTypeDTO industryTypeDTO);
        bool UpdateIndustryType(IndustryTypeDTO industryTypeDTO);
        bool ActivateDeactivate(IndustryTypeDTO industryTypeDTO);
    }
}
