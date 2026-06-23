using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;



namespace CEMS.IDataAccess
{
    public interface ITourTypeDataAccess
    {
        DataSet gridlines();
        bool INSERTTourType(TourTypeDTO tourTypeDTO);
        bool UpdateTourType(TourTypeDTO tourTypeDTO);
        bool ActivateDeactivate(TourTypeDTO tourTypeDTO);
    }
}
