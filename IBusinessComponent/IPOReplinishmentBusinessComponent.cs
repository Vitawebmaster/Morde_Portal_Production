using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{

    public interface IPOReplinishmentBusinessComponent
    {
        DataSet FillProductGrid();
        DataSet GetVendorDetails();
        DataSet FillPODetails();
        DataSet GetReplinishmentCalculation(POReplinishmentDTO pOreplinishmentDTO);
    }
}
