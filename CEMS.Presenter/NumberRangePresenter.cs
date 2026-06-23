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
    public class NumberRangePresenter : INumberRangePresenter
    {
        INumberRangeBusinessComponent numberrangeBusinessComponent = (new Resolver()).ResolverNumberRangeBusinessComponent();
        public DataSet GetNumberRangeDetails()
        {
            return numberrangeBusinessComponent.GetNumberRangeDetails();
        }
        public bool InsertNumberRange(NumberRangeDTO numberrangedto)
        {
            return numberrangeBusinessComponent.InsertNumberRange(numberrangedto);
        }

        public DataSet FillDropDownObjectType()
        {
            return numberrangeBusinessComponent.FillDropDownObjectType();
        }
    }
}
