using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
   public interface IOtherTaxesPresenter
    {
        DataSet FillDD();

        bool InsertStatewiseTax(OtherTaxesDTO otherTaxesDTO);

        DataSet FillGV();

        bool ActivateDeactivate(OtherTaxesDTO otherTaxesDTO);

        DataSet CheckData(OtherTaxesDTO otherTaxesDTO);
    }
}
