using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IBusinessComponent
{
   public interface IOtherTaxesBusinessComponent
    {
        DataSet FillDD();

        bool InsertStatewiseTax(OtherTaxesDTO otherTaxesDTO);

        DataSet FillGV();

        bool ActivateDeactivate(OtherTaxesDTO otherTaxesDTO);

        DataSet CheckData(OtherTaxesDTO otherTaxesDTO);
    }
}
