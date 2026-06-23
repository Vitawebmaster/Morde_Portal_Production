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
    public class AdavaceRequestPaymentStatusBusinessComponent : IAdavaceRequestPaymentStatusBusinessComponent
    {
        IAdavaceRequestPaymentStatusDataAccess adavaceRequestPaymentStatusDataAccess = (new Resolver()).resolveAdavaceRequestPaymentStatusDataAccess();
        public DataSet FillDataGrid()
        {
            return adavaceRequestPaymentStatusDataAccess.FillDataGrid();
        }

        public DataSet FillDataInDropDown()
        {
            return adavaceRequestPaymentStatusDataAccess.FillDataInDropDown();
        }

        public bool UpdateManagerPaymentStatus(AdavaceRequestPaymentStatusDTO adavaceRequestPaymentStatusDTO)
        {
            return adavaceRequestPaymentStatusDataAccess.UpdateManagerPaymentStatus(adavaceRequestPaymentStatusDTO);
        }
    }
}
