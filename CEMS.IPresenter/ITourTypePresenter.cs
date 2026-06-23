using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
    public interface ITourTypePresenter
    {
        bool INSERTTourType(TourTypeDTO tourTypeDTO);
        DataSet gridlines();
        bool UpdateTourType(TourTypeDTO tourTypeDTO);
        bool ActivateDeactivate(TourTypeDTO tourTypeDTO);
    }
}