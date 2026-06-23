using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
   public interface IUOMMasterPresenter
    {

        bool ActivateDeactivate(UOMMasterDTO uOMMasterDTO);//string UOMID, bool status
        DataSet GetSearchUOMDetails(UOMMasterDTO uOMMasterDTO);//string searchTerm, string searchType
        bool InsertUOM(UOMMasterDTO uOMMasterDTO);//string UOMName, string UOMDescription
        DataSet UOMDetails();
        bool UpdateUOM(UOMMasterDTO uOMMasterDTO);//string UOMID, string UOMName, string UOMDescription
    }
}
