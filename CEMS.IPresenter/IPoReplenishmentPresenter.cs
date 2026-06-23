using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IPresenter
{
    public interface IPoReplenishmentPresenter
    {
        DataSet FillProductGrid();
        DataSet GetVendorDetails();
        DataSet FillPODetails();
        DataSet GetReplinishmentCalculation(POReplinishmentDTO pOreplinishmentDTO);
    }
}
