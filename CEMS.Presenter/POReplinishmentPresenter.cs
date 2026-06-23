using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using CEMS.DTO;

namespace CEMS.Presenter
{
    public class POReplinishmentPresenter: IPoReplenishmentPresenter
    {
        IPOReplinishmentBusinessComponent pOReplinishmentBusinessComponent = (new Resolver()).ResolvePOReplinshmentBusinessComponent();

        public DataSet FillProductGrid()
        {
            return pOReplinishmentBusinessComponent.FillProductGrid();
        }

        public DataSet GetVendorDetails()
        {
            return pOReplinishmentBusinessComponent.GetVendorDetails();
        }

        public DataSet FillPODetails()
        {
            return pOReplinishmentBusinessComponent.FillPODetails();
        }

        public DataSet GetReplinishmentCalculation(POReplinishmentDTO pOreplinishmentDTO)
        {
            return pOReplinishmentBusinessComponent.GetReplinishmentCalculation(pOreplinishmentDTO);
        }
    }
}
