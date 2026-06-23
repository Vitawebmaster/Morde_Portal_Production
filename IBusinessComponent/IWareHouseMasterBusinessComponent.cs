using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CEMS.DTO;

namespace CEMS.IBusinessComponent
{
   public interface IWareHouseMasterBusinessComponent
    {
        DataSet GetContactPerson(WareHouseMasterDTO wareHouseMasterDTO);

        DataSet GetVendorDetails(WareHouseMasterDTO wareHouseMasterDTO);

        bool InsertVendor(WareHouseMasterDTO wareHouseMasterDTO);

        bool UpdateVendor(WareHouseMasterDTO wareHouseMasterDTO);

        DataSet GetStateName();

        DataSet GetDistrictName(WareHouseMasterDTO wareHouseMasterDTO);

        bool ActivateDeactivate(WareHouseMasterDTO wareHouseMasterDTO);

        DataSet GetSearchVendor(WareHouseMasterDTO wareHouseMasterDTO);

        DataSet GetVendorWareHouse();

        DataSet GetVendorGridDropdown(WareHouseMasterDTO wareHouseMasterDTO);

        bool InsertWareHouse(WareHouseMasterDTO wareHouseMasterDTO);

        bool UpdateWarehouse(WareHouseMasterDTO wareHouseMasterDTO);

        DataSet getWareHouse1();

        DataSet GetDealerName();
    }
}
