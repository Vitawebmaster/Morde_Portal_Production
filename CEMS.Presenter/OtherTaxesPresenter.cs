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
   public class OtherTaxesPresenter : IOtherTaxesPresenter
    {
       IOtherTaxesBusinessComponent otherTaxesBusinessComponent = (new Resolver()).ResolverOtherTaxesBusinessComponent();

       public DataSet FillDD()
       {
           return otherTaxesBusinessComponent.FillDD();
       }

       public bool InsertStatewiseTax(OtherTaxesDTO otherTaxesDTO)
       {
           return otherTaxesBusinessComponent.InsertStatewiseTax(otherTaxesDTO);
       }

       public DataSet FillGV()
       {
           return otherTaxesBusinessComponent.FillGV();
       }

       public bool ActivateDeactivate(OtherTaxesDTO otherTaxesDTO)
       {
           return otherTaxesBusinessComponent.ActivateDeactivate(otherTaxesDTO);
       }

       public DataSet CheckData(OtherTaxesDTO otherTaxesDTO)
       {
           return otherTaxesBusinessComponent.CheckData(otherTaxesDTO);
       }
    }
}
