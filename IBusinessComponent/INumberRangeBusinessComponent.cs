using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
   public interface INumberRangeBusinessComponent
    {
        DataSet GetNumberRangeDetails();

        bool InsertNumberRange(NumberRangeDTO numberrangedto);
        DataSet FillDropDownObjectType();
    }
}
