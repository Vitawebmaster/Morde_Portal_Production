using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
   public interface IDealerMarginMasterBusinessComponent
    {
        DataSet FillDataInDealerDD();

        DataSet FillDataInMaterialDD(String DealerID);

        bool InsertDealerMargine(DealerMarginMasterDTO dealerMarginMasterDTO);

        DataSet FillGVDealerMarginMaster();

        bool ActivateDeactivate(DealerMarginMasterDTO dealerMarginMasterDTO);

        DataSet CheckData(DealerMarginMasterDTO dealerMarginMasterDTO);
    }
}
