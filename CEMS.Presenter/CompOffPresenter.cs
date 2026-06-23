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
    public class CompOffPresenter : ICompOffPresenter
    {
        ICompOffBusinessComponent compOffBusinessComponent = (new Resolver()).ResolverCompOffBusinessComponent();

        public DataSet FillDD()
        {
            return compOffBusinessComponent.FillDD();
        }

        public DataSet CheckData(CompOffDTO compOffDTO)
        {
            return compOffBusinessComponent.CheckData(compOffDTO);
        }

        public bool InsertCompOff(CompOffDTO compOffDTO)
        {
            return compOffBusinessComponent.InsertCompOff(compOffDTO);
        }
    }
}
