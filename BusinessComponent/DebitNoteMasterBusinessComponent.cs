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
    public class DebitNoteMasterBusinessComponent : IDebitNoteMasterBusinessComponent
    {
        IDebitNoteMasterDataAccess debitNoteMasterDataAccess = (new Resolver()).ResolverDebitNoteMasterDataAccess();

        public DataSet FillDDInvoiceNo()
        {
            return debitNoteMasterDataAccess.FillDDInvoiceNo();
        }

        public DataSet FillDDCustomerName()
        {
            return debitNoteMasterDataAccess.FillDDCustomerName();
        }
        public DataSet FillDDPoNo()
        {
            return debitNoteMasterDataAccess.FillDDPoNo();
        }
        public DataSet InsertDebit(DebitNoteMasterDTO debitnotemasterDTO)
        {
            return debitNoteMasterDataAccess.InsertDebit(debitnotemasterDTO);
        }

        public DataSet GetDebitGrid(DebitNoteMasterDTO debitnotemasterDTO) 
        {
            return debitNoteMasterDataAccess.GetDebitGrid(debitnotemasterDTO);
        }

        public DataSet FillTransaction()
        {
            return debitNoteMasterDataAccess.FillTransaction();
        }
    }
}
