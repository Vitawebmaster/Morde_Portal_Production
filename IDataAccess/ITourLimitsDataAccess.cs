using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;
using System.Data;

namespace CEMS.IDataAccess
{
    public interface ITourLimitsDataAccess
    {
        DataSet FillGrid();
        DataSet FillTourLimitsDropdown();
        DataSet FillTourType();
        DataSet FillTransportType();
        DataSet GetDescription(TourLimitsDTO tourLimitsDTO);
        bool INSERTTourLimits(TourLimitsDTO tourLimitsDTO);
        bool UpdateTourLimits(TourLimitsDTO tourLimitsDTO);
        int ActivateDeactivate(TourLimitsDTO tourLimitsDTO);
        DataSet ModeOfTransportBind();
        // DataSet CheckData(TourLimitsDTO tourLimitsDTO);
    }
}
