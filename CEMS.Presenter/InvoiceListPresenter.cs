using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;

namespace CEMS.Presenter
{
    public class InvoiceListPresenter : IInvoiceListPresenter
    {
        IInvoiceListBusinessComponent InvoiceListBusinessComponent = (new Resolver()).ResolverInvoiceListBusinessComponent();
        public DataSet FillGV(InvoiceListDTO invoiceListDTO)
        {
            return InvoiceListBusinessComponent.FillGV(invoiceListDTO);
        }
    }
}
