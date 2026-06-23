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
   public class LocalVatBusinessComponent:ILocalVatBusinessComponent
    {
        ILocalVatDataAccess localVatDataAccess = (new Resolver()).ResolverLocalVatDataAccess();
        public DataSet FillDD()
        {
            return localVatDataAccess.FillDD();
        }

        public bool InsertLocalVat(LocalVatDTO localVatDTO)
        {
            return localVatDataAccess.InsertLocalVat(localVatDTO);
        }

        public DataSet FillGV()
        {
            return localVatDataAccess.FillGV();
        }

        public DataSet CheckData(LocalVatDTO localVatDTO)
        {
            return localVatDataAccess.CheckData(localVatDTO);
        }


    }
}
