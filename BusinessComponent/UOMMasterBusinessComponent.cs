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
   public class UOMMasterBusinessComponent : IUOMMasterBusinessComponent
    {
        IUOMMasterDataAccess uOMMasterDataAccess = (new Resolver()).ResolverUOMMasterDataAccess();

        public bool ActivateDeactivate(UOMMasterDTO uOMMasterDTO)
        {
            return uOMMasterDataAccess.ActivateDeactivate(uOMMasterDTO);
        }
        public DataSet GetSearchUOMDetails(UOMMasterDTO uOMMasterDTO)
        {
            return uOMMasterDataAccess.GetSearchUOMDetails(uOMMasterDTO);
        }
        public bool InsertUOM(UOMMasterDTO uOMMasterDTO)
        {
            return uOMMasterDataAccess.InsertUOM(uOMMasterDTO);
        }
        public DataSet UOMDetails()
        {
            return uOMMasterDataAccess.UOMDetails();
        }
        public bool UpdateUOM(UOMMasterDTO uOMMasterDTO)
        {
            return uOMMasterDataAccess.UpdateUOM(uOMMasterDTO);
        }
    }
}
