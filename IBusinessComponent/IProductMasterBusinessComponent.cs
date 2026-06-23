using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using CEMS.DTO;
using System.Threading.Tasks;

namespace CEMS.IBusinessComponent
{
   public interface IProductMasterBusinessComponent
    {
        DataSet GetUnitOfMeasure();

        DataSet GetAltUnitOfMeasure();

        DataSet InsertProductDetails(ProductMasterDTO productmasterDTO);

        int UpdateProduct(ProductMasterDTO productmasterDTO);

        DataSet GetProductDetailsById(ProductMasterDTO productmasterDTO);

        DataSet GetProductDetails();

        int ActivateDeactivate(ProductMasterDTO productmasterDTO);

       // DataSet getsalesUOMQty(ProductMasterDTO productmasterDTO);
    }
}
