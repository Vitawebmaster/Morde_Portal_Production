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
   public class DealerMarginMasterPresenter:IDealerMarginMasterPresenter
    {
       IDealerMarginMasterBusinessComponent dealerMarginMasterBusinessComponent = (new Resolver()).ResolverDealerMarginMasterBusinessComponent();
       public DataSet FillDataInDealerDD()
       {
           return dealerMarginMasterBusinessComponent.FillDataInDealerDD();
       }

       public DataSet FillDataInMaterialDD(String DealerID)
       {
           return dealerMarginMasterBusinessComponent.FillDataInMaterialDD(DealerID);
       }

       public bool InsertDealerMargine(DealerMarginMasterDTO dealerMarginMasterDTO)
       {
           return dealerMarginMasterBusinessComponent.InsertDealerMargine(dealerMarginMasterDTO);
       }

       public DataSet FillGVDealerMarginMaster()
       {
           return dealerMarginMasterBusinessComponent.FillGVDealerMarginMaster();
       }

       public bool ActivateDeactivate(DealerMarginMasterDTO dealerMarginMasterDTO)
       {
           return dealerMarginMasterBusinessComponent.ActivateDeactivate(dealerMarginMasterDTO);
       }

       public DataSet CheckData(DealerMarginMasterDTO dealerMarginMasterDTO)
       {
           return dealerMarginMasterBusinessComponent.CheckData(dealerMarginMasterDTO);
       }

    }
}
