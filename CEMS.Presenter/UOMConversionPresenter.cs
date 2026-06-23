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
   public class UOMConversionPresenter : IUOMConversionPresenter
    {
        IUOMConversionBusinessComponent uOMConversionBusinessComponent = (new Resolver()).ResolverUOMConversionBusinessComponent();

        public DataSet FillDD()
        {
            return uOMConversionBusinessComponent.FillDD();
        }

       public DataSet FillDDBUOMdropdown()
        {
            return uOMConversionBusinessComponent.FillDDBUOMdropdown();
        }

        public bool InsertUOM(UOMConversionDTO uOMConversionDTO)
        {
            return uOMConversionBusinessComponent.InsertUOM(uOMConversionDTO);
        }
        public DataSet FillDataInGrid()
        {
            return uOMConversionBusinessComponent.FillDataInGrid();
        }
        public int ActivateDeactivate(UOMConversionDTO uOMConversionDTO)
        {
            return uOMConversionBusinessComponent.ActivateDeactivate(uOMConversionDTO);
        }
    }
}
