using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.Presenter
{
   public class LocalVatPresenter:ILocalVatPresenter
    {
        ILocalVatBusinessComponent localVatBusinessComponent = (new Resolver()).ResolverLocalVatBusinessComponent();
        public DataSet FillDD()
        {
            return localVatBusinessComponent.FillDD();
        }

        public bool InsertLocalVat(LocalVatDTO localVatDTO)
        {
            return localVatBusinessComponent.InsertLocalVat(localVatDTO);
        }

        public DataSet FillGV()
        {
            return localVatBusinessComponent.FillGV();
        }

        public DataSet CheckData(LocalVatDTO localVatDTO)
        {
            return localVatBusinessComponent.CheckData(localVatDTO);
        }

    }
}
