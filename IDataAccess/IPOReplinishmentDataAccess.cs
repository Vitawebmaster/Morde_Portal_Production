using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;
namespace CEMS.IDataAccess
{
    public interface IPOReplinishmentDataAccess
    {
        DataSet FillProductGrid();
        DataSet GetVendorDetails();
        DataSet FillPODetails();
        DataSet GetReplinishmentCalculation(POReplinishmentDTO pOreplinishmentDTO);
    }
}
