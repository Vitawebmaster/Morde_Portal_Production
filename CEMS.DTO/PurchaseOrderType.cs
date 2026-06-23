using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DTO
{
    public enum PurchaseOrderType
    {
        MFPLPurchase = 0,
        E1Sales = 1,
        Normal=2,
        Excise=3
    }

    public enum BasePurchaseOrderType
    {
        WithinMH = 0,
        OutSideMH = 1
    }
}



