using CEMS.BusinessComponent.Resolver;
using CEMS.IBusinessComponent;
using CEMS.IPresenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEMS.DTO;


namespace CEMS.Presenter
{
    public class ProductMasterPresenter : IProductMasterPresenter
    {

        IProductMasterBusinessComponent ProductMasterBusinessComponent = (new Resolver()).ResolverProductMasterBusinessComponent();
        public DataSet GetUnitOfMeasure()
        {
            return ProductMasterBusinessComponent.GetUnitOfMeasure();
        }

        public DataSet GetAltUnitOfMeasure()
        {
            return ProductMasterBusinessComponent.GetAltUnitOfMeasure();
        }

        public DataSet InsertProductDetails(ProductMasterDTO productmasterDTO)
        {
            return ProductMasterBusinessComponent.InsertProductDetails(productmasterDTO);
        }
        public int UpdateProduct(ProductMasterDTO productmasterDTO)
        {
            return ProductMasterBusinessComponent.UpdateProduct(productmasterDTO);
        }
        public DataSet GetProductDetailsById(ProductMasterDTO productmasterDTO)
        {
            return ProductMasterBusinessComponent.GetProductDetailsById(productmasterDTO);
        }
        public DataSet GetProductDetails()
        {
            return ProductMasterBusinessComponent.GetProductDetails();
        }
        public int ActivateDeactivate(ProductMasterDTO productmasterDTO)
        {
            return ProductMasterBusinessComponent.ActivateDeactivate(productmasterDTO);
        }
        //public DataSet getsalesUOMQty(ProductMasterDTO productmasterDTO)
        //{
        //    return ProductMasterBusinessComponent.getsalesUOMQty(productmasterDTO);
        //}
    }
}
