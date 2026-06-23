using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using CEMS.DataAccessResolver;
using CEMS.DTO;

namespace CEMS.BusinessComponent
{

    public class POReplinishmentBusinessComponent : IPOReplinishmentBusinessComponent
    {
        IPOReplinishmentDataAccess pOReplinishmentDataAccess = (new Resolver()).ResolvePOReplinishmentDataAccess();
        POReplinishmentDTO PODTO = new POReplinishmentDTO();

        public DataSet FillProductGrid()
        {
            return pOReplinishmentDataAccess.FillProductGrid();
        }

        public DataSet GetVendorDetails()
        {
            return pOReplinishmentDataAccess.GetVendorDetails();
        }

        public DataSet FillPODetails()
        {
            return pOReplinishmentDataAccess.FillPODetails();
        }

        public DataSet GetReplinishmentCalculation(POReplinishmentDTO pOreplinishmentDTO)
        {
            return pOReplinishmentDataAccess.GetReplinishmentCalculation(pOreplinishmentDTO);
        }
    }
}
