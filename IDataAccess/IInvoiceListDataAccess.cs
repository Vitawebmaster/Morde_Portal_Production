using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.IDataAccess
{
    public interface IInvoiceListDataAccess
    {
        DataSet FillGV(InvoiceListDTO invoiceListDTO);
    }
}
