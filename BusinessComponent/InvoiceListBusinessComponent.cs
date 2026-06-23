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
    public class InvoiceListBusinessComponent : IInvoiceListBusinessComponent
    {
       IInvoiceListDataAccess invoiceListDataAccess = (new Resolver()).ResolverInvoiceListDataAccess();
        public DataSet FillGV(InvoiceListDTO invoiceListDTO)
        {
            return invoiceListDataAccess.FillGV(invoiceListDTO);
        }
    }
}
