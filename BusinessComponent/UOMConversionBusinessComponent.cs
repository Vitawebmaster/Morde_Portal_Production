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
   public class UOMConversionBusinessComponent:IUOMConversionBusinessComponent
    {
        IUOMConversionDataAccess uOMConversionDataAccess = (new Resolver()).ResolverUOMConversionDataAccess();
        public DataSet FillDD()
        {
            return uOMConversionDataAccess.FillDD();
        }

        public DataSet FillDDBUOMdropdown()
        {
            return uOMConversionDataAccess.FillDDBUOMdropdown();
        }

        public bool InsertUOM(UOMConversionDTO uOMConversionDTO)
        {
            return uOMConversionDataAccess.InsertUOM(uOMConversionDTO);
        }

        public DataSet FillDataInGrid()
        {
            return uOMConversionDataAccess.FillDataInGrid();
        }
        public int ActivateDeactivate(UOMConversionDTO uOMConversionDTO)
        {
            return uOMConversionDataAccess.ActivateDeactivate(uOMConversionDTO);
        }

    }
}
