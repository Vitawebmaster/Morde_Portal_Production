using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.IDataAccess
{
   public interface IMRPDataAccess
    {
       DataSet GetMRPDetails();

       bool InsertMRP(MRPDTO mrpdtp);

       DataSet GetStates();

       DataSet GetUnitOfMeasure();

       int ActivateDeactivate(MRPDTO mrpdtp);

       DataSet GetUOM();

       DataSet CheckData(MRPDTO mrpdto);
    }
}
