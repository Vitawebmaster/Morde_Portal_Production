using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
    public interface IUOMMasterBusinessComponent
    {
        bool ActivateDeactivate(UOMMasterDTO uOMMasterDTO);
        DataSet GetSearchUOMDetails(UOMMasterDTO uOMMasterDTO);
        bool InsertUOM(UOMMasterDTO uOMMasterDTO);
        DataSet UOMDetails();
        bool UpdateUOM(UOMMasterDTO uOMMasterDTO);
    }
}
