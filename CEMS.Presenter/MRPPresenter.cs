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
   public class MRPPresenter : IMRPPresenter
    {
       IMRPBusinessComponent mrpBusinessComponent = (new Resolver()).ResolverMRPBusinessComponent();
       public DataSet GetMRPDetails()
       {
           return mrpBusinessComponent.GetMRPDetails();
       }
       public bool InsertMRP(MRPDTO mrpdtp)
       {
           return mrpBusinessComponent.InsertMRP(mrpdtp);
       }
       public DataSet GetStates()
       {
           return mrpBusinessComponent.GetStates();
       }
       public DataSet GetUnitOfMeasure()
       {
           return mrpBusinessComponent.GetUnitOfMeasure();
       }
       public int ActivateDeactivate(MRPDTO mrpdtp)
       {
           return mrpBusinessComponent.ActivateDeactivate(mrpdtp);
       }

       public DataSet GetUOM()
       {
           return mrpBusinessComponent.GetUOM();
       }

       public DataSet CheckData(MRPDTO mrpdto)
       {
           return mrpBusinessComponent.CheckData(mrpdto);
       }
    }
}
