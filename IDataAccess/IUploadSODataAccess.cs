using CEMS.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.IDataAccess
{
   public interface IUploadSODataAccess
    {
      DataSet UploadSODataToPO(UploadSODTO debitnotedto);
    }
}
