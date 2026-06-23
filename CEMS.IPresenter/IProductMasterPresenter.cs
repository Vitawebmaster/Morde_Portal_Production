using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IPresenter
{
   public interface IProductMasterPresenter
    {
       DataSet GetUnitOfMeasure();

       DataSet GetAltUnitOfMeasure();
       DataSet InsertProductDetails(ProductMasterDTO productmasterDTO);
       int UpdateProduct(ProductMasterDTO productmasterDTO);
       DataSet GetProductDetailsById(ProductMasterDTO productmasterDTO);
       DataSet GetProductDetails();
       int ActivateDeactivate(ProductMasterDTO productmasterDTO);
  //  DataSet getsalesUOMQty(ProductMasterDTO productmasterDTO);
        

    }
}
