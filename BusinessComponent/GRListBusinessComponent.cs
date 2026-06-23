using CEMS.DataAccessResolver;
using CEMS.IBusinessComponent;
using CEMS.IDataAccess;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.BusinessComponent
{
    public class GRListBusinessComponent : IGRListBusinessComponent
    {
        IGRListDataAccess GRlistDataAccess = (new Resolver()).ResolverGRListDataAccess();
        public DataSet FillGV(GRListDTO grListDTO)
        {
            return GRlistDataAccess.FillGV(grListDTO);
        }
       public DataSet GVListDetails(GRListDTO grListDTO)
       {
           return GRlistDataAccess.GVListDetails(grListDTO);
       }
        public DataSet FillGVSearchALL(GRListDTO grListDTO)
        {
            return GRlistDataAccess.FillGVSearchALL(grListDTO);
        }
    }
}
