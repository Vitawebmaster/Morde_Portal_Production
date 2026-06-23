using CEMS.BusinessComponent.Resolver;
using CEMS.DTO;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.Presenter
{
    public class UploadSOPresenter : IUploadSOPresenter
    {
        IUploadSOBusinessComponent UploadSOBusinessComponent = (new Resolver()).ResolveIUploadSOBusinessComponent();
        public DataSet UploadSODataToPO(UploadSODTO debitnotedto)
        {
            return UploadSOBusinessComponent.UploadSODataToPO(debitnotedto);
        }
    }
}
