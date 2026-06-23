using CEMS.DataAccessResolver;
using CEMS.DTO;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.BusinessComponent
{
    public class UploadSOBusinessComponent : IUploadSOBusinessComponent
    {

        IUploadSODataAccess uploadSObusinessComponent = (new Resolver()).ResolveuploadSODataAccessDataAccess();
        public DataSet UploadSODataToPO(UploadSODTO debitnotedto)
        {
            return uploadSObusinessComponent.UploadSODataToPO(debitnotedto);
        }

    }
}
