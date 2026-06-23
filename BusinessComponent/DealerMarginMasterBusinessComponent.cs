using CEMS.DataAccessResolver;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.BusinessComponent
{
   public class DealerMarginMasterBusinessComponent:IDealerMarginMasterBusinessComponent
    {
       IDealerMarginMasterDataAccess dealerMarginMasterDataAccess = (new Resolver()).ResolverDealerMarginMasterDataAccess();

       public DataSet FillDataInDealerDD()
       {
           return dealerMarginMasterDataAccess.FillDataInDealerDD();
       }

       public DataSet FillDataInMaterialDD(String DealerID)
       {
           return dealerMarginMasterDataAccess.FillDataInMaterialDD(DealerID);
       }

       public bool InsertDealerMargine(DealerMarginMasterDTO dealerMarginMasterDTO)
       {
           return dealerMarginMasterDataAccess.InsertDealerMargine(dealerMarginMasterDTO);
       }

       public DataSet FillGVDealerMarginMaster()
       {
           return dealerMarginMasterDataAccess.FillGVDealerMarginMaster();
       }

       public bool ActivateDeactivate(DealerMarginMasterDTO dealerMarginMasterDTO)
       {
           return dealerMarginMasterDataAccess.ActivateDeactivate(dealerMarginMasterDTO);
       }

       public DataSet CheckData(DealerMarginMasterDTO dealerMarginMasterDTO)
       {
           return dealerMarginMasterDataAccess.CheckData(dealerMarginMasterDTO);
       }
    }
}
