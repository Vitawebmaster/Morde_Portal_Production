using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;
using System.Data.SqlClient;


namespace CEMS.IPresenter
{
    public interface ICustomerMasterPresenter 
    {
        DataSet FillRegion();
        DataSet FillSegment1();
        DataSet FillSegment2();
        DataSet FillCountry();
        DataSet FillCPC();
        DataSet FillCustomerType();
        DataSet FillCustomerGroup();
        DataSet FillIndustry();
        DataSet FillDesignation();
        DataSet FillDistrict(CustomerMasterDTO customermasterDTO);
        DataSet InsertCustomer(CustomerMasterDTO customermasterDTO);
        int UpdateCustomer(CustomerMasterDTO customermasterDTO);
        int ActiDeacti(CustomerMasterDTO customermasterDTO);
        DataSet GetCustomerDetails(CustomerMasterDTO customermasterDTO);
        DataSet GetCustomerDetailsById(int id);
        DataSet GetDealerStateID(CustomerMasterDTO customermasterDTO);


        DataSet GetDistributrName(CustomerMasterDTO customermasterDTO);
        DataSet GetContact();
    }
}
