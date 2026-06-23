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
    public class CompOffBusinessComponent : ICompOffBusinessComponent
    {
        ICompOffDataAccess compOffDataAccess = (new Resolver()).ResolverCompOffDataAccess();

        public DataSet FillDD()
        {
            return compOffDataAccess.FillDD();
        }
        public DataSet CheckData(CompOffDTO compOffDTO)
        {
            return compOffDataAccess.CheckData(compOffDTO);
        }
        public bool InsertCompOff(CompOffDTO compOffDTO)
        {
            return compOffDataAccess.InsertCompOff(compOffDTO);
        }
    }
}
