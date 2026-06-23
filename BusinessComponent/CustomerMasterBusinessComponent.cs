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
    public class CustomerMasterBusinessComponent : ICustomerMasterBusinessComponent
    {
        ICustomerMasterDataAccess customermasterDataAccessComponent = (new Resolver()).ResolveCustomerMasterDataAccess();
        
        public DataSet FillRegion()
        {
            return customermasterDataAccessComponent.FillRegion();
        }

        public DataSet FillSegment1()
        {
            return customermasterDataAccessComponent.FillSegment1();
        }

        public DataSet FillSegment2()
        {
            return customermasterDataAccessComponent.FillSegment2();
        }

        public DataSet FillCountry()
        {
            return customermasterDataAccessComponent.FillCountry();
        }

        public DataSet FillCPC()
        {
            return customermasterDataAccessComponent.FillCPC();
        }

        public DataSet FillIndustry()
        {
            return customermasterDataAccessComponent.FillIndustry();
        }
        public  DataSet FillCustomerType()
        {
            return customermasterDataAccessComponent.FillCustomerType();
        }

        public DataSet FillCustomerGroup()
        {
            return customermasterDataAccessComponent.FillCustomerGroup();
        }

        public DataSet FillDesignation()
        {
            return customermasterDataAccessComponent.FillDesignation();
        }

        public DataSet FillDistrict(CustomerMasterDTO customermasterDTO)
        {
            return customermasterDataAccessComponent.FillDistrict(customermasterDTO);
        }

        public DataSet InsertCustomer(DTO.CustomerMasterDTO customermasterDTO)
        {
            return customermasterDataAccessComponent.InsertCustomer(customermasterDTO);
        }

        public int UpdateCustomer(CustomerMasterDTO customermasterDTO)
        {
            return customermasterDataAccessComponent.UpdateCustomer(customermasterDTO);
        }

        public int ActiDeacti(CustomerMasterDTO customermasterDTO)
        {
            return customermasterDataAccessComponent.ActiDeacti(customermasterDTO);
        }

        public DataSet GetCustomerDetails(CEMS.DTO.CustomerMasterDTO customermasterDTO)
        {
            return customermasterDataAccessComponent.GetCustomerDetails(customermasterDTO);
        }

       public DataSet GetCustomerDetailsById(int id)
        {
            return customermasterDataAccessComponent.GetCustomerDetailsById(id);
        }

        public DataSet GetDealerStateID(CEMS.DTO.CustomerMasterDTO customermasterDTO)
        {
            return customermasterDataAccessComponent.GetDealerStateID(customermasterDTO);
        }
        public DataSet GetDistributrName(CustomerMasterDTO customermasterDTO)
        {
            return customermasterDataAccessComponent.GetDistributrName(customermasterDTO);
        }

        public DataSet GetContact()
        {
            return customermasterDataAccessComponent.GetContact();
        }

    }
}
