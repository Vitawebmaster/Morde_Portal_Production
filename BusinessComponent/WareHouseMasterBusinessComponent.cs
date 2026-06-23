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
    public class WareHouseMasterBusinessComponent : IWareHouseMasterBusinessComponent
    {
        IWareHouseMasterDataAccess iWareHouseMasterDataAccess = (new Resolver()).ResolverWareHouseMasterDataAccess();

        public DataSet GetContactPerson(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return iWareHouseMasterDataAccess.GetContactPerson(wareHouseMasterDTO);
        }
        public DataSet GetVendorDetails(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return iWareHouseMasterDataAccess.GetVendorDetails(wareHouseMasterDTO);
        }
        public bool InsertVendor(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return iWareHouseMasterDataAccess.InsertVendor(wareHouseMasterDTO);
        }
        public bool UpdateVendor(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return iWareHouseMasterDataAccess.UpdateVendor(wareHouseMasterDTO);
        }
        public DataSet GetStateName()
        {
            return iWareHouseMasterDataAccess.GetStateName();
        }
        public DataSet GetDistrictName(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return iWareHouseMasterDataAccess.GetDistrictName(wareHouseMasterDTO);
        }
        public bool ActivateDeactivate(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return iWareHouseMasterDataAccess.ActivateDeactivate(wareHouseMasterDTO);
        }
        public DataSet GetSearchVendor(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return iWareHouseMasterDataAccess.GetSearchVendor(wareHouseMasterDTO);
        }
        public DataSet GetVendorWareHouse()
        {
            return iWareHouseMasterDataAccess.GetVendorWareHouse();
        }
        public DataSet GetVendorGridDropdown(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return iWareHouseMasterDataAccess.GetVendorGridDropdown(wareHouseMasterDTO);
        }

       public bool InsertWareHouse(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return iWareHouseMasterDataAccess.InsertWareHouse(wareHouseMasterDTO);
        }

       public bool UpdateWarehouse(WareHouseMasterDTO wareHouseMasterDTO)
       {
           return iWareHouseMasterDataAccess.UpdateWarehouse(wareHouseMasterDTO);
       }

       public DataSet getWareHouse1()
        {
           return iWareHouseMasterDataAccess.getWareHouse1();
       }

        public DataSet GetDealerName()
        {
            return iWareHouseMasterDataAccess.GetDealerName();
        }

    }
}
