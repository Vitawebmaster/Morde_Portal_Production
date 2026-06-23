using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.Presenter
{
    public class GRListPresenter : IGRListPresenter
    {
        IGRListBusinessComponent GRListBusinessComponent = (new Resolver()).ResolverGRListBusinessComponent();
        public DataSet FillGV(GRListDTO grListDTO)
        {
            return GRListBusinessComponent.FillGV(grListDTO);
        }
        public DataSet GVListDetails(GRListDTO grListDTO)
        {
            return GRListBusinessComponent.GVListDetails(grListDTO);
        }
        public DataSet FillGVSearchALL(GRListDTO grListDTO)
        {
            return GRListBusinessComponent.FillGVSearchALL(grListDTO);
        }
    }
}
