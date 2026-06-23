using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
   public interface IIncoTermsPresenter
    {
        bool Actideacti(IncoTermsDTO incotermsDTO);
        DataSet GetSearchInco(IncoTermsDTO incotermsDTO);
        DataSet IncoTermsDetails();
        bool InsertInco(IncoTermsDTO incotermsDTO);
        bool UpdateInco(IncoTermsDTO incotermsDTO);

       
    }
}
