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
    public class CSTPresenter : ICSTPresenter
    {
        ICSTBusinessComponent cstBusinessComponent = (new Resolver()).ResolverCSTBusinessComponent();
        public DataSet GetCSTDetails()
        {
            return cstBusinessComponent.GetCSTDetails();
        }
        public DataSet GetStates()
        {
            return cstBusinessComponent.GetStates();
        }
        public bool Insertcst(CSTDTO cstdto)
        {
            return cstBusinessComponent.Insertcst(cstdto);
        }
        public DataSet Searchdate(CSTDTO cstdto)
        {
            return cstBusinessComponent.Searchdate(cstdto);
        }
        public int ActivateDeactivate(CSTDTO csdto)
        {
            return cstBusinessComponent.ActivateDeactivate(csdto);
        }
        public DataSet CheckData(CSTDTO cstdto)
        {
            return cstBusinessComponent.CheckData(cstdto);
        }
        public bool Update(CSTDTO cstdto)
        {
            return cstBusinessComponent.Update(cstdto);
        }
    }
}
