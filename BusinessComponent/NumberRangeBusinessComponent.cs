using CEMS.DataAccessResolver;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.BusinessComponent
{
   public  class NumberRangeBusinessComponent : INumberRangeBusinessComponent
    {
       INumberRangeDataAccess numberrangeDataAccess = (new Resolver()).ResolverNumberRangeDataAccess();
      public DataSet GetNumberRangeDetails()
       {
           return numberrangeDataAccess.GetNumberRangeDetails();
       }
      public bool InsertNumberRange(NumberRangeDTO numberrangedto)
      {
          return numberrangeDataAccess.InsertNumberRange(numberrangedto);
      }

        public DataSet FillDropDownObjectType()
        {
            return numberrangeDataAccess.FillDropDownObjectType();
        }
    }
}
