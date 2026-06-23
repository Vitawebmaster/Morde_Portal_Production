using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
   public interface IMRPBusinessComponent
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
