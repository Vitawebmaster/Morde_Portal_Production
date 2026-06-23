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
    public class CustomerMasterPresenter : ICustomerMasterPresenter
    {

        ICustomerMasterBusinessComponent customermasterBusinessComponent = (new Resolver()).ResolveCustomerMasterBusinessComponent();
        public DataSet FillRegion()
        {
            return customermasterBusinessComponent.FillRegion();
        }

        public DataSet FillSegment1()
        {
            return customermasterBusinessComponent.FillSegment1();
        }

        public DataSet FillSegment2()
        {
            return customermasterBusinessComponent.FillSegment2();
        }

        public DataSet FillCountry()
        {
            return customermasterBusinessComponent.FillCountry();
        }

        public DataSet FillCPC()
        {
            return customermasterBusinessComponent.FillCPC();
        }

        public DataSet FillIndustry()
        {
            return customermasterBusinessComponent.FillIndustry();
        }

        public DataSet FillCustomerType()
        {
            return customermasterBusinessComponent.FillCustomerType();
        }

        public DataSet FillCustomerGroup()
        {
            return customermasterBusinessComponent.FillCustomerGroup();
        }

        public DataSet FillDesignation()
        {
            return customermasterBusinessComponent.FillDesignation();
        }

        public DataSet FillDistrict(CustomerMasterDTO customermasterDTO)
        {
            return customermasterBusinessComponent.FillDistrict(customermasterDTO);
        }



        public DataSet InsertCustomer(CEMS.DTO.CustomerMasterDTO customermasterDTO)
        {
            return customermasterBusinessComponent.InsertCustomer(customermasterDTO);
        }

        public int UpdateCustomer(CustomerMasterDTO customermasterDTO)
        {
            return customermasterBusinessComponent.UpdateCustomer(customermasterDTO);
        }

        public int ActiDeacti(CustomerMasterDTO customermasterDTO)
        {
            return customermasterBusinessComponent.ActiDeacti(customermasterDTO);
        }

        public DataSet GetCustomerDetails(CEMS.DTO.CustomerMasterDTO customermasterDTO)
        {
            return customermasterBusinessComponent.GetCustomerDetails(customermasterDTO);
        }

        public DataSet GetCustomerDetailsById(int id)
        {
            return customermasterBusinessComponent.GetCustomerDetailsById(id);
        }


        public DataSet GetDealerStateID(CEMS.DTO.CustomerMasterDTO customermasterDTO)
        {
            return customermasterBusinessComponent.GetDealerStateID(customermasterDTO);
        }

        public DataSet GetDistributrName(CustomerMasterDTO customermasterDTO)
        {
            return customermasterBusinessComponent.GetDistributrName(customermasterDTO);
        }

        public DataSet GetContact()
        {
            return customermasterBusinessComponent.GetContact();
        }



    }
}
