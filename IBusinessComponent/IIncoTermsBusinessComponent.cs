using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IBusinessComponent
{
   public interface IIncoTermsBusinessComponent
    {
        

        bool Actideacti(IncoTermsDTO incotermsDTO);

        DataSet GetSearchInco(IncoTermsDTO incotermsDTO);

       DataSet IncoTermsDetails();

        bool InsertInco(IncoTermsDTO incotermsDTO);

        bool UpdateInco(IncoTermsDTO incotermsDTO);
    }
}
