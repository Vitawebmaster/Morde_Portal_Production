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
    public class WareHouseMasterPresenter : IWareHouseMasterPresenter
    {
        IWareHouseMasterBusinessComponent wareHouseMasterBusinessComponent = (new Resolver()).ResolveWareHouseMasterBusinessComponent();
        public DataSet GetContactPerson(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return wareHouseMasterBusinessComponent.GetContactPerson(wareHouseMasterDTO);
        }

        public DataSet GetVendorDetails(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return wareHouseMasterBusinessComponent.GetVendorDetails(wareHouseMasterDTO);
        }

        public bool InsertVendor(WareHouseMasterDTO wareHouseMasterDTO)

        {
            return wareHouseMasterBusinessComponent.InsertVendor(wareHouseMasterDTO);
        }

        public bool UpdateVendor(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return wareHouseMasterBusinessComponent.UpdateVendor(wareHouseMasterDTO);
        }

        public DataSet GetStateName()
        {
            return wareHouseMasterBusinessComponent.GetStateName();
        }

        public DataSet GetDistrictName(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return wareHouseMasterBusinessComponent.GetDistrictName(wareHouseMasterDTO);
        }

        public bool ActivateDeactivate(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return wareHouseMasterBusinessComponent.ActivateDeactivate(wareHouseMasterDTO);
        }

        public DataSet GetSearchVendor(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return wareHouseMasterBusinessComponent.GetSearchVendor(wareHouseMasterDTO);
        }

        public DataSet GetVendorWareHouse()
        {
            return wareHouseMasterBusinessComponent.GetVendorWareHouse();
        }

        public DataSet GetVendorGridDropdown(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return wareHouseMasterBusinessComponent.GetVendorGridDropdown(wareHouseMasterDTO);
        }

        public bool InsertWareHouse(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return wareHouseMasterBusinessComponent.InsertWareHouse(wareHouseMasterDTO);
        }

        public bool UpdateWarehouse(WareHouseMasterDTO wareHouseMasterDTO)
        {
            return wareHouseMasterBusinessComponent.UpdateWarehouse(wareHouseMasterDTO);
        }
        public DataSet getWareHouse1()
        {
            return wareHouseMasterBusinessComponent.getWareHouse1();
        }

        public DataSet GetDealerName()
        {
            return wareHouseMasterBusinessComponent.GetDealerName();
        }

    }
}
