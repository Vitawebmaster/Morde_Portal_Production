using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;
using CEMS.IBusinessComponent;
using CEMS.DataAccessResolver;
using CEMS.IDataAccess;
namespace CEMS.BusinessComponent
{
    public class ProductMasterBusinessComponent : IProductMasterBusinessComponent
    {
        IProductMasterDataAccess ProductMasterDataAcces = (new Resolver()).ResolverProductMasterDataAccess();
        public DataSet GetUnitOfMeasure()
        {
            return ProductMasterDataAcces.GetUnitOfMeasure();
        }

        public DataSet GetAltUnitOfMeasure()
        {
            return ProductMasterDataAcces.GetAltUnitOfMeasure();
        }


        public DataSet InsertProductDetails(ProductMasterDTO productmasterDTO)
        {
            return ProductMasterDataAcces.InsertProductDetails(productmasterDTO);
        }
        public int UpdateProduct(ProductMasterDTO productmasterDTO)
        {
            return ProductMasterDataAcces.UpdateProduct(productmasterDTO);
        }
        public DataSet GetProductDetailsById(ProductMasterDTO productmasterDTO)
        {
            return ProductMasterDataAcces.GetProductDetailsById(productmasterDTO);
        }
        public DataSet GetProductDetails()
        {
            return ProductMasterDataAcces.GetProductDetails();
        }

        public int ActivateDeactivate(ProductMasterDTO productmasterDTO)
        {
            return ProductMasterDataAcces.ActivateDeactivate(productmasterDTO);
        }
        //public DataSet getsalesUOMQty(ProductMasterDTO productmasterDTO)
        //{
        //    return ProductMasterDataAcces.getsalesUOMQty(productmasterDTO);
        //}
    }
}
